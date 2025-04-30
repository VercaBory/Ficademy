using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.UI;
using TMPro;

// Data Models
[System.Serializable]
public class GameData
{
    public GameInfo game;
    public GeometryData geometry;
    public List<Phase> phases;
    public FinalFeedback final_feedback;
}

[System.Serializable]
public class GameInfo
{
    public int level;
    public string title;
    public string description;
    public string instructions;
}

[System.Serializable]
public class GeometryData
{
    public AirplaneData airplane;
    public RunwayData runway;
}

[System.Serializable]
public class AirplaneData
{
    public List<float> initial_position;
}

[System.Serializable]
public class RunwayData
{
    public List<float> initial_position;
    public float rotation;
}

[System.Serializable]
public class Phase
{
    public string phase_type; // "select_transformations" or "apply_transformation"
    public string description;
    public List<Option> options; // only for "select_transformations"
    public ExpectedTransformation expected_transformation; // only for "apply_transformation"
    public string selection_type; // "single" or "multiple" (only for selection phase)
}

[System.Serializable]
public class Option
{
    public string id;
    public string text;
    public bool correct;
    public string feedback;
}

[System.Serializable]
public class ExpectedTransformation
{
    public string type; // "rotation", "translation", etc.
    public List<ParameterNeeded> parameters_needed;
}

[System.Serializable]
public class ParameterNeeded
{
    public string parameter_type; // "angle", "vector", etc.
    public string question;
    public List<ParameterOption> options;
}

[System.Serializable]
public class ParameterOption
{
    public string id;
    public string text;
    public float value; // for angle
    public List<float> vector; // for vector (nullable if not used)
    public bool correct;
    public string feedback;
}

[System.Serializable]
public class FinalFeedback
{
    public string success;
    public string failure;
}

// Main Manager Script
public class PlaneLandingManager : MonoBehaviour
{
    public string jsonFileName = "planeLanding-level1.json"; // Make sure it's inside Resources folder
    private GameData gameData;

    public GameObject airplanePrefab;
    public GameObject runwayPrefab;
    public GameObject linePrefab; // Using a thin rectangle for the grid lines
    
    public RectTransform gridRect; // Reference to the RectTransform of the grid

    private GameObject airplaneInstance;
    private GameObject runwayInstance;

    public GameObject teacherMessage;
    public GameObject optionsPanel;
    public GameObject optionButtonPrefab;
    public GameObject ContinueButton;
    public GameObject ConfirmButton;

    private int currentPhaseIndex = -1;

    private int correctAnswersSelected = 0;
    private int totalCorrectAnswers = 0;

    void Start()
    {
        LoadJson();

        // TODO maybe here add description or intro or sth


        // Set first teacher Message
        var text = teacherMessage.GetComponentInChildren<TMP_Text>();
        text.text = gameData.game.instructions;
        ConfirmButton.SetActive(false);
        ContinueButton.SetActive(true);

        GenerateGeometry();

        //GenerateFirstPhase();
        //GenerateNextPhase(0); // Start with the first phase
    }

    void LoadJson()
    {
        string path = Path.Combine(Application.streamingAssetsPath, jsonFileName);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            gameData = JsonUtility.FromJson<GameData>(json);
            // TODO maybe later add wrapper for json and FromJsonArray
        }
        else
        {
            Debug.LogError("JSON not found: " + path);
        }

        /*
        TextAsset jsonText = Resources.Load<TextAsset>(Path.GetFileNameWithoutExtension(path));
        if (jsonText != null)
        {
            gameData = JsonUtility.FromJson<GameData>(jsonText.text);
            Debug.Log("JSON loaded successfully.");
        }
        else
        {
            Debug.LogError("Failed to load JSON file: " + path);
        }*/
    }

    void GenerateGeometry()
    {
        Vector3 planePos = new Vector3(
            gameData.geometry.airplane.initial_position[0],
            gameData.geometry.airplane.initial_position[1],
            0
        );

        Vector3 runwayPos = new Vector3(
            gameData.geometry.runway.initial_position[0],
            gameData.geometry.runway.initial_position[1],
            0
        );

        Debug.Log("Plane position: " + FormatVector(gameData.geometry.airplane.initial_position));
        Debug.Log("Runway position: " + FormatVector(gameData.geometry.runway.initial_position));

        // 1. Determine grid bounds
        float margin = 2f; // TODO
        float defaultMin = -5f, defaultMax = 5f; // TODO rozdelit pro x a y

        float minX = Mathf.Min(defaultMin, planePos.x, runwayPos.x) - margin;
        float maxX = Mathf.Max(defaultMax, planePos.x, runwayPos.x) + margin;

        float minY = Mathf.Min(defaultMin, planePos.y, runwayPos.y) - margin;
        float maxY = Mathf.Max(defaultMax, planePos.y, runwayPos.y) + margin;

        // 2. Define the target viewport size in world units (fixed size)
        float viewportWidth = gridRect.rect.width;
        float viewportHeight = gridRect.rect.height;

        float gridWidth = maxX - minX; // number of cells in x direction
        float gridHeight = maxY - minY; // number of cells in y direction

        float shiftX = -(gridWidth / 2 + minX);
        float shiftY = -(gridHeight / 2 + minY);

        float cellSizeX = viewportWidth / gridWidth;
        float cellSizeY = viewportHeight / gridHeight;
        float cellSize = Mathf.Min(cellSizeX, cellSizeY); // uniform scaling

        // 3. Define shifted origin
        Vector3 gridShiftedOrigin = gridRect.position + new Vector3(shiftX * cellSize, shiftY * cellSize, 0); 

        // 4. Draw grid
        DrawGrid(gridShiftedOrigin, minX, maxX, minY, maxY, cellSize);

        // 5a. Instantiate and place plane
        airplaneInstance = Instantiate(airplanePrefab);
        airplaneInstance.transform.SetParent(this.transform);
        airplaneInstance.transform.position = planePos * cellSize + gridShiftedOrigin;
        //TODO airplaneInstance.transform.rotation = Quaternion.Euler(0, 0, gameData.geometry.airplane.rotation);
        //airplaneInstance.GetComponent<RectTransform>().sizeDelta = new Vector2(10, 10); // NOTE: recttransform je v diteti...
        airplaneInstance.transform.localScale = new Vector3(0.5f, 0.5f, 1);
        // TODO maybe scaling based on cellSize
        // airplaneInstance.transform.localScale = new Vector3(cellSize, cellSize, 1);
        // TODO then scaling based on json


        // 5b. Instantiate and place runway with rotation
        runwayInstance = Instantiate(runwayPrefab);
        runwayInstance.transform.SetParent(this.transform);
        runwayInstance.transform.position = runwayPos * cellSize + gridShiftedOrigin; // world coords
        runwayInstance.transform.rotation = Quaternion.Euler(0, 0, gameData.geometry.runway.rotation);
        runwayInstance.transform.localScale = new Vector3(0.5f, 0.5f, 1);


    }


    void DrawGrid(Vector3 gridShiftedOrigin, float minX, float maxX, float minY, float maxY, float cellSize)
    {
        for (float x = Mathf.Ceil(minX); x <= maxX; x++)
        {
            float center = x * cellSize + gridShiftedOrigin.x;
            Quaternion rotation = Quaternion.Euler(0, 0, 90);
            float thickness = x == 0 ? 8 : 4;
            Vector2 size = new Vector2(gridRect.sizeDelta.y, thickness); // NOTE: the prefab has dimension 900x1
            DrawLine(new Vector3(center, gridRect.position.y, 0), rotation, size, Color.gray);
        }

        for (float y = Mathf.Ceil(minY); y <= maxY; y++)
        {
            float center = y * cellSize + gridShiftedOrigin.y;
            var rotation = Quaternion.Euler(0, 0, 0);
            var thickness = y == 0 ? 8 : 4;
            Vector2 size = new Vector2(gridRect.sizeDelta.x, thickness);
            DrawLine(new Vector3(gridRect.position.x, center, 0), rotation, size, Color.gray);
        }

        // TODO if the number of cells is bigger than 15, we should draw only every 3rd line, if bigger than 30, every 5th line and so on

    }

    void DrawLine(Vector3 pos, Quaternion rotation, Vector2 size, Color color)
    {
        GameObject line = Instantiate(linePrefab, gridRect);
        line.transform.position = pos;
        RectTransform rt = line.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        line.transform.rotation = rotation;
        // TODO set color
    }

    public void OnContinueButtonClicked()
    {
        currentPhaseIndex++;

        if (currentPhaseIndex < gameData.phases.Count){
            GeneratePhase(currentPhaseIndex);
        } else {
            Debug.Log("Game completed."); // TODO show final feedback
            return;
        }
    }

    void GeneratePhase(int phaseIndex)
    {
        if (phaseIndex >= gameData.phases.Count){
            return;
        }

        Phase phase = gameData.phases[phaseIndex];

        if (phase.phase_type == "select_transformations")
        {
            Debug.Log("Phase: Selecting transformations.");
            SelectTransformationPhase(phase);
        }
        else if (phase.phase_type == "apply_transformation")
        {
            // Placeholder - here you would prepare to apply a transformation
            Debug.Log("Phase: Applying a transformation.");
        }
    }

    void SelectTransformationPhase(Phase phase){
        // Edit Teacher Message 
        var teacherText = teacherMessage.GetComponentInChildren<TMP_Text>();
        teacherText.text = phase.description;
        ConfirmButton.SetActive(false);
        ContinueButton.SetActive(false);

        correctAnswersSelected = 0;
        totalCorrectAnswers = 0;

        // Clean optionPanel
        foreach (Transform child in optionsPanel.transform)
        {
            Destroy(child.gameObject);
        }

        // Add option buttons
        foreach (Option option in phase.options)
        {
            GameObject button = Instantiate(optionButtonPrefab, optionsPanel.transform);
            var buttonText = button.GetComponentInChildren<TMP_Text>();
            buttonText.text = option.text;
            button.GetComponent<Button>().onClick.AddListener(() => HandleOptionSelected(option.id));

            if(option.correct){
                totalCorrectAnswers++;
            }
        }

        Debug.Log("total correct answers: " + totalCorrectAnswers);
    }

    public void HandleOptionSelected(string optionId)
    {
        // Find the selected option
        Phase currentPhase = gameData.phases[currentPhaseIndex];
        Option selectedOption = currentPhase.options.Find(o => o.id == optionId);
        if (selectedOption == null) return;

        // Show feedback
        teacherMessage.GetComponentInChildren<TMP_Text>().text = selectedOption.feedback;

        // Find and update the button visually
        Button clickedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Button>(); //rename to clickedButton

        if(selectedOption.correct){
            // Set Navigation and Confirmation Buttons
            ConfirmButton.SetActive(true);
            ContinueButton.SetActive(false);

            // Change color to green
            Image btnImage = clickedButton.GetComponent<Image>();
            btnImage.color = Color.green;

            // Increase counter
            correctAnswersSelected++;
        } else {
            // Change color to red
            Image btnImage = clickedButton.GetComponent<Image>();
            btnImage.color = Color.red;
        }

        // Disable button
        clickedButton.GetComponent<Button>().interactable = false;

        // Disable other buttons if single choice
        if (currentPhase.selection_type == "single" && selectedOption.correct)
        {
            foreach (Transform btn in optionsPanel.transform)
            {
                btn.GetComponent<Button>().interactable = false;
            }
        }

    }

    public void OnConfirmButtonClicked(){

        if(correctAnswersSelected == totalCorrectAnswers){
            teacherMessage.GetComponentInChildren<TMP_Text>().text = "Great! You found all the right options.";
            ConfirmButton.SetActive(false);
            ContinueButton.SetActive(true);
        } else {
            teacherMessage.GetComponentInChildren<TMP_Text>().text = "Ups! Looks like you missed some option. Try again.";

            // Reset button colors for retry
            foreach (Transform btn in optionsPanel.transform)
            {
                btn.GetComponent<Button>().interactable = true;
                btn.GetComponent<Image>().color = Color.white;
                correctAnswersSelected = 0;
            }

            /*
            // Other option would be to tell them which ones they missed
            // TODO fix this:
            foreach (Transform btnTransform in optionsPanel.transform)
            {
                // Change color to green
                Image btnImage = btnTransform.GetComponent<Button>().GetComponent<Image>();
                btnImage.color = Color.yellow;
            }*/

            ConfirmButton.SetActive(false);
            ContinueButton.SetActive(false);
        }
    }

    public void ProceedToNextPhase()
    {
        // Placeholder - move to the next phase
        Debug.Log("Proceeding to the next phase...");
    }

    private string FormatVector(List<float> vec)
    {
        return "(" + string.Join(", ", vec) + ")";
    }
}


// TODO: 
// Implement the logic of transforming the json description of transformation into actual transformating and computing its matrix
// Show the transformation matrix to the user
// Decide when to give corrective feedback (maybe we want to let the user try to apply the transformation and correct them at the end 
//      - this should be a taecher choice, so I should somehow implement this into the json file)
// Apply_transformation phase - show the parameters and allow the user to select only one and then show him a button to apply the transformation
// After applying transforamtion phase always show buttons for "continue" and "restart" or "go back" in case he notices he made a mistake
// Edit the json file so that it does not go directly to rotation after the multiple choice
// Decide whether we want to use predefined airplane and runway or load it from the path in json file


// TODO: later
// Adjust grid - color, number, aggregating of zoom, maybe add possibility to zoom in and out