using UnityEngine;
using System.IO;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

public class CourseManager : MonoBehaviour
{
    public static CourseManager Instance { get; private set; }

    private Dictionary<string, CourseIndex> courses = new Dictionary<string, CourseIndex>();
    private string coursesRootPath = "Courses"; // folder under StreamingAssets
    private string activeCourseId; // TODO chceme toto, nebo jen na zacatku ulozit do palyer prefs a pak uz jen cist z prefs?

    // maybe? public event System.Action<Dictionary<string, CourseIndex>> OnCoursesLoaded;
    public event System.Action<string> OnActiveCourseChanged;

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

        // maybe OnCoursesLoaded?.Invoke(courses);

        DontDestroyOnLoad(gameObject);
    }

    public void LoadAllCoursesIndex()
    {
        string coursesPath = Path.Combine(Application.streamingAssetsPath, coursesRootPath);
        if (!Directory.Exists(coursesPath))
        {
            Debug.LogError("Courses folder not found: " + coursesPath);
            return;
        }

        foreach (var courseDir in Directory.GetDirectories(coursesPath)) // TODO remove when implemented courses switching through dropdown
        {
            string indexPath = Path.Combine(courseDir, "index.json");
            if (!File.Exists(indexPath)) continue;

            // Load course index
            string json = File.ReadAllText(indexPath);
            CourseIndex course = JsonConvert.DeserializeObject<CourseIndex>(json);

            // If a new ID was generated, persist it, otherwise generate a new id
            string oldId = course.id;
            course.EnsureId();
            if (string.IsNullOrEmpty(oldId) && !string.IsNullOrEmpty(course.id))
            {
                string updatedJson = JsonConvert.SerializeObject(course, Formatting.Indented);
                File.WriteAllText(indexPath, updatedJson);
            }

            // Set course path
            course.Path = courseDir;

            courses[course.id] = course;

        }
    }

    public void SetActiveCourse(string courseId)
    {
        activeCourseId = courseId;
        Debug.Log($"SetActiveCourse: Active course set to ({courseId})");
        PlayerPrefs.SetString("ActiveCourseId", courseId); // Persistence across app launches
        OnActiveCourseChanged?.Invoke(courseId);
    }

    /*public void LoadActiveCourse()
    {
        ActiveCourseId = PlayerPrefs.GetString("ActiveCourseId", null);
        ActiveCourseName = PlayerPrefs.GetString("ActiveCourseName", null);
    }*/

    public Dictionary<string, CourseIndex> AllCourses()
    {
        return courses;
    }

    public string GetActiveCourseId()
    {
        // TODO ma to vracet to co je v PlayerPrefs nebo rovnou activeCourseId?
        activeCourseId = PlayerPrefs.GetString("ActiveCourseId", null);
        if (activeCourseId == null)
        {
            Debug.LogWarning("No active course in Course Manager");
            activeCourseId = "fallbackCourse";
        }

        return activeCourseId;
    }

    public CourseIndex GetActiveCourse()
    {
        activeCourseId = PlayerPrefs.GetString("ActiveCourseId", null); // TODO ma tady byt toto?
        return courses[activeCourseId];

    }
}
