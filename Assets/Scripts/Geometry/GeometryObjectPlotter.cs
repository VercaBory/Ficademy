using UnityEngine;
using System.Collections.Generic;

public class GeometryObjectPlotter : MonoBehaviour
{
    public GameObject pointPrefab;
    public GameObject linePrefab;
    public GameObject circlePrefab;
    public GameObject filledCirclePrefab;
    public GridManager gridManager;

    public GameObject PlotPoint(GameObject parent, Vector3 pos, Color color)
    {
        GameObject point = Instantiate(pointPrefab);
        point.transform.SetParent(parent.transform);
        point.transform.position = gridManager.PosToScreen(pos);
        point.transform.localScale = new Vector3(0.5f, 0.5f, 1); // TODO why 0.5??
        SetColor(point, color);
        return point;
    }

    public GameObject PlotCircle(GameObject parent, Vector3 center, float radius, Color color, bool filled = false)
    {
        GameObject circle = filled ? Instantiate(filledCirclePrefab) : Instantiate(circlePrefab);
        circle.transform.SetParent(parent.transform);
        circle.transform.position = gridManager.PosToScreen(center);
        var cellSize = gridManager.GetCellSize();

        float diameter = 2 * radius * cellSize;
        //circle.transform.localScale = new Vector3(diameter, diameter, 1);
        RectTransform rt = circle.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(diameter, diameter); // Set width and height based on cell size*/

        // Find the child GameObject named "Rectangle" inside the circle prefab
        GameObject circleImage = circle.transform.Find("Rectangle")?.gameObject;
        if (circleImage == null)
        {
            Debug.LogWarning("Child GameObject 'Rectangle' not found in circle prefab.");
        }
        if (!filled)
        {
            SetColor(circleImage, new Color(color.r, color.g, color.b, 0.0f)); // transparent color
            SetStroke(circleImage, color, 4f); // Set stroke color and width
        }
        else
        {
            SetColor(circleImage, color); // TODO fix this
            SetStroke(circleImage, color, 0f); // No stroke for filled circle
        }

        return circle;
    }

    public GameObject PlotLine(GameObject parent, Vector3 beg, Vector3 end, Color color, float thickness = 4f)
    {
        GameObject line = Instantiate(linePrefab);
        line.transform.SetParent(parent.transform);
        line.transform.position = gridManager.PosToScreen((beg + end) / 2);
        line.transform.rotation = Quaternion.Euler(0, 0, Vector3.SignedAngle(Vector3.right, end - beg, Vector3.forward));
        RectTransform rt = line.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(Vector3.Distance(beg, end) * gridManager.cellSize, thickness);
        SetColor(line, color);
        var image = line.GetComponentInChildren<UnityEngine.UI.Image>();
        if (image != null)
        {
            image.rectTransform.sizeDelta = new Vector2(rt.sizeDelta.x, thickness);
        }
        return line;
    }

    private void SetColor(GameObject gameObject, Color color)
    {
        var figmaImage = gameObject.GetComponentInChildren<UnityFigmaBridge.Runtime.UI.FigmaImage>(); // TODO pro point ani circle to nefunguje, protoze to obarvuje rodice ale nedostane se to az ke skutecne objectu point
        if (figmaImage != null)
        {
            Debug.Log("Current color: " + figmaImage.FillColor);
            figmaImage.FillColor = color;
        }
        else
        {
            Debug.LogWarning("FigmaImage component not found on " + gameObject.name + ". Color setting might not work as expected.");
        }
    }

    private void SetStroke(GameObject gameObject, Color color, float thickness)
    {
        var figmaImage = gameObject.GetComponentInChildren<UnityFigmaBridge.Runtime.UI.FigmaImage>();
        if (figmaImage != null)
        {
            figmaImage.StrokeColor = color;
            figmaImage.StrokeWidth = thickness;
        }
        else
        {
            Debug.LogWarning("FigmaImage component not found on " + gameObject.name + ". Stroke setting might not work as expected.");
        }
    }

    // TODO: Add more geometry object plotting methods (circle, polygon, etc.)
}
