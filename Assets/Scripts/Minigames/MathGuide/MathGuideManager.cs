using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using Newtonsoft.Json;

// TODO maybe I want to create MathGuideData with some metadata about the guide

public class MathGuideManager : MonoBehaviour
{
    public StepFlowManager stepFlowManager;
    private string jsonFileName = "Courses/MathForComputerGraphics/Curve Fitting/Block 1/mathGuide.json";
    void Start()
    {
        if (LectureSessionManager.jsonToLoad != null && LectureSessionManager.jsonToLoad != "")
        {
            jsonFileName = LectureSessionManager.jsonToLoad;
        }
        MathGuideData jsonData = LoadJson();
        List<Step> steps = jsonData.steps;
        Debug.Log("Loaded steps: " + steps.Count);
        stepFlowManager.Initialize(steps);
        stepFlowManager.SetPathToSources(jsonData.pathToSources);
        stepFlowManager.StartStepFlow();
    }

    MathGuideData LoadJson()
    {
        string path = Path.Combine(Application.streamingAssetsPath, jsonFileName);
        if (!File.Exists(path))
        {
            Debug.LogError("JSON not found: " + path);
            return new MathGuideData();
        }

        string json = File.ReadAllText(path);
        return JsonConvert.DeserializeObject<MathGuideData>(json);
    }


}