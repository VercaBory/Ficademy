using System.Collections.Generic;

[System.Serializable]
public class PlatformerData
{
    public string title;
    public string description;
    public string pathToSources;
    public bool shuffleOnWrongAnswer = true;
    public List<PlatformerData.Step> steps;

    [System.Serializable]
    public class Step
    {
        public string question;
        public string imagePath = "";
        public MultipleChoice multipleChoice;
    }
}