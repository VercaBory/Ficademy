using System.Reflection.Emit;
using Unity.VisualScripting;
using UnityEngine;

public class FunctionPlotter : MonoBehaviour
{
    public GridManager gridManager;
    public GeometryObjectPlotter plotter;

    public GameObject PlotFunction(GameObject parent, FunctionData functionData, Color color)
    {
        GameObject curve = new GameObject("Curve");
        curve.transform.SetParent(parent.transform);
        curve.transform.localPosition = Vector3.zero;
        curve.transform.localScale = Vector3.one;
        float minX = Mathf.Max(gridManager.GetBounds().minX, functionData.domainStart);
        float maxX = Mathf.Min(gridManager.GetBounds().maxX, functionData.domainEnd);
        float step = Mathf.Abs(maxX - minX) / functionData.steps;
        Vector3? lastPoint = null;
        for (float i = 0; i <= functionData.steps + 1; i++)
        {
            float x = minX + i * step;
            float y = SimpleFunctionParser.Evaluate(functionData.expression, x);
            Vector3 currentPoint = new Vector3(x, y, 1);
            // TODO: discontinuous functions support (now only continuous curves)
            // Skip if points are too far apart
            if (lastPoint.HasValue && Vector3.Distance(currentPoint, lastPoint.Value) < 20f)
            {
                float appWindowWidth = Screen.width;
                float thickness = 4f * Mathf.Max(1f, appWindowWidth / 1000f);
                Vector3 vec = currentPoint - lastPoint.Value;
                vec *= 0.2f;

                if (i >= functionData.steps)
                {
                    vec = new Vector3(0, 0, 0);
                }

                string label = "";
                if (i == Mathf.RoundToInt(functionData.steps * 0.8f))
                {
                    label = functionData.label;
                }
                plotter.PlotLine(curve, lastPoint.Value, currentPoint + vec, color, thickness, label);
            }
            lastPoint = currentPoint;
        }
        return curve;
    }

    // TODO: implement error plotting and more advanced function visualization
}
