using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class TermSelector : MonoBehaviour
{
    public GameObject termSelectionPanel;
    public GameObject termButtonPrefab;
    public Transform buttonParent;

    public GuessWhatManager guessWhatManager;

    private List<GuessWhatData.TermData> terms;
    // TODO tohle by slo predelat na pouziti MultipleChoice, ale je to zbytecne ted delat

    public void ShowTerms(List<GuessWhatData.TermData> termList)
    {
        terms = termList;
        termSelectionPanel.SetActive(true);

        // Clear existing buttons
        foreach (Transform child in buttonParent)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < terms.Count; i++)
        {
            var term = terms[i];
            GameObject buttonObj = Instantiate(termButtonPrefab, buttonParent);
            buttonObj.GetComponentInChildren<TMP_Text>().text = term.term;

            int index = i; // Capture the current index
            buttonObj.GetComponent<Button>().onClick.AddListener(() =>
            {
                SelectTerm(index);
            });
        }
    }

    private void SelectTerm(int selectedIndex)
    {
        Logger.LogGuessWhatTermChosen(terms[selectedIndex].term);
        termSelectionPanel.SetActive(false);
        guessWhatManager.StartGameWithTerm(selectedIndex);
    }
}
