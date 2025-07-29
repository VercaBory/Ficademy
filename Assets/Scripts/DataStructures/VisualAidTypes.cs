using System.Collections.Generic;


[System.Serializable]
public class TableData
{
    public TableType tableType;
    public List<string> header;
    public List<List<string>> data;
    public List<int> highlightedCells; // [row, col] of the cell to highlight, counting from 0 // TODO does the header count?
    public int augmentedColumnsCount; // only for augmented_matrix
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
    public string imagePath; // path to the image file
    public string description; // optional notes


    // TODO eventually add more properties, like size, position, etc.
}

[System.Serializable]
public class ExternalLink
{
    public string url;
    public string label; // display name
}

