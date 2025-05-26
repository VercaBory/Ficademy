using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;

[System.Serializable]
public class CoursesListWrapper
{
    public List<CourseFolder> courseFolders;
}

[System.Serializable]
public class CourseFolder
{
    public string name;
    public string path;
}

[System.Serializable]
public class CourseData
{
    public string courseName;
    public List<ChapterData> chapters;
}

[System.Serializable]
public class ChapterData
{
    public string chapterName;
    public string folderName;
    public List<BlockData> blocks;
}

[System.Serializable]
public class BlockData
{
    public string blockName;
    public string folderName;

    public List<LectureMetaData> lectures;
}

[System.Serializable]
public class LectureMetaData
{
    //public string lectureId; // TODO maybe generate unique IDs for lectures
    public string lectureName;
    public string jsonFileName;

    public string lectureType; // CatchThemAll, MathGuide, PlaneLanding, GuessWhat, Platformer
}

public class CourseManager : MonoBehaviour
{

    public string coursesListPath = "Courses/CoursesList";

    public GameObject courseButtonPrefab;
    public GameObject chapterButtonPrefab;
    public GameObject lectureButtonPrefab;
    public GameObject blockDelimiterPrefab;
    public GameObject courseListParent;
    public GameObject lectureListParent;
    private List<CourseData> loadedCourses = new();

    public GameObject backButton;


    void Start()
    {
        Debug.Log("CourseManager started");
        backButton.SetActive(false);
        LoadCourses();
    }

    void LoadCourses()
    {
        courseListParent.SetActive(true);
        lectureListParent.SetActive(false);

        // Clear UI
        foreach (Transform child in courseListParent.transform)
        {
            Destroy(child.gameObject);
        }

        loadedCourses.Clear();
        backButton.SetActive(false);

        // Load CoursesList.json
        string path = Path.Combine(Application.streamingAssetsPath, coursesListPath + ".json");
        string json = File.ReadAllText(path);
        var list = JsonUtility.FromJson<CoursesListWrapper>(json);

        foreach (var courseFolder in list.courseFolders)
        {
            Debug.Log($"Loading course: {courseFolder.name} from {courseFolder.path}");
            // Load structure.json for each course
            string structurePath = Path.Combine(Application.streamingAssetsPath, courseFolder.path, "structure.json");
            if (!File.Exists(structurePath))
            {
                Debug.LogError($"Structure file not found: {structurePath}");
                continue;
            }

            string structureJson = File.ReadAllText(structurePath);
            CourseData course = JsonUtility.FromJson<CourseData>(structureJson);
            loadedCourses.Add(course);

            // Create button
            GameObject btn = Instantiate(courseButtonPrefab, courseListParent.transform);
            if (btn == null)
            {
                Debug.LogError("Failed to instantiate course button prefab.");
                continue;
            }
            else
            {
                Debug.Log("Course button prefab instantiated successfully.");
            }
            btn.GetComponentInChildren<TMP_Text>().text = course.courseName;
            btn.GetComponent<Button>().onClick.AddListener(() => ShowChapters(course));
        }
    }

    void ShowChapters(CourseData course)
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


        foreach (var chapter in course.chapters)
        {
            GameObject btn = Instantiate(chapterButtonPrefab, courseListParent.transform);
            btn.GetComponentInChildren<TMP_Text>().text = chapter.chapterName;
            btn.GetComponent<Button>().onClick.AddListener(() => ShowLectures(chapter, course));
        }
    }

    void ShowLectures(ChapterData chapter, CourseData course)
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
        backButton.GetComponent<Button>().onClick.AddListener(() => ShowChapters(course));


        for (int i = 0; i < chapter.blocks.Count; i++)
        {
            var block = chapter.blocks[i];
            foreach (var lecture in block.lectures)
            {
                GameObject btn = Instantiate(lectureButtonPrefab, lectureListParent.transform);
                btn.GetComponentInChildren<TMP_Text>().text = lecture.lectureName;
                // TODO: Add your lecture start logic here, e.g. btn.GetComponent<Button>().onClick.AddListener(() => StartLecture(lecture));
                btn.GetComponent<Button>().onClick.AddListener(() => StartLecture(lecture));
            }
            if (i < chapter.blocks.Count - 1)
            {
                Instantiate(blockDelimiterPrefab, lectureListParent.transform);
            }
        }
    }

    void StartLecture(LectureMetaData lecture)
    {
        Debug.Log($"Starting lecture: {lecture.lectureName} of type {lecture.lectureType} from {lecture.jsonFileName}");

        // Save the file to load
        LectureSessionManager.jsonToLoad = lecture.jsonFileName;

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
            // Add other minigame scenes here
            default:
                Debug.LogError("Unknown lecture type: " + lecture.lectureType);
                break;
        }
    }


}
