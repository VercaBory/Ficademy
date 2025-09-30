using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using System.IO;
using TMPro;
using Newtonsoft.Json;


public class PlatformManager : MonoBehaviour // TODO prejmenovat na PlatformerManager nebo PlatformerGameManager
{

    public GameObject platformPrefab;
    public Transform platformsParent;
    public Transform world;
    public JumpCharacter character;
    public GameObject questionPanel;
    public GameObject answersGridPanel;
    public GameObject imagePanel;

    [Header("Platform Settings")]
    public float verticalSpacing = 25f;
    public float horizontalOffset = 50f;
    public int maxVisiblePlatforms = 5;

    private List<Transform> platformPositions = new();
    //private int currentTopVisible = 0;

    [Header("Other")]

    public MultipleChoiceManager multipleChoiceManager;

    public bool shuffleOnWrongAnswer = true; // Controls whether shuffling is enabled

    public float correctAnswerDelay = 0.5f;
    public float wrongAnswerDelay = 1.5f;
    private string jsonFileName = "";
    private string pathToSources = "";
    private List<PlatformerData.Step> steps = new();
    private int currentQuestionIndex = 0;
    private Vector3 initialWorldPosition;

    // TODO this part I have to reimplement later when I decide how to handle the end of the games
    public GameObject finishScreen;
    public CelebrationEffect celebrationEffect;

    void Start()
    {
        if (LectureSessionManager.jsonToLoad != null && LectureSessionManager.jsonToLoad != "")
        {
            jsonFileName = LectureSessionManager.jsonToLoad;
        }
        Debug.Log("Loading CatchThemAll game data from: " + jsonFileName);
        LoadJson();
        GeneratePlatforms(steps.Count);
        DisplayCurrentQuestion();
        finishScreen.SetActive(false);

        initialWorldPosition = world.localPosition;
    }

    public void GeneratePlatforms(int count)
    {
        float y = 0f;
        float xOffset = horizontalOffset;

        for (int i = 0; i < count; i++)
        {
            GameObject platform = Instantiate(platformPrefab, platformsParent);
            platform.transform.localPosition = new Vector3(xOffset, y, 0);

            // Create JumpTarget and add it
            GameObject target = new GameObject("JumpTarget_" + i);
            target.transform.parent = platform.transform;
            target.transform.localPosition = Vector3.up * 0.5f;
            platformPositions.Add(target.transform);

            y += verticalSpacing;
            xOffset *= -1; // Flip the xOffset for the next platform
        }

        character.SetJumpTargets(platformPositions.ToArray());
    }

    void LoadJson()
    {
        string path = Path.Combine(Application.streamingAssetsPath, jsonFileName);

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            PlatformerData jsonData = JsonConvert.DeserializeObject<PlatformerData>(json);
            steps = jsonData.steps;
            pathToSources = jsonData.pathToSources;
            this.shuffleOnWrongAnswer = jsonData.shuffleOnWrongAnswer;
        }
        else
        {
            Debug.LogError("JSON file not found at: " + path);
        }
    }

    void DisplayCurrentQuestion()
    {
        if (currentQuestionIndex >= 0 && currentQuestionIndex < steps.Count)
        {
            // Set question text
            TMP_Text questionText = questionPanel.GetComponentInChildren<TMP_Text>();
            questionText.text = steps[currentQuestionIndex].question;

            Logger.LogStepShown(steps[currentQuestionIndex].question);

            // Set up multiple choice answers
            multipleChoiceManager.Setup(
                steps[currentQuestionIndex].multipleChoice,
                (isCorrect, feedback) =>
                {
                    if (isCorrect)
                    {
                        HandleCorrectAnswer();
                    }
                    else
                    {
                        HandleWrongAnswer();
                    }

                    // TODO show feedback? or maybe set it somewhere where the students can click to see it, like "Explain my mistake button"
                },
                true, // invoke on any answer
                true, // terminate after any answer - true because any answer ends the question (either jumps up or falls down)
                answersGridPanel.transform
            );

            // Handle image display
            var imageComponent = imagePanel.GetComponentInChildren<UnityEngine.UI.RawImage>();
            if (!string.IsNullOrEmpty(steps[currentQuestionIndex].imagePath))
            {
                string imgPath = Path.Combine(Application.streamingAssetsPath, pathToSources, steps[currentQuestionIndex].imagePath);
                if (File.Exists(imgPath))
                {
                    byte[] imgData = File.ReadAllBytes(imgPath);
                    Texture2D tex = new Texture2D(2, 2);
                    tex.LoadImage(imgData);
                    imageComponent.texture = tex;
                    imagePanel.SetActive(true);

                    if (tex != null)
                    {
                        float aspect = (float)tex.width / tex.height;
                        var rectTransform = imageComponent.GetComponent<RectTransform>();
                        float height = rectTransform.rect.height;
                        //rectTransform.sizeDelta = new Vector2(height * aspect, height);
                        Debug.Log("Size: " + (height * aspect).ToString() + " " + height.ToString());
                        rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, height * aspect);
                        //rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
                    }
                }
                else
                {
                    Debug.LogWarning("Image doesn't exist: " + imgPath);
                    imagePanel.SetActive(false);
                }
            }
            else
            {
                imagePanel.SetActive(false);
            }
        }
        else if (currentQuestionIndex == steps.Count)
        {
            // All questions done: show finish/celebration
            StartCoroutine(OnExerciseFinished());
        }
    }

    private IEnumerator DelayBeforeNextQuestion(float delay = 0.5f)
    {
        yield return new WaitForSeconds(delay); // Short delay for feedback
        DisplayCurrentQuestion();
    }

    void HandleCorrectAnswer()
    {
        // Short delay to highlight the correct answer
        StartCoroutine(DelayBeforeNextQuestion(correctAnswerDelay));

        // Jump up animation
        if (character.CurrentLevel > maxVisiblePlatforms - 2) // NOTE currentQuestionIndex should equal character.CurrentLevel
        {
            // Shift world down if we pass the visible threshold
            character.JumpUp(-verticalSpacing);
            //currentTopVisible++;
            StartCoroutine(ScrollWorld(verticalSpacing));
        }
        else
        {
            character.JumpUp();
        }

        // Move to the next question
        currentQuestionIndex++;
        //StartCoroutine(DelayBeforeNextQuestion()); // TODO nejak upravit, aby se nestalo, ze muzu kliknout na tlacitko dalsi odpovedi nez dobehne animace
        //DisplayCurrentQuestion();
    }

    void HandleWrongAnswer()
    {
        // Short delay to highlight the wrong answer
        StartCoroutine(DelayBeforeNextQuestion(wrongAnswerDelay));

        // Fall down animation
        character.FallDown();
        StartCoroutine(RestartWorld());

        // Shuffle already answered questions if enabled
        if (shuffleOnWrongAnswer && currentQuestionIndex > 0)
        {
            // Shuffle steps[0..currentQuestionIndex-1]
            var rng = new System.Random();
            var answered = steps.GetRange(0, currentQuestionIndex);
            int n = answered.Count;
            for (int i = n - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                var temp = answered[i];
                answered[i] = answered[j];
                answered[j] = temp;
            }
            // Place the last wrong-answered question as the first
            var lastWrong = steps[currentQuestionIndex];
            answered.Remove(lastWrong);
            answered.Insert(0, lastWrong);
            // Update steps
            for (int i = 0; i < answered.Count; i++)
            {
                steps[i] = answered[i];
            }
        }

        // Go to the first question
        currentQuestionIndex = 0;

        // TODO mix order of the questions

        //DisplayCurrentQuestion();
    }

    private IEnumerator ScrollWorld(float amount)
    {
        Vector3 start = world.localPosition;
        Vector3 end = start + Vector3.down * amount;

        float duration = 0.6f;
        float t = 0;

        while (t < duration)
        {
            world.localPosition = Vector3.Lerp(start, end, t / duration);
            t += Time.deltaTime;
            yield return null;
        }

        world.localPosition = end;
    }

    private IEnumerator RestartWorld()
    {
        Vector3 start = world.localPosition;
        int movedPlatformsCount = 0;
        if (currentQuestionIndex > maxVisiblePlatforms)
        {
            movedPlatformsCount = currentQuestionIndex - maxVisiblePlatforms + 1;
        }
        Vector3 end = initialWorldPosition;

        float duration = 0.6f;
        // TODO maybe: float duration = wrongAnswerDelay;

        float t = 0;

        while (t < duration)
        {
            world.localPosition = Vector3.Lerp(start, end, t / duration);
            t += Time.deltaTime;
            yield return null;
        }

        world.localPosition = end;

    }

    private IEnumerator OnExerciseFinished()
    {
        // TODO redo the celebration animation
        yield return new WaitForSeconds(character.getJumpDuration());
        StartCoroutine(celebrationEffect.CelebrationAnimation());
        yield return new WaitForSeconds(2f);

        // Finish screen
        // finishScreen.SetActive(true);
        // TODO later maybe loading screen or something

        Debug.Log("All steps done");
        LectureSessionManager.OnLectureCompleted();
    }
}