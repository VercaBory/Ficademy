using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using Newtonsoft.Json;

public class MathGuideManager : MonoBehaviour
{
    public StepFlowManager stepFlowManager;
    private string jsonFileName = "Courses/MathForComputerGraphics/Curve Fitting/Block 1/mathGuide.json";
    IEnumerator Start()
    {
        if (LectureSessionManager.jsonToLoad != null && LectureSessionManager.jsonToLoad != "")
        {
            jsonFileName = LectureSessionManager.jsonToLoad;
        }

        MathGuideData jsonData = new MathGuideData();
        bool finished = false;

        yield return ContentLoader.FetchJson(jsonFileName, (json) =>
        {
            try
            {
                jsonData = JsonConvert.DeserializeObject<MathGuideData>(json);
                Debug.Log("MathGuide JSON loaded: " + jsonFileName);
            }
            catch (System.Exception ex)
            {
                Debug.LogError("Failed to parse MathGuide JSON: " + ex.Message);
            }
            finished = true;
        }, (err) => { Debug.LogError("Failed to load MathGuide JSON: " + err); finished = true; });

        while (!finished) yield return null;

        List<Step> steps = jsonData.steps ?? new List<Step>();
        stepFlowManager.Initialize(steps);
        stepFlowManager.SetPathToSources(jsonData.pathToSources);
        stepFlowManager.StartStepFlow();

    }


}