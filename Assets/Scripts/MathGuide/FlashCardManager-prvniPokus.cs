using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class FlashCardsManager252 : MonoBehaviour
{
    [Header("References")]
    public GameObject cardUI;
    public TextMeshProUGUI frontTextUI;
    public TextMeshProUGUI backTextUI;
    public TextMeshProUGUI nextCardFrontTextUI;
    public GameObject flipButton;
    public GameObject backButtonsGroup;

    [Header("Animation Settings")]
    public float slideDuration = 0.5f;
    public Vector3 slideOutPositionLeft = new Vector3(-1000, 0, 0);
    public Vector3 slideOutPositionRight = new Vector3(1000, 0, 0);

    private Vector3 initialPosition;
    private bool isFront = true;

    private string currentFront;
    private string currentBack;
    private System.Action onFlashcardFinished;

    void Start()
    {
        initialPosition = cardUI.transform.position;
    }

    public void Setup(MathGuideManager.Step step, System.Action onFinishedCallback)
    {
        //currentFront = step.flashcard[0].front;
        //currentBack = step.flashcard[0].back;
        onFlashcardFinished = onFinishedCallback;

        frontTextUI.text = currentFront;
        backTextUI.text = currentBack;

        frontTextUI.gameObject.SetActive(true);
        backTextUI.gameObject.SetActive(false);
        nextCardFrontTextUI.text = "";
        nextCardFrontTextUI.gameObject.SetActive(true);
        isFront = true;

        /*ResetCardPosition();
        ResetButtons();*/
    }

    public void FlipCard()
    {
        StartCoroutine(AnimateCardFlip());
    }

    public void OnKnowThisCard()
    {
        StartCoroutine(AnimateCardSlide(true));
    }

    public void OnNotSureAboutCard()
    {
        StartCoroutine(AnimateCardSlide(true));
    }

    public void OnDontKnowThisCard()
    {
        StartCoroutine(AnimateCardSlide(false));
    }

    private IEnumerator AnimateCardFlip()
    {
        float duration = 0.3f;
        float time = 0f;
        Quaternion startRot = cardUI.transform.rotation;
        Quaternion midRot = startRot * Quaternion.Euler(0, 90, 0);
        Quaternion endRot = startRot * Quaternion.Euler(0, 180, 0);

        nextCardFrontTextUI.gameObject.SetActive(false);

        // First half of flip
        while (time < duration)
        {
            cardUI.transform.rotation = Quaternion.Slerp(startRot, midRot, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        cardUI.transform.rotation = midRot;

        // Toggle content
        isFront = !isFront;
        frontTextUI.gameObject.SetActive(isFront);
        backTextUI.gameObject.SetActive(!isFront);
        flipButton.SetActive(isFront);
        backButtonsGroup.SetActive(!isFront);

        // Second half
        time = 0f;
        while (time < duration)
        {
            cardUI.transform.rotation = Quaternion.Slerp(midRot, endRot, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        cardUI.transform.rotation = endRot;
        nextCardFrontTextUI.gameObject.SetActive(true);
    }

    private IEnumerator AnimateCardSlide(bool right)
    {
        ResetButtons();
        Vector3 targetPos = initialPosition + (right ? slideOutPositionRight : slideOutPositionLeft);
        float time = 0f;

        while (time < slideDuration)
        {
            cardUI.transform.position = Vector3.Lerp(initialPosition, targetPos, time / slideDuration);
            time += Time.deltaTime;
            yield return null;
        }

        cardUI.transform.position = targetPos;

        yield return new WaitForSeconds(0.2f); // Optional delay
        onFlashcardFinished?.Invoke(); // Tell MathGuideManager we're done
    }

    private void ResetCardPosition()
    {
        cardUI.transform.position = initialPosition;
        cardUI.transform.rotation = Quaternion.identity;
    }

    private void ResetButtons()
    {
        flipButton.SetActive(true);
        flipButton.GetComponent<Button>().interactable = false;
        backButtonsGroup.SetActive(false);
    }

    public void EnableFlipButton()
    {
        flipButton.GetComponent<Button>().interactable = true;
    }
}
