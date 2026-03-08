using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FlashCardsManager : MonoBehaviour
{
    public List<Flashcard> currentDeck;
    public GameObject flipButton;
    public GameObject backButtonsGroup;

    public GameObject cardUI;
    public GameObject currentCard;
    public GameObject nextCard;

    public TextMeshProUGUI frontTextUI;
    public TextMeshProUGUI backTextUI;
    public TextMeshProUGUI nextCardFrontTextUI;
    private bool isFront = true;

    private Action onCompleteCallback;

    private int currentCardIndex = 0;

    private List<Flashcard> activeDeck = new List<Flashcard>();
    public float slideDuration = 0.5f;

    public Vector3 slideOutPositionLeft = new Vector3(-1000, 0, 0);
    public Vector3 slideOutPositionRight = new Vector3(1000, 0, 0);

    // Setup flashcard deck from Step data
    public void Setup(Step step, Action onComplete)
    {
        onCompleteCallback = onComplete;
        Populate(step.flashcards);
    }

    private void Populate(Flashcard[] flashcards)
    {
        currentDeck = new List<Flashcard>(flashcards);
        activeDeck = new List<Flashcard>(currentDeck);
        currentCardIndex = 0;
        Debug.Log("deck size: " + currentDeck.Count);
        InitializeTopCard();
    }

    // TODO: implement progress saving

    // Initialize the first card in the deck
    public void InitializeTopCard()
    {
        Logger.LogFlashcardShown(currentDeck[0].frontText, currentDeck[0].backText);
        Debug.Log("Initializing top card with index: " + currentCardIndex + currentDeck[0].frontText);
        frontTextUI.text = currentDeck[0].frontText;
        backTextUI.text = currentDeck[0].backText;
        if (currentDeck.Count > 1)
        {
            nextCardFrontTextUI.text = currentDeck[1].frontText;
        }

        frontTextUI.gameObject.SetActive(true);
        backTextUI.gameObject.SetActive(false);
        isFront = true;
        flipButton.SetActive(true);
        backButtonsGroup.SetActive(false);
    }

    public void FlipCard()
    {
        StartCoroutine(AnimateCardFlip());
    }

    private IEnumerator AnimateCardFlip()
    {
        float duration = 0.3f;
        float time = 0f;
        Quaternion startRotation = cardUI.transform.rotation;
        Quaternion midRotation = startRotation * Quaternion.Euler(0f, 90f, 0f);
        Quaternion endRotation = startRotation * Quaternion.Euler(0f, 180f, 0f);

        nextCardFrontTextUI.gameObject.SetActive(false);

        // First half of flip
        while (time < duration)
        {
            cardUI.transform.rotation = Quaternion.Slerp(startRotation, midRotation, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        cardUI.transform.rotation = midRotation;

        // Toggle front/back visibility
        isFront = !isFront;
        frontTextUI.gameObject.SetActive(isFront);
        backTextUI.gameObject.SetActive(!isFront);
        flipButton.SetActive(isFront);
        backButtonsGroup.SetActive(!isFront);

        // Second half of flip
        time = 0f;
        while (time < duration)
        {
            cardUI.transform.rotation = Quaternion.Slerp(midRotation, endRotation, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        nextCardFrontTextUI.gameObject.SetActive(true);

    }


    public void OnKnowThisCard()
    {
        // Move card to "known" pile and animate out
        Logger.LogFlashcardResponse("Know");
        activeDeck.RemoveAt(currentCardIndex);
        if (activeDeck.Count >= 1)
        {
            currentCardIndex = currentCardIndex % activeDeck.Count;
            ChangeNextCardText();
        }
        else
        {
            nextCardFrontTextUI.text = "Well Done!";
        }

        StartCoroutine(AnimateCardSlide(true));
    }

    // Move card to uncertain pile and animate out
    public void OnNotSureAboutCard()
    {
        Logger.LogFlashcardResponse("NotSure");

        activeDeck.RemoveAt(currentCardIndex);
        if (activeDeck.Count >= 1)
        {
            currentCardIndex = currentCardIndex % activeDeck.Count;
            ChangeNextCardText();
        }
        else
        {
            nextCardFrontTextUI.text = "Well Done!";
        }

        StartCoroutine(AnimateCardSlide(true));
    }

    // Move card to bottom of deck and animate out
    public void OnDontKnowThisCard()
    {
        Logger.LogFlashcardResponse("DontKnow");

        if (activeDeck.Count >= 1)
        {
            currentCardIndex = (currentCardIndex + 1) % activeDeck.Count;
            ChangeNextCardText();
        }
        else
        {
            nextCardFrontTextUI.text = "This has to be the current question";
        }

        StartCoroutine(AnimateCardSlide(false));
    }

    // Animate card sliding out and sliding new card in
    private IEnumerator AnimateCardSlide(bool isRightSwipe)
    {
        ResetButtons();

        Vector3 startPosition = nextCard.transform.position;
        Vector3 targetPosition = startPosition + (isRightSwipe ? slideOutPositionRight : slideOutPositionLeft);

        float timeElapsed = 0;

        while (timeElapsed < slideDuration)
        {
            currentCard.transform.position = Vector3.Lerp(startPosition, targetPosition, timeElapsed / slideDuration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        currentCard.transform.position = startPosition;
        OnCardSlideComplete();
    }

    // Callback after card animation completes
    private void OnCardSlideComplete()
    {
        Debug.Log("Card has been moved out of view.");
        ShowNextCardOrFinish();
        Button button = flipButton.GetComponent<Button>();
        button.interactable = true;
    }

    // Update current card UI to show next card from deck
    private void SetTopCard()
    {
        currentCard.transform.position = nextCard.transform.position;
        currentCard.transform.rotation = Quaternion.identity;

        if (activeDeck.Count > 0)
        {
            var nextCard = activeDeck[currentCardIndex];
            frontTextUI.text = nextCard.frontText;
            backTextUI.text = nextCard.backText;
            frontTextUI.gameObject.SetActive(true);
            backTextUI.gameObject.SetActive(false);
            isFront = true;

            Logger.LogFlashcardShown(nextCard.frontText, nextCard.backText);
        }
    }

    private void ResetButtons()
    {
        flipButton.SetActive(true);
        Button button = flipButton.GetComponent<Button>();
        button.interactable = false; // changed to true in OnCardSlideComplete() 
        backButtonsGroup.SetActive(false);
    }

    private void ShowNextCardOrFinish()
    {
        if (activeDeck.Count == 0)
        {
            Debug.Log("Session complete!");
            frontTextUI.text = "Well Done!";
            backTextUI.text = "Well Done!";
            nextCardFrontTextUI.text = "Well Done!";
            flipButton.SetActive(false);
            backButtonsGroup.SetActive(false);
            onCompleteCallback?.Invoke();
            return;
        }

        SetTopCard();
    }

    // Simulate showing the next card in the deck
    private void ChangeNextCardText()
    {
        // Get the next card in the deck and update cardB's text
        if (activeDeck.Count >= 1)
        {
            var nextCard = activeDeck[currentCardIndex];
            nextCardFrontTextUI.text = nextCard.frontText;
            nextCardFrontTextUI.gameObject.SetActive(true);

        }
        else
        {
            nextCardFrontTextUI.text = "Well Done!";
        }
    }

}
