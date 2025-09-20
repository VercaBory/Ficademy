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

    public GameObject cardUI; // The card GameObject TODO udelat to, abych tam natahla tu kartu a ne text z karty
    public GameObject currentCard;  // TODO tohle je to same co o radek nad --> spojit
    public GameObject nextCard;

    public TextMeshProUGUI frontTextUI; // The text component that displays the front of the card
    public TextMeshProUGUI backTextUI;
    public TextMeshProUGUI nextCardFrontTextUI;
    private bool isFront = true;

    private Action onCompleteCallback;

    private int currentCardIndex = 0;

    private List<Flashcard> activeDeck = new List<Flashcard>();
    //public CardAnimator cardAnimator;
    public float slideDuration = 0.5f;  // Duration of the card slide animation

    public Vector3 slideOutPositionLeft = new Vector3(-1000, 0, 0);  // Position to slide left (off-screen)
    public Vector3 slideOutPositionRight = new Vector3(1000, 0, 0);  // Position to slide right (off-screen)

    //private Vector3 initialPosition;

    public void Setup(Step step, Action onComplete) // TODO send just step.flashcards, not the whole step!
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

        /*if (currentCard != null)
        {
            initialPosition = currentCard.transform.position;
        }*/
    }

    /*void Start()
    {

        activeDeck = new List<FlashcardData>(currentDeck.cards);
        currentCardIndex = 0;
        InitializeTopCard();

        if (currentCard != null)
        {
            initialPosition = currentCard.transform.position;
        }
    }

    void Awake()
    {
        filePath = Path.Combine(Application.streamingAssetsPath, fileName);

        if (File.Exists(filePath))
        {
            LoadDeck();
        }
        else
        {
            Debug.LogError("JSON file not found at: " + filePath);
        }
    }*/



    /*public void SaveProgress() // TODO implement this and use
    {
        string updatedJson = JsonConvert.SerializeObject(currentDeck, true);
        File.WriteAllText(Application.persistentDataPath + "/flashcards_progress.json", updatedJson);
    }*/

    //public void InitializeTopCard(int index)
    public void InitializeTopCard()
    {
        Logger.LogFlashcardShown(currentDeck[0].frontText, currentDeck[0].backText);
        //if (index >= 0 && index < currentDeck.cards.Count)
        //{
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


    // Call this function when the "known" button is pressed
    public void OnKnowThisCard()
    {
        Logger.LogFlashcardResponse("Know");
        activeDeck.RemoveAt(currentCardIndex);
        if (activeDeck.Count >= 1)
        {
            currentCardIndex = currentCardIndex % activeDeck.Count;
            ChangeNextCardText(); // TODO
        }
        else
        {
            nextCardFrontTextUI.text = "Well Done!";
        }


        // Animate the card sliding out to the left (or right)
        StartCoroutine(AnimateCardSlide(true));  // False means sliding left (known)


        // After the card slides out, move to next
        // ShowNextCardOrFinish(); // moved to OnCardSlideComplete()
    }

    // Call this function when the "unsure" button is pressed
    public void OnNotSureAboutCard()
    {
        Logger.LogFlashcardResponse("NotSure");

        activeDeck.RemoveAt(currentCardIndex);
        if (activeDeck.Count >= 1)
        {
            currentCardIndex = currentCardIndex % activeDeck.Count;
            ChangeNextCardText(); // TODO
        }
        else
        {
            nextCardFrontTextUI.text = "Well Done!";
        }


        // Animate the card sliding out to the left (or right)
        StartCoroutine(AnimateCardSlide(true));  // False means sliding left (unsure)



        // After the card slides out, move to next
        // ShowNextCardOrFinish(); // moved to OnCardSlideComplete()
    }

    // Call this function when the "don't know" button is pressed
    public void OnDontKnowThisCard()
    {
        Logger.LogFlashcardResponse("DontKnow");

        if (activeDeck.Count >= 1)
        {
            currentCardIndex = (currentCardIndex + 1) % activeDeck.Count;
            ChangeNextCardText(); // TODO
        }
        else
        {
            nextCardFrontTextUI.text = "This has to be the current question";
        }



        // Animate the card sliding out to the right (or left)
        StartCoroutine(AnimateCardSlide(false));  // True means sliding right (don't know)


        // NOTE: Here we do not remove the card from active deck

        // After the card slides out, move to next
        // ShowNextCardOrFinish(); // moved to OnCardSlideComplete()
    }

    // Coroutine to handle the card sliding animation
    private IEnumerator AnimateCardSlide(bool isRightSwipe)
    {
        ResetButtons();

        Vector3 startPosition = nextCard.transform.position; // necessary when using scroll view

        // Choose the correct direction for the slide
        Vector3 targetPosition = startPosition + (isRightSwipe ? slideOutPositionRight : slideOutPositionLeft);

        float timeElapsed = 0;

        // Slide the card to the target position over time
        while (timeElapsed < slideDuration)
        {
            currentCard.transform.position = Vector3.Lerp(startPosition, targetPosition, timeElapsed / slideDuration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        // Ensure the card ends up at the target position
        //currentCard.transform.position = targetPosition;

        // Return the card to the start position 
        currentCard.transform.position = startPosition;

        // Card has finished sliding, handle the next steps
        OnCardSlideComplete();
    }

    // Callback after the card has finished sliding
    private void OnCardSlideComplete()
    {
        Debug.Log("Card has been moved out of view.");
        ShowNextCardOrFinish();
        Button button = flipButton.GetComponent<Button>();
        button.interactable = true;
    }

    private void SetTopCard()
    {
        //currentCard.transform.position = initialPosition; // this won't work within scroll view
        currentCard.transform.position = nextCard.transform.position;
        currentCard.transform.rotation = Quaternion.identity;  // Reset rotation to 0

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

    /*private void UpdateCardTexts()
    {
        // Get the current card in the deck
        if (activeDeck.Count > 0)
        {
            FlashcardData currentCard = activeDeck[currentCardIndex];
            frontTextUI.text = currentCard.frontText;
            backTextUI.text = currentCard.backText;
        }
    }*/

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
