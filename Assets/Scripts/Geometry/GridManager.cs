using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public RectTransform gridRect;
    public float cellSize = 1.0f;
    public float minX = -5f;
    public float maxX = 5f;
    public float minY = -5f;
    public float maxY = 5f;
    public Vector3 gridShiftedOrigin;

    // Basis vectors for the grid (default: orthonormal)
    public Vector2 basisVectorX = Vector2.right;
    public Vector2 basisVectorY = Vector2.up;

    public GameObject linePrefab;

    public void InitializeGrid(RectTransform parent, float minX, float maxX, float minY, float maxY, float margin, Vector2? customBasisX = null, Vector2? customBasisY = null)
    {
        this.gridRect = parent;

        // Add margin
        minX -= margin;
        maxX += margin;
        minY -= margin;
        maxY += margin;

        // Compute cell size
        float gridWidth = maxX - minX;
        float gridHeight = maxY - minY;
        float cellSizeX = gridRect.rect.width / gridWidth;
        float cellSizeY = gridRect.rect.height / gridHeight;
        cellSize = Mathf.Min(cellSizeX, cellSizeY);

        // Recomupte minX, maxX, minY, maxY so that they are filling the gridRect
        float diffWidth = (gridRect.rect.width / cellSize) - gridWidth;
        float diffHeight = (gridRect.rect.height / cellSize) - gridHeight;
        this.minX = minX - diffWidth / 2;
        this.maxX = maxX + diffWidth / 2;
        this.minY = minY - diffHeight / 2;
        this.maxY = maxY + diffHeight / 2;

        SetOrigin();

        //if (customBasisX.HasValue) basisVectorX = customBasisX.Value;
        //if (customBasisY.HasValue) basisVectorY = customBasisY.Value;
    }

    /*public void SetGridSize(float minX, float maxX, float minY, float maxY)
    {
        this.minX = minX;
        this.maxX = maxX;
        this.minY = minY;
        this.maxY = maxY;
        UpdateCellSize();
        UpdateOrigin();
    }*/

    /*
    // NICE TO HAVE implement this:
    public void SetBasisVectors(Vector2 basisX, Vector2 basisY)
    {
        this.basisVectorX = basisX;
        this.basisVectorY = basisY; // NOTE: no normalizing here, right?
    }*/

    public float GetCellSize()
    {
        return cellSize;
    }
    private void SetOrigin()
    {
        float gridWidth = maxX - minX;
        float gridHeight = maxY - minY;
        float shiftX = -(gridWidth / 2 + minX);
        float shiftY = -(gridHeight / 2 + minY);
        gridShiftedOrigin = new Vector3(
            shiftX * cellSize,
            shiftY * cellSize,
            0
        );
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

    public Vector4 GetBounds()
    {
        return new Vector4(minX, maxX, minY, maxY);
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
        for (float x = Mathf.Floor(minX); x <= maxX; x++)
        {
            //if (x != 0 && ((int)x % skipStepX != 0)) continue;
            Vector3 startWorld = PosToScreen(new Vector2(x, minY));
            Vector3 endWorld = PosToScreen(new Vector2(x, maxY));
            float thickness = x == 0 ? 8 : 4;
            DrawGridLine(startWorld, endWorld, thickness, Color.black);
        }
        // Draw lines parallel to basisVectorX (varying y)
        for (float y = Mathf.Floor(minY); y <= maxY; y++)
        {
            //if (y != 0 && ((int)y % skipStepY != 0)) continue;
            Vector3 startWorld = PosToScreen(new Vector2(minX, y));
            Vector3 endWorld = PosToScreen(new Vector2(maxX, y));
            float thickness = y == 0 ? 8 : 4;
            DrawGridLine(startWorld, endWorld, thickness, Color.black);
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
