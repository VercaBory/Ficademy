using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class TipOfTheDay : MonoBehaviour
{
    [SerializeField] private TMP_Text tipText;

    private List<string> tips = new List<string>()
    {
        "A circle is a set of points equally distant from a center.",
        "Wrong definitions often hide in vague words or circular logic.",
        "Fractions are rational, but √2 and π are irrational.",
        "An angle is a set of points; an angle size is a number.",
        "The slope of a horizontal line is always 0.",
        "Set operations like ∪ and ∩ mirror logical operators ∨ and ∧.",
        "Vectors can be added, scaled, and moved — their location doesn’t matter.",
        "A linear combination builds new vectors from old ones.",
        "A line can be defined by a point and a direction vector.",
        "Two points are enough to define a line by interpolation.",
        "Two vectors are linearly dependent if one is a scalar multiple of the other.",
        "Barycentric coordinates tell you where a point lies relative to other points.",
        "Perpendicular vectors always have a dot product of zero.",
        "The cross product of two vectors gives a vector perpendicular to both.",
        "The area of a triangle is half the magnitude of the cross product of two sides.",
        "Orthogonal projection is the shadow of one vector onto another."
    };

    void Start()
    {
        ShowRandomTip();
    }

    private void ShowRandomTip()
    {
        if (tips.Count == 0 || tipText == null) return;

        int randomIndex = Random.Range(0, tips.Count);
        tipText.text = $"{tips[randomIndex]}";
    }
}
