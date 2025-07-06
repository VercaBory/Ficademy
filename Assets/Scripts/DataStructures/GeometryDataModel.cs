using System;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class GeometrySceneData
{
    public bool isNewScene = true; // If false, it means we are using the previous scene and just adding new objects to it / removing some objects
                                   // If true, it means we are creating a new scene from scratch according to the properties and actions below
    public GridProperties properties;
    public Dictionary<ObjectAction, List<GeometryObject>> geometryObjects;

}


[System.Serializable]
public class GridProperties // TODO implement all this
{
    public List<float> origin;
    public bool showGridLines = true;
    public bool showAxes = true;
    public bool showNumbers = true;
    public List<List<float>> basisVectors;
    public float cellSize = 1.0f;
    public int gridExtent = 10;

    // TODO rangeX, rangeY

    // TODO 3D version ?
    // public int dimensions = 2; // 2D or 3D 
}

/*[System.Serializable]
public class GeometryData
{
    public GeometryActionType action; // Specifies the type of action to perform on the scene
    public List<GeometryObject> newObjects; // for 'add' action
    public List<string> removeObjectIds; // for 'remove' action. List of IDs of objects that should be permanently removed from the scene (not necessary, but useful for optimization)
    public List<string> showObjectIds; // for 'show' action. List of IDs of objects that should be shown in the scene
}*/

public enum ObjectAction
{
    Add,
    Remove,
    Show,
    // TODO Hide // for future use
}

[System.Serializable]
public class GeometryObject
{
    public string id;
    public Tag tag;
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


    // Optional behavior flags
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
    Triangle, // Use with PolygonData (3 vertices)
    Square, // Use with PolygonData (4 vertices)
    Polygon, // Use with PolygonData (n vertices)
    Vector, // Use with VectorData
    Function, // Use with FunctionData
    Icon, // Use with IconData
    Image // Use with ImageData
}

[System.Serializable]
public class PointData
{
    public List<float> position; // TODO extendable to 3D, but not implemented yet
    public string label = "";             // Optional label, like "A", "P", etc.
    public bool draggable = false;        // Can the user move this point?
    public bool highlight = false;        // Visually emphasize the point
    public List<float> coordinates;       // (x, y) or (x, y, z)
}


[System.Serializable]
public class LineData
{
    public List<float> pointA;
    public List<float> pointB;
    public bool dashed = false;
}

[System.Serializable]
public class CircleData
{
    public List<float> center;
    public float radius = 1f;
    public bool filled = true;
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
    public List<float> pointA;
    public List<float> pointB;
    public bool showComponents = true;
    public bool normalize = false; // show only direction, ignore magnitude
    public string label = "";
    public bool showArrowhead = true;
}

[System.Serializable]
public class IconData
{
    public string iconName; // e.g. "rocket", "star", "meteor"
    public string color = "white"; // Color of the icon, e.g. "red", "blue"
    public List<float> position; // Position in the grid
    public float rotation = 0f; // Rotation angle in degrees
    public List<float> scale;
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
    public string id;
    public string expression; // e.g. "x^2 + 3x + 2"
    public FunctionUsage usage = FunctionUsage.Plot2D;
    public float domainStart = -10f;
    public float domainEnd = 10f;
    public float step = 0.1f;
    public string label = "f(x)";
    public ErrorType playerErrorType = ErrorType.NoError; // How to visualize the error (distance from player to the curve), if any
    public ErrorType objectsErrorType = ErrorType.NoError; // How to visualize the error (distance from game objects to the curve), if any
}

[System.Serializable]
public enum FunctionUsage
{
    Plot2D,           // Render as curve on 2D graph
    ShowExpression,   // Just display the symbolic form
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