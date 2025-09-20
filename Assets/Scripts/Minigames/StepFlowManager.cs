using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using Newtonsoft.Json;
using System.Text.RegularExpressions;


public class StepFlowManager : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject teacherMessagePrefab;
    public GameObject asistentMessagePrefab;
    public GameObject answerButtonPrefab;
    public GameObject yesNoButtonsPrefab; // TODO tohle dat eventuelne taky do QuestionManageru
    public GameObject horizontalAnswerPanelPrefab;
    public GameObject verticalAnswerPanelPrefab;
    public GameObject matchPairsPrefab;
    public GameObject flashcardPrefab; /// rename to flashcardPanelPrefab
    public GameObject functionGraphPrefab;
    public GameObject geometryPrefab; // has RectTransform
    public GameObject imagePanelPrefab;
    public GameObject composedActivityPanelPrefab; // stores the panel for content besides geometry (helps to instantiate multiple choice, yes/no, etc.)
    //public FlashCardsManager flashcardPrefab; // TODO tohle asi udelat jako object ve flashcardPrefab (identicky tomu jak je to u matchPairdPrefab)


    [Header("Layout")]
    public Transform messageContainer;
    public GameObject navigationPanel;
    private Transform currentActivityPanel; // stores the current parent for spawning interactions (e.g. multiple choice, yes/no)
    private GameObject currentTeacherMessage; // stores the last teacher message

    [Header("Scrolling")]
    public ScrollRect scrollRect;
    private readonly float scrollSpeed = 2f;
    private Coroutine scrollCoroutine;

    [Header("Activities Managers")]

    public MultipleChoiceManager multipleChoiceManager;
    public YesNoQuestionManager yesNoQuestionManager;
    public GeometryManager geometryManager;
    public TableManager tableManager;
    public FactSheetManager factSheetManager;

    [Header("Step Flow Settings")]
    private List<Step> steps;
    private string pathToSources;
    private int currentStep;
    private bool awaitingResponse;
    List<string> positiveEvaluations = new List<string> { "Great job!", "Well done!", "Correct!" };
    List<string> negativeEvaluations = new List<string> { "Try again!", "Not quite right.", "Incorrect." };



    public void Initialize(List<Step> steps)
    {
        this.steps = steps;
        currentStep = 0;
        awaitingResponse = false;
        currentActivityPanel = messageContainer;
        currentTeacherMessage = null;
        navigationPanel.SetActive(false);
    }

    public void SetPathToSources(string path)
    {
        pathToSources = path;
    }

    public void StartStepFlow()
    {
        if (steps == null || steps.Count == 0)
        {
            Debug.LogError("No steps to start the flow.");
            return;
        }
        StartCoroutine(PlaySteps());
    }

    IEnumerator PlaySteps()
    {
        while (currentStep < steps.Count)
        {
            Step step = steps[currentStep];

            HandleIncomingMessage(step);
            Logger.LogStepShown(step.message, step.contentType.ToString(), step.interaction.ToString());
            //yield return new WaitForSeconds(0.5f);
            InstantiateStep(step);
            ScrollToBottomSmooth();
            //yield return new WaitForSeconds(0.5f);

            yield return new WaitUntil(() => !awaitingResponse);
            currentStep++;
        }

        Debug.Log("All steps done");
        LectureSessionManager.OnLectureCompleted();
    }

    public void HandleIncomingMessage(Step step)
    {
        if (step.contentType == ContentType.Transformation ||
           (step.contentType == ContentType.Geometry && step.geometry != null && !step.geometry.isNewScene))
        {
            ChangeMessage(step.message);
        }
        else
        {
            AddMessage(step.message, step.speaker);
        }

    }

    public void AddMessage(string text, Speaker speaker)
    {

        if (speaker == Speaker.Assistant)
        {
            currentTeacherMessage = Instantiate(asistentMessagePrefab, messageContainer);
        } // Speaker.Teacher
        else
        {
            currentTeacherMessage = Instantiate(teacherMessagePrefab, messageContainer);
        }

        // Maybe:
        // if (speaker == Speaker.Student)
        // {
        //     currentTeacherMessage = Instantiate(userMessagePrefab, messageContainer); // TODO nesmazat tohle?
        // }
        currentTeacherMessage.GetComponentInChildren<TextMeshProUGUI>().text = text;
    }

    void ChangeMessage(string text)
    {
        if (currentTeacherMessage != null)
        {
            currentTeacherMessage.GetComponentInChildren<TextMeshProUGUI>().text = text;
        }
    }

    void InstantiateStep(Step step) // TODO rename
    {
        awaitingResponse = true;

        switch (step.contentType)
        {
            case ContentType.OnlyText:
                currentActivityPanel = messageContainer; // Reset
                // Just a message, no interaction
                //awaitingResponse = false;
                break;
            case ContentType.Latex:
                InstantiateLatex(step);
                break;
            case ContentType.Geometry:
                HandleGeometry(step);
                //awaitingResponse = false;
                break;
            case ContentType.Transformation:
                HandleTransformation(step);
                break;
            case ContentType.Table:
                InstantiateTable(step);
                break;
            case ContentType.Image:
                InstantiateImage(step);
                break;
            // case ContentType.Link:
            //     // TODO implement link
            //     Debug.LogWarning("Link content type is not implemented yet.");
            //     break;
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
            case Interaction.None:
                // No interaction, just showing a message and continuing to the next step
                awaitingResponse = false;
                break;

            case Interaction.Continue:
                HandleContinueInteraction(step);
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

            default:
                Debug.LogWarning("Unknown type of interaction");
                awaitingResponse = false;
                break;

        }
    }

    // INTERACTION METHODS

    void HandleContinueInteraction(Step step)
    {
        NavigationPanelUtility.SetupPanel(navigationPanel, true, step.saveFact, () =>
        {
            awaitingResponse = false;
            ScrollToBottomSmooth();
        });
    }
    void InstantiateMultipleChoice(Step step)
    {
        if (step.contentType == ContentType.Geometry && step.geometry != null && !step.geometry.isNewScene)
        {
            ClearOldAnswerPanel();
        }

        GameObject panel = InstantiateAnswerPanel(step);

        multipleChoiceManager.Setup(
            step.multipleChoice,
            (isCorrect, feedbackText) => HandleAnswerFeedback(isCorrect, feedbackText, step.saveFact),
            true, // invoke on any answer to show feedback
            false, // terminate after any answer - false to allow continuing with multiple correct answers
            panel.transform
        );

        ScrollToBottomSmooth();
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
            //AddMessage("All pairs matched!", "Assistant"); // TODO melo by to tam byt automaticky nebo to musi pridat ucitel?
            NavigationPanelUtility.SetupPanel(navigationPanel, true, false, () =>
            {
                awaitingResponse = false;
                ScrollToBottomSmooth();
            });
            //awaitingResponse = false;

        });

        ScrollToBottomSmooth();
    }

    void InstantiateFlashcard(Step step)
    {
        var panel = Instantiate(flashcardPrefab, messageContainer);
        var flashcardUI = panel.GetComponentInChildren<FlashCardsManager>(); // TODO maybe FlashCardsManager should be part of the scene and it should istantiate the panel
        flashcardUI.Setup(step, () =>
        {
            Debug.Log("Flashcard completed");
            //NextStep();
            NavigationPanelUtility.SetupPanel(navigationPanel,
            showFlowButton: true,
            showFactButton: false,
            () =>
            {
                awaitingResponse = false;
                ScrollToBottomSmooth();
            });
            //awaitingResponse = false;

        });

        ScrollToBottomSmooth();
    }

    // CONTENT METHODS
    void HandleGeometry(Step step)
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
            GameObject activityPanel = Instantiate(geometryManager.gridPrefab, messageContainer); // stores the geometry panel and the multiple choice panel
            currentActivityPanel = activityPanel.transform;
            var gridPanel = activityPanel.transform.Find("GridPanel");
            var rectActivity = activityPanel.gameObject.GetComponent<RectTransform>();
            var rectGrid = gridPanel.gameObject.GetComponent<RectTransform>();

            rectActivity.sizeDelta = new Vector2(
                rectActivity.rect.width,
                step.geometry.properties.gridHeight
            );

            rectGrid.sizeDelta = new Vector2(
                rectGrid.rect.width,
                step.geometry.properties.gridHeight
            );

            geometryManager.Setup(step.geometry, gridPanel.GetComponent<RectTransform>());
        }

        geometryManager.HandleGeometryScene(step.geometry);

    }

    void HandleTransformation(Step step)
    {
        if (step.transformation == null)
        {
            Debug.LogWarning("No transformation data provided.");
            return;
        }

        geometryManager.HandleTransformation(step.transformation, revertAfter: false);
    }

    void InstantiateTable(Step step)
    {
        if (step.table == null)
        {
            Debug.LogWarning("No table data provided.");
            return;
        }

        GameObject activityPanel = Instantiate(composedActivityPanelPrefab, messageContainer);
        currentActivityPanel = activityPanel.transform;
        tableManager.Setup(step.table, activityPanel.transform);
    }

    void InstantiateImage(Step step)
    {
        if (step.imageData.imageName == null || step.imageData.imageName == "")
        {
            Debug.LogWarning("No image path provided.");
            return;
        }


        GameObject activityPanel = Instantiate(composedActivityPanelPrefab, messageContainer);
        currentActivityPanel = activityPanel.transform;
        GameObject imagePanel = Instantiate(imagePanelPrefab, currentActivityPanel);
        var imageComponent = imagePanel.GetComponent<UnityEngine.UI.RawImage>();
        string imgPath = Path.Combine(Application.streamingAssetsPath, pathToSources + step.imageData.imageName);
        if (File.Exists(imgPath))
        {
            SetImage(imageComponent, imgPath, (float)step.imageData.height);
        }
        else
        {
            Debug.LogError("Image file not found: " + imgPath);
            return;
        }

    }

    void SetImage(RawImage imageComponent, string imgPath, float newHeight = -1f)
    {
        // Get max size from the image place holder
        RectTransform rt = imageComponent.GetComponent<RectTransform>();
        float maxHeight = rt.rect.height;
        float maxWidth = rt.rect.width;

        // Load image
        Debug.Log("Image file found: " + imgPath);
        byte[] imgData = File.ReadAllBytes(imgPath);
        Texture2D tex = new Texture2D(2, 2); // Create texture for the image
        tex.LoadImage(imgData);
        imageComponent.texture = tex;

        // Compute aspect ratio
        float aspect = (float)tex.width / tex.height;

        // Set initial display size to original image size
        float displayWidth = tex.width;
        float displayHeight = tex.height;

        // Set height to newHeight and adjust width to maintain aspect ratio
        if (newHeight != -1f)
        {
            displayHeight = newHeight;
            displayWidth = newHeight * aspect;
        }

        // Only shrink if image is larger than the display area
        if (displayWidth > maxWidth || displayHeight > maxHeight)
        {
            float widthRatio = maxWidth / displayWidth;
            float heightRatio = maxHeight / displayHeight;
            float scale = Mathf.Min(widthRatio, heightRatio);
            displayWidth = displayWidth * scale;
            displayHeight = displayHeight * scale;
        }

        Debug.Log($"Setting image size: {displayWidth}x{displayHeight}");

        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, displayWidth);
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, displayHeight);

        // Set height of the parent panel to match the image height
        RectTransform parentRect = currentActivityPanel.GetComponent<RectTransform>();
        if (parentRect != null)
        {
            float parentHeight = displayHeight + 20f; // Add some padding
            parentRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, parentHeight);
        }
        else
        {
            Debug.LogWarning("Parent RectTransform not found for current activity panel.");
        }
    }

    void InstantiateLatex(Step step)
    {
        /*
        // TODO try this out
        if (string.IsNullOrEmpty(step.latexDef))
        {
            Debug.LogWarning("No LaTeX definition provided.");
            return;
        }

        string imagePath = Path.Combine(Application.streamingAssetsPath, pathToSources, "latex_output.png");
        LatexRenderer.RenderLatex(step.latexDef, imagePath); // Render image to StreamingAssets path

        GameObject activityPanel = Instantiate(composedActivityPanelPrefab, messageContainer);
        currentActivityPanel = activityPanel.transform;
        GameObject imagePanel = Instantiate(imagePanelPrefab, currentActivityPanel);
        var imageComponent = imagePanel.GetComponentInChildren<UnityEngine.UI.RawImage>();
        imageComponent.texture = LoadTexture(imagePath); // Load rendered PNG to Texture2D*/

        // WOKRING VERSION
        Debug.Log("Latex content type");
        string imgPath = Path.Combine(Application.streamingAssetsPath, pathToSources, "latex_output.png");
        LatexRenderer.RenderLatex(step.latexDef, imgPath);
        Debug.Log("Latex rendered to image: " + imgPath);
        GameObject activityPanel = Instantiate(composedActivityPanelPrefab, messageContainer);
        currentActivityPanel = activityPanel.transform;
        GameObject imagePanel = Instantiate(imagePanelPrefab, currentActivityPanel);
        var imageComponent = imagePanel.GetComponentInChildren<UnityEngine.UI.RawImage>();
        if (File.Exists(imgPath))
        {
            SetImage(imageComponent, imgPath);
        }
        else
        {
            Debug.LogError("Image file not found: " + imgPath);
            return;
        }

    }

    private IEnumerator Delay(float seconds = 5f)
    {
        yield return new WaitForSeconds(seconds);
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


    // HELPER METHODS
    // MultipleChoice Manager methods
    void ClearOldAnswerPanel()
    {
        if (currentActivityPanel == null) return;

        foreach (Transform child in currentActivityPanel)
        {
            if (child.name.Contains("AnswerPanelVertical") || child.name.Contains("AnswerPanelHorizontal"))
            {
                Destroy(child.gameObject);
            }
        }
    }

    GameObject InstantiateAnswerPanel(Step step)
    {
        return step.contentType == ContentType.OnlyText
            ? Instantiate(horizontalAnswerPanelPrefab, currentActivityPanel)
            : Instantiate(verticalAnswerPanelPrefab, currentActivityPanel);
    }

    void HandleAnswerFeedback(bool isCorrect, string feedbackText, bool showFactButton = false)
    {
        string evaluationText = isCorrect
            ? GetRandomEvaluation(positiveEvaluations)
            : GetRandomEvaluation(negativeEvaluations);

        if (multipleChoiceManager.HasMoreCorrectAnswers())
        {
            bool showFlowButton = multipleChoiceManager.SomeCorrectAnswerSelected();

            NavigationPanelUtility.SetupPanel(
                navigationPanel,
                showFlowButton,
                false, // NOTE: not allow to save fact with more correct answers
                () =>
                {
                    if (multipleChoiceManager.AllCorrectAnswersSelected())
                    {
                        awaitingResponse = false;
                        ScrollToBottomSmooth();
                    }
                    else
                    {
                        multipleChoiceManager.ResetAnswers();
                        NavigationPanelUtility.SetupPanel(
                            navigationPanel,
                            false,
                            false,
                            null,
                            "Ou no!",
                            "Ups! Looks like you missed some option. Try again.",
                            "Continue"
                        );
                    }
                },
                evaluationText,
                feedbackText,
                "Confirm" // TODO Consider renaming to "Confirm Selection"
            );
        }
        else
        {
            if (isCorrect)
            {
                NavigationPanelUtility.SetupPanel(navigationPanel, true, showFactButton, () =>
                {
                    awaitingResponse = false;
                    ScrollToBottomSmooth();
                },
                evaluationText,
                feedbackText, "Continue");
            }
            else
            {
                NavigationPanelUtility.SetupPanel(navigationPanel, false, false, null,
                                 evaluationText, feedbackText, "Continue");
            }
        }
    }

    string GetRandomEvaluation(List<string> evaluations)
    {
        return evaluations[Random.Range(0, evaluations.Count)];
    }

    public void SaveFact()
    {
        Debug.Log("Saving fact for step: " + currentStep);
        var step = steps[currentStep];
        if (!step.saveFact)
        {
            return; // No fact to save
        }

        if (step.factData != null && step.factData.text1 != "")
        {
            factSheetManager.SaveFact(step.factData.text1, step.factData.text2, step.factData.speaker);
            return;
        }


        switch (step.interaction)
        {
            case Interaction.Continue:
                factSheetManager.SaveFact(step.message, "", step.factData.speaker);
                break;

            case Interaction.MultipleChoice:
                Debug.Log("Saving fact for multiple choice interaction");
                string correctAnswer = multipleChoiceManager.GetCorrectAnswerText();
                factSheetManager.SaveFact(step.message, correctAnswer, step.factData.speaker);
                break;

            default:
                factSheetManager.SaveFact(step.message, "", step.factData.speaker);
                break;
        }
    }

}
