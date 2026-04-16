using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json;

public class FactSheetManager : MonoBehaviour
{
    public Transform factsParent; // Assign in inspector: parent for displaying facts
    public GameObject teacherFactPrefab;
    public GameObject assistantFactPrefab;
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

    private string GetFactsheetKey()
    {
        courseId = CourseManager.Instance.GetActiveCourseId();
        if (string.IsNullOrEmpty(courseId))
        {
            Debug.LogWarning("Active course ID is null or empty, using default course ID.");
            courseId = "fallbackCourse";
        }
        return $"factsheet_{courseId}";
    }

    public void SaveFact(string text1, string text2, Speaker speaker)
    {
        Logger.LogFactSaved(text1, text2, speaker);
        string key = GetFactsheetKey();
        FactSheet factSheet;

        if (PlayerPrefs.HasKey(key))
        {
            string existingJson = PlayerPrefs.GetString(key);
            factSheet = JsonConvert.DeserializeObject<FactSheet>(existingJson);
            if (factSheet.facts == null)
                factSheet.facts = new List<FactEntry>();
        }
        else
        {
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
        PlayerPrefs.SetString(key, updatedJson);
        PlayerPrefs.Save();
        Debug.Log("FactSheet saved to PlayerPrefs key: " + key);
    }

    private void DisplayFacts()
    {
        foreach (Transform child in factsParent)
        {
            Destroy(child.gameObject);
        }

        string key = GetFactsheetKey();
        if (!PlayerPrefs.HasKey(key))
        {
            noFactsMessage.SetActive(true);
            return;
        }

        string json = PlayerPrefs.GetString(key);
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