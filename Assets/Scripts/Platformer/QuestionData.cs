using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class QuestionData
{
    public string question;
    public string[] answers;
    public int correctIndex;
}

[System.Serializable]
public class QuestionList
{
    public List<QuestionData> questions;
}

// This class is not used in the end --> TODO delete it