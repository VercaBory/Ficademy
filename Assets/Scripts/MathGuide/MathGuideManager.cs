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
    public GameObject continueButtonPrefab; // TODO smazat a pouzivat navigationPanel
    public GameObject functionGraphPrefab;
    public GameObject geometryPrefab; // has RectTransform

    //public FlashCardsManager flashcardPrefab; // TODO tohle asi udelat jako object ve flashcardPrefab (identicky tomu jak je to u matchPairdPrefab)


    [Header("Layout")]
    public Transform messageContainer;
    public ScrollRect scrollRect;
    public GameObject navigationPanel;

    [Header("Activities Managers")]

    public MultipleChoiceManager multipleChoiceManager;
    public YesNoQuestionManager yesNoQuestionManager;
    public GeometryManager geometryManager;

    private string jsonFileName = "Courses/DummyCourse/Chapter 1/Block 1/MathGuide-level1.json";

    private List<MathGuideData.Step> steps;
    private int currentStep = 0;
    private bool awaitingResponse = false;

    void Start()
    {
        navigationPanel.SetActive(false); // Hide the navigation panel

        if (LectureSessionManager.jsonToLoad != null && LectureSessionManager.jsonToLoad != "")
        {
            jsonFileName = LectureSessionManager.jsonToLoad;
        }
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
            yield return new WaitForSeconds(0.5f);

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
    {
        awaitingResponse = true;

        switch (step.contentType)
        {
            case ContentType.OnlyText:
                // Just a message, no interaction
                //awaitingResponse = false;
                break;
            case ContentType.Geometry:
                InstantiateGeometry(step);
                //awaitingResponse = false;
                break;
            case ContentType.Transformation:
                // TODO implement transformation
                Debug.LogWarning("Transformation content type is not implemented yet.");
                break;
            case ContentType.Table:
                // TODO implement table
                Debug.LogWarning("Table content type is not implemented yet.");
                break;
            case ContentType.Image:
                // TODO implement image
                Debug.LogWarning("Image content type is not implemented yet.");
                break;
            case ContentType.Link:
                // TODO implement link
                Debug.LogWarning("Link content type is not implemented yet.");
                break;
            default:
                Debug.LogWarning("Unknown type of content");
                //awaitingResponse = false;
                break;
        }


        switch (step.interaction)
        {
            //case Interaction.YesNo:
            //    InstantiateYesNo(step);
            //    break; // NOTE: this is not necessary inside math guide, better to just use multiple choice with two options

            case Interaction.MultipleChoice:
                InstantiateMultipleChoice(step);
                break;

            case Interaction.Pairing:
                InstantiateMatchPairs(step);
                break;

            case Interaction.Flashcards:
                InstantiateFlashcard(step);
                break;

            case Interaction.Continue:
                InstantiateContinue();
                break;

            // TODO geometry, transformation, table, image, link but they are activities not interactions!

            default:
                Debug.LogWarning("Unknown type of interaction");
                awaitingResponse = false;
                break;

        }
        Debug.Log("Interaction spawned");
    }

    void InstantiateMultipleChoice(MathGuideData.Step step)
    {
        // Setup the multiple choice options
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
            AddMessage("All pairs matched!", "assistant"); // TODO melo by to tam byt automaticky nebo to musi pridat ucitel?
            awaitingResponse = false;
        });

        StartCoroutine(ScrollToBottom());
    }

    void InstantiateFlashcard(MathGuideData.Step step)
    {
        var panel = Instantiate(flashcardPrefab, messageContainer);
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
        //var button = Instantiate(continueButtonPrefab, messageContainer);
        navigationPanel.SetActive(true); // Hide the navigation panel
        // TODO set the text to ""
        navigationPanel.GetComponentInChildren<Button>().onClick.AddListener(() =>
        {
            //AddMessage("Continue", "student");
            //Destroy(button);
            // TODO set the text to "Excellent" and to the feedback from the step
            navigationPanel.SetActive(false); // Hide the navigation panel
            awaitingResponse = false;
        });

        StartCoroutine(ScrollToBottom());
    }

    void InstantiateGeometry(MathGuideData.Step step)
    {
        if (geometryManager == null)
        {
            Debug.LogError("GeometryManager is not assigned!");
            return;
        }

        if (step.geometry == null)
        {
            // NOTE: this is valid case when there is no geometry to change, but we want to keep displaying it 
            // (or display the last version of gemetry scene)
            Debug.Log("Geometry step data is null");
            return;
        }

        if (step.geometry.isNewScene)
        {
            Debug.Log("Setting up new geometry scene");
            var panel = Instantiate(geometryPrefab, messageContainer);
            geometryManager.Setup(step.geometry, panel.GetComponent<RectTransform>());
        }

        geometryManager.HandleGeometryScene(step.geometry);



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
}
