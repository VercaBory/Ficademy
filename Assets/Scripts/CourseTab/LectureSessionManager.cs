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
    private static bool isLecture = true; // states whether it is a lecture or practice

    public static string GetCurrentCourseID()
    {
        return courseID;
    }

    public static void SetLectureContext(string course, string chapter, string block, string lecture, bool isLecture)
    {
        courseID = course;
        chapterID = chapter;
        blockID = block;
        lectureID = lecture;
        LectureSessionManager.isLecture = isLecture;
        Debug.Log("Lecture context:" + ", " + course + ", " + chapter + ", " + block + ", " + lecture);
    }

    public static void StartExercise(LectureMetaData lecture, string fullJsonPath, bool isLecture = true)
    {
        Debug.Log($"Starting lecture: {lecture.name} of type {lecture.lectureType} from {fullJsonPath}");

        // Save the file to load
        LectureSessionManager.jsonToLoad = fullJsonPath;
        // Set context
        SetLectureContext(lecture.CourseID, lecture.ChapterID, lecture.BlockID, lecture.id, isLecture);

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
        // Show congratulation UI 
        UIManager.Instance.ShowCongratulationsScreen();
        // TODO nice to have: set stars

        // Save progress
        MarkCompleted();
    }

    public static void MarkCompleted()
    {
        if (courseID == null || chapterID == null || blockID == null || lectureID == null)
        {
            Debug.LogWarning("Uncomplete info about lesson identidication. Lesson cannot marked as completed.");
        }
        Debug.Log("Marking Lesson as Completed");
        // Load progress
        var progress = ProgressTracking.LoadProgress(courseID);

        // Ensure chapter exists
        if (progress == null || !progress.chaptersProgress.ContainsKey(chapterID))
        {
            progress.chaptersProgress[chapterID] = new ChapterProgress();
        }

        ChapterProgress chapterProgress = progress.chaptersProgress[chapterID];

        ExerciseProgress exerciceProgress;
        if (isLecture)
        {
            // Ensure lesson exists
            if (chapterProgress == null ||
                chapterProgress.lessonsProgress == null ||
                !chapterProgress.lessonsProgress.ContainsKey(lectureID))
            {
                chapterProgress.lessonsProgress[lectureID] = new ExerciseProgress();
            }

            exerciceProgress = chapterProgress.lessonsProgress[lectureID];
        }
        else
        {
            // Ensure practice exists
            if (chapterProgress == null ||
                chapterProgress.practiceProgress == null ||
                !chapterProgress.practiceProgress.ContainsKey(lectureID))
            {
                chapterProgress.practiceProgress[lectureID] = new ExerciseProgress();
            }

            exerciceProgress = chapterProgress.practiceProgress[lectureID];
        }

        if (exerciceProgress == null)
        {
            Debug.LogWarning("This should not happen (exerciceProgress == null).");
        }

        // Mark exercise as completed
        if (!exerciceProgress.completed)
        {
            exerciceProgress.completed = true;
            if (isLecture) // only lectures should be counted into completedLessons
            {
                chapterProgress.completedLessons++;
            }
        }
        exerciceProgress.lastVisited = System.DateTime.UtcNow.ToString("o"); // NOTE: we want UTC time!

        // Check if all lessons are completed
        /*if (chapterProgress.completedLessons == chapterProgress.lessonsProgress.Count)
        {
            if (!chapterProgress.completed)
            {
                chapterProgress.completed = true;
                progress.completedChapters++;
            }
        }*/

        // Save progress
        ProgressTracking.SaveProgress(progress);


    }
}