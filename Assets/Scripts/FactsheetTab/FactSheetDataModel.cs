using System;
using System.Collections.Generic;

// TODO refactoring needed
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
    public string chapterName = "";
    public string blockName = "";
    public string lessonName = "";
}