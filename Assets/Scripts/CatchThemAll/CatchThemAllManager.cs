using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.UI;
using TMPro;

public class CatchThemAllManager : MonoBehaviour
{
    public string jsonFileName = "catchThemAll-level1.json";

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
    public GameObject optionsPanel; // TODO move it from the sections

    private CatchThemAllData gameData;
    private int currentStepIndex = 0;
    private string prevStepSection = "";

    private GameObject rocketInstance;
    private List<GameObject> starInstances = new List<GameObject>();
    private List<Vector3> starPositions = new List<Vector3>(); // positions of stars in the grid


    void Start()
    {
        gameData = JsonLoader.LoadGameData(jsonFileName);
        if (gameData == null || gameData.steps == null)
        {
            Debug.LogError("Failed to load steps from JSON.");
            return;
        }

        ProceedToNextStep();
    }

    public void ProceedToNextStep()
    {
        if (currentStepIndex >= gameData.steps.Count)
        {
            Debug.Log("Game complete!");
            return;
        }

        Step step = gameData.steps[currentStepIndex];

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

    public void addStarInstance(GameObject star)
    {
        starInstances.Add(star);
    }

    public List<GameObject> getStarInstances()
    {
        return starInstances;
    }

    public void addStarPosition(Vector3 starPos)
    {
        starPositions.Add(starPos);
    }

    public List<Vector3> getStarPositions()
    {
        return starPositions;
    }

}
