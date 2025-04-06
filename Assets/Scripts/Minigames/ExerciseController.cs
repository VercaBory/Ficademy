using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExerciseController : MonoBehaviour
{

    public GameObject ExerciseNavigation;


    void OnEnable()
    {
        PairMatchingManager.OnMatchingCompleted += HandleGameFinished;
        QuestionManager.OnAnsweringCompleted += HandleGameFinished;
    }

    void OnDisable()
    {
        PairMatchingManager.OnMatchingCompleted -= HandleGameFinished;
        QuestionManager.OnAnsweringCompleted -= HandleGameFinished;
    }

    void HandleGameFinished()
    {
        ExerciseNavigation.SetActive(true);
    }
}