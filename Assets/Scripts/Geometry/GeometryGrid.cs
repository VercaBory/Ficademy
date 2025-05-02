using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeometryGrid : MonoBehaviour
{
    private float cellSize;
    private Vector3 gridShiftedOrigin;
    private RectTransform gridRect;

    public void GenerateGrid(Vector3 userPos, List<Vector3> objectsPos, RectTransform gridRectangle, GameObject linePrefab)
    {
        // 1. Determine grid bounds
        float margin = 2f; // TODO
        float defaultMin = -5f, defaultMax = 5f; // TODO rozdelit pro x a y

        var (minCorner, maxCorner) = ComputeMinMax(objectsPos);

        float minX = Mathf.Min(defaultMin, userPos.x, minCorner.x) - margin;
        float maxX = Mathf.Max(defaultMax, userPos.x, maxCorner.x) + margin;

        float minY = Mathf.Min(defaultMin, userPos.y, minCorner.y) - margin;
        float maxY = Mathf.Max(defaultMax, userPos.y, maxCorner.y) + margin;

        // 2. Compute cell size
        float gridWidth = maxX - minX; // number of cells in x direction
        float gridHeight = maxY - minY; // number of cells in y direction

        float shiftX = -(gridWidth / 2 + minX);
        float shiftY = -(gridHeight / 2 + minY);
        
        gridRect = gridRectangle;

        float cellSizeX = gridRect.rect.width / gridWidth;
        float cellSizeY = gridRect.rect.height / gridHeight;
        cellSize = Mathf.Min(cellSizeX, cellSizeY); // uniform scaling

        // 3. Define shifted origin
        gridShiftedOrigin = gridRect.position + new Vector3(shiftX * cellSize, shiftY * cellSize, 0); 

        // 4. Draw grid
        DrawGrid(linePrefab, gridShiftedOrigin, minX, maxX, minY, maxY, cellSize);

    }

    public GameObject GenerateUserInstance(GameObject parent, Vector3 userPos, GameObject userIconPrefab, float angle = 0f){
        GameObject userInstance = Object.Instantiate(userIconPrefab);
        userInstance.transform.SetParent(parent.transform);
        userInstance.transform.position = userPos * cellSize + gridShiftedOrigin;
        //TODO userInstance.transform.rotation = Quaternion.Euler(0, 0, gameData.geometry.airplane.rotation);
        //userInstance.GetComponent<RectTransform>().sizeDelta = new Vector2(10, 10); // NOTE: recttransform je v diteti...
        userInstance.transform.localScale = new Vector3(0.5f, 0.5f, 1);
        // TODO maybe scaling based on cellSize
        // userInstance.transform.localScale = new Vector3(cellSize, cellSize, 1);
        // TODO then scaling based on json
        return userInstance;
    }

    public List<GameObject> GenerateAllObjects(GameObject parent, List<Vector3> objectsPos, GameObject objectIconPrefab, float angle = 0f){ 
        List<GameObject> objectInstances = new List<GameObject>{};
        foreach(var pos in objectsPos){
            GameObject runwayInstance = Instantiate(objectIconPrefab);
            runwayInstance.transform.SetParent(parent.transform);
            runwayInstance.transform.position = pos * cellSize + gridShiftedOrigin; // world coords
            runwayInstance.transform.rotation = Quaternion.Euler(0, 0, angle);
            runwayInstance.transform.localScale = new Vector3(0.5f, 0.5f, 1);
        }
        return objectInstances;

        // TODO float angle --> List<float> angles
    }


    void DrawGrid(GameObject linePrefab, Vector3 gridShiftedOrigin, float minX, float maxX, float minY, float maxY, float cellSize)
    {
        for (float x = Mathf.Ceil(minX); x <= maxX; x++)
        {
            float center = x * cellSize + gridShiftedOrigin.x;
            Quaternion rotation = Quaternion.Euler(0, 0, 90);
            float thickness = x == 0 ? 8 : 4;
            Vector2 size = new Vector2(gridRect.sizeDelta.y, thickness); // NOTE: the prefab has dimension 900x1
            DrawLine(linePrefab, new Vector3(center, gridRect.position.y, 0), rotation, size, Color.gray);
        }

        for (float y = Mathf.Ceil(minY); y <= maxY; y++)
        {
            float center = y * cellSize + gridShiftedOrigin.y;
            var rotation = Quaternion.Euler(0, 0, 0);
            var thickness = y == 0 ? 8 : 4;
            Vector2 size = new Vector2(gridRect.sizeDelta.x, thickness);
            DrawLine(linePrefab, new Vector3(gridRect.position.x, center, 0), rotation, size, Color.gray);
        }

        // TODO if the number of cells is bigger than 15, we should draw only every 3rd line, if bigger than 30, every 5th line and so on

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
