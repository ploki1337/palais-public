using ImGuiNET;
using System.Numerics;
using palais.Menu.Core;
using palais.Core.Renderer;

namespace palais.Menu.Graphics;

public class ImGuiRenderer : IRenderer
{
    private ImDrawListPtr _dl;
    private Vector2 _offset = Vector2.Zero;

    private Stack<float> _opacityStack = new Stack<float>();
    private float _currentAlpha = 1.0f;

    public void SetDrawList(ImDrawListPtr drawList) => _dl = drawList;
    public void SetOffset(Vector2 offset) => _offset = offset;
    public Vector2 GetOffset() => _offset;

    private uint GetColor(RColor c)
    {
        byte a = (byte)(c.A * _currentAlpha);
        return ImGui.GetColorU32(new Vector4(c.R / 255f, c.G / 255f, c.B / 255f, a / 255f));
    }

    public void PushOpacity(float opacity, float x, float y, float w, float h)
    {
        _opacityStack.Push(_currentAlpha);
        _currentAlpha *= opacity;
    }

    public void PopOpacity()
    {
        if (_opacityStack.Count > 0)
        {
            _currentAlpha = _opacityStack.Pop();
        }
        else
        {
            _currentAlpha = 1.0f;
        }
    }

    private Vector2 V(float x, float y) => new Vector2((int)(x + _offset.X), (int)(y + _offset.Y));

    public void FillRect(float x, float y, float w, float h, RColor c)
    {
        _dl.AddRectFilled(V(x, y), V(x + w, y + h), GetColor(c));
    }

    public void DrawRect(float x, float y, float w, float h, RColor c)
    {
        _dl.AddRect(V(x, y), V(x + w, y + h), GetColor(c));
    }

    public void DrawPickerBox(float x, float y, float w, float h, RColor hueColor)
    {
        uint cWhite = GetColor(RColor.White);
        uint cHue = GetColor(hueColor);
        uint cBlack = GetColor(RColor.Black);
        uint cTrans = GetColor(new RColor(0, 0, 0, 0));

        Vector2 min = V(x, y);
        Vector2 max = V(x + w, y + h);

        _dl.AddRectFilledMultiColor(min, max, cWhite, cHue, cHue, cWhite);
        _dl.AddRectFilledMultiColor(min, max, cTrans, cTrans, cBlack, cBlack);
    }

    public void DrawText(string text, float x, float y, RColor c)
    {
        if (string.IsNullOrEmpty(text)) return;
        ImGui.PushFont(ImGuiRender.FontRegular);
        _dl.AddText(V(x, y), GetColor(c), text);
        ImGui.PopFont();
    }

    public void DrawTextBold(string text, float x, float y, RColor c)
    {
        if (string.IsNullOrEmpty(text)) return;
        ImGui.PushFont(ImGuiRender.FontBold);
        _dl.AddText(V(x, y), GetColor(c), text);
        ImGui.PopFont();
    }

    public float MeasureText(string text)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        ImGui.PushFont(ImGuiRender.FontRegular);
        float w = ImGui.CalcTextSize(text).X;
        ImGui.PopFont();
        return w;
    }

    public void DrawTextCentered(string text, float cx, float y, RColor c)
    {
        float w = MeasureText(text);
        DrawText(text, cx - w / 2, y, c);
    }

    public void DrawTextBoldCentered(string text, float cx, float y, RColor c)
    {
        ImGui.PushFont(ImGuiRender.FontBold);
        float w = ImGui.CalcTextSize(text).X;
        _dl.AddText(V(cx - w / 2, y), GetColor(c), text);
        ImGui.PopFont();
    }

    public void DrawGradientLine(float x, float y, float w, RColor centerColor)
    {
        uint c = GetColor(centerColor);
        uint t = c & 0x00FFFFFF;
        float cx = x + w / 2;

        _dl.AddRectFilledMultiColor(V(x, y), V(cx, y + 1), t, c, c, t);
        _dl.AddRectFilledMultiColor(V(cx, y), V(x + w, y + 1), c, t, t, c);
    }

    public void DrawArrow(float x, float y, float size, float angle, RColor c)
    {
        float rad = angle * (MathF.PI / 180f);
        float s = size / 3.0f;
        float cx = x + size / 2;
        float cy = y + size / 2;

        Vector2 Logic(Vector2 p)
        {
            float tx = p.X - cx;
            float ty = p.Y - cy;
            float rx = tx * MathF.Cos(rad) - ty * MathF.Sin(rad);
            float ry = tx * MathF.Sin(rad) + ty * MathF.Cos(rad);
            return new Vector2(rx + cx, ry + cy);
        }

        Vector2 p1 = Logic(new Vector2(cx - s, cy - s / 2));
        Vector2 p2 = Logic(new Vector2(cx, cy + s / 2));
        Vector2 p3 = Logic(new Vector2(cx + s, cy - s / 2));

        uint col = GetColor(c);
        _dl.AddLine(V(p1.X, p1.Y), V(p2.X, p2.Y), col, 1.5f);
        _dl.AddLine(V(p2.X, p2.Y), V(p3.X, p3.Y), col, 1.5f);
    }

    public void PushClip(float x, float y, float w, float h)
    {
        _dl.PushClipRect(V(x, y), V(x + w, y + h), true);
    }

    public void PopClip() => _dl.PopClipRect();

    public void FillRectGradient(float x, float y, float w, float h, RColor c1, RColor c2, bool vertical)
    {
        uint col1 = GetColor(c1);
        uint col2 = GetColor(c2);
        if (vertical)
            _dl.AddRectFilledMultiColor(V(x, y), V(x + w, y + h), col1, col1, col2, col2);
        else
            _dl.AddRectFilledMultiColor(V(x, y), V(x + w, y + h), col1, col2, col2, col1);
    }

    public void DrawHueBar(float x, float y, float w, float h)
    {
        for (int i = 0; i < 6; i++)
        {
            float t1 = i / 6.0f; float t2 = (i + 1) / 6.0f;
            ImGui.ColorConvertHSVtoRGB(t1, 1f, 1f, out float r1, out float g1, out float b1);
            ImGui.ColorConvertHSVtoRGB(t2, 1f, 1f, out float r2, out float g2, out float b2);
            uint c1 = GetColor(new RColor((int)(r1 * 255), (int)(g1 * 255), (int)(b1 * 255), 255));
            uint c2 = GetColor(new RColor((int)(r2 * 255), (int)(g2 * 255), (int)(b2 * 255), 255));
            float y1 = y + (h * t1); float y2 = y + (h * t2);
            _dl.AddRectFilledMultiColor(V(x, y1), V(x + w, y2), c1, c1, c2, c2);
        }
    }

    public void DrawPartialRect(float x, float y, float w, float h, RColor c, bool top, bool bottom, bool left, bool right)
    {
        uint col = GetColor(c);
        if (top) _dl.AddLine(V(x, y), V(x + w, y), col);
        if (bottom) _dl.AddLine(V(x, y + h), V(x + w, y + h), col);
        if (left) _dl.AddLine(V(x, y), V(x, y + h), col);
        if (right) _dl.AddLine(V(x + w, y), V(x + w, y + h), col);
    }
}