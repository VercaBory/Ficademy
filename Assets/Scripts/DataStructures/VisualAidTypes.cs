using System.Collections.Generic;

[System.Serializable]
public class TableData
{
    public TableType tableType;
    public List<string> header;
    public List<List<string>> data;
    public List<int> highlightedCells;
    public int augmentedColumnsCount;
}

[System.Serializable]
public enum TableType
{
    Table,
    Matrix,
    AugmentedMatrix
}

[System.Serializable]
public class ImageData
{
    public string imageName;
    public string description;
    public int height = -1;
}

[System.Serializable]
public class ExternalLink
{
    public string url;
    public string label;
}

