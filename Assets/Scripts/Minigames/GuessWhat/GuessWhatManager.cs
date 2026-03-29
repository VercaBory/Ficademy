using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using Newtonsoft.Json;


public class GuessWhatManager : MonoBehaviour
{
    [Header("Chat System")]
    public Transform messageContainer; // Content of the scroll view
    public GameObject finalMessagePrefab;

    [Header("Scrolling")]
    public ScrollRect scrollRect;
    public float scrollSpeed = 5f;
    private Coroutine scrollCoroutine;

    [Header("Buttons")]
    public GameObject changeAnswerPanel;
    public GameObject finishPanel;

    [Header("Manager References")]
    public YesNoQuestionManager yesNoQuestionManager;

    private string jsonFileName;
    private List<GuessWhatData.TermData> terms;
    private GuessWhatData.TermData currentTerm;
    private int currentQuestionIndex = 0;

    [Header("Term Selector")]
    public TermSelector termSelector;

    public void OnChangeAnswerClicked() => OnChangeMyAnswer(); // Asign to the button in the changeAnswerPanel

    IEnumerator Start()
    {
        if (LectureSessionManager.jsonToLoad != null && LectureSessionManager.jsonToLoad != "")
        {
            jsonFileName = LectureSessionManager.jsonToLoad;
        }
        Debug.Log("Loading GuessWhat game data from: " + jsonFileName);

        changeAnswerPanel.SetActive(false);
        finishPanel.SetActive(false);

        bool finished = false;
        GuessWhatData jsonData = new GuessWhatData();

        yield return ContentLoader.FetchJson(jsonFileName, (json) =>
        {
            try
            {
                jsonData = JsonConvert.DeserializeObject<GuessWhatData>(json);
                terms = jsonData.terms;
            }
            catch (System.Exception ex)
            {
                Debug.LogError("Failed to parse GuessWhat JSON: " + ex.Message);
            }
            finished = true;
        }, (err) => { Debug.LogError("Failed to load GuessWhat JSON: " + err); finished = true; });

        while (!finished) yield return null;

        if (terms == null)
        {
            terms = new List<GuessWhatData.TermData>();
        }

        termSelector.ShowTerms(terms);
    }

    public void StartGameWithTerm(int index)
    {
        Debug.Log("Starting game with term: " + index);
        currentTerm = terms[index];
        currentQuestionIndex = 0;

        StartCoroutine(NextQuestionRoutine());
    }

    IEnumerator NextQuestionRoutine()
    {
        yield return new WaitForSeconds(0.4f);

        if (currentQuestionIndex >= currentTerm.questions.Count)
        {
            ShowFinalMessage();
            Debug.Log("All steps done");
            yield break;
        }

        Logger.LogStepShown(currentTerm.questions[currentQuestionIndex].questionText);

        yesNoQuestionManager.Setup(
            currentTerm.questions[currentQuestionIndex],
            (isCorrect) =>
            {
                if (isCorrect)
                {
                    changeAnswerPanel.SetActive(false);
                    finishPanel.SetActive(false);
                    currentQuestionIndex++;
                    StartCoroutine(NextQuestionRoutine());
                }
                else
                {
                    changeAnswerPanel.SetActive(true);
                    finishPanel.SetActive(false);
                }
                ScrollToBottomSmooth();
            },
            messageContainer
        );

        ScrollToBottomSmooth();
    }

    public void OnChangeMyAnswer()
    {
        // Remove the assistant’s corrective message and the wrong user answer message // TODO let teacher decide whether to remove the last message or not
        var lastMsg = messageContainer.GetChild(messageContainer.childCount - 1).gameObject;
        Destroy(lastMsg);

        // Set interactable state of buttons in the answer panel of the YesNoQuestionManager
        yesNoQuestionManager.SetButtonsInteractable(true);

        changeAnswerPanel.SetActive(false);
    }

    private void ShowFinalMessage()
    {
        var messageGO = Instantiate(finalMessagePrefab, messageContainer);
        messageGO.GetComponentInChildren<TMP_Text>().text = currentTerm.finalMessage;

        finishPanel.SetActive(true);

        ScrollToBottomSmooth();
    }

    public void EndLecture()
    {
        LectureSessionManager.OnLectureCompleted();
    }
    public void ScrollToBottomSmooth()
    {
        if (scrollCoroutine != null)
            StopCoroutine(scrollCoroutine);

        scrollCoroutine = StartCoroutine(ScrollToBottomSmoothCoroutine());
    }

    private IEnumerator ScrollToBottomSmoothCoroutine()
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
}