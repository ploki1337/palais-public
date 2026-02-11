using palais.Menu.Core;

namespace palais.Menu.UI;

public partial class WidgetSystem
{
    public void Slider(string label, ref float val, float min, float max, string format = "0")
    {
        float x = _curX, y = _curY, h = 6;
        _renderer.DrawText(label, x, y, CurrentTheme.TextDark);

        string valStr = val.ToString(format);
        _renderer.DrawText(valStr, x + _curW - _renderer.MeasureText(valStr), y, CurrentTheme.TextLight);

        y += 18;
        bool hover = _input.IsHovering(x, y - 2, _curW, h + 4);

        if (hover && _input.IsMouseClicked && _overlay == null && !_blockInput)
            _activeItem = label;

        if (_input.IsMouseDown && _activeItem == label)
        {
            float clamped = Math.Max(min, Math.Min(max, min + ((_input.MousePos.X - x) / _curW) * (max - min)));
            val = clamped;
        }
        else if (!_input.IsMouseDown && _activeItem == label)
            _activeItem = null;

        _renderer.FillRect(x, y, _curW, h, new RColor(20, 20, 20, 255));
        _renderer.DrawRect(x, y, _curW, h, CurrentTheme.Border);

        float fill = (val - min) / (max - min);
        float animFill = _anim.Lerp(label + "v", fill, 18f, _deltaTime);

        if (animFill > 0)
            _renderer.FillRect(x + 1, y + 1, (_curW - 2) * animFill, h - 2, CurrentTheme.Accent);

        _curY += 35;
    }
}