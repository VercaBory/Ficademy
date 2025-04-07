using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GridRenderer : MonoBehaviour
{
    public RectTransform graphArea;

    [Header("Grid Settings")]
    public float xMin = -5;
    public float xMax = 5;
    public float yMin = -5;
    public float yMax = 5;
    public float gridStep = 1f;

    [Header("Prefabs")]
    public GameObject linePrefab;
    public GameObject labelPrefab;

    private float width => graphArea.rect.width;
    private float height => graphArea.rect.height;

    void Start()
    {
        DrawGrid();
    }

    void DrawGrid()
    {
        ClearPrevious();

        for (float x = xMin; x <= xMax; x += gridStep)
        {
            DrawVerticalLine(x);
        }

        for (float y = yMin; y <= yMax; y += gridStep)
        {
            DrawHorizontalLine(y);
        }

        DrawAxes();
    }

    void DrawVerticalLine(float x)
    {
        GameObject line = Instantiate(linePrefab, graphArea);
        RectTransform rt = line.GetComponent<RectTransform>();

        float xPos = (x - xMin) / (xMax - xMin) * width;
        rt.anchorMin = new Vector2(0, 0);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(xPos, 0);
        rt.sizeDelta = new Vector2(1, height);

        AddLabel(x, new Vector2(xPos, -10), true);
    }

    void DrawHorizontalLine(float y)
    {
        GameObject line = Instantiate(linePrefab, graphArea);
        RectTransform rt = line.GetComponent<RectTransform>();

        float yPos = (y - yMin) / (yMax - yMin) * height;
        rt.anchorMin = new Vector2(0, 0);
        rt.anchorMax = new Vector2(1, 0);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0, yPos);
        rt.sizeDelta = new Vector2(width, 1);

        AddLabel(y, new Vector2(-20, yPos), false);
    }

    void DrawAxes()
    {
        // X Axis
        if (yMin <= 0 && yMax >= 0)
        {
            float yZero = (0 - yMin) / (yMax - yMin) * height;
            GameObject xAxis = Instantiate(linePrefab, graphArea);
            RectTransform rt = xAxis.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0, yZero);
            rt.sizeDelta = new Vector2(width, 2);
            xAxis.GetComponent<Image>().color = Color.black;
        }

        // Y Axis
        if (xMin <= 0 && xMax >= 0)
        {
            float xZero = (0 - xMin) / (xMax - xMin) * width;
            GameObject yAxis = Instantiate(linePrefab, graphArea);
            RectTransform rt = yAxis.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(xZero, 0);
            rt.sizeDelta = new Vector2(2, height);
            yAxis.GetComponent<Image>().color = Color.black;
        }
    }

void AddLabel(float value, Vector2 pos, bool isX)
{
    GameObject label = Instantiate(labelPrefab, graphArea);
    RectTransform rt = label.GetComponent<RectTransform>();
    TMP_Text text = label.GetComponent<TMP_Text>();

    if (isX)
    {
        rt.anchorMin = new Vector2(0f, 0.5f);
        rt.anchorMax = new Vector2(0f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(pos.x, -5); // Just below x-axis
        text.alignment = TextAlignmentOptions.Top; // Align above
    }
    else
    {
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(1f, 0.5f); // Align to left of y-axis
        rt.anchoredPosition = new Vector2(-5, pos.y); // Just left of y-axis
        text.alignment = TextAlignmentOptions.Right; // Align to left
    }

    text.text = value.ToString();
    text.fontSize = 18;
}

    void ClearPrevious()
    {
        foreach (Transform child in graphArea)
        {
            Destroy(child.gameObject);
        }
    }
}