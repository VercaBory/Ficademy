using System;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class GeometrySceneData
{
    public bool isNewScene = true; // If false, it means we are using the previous scene and just adding new objects to it / removing some objects
                                   // If true, it means we are creating a new scene from scratch according to the properties and actions below
    public GridProperties properties;
    public List<GeometryData> geometryData; // List of actions to perform on the scene, e.g. add, remove, show, hide objects

}


[System.Serializable]
public class GridProperties
{
    public List<float> origin = new List<float> { 0f, 0f };
    public bool showGridLines = true;
    public bool showAxes = true;
    public bool showNumbers = true;
    public List<List<float>> basisVectors = new List<List<float>> {
        new List<float> { 1f, 0f }, // x-axis
        new List<float> { 0f, 1f }  // y-axis
    };
    public float cellSize = 1.0f;
    public int gridExtent = 10;

    // TODO rangeX, rangeY

    // TODO 3D version ?
    // public int dimensions = 2; // 2D or 3D 
}

[System.Serializable]
public class GeometryData
{
    public GeometryActionType action; // Specifies the type of action to perform on the scene
    public List<GeometryObject> newObjects; // for 'add' action
    public List<string> removeObjectIds; // for 'remove' action. List of IDs of objects that should be permanently removed from the scene (not necessary, but useful for optimization)
    public List<string> showObjectIds; // for 'show' action. List of IDs of objects that should be shown in the scene
}

public enum GeometryActionType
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
    public GeometryObjectType objectType;
    public List<float> position = new List<float> { 1f, 1f }; // TODO extendable to 3D, but not implemented yet
    public float rotation = 0f;
    public List<float> scale = new List<float> { 1f, 1f };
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
    public List<float> center = new List<float> { 1f, 1f };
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
    public List<float> direction; // e.g., (1, -2)
    public bool showComponents = true;
    public bool normalize = false; // show only direction, ignore magnitude
    public string label = "";
    public bool showArrowhead = true;
}

[System.Serializable]
public class IconData
{
    public string iconName; // e.g. "rocket", "star", "meteor"
    public float size = 1f; // Scale factor for the icon
    public string color = "white"; // Color of the icon, e.g. "red", "blue"
    public List<float> position = new List<float> { 0f, 0f }; // Position in the grid
    public float rotation = 0f; // Rotation angle in degrees
}

[System.Serializable]
public class ImageData
{
    public string imagePath;
    public float width = 1f;
    public float height = 1f;
}


[System.Serializable]
public class FunctionData
{
    public string id;
    public string expression; // e.g. "x^2 + 3x + 2"
    public FunctionUsage usage;
    public float domainStart = -10f;
    public float domainEnd = 10f;
    public float step = 0.1f;
    public string label = "f(x)";
}


public enum FunctionUsage
{
    Plot2D,           // Render as curve on 2D graph
    ShowExpression,   // Just display the symbolic form
    UseAsTrajectory,  // Treat as path for object movement

    // future extensions:
    // AnimateGraph,     // Animate something like growth, area under curve
    // InteractiveInput  // User has to input or manipulate the function
}


/*
Now that we have the structure for geometry data models, what about making structure for the 5 games (math guide, platformer, guess what, plane landing and catch them all). Platformer is very simple, because it consist only from questions and answers and optional image or a table, but I'm thinking that it could be beneficial if I could also show functions in the platformer game, so I guess it should be possible to use GeometrySceneData in Platformer game too. The Guess What game should be also very simple, cause it is only a dialog message with yes or no questions and optionally also image/table/geometry. On the other hand in Math guide should be all the components we have (geometry, question, images, links, flashcards, matching pairs...). And now that I'm thinking about Plane Landing and Catch Them All I'm realizing that even though both of them should consist of mainly geometry, it would be beneficial to program the game so that it is in the form of dialog with adding new messages (same as math guide does) and then when we get to the scene with the grid and plane+runway / rocket+stars, all interactions happen within that grid and then when the interactions with the grid are done (e.g. plane landed correctly) it continues as a dialog (scroll view). That way the students will always have the possibility to scroll back up and view the task. So I guess the Plane Landing game is in a sense an extension of the math guide, because there is the extra part about having a task to land on runway (similary the catch them all is extension of math guide, where the extra part is to animate the flight of the rocket and collect the stars on the trajectory)
*/