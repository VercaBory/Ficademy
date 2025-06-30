using System;
using System.Collections.Generic;

// TODO is this used? if yes, move and unify with ActivityTypes.cs
[Serializable]
public class FlashcardData
{
    public string frontText;
    public string backText;
    public string status = "new"; // can be: "new", "known", "unsure", "dontknow"
}

[Serializable]
public class FlashcardDeck
{
    public string deckName;
    public List<FlashcardData> cards;
}
