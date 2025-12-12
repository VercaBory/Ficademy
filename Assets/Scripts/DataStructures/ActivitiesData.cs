using System.Collections.Generic;

// Represents different types of activities that the student can see
[System.Serializable]
public enum ContentType
{
    OnlyText, // Only showing a message, pairs with interaction Continue
    Geometry, // Pairs with interaction MultipleChoice, Continue, YesNo, ?Pairing? TODO
    Transformation, // Pairs with interaction Continue, YesNo, ?Pairing? TODO
    Table, // Pairs with interaction Continue, YesNo, ?Pairing? TODO
    Image,
    Latex,
    //Link

    OnlyInteraction // Note: use only when dividing one step into two so that the interaction is shown under the content

    // NOTE: every content can also include a teacher message
}

// Represents different types of interactions that the student can do
[System.Serializable]
public enum Interaction
{
    None, // No interaction, just showing a message and continuing to the next step
    Continue, // Continue to the next step, no interaction, optional animation
    MultipleChoice, // Pick one of the 3-4 answers
    YesNo, // Pick Yes/No or 0/1 answer
    Pairing, // Pairing items (left and right columns)
    Flashcards // Flashcards with front and back text
}

[System.Serializable]
public class Flashcard
{
    public string frontText;
    public string backText;
    // TODO implement this: public FlashcardStatus status = FlashcardStatus.New;
}

[System.Serializable]
public enum FlashcardStatus
{
    New,
    Known,
    Unsure,
    DontKnow
}


[System.Serializable]
public class Pair
{
    public string left;
    public string right;
}

[System.Serializable]
public class YesNoQuestion // primarili used for GuessWhat, for other complex games use MultipleChoice with two answers
{
    public string questionText;
    public YesNoAnswer correctAnswer; // Only Yes, No, 0, or 1 allowed
    public string correctiveFeedback = "";
}

public enum YesNoAnswer
{
    Yes = 1,
    No = 0
}

[System.Serializable]
public class MultipleChoice
{
    public List<Answer> answers;
    //public string layout;
    //public int gridRows;
    //public int gridColumns;
    public bool randomizeAnswers = false; // TODO implement this feature
}
[System.Serializable]
public class Answer
{
    public string id = ""; // TODO maybe change everywhere to int
    public string text;
    public string imagePath = ""; //TODO implement this // Optional: path to the image (part of the answer)
    public bool isCorrect;
    public string feedback = "";
    public ActionData action = new ActionData(); // action to perform when this answer is selected, e.g. transform grid, add new object...
}

[System.Serializable]
public class ActionData
{
    public ActionType actionType = ActionType.None; // Type of action to perform when this answer is selected
    public GeometrySceneData geometricData; // Optional: data for ActionType.Geometric
    public TransformationData transformationData; // Optional: data for ActionType.Transformation
    public ImageData imageData; // Optional: data for ActionType.Image
}

[System.Serializable]
public enum ActionType
{
    None,
    Geometric, // Add or remove geometric object (e.g., point, vector, function) in the current GeometryScene.
    Transformation, // Applying transformation (e.g., translation, rotation) to an existing geometric object
    Image, // Change the image to a new one (note: only for ContentType.Image)

    // NOTE: Geometric and Transformation types can be only used if the interaction is happening in the GeometryScene. 
    // Otherwise add step before the question that will load the GeometryScene.


    // TODO:
    // Animation,        // Fade, slide, winning confetti, etc.
    // Reset,            // Reset to previous state
    // TODO image
}

public enum Speaker
{
    Teacher,
    Assistant
}


