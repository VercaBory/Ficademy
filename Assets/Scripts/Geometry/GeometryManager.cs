using UnityEngine;
using System.Collections.Generic;
using System;
using System.Collections;
using TMPro;

// Future work: extend this class to support more geometry operations

public class GeometryManager : MonoBehaviour
{
    public GridManager gridManager;
    public GeometryObjectPlotter objectPlotter;
    public GameObjectPlacer objectPlacer;
    public FunctionPlotter functionPlotter;
    private RectTransform gridPanel; // current grid parent
    public Dictionary<string, GameObject> currentGeometryObjects = new Dictionary<string, GameObject>();
    public GameObject gridPrefab; // has RectTransform
    public GameObject matrixPanelPrefab; // has the whole layout for matrix (for 2d and 3D)

    public RectTransform GetGridPanel()
    {
        return gridPanel;
    }
    public void Setup(GeometrySceneData geometryData, RectTransform parent)
    {
        if (geometryData == null)
        {
            Debug.LogError("Geometry step data is null!");
            return;
        }

        this.gridPanel = parent;
        InitializeGrid(geometryData.properties);
    }

    // Call this to initialize the grid from the data model
    public void InitializeGrid(GridProperties properties)
    {
        float margin = 0.5f;
        gridManager.InitializeGrid(this.gridPanel, properties, margin);
        if (properties.showAxes || properties.showGridLines)
        {
            gridManager.DrawGrid();
        }
    }

    public void HandleGeometryScene(GeometrySceneData geometryData)
    {
        // Add Geometry Objects
        if (geometryData.geometryObjects != null && geometryData.geometryObjects.ContainsKey(ObjectAction.Add))
        {
            PlotObjects(geometryData.geometryObjects[ObjectAction.Add]);
        }

        // Remove Geometry Objects
        if (geometryData.geometryObjects != null && geometryData.geometryObjects.ContainsKey(ObjectAction.Remove))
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

        // If there is any MatrixPanel in the gridPanel.parent, remove it
        foreach (Transform child in gridPanel.parent)
        {
            if (child.name.Contains("MatrixPanel"))
            {
                Destroy(child.gameObject);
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
                    targetObject.GetComponent<RectTransform>().anchoredPosition += new Vector2(translation.x, translation.y);
                }
                break;

            case TransformationType.Rotation:
                if (transformationData.parameters.Count >= 1)
                {
                    float angle = inverse ? -transformationData.parameters[0] : transformationData.parameters[0];
                    targetObject.transform.Rotate(Vector3.forward, angle);
                }
                break;

            case TransformationType.Scaling:
                if (transformationData.parameters.Count >= 2)
                {
                    float x = transformationData.parameters[0];
                    float y = transformationData.parameters[1];
                    Vector2 scale = inverse ? new Vector2(1f / x, 1f / y) : new Vector2(x, y);
                    targetObject.transform.localScale = new Vector3(scale.x, scale.y, 1f);
                }
                break;

            /*case TransformationType.Shearing: // TODO
                if (transformationData.parameters.Count >= 2)
                {
                    float shx = transformationData.parameters[0];
                    float shy = transformationData.parameters[1];
                    Vector2 shear = inverse ? new Vector2(-shx, -shy) : new Vector2(shx, shy);
                    // TODO Apply shearing logic here (Unity does not have built-in shear transform)
                }
                break;*/

            /*case TransformationType.Custom:
                //TODO implement custom matrix transformations
                if (transformationData.parameters.Count >= 4)
                {
                    float a = transformationData.parameters[0];
                    float b = transformationData.parameters[1];
                    float c = transformationData.parameters[2];
                    float d = transformationData.parameters[3];
                    // TODO Apply custom matrix transformation logic here
                }
                break;*/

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
                    },
                    transformationData.duration));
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
                    gameObject = objectPlotter.PlotPoint(this.gridPanel.gameObject, position, obj.pointData.color, obj.pointData.label);
                    break;
                case GeometryObjectType.Line:
                    var pointA = new Vector2(obj.lineData.pointA[0], obj.lineData.pointA[1]);
                    var pointB = new Vector2(obj.lineData.pointB[0], obj.lineData.pointB[1]);
                    gameObject = objectPlotter.PlotLine(this.gridPanel.gameObject, pointA, pointB, obj.lineData.color, obj.lineData.thickness, obj.lineData.label);
                    break;

                case GeometryObjectType.Icon:
                    gameObject = objectPlacer.PlaceIcon(this.gridPanel.gameObject, obj.iconData);
                    break;

                /*case GeometryObjectType.Image:
                    Debug.LogWarning("Image plotting is not implemented yet.");
                    //TODO gameObject = objectPlacer.PlaceImage(this.gridPanel.gameObject, obj.imageData);
                    break;*/

                case GeometryObjectType.Vector:
                    var start = new Vector2(obj.vectorData.start[0], obj.vectorData.start[1]);
                    var end = new Vector2(obj.vectorData.end[0], obj.vectorData.end[1]);
                    if (obj.vectorData.normalize)
                    {
                        Vector2 direction = (end - start).normalized;
                        end = start + direction;
                    }

                    if (obj.vectorData.showArrowhead)
                    {
                        gameObject = objectPlotter.PlotVector(this.gridPanel.gameObject, start, end, obj.vectorData.color, obj.vectorData.thickness, obj.vectorData.label);
                    }
                    else
                    {
                        gameObject = objectPlotter.PlotLine(this.gridPanel.gameObject, start, end, obj.vectorData.color, obj.vectorData.thickness, obj.vectorData.label);
                    }
                    break;

                case GeometryObjectType.Circle:
                    gameObject = objectPlotter.PlotCircle(this.gridPanel.gameObject, obj.circleData);
                    break;

                /*case GeometryObjectType.Polygon:
                    Debug.LogWarning("Polygon plotting is not implemented yet.");
                    //TODO gameObject = objectPlacer.PlacePolygon(this.gridPanel.gameObject, obj.polygonData);
                    break;*/

                case GeometryObjectType.Function:
                    if (obj.functionData != null && obj.functionData.usage == FunctionUsage.Plot2D)
                    {
                        gameObject = PlotFunction(obj.functionData, this.gridPanel.gameObject, obj.functionData.color);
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
            return functionPlotter.PlotFunction(parent, functionData, color);
            // TODO pass additional parameters like step size, range, etc.   
        }
        // TODO handle other usage types

        return null; // If functionData is null or usage is not Plot2D

    }

    // TODO: Add methods to clear the grid, add geometry objects, plot functions, etc.

    private IEnumerator AnimateObjectAlongTrajectory(GameObject obj, FunctionData trajectoryData,
    Action onComplete = null, float duration = 2f)
    {
        Debug.Log($"Animating object {obj.name} along trajectory: {trajectoryData.expression}");

        Vector3 startPosition = gridManager.ScreenToPos(obj.GetComponent<RectTransform>().anchoredPosition);
        float x = startPosition.x;
        float delay = 0.005f;
        float targetEnd = trajectoryData.domainEnd;

        // TODO: na kruhu je hodne videt jak se meni rychlost raketky, protoze pro stejny krok na x, muzou byt body velmi rozdilne vzdalene

        if (duration < 0f)
        {
            duration = 2f;
        }

        Debug.Log("Duraion: " + duration);
        // TODO studenti reportovali pomalou animaci, mrknout do poznamek z GameDevu, jestli to implementuju spravne (a zkontrolovat json)

        int iterations = Mathf.Max(1, Mathf.RoundToInt(duration / delay));
        float step = (targetEnd - x) / iterations;

        // Avoid infinite loop on zero step
        if (Mathf.Approximately(step, 0f))
        {
            Debug.LogWarning("Computed step is zero; aborting trajectory animation.");
            yield break;
        }

        // Keep track of previous position for rotation
        Vector3 previousPos = startPosition;

        if (!trajectoryData.isLeftToRight)
        {
            step *= -1;
        }

        while ((trajectoryData.isLeftToRight && x <= trajectoryData.domainEnd) || (!trajectoryData.isLeftToRight && x >= trajectoryData.domainStart))
        {
            float y = SimpleFunctionParser.Evaluate(trajectoryData.expression, x);
            Vector3 localPos = new Vector3(x, y, startPosition.z);
            obj.GetComponent<RectTransform>().anchoredPosition = gridManager.PosToScreen(localPos);

            Vector3 direction = localPos - previousPos;
            if (direction.magnitude > 0.001f)
            {
                obj.transform.up = direction;
            }

            previousPos = localPos;
            Debug.Log($"Object {obj.name} moved to position: {localPos}");
            x += step;
            yield return new WaitForSeconds(delay);
        }

        onComplete?.Invoke();
    }

    public void DisplayTransformationMatrix(MatrixData matrixData)
    {
        if (matrixData == null || matrixData.matrix.Count == 0)
        {
            Debug.Log("No matrix data available to display.");
            return;
        }

        int size = matrixData.matrix.Count;
        if (size != 2 && size != 3)
        {
            Debug.LogWarning("Matrix only support sizes 2x2 or 3x3.");

            return;
        }

        GameObject matrixPanel = Instantiate(matrixPanelPrefab, gridPanel.parent);
        matrixPanel.transform.Find("MatrixName").GetComponentInChildren<TextMeshProUGUI>().text = matrixData.name;
        // TODO check matrixData.name != ""

        // Validate all rows have enough elements
        for (int i = 0; i < size; i++)
        {
            if (matrixData.matrix[i].Count < size)
            {
                Debug.LogWarning($"Matrix row {i} does not have enough elements.");
                return;
            }
        }

        string matrixContainerName = size == 2 ? "Matrix2x2" : "Matrix3x3";
        Transform matrixContainer = matrixPanel.transform.Find(matrixContainerName);
        matrixContainer.gameObject.SetActive(true);

        for (int i = 0; i < size; i++)
        {
            var row = matrixData.matrix[i];
            for (int j = 0; j < size; j++)
            {
                // Children are ordered row-major: a11, a12, ..., a21, a22, ...
                int childIndex = i * size + j;
                matrixContainer.GetChild(childIndex).GetComponentInChildren<TextMeshProUGUI>().text = row[j];
            }
        }

        return;
    }

}
