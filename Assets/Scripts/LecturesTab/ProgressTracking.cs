using System;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using TMPro;

public static class ProgressTracking
{
    private static string progressRootPath = "Progress";

    // Get path to progress file for a course
    private static string GetFilePath(string courseId)
    {
        // Store progress in a writable persistent data folder instead of StreamingAssets
        return Path.Combine(Application.persistentDataPath, progressRootPath, $"{courseId}_progress.json");
    }

    // Load course progress from file or create new if not found
    public static CourseProgress LoadProgress(string courseId)
    {
        string path = GetFilePath(courseId);
        if (!File.Exists(path))
        {
            Debug.Log($"Progress file not found for course '{courseId}', creating new.");
            return new CourseProgress
            {
                courseId = courseId,
            };
        }

        string json = File.ReadAllText(path);
        return JsonConvert.DeserializeObject<CourseProgress>(json) ?? new CourseProgress { courseId = courseId };
    }

    // Save course progress to file
    public static void SaveProgress(CourseProgress data)
    {
        string path = GetFilePath(data.courseId);
        string json = JsonConvert.SerializeObject(data, Formatting.Indented);
        // File.WriteAllText(path, json); // Disabled: do not write progress to StreamingAssets (remote)
        Debug.Log($"SaveProgress skipped (write disabled) for course '{data.courseId}' to {path}");
    }

    // Update chapter card UI with progress information
    public static void UpdateCard(ChapterProgress progress, GameObject chapterCard)
    {
        if (chapterCard == null)
        {
            Debug.LogWarning("Chapter card is null, cannot update progress.");
            return;
        }

        // Compute percentage of completed lessons
        int totalLessons = progress.totalLessons;
        int completedLessons = progress.completedLessons;
        float percentage = totalLessons > 0 ? (float)completedLessons / totalLessons * 1 : 0;

        // Update status bar
        float width = chapterCard.transform.Find("ProgressBarFull").gameObject.GetComponent<RectTransform>().sizeDelta.x;
        GameObject progressRect = chapterCard.transform.Find("ProgressBar").gameObject;
        RectTransform rectTransform = progressRect.GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(percentage * width, rectTransform.sizeDelta.y);

        // Update chapter completion status
        if (percentage == 0)
        {
            chapterCard.transform.Find("ProgressText").GetComponent<TMP_Text>().text = "";
            chapterCard.transform.Find("ActionText").GetComponent<TMP_Text>().text = "Explore";
        }
        else if (percentage == 1)
        {
            chapterCard.transform.Find("ProgressText").GetComponent<TMP_Text>().text = "Done";
            chapterCard.transform.Find("ActionText").GetComponent<TMP_Text>().text = "Repeat";
        }
        else
        {
            chapterCard.transform.Find("ProgressText").GetComponent<TMP_Text>().text = "In Progress";
            chapterCard.transform.Find("ActionText").GetComponent<TMP_Text>().text = "Continue";
        }
    }

    public static void UpdateCard(ExerciseProgress progress, GameObject lessonCard)
    {
        if (lessonCard == null)
        {
            Debug.LogWarning("Lesson Card is null!");
            return;
        }

        // Update status bar
        float width = lessonCard.transform.Find("ProgressBarFull").gameObject.GetComponent<RectTransform>().sizeDelta.x;
        GameObject progressRect = lessonCard.transform.Find("ProgressBar").gameObject;
        RectTransform rectTransform = progressRect.GetComponent<RectTransform>();
        int percentage = progress.completed ? 1 : 0;
        rectTransform.sizeDelta = new Vector2(percentage * width, rectTransform.sizeDelta.y);

        // Update chapter completion status
        if (progress.completed)
        {
            lessonCard.transform.Find("ProgressText").GetComponent<TMP_Text>().text = "Done";
            lessonCard.transform.Find("ActionText").GetComponent<TMP_Text>().text = "Repeat";
        }
        else
        {
            lessonCard.transform.Find("ProgressText").GetComponent<TMP_Text>().text = "";
            lessonCard.transform.Find("ActionText").GetComponent<TMP_Text>().text = "Start";
        }
    }

    public static void HideProgressBar(GameObject chapterCard)
    {
        if (chapterCard == null)
        {
            Debug.LogWarning("Chapter card is null, cannot update.");
            return;
        }

        // Hide status bar
        chapterCard.transform.Find("ProgressBarFull").gameObject.SetActive(false);
        chapterCard.transform.Find("ProgressBar").gameObject.SetActive(false);

        // Set text
        chapterCard.transform.Find("ProgressText").GetComponent<TMP_Text>().text = "";
        chapterCard.transform.Find("ActionText").GetComponent<TMP_Text>().text = "Enter";
    }
}
