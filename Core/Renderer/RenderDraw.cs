using ImGuiNET;
using System.Numerics;

namespace palais.Core.Renderer;

public static unsafe class RenderDraw
{
    private static uint ToImGuiColor(Color color)
    {
        return (uint)(color.R | (color.G << 8) | (color.B << 16) | (color.A << 24));
    }

    public static void Box(float x, float y, float w, float h, Color color, float thickness = 1.0f)
    {
        ImGui.GetBackgroundDrawList().AddRect(
            new Vector2(x, y),
            new Vector2(x + w, y + h),
            ToImGuiColor(color),
            0.0f,
            ImDrawFlags.None,
            thickness
        );
    }

    public static void FillBox(float x, float y, float w, float h, Color color)
    {
        ImGui.GetBackgroundDrawList().AddRectFilled(
            new Vector2(x, y),
            new Vector2(x + w, y + h),
            ToImGuiColor(color)
        );
    }

    public static void GradientBox(float x, float y, float w, float h, Color top, Color bottom)
    {
        ImGui.GetBackgroundDrawList().AddRectFilledMultiColor(
            new Vector2(x, y),
            new Vector2(x + w, y + h),
            ToImGuiColor(top),
            ToImGuiColor(top),
            ToImGuiColor(bottom),
            ToImGuiColor(bottom)
        );
    }

    public static void GradientBoxHorizontal(float x, float y, float w, float h, Color left, Color right)
    {
        ImGui.GetBackgroundDrawList().AddRectFilledMultiColor(
            new Vector2(x, y),
            new Vector2(x + w, y + h),
            ToImGuiColor(left),
            ToImGuiColor(right),
            ToImGuiColor(right),
            ToImGuiColor(left)
        );
    }

    public static void Line(float x1, float y1, float x2, float y2, Color color, float thickness = 1.0f)
    {
        ImGui.GetBackgroundDrawList().AddLine(
            new Vector2(x1, y1),
            new Vector2(x2, y2),
            ToImGuiColor(color),
            thickness
        );
    }

    public static void Circle(float x, float y, float radius, Color color, int segments = 0, float thickness = 1.0f)
    {
        ImGui.GetBackgroundDrawList().AddCircle(
            new Vector2(x, y),
            radius,
            ToImGuiColor(color),
            segments,
            thickness
        );
    }

    public static void Image(int textureId, float x, float y, float w, float h)
    {
        if (textureId == 0) return;

        ImGui.GetBackgroundDrawList().AddImage(
            textureId,
            new Vector2(x, y),
            new Vector2(x + w, y + h)
        );
    }

    public static void String(float x, float y, string text, Color color, bool center = false, bool outline = false, bool shadow = false, ImFontPtr font = default)
    {
        if (string.IsNullOrEmpty(text)) return;

        if (font.NativePtr == null)
            font = ImGuiRender.FontRegular;

        ImGui.PushFont(font);

        Vector2 size = ImGui.CalcTextSize(text);
        Vector2 pos = new Vector2(x, y);

        if (center)
            pos.X -= size.X / 2.0f;

        if (outline)
        {
            ImGui.GetBackgroundDrawList().AddText(new Vector2(pos.X - 1, pos.Y), ToImGuiColor(Color.Black), text);
            ImGui.GetBackgroundDrawList().AddText(new Vector2(pos.X + 1, pos.Y), ToImGuiColor(Color.Black), text);
            ImGui.GetBackgroundDrawList().AddText(new Vector2(pos.X, pos.Y - 1), ToImGuiColor(Color.Black), text);
            ImGui.GetBackgroundDrawList().AddText(new Vector2(pos.X, pos.Y + 1), ToImGuiColor(Color.Black), text);
        }
        else if (shadow)
        {
            ImGui.GetBackgroundDrawList().AddText(new Vector2(pos.X + 1, pos.Y + 1), ToImGuiColor(Color.Black), text);
        }

        ImGui.GetBackgroundDrawList().AddText(pos, ToImGuiColor(color), text);
        ImGui.PopFont();
    }

    public static float CalcTextWidth(string text, ImFontPtr font = default)
    {
        if (font.NativePtr == null)
            font = ImGuiRender.FontRegular;

        ImGui.PushFont(font);
        float w = ImGui.CalcTextSize(text).X;
        ImGui.PopFont();

        return w;
    }
}