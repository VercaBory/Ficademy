using System.Collections.Generic;

[System.Serializable]
public class GuessWhatData
{
    public string title;
    public string description;
    public string pathToSources; // TODO: implement image/video source loading
    public List<TermData> terms;

    [System.Serializable]
    public class TermData
    {
        public string term;
        public List<YesNoQuestion> questions;
        public string finalMessage;

    }
}
