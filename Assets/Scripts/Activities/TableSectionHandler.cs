using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityFigmaBridge.Runtime.UI;


// TODO
// Refactor this so that it is reusable in math guide and other games
// Implement the table so that it saves the data until specified otherwise
public static class TableSectionHandler
{
    public static void Handle(CatchThemAllData.Step step, CatchThemAllManager manager)
    {
        Debug.Log("[Table Section] Step ID: " + step.id);

        Transform teacherMessage = manager.TableSection.transform.Find("TeacherMessage");
        teacherMessage.GetComponentInChildren<TMP_Text>().text = step.message;

        // Create table 
        //TODO if (step.hasTableData == true)
        {
            CreateTable(step, manager);
        }

        // Handle interaction
        if (step.interaction == Interaction.Continue)
        {
            manager.continueButton.SetActive(true);
            manager.optionsPanel.SetActive(false);
        }
        else if (step.interaction == Interaction.MultipleChoice)
        {

            manager.continueButton.SetActive(false);
            manager.optionsPanel.SetActive(true);

            // Clear previous options
            foreach (Transform child in manager.optionsPanel.transform)
                Object.Destroy(child.gameObject);

            // Add options
            /*TODO
            foreach (var option in step.options)
            {
                GameObject optionGO = Object.Instantiate(manager.optionButtonPrefab, manager.optionsPanel.transform);
                TMP_Text text = optionGO.GetComponentInChildren<TMP_Text>();
                text.text = option.text;

                Button button = optionGO.GetComponent<Button>();
                button.onClick.AddListener(() => HandleOptionSelected(option, manager));
            }*/
        }
    }

    static void CreateTable(CatchThemAllData.Step step, CatchThemAllManager manager)
    {
        Debug.Log("Creating table...");
        Transform tablePanel = manager.TableSection.transform.Find("TablePanel");
        if (tablePanel == null)
        {
            Debug.LogWarning("TablePanel not found in TableSection.");
            return;
        }

        /*if (step.tableData?.data == null)
        {
            Debug.LogWarning("No data in table.");
            return;
        }*/

        // Clear previous table
        foreach (Transform child in tablePanel.transform)
            Object.Destroy(child.gameObject);

        // Add header row
        GameObject headerRow = Object.Instantiate(manager.tableRowPrefab, tablePanel.transform);
        foreach (var columnName in step.tableData.header)
        {
            GameObject cellGO = Object.Instantiate(manager.tableCellPrefab, headerRow.transform);
            cellGO.GetComponentInChildren<TMP_Text>().text = columnName;
        }

        // Add data rows
        for (int i = 0; i < step.tableData.rows.Count; i++) //foreach (var row in step.tableData.rows)
        {
            TableRow row = step.tableData.rows[i];
            //Debug.Log("Row ");
            GameObject rowGO = Object.Instantiate(manager.tableRowPrefab, tablePanel.transform);

            for (int j = 0; j < row.cells.Count; j++) //foreach (var cell in row.cells)
            {
                string cell = row.cells[j];

                // Add openning bracket
                if (j == 0 && (step.tableData.table_type == "matrix" || step.tableData.table_type == "augmented_matrix"))
                {
                    Object.Instantiate(manager.matrixDelimiterPrefab, rowGO.transform);
                }

                // Add cell
                GameObject cellGO = Object.Instantiate(manager.tableCellPrefab, rowGO.transform);
                cellGO.GetComponentInChildren<TMP_Text>().text = cell;

                // Highlight specified cell
                // TODO This would be ideal if it didn't need the data to be in the json 
                if (step.tableData.highlight_cell.Count == 2 && step.tableData.highlight_cell[0] == i && step.tableData.highlight_cell[1] == j)
                {
                    Debug.Log("Highlighting cell...");
                    FigmaImage figmaImage = cellGO.GetComponentInChildren<FigmaImage>();

                    if (figmaImage != null)
                    {
                        figmaImage.FillColor = manager.tableHighlightColor;
                    }
                }

                // Remove stroke
                if (step.tableData.table_type == "matrix" || step.tableData.table_type == "augmented_matrix")
                {
                    FigmaImage figmaImage = cellGO.GetComponentInChildren<FigmaImage>();
                    if (figmaImage != null)
                    {
                        figmaImage.StrokeWidth = 0;
                    }
                }

                // Add matrix delimiter for augmented matrix
                if (step.tableData.table_type == "augmented_matrix" && j == step.tableData.rows[0].cells.Count - 1 - step.tableData.augmented_columns_count)
                {
                    Object.Instantiate(manager.matrixDelimiterPrefab, rowGO.transform);
                }

                // Add closing bracket
                if (j == row.cells.Count - 1 && (step.tableData.table_type == "matrix" || step.tableData.table_type == "augmented_matrix"))
                {
                    Object.Instantiate(manager.matrixDelimiterPrefab, rowGO.transform);
                }
            }
        }

        // TODO Highlight specific cell
        /*if (step.tableData.highlight_cell.Count == 2)
        {
            Debug.Log("Highlighting cell...");
            int row = step.tableData.highlight_cell[0]; // TODO maybe +1 in case it has header
            int col = step.tableData.highlight_cell[1];

            if (row < tablePanel.childCount && col < tablePanel.GetChild(row).childCount)
            {
                GameObject cell = tablePanel.GetChild(row).GetChild(col).gameObject;
                //Debug.Log("Value of cell: " + cell.GetComponent<TMP_Text>().text);
                //cell.GetComponent<TMP_Text>().text = "tady";
                //Debug.Log("Value of cell: " + cell.GetComponent<TMP_Text>().text);
                FigmaImage figmaImage = cell.GetComponentInChildren<FigmaImage>();

                if (figmaImage != null)
                {
                    figmaImage.FillColor = manager.tableHighlightColor;
                    //figmaImage.FillColor = Color.red;
                }
                else
                {
                    Debug.LogWarning("FigmaImage component not found in highlighted cell.");
                }

            }
        }*/
    }

    public static void HandleOptionSelected(Answer option, CatchThemAllManager manager)
    {
        Button clickedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Button>();
        Transform teacherMessage = manager.TableSection.transform.Find("TeacherMessage");
        teacherMessage.GetComponentInChildren<TMP_Text>().text = option.feedback;
        Debug.Log("Option selected: " + option.text);
        Debug.Log("Feedback: " + option.feedback);


        if (option.isCorrect)
        {
            clickedButton.GetComponent<Image>().color = Color.green;
            foreach (Transform btn in manager.optionsPanel.transform)
            {
                btn.GetComponent<Button>().interactable = false;
            }
            manager.continueButton.SetActive(true);
        }
        else
        {
            clickedButton.GetComponent<Image>().color = Color.red;
            clickedButton.interactable = false;
        }
    }


}
