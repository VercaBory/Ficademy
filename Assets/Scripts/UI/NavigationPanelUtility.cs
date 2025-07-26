using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public static class NavigationPanelUtility
{
    public static void SetupPanel(GameObject panel, bool showFlowButton, Action onButton = null, string evaluationText = "", string feedbackText = "", string buttonText = "Continue")
    {
        panel.SetActive(true);

        // TODO implement the button for adding to fact sheet
        //var factSheetButton = panel.transform.Find("AddToFactSheetButton");

        Transform flowButton = panel.transform.Find("FlowButton");
        if (flowButton != null)
        {
            if (showFlowButton) // Flow button can be for "Continue", "Confirm", etc.
            {
                flowButton.gameObject.SetActive(true);
                Transform buttonTextObj = flowButton.Find("ButtonText");
                if (buttonTextObj != null)
                    buttonTextObj.GetComponent<TextMeshProUGUI>().text = buttonText;

                var button = flowButton.GetComponent<Button>();
                if (button != null)
                {
                    button.onClick.RemoveAllListeners();
                    button.onClick.AddListener(() =>
                    {
                        panel.SetActive(false);
                        onButton?.Invoke();
                    });
                }
            }
            else
            {
                flowButton.gameObject.SetActive(false);
            }
        }

        var evaluation = panel.transform.Find("Feedback/EvaluationText");
        if (evaluation != null)
        {
            evaluation.GetComponent<TextMeshProUGUI>().text = evaluationText;
        }

        if (feedbackText != null)
        {
            var feedback = panel.transform.Find("Feedback/FeedbackText");
            feedback.GetComponent<TextMeshProUGUI>().text = feedbackText;
        }
    }
}
