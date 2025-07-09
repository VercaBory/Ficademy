using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridCellsManagerDelete : MonoBehaviour
{
    public GameObject gridCellPrefab;
    public RectTransform gridParent;

    public int gridSize = 5;
    public float cellSize = 50f;
    public Color defaultColor = Color.white;
    public Color selectedColor = Color.green;

    private GridCell[,] gridCells;

    void Start()
    {
        GenerateCellGrid();
    }

    void GenerateCellGrid()
    {
        gridCells = new GridCell[gridSize * 2 + 1, gridSize * 2 + 1];

        for (int x = -gridSize; x <= gridSize; x++)
        {
            for (int y = -gridSize; y <= gridSize; y++)
            {
                GameObject cellGO = Instantiate(gridCellPrefab, gridParent);
                RectTransform rect = cellGO.GetComponent<RectTransform>();
                rect.anchoredPosition = new Vector2(x * cellSize, y * cellSize);
                rect.sizeDelta = new Vector2(cellSize, cellSize);

                GridCell cell = cellGO.GetComponent<GridCell>();
                cell.coordinates = new Vector2Int(x, y);
                cell.OnClicked.AddListener(HandleCellClicked);

                gridCells[x + gridSize, y + gridSize] = cell;
            }
        }
    }

    void HandleCellClicked(Vector2Int coords)
    {
        Debug.Log($"Cell clicked at: {coords}");

        // Optional: Reset all cell colors
        foreach (var cell in gridCells)
            cell.ResetHighlight(defaultColor);

        // Highlight selected cell
        gridCells[coords.x + gridSize, coords.y + gridSize].Highlight(selectedColor);
    }
}