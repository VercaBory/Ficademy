using System;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using TMPro;

public static class ProgressTracking
{
    private static string GetFilePath(string courseId)
    {
        return Path.Combine(Application.persistentDataPath, $"{courseId}_progress.json");
    }

    public static CourseProgress LoadProgress(string courseId)
    {
        string path = GetFilePath(courseId);
        if (!File.Exists(path))
        {
            Debug.Log($"Progress file not found for course '{courseId}', creating new.");
            return new CourseProgress
            {
                courseId = courseId,
                lastActive = DateTime.UtcNow.ToString("o")
            };
        }

        string json = File.ReadAllText(path);
        return JsonConvert.DeserializeObject<CourseProgress>(json) ?? new CourseProgress { courseId = courseId };
    }

    public static void SaveProgress(CourseProgress data)
    {
        string path = GetFilePath(data.courseId);
        string json = JsonConvert.SerializeObject(data, Formatting.Indented);
        File.WriteAllText(path, json);
        Debug.Log($"Saved progress for course '{data.courseId}' to {path}");
    }

    public static void UpdateProgress(ChapterProgress progress, GameObject chapterCard)
    {
        if (chapterCard == null)
        {
            Debug.LogWarning("Chapter card is null, cannot update progress.");
            return;
        }

        // Update chapter completion status
        Debug.LogWarning($"UpdateProgree for chapter not finished yet.");
        chapterCard.transform.Find("ProgressText").GetComponent<TMP_Text>().text = progress.completed ? "Completed" : "In Progress";
        chapterCard.transform.Find("ActionText").GetComponent<TMP_Text>().text = progress.completed ? "Review" : "Continue";
        // TODO also text "start" if not started

        // Compute percentage of completed lessons
        int totalLessons = progress.lessonsProgress.Count;
        int completedLessons = progress.completedLessons;
        float percentage = totalLessons > 0 ? (float)completedLessons / totalLessons * 100 : 0;
        Debug.Log($"Chapter '{progress.completed}' progress: {completedLessons}/{totalLessons} ({percentage:F2}%)");

        // Update status bar
        float width = chapterCard.transform.Find("ProgressBar").gameObject.GetComponent<RectTransform>().sizeDelta.x;
        GameObject progressRect = chapterCard.transform.Find("ProgressBar").gameObject;
        RectTransform rectTransform = progressRect.GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(percentage * width, rectTransform.sizeDelta.y);
    }

    public static void UpdateProgress(LessonProgress progress, GameObject lessonCard)
    {
        if (lessonCard == null) return;

        // Update chapter completion status
        //TODO find label? courseCard.GetComponentInChildren<TMP_Text>().text = progress.completed ? "Completed" : "In Progress";
        Debug.LogWarning($"Updated progress for chapters not implemented yet.");
    }
}
