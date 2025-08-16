using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public RectTransform gridRect;

    // Grid size
    private float cellSize = 1.0f;
    private GridBounds gridBounds = new GridBounds(-5f, 5f, -5f, 5f);
    private Vector3 gridShiftedOrigin;

    private bool showGridLines = true;
    private bool showAxes = true;
    private bool showNumbers = true;
    private bool showZeroLabel = false;

    // Basis vectors for the grid (default: orthonormal)
    private Vector2 basisVectorX = Vector2.right;
    private Vector2 basisVectorY = Vector2.up;

    // Prefabs
    public GameObject linePrefab;
    public GameObject gridLabelPrefab;

    // Maximum number of lines to draw
    private const int maxLines = 9;


    public void InitializeGrid(RectTransform parent, GridProperties properties, float margin = 0.0f)
    {
        this.gridRect = parent;
        SetupGridSize(properties.gridBounds, margin);
        SetupOrigin();

        this.showGridLines = properties.showGridLines;
        this.showAxes = properties.showAxes;
        this.showNumbers = properties.showNumbers;
        this.showZeroLabel = properties.showZeroLabel;

        // TODO implement custom basis vectors
        // this.basisVectorX = customBasisX.Value;
        // this.basisVectorY = customBasisY.Value;
    }

    public void SetupGridSize(GridBounds bounds, float margin)
    {
        // Add margin
        bounds.minX -= margin;
        bounds.maxX += margin;
        bounds.minY -= margin;
        bounds.maxY += margin;
        Debug.Log($"Grid bounds set to: {bounds.minX}, {bounds.maxX}, {bounds.minY}, {bounds.maxY}");

        // Compute cell size
        float gridWidth = bounds.maxX - bounds.minX;
        float gridHeight = bounds.maxY - bounds.minY;
        float cellSizeX = gridRect.rect.width / gridWidth;
        float cellSizeY = gridRect.rect.height / gridHeight;
        cellSize = Mathf.Min(cellSizeX, cellSizeY);

        // Recomupte bounds so that they are filling the gridRect
        float diffWidth = (gridRect.rect.width / cellSize) - gridWidth;
        float diffHeight = (gridRect.rect.height / cellSize) - gridHeight;
        this.gridBounds.minX = bounds.minX - diffWidth / 2;
        this.gridBounds.maxX = bounds.maxX + diffWidth / 2;
        this.gridBounds.minY = bounds.minY - diffHeight / 2;
        this.gridBounds.maxY = bounds.maxY + diffHeight / 2;
    }

    private void SetupOrigin()
    {
        float gridWidth = gridBounds.maxX - gridBounds.minX;
        float gridHeight = gridBounds.maxY - gridBounds.minY;
        float shiftX = -(gridWidth / 2 + gridBounds.minX);
        float shiftY = -(gridHeight / 2 + gridBounds.minY);
        gridShiftedOrigin = new Vector3(
            shiftX * cellSize,
            shiftY * cellSize,
            0
        );
    }

    /*
    // NICE TO HAVE implement this:
    public void SetupBasisVectors(Vector2 basisX, Vector2 basisY)
    {
        this.basisVectorX = basisX;
        this.basisVectorY = basisY; // NOTE: no normalizing here, right?

    }*/

    public float GetCellSize()
    {
        return cellSize;
    }

    public Vector3 PosToScreen(Vector3 gridCoords)
    {
        // TODO implement this Vector2 newPos = gridCoords.x * basisVectorX + gridCoords.y * basisVectorY;
        return new Vector3(gridCoords.x, gridCoords.y, 0) * cellSize + gridShiftedOrigin;
    }

    public Vector2 ScreenToPos(Vector3 screenPos)
    {
        Vector2 localPos = (screenPos - gridShiftedOrigin) / cellSize;
        return new Vector2(
            Vector2.Dot(localPos, basisVectorX),
            Vector2.Dot(localPos, basisVectorY)
        );
    }

    public Vector3 VecToScreen(Vector3 gridVec)
    {
        return new Vector3(gridVec.x, gridVec.y, gridVec.z) * cellSize;
    }

    public GridBounds GetBounds()
    {
        return gridBounds;
    }

    // Draws the grid using the current basis vectors
    public void DrawGrid()
    {
        if (showAxes)
        {
            DrawAxisLines("x");
            DrawAxisLines("y");
        }

        if (showGridLines)
        {
            DrawGridLines();
        }

        if (showNumbers)
        {
            DrawGridLabels();
        }
    }

    private void DrawAxisLines(string axis = "x")
    {
        if (axis == "x")
        {
            Vector3 startWorld = PosToScreen(new Vector2(0, gridBounds.minY));
            Vector3 endWorld = PosToScreen(new Vector2(0, gridBounds.maxY));
            DrawGridLine(startWorld, endWorld, 8.0f, Color.black);
        }

        if (axis == "y")
        {
            Vector3 startWorld = PosToScreen(new Vector2(gridBounds.minX, 0));
            Vector3 endWorld = PosToScreen(new Vector2(gridBounds.maxX, 0));
            DrawGridLine(startWorld, endWorld, 8.0f, Color.black);
        }

    }

    private void DrawGridLines()
    {
        // Set step (to not draw too many lines)
        int maxExtent = (int)Mathf.Max(gridBounds.maxX - gridBounds.minX, gridBounds.maxY - gridBounds.minY);
        int step = Mathf.CeilToInt(maxExtent / maxLines);

        // Find the starting points
        int startX = Mathf.FloorToInt(gridBounds.minX / step) * step;
        int startY = Mathf.FloorToInt(gridBounds.minY / step) * step;

        /*int skipStepX = Mathf.Max(1, Mathf.CeilToInt((gridBounds.maxX - gridBounds.minX) / maxLines));
            int skipStepY = Mathf.Max(1, Mathf.CeilToInt((gridBounds.maxY - gridBounds.minY) / maxLines));*/

        // Draw lines parallel to basisVectorY (varying x)
        for (float x = startX; x <= gridBounds.maxX; x += step)
        {
            //if (x != 0 && ((int)x % skipStepX != 0)) continue;

            Vector3 startWorld = PosToScreen(new Vector2(x, gridBounds.minY));
            Vector3 endWorld = PosToScreen(new Vector2(x, gridBounds.maxY));

            if (x != 0 || !showAxes)
            {
                DrawGridLine(startWorld, endWorld, 2.0f, Color.gray);
            }
        }

        // Draw lines parallel to basisVectorX (varying y)
        for (float y = startY; y <= gridBounds.maxY; y += step)
        {
            //if (y != 0 && ((int)y % skipStepY != 0)) continue;
            //if (y != 0 && ((int)y % skipStep != 0)) continue;

            Vector3 startWorld = PosToScreen(new Vector2(gridBounds.minX, y));
            Vector3 endWorld = PosToScreen(new Vector2(gridBounds.maxX, y));

            if (y != 0 || !showAxes)
            {
                DrawGridLine(startWorld, endWorld, 2.0f, Color.gray);
            }
        }
    }

    private void DrawGridLine(Vector3 start, Vector3 end, float thickness, Color color)
    {
        if (linePrefab == null) return;
        GameObject line = Instantiate(linePrefab, gridRect);
        line.GetComponent<RectTransform>().anchoredPosition = (start + end) / 2f;
        line.transform.rotation = Quaternion.Euler(0, 0, Vector3.SignedAngle(Vector3.right, end - start, Vector3.forward));
        RectTransform rt = line.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(Vector3.Distance(start, end), thickness);
        SetColor(line, color);
    }

    private void DrawGridLabels()
    {
        // Add zero label
        if (showZeroLabel)
        {
            GameObject labelObj = Instantiate(gridLabelPrefab, gridRect);
            Vector3 pos = PosToScreen(new Vector2(0, 0));
            float labelWidth = labelObj.GetComponent<RectTransform>().rect.width;
            float labelHeight = labelObj.GetComponent<RectTransform>().rect.height;
            labelObj.transform.localPosition = pos + new Vector3(-labelWidth / 2, -labelHeight, 0);
            labelObj.transform.localScale = Vector3.one;
            labelObj.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "0";
        }

        // Set step (to not draw too many lines)
        int maxExtent = (int)Mathf.Max(gridBounds.maxX - gridBounds.minX, gridBounds.maxY - gridBounds.minY);
        int step = (int)Mathf.Ceil(maxExtent / maxLines);

        // Find the starting points
        int startX = Mathf.FloorToInt(gridBounds.minX / step) * step;
        int startY = Mathf.FloorToInt(gridBounds.minY / step) * step;

        // Draw labels for the x axis
        for (float x = startX; x <= gridBounds.maxX; x += step)
        {
            if (x == 0) continue; // Skip the zero
            GameObject labelObj = Instantiate(gridLabelPrefab, gridRect);
            Vector3 pos = PosToScreen(new Vector2(x, 0));
            float labelHeight = labelObj.GetComponent<RectTransform>().rect.height;
            labelObj.transform.localPosition = pos + new Vector3(0, -labelHeight, 0); // Slightly below the line
            labelObj.transform.localScale = Vector3.one;
            labelObj.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = x.ToString();
        }

        // Draw labels for the y axis
        for (float y = startY; y <= gridBounds.maxY; y += step)
        {
            if (y == 0) continue; // Skip the zero
            GameObject labelObj = Instantiate(gridLabelPrefab, gridRect);
            Vector3 pos = PosToScreen(new Vector2(0, y));
            labelObj.transform.localPosition = pos + new Vector3(-10, 0, 0); // Slightly left from the line
            labelObj.transform.localScale = Vector3.one;
            labelObj.GetComponent<RectTransform>().pivot = new Vector3(1, 0.5f);
            labelObj.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = y.ToString();
        }

    }

    private void SetColor(GameObject gameObject, Color color)
    {
        var figmaImage = gameObject.GetComponentInChildren<UnityFigmaBridge.Runtime.UI.FigmaImage>();
        if (figmaImage != null)
        {
            figmaImage.FillColor = color;
        }
    }
}
