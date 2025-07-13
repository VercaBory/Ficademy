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

    [Header("Activities Managers")]
    public GeometryManager geometryManager;

    private Action<bool, string> onAnsweredCallback;
    private bool answered = false;
    private bool invokeOnAnyAnswer = false;

    // Setup the manager for a MultipleChoiceOptions
    public void Setup(
        //String question,
        MultipleChoiceOptions options,
        Action<bool, string> onAnswered,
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
            Answer answer = options.answers[i];
            var buttonObj = Instantiate(answerButtonPrefab, aParent);
            var btn = buttonObj.GetComponent<Button>();
            var txt = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null) txt.text = answer.text;
            btn.onClick.AddListener(() => OnAnswerSelected(answer, btn, aParent));
        }
    }


    private void OnAnswerSelected(Answer answer, Button clickedButton, Transform aParent)
    {
        if (answered && answer.isCorrect) return; // Prevent multiple correct callbacks

        if (answer.action.actionType == ActionType.Geometric)
        {
            // Handle geometric action
            var geomData = answer.action.geometricData;
            if (geomData != null)
            {

                if (geomData.isNewScene)
                {
                    Debug.Log("Setting up new geometry scene");
                    var panel = Instantiate(geometryManager.geometryPrefab, aParent.parent);
                    geometryManager.Setup(geomData, panel.GetComponent<RectTransform>());
                }

                geometryManager.HandleGeometryScene(geomData);

            }
        }

        if (answer.action.actionType == ActionType.Transformation)
        {
            // Handle transforamtion action
            var transformationData = answer.action.transformationData;
            //TODO
        }

        if (answer.isCorrect)
        {
            answered = true;
            if (clickedButton != null)
                clickedButton.GetComponent<Image>().color = Color.green;

            foreach (Transform child in aParent)
            {
                var btn = child.GetComponent<Button>();
                if (btn != null) btn.interactable = false;
            }

            onAnsweredCallback?.Invoke(true, answer.feedback);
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
                onAnsweredCallback?.Invoke(false, answer.feedback);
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