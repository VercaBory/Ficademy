using UnityEngine;

public static class AppColors
{
    public static readonly Color Red = Hex("#FF595D");
    public static readonly Color Green = Hex("#8BC926");
    public static readonly Color Yellow = Hex("#FECA39");
    public static readonly Color Blue = Hex("#1982C4");
    public static readonly Color Purple = Hex("#6A4C92");
    public static readonly Color Primary = Hex("#023047");
    public static readonly Color Gray = Hex("#acacac");


    private static Color Hex(string hex)
    {
        if (ColorUtility.TryParseHtmlString(hex, out var color))
        {
            return color;
        }
        Debug.LogWarning("Invalid color");
        return Color.magenta;
    }
}

// TODO: check that the color for pair matching uses this color scheme