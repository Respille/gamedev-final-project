using UnityEngine;

public static class ColorExtensions
{
    public static Color Brighten(this Color color, float brightness)
    {
        return Color.Lerp(color, Color.white, brightness);
    }
}
