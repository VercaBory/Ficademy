using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json;

public class FactSheetManager : MonoBehaviour
{
    public Transform factsParent; // Assign in inspector: parent for displaying facts
    public GameObject teacherFactPrefab;
    public GameObject assistantFactPrefab;
    private string factsheetRootPath = "FactSheets";
    private string courseId = "defaultCourse";
    public GameObject noFactsMessage; // message to show when factsheet tab is empty



    void Awake()
    {
        if (factsParent != null)
        {
            Debug.Log("Showing facts");
            DisplayFacts();
        }

        CourseManager.Instance.OnActiveCourseChanged += OnActiveCourseChanged;
    }

    private string GetFactsheetPath()
    {
        courseId = CourseManager.Instance.GetActiveCourseId();
        if (string.IsNullOrEmpty(courseId))
        {
            Debug.LogWarning("Active course ID is null or empty, using default course ID.");
            courseId = "fallbackCourse"; // Fallback to a fallback course ID
        }
        // Store factsheets in persistentDataPath so they can be written/read at runtime
        return Path.Combine(Application.persistentDataPath, factsheetRootPath, $"{courseId}_factsheet.json");
    }

    public void SaveFact(string text1, string text2, Speaker speaker)
    {
        Logger.LogFactSaved(text1, text2, speaker);
        string path = GetFactsheetPath();
        FactSheet factSheet;

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            factSheet = JsonUtility.FromJson<FactSheet>(json);
            if (factSheet.facts == null)
            {
                factSheet.facts = new List<FactEntry>();
            }
        }
        else
        {
            // Directory.CreateDirectory(Path.Combine(Application.streamingAssetsPath, factsheetRootPath));
            // Creating directories/writing facts to StreamingAssets is disabled for remote content.
            factSheet = new FactSheet { facts = new List<FactEntry>() };
        }

        LectureMetaData lectureData = LectureSessionManager.GetCurrentLectureData();

        FactEntry newFact = new FactEntry
        {
            id = Guid.NewGuid().ToString(),
            text1 = text1,
            text2 = text2,
            createdAt = DateTime.UtcNow.ToString("o"),
            speaker = speaker,
            chapterName = LectureSessionManager.GetCurrentChapterName(),
            blockName = LectureSessionManager.GetCurrentBlockName(),
            lessonName = lectureData != null ? lectureData.name : ""

        };

        factSheet.facts.Add(newFact);
        string updatedJson = JsonConvert.SerializeObject(factSheet, Formatting.Indented);
        // File.WriteAllText(path, updatedJson); // Disabled: do not write facts to StreamingAssets (remote)
        Debug.Log("FactSheet SaveFact skipped (write disabled): " + path);
    }

    private void DisplayFacts()
    {
        foreach (Transform child in factsParent)
        {
            Destroy(child.gameObject);
        }

        string path = GetFactsheetPath();
        if (!File.Exists(path))
        {
            noFactsMessage.SetActive(true);
            return;
        }

        string json = File.ReadAllText(path);
        FactSheet factSheet = JsonUtility.FromJson<FactSheet>(json);

        if (factSheet.facts == null)
        {
            noFactsMessage.SetActive(true);
            return;
        }

        if (factSheet.facts.Count == 0)
        {
            noFactsMessage.SetActive(true);
            return;
        }

        noFactsMessage.SetActive(false);

        foreach (var fact in factSheet.facts)
        {
            GameObject factCard;
            if (fact.speaker == Speaker.Assistant)
            {
                factCard = Instantiate(assistantFactPrefab, factsParent);
            }
            else // Speaker.Teacher
            {
                factCard = Instantiate(teacherFactPrefab, factsParent);
            }

            if (factCard != null)
            {
                factCard.transform.Find("Text1").GetComponentInChildren<TextMeshProUGUI>().text = fact.text1;
                factCard.transform.Find("Text2").GetComponentInChildren<TextMeshProUGUI>().text = fact.text2;
                factCard.transform.Find("Label").GetComponent<TMP_Text>().text = fact.blockName + " • " + fact.lessonName;

            }

        }
    }

    void OnActiveCourseChanged(string courseId)
    {
        // Reload facts for the new course
        DisplayFacts();
    }

    void OnDestroy()
    {
        if (CourseManager.Instance != null)
            CourseManager.Instance.OnActiveCourseChanged -= OnActiveCourseChanged;
    }
}