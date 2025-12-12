using System.Collections.Generic;

[System.Serializable]
public class GuessWhatData
{

    public string title;
    public string description;
    public string pathToSources; // Folder where images, videos etc. are stored // TODO implement this
    public List<TermData> terms;

    [System.Serializable]
    public class TermData
    {
        public string term;
        public List<YesNoQuestion> questions;
        public string finalMessage; // Message shown after the last question
    }
}
