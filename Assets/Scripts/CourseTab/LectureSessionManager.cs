using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using Unity.VisualScripting;

public static class LectureSessionManager
{
    public static string jsonToLoad;

    private static string courseID;
    private static string chapterID;
    private static string blockID;
    private static string lectureID;

    public static void SetLectureContext(string course, string chapter, string block, string lecture)
    {
        courseID = course;
        chapterID = chapter;
        blockID = block;
        lectureID = lecture;
        Debug.Log("Lecture context:" + ", " + course + ", " + chapter + ", " + block + ", " + lecture);
    }

    public static void StartLecture(LectureMetaData lecture, string fullJsonPath)
    {
        Debug.Log($"Starting lecture: {lecture.name} of type {lecture.lectureType} from {fullJsonPath}");

        // Save the file to load
        LectureSessionManager.jsonToLoad = fullJsonPath;
        // Set context
        SetLectureContext(lecture.CourseID, lecture.ChapterID, lecture.BlockID, lecture.id);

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


    public static void OnLectureCompleted()
    {
        // Show congratulation UI (implement this as needed, e.g., enable a Canvas, etc.)
        // Example: UIManager.Instance.ShowCongratulationsScreen();

        // Save progress
        MarkLessonCompleted();
    }

    public static void MarkLessonCompleted()
    {
        if (courseID == null || chapterID == null || blockID == null || lectureID == null)
        {
            Debug.LogWarning("Uncomplete info about lesson identidication. Lesson cannot marked as completed.");
        }
        Debug.Log("WIP Marking Lesson as Completed");
        // Load progress
        var progress = ProgressTracking.LoadProgress(courseID);

        // Ensure chapter exists
        if (progress == null || !progress.chaptersProgress.ContainsKey(chapterID))
        {
            progress.chaptersProgress[chapterID] = new ChapterProgress();
        }

        var chapterProgress = progress.chaptersProgress[chapterID];

        // Ensure lesson exists
        if (chapterProgress == null ||
            chapterProgress.lessonsProgress == null ||
            !chapterProgress.lessonsProgress.ContainsKey(lectureID))
        {
            chapterProgress.lessonsProgress[lectureID] = new LessonProgress();
        }

        var lessonProgress = chapterProgress.lessonsProgress[lectureID];

        // Mark lesson as completed
        if (!lessonProgress.completed)
        {
            lessonProgress.completed = true;
            chapterProgress.completedLessons++;
        }
        lessonProgress.lastVisited = System.DateTime.UtcNow.ToString("o");

        // Check if all lessons are completed
        if (chapterProgress.completedLessons == chapterProgress.lessonsProgress.Count)
        {
            if (!chapterProgress.completed)
            {
                chapterProgress.completed = true;
                progress.completedChapters++;
            }
        }

        // Save progress
        ProgressTracking.SaveProgress(progress);


    }
}