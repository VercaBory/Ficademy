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

    public GameObject courseButtonPrefab;
    public GameObject chapterButtonPrefab;
    public GameObject lectureButtonPrefab;
    public GameObject blockDelimiterPrefab;
    public GameObject courseListParent;
    public GameObject lectureListParent;
    public GameObject backButton;

    private List<(string path, CourseIndex course)> loadedCourses = new();

    void Start()
    {
        backButton.SetActive(false);
        LoadCourses();
    }

    void LoadCourses()
    {
        courseListParent.SetActive(true);
        lectureListParent.SetActive(false);
        backButton.SetActive(false);

        // Clear UI
        foreach (Transform child in courseListParent.transform)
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

        foreach (var courseDir in Directory.GetDirectories(coursesPath))
        {
            string indexPath = Path.Combine(courseDir, "index.json");
            if (!File.Exists(indexPath)) continue;

            string json = File.ReadAllText(indexPath);
            CourseIndex course = JsonConvert.DeserializeObject<CourseIndex>(json);
            loadedCourses.Add((courseDir, course));

            // Create button
            GameObject btn = Instantiate(courseButtonPrefab, courseListParent.transform);
            btn.GetComponentInChildren<TMP_Text>().text = course.courseName;
            btn.GetComponent<Button>().onClick.AddListener(() => ShowChapters(courseDir, course));
        }
    }

    void ShowChapters(string coursePath, CourseIndex course)
    {
        courseListParent.SetActive(true);
        lectureListParent.SetActive(false);

        foreach (Transform child in courseListParent.transform)
        {
            Destroy(child.gameObject);
        }

        // Show back button and assign event
        backButton.SetActive(true);
        backButton.GetComponent<Button>().onClick.RemoveAllListeners();
        backButton.GetComponent<Button>().onClick.AddListener(() => LoadCourses());

        foreach (var chapterFolder in course.chapters)
        {
            string chapterPath = Path.Combine(coursePath, chapterFolder);
            string chapterIndexPath = Path.Combine(chapterPath, "index.json");
            if (!File.Exists(chapterIndexPath)) continue;

            string json = File.ReadAllText(chapterIndexPath);
            ChapterIndex chapter = JsonConvert.DeserializeObject<ChapterIndex>(json);

            GameObject btn = Instantiate(chapterButtonPrefab, courseListParent.transform);
            btn.GetComponentInChildren<TMP_Text>().text = chapter.chapterName;
            btn.GetComponent<Button>().onClick.AddListener(() => ShowLectures(chapterPath, chapter, coursePath));
        }
    }

    void ShowLectures(string chapterPath, ChapterIndex chapter, string coursePath)
    {
        courseListParent.SetActive(false);
        lectureListParent.SetActive(true);

        foreach (Transform child in lectureListParent.transform)
        {
            Destroy(child.gameObject);
        }

        // Show back button and assign event
        backButton.SetActive(true);
        backButton.GetComponent<Button>().onClick.RemoveAllListeners();
        backButton.GetComponent<Button>().onClick.AddListener(() => ShowChapters(coursePath, loadedCourses.Find(c => c.path == coursePath).course));

        for (int i = 0; i < chapter.blocks.Count; i++)
        {
            string blockFolder = chapter.blocks[i];
            string blockPath = Path.Combine(chapterPath, blockFolder);
            string blockIndexPath = Path.Combine(blockPath, "index.json");

            if (!File.Exists(blockIndexPath)) continue;

            string json = File.ReadAllText(blockIndexPath);
            BlockIndex block = JsonConvert.DeserializeObject<BlockIndex>(json);

            foreach (var lecture in block.lectures)
            {
                GameObject btn = Instantiate(lectureButtonPrefab, lectureListParent.transform);
                btn.GetComponentInChildren<TMP_Text>().text = lecture.lectureName;

                string lectureJsonFullPath = Path.Combine(blockPath, lecture.jsonFileName);
                btn.GetComponent<Button>().onClick.AddListener(() => LectureSessionManager.StartLecture(lecture, lectureJsonFullPath));
            }
            if (i < chapter.blocks.Count - 1)
            {
                Instantiate(blockDelimiterPrefab, lectureListParent.transform);
            }
        }
    }
}
