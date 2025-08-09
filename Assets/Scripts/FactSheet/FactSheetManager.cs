using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FactSheetManager : MonoBehaviour
{
    public Transform factsParent; // Assign in inspector: parent for displaying facts
    public GameObject teacherFactPrefab;
    public GameObject assistantFactPrefab;
    private string factsheetRootPath = "FactSheets";
    private string courseId = "defaultCourse";


    void Awake()
    {
        if (factsParent != null)
        {
            Debug.Log("Showing facts");
            DisplayFacts();
        }
    }

    private string GetFactsheetPath()
    {
        courseId = LectureSessionManager.GetCurrentCourseID();
        return Path.Combine(Application.streamingAssetsPath, factsheetRootPath, $"{courseId}_factsheet.json");
    }

    public void SaveFact(string text1, string text2)
    {
        string path = GetFactsheetPath();
        FactSheet factSheet;

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            factSheet = JsonUtility.FromJson<FactSheet>(json);
            if (factSheet.facts == null)
                factSheet.facts = new List<FactEntry>();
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
            createdAt = DateTime.UtcNow.ToString("o")
        };

        factSheet.facts.Add(newFact);
        string newJson = JsonUtility.ToJson(factSheet, true);
        File.WriteAllText(path, newJson);
    }

    private void DisplayFacts()
    {
        string path = GetFactsheetPath();
        if (!File.Exists(path)) return;

        string json = File.ReadAllText(path);
        FactSheet factSheet = JsonUtility.FromJson<FactSheet>(json);

        foreach (Transform child in factsParent)
            Destroy(child.gameObject);

        if (factSheet.facts == null) return;

        foreach (var fact in factSheet.facts)
        {
            GameObject go = Instantiate(teacherFactPrefab, factsParent);
            go.GetComponentInChildren<TextMeshProUGUI>().text = $"{fact.text1}: {fact.text2}";
        }
    }
}