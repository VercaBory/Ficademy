using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExerciseController : MonoBehaviour
{

    public GameObject ExerciseNavigation;


    void OnEnable()
    {
        PairMatchingManager.OnMatchingCompleted += HandleGameFinished;
    }

    void OnDisable()
    {
        PairMatchingManager.OnMatchingCompleted -= HandleGameFinished;
    }

    void HandleGameFinished()
    {
        Debug.Log("recievved signal matching completed");
        ExerciseNavigation.SetActive(true);
    }
}