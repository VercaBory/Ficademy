using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using Newtonsoft.Json;

public class PlaneLandingManager : MonoBehaviour
{
    public StepFlowManager stepFlowManager;
    private string jsonFileName = "";
    IEnumerator Start()
    {
        if (LectureSessionManager.jsonToLoad != null && LectureSessionManager.jsonToLoad != "")
        {
            jsonFileName = LectureSessionManager.jsonToLoad;
        }

        PlaneLandingData jsonData = new PlaneLandingData();

        bool finished = false;
        yield return ContentLoader.FetchJson(jsonFileName, (json) =>
        {
            try
            {
                jsonData = JsonConvert.DeserializeObject<PlaneLandingData>(json);
                Debug.Log("PlaneLanding JSON loaded: " + jsonFileName);
            }
            catch (System.Exception ex)
            {
                Debug.LogError("Failed to parse PlaneLanding JSON: " + ex.Message);
            }
            finished = true;
        }, (err) => { Debug.LogError("Failed to load PlaneLanding JSON: " + err); finished = true; });

        // Wait until fetch finished
        while (!finished) yield return null;

        List<Step> steps = jsonData.steps ?? new List<Step>();
        stepFlowManager.Initialize(steps);
        stepFlowManager.SetPathToSources(jsonData.pathToSources);
        stepFlowManager.StartStepFlow();
    }


}