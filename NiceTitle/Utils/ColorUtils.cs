using System;
using System.Numerics;

namespace NiceTitle.Utils;

public static class ColorUtils
{
    public static Vector4 Hsv(float hue, float saturation, float value)
    {
        hue -= MathF.Floor(hue);
        var sector = hue * 6f;
        var i = (int)MathF.Floor(sector);
        var f = sector - i;
        var p = value * (1f - saturation);
        var q = value * (1f - (saturation * f));
        var t = value * (1f - (saturation * (1f - f)));

        return (i % 6) switch
        {
            0 => new Vector4(value, t, p, 1f),
            1 => new Vector4(q, value, p, 1f),
            2 => new Vector4(p, value, t, 1f),
            3 => new Vector4(p, q, value, 1f),
            4 => new Vector4(t, p, value, 1f),
            _ => new Vector4(value, p, q, 1f)
        };
    }

    public static Vector4 Rgb(uint rgb)
    {
        return new Vector4(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);
    }

    public static uint ToAbgr(Vector4 color)
    {
        return (Channel(color.W) << 24) | (Channel(color.Z) << 16) | (Channel(color.Y) << 8) | Channel(color.X);
    }

    public static Vector4 FromAbgr(uint abgr)
    {
        return new Vector4((abgr & 0xFF) / 255f, ((abgr >> 8) & 0xFF) / 255f, ((abgr >> 16) & 0xFF) / 255f, ((abgr >> 24) & 0xFF) / 255f);
    }

    private static uint Channel(float value) => (uint)Math.Clamp(MathF.Round(value * 255f), 0f, 255f);
}
