using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using Newtonsoft.Json;

public class CatchThemAllManager : MonoBehaviour
{
    public StepFlowManager stepFlowManager;
    private string jsonFileName = "";
    IEnumerator Start()
    {
        if (LectureSessionManager.jsonToLoad != null && LectureSessionManager.jsonToLoad != "")
        {
            jsonFileName = LectureSessionManager.jsonToLoad;
        }

        CatchThemAllData jsonData = new CatchThemAllData();
        bool finished = false;

        yield return ContentLoader.FetchJson(jsonFileName, (json) =>
        {
            try
            {
                jsonData = JsonConvert.DeserializeObject<CatchThemAllData>(json);
            }
            catch (System.Exception ex)
            {
                Debug.LogError("Failed to parse CatchThemAll JSON: " + ex.Message);
            }
            finished = true;
        }, (err) => { Debug.LogError("Failed to load CatchThemAll JSON: " + err); finished = true; });

        while (!finished) yield return null;

        if (jsonData == null || jsonData.steps == null)
        {
            Debug.LogError("Failed to load CatchThemAll data or steps are null.");
            yield break;
        }

        List<Step> steps = jsonData.steps;
        stepFlowManager.Initialize(steps);
        stepFlowManager.SetPathToSources(jsonData.pathToSources);
        stepFlowManager.StartStepFlow();
    }


}