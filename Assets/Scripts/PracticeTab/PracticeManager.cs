using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;

public class PracticeManager : MonoBehaviour
{
    public string coursesRootPath = "Courses";

    public GameObject lessonCardPrefab;
    public GameObject practiceListParent;
    public GameObject practiceTabMessage;

    // Initialize practice tab and load current course
    void Start()
    {
        string coursesPath = Path.Combine(Application.streamingAssetsPath, coursesRootPath);
        if (!Directory.Exists(coursesPath))
        {
            Debug.LogError("Courses folder not found: " + coursesPath);
            return;
        }

        foreach (Transform child in practiceListParent.transform)
        {
            Destroy(child.gameObject);
        }

        practiceListParent.SetActive(true);
        LoadCourse(CourseManager.Instance.GetActiveCourse());
        practiceTabMessage.SetActive(practiceListParent.transform.childCount == 0);

        // TODO: eventually load only selected course from settings
        CourseManager.Instance.OnActiveCourseChanged += OnActiveCourseChanged;
    }

    // Load all practice exercises for a course
    void LoadCourse(CourseMetaData course)
    {
        foreach (Transform child in practiceListParent.transform)
        {
            Destroy(child.gameObject);
        }

        foreach (var chapterFolder in course.chapters)
        {
            string chapterPath = Path.Combine(course.Path, chapterFolder);
            string chapterMetaDataPath = Path.Combine(chapterPath, "index.json");
            if (!File.Exists(chapterMetaDataPath)) continue;

            ChapterMetaData chapter = JsonConvert.DeserializeObject<ChapterMetaData>(File.ReadAllText(chapterMetaDataPath));

            chapter.EnsureId();
            chapter.CourseID = course.id;
            chapter.Path = chapterPath;

            string updatedJson = JsonConvert.SerializeObject(chapter, Formatting.Indented);
            File.WriteAllText(chapterMetaDataPath, updatedJson);

            LoadBlocks(chapter);
        }
    }

    // Load blocks and their practice exercises
    void LoadBlocks(ChapterMetaData chapter)
    {
        for (int i = 0; i < chapter.blocks.Count; i++)
        {
            string blockFolder = chapter.blocks[i];
            string blockPath = Path.Combine(chapter.Path, blockFolder);
            string blockMetaDataPath = Path.Combine(blockPath, "index.json");

            if (!File.Exists(blockMetaDataPath)) continue;

            string json = File.ReadAllText(blockMetaDataPath);
            BlockMetaData block = JsonConvert.DeserializeObject<BlockMetaData>(json);

            block.CourseID = chapter.CourseID;
            block.ChapterID = chapter.id;
            block.Path = blockPath;

            AddExerciseButtons(block);
        }
    }

    // Create UI cards for each practice exercise
    void AddExerciseButtons(BlockMetaData block)
    {
        foreach (var exercise in block.practice)
        {
            exercise.EnsureId();
            exercise.CourseID = block.CourseID;
            exercise.ChapterID = block.ChapterID;
            exercise.BlockID = block.id;

            // Serialize back
            string updatedJson = JsonConvert.SerializeObject(block, Formatting.Indented); // NOTE: here has to be block, not exercise!!
            File.WriteAllText(Path.Combine(block.Path, "index.json"), updatedJson);

            // Create Exercise Card
            GameObject btn = Instantiate(lessonCardPrefab, practiceListParent.transform);
            btn.GetComponentInChildren<TMP_Text>().text = exercise.name;
            btn.transform.Find("Description").GetComponent<TMP_Text>().text = exercise.description;


            // Progress Tracking
            // Load or create course progress
            var courseId = exercise.CourseID;
            var chapterId = exercise.ChapterID;
            var lectureId = exercise.id;
            CourseProgress progress;
            if (!ProgressTracking.LoadProgress(courseId).Equals(null))
                progress = ProgressTracking.LoadProgress(courseId);
            else
                progress = new CourseProgress { courseId = courseId };

            // Ensure chapter progress exists
            if (progress.chaptersProgress == null)
            {
                progress.chaptersProgress = new Dictionary<string, ChapterProgress>();
            }

            if (!progress.chaptersProgress.ContainsKey(chapterId))
            {
                progress.chaptersProgress[chapterId] = new ChapterProgress();
            }

            var chapterProgress = progress.chaptersProgress[chapterId];
            if (chapterProgress.practiceProgress == null)
            {
                chapterProgress.practiceProgress = new Dictionary<string, ExerciseProgress>();
            }

            if (!chapterProgress.practiceProgress.ContainsKey(lectureId))
            {
                chapterProgress.practiceProgress[lectureId] = new ExerciseProgress();
            }
            var lessonProgress = chapterProgress.practiceProgress[lectureId];

            // Set progress bar and text
            float width = btn.transform.Find("ProgressBarFull").gameObject.GetComponent<RectTransform>().sizeDelta.x;
            GameObject progressRect = btn.transform.Find("ProgressBar").gameObject;
            RectTransform rectTransform = progressRect.GetComponent<RectTransform>();
            int percentage = lessonProgress.completed ? 1 : 0;
            rectTransform.sizeDelta = new Vector2(percentage * width, rectTransform.sizeDelta.y);

            if (lessonProgress.completed)
            {
                btn.transform.Find("ProgressText").GetComponent<TMP_Text>().text = "Done";
                btn.transform.Find("ActionText").GetComponent<TMP_Text>().text = "Repeat";
            }
            else
            {
                btn.transform.Find("ProgressText").GetComponent<TMP_Text>().text = "";
                btn.transform.Find("ActionText").GetComponent<TMP_Text>().text = "Start";
            }

            // Save progress (in case new lesson was added)
            ProgressTracking.SaveProgress(progress);

            // Start lecture and mark as completed when finished
            string lectureJsonFullPath = Path.Combine(block.Path, exercise.jsonFileName);
            btn.GetComponent<Button>().onClick.AddListener(() =>
            {
                LectureSessionManager.StartExercise(exercise, lectureJsonFullPath, isLecture: false, "", block.name);
            });
        }
    }

    // Handle course change and reload practice list
    void OnActiveCourseChanged(string courseId)
    {
        LoadCourse(CourseManager.Instance.GetActiveCourse());
    }

    void OnDestroy()
    {
        if (CourseManager.Instance != null)
            CourseManager.Instance.OnActiveCourseChanged -= OnActiveCourseChanged;
    }
}
