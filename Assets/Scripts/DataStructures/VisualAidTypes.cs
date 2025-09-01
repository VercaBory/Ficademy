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
    public string imageName; // i.e. image.png (NOTE: path is relative to the pathToSources in the course data)
    public string description; // optional notes
    public int height = -1; // optional, in pixels, -1 means size of the original image


    // TODO eventually add more properties, like size, position, etc.
}

[System.Serializable]
public class ExternalLink
{
    public string url;
    public string label; // display name
}

