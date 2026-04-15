using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Linq;

public class CourseManager : MonoBehaviour
{
    public static CourseManager Instance { get; private set; }

    private Dictionary<string, CourseMetaData> courses = new Dictionary<string, CourseMetaData>();
    private string coursesRootPath = "Courses"; // folder under StreamingAssets
    private string activeCourseId; // TODO: decide if store in field vs always use PlayerPrefs

    public event System.Action<string> OnActiveCourseChanged;
    public event Action OnCoursesLoaded;

    // Initialize course manager as singleton and load active course
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Start loading course indices from remote URL
        StartCoroutine(LoadAllCoursesIndexCoroutine());
    }

    // Load all course index files from remote Courses folder using HTTP
    public IEnumerator LoadAllCoursesIndexCoroutine()
    {
        // Fetch top-level index.json which lists course folder names
        List<string> courseFolders = null;

        yield return ContentLoader.FetchJson("index.json",
            (json) => { courseFolders = JsonConvert.DeserializeObject<List<string>>(json); },
            (err) => { Debug.LogWarning("Failed to load courses index: " + err); });

        if (courseFolders == null || courseFolders.Count == 0)
        {
            Debug.LogWarning("No courses found at remote index.json");
            OnCoursesLoaded?.Invoke();
            yield break;
        }

        foreach (var folder in courseFolders)
        {
            string rel = folder.Trim() + "/index.json";
            string courseJson = null;
            yield return ContentLoader.FetchJson(rel,
                (json) => { courseJson = json; },
                (err) => { Debug.LogWarning($"Failed to load course index for {folder}: {err}"); });

            if (string.IsNullOrEmpty(courseJson))
            {
                Debug.LogWarning("Skipping course (empty index): " + folder);
                continue;
            }

            CourseMetaData course = null;
            try
            {
                course = JsonConvert.DeserializeObject<CourseMetaData>(courseJson);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("Failed to deserialize course index for " + folder + ": " + ex.Message);
                continue;
            }

            // Ensure ID and set remote path (folder name)
            course.EnsureId();
            course.Path = folder; // remote folder name; callers should treat Path as remote folder

            // NOTE: originally code wrote back the updated index.json to disk. Remote hosting is read-only for clients,
            // so we do not attempt to write to the remote index file here.

            courses[course.id] = course;
        }

        Debug.Log("Loaded " + courses.Count + " courses.");

        // Determine active course after loading
        activeCourseId = PlayerPrefs.GetString("ActiveCourseId", null);
        if (string.IsNullOrEmpty(activeCourseId) || !courses.ContainsKey(activeCourseId))
        {
            Debug.Log("Active course ID is null or not found, selecting first available course.");
            activeCourseId = courses.Keys.FirstOrDefault();
            if (!string.IsNullOrEmpty(activeCourseId)) PlayerPrefs.SetString("ActiveCourseId", activeCourseId);
        }

        if (!string.IsNullOrEmpty(activeCourseId))
        {
            SetActiveCourse(activeCourseId);
        }

        OnCoursesLoaded?.Invoke();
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
