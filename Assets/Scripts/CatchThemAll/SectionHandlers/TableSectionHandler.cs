using UnityEngine;

public static class TableSectionHandler
{
    public static void Handle(Step step, CatchThemAllManager manager)
    {
        Debug.Log("[Table Section] Step ID: " + step.id);

        if (step.tableData == null)
        {
            Debug.LogWarning("No table data provided.");
            manager.ProceedToNextStep();
            return;
        }

        // Log table for now
        string headerRow = string.Join(" | ", step.tableData.headers);
        Debug.Log(headerRow);

        foreach (var row in step.tableData.rows)
        {
            string rowStr = string.Join(" | ", row);
            Debug.Log(rowStr);
        }

        // In future: create UI table and hook up interaction (e.g., highlight missing cells)
    }
}
