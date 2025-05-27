using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class MathGuideManager : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject teacherMessagePrefab;
    public GameObject asistentMessagePrefab;
    public GameObject userMessagePrefab;
    public GameObject answerButtonPrefab;
    public GameObject yesNoButtonsPrefab;
    public GameObject multipleChoicePrefab;
    public GameObject matchPairsPrefab;
    public GameObject flashcardPrefab; /// rename to flashcardPanelPrefab
    public GameObject continueButtonPrefab;
    public GameObject functionGraphPrefab;

    //public FlashCardsManager flashcardPrefab; // TODO tohle asi udelat jako object ve flashcardPrefab (identicky tomu jak je to u matchPairdPrefab)


    [Header("Layout")]
    public Transform messageContainer;
    public ScrollRect scrollRect;

    private string jsonFileName = "Courses/DummyCourse/Chapter 1/Block 1/MathGuide-level1.json";

    private List<Step> steps;
    private int currentStep = 0;
    private bool awaitingResponse = false;

    [System.Serializable]
    public class Step
    {
        public string type;
        public string speaker;
        public string message;
        public string interaction; // options: yesno, multiple_choice, match_pairs, flashcard, continue, function
        public string correctAnswer;
        public string[] options;
        public int correctIndex;
        public Pair[] pairs; // only interaction=="match_pairs"
        public Flashcard[] flashcards; // only interaction=="flashcard"
        public string functionDefinition; // only for interaction=="function".  i.e. x^2 + 3x + 2
    }

    [System.Serializable]
    public class Pair
    {
        public string left;
        public string right;
    }

    [System.Serializable]
    public class Flashcard
    {
        public string frontText;
        public string backText;
    }
    // TODO jdou tyhle typy dat do trid jednotlivych manageru??

    void Start()
    {
        if (LectureSessionManager.jsonToLoad != null && LectureSessionManager.jsonToLoad != "")
        {
            jsonFileName = LectureSessionManager.jsonToLoad;
        }
        Debug.Log("Loading CatchThemAll game data from: " + jsonFileName);
        LoadJson();
        StartCoroutine(PlaySteps());
    }

    void LoadJson()
    {
        string path = Path.Combine(Application.streamingAssetsPath, jsonFileName);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            steps = JsonUtilityWrapper.FromJsonArray<Step>(json);
            // TODO use Newtonsoft.Json instead of JsonUtilityWrapper to support more complex JSON structures like nested objects
        }
        else
        {
            Debug.LogError("JSON not found: " + path);
        }
    }

    IEnumerator PlaySteps()
    {
        while (currentStep < steps.Count)
        {
            Step step = steps[currentStep];

            AddMessage(step.message, step.speaker);
            yield return new WaitForSeconds(0.5f);
            SpawnInteraction(step);
            yield return new WaitForSeconds(1.5f);

            yield return new WaitUntil(() => !awaitingResponse);
            currentStep++;
        }
    }

    public void AddMessage(string text, string speaker)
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

        StartCoroutine(ScrollToBottom());
    }

    void SpawnInteraction(Step step)
    {
        Debug.Log("Spawning interaction: " + step.interaction);
        awaitingResponse = true;

        switch (step.interaction)
        {
            case "yesno":
                InstantiateYesNo(step);
                break;

            case "multiple_choice":
                InstantiateMultipleChoice(step);
                break;

            case "match_pairs":
                InstantiateMatchPairs(step);
                break;

            case "flashcard":
                InstantiateFlashcard(step);
                break;

            case "function":
                InstaniateFunction(step);
                break;

            case "continue":
                InstantiateContinue();
                break;

            default:
                Debug.LogWarning("Unknown type of interaction");
                break;

        }
        Debug.Log("Interaction spawned");
    }

    void InstantiateYesNo(Step step)
    {
        var buttons = Instantiate(yesNoButtonsPrefab, messageContainer);
        buttons.transform.Find("YesButton").GetComponent<Button>().onClick.AddListener(() => HandleAnswer("yes" == step.correctAnswer ? true : false, step));
        buttons.transform.Find("NoButton").GetComponent<Button>().onClick.AddListener(() => HandleAnswer("no" == step.correctAnswer ? true : false, step));
        StartCoroutine(ScrollToBottom());
    }

    void InstantiateMultipleChoice(Step step)
    {
        //var multipleChoicePanel = Instantiate(multipleChoicePrefab, messageContainer);
        var multipleChoicePanel = Instantiate(multipleChoicePrefab, messageContainer);
        var allButtons = CreateButtonsHorizontally(multipleChoicePanel, step.options.Length); // TODO tohle asi muzu dat dovnitr te fce at nemam dva for loopy
        var options = allButtons.GetComponentsInChildren<Button>();
        Debug.Log("correctIndex: " + step.correctIndex);
        for (int i = 0; i < options.Length && i < step.options.Length; i++)
        {
            options[i].GetComponentInChildren<TextMeshProUGUI>().text = step.options[i];
            int index = i; // IMPORTANT: Capture the current value of i
            options[i].onClick.AddListener(() => HandleAnswer(index == step.correctIndex ? true : false, step));
        }
        StartCoroutine(ScrollToBottom());
    }

    GameObject CreateButtonsHorizontally(GameObject multipleChoicePanel, int buttonsCount)
    {
        // Delete the existing buttons
        foreach (Transform child in multipleChoicePanel.transform)
        {
            Destroy(child.gameObject);
        }

        // Instantiate buttons as children of the horizontal layout object
        for (int i = 0; i < buttonsCount; i++)
        {
            var button = Instantiate(answerButtonPrefab, multipleChoicePanel.transform);
            /*var text = button.GetComponentInChildren<TMP_Text>();
            text.text = answer.answerText;
            button.GetComponent<Button>().onClick.AddListener(() => OnAnswerSelected(answer));*/
        }
        return multipleChoicePanel;
    }

    void InstantiateMatchPairs(Step step)
    {

        Debug.Log("MatchPairs");
        /*Instantiate(matchPairsPrefab, messageContainer); // implement logic later
        awaitingResponse = false;*/

        GameObject panel = Instantiate(matchPairsPrefab, messageContainer);
        var matchUI = panel.GetComponentInChildren<PairMatching>();
        matchUI.Setup(step, () => // TODO tady mi to pada s null reference...
        {
            AddMessage("All pairs matched!", "assistant");
            awaitingResponse = false;
        });

        StartCoroutine(ScrollToBottom());
    }

    void InstantiateFlashcard(Step step)
    {
        /*var flashcard = Instantiate(flashcardPrefab, messageContainer);
        var tmp = flashcard.GetComponentInChildren<TextMeshProUGUI>();
        tmp.text = step.flashcard.front;

        Button flip = flashcard.GetComponentInChildren<Button>();
        flip.onClick.AddListener(() => tmp.text = tmp.text == step.flashcard.front ? step.flashcard.back : step.flashcard.front);

        StartCoroutine(ScrollToBottom());
        awaitingResponse = false;*/

        var panel = Instantiate(flashcardPrefab, messageContainer); // Or wherever you place it
        var flashcardUI = panel.GetComponentInChildren<FlashCardsManager>();
        flashcardUI.Setup(step, () =>
        {
            Debug.Log("Flashcard completed");
            //NextStep();
            awaitingResponse = false;

        });

        StartCoroutine(ScrollToBottom());
    }

    void InstantiateContinue()
    {
        var button = Instantiate(continueButtonPrefab, messageContainer);
        button.GetComponentInChildren<Button>().onClick.AddListener(() =>
        {
            //AddMessage("Continue", "student");
            Destroy(button);
            awaitingResponse = false;
        });

        StartCoroutine(ScrollToBottom());
    }

    void InstaniateFunction(Step step)
    {

        Debug.Log("Function interaction: " + step.type);
        //AddMessage("Function interaction not implemented yet.", "assistant");
        var graph = Instantiate(functionGraphPrefab, messageContainer);
        var graphHandler = graph.GetComponentInChildren<GraphHandler>();
        graphHandler.Initialize();
        graphHandler.AddFunction(step.functionDefinition);
        awaitingResponse = false;

        // TODO InstantiateContinue();
    }

    void HandleAnswer(bool isCorrect, Step step)
    {
        //AddMessage(answer, "student"); // NOTE: tohle mozna ani nechceme a misto toho bychom tam mohli nechat ta tlacitka s oznacenou spravnou odpovedi
        if (isCorrect)
        {
            Debug.Log("Correct answer!");
            awaitingResponse = false;

        }
        else
        {
            Debug.Log("Wrong answer!");
            // TODO add here messages with feedback (load correctiveAnswer from json)
            // if(step.hasCorrectiveFeedback[index])
            // {AddMessage("Hmm, not quite. Let's try again.", "assistant");}

        }

        /*
        // TODO maybe
        if(step.interaction == "yesno")
        {
            Destroy(GameObject.Find("YesNoButtons(Clone)"));
        }
        else if (step.interaction == "multiple_choice")
        {
            Destroy(GameObject.Find("MultipleChoice(Clone)"));
        }
        else if (step.interaction == "match_pairs")
        {
            Destroy(GameObject.Find("MatchPairs(Clone)"));
        }
        else if (step.interaction == "flashcard")
        {
            Destroy(GameObject.Find("Flashcard(Clone)"));
        }*/

        if (step.interaction == "multiple_choice")
        {
            Button clickedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Button>();
            if (isCorrect)
            {
                //clickedButton.GetComponentInChildren<TextMeshProUGUI>().text = step.correctAnswer;
                //clickedButton.interactable = false;
                // TODO DisableAllButtons();
                clickedButton.GetComponent<Image>().color = new Color(120f / 255f, 192f / 255f, 145f / 255f);
                // TODO iterate through all children and set interactable to false
            }
            else
            {
                clickedButton.interactable = false; // Disable the button if the answer is wrong
                // TODO maybe set color to red here instead of within the prefab
            }
        }

        if (step.interaction == "yesno")
        {
            Button clickedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Button>();
            clickedButton.interactable = false;
            if (isCorrect)
            {
                clickedButton.GetComponent<Image>().color = Color.green;
            }
            else
            {
                clickedButton.GetComponent<Image>().color = Color.red;
            }

        }

        /*
        if (selectedAnswer.isCorrect)
        {
            DisableAllButtons();
            ReplaceWithPrefab(clickedButton, correctAnswerPrefab); // Use unity button options instead
            OnAnsweringCompleted?.Invoke();
        } else {
            clickedButton.interactable = false; // Disable the button if the answer is wrong
            OnWrongAnswerSelected?.Invoke();
        }
        */

    }


    private IEnumerator Delay(float seconds = 5f)
    {
        yield return new WaitForSeconds(seconds);
    }

    IEnumerator ScrollToBottom()
    {
        yield return null; // wait one frame
        /*Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;*/
    }

    // Wrapper for JSON arrays with JsonUtility
    public static class JsonUtilityWrapper
    {
        [System.Serializable]
        private class Wrapper<T>
        {
            public List<T> items;
        }

        public static List<T> FromJsonArray<T>(string json)
        {
            string wrapped = "{\"items\":" + json + "}";
            Wrapper<T> wrapper = JsonUtility.FromJson<Wrapper<T>>(wrapped);
            return wrapper.items;
        }
    }
}
