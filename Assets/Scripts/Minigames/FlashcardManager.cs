using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using System.IO;
using TMPro;

public class FlashcardManager : MonoBehaviour
{
    public string fileName = "default_deck.json";
    private string filePath;
    public FlashcardDeck currentDeck;
    public GameObject flipButton;
    public GameObject backButtonsGroup;

    public GameObject cardUI; // The card GameObject TODO udelat to, abych tam natahla tu kartu a ne text z karty
    public GameObject currentCard;  // TODO tohle je to same co o radek nad --> spojit
    public GameObject nextCard;

    public TextMeshProUGUI frontTextUI; // The text component that displays the front of the card
    public TextMeshProUGUI backTextUI;
    public TextMeshProUGUI nextCardFrontTextUI;
    private bool isFront = true;


    private int currentCardIndex = 0;

    private List<FlashcardData> activeDeck = new List<FlashcardData>();
    //public CardAnimator cardAnimator;
    public float slideDuration = 0.5f;  // Duration of the card slide animation

    public Vector3 slideOutPositionLeft = new Vector3(-1000, 0, 0);  // Position to slide left (off-screen)
    public Vector3 slideOutPositionRight = new Vector3(1000, 0, 0);  // Position to slide right (off-screen)

    private Vector3 initialPosition;

    void Start()
    {

        activeDeck = new List<FlashcardData>(currentDeck.cards);
        currentCardIndex = 0;
        InitializeTopCard();


        /*if (currentDeck != null && currentDeck.cards.Count > 0)
        {
            ShowCard(currentCardIndex);
        }*/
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
    }

    public void LoadDeck()
    {
        string json = File.ReadAllText(filePath);
        currentDeck = JsonUtility.FromJson<FlashcardDeck>(json);
        Debug.Log($"Loaded deck '{currentDeck.deckName}' with {currentDeck.cards.Count} cards");
    }

    public void SaveProgress() // TODO pouzit nekde
    {
        string updatedJson = JsonUtility.ToJson(currentDeck, true);
        File.WriteAllText(Application.persistentDataPath + "/flashcards_progress.json", updatedJson);
    }

    //public void InitializeTopCard(int index)
    public void InitializeTopCard()
    {
        //if (index >= 0 && index < currentDeck.cards.Count)
        //{
            frontTextUI.text = currentDeck.cards[0].frontText;
            backTextUI.text = currentDeck.cards[0].backText;
            if(currentDeck.cards.Count > 1)
            {
                nextCardFrontTextUI.text = currentDeck.cards[1].frontText;
            }
            

            frontTextUI.gameObject.SetActive(true);
            backTextUI.gameObject.SetActive(false);
            isFront = true;
        //}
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

    /*
    public void OnKnowThisCard()
    {
        activeDeck[currentCardIndex].status = "known";

        // Trigger the slide animation (slide out to the left for "known")
        cardAnimator.AnimateCardSlide(isRightSwipe: false);

        // After the card slides out, we can handle the next card and remove this one
        StartCoroutine(HandleCardRemoval());
    }

    public void OnNotSureAboutCard()
    {
        activeDeck[currentCardIndex].status = "unsure";

        cardAnimator.AnimateCardSlide(isRightSwipe: false);

        // Just move to next, but keep card for future
        currentCardIndex++;
        if (currentCardIndex >= activeDeck.Count) currentCardIndex = 0;

        ShowCard(currentCardIndex);
    }

    public void OnDontKnowThisCard()
    {
        activeDeck[currentCardIndex].status = "dontknow";

        cardAnimator.AnimateCardSlide(isRightSwipe: false);


        // Move this card to bottom of the deck
        FlashcardData cardToRetry = activeDeck[currentCardIndex];
        activeDeck.RemoveAt(currentCardIndex);
        activeDeck.Add(cardToRetry);

        if (currentCardIndex >= activeDeck.Count) currentCardIndex = 0;
        ShowCard(currentCardIndex);
    }

    private IEnumerator HandleCardRemoval()
    {
        // Wait for the animation to finish (you can adjust this if needed to match slide duration)
        yield return new WaitForSeconds(cardAnimator.slideDuration);

        // Remove the card after the animation
        activeDeck.RemoveAt(currentCardIndex);

        // If we're at the end of the deck, reset to the beginning
        if (currentCardIndex >= activeDeck.Count)
        {
            currentCardIndex = 0;
        }

        ShowNextCardOrFinish();
    }

    private void ShowNextCardOrFinish()
    {
        if (activeDeck.Count == 0)
        {
            Debug.Log("Session complete!");
            // TODO Show summary UI or end screen
            return;
        }

        ShowCard(currentCardIndex);
    }*/


    // Call this function when the "known" button is pressed
    public void OnKnowThisCard()
    {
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


        // Animate the card sliding out to the left (or right if you prefer)
        StartCoroutine(AnimateCardSlide(true));  // False means sliding left (known)


        // After the card slides out, move to next
        // ShowNextCardOrFinish(); // moved to OnCardSlideComplete()
    }

    // Call this function when the "unsure" button is pressed
    public void OnNotSureAboutCard()
    {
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


        // Animate the card sliding out to the left (or right if you prefer)
        StartCoroutine(AnimateCardSlide(true));  // False means sliding left (unsure)



        // After the card slides out, move to next
        // ShowNextCardOrFinish(); // moved to OnCardSlideComplete()
    }

    // Call this function when the "don't know" button is pressed
    public void OnDontKnowThisCard()
    {
        if (activeDeck.Count >= 1)
        {
            currentCardIndex = (currentCardIndex + 1) % activeDeck.Count;
            ChangeNextCardText(); // TODO
        }
        else
        {
            nextCardFrontTextUI.text = "This has to be the current question";
        }
        


        // Animate the card sliding out to the right (or left if you prefer)
        StartCoroutine(AnimateCardSlide(false));  // True means sliding right (don't know)


        // NOTE: Here we do not remove the card from active deck

        // After the card slides out, move to next
        // ShowNextCardOrFinish(); // moved to OnCardSlideComplete()
    }

    // Coroutine to handle the card sliding animation
    private IEnumerator AnimateCardSlide(bool isRightSwipe)
    {
        ResetButtons();

        // Choose the correct direction for the slide
        Vector3 targetPosition = initialPosition + (isRightSwipe ? slideOutPositionRight : slideOutPositionLeft);

        float timeElapsed = 0;

        // Slide the card to the target position over time
        while (timeElapsed < slideDuration)
        {
            currentCard.transform.position = Vector3.Lerp(initialPosition, targetPosition, timeElapsed / slideDuration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        // Ensure the card ends up at the target position
        currentCard.transform.position = targetPosition;

        // Card has finished sliding, handle the next steps
        OnCardSlideComplete();
    }

    // Callback after the card has finished sliding
    private void OnCardSlideComplete()
    {
        Debug.Log("Card has been moved out of view.");
        // Here you can update the deck, recycle cards, or show the next one
        ShowNextCardOrFinish();
        Button button = flipButton.GetComponent<Button>();
        button.interactable = true;
    }

    private void ResetTopCard()
    {
        currentCard.transform.position = initialPosition;
        currentCard.transform.rotation = Quaternion.identity;  // Reset rotation to 0

        if (activeDeck.Count > 0)
        {
            FlashcardData nextCard = activeDeck[currentCardIndex];
            frontTextUI.text = nextCard.frontText;
            backTextUI.text = nextCard.backText;
            frontTextUI.gameObject.SetActive(true);
            backTextUI.gameObject.SetActive(false);
            isFront = true;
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
            // TODO Show summary UI or end screen --> depends if it is component of some other game or just standalone practice
            return;
        }
        
        ResetTopCard();
    }

    // Simulate showing the next card in the deck
    private void ChangeNextCardText()
    {
        // Get the next card in the deck and update cardB's text
        if (activeDeck.Count >= 1)
        {
            FlashcardData nextCard = activeDeck[(currentCardIndex)];
            nextCardFrontTextUI.text = nextCard.frontText;
            nextCardFrontTextUI.gameObject.SetActive(true);
        } else {
            nextCardFrontTextUI.text = "Well Done!";
        }
    }

}
