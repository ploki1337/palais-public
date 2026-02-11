using System.Numerics;

namespace palais.Menu.Core;

public struct RColor
{
    public byte R, G, B, A;
    public RColor(byte r, byte g, byte b, byte a) { R = r; G = g; B = b; A = a; }
    public RColor(int r, int g, int b, int a) { R = (byte)r; G = (byte)g; B = (byte)b; A = (byte)a; }
    public uint ToUint() { return (uint)((A << 24) | (B << 16) | (G << 8) | R); }
    public static RColor White => new RColor(255, 255, 255, 255);
    public static RColor Black => new RColor(0, 0, 0, 255);
}

public interface IRenderer
{
    void SetDrawList(ImGuiNET.ImDrawListPtr drawList);
    void SetOffset(Vector2 offset);
    Vector2 GetOffset();

    void FillRect(float x, float y, float w, float h, RColor c);
    void DrawRect(float x, float y, float w, float h, RColor c);
    void DrawGradientLine(float x, float y, float w, RColor centerColor);
    void DrawArrow(float x, float y, float size, float angle, RColor c);

    void DrawText(string text, float x, float y, RColor c);
    void DrawTextBold(string text, float x, float y, RColor c);
    void DrawTextCentered(string text, float cx, float y, RColor c);
    void DrawTextBoldCentered(string text, float cx, float y, RColor c);
    float MeasureText(string text);

    void PushClip(float x, float y, float w, float h);
    void PopClip();

    void PushOpacity(float opacity, float x, float y, float w, float h);
    void PopOpacity();

    void DrawHueBar(float x, float y, float w, float h);
    void DrawPickerBox(float x, float y, float w, float h, RColor hueColor);
    void FillRectGradient(float x, float y, float w, float h, RColor c1, RColor c2, bool vertical);
    void DrawPartialRect(float x, float y, float w, float h, RColor c, bool top, bool bottom, bool left, bool right);
}