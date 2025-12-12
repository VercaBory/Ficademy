using System;
using System.Collections.Generic;

[Serializable]
public class FactSheet
{
    public List<FactEntry> facts;
}

[Serializable]
public class FactEntry
{
    public string id;
    public string text1 = ""; // e.g Pythagorean theorem
    public string text2 = ""; // e.g. a^2 + b^2 = c^2 // NOTE: can be empty
    public string createdAt; // ISO timestamp
    public Speaker speaker = Speaker.Teacher;

    // TODO refactor following, when LecturesManager is finished
    //public LectureMetaData lectureOrigin; // Metadata about the lecture where this fact was created 
    public string chapterName = "";
    public string blockName = "";
    public string lessonName = "";

    // Nice to have:
    // public List<string> tags; // e.g. ["math", "geometry"]
    // public string imagePath; // Path to an image file, if any
    // bool isFormal = true; // NOTE: formal uses the teacher icon as speaker, informal uses the assistant icon
}