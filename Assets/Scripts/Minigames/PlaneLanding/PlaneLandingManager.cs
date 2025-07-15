using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.UI;
using TMPro;
using Newtonsoft.Json;

public class PlaneLandingManager : MonoBehaviour
{
    private string jsonFileName = "Courses/MathForComputerGraphics/Linear and Affine Spaces/Affine Spaces/planeLanding-level2.json";
    private PlaneLandingData.GameData gameData;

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
    public GameObject navigationPanel;
    public GameObject ContinueButton; // delete
    public GameObject ConfirmButton;
    public GameObject LessonFinishedOverlay; // delete

    private int currentStepIndex = -1;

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
            gameData = JsonConvert.DeserializeObject<PlaneLandingData.GameData>(json);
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
        currentStepIndex++;

        if (currentStepIndex < gameData.steps.Count)
        {
            GenerateStep(currentStepIndex);
        }
        else
        {
            Debug.Log("Game completed.");
            ContinueButton.SetActive(false);
            LessonFinishedOverlay.SetActive(true); // TODO do better
            return;
        }
    }

    void GenerateStep(int stepIndex)
    {
        if (stepIndex >= gameData.steps.Count)
        {
            return;
        }

        PlaneLandingData.Step step = gameData.steps[stepIndex];

        // TODO tohle tady chci mit nebo ne? Mozna do jsonu ke kazde fazi dat showMatrix = true/false
        // MatrixPanel.SetActive(false);

        switch (step.type)
        {
            case "select_transformations":
                Debug.Log("Step: Selecting transformations.");
                SelectTransformationStep(step);
                break;
            case "apply_transformation":
                Debug.Log("Step: Applying a transformation.");
                ApplyTransformationStep(step);
                break;
            case "final_feedback":
                FinalFeedbackStep(step);
                break;
            default:
                break;
        }
    }

    /////////////////////////////// GEOMETRY ///////////////////////////////

    void GenerateGeometry()
    {
        // Find the objects that are to be added to the geometry scene
        List<GeometryObject> objectsToAdd = gameData.geometry.geometryObjects[ObjectAction.Add];

        if (objectsToAdd == null)
        {
            Debug.LogError("No objects to add to the scene.");
            return;
        }

        // Find airplane and runway objects by their tag
        Debug.Log("Objects to add count: " + objectsToAdd.Count);
        GeometryObject airplaneObj = objectsToAdd.Find(obj => obj.iconData.tag == Tag.Airplane);
        GeometryObject runwayObj = objectsToAdd.Find(obj => obj.iconData.tag == Tag.Runway);
        foreach (var obj in objectsToAdd)
        {
            Debug.Log("Object ID: " + obj.id + ", Tag: " + obj.iconData.tag);
        }

        if (airplaneObj == null || runwayObj == null)
        {
            Debug.LogError("Airplane or runway object not found in geometry data.");
            return;
        }

        Debug.Log("airplane position count: " + airplaneObj.iconData.position.Count);
        Debug.Log("runway postion count: " + runwayObj.iconData.position.Count);

        Vector3 planePos = new Vector3(
            airplaneObj.iconData.position[0],
            airplaneObj.iconData.position[1],
            0
        );

        Debug.Log("Airplane position: " + airplaneObj.iconData.position[0] + " " + airplaneObj.iconData.position[1]);
        float planeRot = airplaneObj.iconData.rotation;

        Vector3 runwayPos = new Vector3(
            runwayObj.iconData.position[0],
            runwayObj.iconData.position[1],
            0
        );
        Debug.Log("Runway position: " + runwayObj.iconData.position[0] + " " + runwayObj.iconData.position[1]);
        float runwayRot = runwayObj.iconData.rotation;

        List<Vector3> objectsPos = new List<Vector3> { planePos, runwayPos };

        var gridComponent = gridPanel.GetComponent<GeometryGrid>();
        if (gridComponent != null)
        {
            // Generate Grid
            gridComponent.GenerateGrid(objectsPos);
            cellSize = gridComponent.getCellSize();

            // Generate Plane and Runway
            runwayInstance = gridComponent.GenerateObject(this.gameObject, runwayPos, runwayPrefab, runwayRot);
            airplaneInstance = gridComponent.GenerateObject(this.gameObject, planePos, airplanePrefab, planeRot);
        }
        else
        {
            Debug.LogError("GridComponent not found on gridPanel.");
        }
    }


    /////////////////////////////// SELECT TRANSFORM STEP ///////////////////////////////

    void SelectTransformationStep(PlaneLandingData.Step step)
    {
        // Edit Teacher Message 
        teacherMessage.GetComponentInChildren<TMP_Text>().text = step.teacherMessage;

        ConfirmButton.SetActive(false);
        ContinueButton.SetActive(false);

        // TODO instead of continue and confirm, just change the text of the button

        correctAnswersSelected = 0;
        totalCorrectAnswers = 0;

        // Clean optionPanel
        foreach (Transform child in optionsPanel.transform)
        {
            Destroy(child.gameObject);
        }

        // Add answer buttons
        foreach (var option in step.options)
        {
            GameObject button = Instantiate(optionButtonPrefab, optionsPanel.transform);
            var buttonText = button.GetComponentInChildren<TMP_Text>();
            buttonText.text = option.answer.text;
            button.GetComponent<Button>().onClick.AddListener(() => HandleOptionSelected(option.answer.id));

            if (option.answer.isCorrect)
            {
                totalCorrectAnswers++;
            }
        }

        Debug.Log("total correct answers: " + totalCorrectAnswers);
    }

    public void HandleOptionSelected(string optionId)
    {
        // Find the selected option
        PlaneLandingData.Step currentStep = gameData.steps[currentStepIndex];
        var selectedOption = currentStep.options.Find(option => option.answer.id == optionId);
        if (selectedOption == null) return;

        // Show feedback
        teacherMessage.GetComponentInChildren<TMP_Text>().text = selectedOption.answer.feedback;

        // Find and update the button visually
        Button clickedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Button>(); //rename to clickedButton

        if (selectedOption.answer.isCorrect)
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
        if (currentStep.selection_type == "single" && selectedOption.answer.isCorrect)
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

    /////////////////////////////// APPLY TRANSFORM STEP ///////////////////////////////
    void ApplyTransformationStep(PlaneLandingData.Step step)
    {
        ConfirmButton.SetActive(false);
        ContinueButton.SetActive(false);

        // Clear previous buttons
        foreach (Transform child in optionsPanel.transform)
        {
            Destroy(child.gameObject);
        }

        // Update teacher message
        teacherMessage.GetComponentInChildren<TMP_Text>().text = step.teacherMessage;


        // Display the parameter question and options
        /*var transformation = step.transformation;
        TransformationType transformationType = transformation.type;
        var parameter = transformation.parameters[0]; // TODO extend for transformations with more than one parameter

        if (step.options.Count == 0)
        {
            // This operation does not need any parameter --> execute the transformation directly
            ApplyTransformationToAirplane(transformation);
        }*/

        foreach (var option in step.options)
        {
            GameObject button = Instantiate(optionButtonPrefab, optionsPanel.transform);
            var btnText = button.GetComponentInChildren<TMP_Text>();
            btnText.text = option.answer.text;

            bool isCorrect = option.answer.isCorrect;
            string feedback = option.answer.feedback;

            button.GetComponent<Button>().onClick.AddListener(() =>
            {
                teacherMessage.GetComponentInChildren<TMP_Text>().text = feedback;


                Button clickedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Button>();
                Image btnImage = clickedButton.GetComponent<Image>();
                btnImage.color = isCorrect ? Color.green : Color.red;

                if (isCorrect)
                {
                    ApplyTransformationToAirplane(option.transformation);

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
                    StartCoroutine(WrongAnswerAnimation(option.transformation, 1.5f));
                }
            });
        }
    }


    void ApplyTransformationToAirplane(TransformationData transformation, bool correctAnswer = true, bool inverse = false) // TODO pripaadne zmenit na ApplyTransformation a brat GameObject z transformation.objectId
    { // TODO refactor so that the matrix is in separate function
        if (airplaneInstance == null) return;

        float[,] matrix = new float[3, 3];

        switch (transformation.type)
        {
            case TransformationType.Identity:
                Debug.Log("Identity -> no action needed");

                matrix = new float[,] {
                    { 1, 0, 0 },
                    { 0,  1, 0 },
                    {  0 , 0 , 1 }
                };

                break;
            case TransformationType.Rotation:
                float angle = transformation.parameters[0];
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
                break;

            case TransformationType.Translation:
                List<float> vector = transformation.parameters; // TODO maybe change type 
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

            case TransformationType.Scaling:
                // Handle uniform or non-uniform scaling
                // TODO
                break;

            default:
                Debug.LogWarning("Unhandled transformation type: " + transformation.type);
                break;
        }

        if (correctAnswer)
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
        transformNameText.text = transformation.type.ToString();
        cumulativeMatrixDisplayText.text = FormatMatrix3x3(cumulativeMatrix);



    }

    private IEnumerator WrongAnswerAnimation(TransformationData transformation, float seconds = 2f)
    {
        bool correctness = false;
        bool inverse = true;
        ApplyTransformationToAirplane(transformation, correctness, !inverse);
        yield return new WaitForSeconds(seconds);
        ApplyTransformationToAirplane(transformation, correctness, inverse); // wrong answer --> inverse operation

    }

    /////////////////////////////// FINAL STEP ///////////////////////////////

    private void FinalFeedbackStep(PlaneLandingData.Step step)
    {
        teacherMessage.GetComponentInChildren<TMP_Text>().text = step.teacherMessage;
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
// After applying transforamtion step show buttons for "continue" and "restart" or "go back" in case he notices he made a mistake
// Load airplane and runway from the path in json file