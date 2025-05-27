using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// TODO tohle se asi nakonec nepouziva --> SMAZAT
[System.Serializable]
public class QuestionData
{
    public string question22;
    public string[] answers;
    public int correctIndex;
    //public string imagePath; // Optional: path to the image
}

[System.Serializable]
public class QuestionList
{
    public List<QuestionData> questions;
}

// This class is not used in the end --> TODO delete it