using System.Collections.Generic;

// Represents different types of activities that the student can see
[System.Serializable]
public enum Activity
{
    OnlyText, // Only showing a message, pairs with interaction Continue
    MultipleChoice, // Multiple choice questions with answers
    YesNo, // Use with MultipleChoiceOptionss with two answers: 0/1, yes/no, ano/ne, true/false
    Pairing, // Pairing items (left and right columns)
    Flashcards, // Flashcards with front and back text
    Geometry, // Pairs with interaction Continue, YesNo, ?Pairing? TODO
    Transformation, // Pairs with interaction Continue, YesNo, ?Pairing? TODO
    Table, // Pairs with interaction Continue, YesNo, ?Pairing? TODO
    Image,
    Link

    // NOTE: all activities can contain a teacher message
}

// Represents different types of interactions that the student can do
[System.Serializable]
public enum Interaction // TODO use for step.interaction
// NOTE: we need this class, because for Activities like Geometry, Transformation, Image etc. we might have different interactions
{
    Continue, // Continue to the next step, no interaction, optional animation
    MultipleChoice, // Pick one of the 3-4 answers
    YesNo, // Pick Yes or No
    Pairing, // Pairing items (left and right columns)
    Flashcards // Flashcards with front and back text
}

[System.Serializable]
public class ActivityData
{
    public ActionData continueAction; // only for Interaction.Continue
    public List<Flashcard> flashcards;
    public List<Pair> pairs;
    public List<MultipleChoiceOptions> MultipleChoiceOptionss;
}

[System.Serializable]
public class Flashcard
{
    public string frontText;
    public string backText;
    public FlashcardStatus status = FlashcardStatus.New;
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
public class YesNoQuestion
{
    public string questionText;
    public YesNoAnswer correctAnswer; // Only Yes, No, 0, or 1 allowed
    public string correctiveFeedback; // TODO rename to feedback, even though it's always corrective feedback

    // Checks if the provided answer string matches the correct answer, case-insensitive
    /*public bool IsCorrect(string answer)
    {
        if (string.IsNullOrWhiteSpace(answer))
            return false;

        answer = answer.Trim().ToLowerInvariant();
        if (correctAnswer == YesNoAnswer.Yes)
            return answer == "yes" || answer == "1";
        else
            return answer == "no" || answer == "0";
    }*/
}

public enum YesNoAnswer
{
    Yes = 1,
    No = 0
}

[System.Serializable]
public class MultipleChoiceOptions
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
    public string id; // TODO maybe change everywhere to int
    public string text;
    public string imagePath = ""; // Optional: path to the image (part of the answer)
    public bool isCorrect;
    public string feedback;
    public ActionData action; // action to perform when this answer is selected, e.g. transform grid, add new object...
}

// TODO class for ImagaData and LinkData


[System.Serializable]
public class ActionData
{
    public ActionType actionType = ActionType.None; // Type of action to perform when this answer is selected
    public GeometrySceneData geometricData; // Optional: data for ActionType.Geometric
    public TransformationData transformationData; // Optional: data for ActionType.Transformation
}

[System.Serializable]
public enum ActionType
{
    None,
    Geometric, // Add or remove geometric object (e.g., point, vector, function) in the current GeometryScene.
    Transformation, // Applying transformation (e.g., translation, rotation) to an existing geometric object

    // NOTE: Geometric and Transformation types can be only used if the interaction is happening in the GeometryScene. 
    // Otherwise add step before the question that will load the GeometryScene.


    // TODO:
    // Animation,        // Fade, slide, winning confetti, etc.
    // Reset,            // Reset to previous state
}
