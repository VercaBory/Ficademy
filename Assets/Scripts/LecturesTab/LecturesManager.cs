using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

// Single, clean LecturesManager implementation (coroutine-based)
public class LecturesManager : MonoBehaviour
{
    public Transform courseParent;
    public GameObject lessonCardPrefab;
    public GameObject blockDelimiterPrefab;
    public GameObject courseGridPrefab;
    public GameObject blockNamePrefab;
    public GameObject backButton;
    public GameObject lectureTabMessage;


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

        CourseManager.Instance.OnCourseStructureReady += OnCourseStructureReady;
        CourseManager.Instance.OnActiveCourseChanged += OnActiveCourseChanged;

        if (CourseManager.Instance.IsCourseStructureReady)
            LoadCourse(CourseManager.Instance.GetActiveCourse());
    }

    void LoadCourse(CourseMetaData course)
    {
        if (course == null)
        {
            Debug.LogWarning("LoadCourse called with null course");
            return;
        }

        courseProgress = ProgressTracking.LoadProgress(course.id);

        if (courseParent != null)
        {
            foreach (Transform child in courseParent)
                Destroy(child.gameObject);
        }
        if (backButton != null) backButton.SetActive(false);

        GameObject courseList = null;
        if (courseGridPrefab != null && courseParent != null)
            courseList = Instantiate(courseGridPrefab, courseParent);

        var chapters = CourseManager.Instance.GetCachedChapters(course.id);
        if (chapters == null)
        {
            Debug.LogWarning("No cached chapters for course: " + course.id);
            if (lectureTabMessage != null)
            {
                lectureTabMessage.SetActive(true);
            }

            return;
        }

        bool hasChapters = false;
        foreach (var chapter in chapters)
        {
            // Skip chapters that have no lectures in any of their blocks
            bool chapterHasLectures = false;
            foreach (var bf in chapter.blocks)
            {
                BlockMetaData b = CourseManager.Instance.GetCachedBlock(chapter.Path.Trim('/') + "/" + bf);
                if (b?.lectures != null && b.lectures.Count > 0)
                {
                    chapterHasLectures = true;
                    break;
                }
            }
            if (!chapterHasLectures) continue;

            if (lessonCardPrefab != null && courseList != null)
            {
                hasChapters = true;
                GameObject chapterCard = Instantiate(lessonCardPrefab, courseList.transform);
                var lessonName = chapterCard.transform.Find("LessonName");
                if (lessonName != null) lessonName.GetComponent<TMP_Text>().text = chapter.name;
                var capturedChapter = chapter;
                var btn = chapterCard.GetComponent<Button>();
                if (btn != null) btn.onClick.AddListener(() => ShowLectures(capturedChapter));
                var desc = chapterCard.transform.Find("Description");
                if (desc != null) desc.GetComponent<TMP_Text>().text = chapter.description;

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

        if (lectureTabMessage != null)
        {
            lectureTabMessage.SetActive(!hasChapters);
        }
    }

    void ShowLectures(ChapterMetaData chapter)
    {
        if (chapter == null)
        {
            Debug.LogWarning("ShowLectures called with null chapter");
            return;
        }

        currentCourse = CourseManager.Instance.GetActiveCourse();
        courseProgress = ProgressTracking.LoadProgress(currentCourse.id);

        if (courseParent != null)
        {
            foreach (Transform child in courseParent)
                Destroy(child.gameObject);
        }

        if (backButton != null)
        {
            backButton.SetActive(true);
            var bb = backButton.GetComponent<Button>();
            if (bb != null)
            {
                bb.onClick.RemoveAllListeners();
                bb.onClick.AddListener(() => LoadCourse(currentCourse));
            }
        }

        int totalLessons = 0;
        bool firstRenderedBlock = true;
        foreach (var blockFolder in chapter.blocks)
        {
            string blockPath = chapter.Path.Trim('/') + "/" + blockFolder;
            BlockMetaData block = CourseManager.Instance.GetCachedBlock(blockPath);
            if (block == null)
            {
                Debug.LogWarning("Block not found in cache: " + blockPath);
                continue;
            }

            if (block.lectures == null || block.lectures.Count == 0) continue;

            if (!firstRenderedBlock && blockDelimiterPrefab != null && courseParent != null)
            {
                Instantiate(blockDelimiterPrefab, courseParent);
            }
            firstRenderedBlock = false;

            if (blockNamePrefab != null && courseParent != null)
            {
                GameObject blockName = Instantiate(blockNamePrefab, courseParent);
                var t = blockName.GetComponent<TMP_Text>();
                if (t != null) t.text = block.name;
            }

            GameObject courseList = null;
            if (courseGridPrefab != null && courseParent != null)
                courseList = Instantiate(courseGridPrefab, courseParent);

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

        if (courseProgress == null)
            courseProgress = new CourseProgress { courseId = currentCourse.id };

        if (courseProgress.chaptersProgress == null)
            courseProgress.chaptersProgress = new Dictionary<string, ChapterProgress>();

        if (!courseProgress.chaptersProgress.ContainsKey(chapter.id))
            courseProgress.chaptersProgress[chapter.id] = new ChapterProgress();

        courseProgress.chaptersProgress[chapter.id].totalLessons = totalLessons;
        ProgressTracking.SaveProgress(courseProgress);
    }

    void OnCourseStructureReady()
    {
        LoadCourse(CourseManager.Instance.GetActiveCourse());
    }

    void OnActiveCourseChanged(string courseId)
    {
        // Clear UI while the new course structure is being preloaded;
        // LoadCourse will be triggered by OnCourseStructureReady once the cache is ready.
        if (courseParent != null)
        {
            foreach (Transform child in courseParent)
                Destroy(child.gameObject);
        }
        if (backButton != null) backButton.SetActive(false);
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

