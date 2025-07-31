using UnityEngine;
using System.Collections.Generic;
using System;
using System.Collections;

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
        float margin = 0.5f;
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

    public void HandleTransformation(TransformationData transformationData, bool revertAfter = false)
    {
        if (transformationData == null || string.IsNullOrEmpty(transformationData.objectId))
        {
            Debug.LogError("Invalid transformation data or object ID is missing.");
            return;
        }

        if (!currentGeometryObjects.ContainsKey(transformationData.objectId))
        {
            Debug.LogError($"Object with ID {transformationData.objectId} not found for transformation.");
            return;
        }

        GameObject targetObject = currentGeometryObjects[transformationData.objectId];
        ApplyTransformation(targetObject, transformationData);

        if (revertAfter)
        {
            StartCoroutine(RevertTransformationAfterDelay(targetObject, transformationData, 0.5f));
        }
    }

    private IEnumerator RevertTransformationAfterDelay(GameObject targetObject, TransformationData transformationData, float delay)
    {
        yield return new WaitForSeconds(delay);
        ApplyTransformation(targetObject, transformationData, inverse: true);
    }

    public void ApplyTransformation(GameObject targetObject, TransformationData transformationData, bool inverse = false)
    {
        if (targetObject == null || transformationData == null)
        {
            Debug.LogError("Target object or transformation data is null.");
            return;
        }

        switch (transformationData.type)
        {
            case TransformationType.Identity:
                Debug.Log("Identity -> no action needed");
                break;
            case TransformationType.Translation:
                if (transformationData.parameters.Count >= 2)
                {
                    Vector3 translation = gridManager.VecToScreen(new Vector3(transformationData.parameters[0], transformationData.parameters[1], 0));
                    translation = inverse ? -translation : translation;
                    targetObject.transform.position += translation;
                }
                break;

            case TransformationType.Rotation:
                if (transformationData.parameters.Count >= 1)
                {
                    float angle = inverse ? -transformationData.parameters[0] : transformationData.parameters[0];
                    targetObject.transform.Rotate(Vector3.forward, angle);
                }
                break;

            case TransformationType.Scaling: // TODO test this
                if (transformationData.parameters.Count >= 2)
                {
                    float x = transformationData.parameters[0];
                    float y = transformationData.parameters[1];
                    Vector2 scale = inverse ? new Vector2(1f / x, 1f / y) : new Vector2(x, y);
                    targetObject.transform.localScale = new Vector3(scale.x, scale.y, 1f);
                }
                break;

            case TransformationType.Shearing: // TODO
                if (transformationData.parameters.Count >= 2)
                {
                    float shx = transformationData.parameters[0];
                    float shy = transformationData.parameters[1];
                    Vector2 shear = inverse ? new Vector2(-shx, -shy) : new Vector2(shx, shy);
                    // TODO Apply shearing logic here (Unity does not have built-in shear transform)
                }
                break;

            case TransformationType.Custom:
                //TODO implement custom matrix transformations
                if (transformationData.parameters.Count >= 4)
                {
                    float a = transformationData.parameters[0];
                    float b = transformationData.parameters[1];
                    float c = transformationData.parameters[2];
                    float d = transformationData.parameters[3];
                    // TODO Apply custom matrix transformation logic here
                }
                break;

            case TransformationType.Trajectory:
                if (transformationData.trajectoryData == null)
                {
                    Debug.LogWarning("Trajectory data is missing.");
                    return;
                }

                Debug.Log("Starting trajectory animation for object: " + targetObject.name);

                StartCoroutine(AnimateObjectAlongTrajectory(targetObject, transformationData.trajectoryData,
                    onComplete: () =>
                    {
                        Debug.Log("Trajectory animation completed.");
                    }));
                break;

            // TODO Handle other transformation types?


            default:
                Debug.LogWarning($"Transformation type {transformationData.type} is not implemented yet.");
                break;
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
                    gameObject = objectPlotter.PlotPoint(this.geometryPanel.gameObject, position, obj.pointData.color, obj.pointData.label);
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
                    Debug.LogWarning("Image plotting is not implemented yet.");
                    //TODO gameObject = objectPlacer.PlaceImage(this.geometryPanel.gameObject, obj.imageData);
                    break;

                case GeometryObjectType.Vector:
                    var start = new Vector2(obj.vectorData.pointA[0], obj.vectorData.pointA[1]);
                    var end = new Vector2(obj.vectorData.pointB[0], obj.vectorData.pointB[1]);
                    gameObject = objectPlotter.PlotLine(this.geometryPanel.gameObject, start, end, obj.vectorData.color, obj.vectorData.thickness);
                    Debug.LogWarning("Vector arrowhead plotting is not implemented yet.");
                    // TODO plot vector arrowhead
                    break;

                case GeometryObjectType.Circle:
                    var center = new Vector2(obj.circleData.center[0], obj.circleData.center[1]);
                    gameObject = objectPlotter.PlotCircle(this.geometryPanel.gameObject, center, obj.circleData.radius, obj.circleData.color, obj.circleData.filled);
                    break;

                case GeometryObjectType.Polygon:
                    Debug.LogWarning("Polygon plotting is not implemented yet.");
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

    private IEnumerator AnimateObjectAlongTrajectory(GameObject obj, FunctionData trajectoryData,
    Action onComplete = null)
    {
        Debug.Log($"Animating object {obj.name} along trajectory: {trajectoryData.expression}");
        float step = 0.1f;
        float delay = 0.05f;

        Vector3 startPosition = gridManager.ScreenToPos(obj.transform.position);
        float x = startPosition.x;
        Vector3 previousPos = startPosition;

        while (x <= trajectoryData.domainEnd)
        {
            float y = SimpleFunctionParser.Evaluate(trajectoryData.expression, x);
            Vector3 localPos = new Vector3(x, y, startPosition.z);
            obj.transform.position = gridManager.PosToScreen(localPos);

            Vector3 direction = localPos - previousPos;
            if (direction.magnitude > 0.001f)
            {
                obj.transform.up = direction;
            }

            previousPos = localPos;
            x += step;
            yield return new WaitForSeconds(delay);
        }

        onComplete?.Invoke();
    }

}
