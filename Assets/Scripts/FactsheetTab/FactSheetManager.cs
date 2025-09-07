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
        return Path.Combine(Application.streamingAssetsPath, factsheetRootPath, $"{courseId}_factsheet.json");
    }

    public void SaveFact(string text1, string text2, Speaker speaker)
    {
        string path = GetFactsheetPath();
        FactSheet factSheet;

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            factSheet = JsonUtility.FromJson<FactSheet>(json);
            if (factSheet.facts == null){
                factSheet.facts = new List<FactEntry>();
            }
        }
        else
        {
            Directory.CreateDirectory(Path.Combine(Application.streamingAssetsPath, factsheetRootPath));
            factSheet = new FactSheet { facts = new List<FactEntry>() };
        }

        FactEntry newFact = new FactEntry
        {
            id = Guid.NewGuid().ToString(),
            text1 = text1,
            text2 = text2,
            createdAt = DateTime.UtcNow.ToString("o"),
            speaker = speaker,
            lectureOrigin = LectureSessionManager.GetCurrentLectureData()
        };
        
        factSheet.facts.Add(newFact);
        string updatedJson = JsonConvert.SerializeObject(factSheet, Formatting.Indented);
        File.WriteAllText(path, updatedJson);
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
            if (fact.speaker == Speaker.Assistant)
            {
                GameObject go = Instantiate(assistantFactPrefab, factsParent);
                string text = string.IsNullOrEmpty(fact.text2) ? fact.text1 : $"{fact.text1}: {fact.text2}";
                go.GetComponentInChildren<TextMeshProUGUI>().text = text;
            }
            else // Speaker.Teacher
            {
                GameObject go = Instantiate(teacherFactPrefab, factsParent);
                string text = string.IsNullOrEmpty(fact.text2) ? fact.text1 : $"{fact.text1}: {fact.text2}";
                go.GetComponentInChildren<TextMeshProUGUI>().text = text;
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