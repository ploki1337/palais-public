using System.Numerics;
using palais.Menu.Core;

namespace palais.Menu.UI;

public partial class WidgetSystem
{
    public void Label(string text, RColor? color = null)
    {
        _renderer.DrawText(text, _curX, _curY, color ?? CurrentTheme.TextLight);
        _curY += 20;
    }

    public void BeginPanel(string title, float x, float y, float w, float h)
    {
        _currentPanelID = title;
        float headerHeight = 24.0f;

        _renderer.FillRect(x, y, w, h, CurrentTheme.PanelBg);
        RColor glowColor = new RColor(CurrentTheme.Accent.R, CurrentTheme.Accent.G, CurrentTheme.Accent.B, (byte)80);
        _renderer.FillRectGradient(x + 1, y + 1, w - 2, headerHeight, glowColor, new RColor(0, 0, 0, 0), false);
        _renderer.FillRect(x + 1, y + headerHeight, w - 2, 1, CurrentTheme.Border);
        _renderer.DrawRect(x, y, w, h, CurrentTheme.Border);
        _renderer.DrawTextBold(title, (int)(x + 10), (int)(y + (headerHeight / 2) - 6), RColor.White);

        _panelStartY = y + headerHeight + 10;
        _panelMaxHeight = h - headerHeight - 15;
        _curX = x + 15;
        _curW = w - 30;

        if (!_scrollStates.ContainsKey(_currentPanelID)) _scrollStates[_currentPanelID] = 0f;
        if (!_contentHeights.ContainsKey(_currentPanelID)) _contentHeights[_currentPanelID] = 0f;

        if (_input.IsHovering(x, y, w, h))
        {
            float scrollAmount = (_input.MouseWheelDelta / 120f) * 100f;
            if (Math.Abs(scrollAmount) > 0.1f)
            {
                _scrollStates[_currentPanelID] -= scrollAmount;
            }
        }

        float maxScroll = Math.Max(0, _contentHeights[_currentPanelID] - _panelMaxHeight);
        float targetScroll = Math.Max(0, Math.Min(_scrollStates[_currentPanelID], maxScroll));

        _scrollStates[_currentPanelID] = _anim.Lerp(_currentPanelID + "_scroll", targetScroll, 15f, _deltaTime);
        _curY = _panelStartY - _scrollStates[_currentPanelID];

        _renderer.PushClip(x + 1, _panelStartY, w - 2, _panelMaxHeight);
    }

    public void Checkbox(string label, ref bool value)
    {
        float size = 12, x = _curX, y = _curY;
        float textW = _renderer.MeasureText(label);
        bool hover = _input.IsHovering(x, y, size + 10 + textW, size + 4);

        if (hover && _input.IsMouseClicked && _overlay == null && !_blockInput)
            value = !value;

        float anim = _anim.Lerp(label, value ? 1f : 0f, 10f, _deltaTime);

        _renderer.FillRect(x, y + 2, size, size, new RColor(25, 25, 25, 255));
        _renderer.DrawRect(x, y + 2, size, size, CurrentTheme.Border);

        if (anim > 0.01f)
        {
            RColor color = CurrentTheme.Accent;
            color.A = (byte)(anim * 255);
            _renderer.FillRect(x + 2, y + 4, size - 4, size - 4, color);
        }

        _renderer.DrawText(label, x + size + 8, y, value ? CurrentTheme.TextLight : CurrentTheme.TextDark);
        _curY += 22;
    }

    public bool Button(string text)
    {
        float x = _curX, y = _curY, w = _curW, h = 25;
        bool isHover = _input.IsHovering(x, y, w, h);
        bool isClicked = isHover && _input.IsMouseClicked && _overlay == null && !_blockInput;
        bool isHeld = isHover && _input.IsMouseDown && _overlay == null && !_blockInput;

        float hoverAnim = _anim.Lerp(text + "_btn_hover", isHover ? 1f : 0f, 10f, _deltaTime);

        float lr = 20 + (10 * hoverAnim);
        RColor colIdle = new RColor(20, 20, 20, 255);

        RColor finalColor = isHeld ? new RColor(15, 15, 15, 255) : new RColor((int)lr, (int)lr, (int)lr, 255);

        _renderer.FillRect(x, y, w, h, finalColor);
        _renderer.DrawRect(x, y, w, h, CurrentTheme.Border);
        _renderer.DrawTextCentered(text, x + w / 2, y + 6, isHover ? RColor.White : CurrentTheme.TextLight);

        _curY += h + 10;
        return isClicked;
    }

    public void EndPanel()
    {
        if (_currentPanelID == null) return;

        _renderer.PopClip();

        float totalHeight = (_curY + _scrollStates[_currentPanelID]) - _panelStartY;
        _contentHeights[_currentPanelID] = totalHeight;

        if (totalHeight > _panelMaxHeight)
        {
            float barWidth = 4;
            float barX = (_curX + _curW + 15) - barWidth - 4;
            float barY = _panelStartY;
            float barH = _panelMaxHeight;

            float viewRatio = _panelMaxHeight / totalHeight;
            float thumbH = Math.Max(20f, barH * viewRatio);
            float maxScroll = totalHeight - _panelMaxHeight;

            float scrollPercent = _scrollStates[_currentPanelID] / maxScroll;
            float thumbY = barY + (barH - thumbH) * scrollPercent;

            string scrollID = _currentPanelID + "_scrollbar";
            bool isHover = _input.IsHovering(barX - 5, barY, barWidth + 10, barH);

            if (isHover && _input.IsMouseClicked) _activeItem = scrollID;

            if (_activeItem == scrollID)
            {
                if (_input.IsMouseDown)
                {
                    float relativeMouseY = _input.MousePos.Y - barY;
                    float newPercent = (relativeMouseY - (thumbH / 2)) / (barH - thumbH);
                    _scrollStates[_currentPanelID] = Math.Max(0, Math.Min(newPercent * maxScroll, maxScroll));
                }
                else
                {
                    _activeItem = null;
                }
            }

            _renderer.FillRect(barX, barY, barWidth, barH, new RColor(30, 30, 30, 80));

            float isScrolling = (Math.Abs(_input.MouseWheelDelta) > 0 || _activeItem == scrollID) ? 1f : 0f;
            float barAlpha = _anim.Lerp(scrollID + "_alpha", (isHover || isScrolling > 0) ? 1f : 0.4f, 10f, _deltaTime);

            RColor thumbColor = (_activeItem == scrollID) ? RColor.White : CurrentTheme.Accent;
            thumbColor.A = (byte)(barAlpha * 255);

            _renderer.FillRect(barX, thumbY, barWidth, thumbH, thumbColor);
        }
        _currentPanelID = null;
    }
}