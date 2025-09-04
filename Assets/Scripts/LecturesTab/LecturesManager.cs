using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;

public class LecturesManager : MonoBehaviour
{
    public string coursesRootPath = "Courses"; // folder under StreamingAssets
    public Transform courseParent;
    public GameObject lessonCardPrefab;
    public GameObject blockDelimiterPrefab;
    public GameObject courseGridPrefab;
    public GameObject backButton;

    private CourseIndex currentCourse;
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

    /*void LoadCourses()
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

            // Add course 
            loadedCourses.Add((courseDir, course));

            // Load course progress
            CourseProgress progress = ProgressTracking.LoadProgress(course.id);
            courseProgress[course.id] = progress;

            // Create button
            GameObject courseCard = Instantiate(lessonCardPrefab, courseList.transform);
            courseCard.transform.Find("LessonName").GetComponent<TMP_Text>().text = course.name;
            courseCard.transform.Find("Description").GetComponent<TMP_Text>().text = course.description;
            courseCard.GetComponent<Button>().onClick.AddListener(() =>
            {
                currentCourse = course;
                LoadCourse(course);
            });
            ProgressTracking.HideProgressBar(courseCard);
        }
    }*/

    void LoadCourse(CourseIndex course)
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
            string chapterIndexPath = Path.Combine(chapterPath, "index.json");
            if (!File.Exists(chapterIndexPath)) continue;
            string json = File.ReadAllText(chapterIndexPath);
            ChapterIndex chapter = JsonConvert.DeserializeObject<ChapterIndex>(json);

            // If a new ID was generated, persist it, otherwise generate a new id
            string oldChapterId = chapter.id;
            chapter.EnsureId();
            if (string.IsNullOrEmpty(oldChapterId) && !string.IsNullOrEmpty(chapter.id))
            {
                string updatedJson = JsonConvert.SerializeObject(chapter, Formatting.Indented);
                File.WriteAllText(chapterIndexPath, updatedJson);
            }

            // Set private fields
            chapter.CourseID = course.id;
            chapter.Path = chapterPath;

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
    void ShowLectures(ChapterIndex chapter)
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
            string blockIndexPath = Path.Combine(blockPath, "index.json");
            if (!File.Exists(blockIndexPath)) continue;
            string json = File.ReadAllText(blockIndexPath);
            BlockIndex block = JsonConvert.DeserializeObject<BlockIndex>(json);

            // If a new ID was generated, persist it, otherwise generate a new id
            string oldBlockID = block.id;
            block.EnsureId();
            bool needsUpdate = false;
            if (string.IsNullOrEmpty(oldBlockID) && !string.IsNullOrEmpty(block.id))
            {
                needsUpdate = true;
                // string updatedJson = JsonConvert.SerializeObject(block, Formatting.Indented);
                // File.WriteAllText(blockIndexPath, updatedJson);
            }

            // Set private fields
            block.CourseID = chapter.CourseID;
            block.ChapterID = chapter.id;
            block.Path = blockPath;

            // Create course list
            GameObject courseList = Instantiate(courseGridPrefab, courseParent);

            foreach (var lecture in block.lectures)
            {
                // If a new ID was generated, persist it, otherwise generate a new id
                string oldLectureID = lecture.id;
                lecture.EnsureId();
                if (string.IsNullOrEmpty(oldLectureID) && !string.IsNullOrEmpty(lecture.id))
                {
                    needsUpdate = true;
                }

                // Set private fields
                lecture.CourseID = block.CourseID;
                lecture.ChapterID = block.ChapterID;
                lecture.BlockID = block.id;
                // TODO? lecture.Path = 

                // Load json
                GameObject lessonCard = Instantiate(lessonCardPrefab, courseList.transform);
                lessonCard.transform.Find("LessonName").GetComponent<TMP_Text>().text = lecture.name;
                string lectureJsonFullPath = Path.Combine(block.Path, lecture.jsonFileName);
                lessonCard.GetComponent<Button>().onClick.AddListener(() => LectureSessionManager.StartExercise(lecture, lectureJsonFullPath, isLecture: true));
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

            if (needsUpdate)
            {
                string updatedJson = JsonConvert.SerializeObject(block, Formatting.Indented);
                File.WriteAllText(blockIndexPath, updatedJson);
            }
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
