using System;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class TransformationData
{
    public string id;
    public string objectId;
    public TransformationType type;
    public List<float> parameters;
    public FunctionData trajectoryData; // Optional: for trajectory-based transformations
    public MatrixData matrixData = new MatrixData();
    public float duration = 2f; // TODO: duration currently not in seconds, needs fixing
}


public enum TransformationType
{
    Identity,
    Translation,
    Rotation,
    Scaling,
    Reflection, // TODO: implement reflection (over line and point)
    Shearing, // TODO: implement shearing transformation
    Custom, // TODO: implement custom matrix transformations
    Trajectory
}

[System.Serializable]
public class ReflectionData
{
    public string lineEquation; // e.g., "y = mx + b" or "x = c" for vertical reflection
    public List<float> point; // Optional: if reflection is over a point, e.g., [x, y]
    public bool overLine;
}

[System.Serializable]
public class MatrixData
{
    public List<List<string>> matrix = new List<List<string>>(); // 2x2 or 3x3 matrix
    public string name = "A";
}