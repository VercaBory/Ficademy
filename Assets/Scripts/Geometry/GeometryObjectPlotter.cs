using UnityEngine;
using System.Collections.Generic;

public class GeometryObjectPlotter : MonoBehaviour
{
    public GameObject pointPrefab;
    public GameObject linePrefab;
    public GameObject circlePrefab;
    public GameObject filledCirclePrefab;
    public GridManager gridManager;

    public GameObject PlotPoint(GameObject parent, Vector3 pos, Color color, string label = "")
    {
        GameObject point = Instantiate(pointPrefab);
        point.transform.SetParent(parent.transform);
        point.GetComponent<RectTransform>().anchoredPosition = gridManager.PosToScreen(pos);
        point.transform.localScale = new Vector3(0.5f, 0.5f, 1); // TODO why 0.5??
        SetColor(point, color);

        if (!string.IsNullOrEmpty(label))
        {
            // Create a new GameObject for the label
            GameObject labelObj = new GameObject("PointLabel");
            labelObj.transform.SetParent(point.transform);
            labelObj.transform.localPosition = new Vector3(20, -5, 0); // Slightly offset from the point
            labelObj.transform.localScale = Vector3.one;

            // Add TextMeshProUGUI component
            var tmp = labelObj.AddComponent<TMPro.TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 52;
            tmp.fontStyle = TMPro.FontStyles.Bold;
            tmp.font = Resources.Load<TMPro.TMP_FontAsset>("Fonts & Materials/Jua SDF");
            tmp.color = color;
            tmp.alignment = TMPro.TextAlignmentOptions.Left;

            // Set pivot to (0,1)
            var rectTransform = labelObj.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                rectTransform.pivot = new Vector2(0f, 1f);
            }
        }

        return point;
    }

    public GameObject PlotCircle(GameObject parent, Vector3 center, float radius, Color color, bool filled = false)
    {
        GameObject circle = filled ? Instantiate(filledCirclePrefab) : Instantiate(circlePrefab);
        circle.transform.SetParent(parent.transform);
        circle.GetComponent<RectTransform>().anchoredPosition = gridManager.PosToScreen(center);

        var cellSize = gridManager.GetCellSize();
        float diameter = 2 * radius * cellSize;
        RectTransform rt = circle.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(diameter, diameter); // Set width and height based on cell size*/

        // Reset scale to 1
        circle.transform.localScale = Vector3.one;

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
        line.GetComponent<RectTransform>().anchoredPosition = gridManager.PosToScreen((beg + end) / 2);
        line.transform.rotation = Quaternion.Euler(0, 0, Vector3.SignedAngle(Vector3.right, end - beg, Vector3.forward));
        RectTransform rt = line.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(Vector3.Distance(beg, end) * gridManager.GetCellSize(), thickness);
        SetColor(line, color);
        return line;
    }

    public GameObject PlotVector(GameObject parent, Vector3 beg, Vector3 end, Color color, float thickness = 4f)
    {
        // Create empty GameObject to hold the vector components
        GameObject vectorObject = new GameObject("Vector");
        vectorObject.transform.SetParent(parent.transform);
        vectorObject.transform.localPosition = Vector3.zero; // Reset position

        // Main line
        PlotLine(vectorObject, beg, end, color, thickness);

        // Arrowhead
        Vector3 dir = (end - beg).normalized;
        float arrowHeadLength = 0.5f; // size of half of the cell
        float arrowHeadAngle = 30f; // in degrees
        PlotLine(vectorObject, end, end + Quaternion.Euler(0, 0, arrowHeadAngle) * -dir * arrowHeadLength, color, thickness);
        PlotLine(vectorObject, end, end + Quaternion.Euler(0, 0, -arrowHeadAngle) * -dir * arrowHeadLength, color, thickness);

        return vectorObject;
    }


    // TODO otestovat jestli to funguje na point, line, circle (zbytek nejsou primitiva a musi se o to starat jejich plotteri)
    // pro point to funguje
    private void SetColor(GameObject gameObject, Color color)
    {
        var figmaImage = gameObject.GetComponentInChildren<UnityFigmaBridge.Runtime.UI.FigmaImage>();
        if (figmaImage != null)
        {
            //Debug.Log("Current color: " + figmaImage.FillColor);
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
