using System;
using System.Collections.Generic;
using UnityEngine;

public class CatchThemAllData
{
    [System.Serializable]
    public class StepsWrapper
    {
        public List<Step> steps;
    }

    [System.Serializable]
    public class Step
    {
        public string id;
        public string section; // e.g., "dialog", "grid", "table", "matrix"
        public string speaker;
        public string text;
        public string interaction; // "continue", "multiple_choice", "launch" // TODO use AcivityTypes

        // Optional fields
        public List<SelectOption> options; // only for interaction "select"
        public bool hasGridData; // only for sectiong grid
        public bool hasTableData; // only for section table // TODO might not be necessary
        public GridData gridData; // only for some instnces of section of type "grid"
        public TableData tableData; // only for section of type "table"
        public string curve_def; // only for section of type "grid" and interaction "launch"
    }

    [System.Serializable]
    public class SelectOption
    {
        public int id;
        public string type; // e.g. plain_text, show_curve, curve_and_error
        public string text;
        public string error_type;
        public bool correct;
        public string feedback;
        public string curve_def; // only for show_curve and curve_and_error
        public string error; // only for curve_and_error

        // NOTE: show_curve means that the curve is shown right away while showing the option buttons
        // curve_and_error means that the curve is shown only after the user selects an option
    }

    [System.Serializable]
    public class GridData
    {
        public List<Star> stars;
        public List<float> rocket;
    }

    [System.Serializable]
    public class Star
    {
        public List<float> position;
    }

}