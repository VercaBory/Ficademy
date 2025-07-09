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
        float step = 0.1f;
        float minX = gridManager.minX;
        float maxX = gridManager.maxX;
        Vector3? lastPoint = null;
        for (float x = minX; x <= maxX; x += step)
        {
            float y = SimpleFunctionParser.Evaluate(curveDef, x);
            Vector3 currentPoint = new Vector3(x, y, 1);
            if (lastPoint.HasValue)
            {
                plotter.PlotLine(curve, lastPoint.Value, currentPoint, color);
            }
            lastPoint = currentPoint;
        }
        return curve;
    }

    // TODO: Add error plotting and more advanced function plotting
}
