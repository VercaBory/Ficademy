using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using Unity.VisualScripting;

// Manages lecture and practice session state and progress tracking
// TODO: refactor - architecture should be simpler for content creators

public static class LectureSessionManager
{
    public static string jsonToLoad;
    public static LectureMetaData currentLectureData = null;
    private static bool isLecture = true;
    private static string chapterName = ""; // TODO: improve - get from chapter ID or include in LectureMetaData
    private static string blockName = ""; // TODO: improve

    // Store lecture context before loading scene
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

        LectureSessionManager.jsonToLoad = fullJsonPath;
        SetLectureContext(lecture, isLecture, chapterName, blockName);
        Logger.LogLectureOpened(lecture.id, lecture.name, lecture.lectureType.ToString());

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

    // Handle lecture completion and show congratulations screen
    public static void OnLectureCompleted()
    {
        Logger.LogLectureCompleted(currentLectureData.id, currentLectureData.name);
        UIManager.Instance.ShowCongratulationsScreen();
        // TODO: nice to have - set stars based on performance

        MarkCompleted();
    }

    // Mark exercise as completed and save progress
    public static void MarkCompleted()
    {
        if (currentLectureData.CourseID == null ||
            currentLectureData.ChapterID == null ||
            currentLectureData.BlockID == null ||
            currentLectureData.id == null)
        {
            Debug.LogWarning("Incomplete info about exercise ID. Cannot mark as completed.");
        }
        Debug.Log("Marking Lesson as Completed");
        var progress = ProgressTracking.LoadProgress(currentLectureData.CourseID);

        if (progress == null || !progress.chaptersProgress.ContainsKey(currentLectureData.ChapterID))
        {
            progress.chaptersProgress[currentLectureData.ChapterID] = new ChapterProgress();
        }

        ChapterProgress chapterProgress = progress.chaptersProgress[currentLectureData.ChapterID];

        ExerciseProgress exerciceProgress;
        if (isLecture)
        {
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

        if (!exerciceProgress.completed)
        {
            exerciceProgress.completed = true;
            if (isLecture)
            {
                chapterProgress.completedLessons++;
            }
        }
        exerciceProgress.lastVisited = System.DateTime.UtcNow.ToString("o");

        ProgressTracking.SaveProgress(progress);


    }
}