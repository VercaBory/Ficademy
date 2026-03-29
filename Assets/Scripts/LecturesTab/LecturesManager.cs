using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;

// Single, clean LecturesManager implementation (coroutine-based)
public class LecturesManager : MonoBehaviour
{
    public Transform courseParent;
    public GameObject lessonCardPrefab;
    public GameObject blockDelimiterPrefab;
    public GameObject courseGridPrefab;
    public GameObject blockNamePrefab;
    public GameObject backButton;

    private CourseMetaData currentCourse;
    private CourseProgress courseProgress;

    void Start()
    {
        if (backButton != null) backButton.SetActive(false);

        if (CourseManager.Instance == null)
        {
            Debug.LogError("CourseManager instance not found for LecturesManager.");
            return;
        }

        var courses = CourseManager.Instance.AllCourses();
        if (courses == null || courses.Count == 0)
        {
            CourseManager.Instance.OnCoursesLoaded += () => StartCoroutine(LoadCourseCoroutine(CourseManager.Instance.GetActiveCourse()));
        }
        else
        {
            StartCoroutine(LoadCourseCoroutine(CourseManager.Instance.GetActiveCourse()));
        }

        CourseManager.Instance.OnActiveCourseChanged += OnActiveCourseChanged;
    }

    IEnumerator LoadCourseCoroutine(CourseMetaData course)
    {
        if (course == null)
        {
            Debug.LogWarning("LoadCourseCoroutine called with null course");
            yield break;
        }

        // Load progress for the course
        courseProgress = ProgressTracking.LoadProgress(course.id);

        // Clear UI
        if (courseParent != null)
        {
            foreach (Transform child in courseParent)
                Destroy(child.gameObject);
        }
        if (backButton != null) backButton.SetActive(false);

        // Create course list container
        GameObject courseList = null;
        if (courseGridPrefab != null && courseParent != null)
            courseList = Instantiate(courseGridPrefab, courseParent);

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
                Debug.LogError("Failed to deserialize chapter JSON: " + ex.Message);
                continue;
            }

            chapter.EnsureId();
            chapter.CourseID = course.id;
            chapter.Path = course.Path.Trim('/') + "/" + chapterFolder;

            // Create Chapter Card
            if (lessonCardPrefab != null && courseList != null)
            {
                GameObject chapterCard = Instantiate(lessonCardPrefab, courseList.transform);
                var lessonName = chapterCard.transform.Find("LessonName");
                if (lessonName != null) lessonName.GetComponent<TMP_Text>().text = chapter.name;
                var capturedChapter = chapter; // capture for closure
                var btn = chapterCard.GetComponent<Button>();
                if (btn != null) btn.onClick.AddListener(() => StartCoroutine(ShowLecturesCoroutine(capturedChapter)));
                var desc = chapterCard.transform.Find("Description");
                if (desc != null) desc.GetComponent<TMP_Text>().text = chapter.description;

                // Progress Tracking UI
                if (courseProgress != null &&
                            courseProgress.chaptersProgress != null &&
                            courseProgress.chaptersProgress.ContainsKey(chapter.id))
                {
                    ChapterProgress chapterProgress = courseProgress.chaptersProgress[chapter.id];
                    ProgressTracking.UpdateCard(chapterProgress, chapterCard);
                }
                else
                {
                    ProgressTracking.UpdateCard(new ChapterProgress(), chapterCard);
                }
            }
        }
    }

    IEnumerator ShowLecturesCoroutine(ChapterMetaData chapter)
    {
        if (chapter == null)
        {
            Debug.LogWarning("ShowLecturesCoroutine called with null chapter");
            yield break;
        }

        currentCourse = CourseManager.Instance.GetActiveCourse();
        courseProgress = ProgressTracking.LoadProgress(currentCourse.id);

        // Clear UI
        if (courseParent != null)
        {
            foreach (Transform child in courseParent)
                Destroy(child.gameObject);
        }

        // Back button
        if (backButton != null)
        {
            backButton.SetActive(true);
            var bb = backButton.GetComponent<Button>();
            if (bb != null)
            {
                bb.onClick.RemoveAllListeners();
                bb.onClick.AddListener(() => StartCoroutine(LoadCourseCoroutine(currentCourse)));
            }
        }

        int totalLessons = 0;
        for (int i = 0; i < chapter.blocks.Count; i++)
        {
            string blockFolder = chapter.blocks[i];
            string rel = chapter.Path.Trim('/') + "/" + blockFolder + "/index.json";
            string blockJson = null;
            yield return ContentLoader.FetchJson(rel, (json) => { blockJson = json; }, (err) => { Debug.LogError(err); });

            if (string.IsNullOrEmpty(blockJson)) continue;

            BlockMetaData block = null;
            try
            {
                block = JsonConvert.DeserializeObject<BlockMetaData>(blockJson);
            }
            catch (System.Exception ex)
            {
                Debug.LogError("Failed to deserialize block JSON: " + ex.Message);
                continue;
            }

            block.EnsureId();
            block.CourseID = chapter.CourseID;
            block.ChapterID = chapter.id;
            block.Path = chapter.Path.Trim('/') + "/" + blockFolder;

            // Block header
            if (blockNamePrefab != null && courseParent != null)
            {
                GameObject blockName = Instantiate(blockNamePrefab, courseParent);
                var t = blockName.GetComponent<TMP_Text>();
                if (t != null) t.text = block.name;
            }

            // Course list for block
            GameObject courseList = null;
            if (courseGridPrefab != null && courseParent != null)
                courseList = Instantiate(courseGridPrefab, courseParent);

            if (block.lectures != null)
            {
                foreach (var lecture in block.lectures)
                {
                    lecture.EnsureId();
                    lecture.CourseID = block.CourseID;
                    lecture.ChapterID = block.ChapterID;
                    lecture.BlockID = block.id;

                    if (lessonCardPrefab != null && courseList != null)
                    {
                        GameObject lessonCard = Instantiate(lessonCardPrefab, courseList.transform);
                        var ln = lessonCard.transform.Find("LessonName");
                        if (ln != null) ln.GetComponent<TMP_Text>().text = lecture.name;
                        string lectureJsonFullPath = block.Path.Trim('/') + "/" + lecture.jsonFileName;
                        var capturedLecture = lecture;
                        var capturedChapterName = chapter.name;
                        var capturedBlockName = block.name;
                        var btn = lessonCard.GetComponent<Button>();
                        if (btn != null) btn.onClick.AddListener(() => LectureSessionManager.StartExercise(capturedLecture, lectureJsonFullPath, isLecture: true, capturedChapterName, capturedBlockName));
                        var desc = lessonCard.transform.Find("Description");
                        if (desc != null) desc.GetComponent<TMP_Text>().text = lecture.description;

                        // Progress Tracking
                        if (courseProgress != null &&
                            courseProgress.chaptersProgress != null &&
                            courseProgress.chaptersProgress.ContainsKey(chapter.id) &&
                            courseProgress.chaptersProgress[chapter.id].lessonsProgress != null &&
                            courseProgress.chaptersProgress[chapter.id].lessonsProgress.ContainsKey(lecture.id))
                        {
                            ExerciseProgress progress = courseProgress.chaptersProgress[chapter.id].lessonsProgress[lecture.id];
                            ProgressTracking.UpdateCard(progress, lessonCard);
                        }
                        else
                        {
                            ProgressTracking.UpdateCard(new ExerciseProgress(), lessonCard);
                        }

                        totalLessons++;
                    }
                }
            }

            if (i < chapter.blocks.Count - 1 && blockDelimiterPrefab != null && courseParent != null)
            {
                Instantiate(blockDelimiterPrefab, courseParent);
            }
        }

        // Ensure course progress exists
        if (courseProgress == null)
        {
            courseProgress = new CourseProgress { courseId = currentCourse.id };
        }

        // Ensure chapter progress exists
        if (courseProgress.chaptersProgress == null)
        {
            courseProgress.chaptersProgress = new Dictionary<string, ChapterProgress>();
        }
        if (!courseProgress.chaptersProgress.ContainsKey(chapter.id))
        {
            courseProgress.chaptersProgress[chapter.id] = new ChapterProgress();
        }

        // Set totalLessons
        courseProgress.chaptersProgress[chapter.id].totalLessons = totalLessons;

        // Save progress (writes disabled or saved to persistentDataPath)
        ProgressTracking.SaveProgress(courseProgress);
    }

    void OnActiveCourseChanged(string courseId)
    {
        var course = CourseManager.Instance.GetActiveCourse();
        StartCoroutine(LoadCourseCoroutine(course));
    }

    void OnDestroy()
    {
        if (CourseManager.Instance != null)
            CourseManager.Instance.OnActiveCourseChanged -= OnActiveCourseChanged;
    }
}

