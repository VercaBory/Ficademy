using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GridPoint : MonoBehaviour
{
    public Vector2Int coordinates;

    public UnityEvent<Vector2Int> OnClicked;

    public void HandleClick()
    {
        OnClicked?.Invoke(coordinates);
        //Debug.Log($"Clicked on point: {coordinates}");
    }
}