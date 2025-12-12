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
    public string id; // NOTE: do not let the teacher to fill this, it is generated automatically
    public string name;
    public string description = ""; // TODO should be shown somewhere?
    public List<string> chapters;

    // Private fields
    private string path = "";
    public string Path
    {
        get { return path; }
        set { path = value; }
    }

    public void EnsureId()
    {
        if (string.IsNullOrEmpty(id))
        {
            id = System.Guid.NewGuid().ToString();
        }
    }
}

[System.Serializable]
public class ChapterIndex
{
    public string id; // NOTE: do not let the teacher to fill this, it is generated automatically
    public string name;
    public string description = "";
    public List<string> blocks;

    // Private fields
    private string path = "";
    public string Path
    {
        get { return path; }
        set { path = value; }
    }
    private string courseID = "";
    public string CourseID
    {
        get { return courseID; }
        set { courseID = value; }
    }
    public void EnsureId()
    {
        if (string.IsNullOrEmpty(id))
            id = System.Guid.NewGuid().ToString();
    }

}

[System.Serializable]
public class BlockIndex
{
    public string id; // NOTE: do not let the teacher to fill this, it is generated automatically
    public string name;
    public List<LectureMetaData> lectures = new List<LectureMetaData>(); // NOTE: mainly with lecture type MathGuide
    public List<LectureMetaData> practice = new List<LectureMetaData>(); // NOTE: mainly with lecture type Platformer, Guess

    // Private fields
    private string path = "";
    public string Path
    {
        get { return path; }
        set { path = value; }
    }
    private string courseID = "";
    private string chapterID = "";

    public string CourseID
    {
        get { return courseID; }
        set { courseID = value; }
    }

    public string ChapterID
    {
        get { return chapterID; }
        set { chapterID = value; }
    }
    public void EnsureId()
    {
        if (string.IsNullOrEmpty(id))
            id = System.Guid.NewGuid().ToString();
    }
}

[System.Serializable]
public class LectureMetaData
{
    public string id; // NOTE: do not let the teacher to fill this, it is generated automatically
    public string name;
    public string description = "";
    public string jsonFileName;  // just the file name, e.g. "platformer.json"
    public LectureType lectureType;

    // Private fields
    private string courseID = "";
    private string chapterID = "";
    private string blockID = "";

    public string CourseID
    {
        get { return courseID; }
        set { courseID = value; }
    }

    public string ChapterID
    {
        get { return chapterID; }
        set { chapterID = value; }
    }

    public string BlockID
    {
        get { return blockID; }
        set { blockID = value; }
    }

    public void EnsureId()
    {
        if (string.IsNullOrEmpty(id))
            id = System.Guid.NewGuid().ToString();
    }
}

[System.Serializable]
public enum LectureType
{
    MathGuide,
    Platformer,
    GuessWhat,
    PlaneLanding,
    CatchThemAll
}