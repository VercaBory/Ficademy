using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PairMatching : MonoBehaviour
{
    [SerializeField] private Transform panel;
    private Transform leftColumn;
    private Transform rightColumn;
    [SerializeField] private GameObject leftButtonPrefab;
    [SerializeField] private GameObject rightButtonPrefab;

    private Action onCompleteCallback;

    private List<MatchItem> leftButtons = new();
    private List<MatchItem> rightButtons = new();

    private MatchItem selected = null;
    private int matches = 0;
    private bool selectingLeft = true;

    public void Setup(Step step, Action onComplete)
    {
        onCompleteCallback = onComplete;
        leftColumn = panel.Find("LeftColumn");
        rightColumn = panel.Find("RightColumn");

        int answerCount = step.pairs.Length;
        float baseHeight = 500f;
        float height = answerCount >= 4 ? baseHeight : baseHeight * (answerCount / 4f);

        var panelRect = panel.GetComponent<RectTransform>();
        panelRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);

        Populate(step.pairs);
    }

    private void Populate(Pair[] pairs)
    {
        var left = new List<Pair>(pairs);
        var right = new List<Pair>(pairs);
        Shuffle(left);
        Shuffle(right);

        foreach (var pair in left)
        {
            var item = CreateButton(pair.left, pair.left, leftButtonPrefab, leftColumn, true);
            leftButtons.Add(item);
        }

        foreach (var pair in right)
        {
            var item = CreateButton(pair.left, pair.right, rightButtonPrefab, rightColumn, false);
            rightButtons.Add(item);
        }
    }

    private MatchItem CreateButton(string id, string text, GameObject prefab, Transform parent, bool isLeft)
    {
        var go = Instantiate(prefab, parent);
        go.GetComponentInChildren<TextMeshProUGUI>().text = text;

        var button = go.GetComponent<Button>();
        var item = new MatchItem { button = button, id = id, isLeft = isLeft };
        button.onClick.AddListener(() => OnButtonClick(item));
        return item;
    }

    private void OnButtonClick(MatchItem clicked)
    {

        bool isLeft = leftButtons.Contains(clicked);

        // First selection — accept anything
        if (selected == null)
        {
            Highlight(clicked, AppColors.Yellow);
            selected = clicked;
            selectingLeft = !isLeft; // flip to opposite side
            return;
        }

        // Second selection — only from opposite column
        if (isLeft == leftButtons.Contains(selected))
        {
            Debug.Log("Must select from opposite column!");
            Highlight(selected, Color.white);
            Highlight(clicked, AppColors.Yellow);
            selected = clicked;
            selectingLeft = !isLeft;
            return;
        }

        // Check for match
        if (clicked.id == selected.id)
        {
            Logger.LogPairMatched(selected.button.GetComponentInChildren<TextMeshProUGUI>().text,
                                  clicked.button.GetComponentInChildren<TextMeshProUGUI>().text,
                                  true);
            StartCoroutine(ShowMatchFeedback(clicked, selected));

            matches++;
            if (matches == leftButtons.Count)
            {
                Debug.Log("All matched");
                onCompleteCallback?.Invoke();
            }
        }
        else
        {
            Logger.LogPairMatched(selected.button.GetComponentInChildren<TextMeshProUGUI>().text,
                                  clicked.button.GetComponentInChildren<TextMeshProUGUI>().text,
                                  false);
            StartCoroutine(ShowMismatchFeedback(clicked, selected));
        }

        // Reset
        selected = null;
    }

    private void Highlight(MatchItem item, Color color)
    {
        var image = item.button.GetComponent<Image>();
        if (image != null)
            image.color = color;
    }


    private IEnumerator ShowMatchFeedback(MatchItem clicked, MatchItem selected)
    {
        Highlight(clicked, AppColors.Green);
        Highlight(selected, AppColors.Green);

        yield return new WaitForSeconds(0.5f);

        clicked.button.interactable = false;
        selected.button.interactable = false;

        yield return new WaitForSeconds(0.1f);

        Highlight(clicked, AppColors.Gray);
        Highlight(selected, AppColors.Gray);
    }

    private IEnumerator ShowMismatchFeedback(MatchItem a, MatchItem b)
    {
        Highlight(a, AppColors.Red);
        Highlight(b, AppColors.Red);

        yield return new WaitForSeconds(0.5f);

        Highlight(a, Color.white);
        Highlight(b, Color.white);
    }

    private void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = UnityEngine.Random.Range(i, list.Count);
            (list[i], list[rand]) = (list[rand], list[i]);
        }
    }

    class MatchItem
    {
        public Button button;
        public string id;
        public bool isLeft;
    }
}
