using UnityEngine;
using UnityEngine.UI;
using TMPro;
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

        CourseManager.Instance.OnCourseStructureReady += OnCourseStructureReady;
        CourseManager.Instance.OnActiveCourseChanged += OnActiveCourseChanged;

        if (CourseManager.Instance.IsCourseStructureReady)
        {
            var course = CourseManager.Instance.GetActiveCourse();
            if (course != null) LoadCourse(course);
        }
    }

    // Load all practice exercises for a course from cache
    void LoadCourse(CourseMetaData course)
    {
        practiceListParent.SetActive(true);
        foreach (Transform child in practiceListParent.transform)
            Destroy(child.gameObject);

        var chapters = CourseManager.Instance.GetCachedChapters(course.id);
        if (chapters == null)
        {
            Debug.LogWarning("No cached chapters for course: " + course.id);
            if (practiceTabMessage != null)
            {
                practiceTabMessage.SetActive(true);
            }
            return;
        }

        bool hasExercises = false;
        foreach (var chapter in chapters)
        {
            foreach (var blockFolder in chapter.blocks)
            {
                string blockPath = chapter.Path.Trim('/') + "/" + blockFolder;
                BlockMetaData block = CourseManager.Instance.GetCachedBlock(blockPath);
                if (block == null) continue;
                if (block.practice != null && block.practice.Count > 0)
                {
                    hasExercises = true;
                    AddExerciseButtons(block);
                }
            }
        }

        if (practiceTabMessage != null)
        {
            practiceTabMessage.SetActive(!hasExercises);
        }
    }

    // Create UI cards for each practice exercise
    void AddExerciseButtons(BlockMetaData block)
    {
        foreach (var exercise in block.practice)
        {
            Debug.Log("Added new exercise for block: " + block.name);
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

    void OnCourseStructureReady()
    {
        var course = CourseManager.Instance.GetActiveCourse();
        if (course != null) LoadCourse(course);
    }

    // Handle course change: clear UI while new course structure is preloading
    void OnActiveCourseChanged(string courseId)
    {
        practiceListParent.SetActive(true);
        foreach (Transform child in practiceListParent.transform)
            Destroy(child.gameObject);
    }

    void OnDestroy()
    {
        if (CourseManager.Instance != null)
        {
            CourseManager.Instance.OnActiveCourseChanged -= OnActiveCourseChanged;
            CourseManager.Instance.OnCourseStructureReady -= OnCourseStructureReady;
        }
    }
}
