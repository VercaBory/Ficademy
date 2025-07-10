using System.Collections.Generic;

public class PlaneLandingData
{
    [System.Serializable]
    public class GameData
    {
        public GameInfo game;
        public GeometrySceneData geometry;
        public List<Step> steps;
        public FinalFeedback final_feedback;
    }

    [System.Serializable]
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
        public string type; // "select_transformations" or "apply_transformation" // TODO change this closer to MathGuide structure
        public string teacherMessage;
        public List<Option> options;
        public string selection_type; // "single" or "multiple" // TODO maybe not necessary
    }

    [System.Serializable]
    public class Option
    {
        public Answer answer;
        public TransformationData transformation; // Optional for step.type == apply_transformation
    }

    [System.Serializable]
    public class FinalFeedback
    {
        public string success;
        public string failure;
    }
}