using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class YesNoQuestionManager : MonoBehaviour
{
    [Header("Chat System")]
    public GameObject questionMessagePrefab;
    public GameObject answerButtonPrefab;
    public GameObject answerPanelPrefab;
    public GameObject feedbackMessagePrefab;
    private bool invokeOnAnyAnswer = true; // Means that it will finish the activity after any answer is selected
                                           // TODO implement logic for invokeOnAnyAnswer == false
                                           // it won't disable the other button for example (useful for math guide)

    private Transform lastAnswersParent; // Store the last answers parent for changing answer functionality

    // Setup the manager for a YesNoQuestion
    public void Setup(
        YesNoQuestion question,
        Action<bool> onAnswered,
        Transform messageContainer,
        bool invokeOnAnyAnswer = true)
    //Transform answersParent)
    {
        // Set the allowChangeAnswer flag
        this.invokeOnAnyAnswer = invokeOnAnyAnswer;

        // Instantiate question text
        var qObj = Instantiate(questionMessagePrefab, messageContainer);
        var qText = qObj.GetComponentInChildren<TextMeshProUGUI>();
        if (qText != null) qText.text = question.questionText;

        // Instantiate answer panel
        var answersParent = Instantiate(answerPanelPrefab, messageContainer);
        lastAnswersParent = answersParent.transform; // Store this

        // Instantiate Yes button
        var yesBtnObj = Instantiate(answerButtonPrefab, answersParent.transform);
        var yesBtn = yesBtnObj.GetComponent<Button>();
        var yesTxt = yesBtnObj.GetComponentInChildren<TextMeshProUGUI>();
        if (yesTxt != null) yesTxt.text = "Yes";
        yesBtn.onClick.AddListener(() => OnAnswerSelected(true, question, yesBtn, onAnswered, messageContainer, answersParent.transform));

        // Instantiate No button
        var noBtnObj = Instantiate(answerButtonPrefab, answersParent.transform);
        var noBtn = noBtnObj.GetComponent<Button>();
        var noTxt = noBtnObj.GetComponentInChildren<TextMeshProUGUI>();
        if (noTxt != null) noTxt.text = "No";
        noBtn.onClick.AddListener(() => OnAnswerSelected(false, question, noBtn, onAnswered, messageContainer, answersParent.transform));
    }

    private void OnAnswerSelected(
        bool pickedYes,
        YesNoQuestion question,
        Button clickedButton,
        Action<bool> onAnswered,
        Transform messageContainer,
        Transform answersContainer)
    {

        // Disable both buttons
        foreach (Transform child in answersContainer)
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

        // Evaluate the answer
        bool isCorrect = (pickedYes && question.correctAnswer == YesNoAnswer.Yes) ||
                         (!pickedYes && question.correctAnswer == YesNoAnswer.No);

        Logger.LogAnswerClicked(pickedYes ? "Yes" : "No", isCorrect);

        if (clickedButton != null)
        {
            clickedButton.GetComponent<Image>().color = isCorrect ? AppColors.Green : AppColors.Red;
        }

        if (isCorrect)
        {
            onAnswered?.Invoke(true);
        }
        else
        {
            // Show corrective feedback
            var feedbackObj = Instantiate(feedbackMessagePrefab, messageContainer);
            var feedbackText = feedbackObj.GetComponentInChildren<TextMeshProUGUI>();
            if (feedbackText != null) feedbackText.text = question.correctiveFeedback;
            onAnswered?.Invoke(false);
        }
    }

    public void SetButtonsInteractable(bool interactable)
    {
        // Find all buttons in the answer panel and set their interactable state
        foreach (Transform answerButton in lastAnswersParent)
        {
            var button = answerButton.GetComponent<Button>();
            if (button != null)
            {
                button.interactable = interactable;
                if (button.GetComponent<Image>().color == AppColors.Gray)
                {
                    button.GetComponent<Image>().color = Color.white;
                }
            }
        }
    }
}