using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityFigmaBridge.Runtime.UI;

// TODO tohle smazat, jakmile zprovoznim jeho nahradu

public class GeometryGrid : MonoBehaviour
{
    public RectTransform gridRect;
    public GameObject linePrefab;
    public GameObject pointPrefab;
    private Vector3 gridShiftedOrigin;

    [Header("Dimensions")]
    public float defaultMinX = -5f;
    public float defaultMinY = -5f;
    public float defaultMaxX = 5f;
    public float defaultMaxY = 5f;

    private float minX;
    private float maxX;

    private float minY;
    private float maxY;
    public float margin = 2f;
    private float cellSize; // TODO maybe make this public later when the graph interaction is implemented


    /*public void Start(){
        GenerateGrid();
    }*/

    public void GenerateGrid() // TODO make one with GridSize
    {
        // 0. Clear
        // TODO

        // 1. Determine grid bounds
        minX = defaultMinX - margin;
        maxX = defaultMaxX + margin;

        minY = defaultMinY - margin;
        maxY = defaultMaxY + margin;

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
        DrawGrid(gridShiftedOrigin, minX, maxX, minY, maxY, cellSize);

    }

    public void GenerateGrid(List<Vector3> objectsPos)
    {
        // 0. Clear
        // TODO

        // 1. Determine grid bounds
        var (minCorner, maxCorner) = ComputeMinMax(objectsPos);

        minX = Mathf.Min(defaultMinX, minCorner.x) - margin;
        maxX = Mathf.Max(defaultMaxX, maxCorner.x) + margin;

        minY = Mathf.Min(defaultMinY, minCorner.y) - margin;
        maxY = Mathf.Max(defaultMaxY, maxCorner.y) + margin;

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
        DrawGrid(gridShiftedOrigin, minX, maxX, minY, maxY, cellSize);

    }

    public GameObject GenerateObject(GameObject parent, Vector3 pos, GameObject objectPrefab, float angle = 0f)
    {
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

    public GameObject Point(GameObject parent, Vector3 pos, Color color = default(Color))
    {
        GameObject point = Instantiate(pointPrefab);
        point.transform.SetParent(parent.transform);
        point.transform.position = pos * cellSize + gridShiftedOrigin;
        point.transform.localScale = new Vector3(0.5f, 0.5f, 1);
        setColor(point, color);
        return point;
    }

    public GameObject Line(GameObject parent, Vector3 beg, Vector3 end, Color color = default(Color), float thickness = 4f)
    {
        GameObject line = Instantiate(linePrefab);
        line.transform.SetParent(parent.transform);
        line.transform.position = (beg + end) / 2 * cellSize + gridShiftedOrigin;
        line.transform.rotation = Quaternion.Euler(0, 0, Vector3.SignedAngle(Vector3.right, end - beg, Vector3.forward));
        RectTransform rt = line.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(Vector3.Distance(beg, end) * cellSize, thickness); // TODO make this a parameter
        setColor(line, color);
        return line;
    }

    void setColor(GameObject gameObject, Color color)
    {
        // Access the child object with the FigmaImage component
        FigmaImage figmaImage = gameObject.GetComponentInChildren<FigmaImage>();
        if (figmaImage != null)
        {
            figmaImage.FillColor = color;
        }
    }

    public GameObject GenerateCurve(GameObject parent, string curveDef, Color color = default(Color))
    {
        GameObject curve = new GameObject("Curve");
        curve.transform.SetParent(parent.transform);
        curve.transform.localPosition = new Vector3(0, 0, 0);

        float step = 0.1f;
        float minX = defaultMinX - margin;
        float maxX = defaultMaxX + margin;

        Vector3? lastPoint = null;

        for (float x = minX; x <= maxX; x += step)
        {
            float y = SimpleFunctionParser.Evaluate(curveDef, x);
            Vector3 currentPoint = new Vector3(x, y, 1);

            if (lastPoint.HasValue)
            {
                //GameObject seg = Line(curve, lastPoint.Value, currentPoint, color);
                Line(curve, lastPoint.Value, currentPoint, color);
                // TODO try with point instead of line
                //GameObject seg = Point(curve, lastPoint.Value, color);
            }

            lastPoint = currentPoint;
        }

        return curve;
    }

    public GameObject GenerateTotalError(GameObject parent, string curveDef, Vector2 starPos, Color color = default(Color), float thickness = 8f)
    {
        GameObject line;
        var point = SimpleFunctionParser.FindClosestPointOnCurve(curveDef, starPos, 5f);
        line = Line(parent, point, starPos, color, thickness);
        return line;
    }

    public GameObject GenerateVerticalError(GameObject parent, string curveDef, Vector2 starPos, Color color = default(Color), float thickness = 8f)
    {
        GameObject line;
        var point = new Vector3(starPos.x, SimpleFunctionParser.Evaluate(curveDef, starPos.x), 1);
        line = Line(parent, point, starPos, color, thickness);
        return line;
    }

    void GridLine(Vector3 pos, Quaternion rotation, Vector2 size, Color color)
    {
        GameObject line = Instantiate(linePrefab, gridRect);
        line.transform.position = pos;
        RectTransform rt = line.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        line.transform.rotation = rotation;
        setColor(line, color);
    }



    void DrawGrid(Vector3 gridShiftedOrigin, float minX, float maxX, float minY, float maxY, float cellSize)
    {
        float minSpacing = 20f; // Don't draw lines if too close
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
            GridLine(new Vector3(center, gridRect.position.y, 0), rotation, size, Color.black);
        }

        for (float y = Mathf.Ceil(minY); y <= maxY; y++)
        {
            if (y != 0 && ((int)y % skipStepY != 0)) continue;

            float center = y * cellSize + gridShiftedOrigin.y;
            Quaternion rotation = Quaternion.Euler(0, 0, 0);
            float thickness = y == 0 ? 8 : 4;
            Vector2 size = new Vector2(gridRect.sizeDelta.x, thickness);
            GridLine(new Vector3(gridRect.position.x, center, 0), rotation, size, Color.black);
        }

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

    public float getCellSize()
    {
        return cellSize;
    }

    public Vector3 getGridShiftedOrigin()
    {
        return gridShiftedOrigin;
    }

    public Vector3 placeInGrid(Vector3 pos)
    {
        return pos * cellSize + gridShiftedOrigin;
    }

    public Vector4 GetBounds()
    {
        return new Vector4(minX, maxX, minY, maxY);
    }
}
