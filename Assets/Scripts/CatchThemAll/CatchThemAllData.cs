using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CatchThemAllData
{
    public List<Step> steps;
}

[Serializable]
public class Step
{
    public string id;
    public string section; // e.g., "dialog", "grid", "table", "matrix"
    public string speaker;
    public string text;
    public string interaction; // "continue", "select"

    // Optional fields
    public List<SelectOption> options; // only for interaction "select"
    public bool hasGridData; // only for sectiong grid
    public GridData gridData; // only for some instnces of section "grid"
    public TableData tableData; // only for section "table"
}

[Serializable]
public class SelectOption
{
    public string type; // e.g. plain_text, show_curve, curve_and_error
    public string text;
    public bool correct;
    public string feedback;
    public string curve_def; // only for show_curve and curve_and_error
    public string error; // only for curve_and_error
}

[Serializable]
public class GridData
{
    public List<Star> stars;
    public List<float> rocket;
}

[Serializable]
public class Star
{
    public List<float> position;
}

[Serializable]
public class TableData // TODO
{
    public List<string> headers;
    public List<List<string>> rows; // Use string so you can mark empty cells as ""
}
