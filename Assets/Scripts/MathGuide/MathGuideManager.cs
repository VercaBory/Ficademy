using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using Newtonsoft.Json;


public class MathGuideManager : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject teacherMessagePrefab;
    public GameObject asistentMessagePrefab;
    public GameObject userMessagePrefab;
    public GameObject answerButtonPrefab;
    public GameObject yesNoButtonsPrefab; // TODO tohle dat eventuelne taky do QuestionManageru
    public GameObject multipleChoicePrefab;
    public GameObject matchPairsPrefab;
    public GameObject flashcardPrefab; /// rename to flashcardPanelPrefab
    public GameObject continueButtonPrefab;
    public GameObject functionGraphPrefab;

    //public FlashCardsManager flashcardPrefab; // TODO tohle asi udelat jako object ve flashcardPrefab (identicky tomu jak je to u matchPairdPrefab)


    [Header("Layout")]
    public Transform messageContainer;
    public ScrollRect scrollRect;

    [Header("Activities Settings")]
    public QuestionManager questionManager; // TODO remove this

    public MultipleChoiceManager multipleChoiceManager;

    private string jsonFileName = "Courses/DummyCourse/Chapter 1/Block 1/MathGuide-level1.json";

    private List<MathGuideData.Step> steps;
    private int currentStep = 0;
    private bool awaitingResponse = false;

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
            steps = JsonConvert.DeserializeObject<List<MathGuideData.Step>>(json);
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
            MathGuideData.Step step = steps[currentStep];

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

    void SpawnInteraction(MathGuideData.Step step)
    {   // TODO refactor this
        // probably
        Debug.Log("Spawning interaction: " + step.interaction.ToString());
        awaitingResponse = true;

        switch (step.interaction)
        {
            case Interaction.YesNo:
                InstantiateYesNo(step);
                break;

            case Interaction.MultipleChoice:
                InstantiateMultipleChoice(step);
                break;

            case Interaction.Pairing:
                InstantiateMatchPairs(step);
                break;

            case Interaction.Flashcards:
                InstantiateFlashcard(step);
                break;

            /*case "function":
                InstaniateFunction(step);
                break;*/
            // TODO 

            case Interaction.Continue:
                InstantiateContinue();
                break;

            default:
                Debug.LogWarning("Unknown type of interaction");
                break;

        }
        Debug.Log("Interaction spawned");
    }

    void InstantiateYesNo(MathGuideData.Step step)
    {
        var buttons = Instantiate(yesNoButtonsPrefab, messageContainer);
        buttons.transform.Find("YesButton").GetComponent<Button>().onClick.AddListener(() => HandleAnswer("yes" == step.yesNoAnswer ? true : false, step));
        buttons.transform.Find("NoButton").GetComponent<Button>().onClick.AddListener(() => HandleAnswer("no" == step.yesNoAnswer ? true : false, step));
        StartCoroutine(ScrollToBottom());
    }

    void InstantiateMultipleChoice(MathGuideData.Step step)
    {
        var panel = Instantiate(multipleChoicePrefab, messageContainer);
        multipleChoiceManager.Setup(
            step.multipleChoice,
            (isCorrect) => { awaitingResponse = false; },
            false, // NOTE: we want to invoke only on correct answer
            panel.transform
        );
        StartCoroutine(ScrollToBottom()); // TODO mrknout jak to dela GuessWhat
    }

    void InstantiateMatchPairs(MathGuideData.Step step)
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

    void InstantiateFlashcard(MathGuideData.Step step) // TODO 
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

    void InstaniateFunction(MathGuideData.Step step)
    {

        //Debug.Log("Function interaction: " + step.type);
        //AddMessage("Function interaction not implemented yet.", "assistant");
        /*var graph = Instantiate(functionGraphPrefab, messageContainer);
        var graphHandler = graph.GetComponentInChildren<GraphHandler>();
        graphHandler.Initialize();
        graphHandler.AddFunction(step.functionDefinition);
        awaitingResponse = false;*/

        // TODO InstantiateContinue();
    }

    void HandleAnswer(bool isCorrect, MathGuideData.Step step) // TODO move this into QuestionManager
    {
        //AddMessage(answer, "student"); // NOTE: tohle mozna ani nechceme a misto toho bychom tam mohli nechat ta tlacitka s oznacenou spravnou odpovedi
        /*if (isCorrect)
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

        }*/

        /*
        if (selectedAnswer.isCorrect)
        {
            DisableAllButtons();
            ReplaceWithPrefab(clickedButton, correctAnswerPrefab); // Use unity button options instead
            OnCorrectAnswerSelected?.Invoke();
        } else {
            clickedButton.interactable = false; // Disable the button if the answer is wrong
            OnWrongAnswerSelected?.Invoke();
        }
        */

    }

    /// ////////////////////////////////////////////////////////
    // TODO 

    //idealne bych v tehle classe chtela jen neco jako: InstantiateMatchPairs(MathGuideData.Step step) jenom pro InstantiateMultipleChoice

    /// ////////////////////////////////////////////////////////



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
}
