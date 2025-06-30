using System.Collections.Generic;

// TODO refactor this so it uses GeometryDataModel where possible

public class PlaneLandingData
{

    // Data Models
    [System.Serializable]
    public class GameData
    {
        public GameInfo game;
        public IconsData geometry;
        public List<Phase> phases;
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
    public class IconsData // TODO from GeometryDataModel
    {
        public AirplaneData airplane;
        public RunwayData runway;
    }

    [System.Serializable]
    public class AirplaneData // TODO from GeometryDataModel
    {
        public List<float> initial_position;
        public float rotation;
    }

    [System.Serializable]
    public class RunwayData // TODO from GeometryDataModel
    {
        public List<float> initial_position;
        public float rotation;
    }

    [System.Serializable]
    public class Phase
    {
        public string phase_type; // "select_transformations" or "apply_transformation"
        public string description;
        public List<Option> options; // only for "select_transformations"
        public Transformation transformation; // only for "apply_transformation"
        public string selection_type; // "single" or "multiple" (only for selection phase)
    }

    [System.Serializable]
    public class Option
    {
        public string id;
        public string text;
        public bool correct;
        public string feedback;
    }

    [System.Serializable]
    public class Transformation // TODO from GeometryDataModel
    {
        public string type; // "rotation", "translation", etc.
        public Parameter parameter; // NOTE: We want only one degree of freedom per question, if there is more parameters for some operation, two questions should be created
    }

    [System.Serializable]
    public class Parameter
    {
        public string parameter_type; // "angle", "vector", etc.
        public string question;
        public List<ParameterOption> options;
    }

    [System.Serializable]
    public class ParameterOption
    {
        public string id;
        public string text;
        public float angle; // for angle
        public List<float> vector2D; // for vector (nullable if not used) // TODO change type to Vector2D and also add option for Vector3D
        public bool correct;
        public string feedback;
    }

    [System.Serializable]
    public class FinalFeedback // TODO why is it also in GameData
    {
        public string success;
        public string failure;
    }


}
