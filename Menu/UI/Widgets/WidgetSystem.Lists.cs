using palais.Menu.Core;

namespace palais.Menu.UI;

public partial class WidgetSystem
{
    public void ComboBox(string id, string label, int idx, Action<int> set, string[] items)
    {
        float x = _curX;
        float y = _curY;
        float w = _curW;
        float h = 22;

        _renderer.DrawText(label, x, y, CurrentTheme.TextDark);
        y += 18;

        float animHeight = _anim.Get(id + "_h");
        bool isClosed = animHeight <= 1f;
        bool isOpen = _activeComboID == id;

        _renderer.FillRect(x, y, w, h, new RColor(20, 20, 20, 255));
        _renderer.DrawPartialRect(x, y, w, h, CurrentTheme.Border, top: true, bottom: isClosed, left: true, right: true);

        string txt = (idx >= 0 && idx < items.Length) ? items[idx] : "select...";
        _renderer.DrawText(txt, x + 5, y + 2, CurrentTheme.TextLight);

        float arrowProgress = _anim.Lerp(id + "_arrow", isOpen ? 1f : 0f, 15f, _deltaTime);
        _renderer.DrawArrow(x + w - 16, y + (h - 8) / 2, 8f, arrowProgress * 180f, CurrentTheme.TextDark);

        if (_input.IsHovering(x, y, w, h) && _input.IsMouseClicked && _overlay == null && !_blockInput)
        {
            _activeComboID = id;
            _anim.Set(id + "_h", 0f);

            bool closing = false;
            bool firstFrame = true;

            _overlay = () =>
            {
                float py = y + h;
                float itemHeight = 20f;
                float maxHeight = items.Length * itemHeight;

                float targetH = closing ? 0f : maxHeight;
                float currentHeight = _anim.Lerp(id + "_h", targetH, 15f, _deltaTime);

                if (closing && currentHeight < 1f)
                {
                    _anim.Set(id + "_h", 0f);
                    _overlay = null;
                    _activeComboID = null;
                    return;
                }

                if (_input.IsMouseClicked && !firstFrame)
                {
                    bool inDropdown = _input.IsHovering(x, py, w, currentHeight);
                    bool inHeader = _input.IsHovering(x, y, w, h);
                    if (!inDropdown && !closing) closing = true;
                }

                if (currentHeight > 0.5f)
                {
                    _renderer.FillRect(x, py, w, currentHeight, CurrentTheme.PanelBg);
                    _renderer.DrawPartialRect(x, py, w, currentHeight, CurrentTheme.Border, top: false, bottom: true, left: true, right: true);
                }

                if (currentHeight > 1f)
                {
                    _renderer.PushClip(x, py, w, currentHeight);

                    for (int i = 0; i < items.Length; i++)
                    {
                        float iy = py + i * itemHeight;
                        float visibleDist = (py + currentHeight) - iy;
                        if (visibleDist <= 0) break;

                        float opacity = Math.Clamp(visibleDist / itemHeight, 0f, 1f);
                        if (opacity < 0.05f) continue;

                        bool hover = !closing && !firstFrame && _input.IsHovering(x, iy, w, itemHeight);

                        float a = _anim.Lerp(id + "_i" + i, hover ? 1f : 0f, 25f, _deltaTime);
                        if (a > 0.01f)
                        {
                            RColor bgCol = new RColor(35, 35, 35, (int)(a * 255 * opacity));
                            _renderer.FillRect(x + 1, iy, w - 2, itemHeight, bgCol);
                        }

                        if (hover && _input.IsMouseClicked)
                        {
                            set(i);
                            closing = true;
                        }

                        RColor col = (i == idx) ? CurrentTheme.Accent : (hover ? CurrentTheme.TextLight : CurrentTheme.TextDark);
                        col.A = (byte)(col.A * opacity);

                        _renderer.DrawText(items[i], x + 5, iy + 2, col);
                    }
                    _renderer.PopClip();
                }
                firstFrame = false;
            };
        }
        _curY += 45;
    }

    public void MultiComboBox(string id, string label, bool[] values, string[] items)
    {
        float x = _curX;
        float y = _curY;
        float w = _curW;
        float h = 22;

        _renderer.DrawText(label, x, y, CurrentTheme.TextDark);
        y += 18;

        float animHeight = _anim.Get(id + "_h");
        bool isClosed = animHeight <= 1f;
        bool isOpen = _activeComboID == id;

        string preview = GetMultiPreviewText(values, items);

        _renderer.FillRect(x, y, w, h, new RColor(20, 20, 20, 255));
        _renderer.DrawPartialRect(x, y, w, h, CurrentTheme.Border, top: true, bottom: isClosed, left: true, right: true);

        _renderer.DrawText(preview, x + 5, y + 3, CurrentTheme.TextLight);

        float arrowProgress = _anim.Lerp(id + "_arrow", isOpen ? 1f : 0f, 15f, _deltaTime);
        _renderer.DrawArrow(x + w - 16, y + (h - 8) / 2, 8f, arrowProgress * 180f, CurrentTheme.TextDark);

        if (_input.IsHovering(x, y, w, h) && _input.IsMouseClicked && _overlay == null && !_blockInput)
        {
            _activeComboID = id;
            _anim.Set(id + "_h", 0f);

            bool closing = false;
            bool firstFrame = true;

            _overlay = () =>
            {
                float py = y + h;
                float itemHeight = 20f;
                float maxHeight = items.Length * itemHeight;

                float targetH = closing ? 0f : maxHeight;
                float currentHeight = _anim.Lerp(id + "_h", targetH, 15f, _deltaTime);

                if (closing && currentHeight < 1f)
                {
                    _anim.Set(id + "_h", 0f);
                    _overlay = null;
                    _activeComboID = null;
                    return;
                }

                if (_input.IsMouseClicked && !firstFrame)
                {
                    bool inDropdown = _input.IsHovering(x, py, w, currentHeight);
                    bool inHeader = _input.IsHovering(x, y, w, h);
                    if (!inDropdown && !closing) closing = true;
                }

                if (currentHeight > 0.5f)
                {
                    _renderer.FillRect(x, py, w, currentHeight, CurrentTheme.PanelBg);
                    _renderer.DrawPartialRect(x, py, w, currentHeight, CurrentTheme.Border, top: false, bottom: true, left: true, right: true);
                }

                if (currentHeight > 1f)
                {
                    _renderer.PushClip(x, py, w, currentHeight);
                    for (int i = 0; i < items.Length; i++)
                    {
                        float iy = py + i * itemHeight;

                        float visibleDist = (py + currentHeight) - iy;
                        if (visibleDist <= 0) break;

                        float opacity = Math.Clamp(visibleDist / itemHeight, 0f, 1f);
                        if (opacity < 0.05f) continue;

                        bool hover = !closing && !firstFrame && _input.IsHovering(x, iy, w, itemHeight);

                        float hoverAlpha = _anim.Lerp(id + "_item_" + i, hover ? 1f : 0f, 25f, _deltaTime);
                        if (hoverAlpha > 0.01f)
                        {
                            RColor bgCol = new RColor(35, 35, 35, (int)(hoverAlpha * 255 * opacity));
                            _renderer.FillRect(x + 1, iy, w - 2, itemHeight, bgCol);
                        }

                        if (hover && _input.IsMouseClicked)
                        {
                            values[i] = !values[i];
                        }

                        RColor itemColor = values[i] ? CurrentTheme.Accent : (hover ? CurrentTheme.TextLight : CurrentTheme.TextDark);
                        itemColor.A = (byte)(itemColor.A * opacity);
                        _renderer.DrawText(items[i], x + 8, iy + 2, itemColor);

                        if (values[i])
                        {
                            RColor plusCol = CurrentTheme.Accent;
                            plusCol.A = (byte)(plusCol.A * opacity);
                            _renderer.DrawText("+", x + w - 18, iy + 2, plusCol);
                        }
                    }
                    _renderer.PopClip();
                }
                firstFrame = false;
            };
        }
        _curY += 45;
    }

    private string GetMultiPreviewText(bool[] values, string[] items)
    {
        int count = 0;
        string res = "";
        for (int i = 0; i < values.Length; i++)
        {
            if (values[i])
            {
                if (count > 0) res += ", ";
                res += items[i];
                count++;
            }
        }
        if (count == 0) return "none";
        if (count == items.Length) return "all";
        return res.Length > 25 ? res.Substring(0, 22).TrimEnd() + "..." : res;
    }

    public bool Selectable(string label, bool selected)
    {
        float x = _curX, y = _curY, w = _curW, h = 20;

        bool isHover = _input.IsHovering(x, y, w, h);
        bool isClicked = isHover && _input.IsMouseClicked && _overlay == null && !_blockInput;

        if (isHover)
        {
            _renderer.FillRect(x, y, w, h, new RColor(35, 35, 35, 255));
        }

        RColor textColor = selected ? new RColor((byte)CurrentTheme.Accent.R, (byte)CurrentTheme.Accent.G, (byte)CurrentTheme.Accent.B, (byte)255) : (isHover ? CurrentTheme.TextLight : CurrentTheme.TextDark);

        if (selected)
            _renderer.DrawTextBold(label, x + 5, y + 3, textColor);
        else
            _renderer.DrawText(label, x + 5, y + 3, textColor);

        _curY += h;
        return isClicked;
    }
}