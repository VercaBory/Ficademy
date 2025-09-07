using System.Collections.Generic;

[System.Serializable]
public class PlatformerData
{

    public string title;
    public string description;
    public string pathToSources; // Folder where images, videos etc. are stored // TODO implement this
    public bool shuffleOnWrongAnswer = true; // Controls whether shuffling is enabled
    public List<PlatformerData.Step> steps; // NOTE: this is a simplified version of the Step class used in other minigames

    [System.Serializable]
    public class Step
    {
        public string question;
        public string imagePath = ""; // Optional: path to the image (part of the question)
        public MultipleChoice multipleChoice;
    }

}


