using System.Collections.Generic;

public class MathGuideData
{
    [System.Serializable]
    public class Step
    {
        //public string type; // NOT USED
        public string speaker;
        public string message; // TODO jak vyresit, ze multiple choice question ma message uz v sobe? 
        public Activity activity = Activity.OnlyText;
        public Interaction interaction = Interaction.Continue;


        // Optional data for different activities
        public MultipleChoiceOptions multipleChoice; // Data for Interaction.MultipleChoice (many activities work with this)
        public string yesNoAnswer; // Data for Interaction.YesNo, should be "yes" or "no" // TODO take from ActivitiesData
        public Pair[] pairs; // Data for Activity.Pairing with Interaction.Pairing
        public Flashcard[] flashcards; // Data for Activity.Flashcards with Interaction.Flashcards
        public GeometrySceneData geometry; // Data for Activity.Geometry (multiple options of interactions here)
    }

    /* [System.Serializable]
     public enum StepType
     {

     }*/



}


