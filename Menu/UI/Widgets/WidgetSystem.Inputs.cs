using ImGuiNET;
using palais.Menu.Core;

namespace palais.Menu.UI;

public partial class WidgetSystem
{
    public void TextBox(string id, string label, ref string text, int maxLength = 256)
    {
        if (text == null) text = "";
        float x = _curX, y = _curY, h = 24;
        float w = _curW;

        _renderer.DrawText(label, x, y, CurrentTheme.TextDark);
        y += 18;

        bool isHover = _input.IsHovering(x, y, w, h);
        bool isFocused = _activeTextboxID == id;

        if (_input.IsMouseClicked)
        {
            if (isHover && _overlay == null && !_blockInput)
            {
                if (!isFocused)
                {
                    _activeTextboxID = id;
                    _cursorPos = text.Length;
                    _selectionStart = _selectionEnd = _cursorPos;
                }
                else
                {
                    _cursorPos = GetCharIndexAtMouse(text, x + 5 - _textScroll);
                    _selectionStart = _selectionEnd = _cursorPos;
                }
            }
            else if (isFocused) _activeTextboxID = null;
        }

        if (isFocused && _input.IsMouseDown && isHover)
            _selectionEnd = _cursorPos = GetCharIndexAtMouse(text, x + 5 - _textScroll);

        if (isFocused) HandleKeyboardInput(ref text, maxLength);

        float logicalCursorX = _renderer.MeasureText(text.Substring(0, Math.Min(_cursorPos, text.Length)));

        float visibleWidth = w - 15;
        float targetScroll = _textScroll;
        if (logicalCursorX - _textScroll > visibleWidth) targetScroll = logicalCursorX - visibleWidth;
        if (logicalCursorX - _textScroll < 0) targetScroll = logicalCursorX;

        _textScroll = _anim.Lerp(id + "_scroll", targetScroll, 15f, _deltaTime);

        float visualCaretX = _anim.Lerp(id + "_caret_pos", logicalCursorX, 25f, _deltaTime);

        _renderer.FillRect(x, y, w, h, new RColor(20, 20, 20, 255));

        float focusAnim = _anim.Lerp(id + "_border", isFocused ? 1f : 0f, 10f, _deltaTime);
        _renderer.DrawRect(x, y, w, h, CurrentTheme.Border);

        _renderer.PushClip(x + 1, y + 1, w - 2, h - 2);
        float textStartX = x + 5 - _textScroll;

        if (_selectionStart != _selectionEnd)
        {
            int min = Math.Min(_selectionStart, _selectionEnd);
            int max = Math.Max(_selectionStart, _selectionEnd);
            float selX = _renderer.MeasureText(text.Substring(0, min));
            float selW = _renderer.MeasureText(text.Substring(min, max - min));
            _renderer.FillRect(textStartX + selX, y + 4, selW, 14, new RColor(0, 120, 215, 120));
        }

        _renderer.DrawText(text, textStartX, y + 4, RColor.White);

        if (isFocused)
        {
            float caretAlpha = (float)(Math.Sin(_totalTime * 6.0) * 0.5 + 0.5);
            RColor caretColor = RColor.White;
            caretColor.A = (byte)(caretAlpha * 255);
            _renderer.FillRect(textStartX + visualCaretX, y + 5, 1, 14, caretColor);
        }

        _renderer.PopClip();
        _curY += 45;
    }

    private void HandleKeyboardInput(ref string text, int maxLength)
    {
        bool ctrl = ImGui.GetIO().KeyCtrl;
        bool shift = ImGui.GetIO().KeyShift;

        foreach (var c in _input.InputBuffer)
        {
            if (!char.IsControl(c) && text.Length < maxLength)
            {
                DeleteSelection(ref text);
                text = text.Insert(_cursorPos, c.ToString());
                _cursorPos++;
                _selectionStart = _selectionEnd = _cursorPos;
            }
        }

        ImGuiKey[] navKeys = { ImGuiKey.LeftArrow, ImGuiKey.RightArrow, ImGuiKey.Backspace, ImGuiKey.Delete, ImGuiKey.Home, ImGuiKey.End, ImGuiKey.A, ImGuiKey.C, ImGuiKey.V, ImGuiKey.X };
        foreach (var key in navKeys)
        {
            if (_input.IsKeyPressed(key))
            {
                _lastKey = key; _lastKeyPressTime = _totalTime;
                ProcessKey(key, ref text, ctrl, shift);
            }
            else if (_input.IsKeyDown(key) && _lastKey == key && (_totalTime - _lastKeyPressTime > RepeatDelay))
            {
                _lastKeyPressTime += RepeatRate;
                ProcessKey(key, ref text, ctrl, shift);
            }
        }
    }

    private void ProcessKey(ImGuiKey key, ref string text, bool ctrl, bool shift)
    {
        switch (key)
        {
            case ImGuiKey.LeftArrow:
                if (_cursorPos > 0) _cursorPos--;
                if (!shift) _selectionStart = _cursorPos;
                _selectionEnd = _cursorPos;
                break;
            case ImGuiKey.RightArrow:
                if (_cursorPos < text.Length) _cursorPos++;
                if (!shift) _selectionStart = _cursorPos;
                _selectionEnd = _cursorPos;
                break;
            case ImGuiKey.Backspace:
                if (_selectionStart != _selectionEnd) DeleteSelection(ref text);
                else if (_cursorPos > 0) { text = text.Remove(_cursorPos - 1, 1); _cursorPos--; _selectionStart = _selectionEnd = _cursorPos; }
                break;
            case ImGuiKey.Delete:
                if (_selectionStart != _selectionEnd) DeleteSelection(ref text);
                else if (_cursorPos < text.Length) text = text.Remove(_cursorPos, 1);
                break;
            case ImGuiKey.V:
                if (ctrl)
                {
                    string cb = ImGui.GetClipboardText();
                    if (!string.IsNullOrEmpty(cb))
                    {
                        DeleteSelection(ref text);
                        string p = cb.Replace("\r", "").Replace("\n", "");
                        text = text.Insert(_cursorPos, p);
                        _cursorPos += p.Length; _selectionStart = _selectionEnd = _cursorPos;
                    }
                }
                break;
            case ImGuiKey.C:
                if (ctrl && _selectionStart != _selectionEnd)
                {
                    int min = Math.Min(_selectionStart, _selectionEnd), max = Math.Max(_selectionStart, _selectionEnd);
                    ImGui.SetClipboardText(text.Substring(min, max - min));
                }
                break;
            case ImGuiKey.A:
                if (ctrl) { _selectionStart = 0; _selectionEnd = _cursorPos = text.Length; }
                break;
        }
    }

    private void DeleteSelection(ref string text)
    {
        if (_selectionStart == _selectionEnd) return;
        int min = Math.Min(_selectionStart, _selectionEnd), max = Math.Max(_selectionStart, _selectionEnd);
        text = text.Remove(min, max - min);
        _cursorPos = _selectionStart = _selectionEnd = min;
    }

    private int GetCharIndexAtMouse(string text, float mouseX)
    {
        if (mouseX <= 0) return 0;
        float cur = 0;
        for (int i = 0; i < text.Length; i++)
        {
            float w = _renderer.MeasureText(text[i].ToString());
            if (mouseX < cur + w / 2) return i;
            cur += w;
        }
        return text.Length;
    }
}