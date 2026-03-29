using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;

// TODO add functionality to search infor about chapters and lessons based on their IDs

public class LecturesManager : MonoBehaviour
{
    public string coursesRootPath = "Courses"; // folder under StreamingAssets
    public Transform courseParent;
    public GameObject lessonCardPrefab;
    public GameObject blockDelimiterPrefab;
    public GameObject courseGridPrefab;
    public GameObject blockNamePrefab;
    public GameObject backButton;

    private CourseMetaData currentCourse;
    private CourseProgress courseProgress;

    // TODO zkontrolovat, ze se vsude updatuje currentCourse
    void Start()
    {
        backButton.SetActive(false);
        //LoadCourses();
        var activeCourseId = PlayerPrefs.GetString("ActiveCourseId", null);
        Debug.Log("active course: " + activeCourseId);
        LoadCourse(CourseManager.Instance.GetActiveCourse());
        CourseManager.Instance.OnActiveCourseChanged += OnActiveCourseChanged;
    }

    void LoadCourse(CourseMetaData course)
    {
        // Load progress from disk for the current course
        courseProgress = ProgressTracking.LoadProgress(course.id);

        // Clear UI
        foreach (Transform child in courseParent.transform)
        {
            Destroy(child.gameObject);
        }
        backButton.SetActive(false);

        // Create course list
        GameObject courseList = Instantiate(courseGridPrefab, courseParent);

        foreach (var chapterFolder in course.chapters)
        {
            // Load json
            string chapterPath = Path.Combine(course.Path, chapterFolder);
            string chapterMetaDataPath = Path.Combine(chapterPath, "index.json");
            if (!File.Exists(chapterMetaDataPath)) continue;
            string json = File.ReadAllText(chapterMetaDataPath);
            ChapterMetaData chapter = JsonConvert.DeserializeObject<ChapterMetaData>(json);

            // Set private fields and serialize back
            // TODO optionally add here if statement to not serialize back if everything is already set
            chapter.EnsureId();
            chapter.CourseID = course.id;
            chapter.Path = chapterPath;
            string updatedJson = JsonConvert.SerializeObject(chapter, Formatting.Indented);
            File.WriteAllText(chapterMetaDataPath, updatedJson);

            // Create Chapter Card
            GameObject chapterCard = Instantiate(lessonCardPrefab, courseList.transform);
            chapterCard.transform.Find("LessonName").GetComponent<TMP_Text>().text = chapter.name;
            chapterCard.GetComponent<Button>().onClick.AddListener(() => ShowLectures(chapter));
            chapterCard.transform.Find("Description").GetComponent<TMP_Text>().text = chapter.description;

            // Progress Tracking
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

    // TODO clean this function, it is too long
    void ShowLectures(ChapterMetaData chapter)
    {
        currentCourse = CourseManager.Instance.GetActiveCourse();
        // Load progress from disk for the current course
        courseProgress = ProgressTracking.LoadProgress(currentCourse.id);

        Debug.Log("ShowLectures");
        foreach (Transform child in courseParent)
        {
            Destroy(child.gameObject);
        }

        // Show back button and assign event
        backButton.SetActive(true);
        backButton.GetComponent<Button>().onClick.RemoveAllListeners();
        backButton.GetComponent<Button>().onClick.AddListener(() => LoadCourse(currentCourse));


        int totalLessons = 0;
        for (int i = 0; i < chapter.blocks.Count; i++)
        {
            // Load json
            string blockFolder = chapter.blocks[i];
            string blockPath = Path.Combine(chapter.Path, blockFolder);
            string blockMetaDataPath = Path.Combine(blockPath, "index.json");
            if (!File.Exists(blockMetaDataPath)) continue;
            string json = File.ReadAllText(blockMetaDataPath);
            BlockMetaData block = JsonConvert.DeserializeObject<BlockMetaData>(json);

            // Set private fields
            block.EnsureId();
            block.CourseID = chapter.CourseID;
            block.ChapterID = chapter.id;
            block.Path = blockPath;

            // Create Block Name
            GameObject blockName = Instantiate(blockNamePrefab, courseParent);
            blockName.GetComponent<TMP_Text>().text = block.name;

            // Create course list
            GameObject courseList = Instantiate(courseGridPrefab, courseParent);

            foreach (var lecture in block.lectures)
            {
                // Set private fields
                lecture.EnsureId();
                lecture.CourseID = block.CourseID;
                lecture.ChapterID = block.ChapterID;
                lecture.BlockID = block.id;

                // Load json
                GameObject lessonCard = Instantiate(lessonCardPrefab, courseList.transform);
                lessonCard.transform.Find("LessonName").GetComponent<TMP_Text>().text = lecture.name;
                string lectureJsonFullPath = Path.Combine(block.Path, lecture.jsonFileName);
                lessonCard.GetComponent<Button>().onClick.AddListener(() => LectureSessionManager.StartExercise(lecture, lectureJsonFullPath, isLecture: true, chapter.name, block.name));
                lessonCard.transform.Find("Description").GetComponent<TMP_Text>().text = lecture.description;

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
            if (i < chapter.blocks.Count - 1)
            {
                Instantiate(blockDelimiterPrefab, courseParent);
            }

            // Serialize back
            string updatedJson = JsonConvert.SerializeObject(block, Formatting.Indented);
            File.WriteAllText(blockMetaDataPath, updatedJson);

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

        // Save Progress
        ProgressTracking.SaveProgress(courseProgress);
    }

    void OnActiveCourseChanged(string courseId)
    {
        // Reload lectures for the new course
        currentCourse = CourseManager.Instance.GetActiveCourse();
        LoadCourse(currentCourse);
    }

    void OnDestroy()
    {
        if (CourseManager.Instance != null)
            CourseManager.Instance.OnActiveCourseChanged -= OnActiveCourseChanged;
    }

}
