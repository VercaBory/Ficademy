using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// DELETE THIS SCRIPT 

public class QuestionLoader : MonoBehaviour
{
    public static QuestionLoader Instance { get; private set; }
    public List<QuestionData> loadedQuestions;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);

        LoadQuestions();
    }

    private void LoadQuestions()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("questions");
        if (jsonFile != null)
        {
            QuestionList list = JsonUtility.FromJson<QuestionList>(jsonFile.text);
            loadedQuestions = list.questions;
        }
        else
        {
            Debug.LogError("Question JSON file not found!");
        }
    }
}
