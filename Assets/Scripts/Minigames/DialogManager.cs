using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// TODO delete this

public class DialogManager : MonoBehaviour
{
    public List<GameObject> dialogPanels;
    private int currentIndex = 0;

    public void OnContinueButtonClicked()
    {
        currentIndex++;

        if (currentIndex < dialogPanels.Count)
        {
            dialogPanels[currentIndex].SetActive(true);
        }
        else
        {
            Debug.Log("All dialog panels have been shown.");
        }
    }
}
