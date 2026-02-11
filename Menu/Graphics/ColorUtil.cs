using palais.Menu.Core;

namespace palais.Menu.Graphics;

public static class ColorUtil
{
    public static void ColorToHSV(RColor color, out float h, out float s, out float v)
    {
        float r = color.R / 255f;
        float g = color.G / 255f;
        float b = color.B / 255f;
        float max = Math.Max(r, Math.Max(g, b));
        float min = Math.Min(r, Math.Min(g, b));
        float delta = max - min;

        h = 0; s = (max == 0) ? 0 : delta / max; v = max;

        if (delta != 0)
        {
            if (max == r) h = (g - b) / delta + (g < b ? 6 : 0);
            else if (max == g) h = (b - r) / delta + 2;
            else h = (r - g) / delta + 4;
            h /= 6;
        }
    }

    public static RColor HSVToColor(float h, float s, float v, float a = 1.0f)
    {
        float r = 0, g = 0, b = 0;
        int i = (int)(h * 6);
        float f = h * 6 - i;
        float p = v * (1 - s);
        float q = v * (1 - f * s);
        float t = v * (1 - (1 - f) * s);

        switch (i % 6)
        {
            case 0: r = v; g = t; b = p; break;
            case 1: r = q; g = v; b = p; break;
            case 2: r = p; g = v; b = t; break;
            case 3: r = p; g = q; b = v; break;
            case 4: r = t; g = p; b = v; break;
            case 5: r = v; g = p; b = q; break;
        }

        return new RColor((int)(r * 255), (int)(g * 255), (int)(b * 255), (int)(a * 255));
    }
}