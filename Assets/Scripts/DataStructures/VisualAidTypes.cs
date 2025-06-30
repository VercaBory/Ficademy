using System.Collections.Generic;


[System.Serializable]
public class TableData
{
    public string table_type; // e.g., "table", "matrix", "augmented_matrix"
    public List<string> header;
    public List<TableRow> rows;
    public List<int> highlight_cell; // [row, col] of the cell to highlight, counting from 0 // TODO does the header count?
    public int augmented_columns_count; // only for augmented_matrix
}

[System.Serializable]
public class TableRow
{
    public List<string> cells; // Use string so you can mark empty cells as ""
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
