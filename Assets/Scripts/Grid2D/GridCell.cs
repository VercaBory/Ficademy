using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class GridCell : MonoBehaviour
{
    public Vector2Int coordinates;
    public UnityEvent<Vector2Int> OnClicked = new();

    void Start()
    {
        GetComponent<Button>().onClick.AddListener(() => OnClicked.Invoke(coordinates));
    }

    public void Highlight(Color color)
    {
        GetComponent<Image>().color = color;
        Image[] images = GetComponentsInChildren<Image>();
        if (images.Length > 1)
        {
            // Assuming second Image is the visual
            images[1].color = color;
        }
        else
        {
            Debug.LogWarning("No child Image component found to highlight.");
        }

    }

    public void ResetHighlight(Color defaultColor)
    {
        GetComponent<Image>().color = defaultColor;
    }
}
