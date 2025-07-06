using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MultipleChoiceManager : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject teacherMessagePrefab; // Optional: use for scroll views where messages are instantiated
    public GameObject answerButtonPrefab;

    [Header("Default UI References")]
    //public TextMeshProUGUI questionParent; // Optional: for Platformer, where question is part of the scene
    public Transform answersParent;      // Optional: for Platformer, where question is part of the scene

    private Action<bool> onAnsweredCallback;
    private bool answered = false;
    private bool invokeOnAnyAnswer = false;

    // Setup the manager for a MultipleChoiceOptions
    public void Setup(
        //String question,
        MultipleChoiceOptions options,
        Action<bool> onAnswered,
        bool invokeOnAnyAnswer = false,
        //Transform questionParentOverride = null,
        Transform answersParentOverride = null)
    {
        answered = false;
        onAnsweredCallback = onAnswered;
        this.invokeOnAnyAnswer = invokeOnAnyAnswer;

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
        Transform aParent = answersParentOverride ?? answersParent;
        if (aParent == null)
        {
            Debug.LogError("Answers parent not set!");
            return;
        }
        ClearButtons(aParent);

        // Instantiate answer buttons
        for (int i = 0; i < options.answers.Count; i++)
        {
            var answer = options.answers[i];
            var buttonObj = Instantiate(answerButtonPrefab, aParent);
            var btn = buttonObj.GetComponent<Button>();
            var txt = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null) txt.text = answer.text;
            btn.onClick.AddListener(() => OnAnswerSelected(answer.isCorrect, btn, aParent));
        }
    }


    private void OnAnswerSelected(bool isCorrect, Button clickedButton, Transform aParent)
    {
        if (answered && isCorrect) return; // Prevent multiple correct callbacks

        if (isCorrect)
        {
            answered = true;
            if (clickedButton != null)
                clickedButton.GetComponent<Image>().color = Color.green;

            foreach (Transform child in aParent)
            {
                var btn = child.GetComponent<Button>();
                if (btn != null) btn.interactable = false;
            }

            onAnsweredCallback?.Invoke(true);
        }
        else
        {
            if (clickedButton != null)
            {
                clickedButton.interactable = false;
                clickedButton.GetComponent<Image>().color = Color.red;
            }
            if (invokeOnAnyAnswer)
            {
                onAnsweredCallback?.Invoke(false);
            }
            // If not, do NOT call the callback, allow more attempts
        }
    }
    private void ClearButtons(Transform parent)
    {
        foreach (Transform child in parent)
        {
            Destroy(child.gameObject);
        }
    }
}