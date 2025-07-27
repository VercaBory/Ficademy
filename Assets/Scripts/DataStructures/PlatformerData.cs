using System.Collections.Generic;

public class PlatformerData
{

    /*
    // TODO maybe
    [System.Serializable]
    public class GameData
    {
        public string description;
        public List<Step> steps;
    }*/
    [System.Serializable]
    public class Step
    {
        public string question;
        public string imagePath = ""; // Optional: path to the image (part of the question)
        public MultipleChoice multipleChoice;
    }
}
