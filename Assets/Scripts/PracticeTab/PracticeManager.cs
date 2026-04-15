using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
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
        if (CourseManager.Instance == null)
        {
            Debug.LogWarning("CourseManager not ready yet.");
            return;
        }

        var course = CourseManager.Instance.GetActiveCourse();
        if (course == null)
        {
            Debug.LogWarning("No active course set yet, waiting for courses to load.");
            CourseManager.Instance.OnCoursesLoaded += OnCoursesLoaded;
            return;
        }

        StartCoroutine(LoadCourseCoroutine(course));
        CourseManager.Instance.OnActiveCourseChanged += OnActiveCourseChanged;
    }

    void OnCoursesLoaded()
    {
        CourseManager.Instance.OnCoursesLoaded -= OnCoursesLoaded;
        var course = CourseManager.Instance.GetActiveCourse();
        if (course != null)
            StartCoroutine(LoadCourseCoroutine(course));
        CourseManager.Instance.OnActiveCourseChanged += OnActiveCourseChanged;
    }

    // Load all practice exercises for a course via HTTP
    IEnumerator LoadCourseCoroutine(CourseMetaData course)
    {
        practiceListParent.SetActive(true);
        foreach (Transform child in practiceListParent.transform)
            Destroy(child.gameObject);

        foreach (var chapterFolder in course.chapters)
        {
            string rel = course.Path.Trim('/') + "/" + chapterFolder + "/index.json";
            string chapterJson = null;
            yield return ContentLoader.FetchJson(rel, (json) => { chapterJson = json; }, (err) => { Debug.LogError(err); });

            if (string.IsNullOrEmpty(chapterJson)) continue;

            ChapterMetaData chapter = null;
            try
            {
                chapter = JsonConvert.DeserializeObject<ChapterMetaData>(chapterJson);
            }
            catch (System.Exception ex)
            {
                Debug.LogError("Failed to deserialize chapter: " + ex.Message);
                continue;
            }

            chapter.EnsureId();
            chapter.CourseID = course.id;
            chapter.Path = course.Path.Trim('/') + "/" + chapterFolder;

            for (int i = 0; i < chapter.blocks.Count; i++)
            {
                string blockFolder = chapter.blocks[i];
                string blockRel = chapter.Path.Trim('/') + "/" + blockFolder + "/index.json";
                string blockJson = null;
                yield return ContentLoader.FetchJson(blockRel, (json) => { blockJson = json; }, (err) => { Debug.LogError(err); });

                if (string.IsNullOrEmpty(blockJson)) continue;

                BlockMetaData block = null;
                try
                {
                    block = JsonConvert.DeserializeObject<BlockMetaData>(blockJson);
                }
                catch (System.Exception ex)
                {
                    Debug.LogError("Failed to deserialize block: " + ex.Message);
                    continue;
                }

                block.CourseID = chapter.CourseID;
                block.ChapterID = chapter.id;
                block.Path = chapter.Path.Trim('/') + "/" + blockFolder;

                AddExerciseButtons(block);
            }
        }

        if (practiceTabMessage != null)
            practiceTabMessage.SetActive(practiceListParent.transform.childCount == 0);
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
            // File.WriteAllText(Path.Combine(block.Path, "index.json"), updatedJson); // Disabled: do not write to remote content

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
            // Use remote-relative path for lecture JSON (folderName/lecture.json)
            string lectureJsonFullPath = block.Path.Replace("\\", "/").TrimEnd('/') + "/" + exercise.jsonFileName;
            btn.GetComponent<Button>().onClick.AddListener(() =>
            {
                LectureSessionManager.StartExercise(exercise, lectureJsonFullPath, isLecture: false, "", block.name);
            });
        }
    }

    // Handle course change and reload practice list
    void OnActiveCourseChanged(string courseId)
    {
        StartCoroutine(LoadCourseCoroutine(CourseManager.Instance.GetActiveCourse()));
    }

    void OnDestroy()
    {
        if (CourseManager.Instance != null)
            CourseManager.Instance.OnActiveCourseChanged -= OnActiveCourseChanged;
    }
}
