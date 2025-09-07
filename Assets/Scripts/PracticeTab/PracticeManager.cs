using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;

public class PracticeManager : MonoBehaviour
{
    public string coursesRootPath = "Courses"; // folder under StreamingAssets

    public GameObject lessonCardPrefab; // TODO use lessonCardPrefab just like in LecturesManager
    public GameObject practiceListParent;
    public GameObject practiceTabMessage; // message to show when practice tab is empty

    void Start()
    {
        string coursesPath = Path.Combine(Application.streamingAssetsPath, coursesRootPath);
        if (!Directory.Exists(coursesPath))
        {
            Debug.LogError("Courses folder not found: " + coursesPath);
            return;
        }

        // Clear lecture list
        foreach (Transform child in practiceListParent.transform)
        {
            Destroy(child.gameObject);
        }

        practiceListParent.SetActive(true);
        LoadCourse(CourseManager.Instance.GetActiveCourse());
        practiceTabMessage.SetActive(practiceListParent.transform.childCount == 0);

        // TODO maybe eventually loading only selected course from the settings
        CourseManager.Instance.OnActiveCourseChanged += OnActiveCourseChanged;

    }

    /*void LoadAllCourses(string coursesPath)
    {
        foreach (var coursePath in Directory.GetDirectories(coursesPath))
        {
            string indexPath = Path.Combine(coursePath, "index.json");
            if (!File.Exists(indexPath)) continue;

            CourseIndex course = JsonConvert.DeserializeObject<CourseIndex>(File.ReadAllText(indexPath));

            // If a new ID was generated, persist it, otherwise generate a new id
            string oldId = course.id;
            course.EnsureId();
            if (string.IsNullOrEmpty(oldId) && !string.IsNullOrEmpty(course.id))
            {
                string updatedJson = JsonConvert.SerializeObject(course, Formatting.Indented);
                File.WriteAllText(indexPath, updatedJson);
            }


            LoadChapters(coursePath, course);
        }
    }*/

    void LoadCourse(CourseIndex course)
    {
        foreach (Transform child in practiceListParent.transform)
        {
            Destroy(child.gameObject);
        }

        foreach (var chapterFolder in course.chapters)
        {
            string chapterPath = Path.Combine(course.Path, chapterFolder);
            string chapterIndexPath = Path.Combine(chapterPath, "index.json");
            if (!File.Exists(chapterIndexPath)) continue;

            ChapterIndex chapter = JsonConvert.DeserializeObject<ChapterIndex>(File.ReadAllText(chapterIndexPath));

            // If a new ID was generated, persist it, otherwise generate a new id
            string oldId = chapter.id;
            chapter.EnsureId();
            if (string.IsNullOrEmpty(oldId) && !string.IsNullOrEmpty(chapter.id))
            {
                string updatedJson = JsonConvert.SerializeObject(chapter, Formatting.Indented);
                File.WriteAllText(chapterIndexPath, updatedJson);
            }

            // Set private fields
            chapter.CourseID = course.id;
            chapter.Path = chapterPath;

            // Load Blocks
            LoadBlocks(chapter);
        }
    }

    void LoadBlocks(ChapterIndex chapter)
    {
        for (int i = 0; i < chapter.blocks.Count; i++)
        {
            string blockFolder = chapter.blocks[i];
            string blockPath = Path.Combine(chapter.Path, blockFolder);
            string blockIndexPath = Path.Combine(blockPath, "index.json");

            if (!File.Exists(blockIndexPath)) continue;

            string json = File.ReadAllText(blockIndexPath);
            BlockIndex block = JsonConvert.DeserializeObject<BlockIndex>(json);

            // Set private fields
            block.CourseID = chapter.CourseID;
            block.ChapterID = chapter.id;
            block.Path = blockPath;

            AddExerciseButtons(block);
        }
    }

    void AddExerciseButtons(BlockIndex block)
    {
        foreach (var exercise in block.practice)
        {
            // Ensure ID
            string oldId = exercise.id;
            exercise.EnsureId();
            if (string.IsNullOrEmpty(oldId) && !string.IsNullOrEmpty(exercise.id))
            {
                // Optionally persist updated block if needed
                string updatedJson = JsonConvert.SerializeObject(block, Formatting.Indented);
                File.WriteAllText(Path.Combine(block.Path, "index.json"), updatedJson);
            }

            // Set private fields
            exercise.CourseID = block.CourseID;
            exercise.ChapterID = block.ChapterID;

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
                LectureSessionManager.StartExercise(exercise, lectureJsonFullPath, isLecture: false);
                // Mark as completed after lecture (could be called from LectureSessionManager)
                // lessonProgress.completed = true;
                // lessonProgress.lastVisited = System.DateTime.UtcNow.ToString("o");
                // ProgressTracking.SaveProgress(progress);
            });
        }
    }

    void OnActiveCourseChanged(string courseId)
    {
        // Reload practice for the new course
        LoadCourse(CourseManager.Instance.GetActiveCourse());
    }

    void OnDestroy()
    {
        if (CourseManager.Instance != null)
            CourseManager.Instance.OnActiveCourseChanged -= OnActiveCourseChanged;
    }
}
