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

    private Dictionary<string, List<ChapterMetaData>> cachedChapters = new Dictionary<string, List<ChapterMetaData>>();
    private Dictionary<string, BlockMetaData> cachedBlocks = new Dictionary<string, BlockMetaData>();
    private bool isCourseStructureReady = false;

    public event System.Action<string> OnActiveCourseChanged;
    public event Action OnCoursesLoaded;
    public event Action OnCourseStructureReady;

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

    // Set and persist the active course, then preload its full chapter/block structure
    public void SetActiveCourse(string courseId)
    {
        activeCourseId = courseId;
        isCourseStructureReady = false;
        Debug.Log($"SetActiveCourse: Active course set to ({courseId})");
        PlayerPrefs.SetString("ActiveCourseId", courseId); // Persistence across app launches
        OnActiveCourseChanged?.Invoke(courseId);
        StartCoroutine(PreloadActiveCourseStructure(courseId));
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

    // Whether chapter/block structure for the active course is cached and ready
    public bool IsCourseStructureReady => isCourseStructureReady;

    // Get cached chapter list for a course (null if not yet loaded)
    public List<ChapterMetaData> GetCachedChapters(string courseId)
    {
        cachedChapters.TryGetValue(courseId, out var list);
        return list;
    }

    // Get a cached block by its path key (null if not found)
    public BlockMetaData GetCachedBlock(string blockPath)
    {
        cachedBlocks.TryGetValue(blockPath, out var block);
        return block;
    }

    // Fetch all chapters and blocks for the given course and store them in the cache
    private IEnumerator PreloadActiveCourseStructure(string courseId)
    {
        if (!courses.ContainsKey(courseId)) yield break;

        CourseMetaData course = courses[courseId];
        List<ChapterMetaData> chapters = new List<ChapterMetaData>();

        foreach (var chapterFolder in course.chapters)
        {
            string rel = course.Path.Trim('/') + "/" + chapterFolder + "/index.json";
            string chapterJson = null;
            yield return ContentLoader.FetchJson(rel,
                (json) => { chapterJson = json; },
                (err) => { Debug.LogWarning($"Failed to preload chapter {chapterFolder}: {err}"); });

            if (string.IsNullOrEmpty(chapterJson)) continue;

            ChapterMetaData chapter = null;
            try { chapter = JsonConvert.DeserializeObject<ChapterMetaData>(chapterJson); }
            catch (Exception ex) { Debug.LogWarning("Failed to deserialize chapter: " + ex.Message); continue; }

            chapter.EnsureId();
            chapter.CourseID = courseId;
            chapter.Path = course.Path.Trim('/') + "/" + chapterFolder;
            chapters.Add(chapter);

            foreach (var blockFolder in chapter.blocks)
            {
                string blockRel = chapter.Path.Trim('/') + "/" + blockFolder + "/index.json";
                string blockJson = null;
                yield return ContentLoader.FetchJson(blockRel,
                    (json) => { blockJson = json; },
                    (err) => { Debug.LogWarning($"Failed to preload block {blockFolder}: {err}"); });

                if (string.IsNullOrEmpty(blockJson)) continue;

                BlockMetaData block = null;
                try { block = JsonConvert.DeserializeObject<BlockMetaData>(blockJson); }
                catch (Exception ex) { Debug.LogWarning("Failed to deserialize block: " + ex.Message); continue; }

                block.EnsureId();
                block.CourseID = courseId;
                block.ChapterID = chapter.id;
                block.Path = chapter.Path.Trim('/') + "/" + blockFolder;
                cachedBlocks[block.Path] = block;
            }
        }

        cachedChapters[courseId] = chapters;
        isCourseStructureReady = true;
        Debug.Log($"Course structure preloaded for {courseId}: {chapters.Count} chapters.");
        OnCourseStructureReady?.Invoke();
    }
}
