using System.Collections.Generic;

public class MathGuideData
{
    [System.Serializable]
    public class Step
    {
        public string type;
        public string speaker;
        public string message;
        public string interaction; // options: yesno, multiple_choice, match_pairs, flashcard, continue, function
        public string correctAnswer;
        public string[] options;
        public int correctIndex;
        public Pair[] pairs; // only interaction=="match_pairs"
        public Flashcard[] flashcards; // only interaction=="flashcard"
        public string functionDefinition; // only for interaction=="function".  i.e. x^2 + 3x + 2
    }
}
