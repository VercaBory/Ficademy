using System.Collections.Generic;

[System.Serializable]
public class PlaneLandingData
{
    /*[System.Serializable]
    public class GameData
    {
        public GameInfo game;
        public GeometrySceneData geometry;
        public List<Step> steps;
        public FinalFeedback final_feedback;
    }*/

    public string title;
    public string description;
    public string pathToSources; // Folder where images, videos etc. are stored // TODO implement this
    public List<Step> steps;


}