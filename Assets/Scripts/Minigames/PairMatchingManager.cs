using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;


// DELETE THIS FILE
public class PairMatchingManager : MonoBehaviour
{
    [System.Serializable]
    public class Pair
    {
        public int id;
        public string leftText;
        public string rightText;
    }

    [System.Serializable]
    public class PairList
    {
        public List<Pair> pairs;
    }

    [System.Serializable]
    public class MatchButton
    {
        public GameObject buttonObject;
        public int pairId;
        [HideInInspector] public string text;
        [HideInInspector] public bool isMatched = false;
    }

    public GameObject leftButtonPrefab;
    public GameObject rightButtonPrefab;
    public GameObject selectedPrefab;
    public GameObject donePrefab;

    public Transform leftColumnParent;
    public Transform rightColumnParent;

    private List<MatchButton> leftButtons = new List<MatchButton>();
    private List<MatchButton> rightButtons = new List<MatchButton>();
    private MatchButton selectedButton = null;
    private bool selectingLeft = true;
    private int matchedCount = 0;

    public static event System.Action OnMatchingCompleted;

    void Start()
    {
        LoadAndCreateButtons();
    }

    void LoadAndCreateButtons()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "pairMatching-dummy.json");
        string json = File.ReadAllText(path);
        PairList data = JsonUtility.FromJson<PairList>(json);

        // Create separate lists for left and right sides
        List<Pair> leftList = new List<Pair>(data.pairs);
        List<Pair> rightList = new List<Pair>(data.pairs);

        ShuffleList(leftList);
        ShuffleList(rightList);

        foreach (var pair in leftList)
        {
            var left = CreateMatchButton(pair.leftText, pair.id, leftButtonPrefab, leftColumnParent);
            leftButtons.Add(left);
        }

        foreach (var pair in rightList)
        {
            var right = CreateMatchButton(pair.rightText, pair.id, rightButtonPrefab, rightColumnParent);
            rightButtons.Add(right);
        }
    }

    void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rnd = Random.Range(i, list.Count);
            T temp = list[i];
            list[i] = list[rnd];
            list[rnd] = temp;
        }
    }


    MatchButton CreateMatchButton(string text, int pairId, GameObject prefab, Transform parent)
    {
        GameObject go = Instantiate(prefab, parent);
        TMP_Text tmp = go.GetComponentInChildren<TMP_Text>();
        if (tmp != null) tmp.text = text;

        var btn = new MatchButton
        {
            buttonObject = go,
            pairId = pairId,
            text = text
        };

        go.GetComponent<Button>().onClick.AddListener(() => OnButtonClick(btn));
        return btn;
    }

    void OnButtonClick(MatchButton clicked)
    {
        if (clicked.isMatched) return;

        bool isLeft = leftButtons.Contains(clicked);

        // FIRST selection — accept anything
        if (selectedButton == null)
        {
            ReplaceWithPrefab(clicked, selectedPrefab);
            selectedButton = clicked;
            selectingLeft = !isLeft; // flip to opposite side
            return;
        }

        // SECOND selection — only accept if from opposite column
        if (isLeft == leftButtons.Contains(selectedButton))
        {
            Debug.Log("Must select from opposite column!");
            return;
        }

        // Check if matched
        if (clicked.pairId == selectedButton.pairId)
        {
            ReplaceWithPrefab(clicked, donePrefab);
            ReplaceWithPrefab(selectedButton, donePrefab);
            clicked.isMatched = true;
            selectedButton.isMatched = true;
            matchedCount++;

            if (AllButtonsMatched())
            {
                Debug.Log("All pairs matched!");
                OnMatchingCompleted?.Invoke();
            }
        }
        else
        {
            /*ResetButton(clicked);
            ResetButton(selectedButton);*/
            StartCoroutine(ShowMismatchFeedback(clicked, selectedButton));
        }

        // Reset selection
        selectedButton = null;
    }


    void ReplaceWithPrefab(MatchButton btn, GameObject prefab)
    {
        Transform parent = btn.buttonObject.transform.parent;
        int index = btn.buttonObject.transform.GetSiblingIndex();
        Destroy(btn.buttonObject);

        GameObject newBtn = Instantiate(prefab, parent);
        newBtn.transform.SetSiblingIndex(index);

        var textComp = newBtn.GetComponentInChildren<TMP_Text>();
        if (textComp != null) textComp.text = btn.text;

        btn.buttonObject = newBtn;
        newBtn.GetComponent<Button>().onClick.AddListener(() => OnButtonClick(btn));
    }

    void ResetButton(MatchButton btn)
    {
        GameObject basePrefab = leftButtons.Contains(btn) ? leftButtonPrefab : rightButtonPrefab;
        ReplaceWithPrefab(btn, basePrefab);
    }

    IEnumerator ShowMismatchFeedback(MatchButton btn1, MatchButton btn2)
    {
        // Change color of both buttons to red
        SetButtonColor(btn1.buttonObject, Color.red);
        SetButtonColor(btn2.buttonObject, Color.red);

        yield return new WaitForSeconds(0.2f);

        // Change color of both buttons to white
        /*SetButtonColor(btn1.buttonObject, Color.white);
        SetButtonColor(btn2.buttonObject, Color.white);

        yield return new WaitForSeconds(0.2f);

        SetButtonColor(btn1.buttonObject, Color.red);
        SetButtonColor(btn2.buttonObject, Color.red);

        yield return new WaitForSeconds(0.2f);*/

        // Reset back to original visuals
        ResetButton(btn1);
        ResetButton(btn2);

        selectedButton = null;
    }

    void SetButtonColor(GameObject button, Color color)
    {
        var image = button.GetComponent<Image>();
        if (image != null)
        {
            image.color = color;
        }
    }

    bool AllButtonsMatched()
    {
        return matchedCount == leftButtons.Count;
    }
}
