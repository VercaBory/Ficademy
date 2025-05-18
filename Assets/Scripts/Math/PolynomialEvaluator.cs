using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// TODO test if this works

public class PolynomialEvaluator : MonoBehaviour
{
    public static float Evaluate(string expression, float x)
    {
        expression = expression.Replace(" ", "").ToLower();
        var tokens = Tokenize(expression);
        var postfix = InfixToPostfix(tokens);
        return EvaluatePostfix(postfix, x);
    }

    private static List<string> Tokenize(string expr)
    {
        var tokens = new List<string>();
        int i = 0;
        while (i < expr.Length)
        {
            if (char.IsDigit(expr[i]) || (expr[i] == '.' && i + 1 < expr.Length && char.IsDigit(expr[i + 1])))
            {
                int start = i;
                while (i < expr.Length && (char.IsDigit(expr[i]) || expr[i] == '.'))
                    i++;
                tokens.Add(expr.Substring(start, i - start));
            }
            else if (char.IsLetter(expr[i]))
            {
                tokens.Add(expr[i].ToString());
                i++;
            }
            else if ("+-*/^()".Contains(expr[i]))
            {
                tokens.Add(expr[i].ToString());
                i++;
            }
            else
            {
                throw new Exception("Invalid character in expression: " + expr[i]);
            }
        }
        return tokens;
    }

    private static int Precedence(string op)
    {
        return op switch
        {
            "^" => 3,
            "*" or "/" => 2,
            "+" or "-" => 1,
            _ => 0
        };
    }

    private static List<string> InfixToPostfix(List<string> tokens)
    {
        var output = new List<string>();
        var ops = new Stack<string>();

        foreach (var token in tokens)
        {
            if (float.TryParse(token, out _) || token == "x")
            {
                output.Add(token);
            }
            else if ("+-*/^".Contains(token))
            {
                while (ops.Count > 0 && Precedence(ops.Peek()) >= Precedence(token))
                    output.Add(ops.Pop());
                ops.Push(token);
            }
            else if (token == "(")
            {
                ops.Push(token);
            }
            else if (token == ")")
            {
                while (ops.Count > 0 && ops.Peek() != "(")
                    output.Add(ops.Pop());
                if (ops.Count == 0 || ops.Pop() != "(")
                    throw new Exception("Mismatched parentheses");
            }
        }

        while (ops.Count > 0)
            output.Add(ops.Pop());

        return output;
    }

    private static float EvaluatePostfix(List<string> postfix, float xVal)
    {
        var stack = new Stack<float>();
        foreach (var token in postfix)
        {
            if (float.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out float num))
            {
                stack.Push(num);
            }
            else if (token == "x")
            {
                stack.Push(xVal);
            }
            else
            {
                float b = stack.Pop();
                float a = stack.Pop();
                stack.Push(token switch
                {
                    "+" => a + b,
                    "-" => a - b,
                    "*" => a * b,
                    "/" => a / b,
                    "^" => Mathf.Pow(a, b),
                    _ => throw new Exception("Unknown operator: " + token)
                });
            }
        }
        return stack.Pop();
    }
}
