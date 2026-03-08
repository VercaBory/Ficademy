using System.Collections.Generic;

// Represents different types of activities that the student can see
[System.Serializable]
public enum ContentType
{
    OnlyText,
    Geometry,
    Transformation,
    Table,
    Image,
    Latex,
    OnlyInteraction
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
    public bool randomizeAnswers = false; // TODO: not implemented yet
}
[System.Serializable]
public class Answer
{
    public string id = "";
    public string text;
    public string imagePath = ""; // TODO: implement image display in answers
    public bool isCorrect;
    public string feedback = "";
    public ActionData action = new ActionData();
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
    Geometric, // Add or remove geometric object in current GeometryScene
    Transformation, // Apply transformation to existing geometric object
    Image, // Change image in ContentType.Image
}

public enum Speaker
{
    Teacher,
    Assistant
}


