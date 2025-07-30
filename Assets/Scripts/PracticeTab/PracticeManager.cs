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

    public GameObject lectureButtonPrefab;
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
        LoadAllCourses(coursesPath);
        practiceTabMessage.SetActive(practiceListParent.transform.childCount == 0);

        // TODO maybe eventually loading only selected course from the settings

    }

    void LoadAllCourses(string coursesPath)
    {
        foreach (var coursePath in Directory.GetDirectories(coursesPath))
        {
            string indexPath = Path.Combine(coursePath, "index.json");
            if (!File.Exists(indexPath)) continue;

            CourseIndex course = JsonConvert.DeserializeObject<CourseIndex>(File.ReadAllText(indexPath));
            LoadChapters(coursePath, course);
        }
    }

    void LoadChapters(string coursePath, CourseIndex course)
    {
        foreach (var chapterFolder in course.chapters)
        {
            string chapterPath = Path.Combine(coursePath, chapterFolder);
            string chapterIndexPath = Path.Combine(chapterPath, "index.json");
            if (!File.Exists(chapterIndexPath)) continue;

            ChapterIndex chapter = JsonConvert.DeserializeObject<ChapterIndex>(File.ReadAllText(chapterIndexPath));
            LoadBlocks(chapterPath, chapter);
        }
    }

    void LoadBlocks(string chapterPath, ChapterIndex chapter)
    {
        for (int i = 0; i < chapter.blocks.Count; i++)
        {
            string blockFolder = chapter.blocks[i];
            string blockPath = Path.Combine(chapterPath, blockFolder);
            string blockIndexPath = Path.Combine(blockPath, "index.json");

            if (!File.Exists(blockIndexPath)) continue;

            string json = File.ReadAllText(blockIndexPath);
            BlockIndex block = JsonConvert.DeserializeObject<BlockIndex>(json);

            ShowExercises(blockPath, block);
        }
    }

    void ShowExercises(string blockPath, BlockIndex block)
    {
        foreach (var exercise in block.practice)
        {
            GameObject btn = Instantiate(lectureButtonPrefab, practiceListParent.transform);
            btn.GetComponentInChildren<TMP_Text>().text = exercise.lectureName;

            string lectureJsonFullPath = Path.Combine(blockPath, exercise.jsonFileName);
            btn.GetComponent<Button>().onClick.AddListener(() => StartLecture(exercise, lectureJsonFullPath));
        }
    }

    void StartLecture(LectureMetaData lecture, string fullJsonPath)
    {
        Debug.Log($"Starting lecture: {lecture.lectureName} of type {lecture.lectureType} from {fullJsonPath}");

        // Save the file to load
        LectureSessionManager.jsonToLoad = fullJsonPath;

        // Load scene based on type
        switch (lecture.lectureType)
        {
            case "MathGuide":
                SceneManager.LoadScene("MathGuideScene");
                break;
            case "GuessWhat":
                SceneManager.LoadScene("GuessWhatScene");
                break;
            case "Platformer":
                SceneManager.LoadScene("PlatformerScene");
                break;
            case "PlaneLanding":
                SceneManager.LoadScene("PlaneLandingScene");
                break;
            case "CatchThemAll":
                SceneManager.LoadScene("CatchThemAllScene");
                break;
            default:
                Debug.LogError("Unknown lecture type: " + lecture.lectureType);
                break;
        }
    }
}
