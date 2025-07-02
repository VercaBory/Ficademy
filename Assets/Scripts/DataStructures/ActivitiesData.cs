using System.Collections.Generic;

// Represents different types of activities that the student can perform

[System.Serializable]
public enum ActivityTypes // TODO use for step.interaction
{
    Continue, // Continue to the next step, no interaction, optional animation
    MultipleChoice, // Multiple choice questions with answers
    YesNo, // Use with multipleChoiceQuestions with two answers: 0/1, yes/no, ano/ne, true/false
    Pairing, // Pairing items (left and right columns)
    Flashcards // Flashcards with front and back text
}
// TODO rozmyslet jestli chci ty typy a jestli chci udelat classu public static class ActivityTypes ktera by drzela uvnitr ty Pair, Flashcards...

[System.Serializable]
public class ActivityData
{
    public ActionData continueAction; // only for ActivityTypes.Continue
    public List<Flashcard> flashcards;
    public List<Pair> pairs;
    public List<MultipleChoiceQuestion> multipleChoiceQuestions;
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
public class SimpleQuestion // TODO nahradit SimpleQuestion za MultipleChoiceQuestion?
{
    public string questionText;
    public string correctAnswer; // NOTE: for now used only in GuessWhat so only supports yes/no
    public string correctiveFeedback; // TODO rename to feedback, even though it's always corrective feedback
}

[System.Serializable]
public class MultipleChoiceQuestion
{
    public string question;
    public List<Answer> answers;
    //public string layout;
    //public int gridRows;
    //public int gridColumns;
    public string imagePath = ""; // Optional: path to the image (part of the question)
    public bool randomizeAnswers = false; // TODO implement this feature

    // TODO? correctiveFeedback; 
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
