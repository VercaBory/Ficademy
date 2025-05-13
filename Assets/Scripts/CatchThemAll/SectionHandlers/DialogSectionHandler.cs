using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class DialogSectionHandler
{
    public static void Handle(Step step, CatchThemAllManager manager, bool destroyMessages = false)
    {
        Debug.Log($"[Dialog] {step.speaker}: {step.text}");

        if(destroyMessages)
        {
            foreach (Transform child in manager.DialogSection.transform)
            {
                Object.Destroy(child.gameObject);
            }
        }


        if(step.speaker == "teacher"){
            GameObject newTeacherMessage = Object.Instantiate(manager.teacherMessagePrefab, manager.DialogSection.transform);
            newTeacherMessage.GetComponentInChildren<TMP_Text>().text = step.text;
        } else if (step.speaker == "student"){
            GameObject newTeacherMessage = Object.Instantiate(manager.studentMessagePrefab, manager.DialogSection.transform);
            newTeacherMessage.GetComponentInChildren<TMP_Text>().text = step.text;
        }
        
        // TODO: maybe don't do it as horizontal layout group, but just add to the end of the previous message
        
    }
}

// NOTE: this class is static and does not inherit MonoBehaviour, so for example we can't do Instantiate, but have to do Object.Instantiate