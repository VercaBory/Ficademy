using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using Newtonsoft.Json;

// TODO rename this file to CatchThemAllManager.cs when the old one is removed
// TODO maybe I want to create CatchThemAllData with some metadata about the guide

public class CatchThemAllManagerNew : MonoBehaviour
{
    public StepFlowManager stepFlowManager;
    private string jsonFileName = "";
    void Start()
    {
        if (LectureSessionManager.jsonToLoad != null && LectureSessionManager.jsonToLoad != "")
        {
            jsonFileName = LectureSessionManager.jsonToLoad;
        }
        List<Step> steps = LoadJson();
        Debug.Log("Loaded steps: " + steps.Count);
        stepFlowManager.Initialize(steps);
        stepFlowManager.StartStepFlow();
    }

    List<Step> LoadJson()
    {
        string path = Path.Combine(Application.streamingAssetsPath, jsonFileName);
        if (!File.Exists(path))
        {
            Debug.LogError("JSON not found: " + path);
            return new List<Step>();
        }

        string json = File.ReadAllText(path);
        return JsonConvert.DeserializeObject<List<Step>>(json);
    }


}