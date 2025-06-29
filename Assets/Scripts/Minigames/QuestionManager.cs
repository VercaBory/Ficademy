using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class QuestionManager : MonoBehaviour
{
    [System.Serializable]
    public class Answer
    {
        public int id; // Unique identifier for the answer
        public AnswerType answerType;
        public string answerText;
        public bool isCorrect;
    }

    public enum AnswerType
    {
        PlainText, // Simple text answer, no action
        Geometric, // Add or remove geometric object (e.g., point, vector, function) in the current GeometryScene.
        Transformation, // Applying transformation (e.g., translation, rotation) to an existing geometric object
                        // TODO? Image? Daval by taky smysl? // Image answer (optional)

        // NOTE: Geometric and Transformation types can be only used if the question is asked already in the GeometryScene. Otherwise add step before the question that will load the GeometryScene.
    }

    [System.Serializable]
    public class QuestionData
    {
        public string question;
        public List<Answer> answers;
        public string layout;
        public int gridRows;
        public int gridColumns;
        public string imagePath = ""; // Optional: path to the image

        // TODO public bool randomizeAnswers; // TODO implement this feature
    }

    public GameObject answerButtonPrefab;  // Prefab for the answer button
    public GameObject correctAnswerPrefab;
    //public GameObject wrongAnswerPrefab; // NOTE: It is better to disable interactivity of the button instead of replacing it with a prefab
    public Transform answersParent;        // Parent for the answer buttons
    public GameObject questionPanel;
    public GameObject gridLayoutObject; // The GameObject that has the GridLayoutGroup component
    public GameObject verticalLayoutObject;
    public GameObject horizontalLayoutObject;

    private List<Answer> answers;

    public static event System.Action OnAnsweringCompleted;
    public static event System.Action OnWrongAnswerSelected;

    void Start()
    {
        //LoadAndCreateQuestion();
    }

    public void CreateQuestion(QuestionData data)
    {
        if (data == null)
        {
            Debug.LogError("Question data is empty. Loading dummy data file.");
            //string path = Path.Combine(Application.streamingAssetsPath, "multipleChoice-dummy-vertical.json");
            //string path = Path.Combine(Application.streamingAssetsPath, "multipleChoice-dummy-horizontal.json");
            string path = Path.Combine(Application.streamingAssetsPath, "multipleChoice-dummy-grid.json");
            string json = File.ReadAllText(path);
            data = JsonUtility.FromJson<QuestionData>(json);
        }


        // Set the question text
        //questionText.text = data.question;
        TMP_Text questionText = questionPanel.GetComponentInChildren<TMP_Text>();
        questionText.text = data.question;
        answers = data.answers;

        // Dynamically set layout group based on the layout type from the JSON
        // SetLayoutGroup(data.layout, data.gridRows, data.gridColumns);

        // Create buttons based on the layout type
        if (data.layout == "vertical")
        {
            CreateButtonsVertically();
        }
        else if (data.layout == "horizontal")
        {
            CreateButtonsHorizontally();
        }
        else if (data.layout == "grid")
        {
            CreateButtonsInGrid(data.gridRows, data.gridColumns);
        }
    }

    /*void SetLayoutGroup(string layoutType, int rows = 0, int columns = 0)
    {
        // Remove any existing layout group components (if any)
        var existingLayout = answersParent.GetComponent<LayoutGroup>();
        if (existingLayout != null)
        {
            Destroy(existingLayout);
        }

        // Add the appropriate layout group based on the layout type
        if (layoutType == "vertical")
        {
            var verticalLayout = answersParent.gameObject.AddComponent<VerticalLayoutGroup>();
            verticalLayout.spacing = 20;
            verticalLayout.childForceExpandWidth = true;
        }
        else if (layoutType == "horizontal")
        {
            var horizontalLayout = answersParent.gameObject.AddComponent<HorizontalLayoutGroup>();
            horizontalLayout.spacing = 20;
            horizontalLayout.childForceExpandHeight = false; 
            horizontalLayout.childAlignment = TextAnchor.UpperCenter; // Center the buttons horizontally
        }
        else if (layoutType == "grid")
        {
            var gridLayout = answersParent.gameObject.AddComponent<GridLayoutGroup>();
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = columns;  // Use the columns defined in JSON
            gridLayout.cellSize = new Vector2(300, 69);
            gridLayout.spacing = new Vector2(10, 10);
            gridLayout.childAlignment = TextAnchor.UpperCenter;
        }
    }*/

    void CreateButtonsVertically()
    {
        // Set the appropriate layout object visibility
        verticalLayoutObject.SetActive(true);
        gridLayoutObject.SetActive(false);
        horizontalLayoutObject.SetActive(false);

        // Delete the existing buttons
        foreach (Transform child in gridLayoutObject.transform)
        {
            Destroy(child.gameObject);
        }

        // Instantiate buttons as children of the vertical layout object
        foreach (var answer in answers)
        {
            var button = Instantiate(answerButtonPrefab, verticalLayoutObject.transform);
            var text = button.GetComponentInChildren<TMP_Text>();
            text.text = answer.answerText;
            button.GetComponent<Button>().onClick.AddListener(() => OnAnswerSelected(answer));
        }
    }

    void CreateButtonsHorizontally()
    {
        // Set the appropriate layout object visibility
        verticalLayoutObject.SetActive(false);
        gridLayoutObject.SetActive(false);
        horizontalLayoutObject.SetActive(true);

        // Delete the existing buttons
        foreach (Transform child in gridLayoutObject.transform)
        {
            Destroy(child.gameObject);
        }

        // Instantiate buttons as children of the horizontal layout object
        foreach (var answer in answers)
        {
            var button = Instantiate(answerButtonPrefab, horizontalLayoutObject.transform);
            var text = button.GetComponentInChildren<TMP_Text>();
            text.text = answer.answerText;
            button.GetComponent<Button>().onClick.AddListener(() => OnAnswerSelected(answer));
        }
    }

    void CreateButtonsInGrid(int rows, int columns)
    {
        // Set the appropriate layout object visibility
        verticalLayoutObject.SetActive(false);
        gridLayoutObject.SetActive(true);
        horizontalLayoutObject.SetActive(false);

        // TODO zkusit jeste vubec jde nastavovat pocet sloupcu a radku v gridu, jestli ne, tak to vyhodit z jsonu

        // Delete the existing buttons in the grid layout object
        foreach (Transform child in gridLayoutObject.transform)
        {
            Destroy(child.gameObject);
        }

        // Instantiate buttons as children of the grid layout object
        int index = 0;
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                if (index >= answers.Count) break;

                var answer = answers[index]; // Reference the correct answer object

                var button = Instantiate(answerButtonPrefab, gridLayoutObject.transform);
                var text = button.GetComponentInChildren<TMP_Text>();
                text.text = answer.answerText;
                button.GetComponent<Button>().onClick.AddListener(() => OnAnswerSelected(answer));

                index++;
            }
        }
        // Optionally, you can add a `Grid Layout Group` to the `answersParent` to make the buttons form a grid.
    }

    void OnAnswerSelected(Answer selectedAnswer)
    {
        Button clickedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Button>();

        /*GameObject newPrefab = selectedAnswer.isCorrect ? correctAnswerPrefab : wrongAnswerPrefab;

        ReplaceWithPrefab(clickedButton, newPrefab);*/

        if (selectedAnswer.isCorrect)
        {
            DisableAllButtons();
            ReplaceWithPrefab(clickedButton, correctAnswerPrefab); // TODO tohle predelat 
            OnAnsweringCompleted?.Invoke();
        }
        else
        {
            clickedButton.interactable = false; // Disable the button if the answer is wrong
            OnWrongAnswerSelected?.Invoke();
        }
    }

    void ReplaceWithPrefab(Button clickedButton, GameObject prefab)
    {
        // Get the parent container of the button (the layout group, like GridLayout)
        Transform parent = clickedButton.transform.parent;

        // Get the index of the clicked button in the hierarchy
        int index = clickedButton.transform.GetSiblingIndex();

        // Destroy the clicked button to replace it with the new one
        Destroy(clickedButton.gameObject);

        // Instantiate the new prefab button at the same position as the old button
        GameObject newButton = Instantiate(prefab, parent);

        // Ensure the new button is placed in the same position within the hierarchy
        newButton.transform.SetSiblingIndex(index);

        // Copy the button text from the old button to the new one
        TMP_Text newButtonText = newButton.GetComponentInChildren<TMP_Text>();
        TMP_Text oldButtonText = clickedButton.GetComponentInChildren<TMP_Text>();
        if (newButtonText != null && oldButtonText != null)
        {
            newButtonText.text = oldButtonText.text;
        }
    }

    void DisableAllButtons()
    {
        Button[] allButtons = answersParent.GetComponentsInChildren<Button>();
        foreach (Button btn in allButtons)
        {
            btn.interactable = false;
        }
    }

}
