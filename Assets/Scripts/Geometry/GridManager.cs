using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public RectTransform gridRect;

    // Grid size
    private float cellSize = 1.0f;
    private GridBounds gridBounds = new GridBounds(-5f, 5f, -5f, 5f);
    private Vector3 gridShiftedOrigin;
    public float cellSize = 1.0f;
    public float minX = -5f;
    public float maxX = 5f;
    public float minY = -5f;
    public float maxY = 5f;
    public Vector3 gridShiftedOrigin;

    // Basis vectors for the grid (default: orthonormal)
    private Vector2 basisVectorX = Vector2.right;
    private Vector2 basisVectorY = Vector2.up;

    public GameObject linePrefab;

    public void InitializeGrid(RectTransform parent, GridProperties properties, float margin = 0.0f)
    {
        this.gridRect = parent;
        SetupGridSize(properties.gridBounds, margin);
        SetupOrigin();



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
        /*
        TODO
        float minSpacing = 20f; // Don't draw lines if too close
        int skipStepX = Mathf.CeilToInt(minSpacing / cellSize);
        int skipStepY = Mathf.CeilToInt(minSpacing / cellSize);*/

        // Draw lines parallel to basisVectorY (varying x)
        for (float x = Mathf.Floor(gridBounds.minX); x <= gridBounds.maxX; x++)
        {
            //if (x != 0 && ((int)x % skipStepX != 0)) continue;
            Vector3 startWorld = PosToScreen(new Vector2(x, gridBounds.minY));
            Vector3 endWorld = PosToScreen(new Vector2(x, gridBounds.maxY));

            Vector3 startWorld = PosToScreen(new Vector2(x, minY));
            Vector3 endWorld = PosToScreen(new Vector2(x, maxY));
            float thickness = x == 0 ? 8 : 4;
            DrawGridLine(startWorld, endWorld, thickness, Color.black);
        }
        // Draw lines parallel to basisVectorX (varying y)
        for (float y = Mathf.Floor(gridBounds.minY); y <= gridBounds.maxY; y++)
        {
            //if (y != 0 && ((int)y % skipStepY != 0)) continue;
            Vector3 startWorld = PosToScreen(new Vector2(gridBounds.minX, y));
            Vector3 endWorld = PosToScreen(new Vector2(gridBounds.maxX, y));
            if (showAxes && y == 0)
            {
                DrawGridLine(startWorld, endWorld, 8.0f, Color.black);
                // TODO Add label y
            }
            else
            {
                DrawGridLine(startWorld, endWorld, 4.0f, Color.black);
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

    private void SetColor(GameObject gameObject, Color color)
    {
        var figmaImage = gameObject.GetComponentInChildren<UnityFigmaBridge.Runtime.UI.FigmaImage>();
        if (figmaImage != null)
        {
            figmaImage.FillColor = color;
        }
    }
}
