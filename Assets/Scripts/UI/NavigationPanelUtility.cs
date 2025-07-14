using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public static class NavigationPanelUtility
{
    public static void SetupPanel(GameObject panel, bool isContinue, Action onContinue = null, string evaluationText = "", string feedbackText = "")
    {
        panel.SetActive(true);

        Transform flowButton = panel.transform.Find("FlowButton");
        if (flowButton != null)
        {
            if (isContinue)
            {
                flowButton.gameObject.SetActive(true);
                Transform buttonText = flowButton.Find("ButtonText");
                if (buttonText != null)
                    buttonText.GetComponent<TextMeshProUGUI>().text = "Continue";

                var button = flowButton.GetComponent<Button>();
                if (button != null)
                {
                    button.onClick.RemoveAllListeners();
                    button.onClick.AddListener(() =>
                    {
                        panel.SetActive(false);
                        onContinue?.Invoke();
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
