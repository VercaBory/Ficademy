using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using Newtonsoft.Json;

// TODO maybe I want to create CatchThemAllData with some metadata about the guide

public class CatchThemAllManager : MonoBehaviour
{
    public StepFlowManager stepFlowManager;
    private string jsonFileName = "";
    void Start()
    {
        if (LectureSessionManager.jsonToLoad != null && LectureSessionManager.jsonToLoad != "")
        {
            jsonFileName = LectureSessionManager.jsonToLoad;
        }
        CatchThemAllData jsonData = LoadJson();
        if (jsonData == null || jsonData.steps == null)
        {
            Debug.LogError("Failed to load CatchThemAll data or steps are null.");
            return;
        }
        List<Step> steps = jsonData.steps;
        Debug.Log("Loaded steps: " + steps.Count);
        stepFlowManager.Initialize(steps);
        stepFlowManager.SetPathToSources(jsonData.pathToSources);
        stepFlowManager.StartStepFlow();
    }

    CatchThemAllData LoadJson()
    {
        string path = Path.Combine(Application.streamingAssetsPath, jsonFileName);
        if (!File.Exists(path))
        {
            Debug.LogError("JSON not found: " + path);
            return new CatchThemAllData();
        }

        string json = File.ReadAllText(path);
        return JsonConvert.DeserializeObject<CatchThemAllData>(json);
    }


}