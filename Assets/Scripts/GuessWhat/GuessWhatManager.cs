using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class GuessWhatManager : MonoBehaviour
{
    // TODOs: 
    // - Fix scrolling
    // - Add long message prefab for teacher and assistant
    // - Decide if I want to delete wrong user answer message or not

    [Header("Chat System")]
    public GameObject teacherMessagePrefab; // TODO pridat jeste i long message prefab
    public GameObject asistentMessagePrefab; // TODO pridat jeste i long message prefab
    public GameObject userMessagePrefab;
    public Transform messageContainer; // Content of the scroll view

    [Header("Scrolling")]
    public ScrollRect scrollRect;
    public float scrollSpeed = 5f;
    private Coroutine scrollCoroutine;

    [Header("Buttons")]
    public GameObject yesNoPanel;
    public GameObject changeAnswerPanel;
    public GameObject finishPanel;

    //[Header("Term Display")]
    //public TextMeshProUGUI termText;

    private string jsonFileName = "Courses/DummyCourse/Chapter 1/Block 2/GuessWhat-dummy.json";
    private List<GuessTermData> terms;
    private GuessTermData currentTerm;
    private int currentQuestionIndex = 0;

    [Header("Term Selector")]
    public TermSelector termSelector;

    private bool waitingForAnswer = false;
    private bool isRetrying = false;

    public void OnYesClicked() => OnAnswer("yes");
    public void OnNoClicked() => OnAnswer("no");
    public void OnChangeAnswerClicked() => OnChangeMyAnswer();

    void Start()
    {
        if (LectureSessionManager.jsonToLoad != null && LectureSessionManager.jsonToLoad != "")
        {
            jsonFileName = LectureSessionManager.jsonToLoad;
        }
        Debug.Log("Loading CatchThemAll game data from: " + jsonFileName);

        yesNoPanel.SetActive(false);
        changeAnswerPanel.SetActive(false);
        finishPanel.SetActive(false);
        LoadQuestions();
        termSelector.ShowTerms(terms);
    }

    void LoadQuestions()
    {
        string path = Path.Combine(Application.streamingAssetsPath, jsonFileName);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            terms = JsonUtilityWrapper.FromJson<GuessTermDataList>("{\"terms\":" + json + "}").terms;
        }
        else
        {
            Debug.LogError("JSON file not found: " + path);
        }
    }

    public void StartGameWithTerm(int index)
    {
        Debug.Log("Starting game with term: " + index);
        currentTerm = terms[index];
        currentQuestionIndex = 0;
        //termText.text = currentTerm.term;

        StartCoroutine(NextQuestionRoutine());
    }

    IEnumerator NextQuestionRoutine()
    {
        yield return new WaitForSeconds(0.4f);

        if (currentQuestionIndex >= currentTerm.questions.Count - 1)
        {
            AddMessage(currentTerm.questions[currentQuestionIndex].questionText, "computer");
            yesNoPanel.SetActive(false);
            changeAnswerPanel.SetActive(false);
            finishPanel.SetActive(true);
            ScrollToBottomSmooth();
            yield break;
        }

        yesNoPanel.SetActive(false);
        changeAnswerPanel.SetActive(false);

        AddMessage(currentTerm.questions[currentQuestionIndex].questionText, "computer");

        //yield return new WaitForSeconds(0.5f);
        yesNoPanel.SetActive(true);
        waitingForAnswer = true;

        ScrollToBottomSmooth();
    }

    public void OnAnswer(string answer)
    {
        if (!waitingForAnswer) return;
        waitingForAnswer = false;

        AddMessage(answer.ToUpper(), "student");

        var question = currentTerm.questions[currentQuestionIndex];
        bool isCorrect = answer.ToLower() == question.correctAnswer.ToLower();

        if (isCorrect)
        {
            yesNoPanel.SetActive(false);
            changeAnswerPanel.SetActive(false);
            currentQuestionIndex++;
            StartCoroutine(NextQuestionRoutine());
        }
        else
        {
            AddMessage(question.correctiveFeedback, "assistant");
            yesNoPanel.SetActive(true);
            changeAnswerPanel.SetActive(true);
        }

        ScrollToBottomSmooth();
    }

    public void OnChangeMyAnswer()
    {
        // Remove the assistant’s corrective message and the wrong user answer message
        var lastMsg = messageContainer.GetChild(messageContainer.childCount - 1).gameObject;
        var userMsg = messageContainer.GetChild(messageContainer.childCount - 2).gameObject;
        Destroy(lastMsg);
        Destroy(userMsg);

        yesNoPanel.SetActive(true);
        changeAnswerPanel.SetActive(false);
        waitingForAnswer = true;
    }

    void AddMessage(string text, string speaker)
    {
        GameObject msg;
        if (speaker == "student")
        {
            msg = Instantiate(userMessagePrefab, messageContainer);
        }
        else if (speaker == "assistant")
        {
            msg = Instantiate(asistentMessagePrefab, messageContainer);
        }
        else
        {
            msg = Instantiate(teacherMessagePrefab, messageContainer);
        }
        var tmp = msg.GetComponentInChildren<TextMeshProUGUI>();
        tmp.text = text;

        // Optional: add styling class/tag here
        /*msg.name = speaker + "_msg";

        // You could also color/align based on speaker
        var layout = msg.GetComponent<HorizontalLayoutGroup>();
        if (layout != null)
        {
            layout.childAlignment = speaker switch
            {
                "student" => TextAnchor.MiddleRight,
                "assistant" => TextAnchor.MiddleLeft,
                _ => TextAnchor.UpperLeft
            };
        }*/
    }

    void ScrollToBottom()
    {
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
        Canvas.ForceUpdateCanvases();
    }

    public void ScrollToBottomSmooth()
    {
        if (scrollCoroutine != null)
            StopCoroutine(scrollCoroutine);

        scrollCoroutine = StartCoroutine(SmoothScrollToBottom());
    }

    private IEnumerator SmoothScrollToBottom()
    {
        Canvas.ForceUpdateCanvases(); // Make sure layout is up to date
        float start = scrollRect.verticalNormalizedPosition;
        float end = 0f;
        float elapsed = 0f;

        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime * scrollSpeed;
            scrollRect.verticalNormalizedPosition = Mathf.Lerp(start, end, elapsed);
            yield return null;
        }

        scrollRect.verticalNormalizedPosition = end;
    }

    // JSON classes
    [System.Serializable]
    public class GuessTermDataList { public List<GuessTermData> terms; }

    [System.Serializable]
    public class GuessTermData
    {
        public string term;
        public List<Question> questions;
    }

    [System.Serializable]
    public class Question
    {
        public string questionText;
        public string correctAnswer;
        public string correctiveFeedback;
    }

    public static class JsonUtilityWrapper
    {
        public static T FromJson<T>(string json)
        {
            return JsonUtility.FromJson<T>(json);
        }
    }
}
