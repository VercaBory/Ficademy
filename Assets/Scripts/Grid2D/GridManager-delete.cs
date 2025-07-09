using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class GridManagerCellDelete : MonoBehaviour
{
    public GameObject gridPointPrefab;
    public GameObject selectedMarkerPrefab;
    public GameObject targetMarkerPrefab;

    public GameObject gridLinePrefab;
    public GameObject axisLinePrefab;

    public int gridSize = 5;
    [SerializeField] float cellSize = 50f;

    private GameObject selectedMarker;
    private Vector2Int targetPoint;


    void Start()
    {
        GenerateGrid();

        // Example: Pick a random target point
        targetPoint = new Vector2Int(Random.Range(-gridSize, gridSize + 1), Random.Range(-gridSize, gridSize + 1));
        SpawnMarker(targetPoint, targetMarkerPrefab);
    }

    void GenerateGrid()
    {
        DrawGridLines();
        DrawAxes();

        for (int x = -gridSize; x <= gridSize; x++)
        {
            for (int y = -gridSize; y <= gridSize; y++)
            {
                //GameObject point = Instantiate(gridPointPrefab, new Vector3(x, y, 0), Quaternion.identity, transform);
                GameObject point = Instantiate(gridPointPrefab, transform);
                point.GetComponent<RectTransform>().anchoredPosition = new Vector2(x * cellSize, y * cellSize);
                var gp = point.GetComponent<GridPoint>();
                gp.coordinates = new Vector2Int(x, y);
                gp.OnClicked.AddListener(HandlePointClicked);
                Button btn = point.GetComponent<Button>();
                btn.onClick.AddListener(() => gp.HandleClick());
            }
        }
    }

    void DrawGridLines()
    {
        // Draw vertical grid lines (spanning along the Y-axis)
        for (int x = -gridSize; x <= gridSize; x++)
        {
            GameObject line = Instantiate(gridLinePrefab, transform);
            RectTransform lineRectTransform = line.GetComponent<RectTransform>();
            lineRectTransform.anchoredPosition = new Vector2(x * cellSize, 0); // Horizontal grid line
            lineRectTransform.localRotation = Quaternion.identity; // Make sure it's not rotated

            line.transform.rotation = Quaternion.Euler(0, 0, 90); // Rotate to vertical

        }

        // Draw horizontal grid lines (spanning along the X-axis)
        for (int y = -gridSize; y <= gridSize; y++)
        {
            GameObject line = Instantiate(gridLinePrefab, transform);
            RectTransform lineRectTransform = line.GetComponent<RectTransform>();
            lineRectTransform.anchoredPosition = new Vector2(0, y * cellSize); // Vertical grid line
            lineRectTransform.localRotation = Quaternion.identity; // Make sure it's not rotated
        }
    }

    void DrawAxes()
    {
        // Draw X-axis (horizontal line)
        GameObject xAxis = Instantiate(axisLinePrefab, transform);
        RectTransform xAxisRect = xAxis.GetComponent<RectTransform>();
        xAxisRect.anchoredPosition = new Vector2(0, 0); // Centered at the origin
        xAxisRect.localRotation = Quaternion.identity; // Ensure it's not rotated
        //xAxisRect.sizeDelta = new Vector2(gridSize * 2 * cellSize, 1); // Stretch across X-axis

        // Draw Y-axis (vertical line)
        GameObject yAxis = Instantiate(axisLinePrefab, transform);
        RectTransform yAxisRect = yAxis.GetComponent<RectTransform>();
        yAxisRect.anchoredPosition = new Vector2(0, 0); // Centered at the origin
        yAxisRect.localRotation = Quaternion.identity; // Ensure it's not rotated
        //yAxisRect.sizeDelta = new Vector2(1, gridSize * 2 * cellSize); // Stretch across Y-axis

        yAxis.transform.rotation = Quaternion.Euler(0, 0, 90); // Rotate to vertical

    }


    void HandlePointClicked(Vector2Int clicked)
    {
        Debug.Log($"Clicked: {clicked}");
        SpawnMarker(clicked, selectedMarkerPrefab);

    }

    void SpawnMarker(Vector2Int pos, GameObject prefab)
    {
        GameObject marker = Instantiate(prefab, transform);
        marker.GetComponent<RectTransform>().anchoredPosition = new Vector2(pos.x * cellSize, pos.y * cellSize);

        // If it's the target marker, add the click listener to handle its click
        if (prefab == targetMarkerPrefab)
        {
            Button btn = marker.GetComponent<Button>();
            btn.onClick.AddListener(() => HandleTargetMarkerClick());
        }
    }

    void HandleTargetMarkerClick()
    {
        Debug.Log("Target marker clicked!");

        // You can now handle the target being clicked, or trigger the feedback logic.
        // If the player clicks the target, for example:
        if (selectedMarker != null && selectedMarker.transform.position == targetMarkerPrefab.transform.position)
        {
            Debug.Log("Correct! Target marker was clicked.");
            // Trigger feedback or go to next scene
        }
    }
}