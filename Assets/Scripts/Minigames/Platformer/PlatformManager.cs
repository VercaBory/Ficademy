using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using Newtonsoft.Json;

public class PlatformManager : MonoBehaviour
{
    // Config / JSON
    public string jsonFileName = "platformer.json";
    private string pathToSources;
    private bool shuffleOnWrongAnswer = false;

    // Steps and state
    private List<PlatformerData.Step> steps = new List<PlatformerData.Step>();
    private int currentQuestionIndex = 0;
    private Vector3 initialWorldPosition;

    // Scene references
    public GameObject finishScreen;
    public CelebrationEffect celebrationEffect;

    public GameObject platformPrefab;
    public Transform platformsParent;
    private List<Transform> platformPositions = new List<Transform>();
    public float horizontalOffset = 2f;
    public float verticalSpacing = 2f;
    public JumpCharacter character;
    public int maxVisiblePlatforms = 5;
    public Transform world;

    // UI
    public GameObject questionPanel;
    public MultipleChoiceManager multipleChoiceManager;
    public GameObject answersGridPanel;
    public GameObject imagePanel;
    public float correctAnswerDelay = 0.5f;
    public float wrongAnswerDelay = 0.5f;

    IEnumerator Start()
    {
        if (LectureSessionManager.jsonToLoad != null && LectureSessionManager.jsonToLoad != "")
        {
            jsonFileName = LectureSessionManager.jsonToLoad;
        }
        Debug.Log("Loading Platformer game data from: " + jsonFileName);

        PlatformerData jsonData = new PlatformerData();
        bool finished = false;

        yield return ContentLoader.FetchJson(jsonFileName, (json) =>
        {
            try
            {
                jsonData = JsonConvert.DeserializeObject<PlatformerData>(json);
                Debug.Log("Platformer JSON loaded: " + jsonFileName);
                steps = jsonData.steps ?? new List<PlatformerData.Step>();
                pathToSources = jsonData.pathToSources;
                this.shuffleOnWrongAnswer = jsonData.shuffleOnWrongAnswer;
            }
            catch (System.Exception ex)
            {
                Debug.LogError("Failed to parse Platformer JSON: " + ex.Message);
            }
            finished = true;
        }, (err) => { Debug.LogError("Failed to load Platformer JSON: " + err); finished = true; });

        while (!finished) yield return null;

        GeneratePlatforms(steps.Count);
        DisplayCurrentQuestion();
        if (finishScreen != null) finishScreen.SetActive(false);

        if (world != null) initialWorldPosition = world.localPosition;
    }

    public void GeneratePlatforms(int count)
    {
        float y = 0f;
        float xOffset = horizontalOffset;

        platformPositions.Clear();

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

        if (character != null)
            character.SetJumpTargets(platformPositions.ToArray());
    }

    void DisplayCurrentQuestion()
    {
        if (currentQuestionIndex >= 0 && currentQuestionIndex < steps.Count)
        {
            // Set question text
            TMP_Text questionText = questionPanel != null ? questionPanel.GetComponentInChildren<TMP_Text>() : null;
            if (questionText != null) questionText.text = steps[currentQuestionIndex].question;
            questionPanel.SetActive(true);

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
                },
                true, // invoke on any answer
                true, // terminate after any answer
                answersGridPanel != null ? answersGridPanel.transform : null
            );

            // Handle image display
            var imageComponent = imagePanel != null ? imagePanel.GetComponentInChildren<RawImage>() : null;
            if (!string.IsNullOrEmpty(steps[currentQuestionIndex].imagePath) && imageComponent != null)
            {
                string relative = (pathToSources ?? "").Replace("\\", "/").TrimEnd('/') + "/" + steps[currentQuestionIndex].imagePath;
                StartCoroutine(LoadAndSetImage(relative, imageComponent, imagePanel));
            }
            else if (imagePanel != null)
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

    private IEnumerator LoadAndSetImage(string relativePath, RawImage imageComponent, GameObject imagePanel)
    {
        bool finished = false;
        Texture2D tex = null;

        yield return ContentLoader.FetchTexture(relativePath, (t) => { tex = t; finished = true; }, (err) => { Debug.LogError(err); finished = true; });

        while (!finished) yield return null;

        if (tex == null)
        {
            Debug.LogWarning("Image doesn't exist or failed to load: " + relativePath);
            if (imagePanel != null) imagePanel.SetActive(false);
            yield break;
        }

        if (imageComponent != null) imageComponent.texture = tex;
        if (imagePanel != null) imagePanel.SetActive(true);

        float aspect = (float)tex.width / tex.height;
        var rectTransform = imageComponent.GetComponent<RectTransform>();
        float height = rectTransform.rect.height;
        rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, height * aspect);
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
        if (character != null)
        {
            if (character.CurrentLevel > maxVisiblePlatforms - 2)
            {
                // Shift world down if we pass the visible threshold
                character.JumpUp(-verticalSpacing);
                StartCoroutine(ScrollWorld(verticalSpacing));
            }
            else
            {
                character.JumpUp();
            }
        }

        // Move to the next question
        currentQuestionIndex++;
    }

    void HandleWrongAnswer()
    {
        // Short delay to highlight the wrong answer
        StartCoroutine(DelayBeforeNextQuestion(wrongAnswerDelay));

        // Fall down animation
        if (character != null)
        {
            character.FallDown();
            StartCoroutine(RestartWorld());
        }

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
        if (character != null)
            yield return new WaitForSeconds(character.getJumpDuration());
        if (celebrationEffect != null)
            StartCoroutine(celebrationEffect.CelebrationAnimation());
        yield return new WaitForSeconds(2f);

        Debug.Log("All steps done");
        LectureSessionManager.OnLectureCompleted();
    }
}