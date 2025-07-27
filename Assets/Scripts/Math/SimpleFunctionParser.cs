using System;
using UnityEngine;

public static class SimpleFunctionParser
{
    public static float Evaluate(string function, float x)
    {
        // Basic parser: supports terms like ax^n, sin(x), cos(x), exp(x), log(x)
        function = function.ToLower().Replace(" ", "");

        float result = 0f;

        // Handle negative sign at the start of the function
        if (function.StartsWith("-"))
            function = "0" + function;

        // Split by '+' and '-'
        string[] terms = System.Text.RegularExpressions.Regex.Split(function, @"(?=[+-])");

        foreach (string term in terms)
        {
            if (string.IsNullOrWhiteSpace(term)) continue;

            float sign = term.StartsWith("-") ? -1f : 1f;
            string cleanTerm = term.TrimStart('+', '-');

            if (cleanTerm.Contains("sin"))
                result += sign * Mathf.Sin(x);
            else if (cleanTerm.Contains("cos"))
                result += sign * Mathf.Cos(x);
            else if (cleanTerm.Contains("exp"))
                result += sign * Mathf.Exp(x);
            else if (cleanTerm.Contains("log"))
                result += sign * Mathf.Log(x);
            else if (cleanTerm.Contains("x"))
            {
                // Handle ax^n or bx
                float coeff = 1f;
                int power = 1;

                string[] parts = cleanTerm.Split('x');
                if (parts[0] != "")
                    float.TryParse(parts[0], out coeff);

                if (cleanTerm.Contains("^"))
                    int.TryParse(cleanTerm.Substring(cleanTerm.IndexOf('^') + 1), out power);

                result += sign * coeff * Mathf.Pow(x, power);
            }
            else
            {
                // Constant term
                float.TryParse(cleanTerm, out float constant);
                result += sign * constant;
            }
        }

        return result;
    }

    public static Vector2 FindClosestPointOnCurve(string function, Vector2 objectPosition, float searchRange = 5f)
    {
        float minDist = float.MaxValue;
        Vector2 closest = Vector2.zero;

        for (float x = objectPosition.x - searchRange; x <= objectPosition.x + searchRange; x += 0.05f)
        {
            float y = Evaluate(function, x);
            Vector2 candidate = new Vector2(x, y);
            float dist = Vector2.Distance(candidate, objectPosition);
            if (dist < minDist)
            {
                minDist = dist;
                closest = candidate;
            }
        }

        return closest;
    }
}
