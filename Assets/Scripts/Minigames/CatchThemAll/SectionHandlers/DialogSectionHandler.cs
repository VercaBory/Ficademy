using UnityEngine;
using UnityEngine.UI;
using TMPro;

// TODO maybe implement this same as in Math Guide

public static class DialogSectionHandler
{
    public static void Handle(CatchThemAllData.Step step, CatchThemAllManager manager, bool destroyMessages = false)
    {
        Debug.Log($"[Dialog] {step.speaker}: {step.message}");

        if (destroyMessages)
        {
            foreach (Transform child in manager.DialogSection.transform)
            {
                Object.Destroy(child.gameObject);
            }
        }

        // TODO: maybe don't do it as horizontal layout group, but just add to the end of the previous message
        if (step.speaker == "teacher")
        {
            GameObject newTeacherMessage = Object.Instantiate(manager.teacherMessagePrefab, manager.DialogSection.transform);
            newTeacherMessage.GetComponentInChildren<TMP_Text>().text = step.message;
        }
        else if (step.speaker == "student")
        {
            GameObject newTeacherMessage = Object.Instantiate(manager.studentMessagePrefab, manager.DialogSection.transform);
            newTeacherMessage.GetComponentInChildren<TMP_Text>().text = step.message;
        }

        manager.optionsPanel.SetActive(false);
        if (step.interaction == Interaction.MultipleChoice)
        {
            manager.optionsPanel.SetActive(true);
            // TODO
        }
        else if (step.interaction == Interaction.Continue)
        {
            manager.optionsPanel.SetActive(false);
            // TODO
        }


    }
}

// NOTE: this class is static and does not inherit MonoBehaviour, so for example we can't do Instantiate, but have to do Object.Instantiate