using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityFigmaBridge.Runtime.UI;

public class TableManager : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject tableRowPrefab;
    public GameObject tableCellPrefab;
    public GameObject matrixDelimiterPrefab;
    public GameObject tablePanelPrefab;

    [Header("Settings")]
    private Color highlightColor = AppColors.Yellow;

    // Private variables
    private GameObject tablePanel;

    public void Setup(TableData table, Transform parent)
    {
        if (table == null)
        {
            Debug.LogWarning("TableData is null. Aborting table setup.");
            return;
        }

        tablePanel = Instantiate(tablePanelPrefab, parent);

        // Clear old table
        foreach (Transform child in tablePanel.transform)
        {
            Destroy(child.gameObject);
        }

        // Create header row
        if (table.header != null && table.header.Count > 0) // TODO: matrix types should not have headers, right?
        {
            GameObject headerRow = Instantiate(tableRowPrefab, tablePanel.transform);
            foreach (var column in table.header)
            {
                GameObject cell = Instantiate(tableCellPrefab, headerRow.transform);
                cell.GetComponentInChildren<TMP_Text>().text = column;
            }
        }

        // Create table
        for (int i = 0; i < table.data.Count; i++)
        {
            List<string> row = table.data[i];
            GameObject rowGO = Instantiate(tableRowPrefab, tablePanel.transform);

            for (int j = 0; j < row.Count; j++)
            {
                string cellText = row[j];

                // Opening bracket
                if (j == 0 && IsMatrixType(table.tableType))
                {
                    Instantiate(matrixDelimiterPrefab, rowGO.transform);
                }

                // Cell
                GameObject cellGO = Instantiate(tableCellPrefab, rowGO.transform);
                cellGO.GetComponentInChildren<TMP_Text>().text = cellText;

                Debug.Log("highlightedCells: " + (table.highlightedCells != null ? string.Join(", ", table.highlightedCells) : "null"));

                // Highlight
                /*if (table.highlightedCells != null && table.highlightedCells.Count == 2 &&
                    table.highlightedCells[0] == i && table.highlightedCells[1] == j)*/
                if (table.highlightedCells != null && table.highlightedCells.Count > 0 &&
                    table.highlightedCells.Contains(i * row.Count + j))
                {
                    FigmaImage figma = cellGO.GetComponentInChildren<FigmaImage>();
                    if (figma != null)
                    {
                        figma.FillColor = highlightColor;
                        // TODO maybe make sure the highlight does not hide the text
                    }
                }

                // Remove stroke for matrix types
                if (IsMatrixType(table.tableType))
                {
                    FigmaImage figma = cellGO.GetComponentInChildren<FigmaImage>();
                    if (figma != null)
                        figma.StrokeWidth = 0;
                }

                // Augmented matrix separator
                if (table.tableType == TableType.AugmentedMatrix &&
                    j == row.Count - 1 - table.augmentedColumnsCount)
                {
                    Instantiate(matrixDelimiterPrefab, rowGO.transform);
                }

                // Closing bracket
                if (j == row.Count - 1 && IsMatrixType(table.tableType))
                {
                    Instantiate(matrixDelimiterPrefab, rowGO.transform);
                }
            }
        }
    }

    private bool IsMatrixType(TableType tableType)
    {
        return tableType == TableType.Matrix || tableType == TableType.AugmentedMatrix;
    }
}
