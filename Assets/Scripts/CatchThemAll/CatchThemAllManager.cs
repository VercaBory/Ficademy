using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.UI;
using TMPro;
using System.Numerics;
using Newtonsoft.Json;


public class CatchThemAllManager : MonoBehaviour
{
    private string jsonFileName = "Courses/MathForComputerGraphics/Curve Fitting/Block 1/catchThemAll-level1.json";

    [Header("Sections")]
    public GameObject DialogSection;
    public GameObject GridSection;
    public GameObject TableSection;
    public GameObject SideTableSection;

    [Header("Prefabs")]
    public GameObject rocketPrefab;
    public GameObject starPrefab;
    public GameObject teacherMessagePrefab;
    public GameObject studentMessagePrefab;
    public GameObject optionButtonPrefab;
    //public GameObject GraphPanelPrefab; // The other libary
    public GameObject tableRowPrefab;
    public GameObject tableCellPrefab;
    public GameObject matrixDelimiterPrefab;
    public Color tableHighlightColor;

    [Header("Other")] // TODO tyhle schovat do Sections a tahat v kodu primo
    public GameObject gridPanel;
    //public GameObject teacherMessage; // TODO move it from the sections
    public GameObject continueButton;
    public GameObject launchRocketButton;
    public GameObject optionsPanel; // TODO move it from the sections

    public float rocketSpeed = 100f; // Adjust for faster/slower animation


    private CatchThemAllData.StepsWrapper stepsWrapper;
    private int currentStepIndex = 0;
    private string prevStepSection = "";

    private GameObject rocketInstance;

    private UnityEngine.Vector3 rocketPosition; // position of the rocket in the grid
    private List<GameObject> starInstances = new List<GameObject>();
    private List<UnityEngine.Vector3> starPositions = new List<UnityEngine.Vector3>(); // positions of stars in the grid

    private string flightTrajectory = "x";

    void Start()
    {
        if (LectureSessionManager.jsonToLoad != null && LectureSessionManager.jsonToLoad != "")
        {
            jsonFileName = LectureSessionManager.jsonToLoad;
        }
        Debug.Log("Loading CatchThemAll game data from: " + jsonFileName);

        stepsWrapper = LoadGameData(jsonFileName);
        if (stepsWrapper == null || stepsWrapper.steps == null)
        {
            Debug.LogError("Failed to load steps from JSON.");
            return;
        }

        ProceedToNextStep();
    }

    public void ProceedToNextStep()
    {
        if (currentStepIndex >= stepsWrapper.steps.Count)
        {
            Debug.Log("Game complete!");
            continueButton.GetComponentInChildren<TMP_Text>().text = "Finish";
            return;
        }

        CatchThemAllData.Step step = stepsWrapper.steps[currentStepIndex];

        switch (step.section)
        {
            case "dialog":
                DialogSection.SetActive(true);
                GridSection.SetActive(false);
                TableSection.SetActive(false);
                SideTableSection.SetActive(false);
                bool destroyMessages = step.section != prevStepSection;
                DialogSectionHandler.Handle(step, this, destroyMessages);
                break;
            case "grid":
                GridSectionHandler.Handle(step, this); // TODO implement
                DialogSection.SetActive(false);
                GridSection.SetActive(true);
                TableSection.SetActive(false);
                SideTableSection.SetActive(false);
                break;
            case "table":
                DialogSection.SetActive(false);
                GridSection.SetActive(false);
                TableSection.SetActive(true);
                SideTableSection.SetActive(false);
                TableSectionHandler.Handle(step, this); // TODO implement
                break;
            case "side_table":
                Debug.Log("TODO side_table");
                DialogSection.SetActive(false);
                GridSection.SetActive(false);
                TableSection.SetActive(false);
                SideTableSection.SetActive(true);
                //TableSectionHandler.Handle(step, this); // TODO implement
                break;
            default:
                Debug.LogWarning("Unknown step section: " + step.section);
                break;
        }

        currentStepIndex++;
        prevStepSection = step.section;
    }

    public void setRocketInstance(GameObject rocket)
    {
        rocketInstance = rocket;
    }

    public GameObject getRocketInstance()
    {
        return rocketInstance;
    }

    public void setRocketPosition(UnityEngine.Vector3 position)
    {
        rocketPosition = position;
    }

    public void addStarInstance(GameObject star)
    {
        starInstances.Add(star);
    }

    public List<GameObject> getStarInstances()
    {
        return starInstances;
    }

    public void addStarPosition(UnityEngine.Vector3 starPos)
    {
        starPositions.Add(starPos);
    }

    public List<UnityEngine.Vector3> getStarPositions()
    {
        return starPositions;
    }

    public void setFlightTrajectory(string trajectory)
    {
        flightTrajectory = trajectory;
    }
    public string getFlightTrajectory()
    {
        return flightTrajectory;
    }

    public void LaunchRocket()
    {
        if (rocketInstance == null)
        {
            Debug.LogError("Rocket instance is null. Cannot launch.");
            return;
        }

        StartCoroutine(AnimateRocketFlight());
    }
    private IEnumerator AnimateRocketFlight()
    {

        // Get the position of the star with the highest x coordinate
        var gridComponent = gridPanel.GetComponent<GeometryGrid>();
        UnityEngine.Vector3 targetStarPosition = UnityEngine.Vector3.zero;
        float maxX = float.MinValue;
        foreach (UnityEngine.Vector3 starPos in starPositions)
        {
            if (starPos.x > maxX)
            {
                maxX = starPos.x;
                targetStarPosition = starPos;
            }
        }
        Debug.Log("Target star position: " + targetStarPosition);

        // 3. foor loop from rocketPosition to targetStarPosition with step of 1
        /*for (float x = rocketPosition.x; x <= targetStarPosition.x; x += 1f)
        {
            // TODO evaluate the y coordinate based on the flight trajectory

            Vector3 newPos = new Vector3(x, rocketPosition.y, rocketPosition.z);
            rocketInstance.transform.position = newPos;
            // TODO add some delay here
        }*/

        // 3. Animate movement along x-axis
        /*float t = 0f;
        Vector3 startPos = rocketInstance.transform.position;

        while (t < 1f)
        {
            t += Time.deltaTime * rocketSpeed / Vector3.Distance(startPos, targetStarPosition);
            rocketInstance.transform.position = Vector3.Lerp(startPos, targetStarPosition, t);
            yield return null; // Wait for the next frame
        }

        rocketInstance.transform.position = targetStarPosition; // Ensure final position is exact*/

        float x = rocketPosition.x; // grid position
        float endX = targetStarPosition.x; // grid position
        float step = 0.1f;
        Debug.Log("Rocket position: " + rocketPosition);
        UnityEngine.Vector3 previousPos = rocketPosition;

        while (x <= endX)
        {
            Debug.Log("x: " + x + ", endX: " + endX);
            float y = SimpleFunctionParser.Evaluate(flightTrajectory, x);
            UnityEngine.Vector3 localPos = new UnityEngine.Vector3(x, y, rocketPosition.z);
            rocketInstance.transform.position = gridComponent.placeInGrid(localPos);
            UnityEngine.Vector3 direction = localPos - previousPos;
            if (direction.magnitude > 0.001f)
            {
                rocketInstance.transform.up = direction;
            }
            x += step;
            previousPos = localPos;
            yield return new WaitForSeconds(0.05f); // Adjust speed
        }

        // Proceed to the next step after the animation
        continueButton.SetActive(true);
        launchRocketButton.SetActive(false);
        ProceedToNextStep();
    }

    public static CatchThemAllData.StepsWrapper LoadGameData(string fileName)
    {
        string path = Path.Combine(Application.streamingAssetsPath, fileName);
        if (!File.Exists(path))
        {
            Debug.LogError("Game data file not found at: " + path);
            return null;
        }

        string json = File.ReadAllText(path);
        return JsonConvert.DeserializeObject<CatchThemAllData.StepsWrapper>(json);
    }

}
