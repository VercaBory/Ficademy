using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;

[Serializable]
public class EventLog
{
    public string timestamp;   // UTC timestamp
    public string eventType;   // e.g. "LectureOpened", "StepShown"
    public string details;     // Free-form message or data
}

public static class Logger
{
    private static string logsFolderName = "Logs"; // folder under persistentDataPath for writable logs
    private static string logFilePath = Path.Combine(Application.persistentDataPath, logsFolderName, "student_log.json");
    private static List<EventLog> logs = new List<EventLog>();
    static Logger()
    {
        LoadLogs();
    }

    private static void LoadLogs()
    {
        if (File.Exists(logFilePath))
        {
            try
            {
                string json = File.ReadAllText(logFilePath);
                logs = JsonConvert.DeserializeObject<List<EventLog>>(json) ?? new List<EventLog>();
            }
            catch (Exception e)
            {
                Debug.LogWarning("Failed to load logs, starting fresh: " + e.Message);
                logs = new List<EventLog>();
            }
        }
    }

    private static void SaveLogs()
    {
        string json = JsonConvert.SerializeObject(logs, Formatting.Indented);
        // Writing logs to StreamingAssets is disabled for remote content.
        // File.WriteAllText(logFilePath, json);
        Debug.Log("Logger SaveLogs skipped (write disabled): " + logFilePath);
    }

    private static void Write(string eventType, string details)
    {
        var entry = new EventLog
        {
            timestamp = DateTime.UtcNow.ToString("o"), // ISO 8601 UTC
            eventType = eventType,
            details = details
        };

        logs.Add(entry);
        SaveLogs();
    }

    // === Public log methods ===
    public static void LogCourseChanged(string courseId, string courseName)
    {
        Write("CourseChanged", $"ID: {courseId}, Name: {courseName}");
    }

    public static void LogLectureOpened(string lectureId, string lectureName, string lectureType)
    {
        Write("LectureOpened", $"ID: {lectureId}, Name: {lectureName}, Type: {lectureType}");
    }

    public static void LogLectureCompleted(string lectureId, string lectureName)
    {
        Write("LectureCompleted", $"ID: {lectureId}, Name: {lectureName}");
    }

    public static void LogHomeTabClicked()
    {
        Write("HomeTabClicked", "User clicked on home tab");
    }

    public static void LogLectureTabClicked()
    {
        Write("LectureTabClicked", "User clicked on Lectures tab");
    }

    public static void LogPracticeTabClicked()
    {
        Write("PracticeTabClicked", "User clicked on practice tab");
    }

    public static void LogFactSheetTabClicked()
    {
        Write("FactSheetTabClicked", "User clicked on fact sheet tab");
    }

    // === Inside lecture logs ===
    public static void LogStepShown(string text, string contentType = "", string interaction = "")
    {
        if (contentType == "" && interaction == "")
        {
            Write("StepShown", $"Message: {text}");
        }
        else
        {
            Write("StepShown", $"Message: {text}, ContentType: {contentType}, Interaction: {interaction}");
        }
    }

    public static void LogAnswerClicked(string buttonText, bool isCorrect)
    {
        Write("AnswerClicked", $"Button: {buttonText}, Correct: {isCorrect}");
    }

    public static void LogConfirmedButtonClicked()
    {
        Write("ConfirmedButtonClicked", "User clicked Confirm button");
    }

    public static void LogFlashcardShown(string frontText, string backText)
    {
        Write("FlashcardShown", $"Front: {frontText}, Back: {backText}");
    }

    public static void LogFlashcardResponse(string response) // response: "Know", "DontKnow", "NotSure"
    {
        Write("FlashcardResponse", response);
    }

    public static void LogPairMatched(string leftText, string rightText, bool isCorrect)
    {
        Write("PairMatched", $"Left: {leftText}, Right: {rightText}, Correct: {isCorrect}");
    }

    public static void LogGuessWhatTermChosen(string term)
    {
        Write("GuessWhatTermChosen", $"Term: {term}");
    }

    public static void LogFactSaved(string text1, string text2, Speaker speaker)
    {
        Write("FactSaved", $"Text1: {text1}, Text2: {text2}, Speaker: {speaker}");
    }
}
