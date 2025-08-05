using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;


[System.Serializable]
public class CourseIndex
{
    public string courseName;
    public List<string> chapters;
}

[System.Serializable]
public class ChapterIndex
{
    public string chapterName;
    public string description = "";
    public List<string> blocks;
}

[System.Serializable]
public class BlockIndex
{
    public string blockName;
    public List<LectureMetaData> lectures = new List<LectureMetaData>(); // NOTE: mainly with lecture type MathGuide
    public List<LectureMetaData> practice = new List<LectureMetaData>(); // NOTE: mainly with lecture type Platformer, Guess
}

[System.Serializable]
public class LectureMetaData
{
    public string lectureName;
    public string description = "";
    public string jsonFileName;  // just the file name, e.g. "platformer.json"
    public string lectureType;
}