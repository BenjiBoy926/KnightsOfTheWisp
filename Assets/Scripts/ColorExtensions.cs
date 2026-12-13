using UnityEngine;

public static class ColorExtensions
{
    public static Color SetAlpha(this Color color, float a)
    {
        return new(color.r, color.g, color.b, a);
    }

    public static Color SetRGB(this Color color, Color other)
    {
        return new(other.r, other.g, other.b, color.a);
    }
}