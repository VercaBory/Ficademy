using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// TODO is this classed used in the end??


public class QuestionManager : MonoBehaviour
{

    /*public static QuestionManager Instance { get; private set; }*/ // TODO maybe use singleton pattern later

    public GameObject answerButtonPrefab;  // Prefab for the answer button
    public GameObject correctAnswerPrefab;
    //public GameObject wrongAnswerPrefab; // NOTE: It is better to disable interactivity of the button instead of replacing it with a prefab
    /*public GameObject gridLayoutObject; // The GameObject that has the GridLayoutGroup component
    public GameObject verticalLayoutObject;
    public GameObject horizontalLayoutObject;*/
    private Transform answersParent; // Parent for the answer buttons // TODO maybe we don't need this anymore

    public static event System.Action OnCorrectAnswerSelected;
    public static event System.Action OnWrongAnswerSelected;

    /*void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }*/

    /*public void SetQuestion(MultipleChoice data, GameObject questionPanel)
    {
        if (data == null)
        {
            Debug.LogError("Question data is empty.");
            return;
        }

        // Set the question text
        //questionText.text = data.question;
        TMP_Text questionText = questionPanel.GetComponentInChildren<TMP_Text>();
        questionText.text = data.question;
    }*/

    public void CreateButtonsVertically(MultipleChoice multipleChoice, GameObject verticalLayoutObject)
    {
        // Delete the existing buttons
        foreach (Transform child in verticalLayoutObject.transform)
        {
            Destroy(child.gameObject);
        }

        // Instantiate buttons as children of the vertical layout object
        foreach (var answer in multipleChoice.answers)
        {
            var button = Instantiate(answerButtonPrefab, verticalLayoutObject.transform);
            var text = button.GetComponentInChildren<TMP_Text>();
            text.text = answer.text;
            // TODO answer.imagePath
            button.GetComponent<Button>().onClick.AddListener(() => OnAnswerSelected(answer));
        }
    }

    public void CreateButtonsHorizontally(MultipleChoice multipleChoice, GameObject horizontalLayoutObject)
    {
        // Delete the existing buttons
        foreach (Transform child in horizontalLayoutObject.transform)
        {
            Destroy(child.gameObject);
        }

        // Instantiate buttons as children of the horizontal layout object
        foreach (var answer in multipleChoice.answers)
        {
            var button = Instantiate(answerButtonPrefab, horizontalLayoutObject.transform);
            var text = button.GetComponentInChildren<TMP_Text>();
            text.text = answer.text;
            button.GetComponent<Button>().onClick.AddListener(() => OnAnswerSelected(answer));
        }
    }

    public void CreateButtonsInGrid(MultipleChoice multipleChoice, GameObject gridLayoutObject, int rows, int columns)
    {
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
                if (index >= multipleChoice.answers.Count) break;

                var answer = multipleChoice.answers[index]; // Reference the correct answer object

                var button = Instantiate(answerButtonPrefab, gridLayoutObject.transform);
                var text = button.GetComponentInChildren<TMP_Text>();
                text.text = answer.text;
                button.GetComponent<Button>().onClick.AddListener(() => OnAnswerSelected(answer));

                index++;
            }
        }
        // Optionally add a `Grid Layout Group` to the `answersParent` to make the buttons form a grid.
    }

    void OnAnswerSelected(Answer selectedAnswer)
    {
        Button clickedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Button>();

        if (selectedAnswer.isCorrect)
        {
            //DisableAllButtons();
            //ReplaceWithPrefab(clickedButton, correctAnswerPrefab); // TODO tohle predelat tak jak je to v math guidu
            Debug.Log("This answer is correct");
            //clickedButton.GetComponent<Image>().color = new Color(120f / 255f, 192f / 255f, 145f / 255f);
            clickedButton.GetComponent<Image>().color = Color.green;
            OnCorrectAnswerSelected?.Invoke();
        }
        else
        {
            clickedButton.interactable = false; // Disable the button if the answer is wrong
            clickedButton.GetComponent<Image>().color = Color.red;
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
