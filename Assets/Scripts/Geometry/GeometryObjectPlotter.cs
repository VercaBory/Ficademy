using UnityEngine;
using System.Collections.Generic;

public class GeometryObjectPlotter : MonoBehaviour
{
    public GameObject pointPrefab;
    public GameObject linePrefab;
    public GameObject circlePrefab;
    public GameObject filledCirclePrefab;
    public GameObject lineLabelPrefab;
    public GridManager gridManager;

    public GameObject PlotPoint(GameObject parent, Vector3 pos, Color color, string label = "")
    {
        GameObject point = Instantiate(pointPrefab);
        point.transform.SetParent(parent.transform);
        point.GetComponent<RectTransform>().anchoredPosition = gridManager.PosToScreen(pos);
        point.transform.localScale = Vector3.one; // Reset scale to 1
        RectTransform rt = point.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(25, 25); // Good visibility size
        SetColor(point, color);

        AddLabel(label, point.transform, color, new Vector3(20, -5, 0));
        return point;
    }

    public GameObject PlotCircle(GameObject parent, CircleData circleData)
    {
        GameObject circle = circleData.filled ? Instantiate(filledCirclePrefab) : Instantiate(circlePrefab);
        circle.transform.SetParent(parent.transform);
        var center = new Vector2(circleData.center[0], circleData.center[1]);
        circle.GetComponent<RectTransform>().anchoredPosition = gridManager.PosToScreen(center);

        var cellSize = gridManager.GetCellSize();
        float diameter = 2 * circleData.radius * cellSize;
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
        if (!circleData.filled)
        {
            SetColor(circleImage, new Color(circleData.color.r, circleData.color.g, circleData.color.b, 0.0f)); // transparent color
            SetStroke(circleImage, circleData.color, 4f); // Set stroke color and width
        }
        else
        {
            SetColor(circleImage, circleData.color); // TODO fix this
            SetStroke(circleImage, circleData.color, 0f); // No stroke for filled circle
        }

        AddLabel(circleData.label, circle.transform, circleData.color, new Vector3(circleData.radius * cellSize * 0.8f, circleData.radius * cellSize, 0));

        return circle;
    }

    public GameObject PlotLine(GameObject parent, Vector3 beg, Vector3 end, Color color, float thickness = 4f, string label = "")
    {
        GameObject line = Instantiate(linePrefab);
        line.transform.SetParent(parent.transform);
        line.GetComponent<RectTransform>().anchoredPosition = gridManager.PosToScreen((beg + end) / 2);
        line.transform.rotation = Quaternion.Euler(0, 0, Vector3.SignedAngle(Vector3.right, end - beg, Vector3.forward));
        RectTransform rt = line.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(Vector3.Distance(beg, end) * gridManager.GetCellSize(), thickness);
        SetColor(line, color);
        AddLabelFromPrefab(label, line.transform, color, new Vector3(0, 0, 0));

        return line;
    }

    public GameObject PlotVector(GameObject parent, Vector3 beg, Vector3 end, Color color, float thickness = 4f, string label = "")
    {
        // Create empty GameObject to hold the vector components
        GameObject vectorObject = new GameObject("Vector");
        vectorObject.transform.SetParent(parent.transform);
        vectorObject.transform.localPosition = Vector3.zero; // Reset position

        // Main line
        PlotLine(vectorObject, beg, end, color, thickness, label);

        // Arrowhead
        Vector3 dir = (end - beg).normalized;
        float arrowHeadLength = 0.5f; // size of half of the cell
        float arrowHeadAngle = 30f; // in degrees
        PlotLine(vectorObject, end, end + Quaternion.Euler(0, 0, arrowHeadAngle) * -dir * arrowHeadLength, color, thickness);
        PlotLine(vectorObject, end, end + Quaternion.Euler(0, 0, -arrowHeadAngle) * -dir * arrowHeadLength, color, thickness);

        vectorObject.transform.localScale = Vector3.one; // Reset scale to 1 // To avoid unwanted scaling when window size cahnges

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

    public void AddLabel(string label, Transform parent, Color color, Vector3 offset = default)
    {
        if (string.IsNullOrEmpty(label))
        {
            return;
        }

        Debug.Log("Label offset: " + offset);
        // Create a new GameObject for the label
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(parent);
        labelObj.transform.localPosition = offset; // Slightly offset from the point
        labelObj.transform.localScale = Vector3.one;

        // Add TextMeshProUGUI component
        var tmp = labelObj.AddComponent<TMPro.TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 42;
        tmp.fontStyle = TMPro.FontStyles.Bold;
        tmp.font = Resources.Load<TMPro.TMP_FontAsset>("Fonts & Materials/Jua SDF"); // TODO change the font to the math one?
        tmp.color = color;
        tmp.alignment = TMPro.TextAlignmentOptions.Left;


        // Set pivot to (0,1)
        var rectTransform = labelObj.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.pivot = new Vector2(0f, 1f);
        }

    }

    public void AddLabelFromPrefab(string label, Transform parent, Color color, Vector3 offset = default)
    {
        if (string.IsNullOrEmpty(label))
        {
            return;
        }

        Debug.Log("Label offset: " + offset);
        // Create a new GameObject for the label
        GameObject labelObj = Instantiate(lineLabelPrefab, parent);
        labelObj.transform.localPosition = offset; // Slightly offset from the point
        labelObj.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = label;
        labelObj.GetComponentInChildren<TMPro.TextMeshProUGUI>().color = color;
        labelObj.transform.rotation = Quaternion.Euler(0, 0, 0);

    }

    // TODO: Add more geometry object plotting methods (polygon, filled polygon, etc.)
}
