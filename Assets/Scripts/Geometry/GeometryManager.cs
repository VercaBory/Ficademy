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
    //TODO private List<GeometryObject> currentGeometryObjects;

    public void Setup(MathGuideData.Step step, RectTransform parent)
    {
        if (step.geometry == null)
        {
            Debug.LogError("Geometry step data is null!");
            return;
        }

        this.geometryPanel = parent;
        InitializeGrid(step.geometry.properties);

        // Add Geometry Objects
        if (step.geometry.geometryObjects.ContainsKey(ObjectAction.Add))
        {
            PlotObjects(step.geometry.geometryObjects[ObjectAction.Add]);
        }

        // Remove Geometry Objects
        if (step.geometry.geometryObjects.ContainsKey(ObjectAction.Remove))
        {
            Debug.Log("TODO implement geometry object removal");
        }
    }

    // Call this to initialize the grid from your data model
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
        float extent = properties.gridExtent > 0 ? properties.gridExtent : 10f;
        float minX = -extent;
        float maxX = extent;
        float minY = -extent;
        float maxY = extent;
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

    public void PlotFunction(FunctionData functionData, GameObject parent, Color color)
    {
        if (functionPlotter == null)
        {
            Debug.LogError("FunctionPlotter is not assigned!");
            return;
        }

        // TODO tady by mozna melo byt jen to zavolani, pripadne validity check a vsechno vybalovani properties by melo byt primo ve tridach
        if (functionData != null && functionData.usage == FunctionUsage.Plot2D)
        {
            functionPlotter.PlotFunction(parent, functionData.expression, color);
            // TODO pass additional parameters like step size, range, etc.   
        }
        // TODO handle other usage types

    }

    public void PlotObjects(List<GeometryObject> objects)
    {
        foreach (var obj in objects)
        {
            GameObject gameObject;
            if (obj.objectType == GeometryObjectType.Point)
            {
                var position = new Vector2(obj.pointData.position[0], obj.pointData.position[1]);
                gameObject = objectPlotter.PlotPoint(this.geometryPanel.gameObject, position, obj.pointData.color);
            }
            else if (obj.objectType == GeometryObjectType.Line)
            {
                var pointA = new Vector2(obj.lineData.pointA[0], obj.lineData.pointA[1]);
                var pointB = new Vector2(obj.lineData.pointB[0], obj.lineData.pointB[1]);
                gameObject = objectPlotter.PlotLine(this.geometryPanel.gameObject, pointA, pointB, obj.lineData.color, obj.lineData.thickness);
            }
            else if (obj.objectType == GeometryObjectType.Icon)
            {
                gameObject = objectPlacer.PlaceIcon(this.geometryPanel.gameObject, obj.iconData);
            }
            else if (obj.objectType == GeometryObjectType.Image)
            {
                //TODO gameObject = objectPlacer.PlaceImage(this.geometryPanel.gameObject, obj.imageData);
            }
            else if (obj.objectType == GeometryObjectType.Vector)
            {
                var start = new Vector2(obj.vectorData.pointA[0], obj.vectorData.pointA[1]);
                var end = new Vector2(obj.vectorData.pointB[0], obj.vectorData.pointB[1]);
                gameObject = objectPlotter.PlotLine(this.geometryPanel.gameObject, start, end, obj.vectorData.color, obj.vectorData.thickness);
            }
            else if (obj.objectType == GeometryObjectType.Circle)
            {
                // TODO gameObject = objectPlacer.PlaceCircle(this.geometryPanel.gameObject, obj.circleData);
            }
            else if (obj.objectType == GeometryObjectType.Polygon)
            {
                //TODO gameObject = objectPlacer.PlacePolygon(this.geometryPanel.gameObject, obj.polygonData);
            }
            else if (obj.objectType == GeometryObjectType.Function)
            {
                if (obj.functionData != null && obj.functionData.usage == FunctionUsage.Plot2D)
                {
                    PlotFunction(obj.functionData, this.geometryPanel.gameObject, obj.functionData.color);
                    continue; // Function plotting does not return a GameObject
                }
                else
                {
                    Debug.LogWarning("Unsupported function usage or data is null");
                    continue;
                }
            }
            else
            {
                Debug.LogWarning($"Unsupported geometry object type: {obj.objectType}");
                continue;
            }
        }
    }

    // TODO: Add methods to clear the grid, add geometry objects, plot functions, etc.
}
