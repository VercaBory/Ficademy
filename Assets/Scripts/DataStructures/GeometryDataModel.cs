using System;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class GeometrySceneData
{
    // If false: add new objects to previous scene; if true: create new scene from scratch
    // TODO: potential issue with multiple choice options creating mixed results
    public bool isNewScene = true;
    public GridProperties properties = new GridProperties();
    public Dictionary<ObjectAction, List<GeometryObject>> geometryObjects;
}


[System.Serializable]
public class GridProperties
{
    public bool showGridLines = true;
    public bool showAxes = true;
    public bool showNumbers = true;
    public bool showZeroLabel = false;
    public List<List<float>> basisVectors = new List<List<float>>()
    {
        new List<float>() { 1f, 0f }, // Default basis vector X
        new List<float>() { 0f, 1f }  // Default basis vector Y
    }; // TODO: implement custom basis vectors
    public int gridHeight = 550;
    public GridBounds gridBounds = new GridBounds(-10.0f, 10.0f, -5.0f, 5.0f);
}

[System.Serializable]
public struct GridBounds
{
    public float minX;
    public float maxX;
    public float minY;
    public float maxY;

    public GridBounds(float minX, float maxX, float minY, float maxY)
    {
        this.minX = minX;
        this.maxX = maxX;
        this.minY = minY;
        this.maxY = maxY;
    }
}

public enum ObjectAction
{
    Add,
    Remove
    // TODO: implement Show and Hide actions
}

[System.Serializable]
public class GeometryObject
{
    public string id;
    public GeometryObjectType objectType;

    // Shape-specific data
    public PointData pointData;
    public VectorData vectorData;
    public CircleData circleData;
    public PolygonData polygonData;
    public FunctionData functionData;
    public LineData lineData;
    public IconData iconData;
    public ImageData imageData;

    // TODO: implement behavior flags (isPlayer, isCollectible, isObstacle, isMovable)
    public bool isPlayer = false;
    public bool isCollectible = false;
    public bool isObstacle = false;
    public bool isMovable = false;
}

public enum GeometryObjectType
{
    Point,
    Line,
    Circle,
    Triangle, // TODO: implement triangle rendering
    Square, // TODO: implement square rendering
    Polygon, // TODO: implement polygon rendering
    Vector,
    Function,
    Icon,
    Image
}

[System.Serializable]
public class PointData
{
    public List<float> position;
    public string label = "";
    public Color color = AppColors.Blue;
}


[System.Serializable]
public class LineData
{
    public List<float> pointA;
    public List<float> pointB;
    public bool dashed = false;
    public Color color = AppColors.Blue;
    public int thickness = 4;
    public string label = ""; // Optional label, like "l", etc.
}

[System.Serializable]
public class CircleData
{
    public List<float> center;
    public float radius = 1f;
    public bool filled = false;
    public Color color = AppColors.Green;
    public string label = ""; // Optional label, like "c", etc.
}

[System.Serializable]
public class PolygonData
{
    public List<List<float>> vertices; // List of vertices, e.g., [[1, 2], [3, 4], [5, 6]]
    public bool filled = false;
}

[System.Serializable]
public class VectorData
{
    public List<float> start;
    public List<float> end;
    public bool normalize = false;
    public string label = ""; // TODO: implement vector label rendering
    public bool showArrowhead = true;
    public Color color = AppColors.Blue;
    public int thickness = 4;
}

[System.Serializable]
public class IconData
{
    public string iconName; // e.g. "rocket", "star", "meteor"
    public Tag tag;
    public List<float> position;
    public float rotation = 0f;
    public Vector3 scale = new Vector3(0.5f, 0.5f, 1);
}

[System.Serializable]
public enum Tag
{
    Airplane,
    Runway,
    Rocket,
    Star,
    Meteor
}

[System.Serializable]
public class FunctionData
{
    public string expression; // e.g. "x^2 + 3x + 2"
    public FunctionUsage usage = FunctionUsage.Plot2D;
    public float domainStart = -10f;
    public float domainEnd = 10f;
    public int steps = 50;
    public string label = "";
    public bool isLeftToRight = true;
    public Color color = new Color32(0x21, 0x9E, 0xBC, 0xFF);
    public ErrorType playerErrorType = ErrorType.NoError;
    public ErrorType objectsErrorType = ErrorType.NoError;
}

[System.Serializable]
public enum FunctionUsage
{
    Plot2D,
    UseAsTrajectory
}


[System.Serializable]
public enum ErrorType
{
    NoError, // No error, just show the function
    Vertical, // show error in vertical direction
    Horizontal, // show error in horizontal direction
    Total // show the shortest distance to the curve
}