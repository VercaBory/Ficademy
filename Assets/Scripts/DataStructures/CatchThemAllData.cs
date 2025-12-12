using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CatchThemAllData
{
    public string title;
    public string description;
    public string pathToSources; // Folder where images, videos etc. are stored // TODO implement this
    public List<Step> steps;

    /*[Serializable]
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
    }*/



}