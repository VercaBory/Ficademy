using System;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class GeometrySceneData
{
    public bool isNewScene = true; // If false, it means we are using the previous scene and just adding new objects to it / removing some objects
                                   // If true, it means we are creating a new scene from scratch according to the properties and actions below
                                   // TODO potential proble: if this is part of multiple choice and some options are supposed to create a new scene and some not
                                   // it is gonna place the new scene on top of the previous one, which is not what we want
    public GridProperties properties = new GridProperties(); // only for new scenes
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
        new List<float>() { 1f, 0f }, // Default basis vector X (1, 0)
        new List<float>() { 0f, 1f }  // Default basis vector Y (0, 1)
    }; // TODO implement this
    public int gridHeight = 550;
    public GridBounds gridBounds = new GridBounds(-10.0f, 10.0f, -5.0f, 5.0f); // (minX, maxX, minY, maxY)

    // TODO 3D version ?
    // public int dimensions = 2; // 2D or 3D 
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
    // TODO Show and Hide
}

[System.Serializable]
public class GeometryObject
{
    public string id;
    public GeometryObjectType objectType;

    // TODO public string color = "white";

    // Shape-specific data (nullable / optional)
    public PointData pointData;
    public VectorData vectorData;
    public CircleData circleData;
    public PolygonData polygonData;
    public FunctionData functionData;
    public LineData lineData;
    public IconData iconData; // Use for icons like "rocket", "star", etc.
    public ImageData imageData;


    // Optional behavior flags // TODO implement these
    public bool isPlayer = false;
    public bool isCollectible = false;
    public bool isObstacle = false;
    public bool isMovable = false;
}

public enum GeometryObjectType
{
    Point, // Use with PointData
    Line,   // Use with LineData
    Circle, // Use with CircleData
    Triangle, // Use with PolygonData (3 vertices) // TODO implement this
    Square, // Use with PolygonData (4 vertices) // TODO implement this
    Polygon, // Use with PolygonData (n vertices) // TODO implement this
    Vector, // Use with VectorData
    Function, // Use with FunctionData
    Icon, // Use with IconData
    Image // Use with ImageData
}

[System.Serializable]
public class PointData
{
    public List<float> position; // TODO extendable to 3D, but not implemented yet // TODO change to Vector2
    public string label = "";             // Optional label, like "A", "P", etc.
    //public bool draggable = false;        // Can the user move this point?
    //public bool highlight = false;        // Visually emphasize the point 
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
    //public List<float> direction; // e.g., (1, -2) // this might be impractical representation
    public List<float> start;
    public List<float> end;
    public bool normalize = false; // show only direction, ignore magnitude
    public string label = ""; // TODO implement this
    public bool showArrowhead = true;
    public Color color = AppColors.Blue;
    public int thickness = 4;
}

[System.Serializable]
public class IconData
{
    public string iconName; // e.g. "rocket", "star", "meteor"
    public Tag tag;
    //public string color = "white"; // Color of the icon, e.g. "red", "blue"
    public List<float> position; // Position in the grid
    public float rotation = 0f; // Rotation angle in degrees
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
    public int steps = 50; // Number of segments to use when plotting the function
    public string label = "f(x)";
    public bool isLeftToRight = true; // Use this for trajectories, if the plane/rocket is supposed to fly to the left
    public Color color = new Color32(0x21, 0x9E, 0xBC, 0xFF);
    public ErrorType playerErrorType = ErrorType.NoError; // How to visualize the error (distance from player to the curve), if any
    public ErrorType objectsErrorType = ErrorType.NoError; // How to visualize the error (distance from game objects to the curve), if any
}

[System.Serializable]
public enum FunctionUsage
{
    Plot2D,           // Render as curve on 2D graph
    //ShowExpression,   // Just display the symbolic form // asi smazat, nakonec je tam typ Latex
    UseAsTrajectory,  // Treat as path for object movement

    // future extensions:
    // AnimateGraph,     // Animate something like growth, area under curve
    // InteractiveInput  // User has to input or manipulate the function
}


[System.Serializable]
public enum ErrorType
{
    NoError, // No error, just show the function
    Vertical, // show error in vertical direction
    Horizontal, // show error in horizontal direction
    Total // show the shortest distance to the curve
}