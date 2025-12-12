using System;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class TransformationData
{
    public string id;
    public string objectId; // The ID of the object this transformation applies to
    public TransformationType type;
    public List<float> parameters; // Parameters for the transformation, e.g., [tx, ty] for translation, [angle] for rotation, [a, b, c, d] for matrix [[a, b], [c, d]], etc.
    //public ReflectionData reflectionData; // Optional: for reflection transformations
    public FunctionData trajectoryData; // Optional: for trajectory-based transformations
    public MatrixData matrixData = new MatrixData(); // to be displayed in the UI
    public float duration = 2f; // Duration of the transformation (TODO currently is not seconds! need fixing)
}


public enum TransformationType
{
    Identity,
    Translation, // Need a vector for translation
    Rotation, // Need an angle in degrees for rotation
    Scaling, // Need a vector for scaling (x, y)
    Reflection, // Reflection over a line, need a line definition (e.g., y = mx + b) // TODO implement, maybe also reflection over a point 
    Shearing, // Shearing transformation, need a vector for shearing (shx, shy) // TODO implement
    Custom, // Custom transformation, needs a specific matrix transformation // TODO implement
    Trajectory // For trajectory-based transformations, e.g., moving along a path, need a curve definition
}

[System.Serializable]
public class ReflectionData
{
    public string lineEquation; // e.g., "y = mx + b" or "x = c" for vertical reflection // TODO maybe this should be point and normal vector instead
    public List<float> point; // Optional: if the reflection is over a point, e.g., [x, y]
    public bool overLine; // True if reflection is over a line, false if over a point
}

[System.Serializable]
public class MatrixData
{
    public List<List<string>> matrix = new List<List<string>>(); // 2x2 or 3x3 matrix
    public string name = "A";
}