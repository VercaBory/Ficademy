using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using Unity.VisualScripting;

// This class manages the current lecture session state


// TODO: refactor this, it's not up to date anymore and it's too messy 
// Overall thought for future refactor: the course and lecture managment should be simpler for the content creators
// and more robust. Would be great to at least allow them to create courses and load the lectures/practices within the app.

public static class LectureSessionManager
{
    public static string jsonToLoad;
    public static LectureMetaData currentLectureData = null;
    private static bool isLecture = true; // states whether it is a lecture or practice
    private static string chapterName = ""; // TODO do this better: get chapter name from chapter ID or make it part of LectureMetaData
    private static string blockName = ""; // TODO do this better

    public static void SetLectureContext(LectureMetaData lecture, bool isLecture, string chapterName = "", string blockName = "")
    {
        currentLectureData = lecture;
        LectureSessionManager.isLecture = isLecture;
        LectureSessionManager.chapterName = chapterName;
        LectureSessionManager.blockName = blockName;
        Debug.Log("Chapter name: " + chapterName);
    }

    public static LectureMetaData GetCurrentLectureData()
    {
        return currentLectureData;
    }

    public static string GetCurrentChapterName()
    {
        return chapterName;
    }

    public static string GetCurrentBlockName()
    {
        return blockName;
    }

    public static void StartExercise(LectureMetaData lecture, string fullJsonPath, bool isLecture = true, string chapterName = "", string blockName = "")
    {
        Debug.Log($"Starting lecture: {lecture.name} of type {lecture.lectureType} from {fullJsonPath}");

        // Save the file to load
        LectureSessionManager.jsonToLoad = fullJsonPath;
        // Set context
        SetLectureContext(lecture, isLecture, chapterName, blockName);
        Logger.LogLectureOpened(lecture.id, lecture.name, lecture.lectureType.ToString());

        // Load scene based on type
        switch (lecture.lectureType)
        {
            case LectureType.MathGuide:
                SceneManager.LoadScene("MathGuideScene");
                break;
            case LectureType.GuessWhat:
                SceneManager.LoadScene("GuessWhatScene");
                break;
            case LectureType.Platformer:
                SceneManager.LoadScene("PlatformerScene");
                break;
            case LectureType.PlaneLanding:
                SceneManager.LoadScene("PlaneLandingScene");
                break;
            case LectureType.CatchThemAll:
                SceneManager.LoadScene("CatchThemAllScene");
                break;
            default:
                Debug.LogError("Unknown lecture type: " + lecture.lectureType);
                break;
        }
    }


    public static void OnLectureCompleted()
    {
        Logger.LogLectureCompleted(currentLectureData.id, currentLectureData.name);
        // Show congratulation UI 
        UIManager.Instance.ShowCongratulationsScreen();
        // TODO nice to have: set stars

        // Save progress
        MarkCompleted();
    }

    public static void MarkCompleted()
    {
        if (currentLectureData.CourseID == null ||
            currentLectureData.ChapterID == null ||
            currentLectureData.BlockID == null ||
            currentLectureData.id == null)
        {
            Debug.LogWarning("Uncomplete info about lesson identidication. Lesson cannot marked as completed.");
        }
        Debug.Log("Marking Lesson as Completed");
        // Load progress
        var progress = ProgressTracking.LoadProgress(currentLectureData.CourseID);

        // Ensure chapter exists
        if (progress == null || !progress.chaptersProgress.ContainsKey(currentLectureData.ChapterID))
        {
            progress.chaptersProgress[currentLectureData.ChapterID] = new ChapterProgress();
        }

        ChapterProgress chapterProgress = progress.chaptersProgress[currentLectureData.ChapterID];

        ExerciseProgress exerciceProgress;
        if (isLecture)
        {
            // Ensure lesson exists
            if (chapterProgress == null ||
                chapterProgress.lessonsProgress == null ||
                !chapterProgress.lessonsProgress.ContainsKey(currentLectureData.id))
            {
                chapterProgress.lessonsProgress[currentLectureData.id] = new ExerciseProgress();
            }

            exerciceProgress = chapterProgress.lessonsProgress[currentLectureData.id];
        }
        else
        {
            // Ensure practice exists
            if (chapterProgress == null ||
                chapterProgress.practiceProgress == null ||
                !chapterProgress.practiceProgress.ContainsKey(currentLectureData.id))
            {
                chapterProgress.practiceProgress[currentLectureData.id] = new ExerciseProgress();
            }

            exerciceProgress = chapterProgress.practiceProgress[currentLectureData.id];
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