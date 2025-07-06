using System.Collections.Generic;

public class GuessWhatData
{
    // JSON classes
    /*[System.Serializable]
    public class GuessTermDataList { public List<TermData> terms; }*/

    [System.Serializable]
    public class TermData
    {
        public string term;
        public List<YesNoQuestion> questions;
        public string finalMessage; // Message shown after the last question
    }
}
