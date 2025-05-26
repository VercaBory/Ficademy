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
    public float rotation;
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
    public Transformation transformation; // only for "apply_transformation"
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
public class Transformation
{
    public string type; // "rotation", "translation", etc.
    public Parameter parameter; // NOTE: We want only one degree of freedom per question, if there is more parameters for some operation, two questions should be created
}

[System.Serializable]
public class Parameter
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
    public float angle; // for angle
    public List<float> vector2D; // for vector (nullable if not used) // TODO change type to Vector2D and also add option for Vector3D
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
    private string jsonFileName = "Courses/MathForComputerGraphics/Linear and Affine Spaces/Affine Spaces/planeLanding-level2.json";
    private GameData gameData;

    [Header("Prefabs")]
    public GameObject airplanePrefab;
    public GameObject runwayPrefab;

    [Header("Grid")]
    public GameObject gridPanel;
    private float cellSize;

    private GameObject airplaneInstance;
    private GameObject runwayInstance;

    [Header("Other")]
    public GameObject teacherMessage;
    public GameObject optionsPanel;
    public GameObject optionButtonPrefab;
    public GameObject ContinueButton;
    public GameObject ConfirmButton;
    public GameObject LessonFinishedOverlay;

    private int currentPhaseIndex = -1;

    private int correctAnswersSelected = 0;
    private int totalCorrectAnswers = 0;

    public GameObject MatrixPanel;
    public TMP_Text transformNameText;
    public TMP_Text matrixDisplayText;
    public TMP_Text cumulativeMatrixDisplayText;

    private float[,] cumulativeMatrix = new float[3, 3]
    {
        {1, 0, 0},
        {0, 1, 0},
        {0, 0, 1}
    };


    void Start()
    {
        if (LectureSessionManager.jsonToLoad != null && LectureSessionManager.jsonToLoad != "")
        {
            jsonFileName = LectureSessionManager.jsonToLoad;
        }
        Debug.Log("Loading CatchThemAll game data from: " + jsonFileName);

        LoadJson();

        // TODO maybe here add description or intro or sth
        // LessonWelcomeScreenOverlay.SetActive(true);
        LessonFinishedOverlay.SetActive(false);

        // Set first teacher Message
        var text = teacherMessage.GetComponentInChildren<TMP_Text>();
        text.text = gameData.game.instructions;
        ConfirmButton.SetActive(false);
        ContinueButton.SetActive(true);

        // Hide matrix
        MatrixPanel.SetActive(false);
        //matrixDisplayText.text = "";


        // Generate Grid, Plane and Runway
        GenerateGeometry();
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

    }

    /////////////////////////////// NAVIGATION LOGIC ///////////////////////////////

    public void OnContinueButtonClicked()
    {
        currentPhaseIndex++;

        if (currentPhaseIndex < gameData.phases.Count)
        {
            GeneratePhase(currentPhaseIndex);
        }
        else
        {
            Debug.Log("Game completed.");
            ContinueButton.SetActive(false);
            LessonFinishedOverlay.SetActive(true); // TODO do better
            return;
        }
    }

    void GeneratePhase(int phaseIndex)
    {
        if (phaseIndex >= gameData.phases.Count)
        {
            return;
        }

        Phase phase = gameData.phases[phaseIndex];

        // TODO tohle tady chci mit nebo ne? Mozna do jsonu ke kazde fazi dat showMatrix = true/false
        // MatrixPanel.SetActive(false);

        switch (phase.phase_type)
        {
            case "select_transformations":
                Debug.Log("Phase: Selecting transformations.");
                SelectTransformationPhase(phase);
                break;
            case "apply_transformation":
                Debug.Log("Phase: Applying a transformation.");
                ApplyTransformationPhase(phase);
                break;
            case "final_feedback":
                FinalFeedbackPhase(phase);
                break;
            default:
                break;
        }
    }

    /////////////////////////////// GEOMETRY ///////////////////////////////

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

        List<Vector3> objectsPos = new List<Vector3> { planePos, runwayPos };

        var gridComponent = gridPanel.GetComponent<GeometryGrid>();
        if (gridComponent != null)
        {
            // Generate Grid
            gridComponent.GenerateGrid(objectsPos);
            cellSize = gridComponent.getCellSize();

            // Generate Plane and Runway
            runwayInstance = gridComponent.GenerateObject(this.gameObject, runwayPos, runwayPrefab, gameData.geometry.runway.rotation);
            airplaneInstance = gridComponent.GenerateObject(this.gameObject, planePos, airplanePrefab, gameData.geometry.airplane.rotation);
        }
        else
        {
            Debug.LogError("GridComponent not found on gridPanel.");
        }
    }


    /////////////////////////////// SELECT TRANSFORM PHASE ///////////////////////////////

    void SelectTransformationPhase(Phase phase)
    {
        // Edit Teacher Message 
        teacherMessage.GetComponentInChildren<TMP_Text>().text = phase.description;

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

            if (option.correct)
            {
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

        if (selectedOption.correct)
        {
            // Set Navigation and Confirmation Buttons
            ConfirmButton.SetActive(true);
            ContinueButton.SetActive(false);

            // Change color to green
            Image btnImage = clickedButton.GetComponent<Image>();
            btnImage.color = Color.green;

            // Increase counter
            correctAnswersSelected++;
        }
        else
        {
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

    public void OnConfirmButtonClicked()
    {

        if (correctAnswersSelected == totalCorrectAnswers)
        {
            teacherMessage.GetComponentInChildren<TMP_Text>().text = "Great! You found all the right options.";
            ConfirmButton.SetActive(false);
            ContinueButton.SetActive(true);

            // Deactivate all buttons
            foreach (Transform btn in optionsPanel.transform)
            {
                btn.GetComponent<Button>().interactable = false;
            }

        }
        else
        {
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

    /////////////////////////////// APPLY TRANSFORM PHASE ///////////////////////////////
    void ApplyTransformationPhase(Phase phase)
    {
        ConfirmButton.SetActive(false);
        ContinueButton.SetActive(false);

        // Clear previous buttons
        foreach (Transform child in optionsPanel.transform)
        {
            Destroy(child.gameObject);
        }

        // Update teacher message
        teacherMessage.GetComponentInChildren<TMP_Text>().text = phase.description;


        // Display the parameter question and options
        var transformation = phase.transformation;
        string transformationType = transformation.type;
        var parameter = transformation.parameter;

        // Show the parameter question
        teacherMessage.GetComponentInChildren<TMP_Text>().text = parameter.question;

        if (parameter.options.Count == 0)
        {
            // This operation does not need any parameter --> execute the transformation directly
            ApplyTransformationToAirplane(transformationType, parameter.parameter_type);
        }

        foreach (var option in parameter.options)
        {
            GameObject button = Instantiate(optionButtonPrefab, optionsPanel.transform);
            var btnText = button.GetComponentInChildren<TMP_Text>();
            btnText.text = option.text;

            bool isCorrect = option.correct;
            string feedback = option.feedback;

            button.GetComponent<Button>().onClick.AddListener(() =>
            {
                teacherMessage.GetComponentInChildren<TMP_Text>().text = feedback;


                Button clickedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Button>();
                Image btnImage = clickedButton.GetComponent<Image>();
                btnImage.color = isCorrect ? Color.green : Color.red;

                if (isCorrect)
                {
                    ApplyTransformationToAirplane(transformationType, parameter.parameter_type, option);

                    // Disable all buttons after correct selection
                    foreach (Transform btn in optionsPanel.transform)
                    {
                        btn.GetComponent<Button>().interactable = false;
                    }

                    ContinueButton.SetActive(true);
                }
                else
                {
                    clickedButton.interactable = false;
                    StartCoroutine(WrongAnswerAnimation(transformationType, parameter.parameter_type, option, 1.5f));
                }
            });
        }
    }


    void ApplyTransformationToAirplane(string transformationType, string parameterType, ParameterOption parameterOption = null, bool correct = true, bool inverse = false) // TODO pripaadne zmenit na ApplyTransformation a brat argument GameObjectu
    { // TODO refactor so that the matrix is in separate function
        if (airplaneInstance == null) return;

        float[,] matrix = new float[3, 3];

        switch (transformationType)
        {
            case "identity":
                Debug.Log("Identity -> no action needed");

                matrix = new float[,] {
                    { 1, 0, 0 },
                    { 0,  1, 0 },
                    {  0 , 0 , 1 }
                };

                break;
            case "rotation":
                if (parameterType == "angle")
                {
                    float angle = parameterOption.angle;
                    if (inverse) { angle *= -1; }
                    airplaneInstance.transform.Rotate(Vector3.forward, angle);
                    // TODO maybe then some lerp for the rotation to animate it
                    Debug.Log($"Rotated airplane by {angle} degrees");


                    float radians = angle * Mathf.Deg2Rad;
                    float cos = Mathf.Cos(radians);
                    float sin = Mathf.Sin(radians);

                    matrix = new float[,] {
                    { cos, -sin, 0 },
                    { sin,  cos, 0 },
                    {  0 ,   0 , 1 }
                    };
                }
                break;

            case "translation":
                // You can add logic to use a predefined direction vector
                List<float> vector = parameterOption.vector2D; // TODO maybe change type 
                Vector3 translation = new Vector3(vector[0], vector[1], 0) * cellSize;
                if (inverse) { translation *= -1; }
                Debug.Log($"Translated airplane by {translation.x} {translation.y}.");
                airplaneInstance.transform.position += translation;

                matrix = new float[,] {
                    { 1, 0, vector[0] },
                    { 0, 1, vector[1] },
                    { 0, 0, 1  }
                };

                break;

            case "scale":
                // Handle uniform or non-uniform scaling
                // TODO
                break;

            default:
                Debug.LogWarning("Unhandled transformation type: " + transformationType);
                break;
        }

        if (correct)
        {
            // Update the matrices
            matrixDisplayText.text = FormatMatrix3x3(matrix);
            cumulativeMatrix = MultiplyMatrices(matrix, cumulativeMatrix); // matrix * cumulativeMatrix
            MatrixPanel.SetActive(true);
        }
        else
        {
            matrixDisplayText.text = "";
        }
        transformNameText.text = transformationType;
        cumulativeMatrixDisplayText.text = FormatMatrix3x3(cumulativeMatrix);



    }

    private IEnumerator WrongAnswerAnimation(string transformationType, string parameterType, ParameterOption parameterOption = null, float seconds = 2f)
    {
        bool correctness = false;
        bool inverse = true;
        ApplyTransformationToAirplane(transformationType, parameterType, parameterOption, correctness, !inverse);
        yield return new WaitForSeconds(seconds);
        ApplyTransformationToAirplane(transformationType, parameterType, parameterOption, correctness, inverse); // wrong answer --> inverse operation

    }

    /////////////////////////////// FINAL PHASE ///////////////////////////////

    private void FinalFeedbackPhase(Phase phase)
    {
        teacherMessage.GetComponentInChildren<TMP_Text>().text = phase.description;
        ConfirmButton.SetActive(false);
        ContinueButton.SetActive(true);
    }

    /////////////////////////////// UTILS ///////////////////////////////

    private string FormatVector(List<float> vec)
    {
        return "(" + string.Join(", ", vec) + ")";
    }

    string FormatMatrix3x3(float[,] matrix)
    {
        return
            $"[{matrix[0, 0],6:0.##} {matrix[0, 1],6:0.##} {matrix[0, 2],6:0.##}]\n" +
            $"[{matrix[1, 0],6:0.##} {matrix[1, 1],6:0.##} {matrix[1, 2],6:0.##}]\n" +
            $"[{matrix[2, 0],6:0.##} {matrix[2, 1],6:0.##} {matrix[2, 2],6:0.##}]";
    }

    float[,] MultiplyMatrices(float[,] A, float[,] B)
    {
        float[,] result = new float[3, 3];
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
            {
                result[i, j] = 0;
                for (int k = 0; k < 3; k++)
                    result[i, j] += A[i, k] * B[k, j];
            }
        return result;
    }
}


// would be great TO DO:
// aby se i grid transformoval :D

// TODO: later
// Adjust grid - color, number, aggregating of zoom, maybe add possibility to zoom in and out
// Edit json and try if it's possible to show the parameters and allow the user to select only one and then show him a button to apply the transformation
// Decide when to give corrective feedback (maybe we want to let the user try to apply the transformation and correct them at the end 
//      - this should be a taecher choice, so I should somehow implement this into the json file)
// Create the matrix as 9 well positioned text boxes


// OPTIONAL:
// After applying transforamtion phase show buttons for "continue" and "restart" or "go back" in case he notices he made a mistake
// Load airplane and runway from the path in json file