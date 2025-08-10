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
    private string activeCourseId;

    public string ActiveCourseId
    {
        get
        {
            activeCourseId = PlayerPrefs.GetString("ActiveCourseId", null);
            if (activeCourseId == null)
            {
                Debug.LogWarning("No active course in Course Manager");
                activeCourseId = "fallbackCourse";
            }
            return activeCourseId;
        }
        private set
        {
            activeCourseId = value;
        }
    }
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
        LoadAllCoursesIndex();
        Debug.Log("Loaded " + courses.Count + " courses.");
        if (courses.Count == 0)
        {
            Debug.LogWarning("No courses found in " + coursesRootPath);
            return;
        }

        ActiveCourseId = PlayerPrefs.GetString("ActiveCourseId", null);
        if (ActiveCourseId == null)
        {
            Debug.LogWarning("Active course ID is null");
            ActiveCourseId = courses.Keys.FirstOrDefault(); // Set to the first course if no active course is set
            PlayerPrefs.SetString("ActiveCourseId", ActiveCourseId);
        }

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
        ActiveCourseId = courseId;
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

    public CourseIndex GetActiveCourse()
    {
        ActiveCourseId = PlayerPrefs.GetString("ActiveCourseId", null);
        return courses[ActiveCourseId];

    }
}
