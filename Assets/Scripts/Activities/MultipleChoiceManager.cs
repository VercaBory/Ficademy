using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MultipleChoiceManager : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject answerButtonPrefab;

    [Header("Default UI References")]
    //public TextMeshProUGUI questionParent; // Optional: for Platformer, where question is part of the scene
    public Transform answersParent;      // Optional: for Platformer, where question is part of the scene

    [Header("Activities Managers")]
    public GeometryManager geometryManager;
    public ImageManager imageManager;

    private Action<bool, string> onAnsweredCallback;
    private bool invokeOnAnyAnswer = false;
    private bool terminateAfterAnyAnswer = false; // If true, disable all buttons after any answer (for platformer)
    private int totalCorrectAnswers = 0;
    private int correctAnswersSelected = 0;
    private string correctAnswerText = "";

    // Setup the manager for a MultipleChoice
    public void Setup(
        //String question,
        MultipleChoice multipleChoice,
        Action<bool, string> onAnswered,
        bool invokeOnAnyAnswer = false,
        bool terminateAfterAnyAnswer = false, // For platformer true, becuase any answer ends the question
                                              //Transform questionParentOverride = null,
        Transform answersParentOverride = null)
    {
        onAnsweredCallback = onAnswered;
        this.invokeOnAnyAnswer = invokeOnAnyAnswer;
        this.terminateAfterAnyAnswer = terminateAfterAnyAnswer;

        // Handle question text ---> TODO asi smazat, kdyz uz jsme vytahli otazku mimo tento manager
        /*TextMeshProUGUI qText = questionParent; // note: could be null
        if (questionParentOverride != null && teacherMessagePrefab != null)
        {
            var msgObj = Instantiate(teacherMessagePrefab, questionParentOverride);
            qText = msgObj.GetComponentInChildren<TextMeshProUGUI>();
        }
        if (qText != null)
            qText.text = question;
        */
        // Handle answers parent
        if (answersParentOverride)
        {
            answersParent = answersParentOverride;
        }
        if (answersParent == null)
        {
            Debug.LogError("Answers parent not set!");
            return;
        }
        ClearButtons(answersParent);

        totalCorrectAnswers = 0;
        correctAnswersSelected = 0;

        // Check if any answer text is longer than 30 characters
        int maxLength = 0;
        foreach (var answer in multipleChoice.answers)
        {
            if (answer.text.Length > maxLength)
            {
                maxLength = answer.text.Length;
            }
        }

        // Compute new button size if needed
        int newHeight = 69; // Default height
        int newWidth = 300; // Default width
        bool needsResize = maxLength > 30 && answersParent.GetComponent<HorizontalLayoutGroup>() != null;
        if (needsResize)
        {
            int answerCount = multipleChoice.answers.Count;
            float maxTotalWidth = 1450f;
            float minButtonWidth = 300f;
            float maxButtonWidth = maxTotalWidth / answerCount;
            newWidth = Mathf.Clamp(Mathf.RoundToInt(maxButtonWidth), Mathf.RoundToInt(minButtonWidth), Mathf.RoundToInt(maxTotalWidth));

            // Estimate characters per line based on button width and font size
            int charsPerLine = Mathf.FloorToInt((newWidth / 300f) * 15f);
            int lines = Mathf.CeilToInt((float)maxLength / charsPerLine);
            newHeight = Mathf.Max(100, lines * 50); // Minimum height 100

            // Set parent width if needed
            var parentRect = answersParent.GetComponent<RectTransform>();
            if (parentRect != null)
            {
                //parentRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Min(maxTotalWidth, newWidth * answerCount));
                parentRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, newHeight + 10);
            }
        }



        // Instantiate answer buttons
        for (int i = 0; i < multipleChoice.answers.Count; i++)
        {
            Answer answer = multipleChoice.answers[i];
            if (answer.isCorrect)
            {
                totalCorrectAnswers++;
                correctAnswerText = answer.text; // Store the correct answer text
            }
            GameObject buttonObj = Instantiate(answerButtonPrefab, answersParent);

            if (needsResize)
            {
                buttonObj.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, newWidth);
                buttonObj.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, newHeight);
            }

            var btn = buttonObj.GetComponent<Button>();
            var txt = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null) txt.text = answer.text;
            btn.onClick.AddListener(() => OnAnswerSelected(answer, btn));
        }
    }


    private void OnAnswerSelected(Answer answer, Button clickedButton)
    {

        Logger.LogAnswerClicked(answer.text, answer.isCorrect);

        // Geometric action
        if (answer.action.actionType == ActionType.Geometric)
        {
            var geomData = answer.action.geometricData;
            if (geomData != null)
            {

                if (geomData.isNewScene)
                {
                    Debug.Log("Setting up new geometry scene");
                    var panel = Instantiate(geometryManager.gridPrefab, answersParent.parent);
                    geometryManager.Setup(geomData, panel.GetComponent<RectTransform>());
                }

                geometryManager.HandleGeometryScene(geomData);

            }
        }

        // Transformation action
        if (answer.action.actionType == ActionType.Transformation)
        {
            var transformationData = answer.action.transformationData;
            // TODO validity check?

            geometryManager.HandleTransformation(transformationData, revertAfter: !answer.isCorrect);
            geometryManager.DisplayTransformationMatrix(transformationData.matrixData);
        }

        // Replace image action
        if (answer.action.actionType == ActionType.Image)
        {
            var imageData = answer.action.imageData;
            if (imageData != null)
            {
                imageManager.ShowImage(imageData);
            }
        }

        // Handle the answer
        if (answer.isCorrect)
        {
            correctAnswersSelected++;

            if (totalCorrectAnswers == 1)
            {
                foreach (Transform child in answersParent)
                {
                    var btn = child.GetComponent<Button>();
                    if (btn != null)
                    {
                        btn.interactable = false;
                        if (btn.GetComponent<Image>().color == Color.white)
                        {
                            btn.GetComponent<Image>().color = AppColors.Gray;
                        }
                    }
                }
            }

            if (clickedButton != null) // NOTE: this has to be set last
            {
                clickedButton.GetComponent<Image>().color = AppColors.Green;
                clickedButton.interactable = false;
            }

            onAnsweredCallback?.Invoke(true, answer.feedback);
        }
        else
        {
            if (clickedButton != null)
            {
                clickedButton.interactable = false;
                clickedButton.GetComponent<Image>().color = AppColors.Red;
            }

            if (invokeOnAnyAnswer)
            {
                onAnsweredCallback?.Invoke(false, answer.feedback);
            } // If not, do NOT call the callback, allow more attempts

            if (terminateAfterAnyAnswer)
            {
                // Disable all buttons
                foreach (Transform child in answersParent)
                {
                    var btn = child.GetComponent<Button>();
                    if (btn != null)
                    {
                        btn.interactable = false;
                        if (btn.GetComponent<Image>().color == Color.white)
                        {
                            btn.GetComponent<Image>().color = AppColors.Gray;
                        }
                    }
                }
            }
        }
    }

    private void ClearButtons(Transform parent)
    {
        foreach (Transform child in parent)
        {
            Destroy(child.gameObject);
        }
    }

    public bool SomeCorrectAnswerSelected()
    {
        return correctAnswersSelected > 0;
    }

    public bool AllCorrectAnswersSelected()
    {
        return correctAnswersSelected == totalCorrectAnswers;
    }

    public bool HasMoreCorrectAnswers()
    {
        return totalCorrectAnswers > 1;
    }
    public void ResetAnswers()
    {
        correctAnswersSelected = 0;
        foreach (Transform child in answersParent)
        {
            child.GetComponent<Button>().interactable = true;
            child.GetComponent<Image>().color = Color.white;
            correctAnswersSelected = 0;
        }

    }

    public string GetCorrectAnswerText()
    {
        if (totalCorrectAnswers == 1)
        {
            return correctAnswerText;
        }
        else
        {
            return "There were multiple correct answers :(";
            // TODO maybe concatenate all correct answers?
        }
    }

}