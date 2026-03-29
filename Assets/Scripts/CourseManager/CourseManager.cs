using UnityEngine;
using System.IO;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

public class CourseManager : MonoBehaviour
{
    public static CourseManager Instance { get; private set; }

    private Dictionary<string, CourseMetaData> courses = new Dictionary<string, CourseMetaData>();
    private string coursesRootPath = "Courses"; // folder under StreamingAssets
    private string activeCourseId; // TODO: decide if store in field vs always use PlayerPrefs

    public event System.Action<string> OnActiveCourseChanged;

    // Initialize course manager as singleton and load active course
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Load courses indices
        LoadAllCoursesIndex();
        Debug.Log("Loaded " + courses.Count + " courses.");
        if (courses.Count == 0)
        {
            Debug.LogWarning("No courses found in " + coursesRootPath);
            return;
        }

        // After LoadAllCoursesIndex();
        activeCourseId = PlayerPrefs.GetString("ActiveCourseId", null);
        if (string.IsNullOrEmpty(activeCourseId) || !courses.ContainsKey(activeCourseId))
        {
            Debug.Log("Active course ID is null or not found, selecting first available course.");
            activeCourseId = courses.Keys.First();
            PlayerPrefs.SetString("ActiveCourseId", activeCourseId);
        }

        // Always call SetActiveCourse to trigger event and update UI
        SetActiveCourse(activeCourseId);

        DontDestroyOnLoad(gameObject);
    }

    // Load all course index files from StreamingAssets/Courses directory
    public void LoadAllCoursesIndex()
    {
        string coursesPath = Path.Combine(Application.streamingAssetsPath, coursesRootPath);
        if (!Directory.Exists(coursesPath))
        {
            Debug.LogError("Courses folder not found: " + coursesPath);
            return;
        }

        foreach (var courseDir in Directory.GetDirectories(coursesPath)) // TODO: remove when dropdown course switching implemented
        {
            string indexPath = Path.Combine(courseDir, "index.json");
            if (!File.Exists(indexPath)) continue;

            // Load course index
            string json = File.ReadAllText(indexPath);
            CourseMetaData course = JsonConvert.DeserializeObject<CourseMetaData>(json);

            // TODO: skip serialization if ID and path already set
            string oldId = course.id;
            course.EnsureId();
            course.Path = courseDir;
            string updatedJson = JsonConvert.SerializeObject(course, Formatting.Indented);
            File.WriteAllText(indexPath, updatedJson);

            courses[course.id] = course;

        }
    }

    // Set and persist the active course
    public void SetActiveCourse(string courseId)
    {
        activeCourseId = courseId;
        Debug.Log($"SetActiveCourse: Active course set to ({courseId})");
        PlayerPrefs.SetString("ActiveCourseId", courseId); // Persistence across app launches
        OnActiveCourseChanged?.Invoke(courseId);
    }

    // Get all loaded courses
    public Dictionary<string, CourseMetaData> AllCourses()
    {
        return courses;
    }

    // Get the ID of the currently active course
    public string GetActiveCourseId()
    {
        // TODO: decide if should return PlayerPrefs value or field value
        activeCourseId = PlayerPrefs.GetString("ActiveCourseId", null);
        if (activeCourseId == null)
        {
            Debug.LogWarning("No active course in Course Manager");
            activeCourseId = "fallbackCourse";
        }

        return activeCourseId;
    }

    // Get the currently active course object
    public CourseMetaData GetActiveCourse()
    {
        // TODO: consider if PlayerPrefs read is necessary here
        activeCourseId = PlayerPrefs.GetString("ActiveCourseId", null);
        return courses[activeCourseId];
    }
}
