using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using System.IO;
using TMPro;


public class PlatformManager : MonoBehaviour
{

    public GameObject platformPrefab;
    public Transform platformsParent;
    public Transform world;
    public JumpCharacter character;
    public GameObject imagePanel;

    [Header("Platform Settings")]
    public float verticalSpacing = 25f;
    public float horizontalOffset = 50f;
    public int maxVisiblePlatforms = 5;

    private List<Transform> platformPositions = new();
    //private int currentTopVisible = 0;

    [Header("Other")]

    public QuestionManager questionManager;
    private string jsonFileName = "Courses/DummyCourse/Chapter 1/Block 2/platformer-dummy.json";
    private List<QuestionManager.QuestionData> questions = new();
    private int currentQuestionIndex = 0;

    public static event System.Action OnAnsweringCompleted;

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
        LoadQuestionsFromJson();
        GeneratePlatforms(questions.Count);
        DisplayCurrentQuestion();
        finishScreen.SetActive(false);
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

    void LoadQuestionsFromJson()
    {
        string path = Path.Combine(Application.streamingAssetsPath, jsonFileName);

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            QuestionListWrapper wrapper = JsonUtility.FromJson<QuestionListWrapper>("{\"questions\":" + json + "}");
            questions = wrapper.questions;
        }
        else
        {
            Debug.LogError("JSON file not found at: " + path);
        }
    }

    [System.Serializable]
    private class QuestionListWrapper
    {
        public List<QuestionManager.QuestionData> questions;
    }

    void DisplayCurrentQuestion()
    {
        if (currentQuestionIndex >= 0 && currentQuestionIndex < questions.Count)
        {
            var q = questions[currentQuestionIndex];
            questionManager.CreateQuestion(q);

            // Handle image display
            var imageComponent = imagePanel.GetComponentInChildren<UnityEngine.UI.RawImage>();
            if (!string.IsNullOrEmpty(q.imagePath))
            {
                string imgPath = Path.Combine(Application.streamingAssetsPath, q.imagePath);
                Debug.Log(imgPath);
                if (File.Exists(imgPath))
                {
                    byte[] imgData = File.ReadAllBytes(imgPath);
                    Texture2D tex = new Texture2D(2, 2);
                    tex.LoadImage(imgData);
                    imageComponent.texture = tex;
                    imagePanel.SetActive(true);
                }
                else
                {
                    imagePanel.SetActive(false);
                }
            }
            else
            {
                imagePanel.SetActive(false);
            }
        }

        if (currentQuestionIndex == questions.Count)
        {
            // Celebration animation
            StartCoroutine(OnExerciseFinished());
        }
    }

    void OnEnable()
    {
        QuestionManager.OnAnsweringCompleted += HandleCorrectAnswer;
        QuestionManager.OnWrongAnswerSelected += HandleWrongAnswer;


    }

    void OnDisable()
    {
        QuestionManager.OnAnsweringCompleted -= HandleCorrectAnswer;
        QuestionManager.OnWrongAnswerSelected -= HandleWrongAnswer;

    }

    void HandleCorrectAnswer()
    {
        OnCorrectAnswer();
        currentQuestionIndex++;
        //StartCoroutine(DelayBeforeNextQuestion()); // TODO nejak upravit, aby se nestalo, ze muzu kliknout na tlacitko dalsi odpovedi nez dobehne animace
        DisplayCurrentQuestion();
    }

    void HandleWrongAnswer()
    {
        OnWrongAnswer();
        currentQuestionIndex = 0;
        DisplayCurrentQuestion();
    }

    public void OnCorrectAnswer()
    {
        // Shift world down if we pass the visible threshold
        if (character.CurrentLevel > maxVisiblePlatforms - 2) // NOTE currentQuestionIndex should equal character.CurrentLevel
        {
            character.JumpUp(-verticalSpacing);
            //currentTopVisible++;
            StartCoroutine(ScrollWorld(verticalSpacing));
        }
        else
        {
            character.JumpUp();
        }
    }

    public void OnWrongAnswer()
    {
        character.FallDown();
        StartCoroutine(RestartWorld());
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
        Vector3 end = start + Vector3.up * verticalSpacing * movedPlatformsCount;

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

    private IEnumerator DelayBeforeNextQuestion()
    {
        yield return new WaitForSeconds(5f);
        DisplayCurrentQuestion();
    }

    private IEnumerator OnExerciseFinished()
    {
        // TODO redo the celebration animation
        yield return new WaitForSeconds(character.getJumpDuration());
        StartCoroutine(celebrationEffect.CelebrationAnimation());
        yield return new WaitForSeconds(2f);

        // Finish screen
        finishScreen.SetActive(true);
        // TODO later maybe loading screen or something
    }
}
