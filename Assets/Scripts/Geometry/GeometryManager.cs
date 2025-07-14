using UnityEngine;
using System.Collections.Generic;
using System;

public class GeometryManager : MonoBehaviour
{
    public GridManager gridManager;
    public GeometryObjectPlotter objectPlotter;
    public GameObjectPlacer objectPlacer;
    public FunctionPlotter functionPlotter;
    private RectTransform geometryPanel;
    public Dictionary<string, GameObject> currentGeometryObjects = new Dictionary<string, GameObject>();
    public GameObject geometryPrefab; // has RectTransform
    public RectTransform GetGeometryPanel()
    {
        return geometryPanel;
    }
    public void Setup(GeometrySceneData geometryData, RectTransform parent)
    {
        if (geometryData == null)
        {
            Debug.LogError("Geometry step data is null!");
            return;
        }

        this.geometryPanel = parent;
        InitializeGrid(geometryData.properties);
    }

    // Call this to initialize the grid from the data model
    public void InitializeGrid(GridProperties properties)
    {
        // Parse basis vectors if provided, else use default
        Vector2? basisX = null;
        Vector2? basisY = null;
        if (properties.basisVectors != null && properties.basisVectors.Count >= 2)
        {
            var bx = properties.basisVectors[0];
            var by = properties.basisVectors[1];
            if (bx.Count >= 2 && by.Count >= 2)
            {
                basisX = new Vector2(bx[0], bx[1]);
                basisY = new Vector2(by[0], by[1]);
            }
        }
        /*float extent = properties.gridExtent > 0 ? properties.gridExtent : 10f;
        float minX = -extent;
        float maxX = extent;
        float minY = -extent;
        float maxY = extent;*/
        float minX = properties.gridBounds.x;
        float maxX = properties.gridBounds.y;
        float minY = properties.gridBounds.z;
        float maxY = properties.gridBounds.w;
        // TODO udelat tam to doplneni aby grid byl vzdy az po okraj (resp. klidne muze pretekat)
        float margin = 2f;
        if (properties.origin != null && properties.origin.Count >= 2)
        {
            minX += properties.origin[0];
            maxX += properties.origin[0];
            minY += properties.origin[1];
            maxY += properties.origin[1];
        }
        gridManager.InitializeGrid(this.geometryPanel, minX, maxX, minY, maxY, margin, basisX, basisY);
        if (properties.showGridLines)
            gridManager.DrawGrid();
    }


    public void HandleGeometryScene(GeometrySceneData geometryData)
    {
        // Add Geometry Objects
        if (geometryData.geometryObjects.ContainsKey(ObjectAction.Add))
        {
            PlotObjects(geometryData.geometryObjects[ObjectAction.Add]);
        }

        // Remove Geometry Objects
        if (geometryData.geometryObjects.ContainsKey(ObjectAction.Remove))
        {
            Debug.Log("TODO implement geometry object removal");
            foreach (var obj in geometryData.geometryObjects[ObjectAction.Remove])
            {
                if (currentGeometryObjects.ContainsKey(obj.id))
                {
                    Destroy(currentGeometryObjects[obj.id]);
                    currentGeometryObjects.Remove(obj.id);
                }
                else
                {
                    Debug.Log($"Object with ID {obj.id} not found for removal.");
                }
            }
        }
    }
    public void PlotObjects(List<GeometryObject> objects)
    {
        foreach (var obj in objects)
        {
            GameObject gameObject = null;
            switch (obj.objectType)
            {
                case GeometryObjectType.Point:
                    var position = new Vector2(obj.pointData.position[0], obj.pointData.position[1]);
                    gameObject = objectPlotter.PlotPoint(this.geometryPanel.gameObject, position, obj.pointData.color);
                    break;
                case GeometryObjectType.Line:
                    var pointA = new Vector2(obj.lineData.pointA[0], obj.lineData.pointA[1]);
                    var pointB = new Vector2(obj.lineData.pointB[0], obj.lineData.pointB[1]);
                    gameObject = objectPlotter.PlotLine(this.geometryPanel.gameObject, pointA, pointB, obj.lineData.color, obj.lineData.thickness);
                    break;

                case GeometryObjectType.Icon:
                    gameObject = objectPlacer.PlaceIcon(this.geometryPanel.gameObject, obj.iconData);
                    break;

                case GeometryObjectType.Image:
                    //TODO gameObject = objectPlacer.PlaceImage(this.geometryPanel.gameObject, obj.imageData);
                    break;

                case GeometryObjectType.Vector:
                    var start = new Vector2(obj.vectorData.pointA[0], obj.vectorData.pointA[1]);
                    var end = new Vector2(obj.vectorData.pointB[0], obj.vectorData.pointB[1]);
                    gameObject = objectPlotter.PlotLine(this.geometryPanel.gameObject, start, end, obj.vectorData.color, obj.vectorData.thickness);
                    // TODO plot vector arrowhead
                    break;

                case GeometryObjectType.Circle:
                    // TODO gameObject = objectPlacer.PlaceCircle(this.geometryPanel.gameObject, obj.circleData);
                    break;

                case GeometryObjectType.Polygon:
                    //TODO gameObject = objectPlacer.PlacePolygon(this.geometryPanel.gameObject, obj.polygonData);
                    break;

                case GeometryObjectType.Function:
                    if (obj.functionData != null && obj.functionData.usage == FunctionUsage.Plot2D)
                    {
                        gameObject = PlotFunction(obj.functionData, this.geometryPanel.gameObject, obj.functionData.color);
                    }
                    else
                    {
                        Debug.LogWarning("Unsupported function usage or data is null");
                        continue;
                    }
                    break; // Valid types, continue
                default:
                    Debug.LogWarning($"Unsupported geometry object type: {obj.objectType}");
                    continue; // Skip unsupported types
            }

            if (gameObject != null)
            {
                Debug.Log($"Plotted {obj.objectType} with ID {obj.id}");
                currentGeometryObjects[obj.id] = gameObject;
            }

        }
    }

    public GameObject PlotFunction(FunctionData functionData, GameObject parent, Color color)
    {
        if (functionPlotter == null)
        {
            Debug.LogError("FunctionPlotter is not assigned!");
            return null;
        }

        // TODO tady by mozna melo byt jen to zavolani, pripadne validity check a vsechno vybalovani properties by melo byt primo ve tridach
        if (functionData != null && functionData.usage == FunctionUsage.Plot2D)
        {
            return functionPlotter.PlotFunction(parent, functionData.expression, color);
            // TODO pass additional parameters like step size, range, etc.   
        }
        // TODO handle other usage types

        return null; // If functionData is null or usage is not Plot2D

    }

    // TODO: Add methods to clear the grid, add geometry objects, plot functions, etc.
}
