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

        public Activity activity = Activity.OnlyText; // NOTE: not every activity allowed here
        public Interaction interaction = Interaction.Continue;
        public string speaker;
        public string text;

        // Optional data for different activities
        public MultipleChoiceOptions multipleChoice; // Data for Interaction.MultipleChoice (many activities work with this)
        public TableData tableData; // Data for Activity.Table with Interaction.Continue/MultipleChoice
        public Pair[] pairs; // Data for Activity.Pairing with Interaction.Pairing
        public Flashcard[] flashcards; // Data for Activity.Flashcards with Interaction.Flashcards
        public GeometrySceneData geometry; // Data for Activity.Geometry (multiple options of interactions here)

    }

}