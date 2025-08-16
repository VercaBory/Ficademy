using UnityEngine;

public class FunctionPlotter : MonoBehaviour
{
    public GridManager gridManager;
    public GeometryObjectPlotter plotter;

    public GameObject PlotFunction(GameObject parent, string curveDef, Color color)
    {
        GameObject curve = new GameObject("Curve");
        curve.transform.SetParent(parent.transform);
        curve.transform.localPosition = Vector3.zero;
        curve.transform.localScale = Vector3.one;
        float step = 0.1f;
        float minX = gridManager.GetBounds().minX;
        float maxX = gridManager.GetBounds().maxX;
        Vector3? lastPoint = null;
        for (float x = minX; x <= maxX; x += step)
        {
            float y = SimpleFunctionParser.Evaluate(curveDef, x);
            Vector3 currentPoint = new Vector3(x, y, 1);
            if (lastPoint.HasValue)
            {
                float appWindowWidth = Screen.width;
                float thickness = 1.5f * Mathf.Max(1f, appWindowWidth / 1000f);
                // TODO load thickness from somewhere
                plotter.PlotLine(curve, lastPoint.Value, currentPoint, color, thickness);
            }
            lastPoint = currentPoint;
        }
        return curve;
    }

    // TODO: Add error plotting and more advanced function plotting
}
