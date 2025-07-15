using System;
using System.Collections.Generic;
using UnityEngine;

public class CatchThemAllData
{

    [Serializable]
    public class GameData
    {
        public GameInfo game;
        public GeometrySceneData geometry;
        public List<Step> steps;
        public string finalFeedback;
    }

    [Serializable]
    public class GameInfo
    {
        public int level;
        public string title;
        public string description;
        public string instructions;
    }

    [System.Serializable]
    public class Step
    {
        public string id;
        public ContentType contentType = ContentType.OnlyText; // NOTE: not every activity allowed here
        public Interaction interaction = Interaction.Continue;
        public string speaker;
        public string message;

        // Optional data for different activities
        public MultipleChoiceOptions multipleChoice; // Data for Interaction.MultipleChoice (many activities work with this)
        public TableData tableData; // Data for ContentType.Table with Interaction.Continue/MultipleChoice
        public Pair[] pairs; // Data for ContentType.Pairing with Interaction.Pairing
        public Flashcard[] flashcards; // Data for ContentType.Flashcards with Interaction.Flashcards
        public GeometrySceneData geometry; // Data for ContentType.Geometry (multiple options of interactions here)

    }

}