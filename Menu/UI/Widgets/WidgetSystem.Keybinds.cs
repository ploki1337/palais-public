using palais.Menu.Core;

namespace palais.Menu.UI;

public partial class WidgetSystem
{
    private string? _bindingID = null;

    public void Keybind(string id, Keybind bind)
    {
        float width = 45f;
        float height = 14f;

        float x = _curX + _curW - width;
        float y = _curY - 22;

        if (y < _panelStartY) y = _curY;

        bool isHover = _input.IsHovering(x, y, width, height);
        bool isBinding = _bindingID == id;

        string display = isBinding ? "[...]" : $"[ {bind.GetName()} ]";
        if (bind.Mode == KeybindMode.Always) display = "[ always ]";
        if (bind.Mode == KeybindMode.Never) display = "[ never ]";

        float textW = _renderer.MeasureText(display);

        RColor textColor = (isHover || isBinding) ? CurrentTheme.TextLight : new RColor(90, 90, 90, 255);

        _renderer.DrawText(display, x + width - textW, y, textColor);

        if (isHover && _input.IsMouseClicked && _overlay == null && !_blockInput)
        {
            if (!isBinding) _bindingID = id;
        }

        if (isBinding)
        {
            if (_input.IsKeyClicked(27))
            {
                bind.Key = 0;
                _bindingID = null;
            }
            else
            {
                int pressed = _input.GetFirstPressedKey();
                if (pressed != 0)
                {
                    bind.Key = pressed;
                    _bindingID = null;
                }
            }
        }

        if (isHover && _input.IsRightMouseClicked && _overlay == null && !_blockInput)
        {
            _bindingID = null;
            OpenKeybindMenu(id, bind, x + width, y + height);
        }
    }

    private void OpenKeybindMenu(string id, Keybind bind, float startX, float startY)
    {
        float menuW = 70;
        float itemH = 18;
        string[] modes = { "always", "hold", "toggle", "never" };
        KeybindMode[] modeEnums = { KeybindMode.Always, KeybindMode.Hold, KeybindMode.Toggle, KeybindMode.Never };

        float menuH = modes.Length * itemH;

        if (startX + menuW > 800) startX -= menuW;

        _overlay = () =>
        {
            bool closing = false;

            _renderer.FillRect(startX, startY, menuW, menuH, CurrentTheme.PanelBg);
            _renderer.DrawRect(startX, startY, menuW, menuH, CurrentTheme.Border);

            if (_input.IsMouseClicked)
            {
                bool inside = _input.IsHovering(startX, startY, menuW, menuH);
                if (!inside) closing = true;
            }

            for (int i = 0; i < modes.Length; i++)
            {
                float iy = startY + (i * itemH);
                bool hover = _input.IsHovering(startX, iy, menuW, itemH);
                bool selected = bind.Mode == modeEnums[i];

                if (hover)
                    _renderer.FillRect(startX + 1, iy, menuW - 2, itemH, new RColor(35, 35, 35, 255));

                RColor textCol = selected ? CurrentTheme.Accent : (hover ? CurrentTheme.TextLight : CurrentTheme.TextDark);
                _renderer.DrawText(modes[i], startX + 5, iy + 2, textCol);

                if (hover && _input.IsMouseClicked)
                {
                    bind.Mode = modeEnums[i];
                    closing = true;
                }
            }
            if (closing) _overlay = null;
        };
    }
}