using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;

public class CourseManager : MonoBehaviour
{
    public string coursesRootPath = "Courses"; // folder under StreamingAssets
    public Transform courseParent;
    public GameObject lessonCardPrefab;
    public GameObject blockDelimiterPrefab;
    public GameObject courseGridPrefab;
    public GameObject backButton;

    private Dictionary<string, CourseProgress> courseProgress = new Dictionary<string, CourseProgress>();
    //private CourseProgress courseProgress; // TODO only for current course

    private List<(string path, CourseIndex course)> loadedCourses = new();

    void Start()
    {
        backButton.SetActive(false);
        LoadCourses();
    }

    void LoadCourses()
    {
        backButton.SetActive(false);

        // Clear UI
        foreach (Transform child in courseParent)
        {
            Destroy(child.gameObject);
        }

        loadedCourses.Clear();

        string coursesPath = Path.Combine(Application.streamingAssetsPath, coursesRootPath);
        if (!Directory.Exists(coursesPath))
        {
            Debug.LogError("Courses folder not found: " + coursesPath);
            return;
        }

        GameObject courseList = Instantiate(courseGridPrefab, courseParent);

        foreach (var courseDir in Directory.GetDirectories(coursesPath))
        {
            string indexPath = Path.Combine(courseDir, "index.json");
            if (!File.Exists(indexPath)) continue;

            // Load course index
            string json = File.ReadAllText(indexPath);
            CourseIndex course = JsonConvert.DeserializeObject<CourseIndex>(json);
            loadedCourses.Add((courseDir, course));

            // Load course progress
            CourseProgress progress = ProgressTracking.LoadProgress(course.courseName);
            courseProgress[course.courseName] = progress;

            // Create button
            GameObject btn = Instantiate(lessonCardPrefab, courseList.transform);
            btn.GetComponentInChildren<TMP_Text>().text = course.courseName;
            btn.GetComponent<Button>().onClick.AddListener(() => ShowChapters(courseDir, course));
        }
    }

    void ShowChapters(string coursePath, CourseIndex course)
    {

        foreach (Transform child in courseParent.transform)
        {
            Destroy(child.gameObject);
        }

        // Show back button and assign event
        backButton.SetActive(true);
        backButton.GetComponent<Button>().onClick.RemoveAllListeners();
        backButton.GetComponent<Button>().onClick.AddListener(() => LoadCourses());

        GameObject courseList = Instantiate(courseGridPrefab, courseParent);

        foreach (var chapterFolder in course.chapters)
        {
            string chapterPath = Path.Combine(coursePath, chapterFolder);
            string chapterIndexPath = Path.Combine(chapterPath, "index.json");
            if (!File.Exists(chapterIndexPath)) continue;

            string json = File.ReadAllText(chapterIndexPath);
            ChapterIndex chapter = JsonConvert.DeserializeObject<ChapterIndex>(json);

            GameObject chapterCard = Instantiate(lessonCardPrefab, courseList.transform);
            chapterCard.transform.Find("LessonName").GetComponent<TMP_Text>().text = chapter.chapterName;
            chapterCard.GetComponent<Button>().onClick.AddListener(() =>
                                ShowLectures(course, chapterPath, chapter, coursePath));
            chapterCard.transform.Find("Description").GetComponent<TMP_Text>().text = chapter.description;

            // Progress Tracking
            if (courseProgress.ContainsKey(course.courseName) &&
                courseProgress[course.courseName].chaptersProgress != null &&
                courseProgress[course.courseName].chaptersProgress.ContainsKey(chapter.chapterName))
            {
                ChapterProgress progress = courseProgress[course.courseName].chaptersProgress[chapter.chapterName];
                ProgressTracking.UpdateProgress(progress, chapterCard);
            }
            else
            {
                ProgressTracking.UpdateProgress(new ChapterProgress(), chapterCard);
            }

        }
    }

    void ShowLectures(CourseIndex course, string chapterPath, ChapterIndex chapter, string coursePath)
    {

        foreach (Transform child in courseParent)
        {
            Destroy(child.gameObject);
        }

        // Show back button and assign event
        backButton.SetActive(true);
        backButton.GetComponent<Button>().onClick.RemoveAllListeners();
        backButton.GetComponent<Button>().onClick.AddListener(() => ShowChapters(coursePath, loadedCourses.Find(c => c.path == coursePath).course));


        for (int i = 0; i < chapter.blocks.Count; i++)
        {
            GameObject courseList = Instantiate(courseGridPrefab, courseParent);
            string blockFolder = chapter.blocks[i];
            string blockPath = Path.Combine(chapterPath, blockFolder);
            string blockIndexPath = Path.Combine(blockPath, "index.json");

            if (!File.Exists(blockIndexPath)) continue;

            string json = File.ReadAllText(blockIndexPath);
            BlockIndex block = JsonConvert.DeserializeObject<BlockIndex>(json);

            foreach (var lecture in block.lectures)
            {
                GameObject lessonCard = Instantiate(lessonCardPrefab, courseList.transform);
                lessonCard.transform.Find("LessonName").GetComponent<TMP_Text>().text = lecture.lectureName;
                string lectureJsonFullPath = Path.Combine(blockPath, lecture.jsonFileName);
                lessonCard.GetComponent<Button>().onClick.AddListener(() => LectureSessionManager.StartLecture(lecture, lectureJsonFullPath));
                lessonCard.transform.Find("Description").GetComponent<TMP_Text>().text = chapter.description;

                // Progress Tracking
                if (courseProgress.ContainsKey(course.courseName) &&
                    courseProgress[course.courseName].chaptersProgress != null &&
                    courseProgress[course.courseName].chaptersProgress.ContainsKey(chapter.chapterName) &&
                    courseProgress[course.courseName].chaptersProgress[chapter.chapterName].lessonsProgress != null &&
                    courseProgress[course.courseName].chaptersProgress[chapter.chapterName].lessonsProgress.ContainsKey(lecture.lectureName))
                {
                    LessonProgress progress = courseProgress[course.courseName].chaptersProgress[chapter.chapterName].lessonsProgress[lecture.lectureName];
                    ProgressTracking.UpdateProgress(progress, lessonCard);
                }
                else
                {
                    ProgressTracking.UpdateProgress(new LessonProgress(), lessonCard);
                }

            }
            if (i < chapter.blocks.Count - 1)
            {
                Instantiate(blockDelimiterPrefab, courseParent);
            }
        }
    }
}
