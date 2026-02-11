using System.Numerics;
using palais.Menu.Graphics;
using palais.Menu.Core;

namespace palais.Menu.UI;

public partial class WidgetSystem
{
    public void ColorPicker(string id, RColor currentColor, Action<RColor> onUpdate)
    {
        float w = 22, h = 11;
        float x = _curX + _curW - w, y = _curY - 20;

        _renderer.FillRect(x, y, w, h, currentColor);
        _renderer.DrawRect(x, y, w, h, RColor.Black);

        if (_input.IsHovering(x, y, w, h) && _input.IsMouseClicked && _overlay == null && !_blockInput)
        {
            float hVal, sVal, vVal;
            ColorUtil.ColorToHSV(currentColor, out hVal, out sVal, out vVal);
            float aVal = currentColor.A / 255.0f;

            _anim.Set(id + "_fade", 0f);
            bool closing = false;
            bool firstFrame = true;

            _overlay = () =>
            {
                float pSize = 150, barSize = 12, pad = 10;
                float alphaBarWidth = pSize + pad + barSize;
                float winW = pad + pSize + pad + barSize + pad;
                float winH = pad + pSize + pad + barSize + pad;

                float winX = x + 25;
                float winY = y;

                if (winX + winW > 800) winX = x - winW - 5;
                if (winY + winH > 650) winY = 650 - winH - 10;
                if (winY < 0) winY = 10;

                float targetAnim = closing ? 0f : 1f;
                float anim = _anim.Lerp(id + "_fade", targetAnim, 15f, _deltaTime);

                if (closing && anim < 0.01f)
                {
                    _overlay = null;
                    _activePickerID = -1;
                    return;
                }

                if (_input.IsMouseClicked && !closing && !firstFrame)
                {
                    bool onWindow = _input.IsHovering(winX, winY, winW, winH);
                    bool onButton = _input.IsHovering(x, y, w, h);
                    if (!onWindow || onButton) closing = true;
                }

                bool canInteract = !closing && !firstFrame && anim > 0.5f;

                int iWinX = (int)winX;
                int iWinY = (int)winY;
                int iPSize = (int)pSize;
                int iBarSize = (int)barSize;
                int iPad = (int)pad;
                int iAlphaBarWidth = (int)alphaBarWidth;

                int pickerX = iWinX + iPad;
                int pickerY = iWinY + iPad;
                int hueX = pickerX + iPSize + iPad;
                int hueY = pickerY;
                int alphaX = pickerX;
                int alphaY = pickerY + iPSize + iPad;

                if (canInteract && _input.IsMouseDown)
                {
                    if (_activePickerID == -1)
                    {
                        if (_input.IsHovering(pickerX, pickerY, iPSize, iPSize)) _activePickerID = 0;
                        else if (_input.IsHovering(hueX, hueY, iBarSize, iPSize)) _activePickerID = 1;
                        else if (_input.IsHovering(alphaX, alphaY, iAlphaBarWidth, iBarSize)) _activePickerID = 2;
                    }

                    if (_activePickerID != -1)
                    {
                        Vector2 m = _input.MousePos;
                        switch (_activePickerID)
                        {
                            case 0:
                                sVal = Math.Clamp((m.X - pickerX) / (float)iPSize, 0f, 1f);
                                vVal = 1.0f - Math.Clamp((m.Y - pickerY) / (float)iPSize, 0f, 1f);
                                break;
                            case 1:
                                hVal = Math.Clamp((m.Y - hueY) / (float)iPSize, 0f, 1f);
                                break;
                            case 2:
                                aVal = Math.Clamp((m.X - alphaX) / (float)iAlphaBarWidth, 0f, 1f);
                                break;
                        }
                        onUpdate(ColorUtil.HSVToColor(hVal, sVal, vVal, aVal));
                    }
                }
                if (!_input.IsMouseDown || closing) _activePickerID = -1;

                _renderer.PushOpacity(anim, iWinX, iWinY, winW, winH);

                _renderer.FillRect(iWinX, iWinY, winW, winH, CurrentTheme.PanelBg);
                _renderer.DrawRect(iWinX, iWinY, winW, winH, CurrentTheme.Border);

                float moveSpeed = 15f;

                _renderer.FillRect(pickerX - 1, pickerY - 1, iPSize + 2, iPSize + 2, RColor.Black);
                _renderer.DrawPickerBox(pickerX, pickerY, iPSize, iPSize, ColorUtil.HSVToColor(hVal, 1, 1));

                float cPX = _anim.Lerp(id + "px", pickerX + (sVal * iPSize), moveSpeed, _deltaTime);
                float cPY = _anim.Lerp(id + "py", pickerY + ((1 - vVal) * iPSize), moveSpeed, _deltaTime);

                _renderer.DrawRect(cPX - 3, cPY - 3, 7, 7, RColor.Black);
                _renderer.DrawRect(cPX - 2, cPY - 2, 5, 5, RColor.White);

                _renderer.FillRect(hueX - 1, hueY - 1, iBarSize + 2, iPSize + 2, RColor.Black);
                _renderer.DrawHueBar(hueX, hueY, iBarSize, iPSize);

                float cHY = _anim.Lerp(id + "h", hueY + (hVal * iPSize), moveSpeed, _deltaTime);
                _renderer.FillRect(hueX - 1, cHY - 1, iBarSize + 2, 3, RColor.White);
                _renderer.DrawRect(hueX - 1, cHY - 1, iBarSize + 2, 3, RColor.Black);

                _renderer.FillRect(alphaX - 1, alphaY - 1, iAlphaBarWidth + 2, iBarSize + 2, RColor.Black);
                _renderer.FillRectGradient(alphaX, alphaY, iAlphaBarWidth, iBarSize, RColor.Black, RColor.White, false);

                float cAX = _anim.Lerp(id + "a", alphaX + (aVal * iAlphaBarWidth), moveSpeed, _deltaTime);
                _renderer.FillRect(cAX - 1, alphaY - 1, 3, iBarSize + 2, RColor.White);
                _renderer.DrawRect(cAX - 1, alphaY - 1, 3, iBarSize + 2, RColor.Black);

                _renderer.PopOpacity();

                firstFrame = false;
            };
        }
    }
}