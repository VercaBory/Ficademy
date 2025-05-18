using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

// Generated - NOT WORKING

public class SimpleExpressionParser : MonoBehaviour
{
    public static float Evaluate(string expression, float x)
    {
        try
        {
            string replaced = expression
                .Replace("x", $"({x.ToString(CultureInfo.InvariantCulture)})")
                .Replace(" ", "");

            // Handle exp(...) with Mathf.Exp
            replaced = Regex.Replace(replaced, @"exp\(([^()]+)\)", match =>
            {
                float inner = Evaluate(match.Groups[1].Value, x);
                Debug.Log($"Evaluating exp({match.Groups[1].Value}) = {inner}");
                return Mathf.Exp(inner).ToString(CultureInfo.InvariantCulture);
            });

            // Now evaluate expression recursively (supporting ^, *, /, +, -)
            return EvaluateExpression(replaced);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Expression parsing failed: {e.Message}");
            return float.NaN;
        }
    }

    private static float EvaluateExpression(string expr)
    {
        // 1. Handle parentheses
        while (expr.Contains("("))
        {
            int open = expr.LastIndexOf('(');
            int close = expr.IndexOf(')', open);
            if (close == -1) throw new Exception("Mismatched parentheses.");

            string inner = expr.Substring(open + 1, close - open - 1);
            float innerValue = EvaluateExpression(inner);
            expr = expr.Substring(0, open) + innerValue.ToString(CultureInfo.InvariantCulture) + expr.Substring(close + 1);
        }

        // 2. Handle ^ (right to left)
        var powParts = SplitRightToLeft(expr, '^');
        if (powParts != null) return Mathf.Pow(EvaluateExpression(powParts.Item1), EvaluateExpression(powParts.Item3));

        // 3. Handle * and /
        var mulDivParts = SplitLeftToRight(expr, '*', '/');
        if (mulDivParts != null)
        {
            float a = EvaluateExpression(mulDivParts.Item1);
            float b = EvaluateExpression(mulDivParts.Item3);
            return mulDivParts.Item2 == '*' ? a * b : a / b;
        }

        // 4. Handle + and -
        var addSubParts = SplitLeftToRight(expr, '+', '-');
        if (addSubParts != null)
        {
            float a = EvaluateExpression(addSubParts.Item1);
            float b = EvaluateExpression(addSubParts.Item3);
            return addSubParts.Item2 == '+' ? a + b : a - b;
        }

        // 5. Base case: just a number
        // 5. Base case: just a number
        if (float.TryParse(expr, NumberStyles.Any, CultureInfo.InvariantCulture, out float result))
            return result;
        else
            throw new Exception($"Failed to parse number: '{expr}'");

    }

    private static Tuple<string, char, string> SplitLeftToRight(string expr, char op1, char op2)
    {
        int depth = 0;
        for (int i = 0; i < expr.Length; i++)
        {
            if (expr[i] == '(') depth++;
            else if (expr[i] == ')') depth--;
            else if (depth == 0 && (expr[i] == op1 || expr[i] == op2))
                return Tuple.Create(expr.Substring(0, i), expr[i], expr.Substring(i + 1));
        }
        return null;
    }

    private static Tuple<string, char, string> SplitRightToLeft(string expr, char op)
    {
        int depth = 0;
        for (int i = expr.Length - 1; i >= 0; i--)
        {
            if (expr[i] == ')') depth++;
            else if (expr[i] == '(') depth--;
            else if (depth == 0 && expr[i] == op)
                return Tuple.Create(expr.Substring(0, i), expr[i], expr.Substring(i + 1));
        }
        return null;
    }
}
