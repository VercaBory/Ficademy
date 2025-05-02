using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeometryGrid : MonoBehaviour
{
    public RectTransform gridRect;
    public GameObject linePrefab;
    private Vector3 gridShiftedOrigin;

    [Header("Dimensions")]
    public float defaultMin = -5f;
    public float defaultMax = 5f;
    public float margin = 2f;
    private float cellSize; // TODO maybe make this public later when the graph interaction is implemented


    public void Start(){
        GenerateGrid();
    }

    public void GenerateGrid() // TODO make one with GridSize
    {
        // 0. Clear
        // TODO

        // 1. Determine grid bounds
        float minX = defaultMin - margin;
        float maxX = defaultMax + margin;

        float minY = defaultMin- margin;
        float maxY = defaultMax + margin;

        // 2. Compute cell size
        float gridWidth = maxX - minX; // number of cells in x direction
        float gridHeight = maxY - minY; // number of cells in y direction

        float shiftX = -(gridWidth / 2 + minX);
        float shiftY = -(gridHeight / 2 + minY);

        float cellSizeX = gridRect.rect.width / gridWidth;
        float cellSizeY = gridRect.rect.height / gridHeight;
        cellSize = Mathf.Min(cellSizeX, cellSizeY); // uniform scaling

        // 3. Define shifted origin
        gridShiftedOrigin = gridRect.position + new Vector3(shiftX * cellSize, shiftY * cellSize, 0); 

        // 4. Draw grid
        DrawGrid(linePrefab, gridShiftedOrigin, minX, maxX, minY, maxY, cellSize);

    }

    public void GenerateGrid(List<Vector3> objectsPos)
    {
        // 0. Clear
        // TODO

        // 1. Determine grid bounds
        var (minCorner, maxCorner) = ComputeMinMax(objectsPos);

        float minX = Mathf.Min(defaultMin, minCorner.x) - margin;
        float maxX = Mathf.Max(defaultMax, maxCorner.x) + margin;

        float minY = Mathf.Min(defaultMin, minCorner.y) - margin;
        float maxY = Mathf.Max(defaultMax, maxCorner.y) + margin;

        // 2. Compute cell size
        float gridWidth = maxX - minX; // number of cells in x direction
        float gridHeight = maxY - minY; // number of cells in y direction

        float shiftX = -(gridWidth / 2 + minX);
        float shiftY = -(gridHeight / 2 + minY);
        
        float cellSizeX = gridRect.rect.width / gridWidth;
        float cellSizeY = gridRect.rect.height / gridHeight;
        cellSize = Mathf.Min(cellSizeX, cellSizeY); // uniform scaling

        // 3. Define shifted origin
        gridShiftedOrigin = gridRect.position + new Vector3(shiftX * cellSize, shiftY * cellSize, 0); 

        // 4. Draw grid
        DrawGrid(linePrefab, gridShiftedOrigin, minX, maxX, minY, maxY, cellSize);

    }

    public GameObject GenerateObject(GameObject parent, Vector3 pos, GameObject objectPrefab, float angle = 0f){
        GameObject instance = Instantiate(objectPrefab);
        instance.transform.SetParent(parent.transform);
        instance.transform.position = pos * cellSize + gridShiftedOrigin;
        instance.transform.rotation = Quaternion.Euler(0, 0, angle);
        //instance.GetComponent<RectTransform>().sizeDelta = new Vector2(10, 10); // NOTE: recttransform je v diteti...
        instance.transform.localScale = new Vector3(0.5f, 0.5f, 1);
        // TODO maybe scaling based on cellSize
        // instance.transform.localScale = new Vector3(cellSize, cellSize, 1);
        // TODO then scaling based on json
        return instance;
    }

    void DrawGrid(GameObject linePrefab, Vector3 gridShiftedOrigin, float minX, float maxX, float minY, float maxY, float cellSize)
    {
        float minSpacing = 50f; // Don't draw lines if too close
        int skipStepX = Mathf.CeilToInt(minSpacing / cellSize);
        int skipStepY = Mathf.CeilToInt(minSpacing / cellSize);

        for (float x = Mathf.Ceil(minX); x <= maxX; x++)
        {
            // Always draw axis line
            if (x != 0 && ((int)x % skipStepX != 0)) continue;

            float center = x * cellSize + gridShiftedOrigin.x;
            Quaternion rotation = Quaternion.Euler(0, 0, 90);
            float thickness = x == 0 ? 8 : 4;
            Vector2 size = new Vector2(gridRect.sizeDelta.y, thickness);
            DrawLine(linePrefab, new Vector3(center, gridRect.position.y, 0), rotation, size, Color.gray);
        }

        for (float y = Mathf.Ceil(minY); y <= maxY; y++)
        {
            if (y != 0 && ((int)y % skipStepY != 0)) continue;

            float center = y * cellSize + gridShiftedOrigin.y;
            Quaternion rotation = Quaternion.Euler(0, 0, 0);
            float thickness = y == 0 ? 8 : 4;
            Vector2 size = new Vector2(gridRect.sizeDelta.x, thickness);
            DrawLine(linePrefab, new Vector3(gridRect.position.x, center, 0), rotation, size, Color.gray);
        }

    }

    void DrawLine(GameObject linePrefab, Vector3 pos, Quaternion rotation, Vector2 size, Color color)
    {
        GameObject line = Instantiate(linePrefab, gridRect);
        line.transform.position = pos;
        RectTransform rt = line.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        line.transform.rotation = rotation;
        // TODO set color
    }

    (Vector3 min, Vector3 max) ComputeMinMax(List<Vector3> positions)
    {
        if (positions == null || positions.Count == 0)
            return (Vector3.zero, Vector3.zero);

        Vector3 min = positions[0];
        Vector3 max = positions[0];

        foreach (var pos in positions)
        {
            min = Vector3.Min(min, pos);
            max = Vector3.Max(max, pos);
        }

        return (min, max);
    }

    public float getCellSize(){
        return cellSize;
    }
}
