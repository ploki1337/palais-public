using ImGuiNET;
using palais.Core.Renderer;
using palais.Menu.Core;
using palais.Menu.UI;
using System.Numerics;

namespace palais.Menu;

public class CheatMenu
{
    private readonly IRenderer _renderer;
    private readonly IInputService _input;
    private readonly WidgetSystem _widgets;
    private readonly AnimationController _anim;

    public int ActiveTab = 0;
    private int _lastTab = -1;

    private const float Width = 800;
    private const float Height = 650;
    private const float HeaderHeight = 40.0f;
    private const float FooterHeight = 40.0f;

    private Vector2 _kbWindowPos = new Vector2(50, 50);
    private bool _kbDragging = false;
    private Vector2 _kbDragOffset;

    private static Keybind _aimKey = new Keybind(0, KeybindMode.Hold);
    private static Keybind _trigKey = new Keybind(0, KeybindMode.Hold);

    private readonly string[] _aimBonesNames = { "head", "neck", "chest", "stomach" };
    private readonly string[] _visCheckModes = { "occlusion", "animator" };
    private readonly string[] _healthModes = { "disabled", "solid", "gradient" };
    private readonly string[] _armorModes = { "disabled", "solid", "gradient" };

    public CheatMenu(IRenderer renderer, IInputService input, WidgetSystem widgets, AnimationController anim)
    {
        _renderer = renderer;
        _input = input;
        _widgets = widgets;
        _anim = anim;

        _aimKey.Key = Config.Aimbot.Key;
        _aimKey.Mode = Config.Aimbot.Mode;

        _trigKey.Key = Config.Trigger.Key;
        _trigKey.Mode = Config.Trigger.Mode;
    }

    public void RenderMenu(float deltaTime)
    {
        var theme = _widgets.CurrentTheme;

        _renderer.FillRect(0, 0, Width, Height, theme.MainBg);

        float lineY = HeaderHeight;
        _renderer.DrawGradientLine(10, lineY, Width - 20, theme.Accent);
        _renderer.DrawTextBoldCentered("palais.lol", Width / 2, (HeaderHeight / 2) - 5, RColor.White);

        if (_lastTab != ActiveTab)
        {
            _anim.Set("content_anim", 0f);
            _lastTab = ActiveTab;
        }

        float factor = _anim.Lerp("content_anim", 1.0f, 10f, deltaTime);
        float yOffset = (1.0f - factor) * 15f;

        _renderer.PushOpacity(factor, 0, HeaderHeight, Width, Height - HeaderHeight - FooterHeight);

        if (ActiveTab == 0) DrawCombat(yOffset);
        else if (ActiveTab == 1) DrawVisuals(yOffset);
        else if (ActiveTab == 2) DrawMisc(yOffset);

        _renderer.PopOpacity();

        DrawTabs(deltaTime);
        _renderer.DrawRect(0, 0, Width, Height, theme.Border);

        Config.Aimbot.Key = _aimKey.Key;
        Config.Aimbot.Mode = _aimKey.Mode;

        Config.Trigger.Key = _trigKey.Key;
        Config.Trigger.Mode = _trigKey.Mode;
    }

    public void RenderOverlay(float dt, bool isMenuOpen)
    {
        Vector2 oldRend = _renderer.GetOffset();
        Vector2 oldInput = _input.GetOffset();
        _renderer.SetOffset(Vector2.Zero);
        _input.SetOffset(Vector2.Zero);

        DrawKeybindList(dt, isMenuOpen);

        _renderer.SetOffset(oldRend);
        _input.SetOffset(oldInput);
    }

    private void DrawKeybindList(float dt, bool isMenuOpen)
    {
        var io = ImGui.GetIO();
        float screenW = io.DisplaySize.X;
        float screenH = io.DisplaySize.Y;

        var activeBinds = new List<(string Name, string Mode, bool Active)>();

        if (Config.Aimbot.Enabled && Config.Aimbot.Mode != KeybindMode.Never)
        {
            bool isActive = palais.Core.Input.IsBindActive(Config.Aimbot.Key, Config.Aimbot.Mode);
            if (isMenuOpen || isActive)
            {
                activeBinds.Add(("aimbot", GetModeString(Config.Aimbot.Mode), isActive));
            }
        }

        if (Config.Trigger.Enabled && Config.Trigger.Mode != KeybindMode.Never)
        {
            bool isActive = palais.Core.Input.IsBindActive(Config.Trigger.Key, Config.Trigger.Mode);
            if (isMenuOpen || isActive)
            {
                activeBinds.Add(("triggerbot", GetModeString(Config.Trigger.Mode), isActive));
            }
        }

        float targetAlpha = activeBinds.Count > 0 ? 1.0f : 0.0f;
        float alpha = _anim.Lerp("keybind_list_alpha", targetAlpha, 10f, dt);

        if (alpha < 0.01f)
        {
            _kbDragging = false;
            return;
        }

        float width = 180;
        float headerH = 25;
        float itemH = 18;
        float padding = 5;
        float contentHeight = (activeBinds.Count * itemH) + (padding * 2);
        float totalHeight = headerH + contentHeight;

        if (_kbWindowPos.X < 0 || _kbWindowPos.X > screenW - 20) _kbWindowPos.X = 50;
        if (_kbWindowPos.Y < 0 || _kbWindowPos.Y > screenH - 20) _kbWindowPos.Y = 50;

        if (isMenuOpen)
        {
            bool hoveringHeader = _input.IsHovering(_kbWindowPos.X, _kbWindowPos.Y, width, headerH);

            if (hoveringHeader && _input.IsMouseClicked)
            {
                _kbDragging = true;
                _kbDragOffset = _input.MousePos - _kbWindowPos;
            }

            if (_kbDragging)
            {
                if (_input.IsMouseDown)
                    _kbWindowPos = _input.MousePos - _kbDragOffset;
                else
                    _kbDragging = false;
            }
        }
        else
        {
            _kbDragging = false;
        }

        float x = _kbWindowPos.X;
        float y = _kbWindowPos.Y;

        _renderer.PushOpacity(alpha, x, y, width, totalHeight);
        var theme = _widgets.CurrentTheme;

        _renderer.FillRect(x, y, width, totalHeight, theme.MainBg);
        _renderer.DrawRect(x, y, width, totalHeight, theme.Border);

        _renderer.FillRect(x, y, width, headerH, theme.PanelBg);
        _renderer.DrawGradientLine(x + 5, y + headerH, width - 10, theme.Accent);
        _renderer.DrawTextBoldCentered("keybinds", x + width / 2, y + 4, RColor.White);

        float currentY = y + headerH + padding;
        foreach (var item in activeBinds)
        {
            RColor nameColor = item.Active ? theme.TextLight : theme.TextDark;
            RColor modeColor = item.Active ? theme.Accent : theme.TextDark;

            _renderer.DrawText(item.Name, x + 10, currentY, nameColor);
            float modeW = _renderer.MeasureText(item.Mode);
            _renderer.DrawText(item.Mode, x + width - 10 - modeW, currentY, modeColor);

            currentY += itemH;
        }

        _renderer.PopOpacity();
    }

    private string GetModeString(KeybindMode mode)
    {
        return mode switch
        {
            KeybindMode.Always => "[always]",
            KeybindMode.Hold => "[hold]",
            KeybindMode.Toggle => "[toggle]",
            _ => ""
        };
    }

    private void DrawCombat(float offset)
    {
        float marginTop = HeaderHeight + 25 + offset;
        float marginBottom = FooterHeight + 20;
        float sideMargin = 15;
        float innerGap = 15;
        float totalPanelHeight = Height - marginTop - marginBottom;
        float columnWidth = (Width - (sideMargin * 2) - innerGap) / 2;
        float col1_x = sideMargin;
        float col2_x = sideMargin + columnWidth + innerGap;

        _widgets.BeginPanel("aimbot", col1_x, marginTop, columnWidth, totalPanelHeight);

        _widgets.Checkbox("enable aimbot", ref Config.Aimbot.Enabled);
        _widgets.Keybind("aim_bind", _aimKey);

        int currentVisMode = (int)Config.Aimbot.VisibilityMode;
        _widgets.ComboBox("aim_vis", "visible check", currentVisMode, (i) => Config.Aimbot.VisibilityMode = (VisibleCheckMode)i, _visCheckModes);

        _widgets.Checkbox("draw fov", ref Config.Aimbot.DrawFov);

        _widgets.Slider("fov", ref Config.Aimbot.Fov, 10f, 400f, "0");
        _widgets.Slider("smooth", ref Config.Aimbot.Smooth, 1f, 10f, "0");

        _widgets.MultiComboBox("aim_bones", "hitboxes", Config.Aimbot.TargetBones, _aimBonesNames);

        _widgets.EndPanel();

        _widgets.BeginPanel("triggerbot", col2_x, marginTop, columnWidth, totalPanelHeight);

        _widgets.Checkbox("enable trigger", ref Config.Trigger.Enabled);
        _widgets.Keybind("trig_bind", _trigKey);

        int currentTrigVisMode = (int)Config.Trigger.VisibilityMode;
        _widgets.ComboBox("trig_vis", "visible check", currentTrigVisMode, (i) => Config.Trigger.VisibilityMode = (VisibleCheckMode)i, _visCheckModes);

        float delay = (float)Config.Trigger.Delay;
        _widgets.Slider("delay (ms)", ref delay, 0f, 100f, "0");
        Config.Trigger.Delay = (int)delay;

        _widgets.EndPanel();
    }

    private void DrawVisuals(float offset)
    {
        float marginTop = HeaderHeight + 25 + offset;
        float totalPanelHeight = Height - marginTop - (FooterHeight + 20);
        float columnWidth = (Width - 45) / 2;
        float col2_x = 30 + columnWidth;

        _widgets.BeginPanel("esp", 15, marginTop, columnWidth, totalPanelHeight);

        _widgets.Checkbox("box", ref Config.EspBox);
        _widgets.ColorPicker("c_box", ToRColor(Config.ColorBox), c => Config.ColorBox = ToSysColor(c));

        _widgets.Checkbox("skeleton", ref Config.EspSkeleton);
        _widgets.ColorPicker("c_skel", ToRColor(Config.ColorSkeleton), c => Config.ColorSkeleton = ToSysColor(c));

        _widgets.Checkbox("name", ref Config.EspName);
        _widgets.ColorPicker("c_name", ToRColor(Config.ColorName), c => Config.ColorName = ToSysColor(c));

        if (Config.EspName)
        {
            _widgets.Checkbox("avatar", ref Config.EspAvatar);
        }

        _widgets.Checkbox("weapon", ref Config.EspWeapon);
        _widgets.ColorPicker("c_weap", ToRColor(Config.ColorWeapon), c => Config.ColorWeapon = ToSysColor(c));

        int curHealthMode = (int)Config.HealthMode;
        _widgets.ComboBox("hp_mode", "health bar", curHealthMode, (i) => Config.HealthMode = (HealthBarMode)i, _healthModes);

        if (Config.HealthMode != HealthBarMode.Disabled)
        {
            _widgets.Label("primary color");
            _widgets.ColorPicker("c_hp1", ToRColor(Config.HealthColor1), c => Config.HealthColor1 = ToSysColor(c));

            if (Config.HealthMode == HealthBarMode.Gradient)
            {
                _widgets.Label("secondary color");
                _widgets.ColorPicker("c_hp2", ToRColor(Config.HealthColor2), c => Config.HealthColor2 = ToSysColor(c));
            }
        }

        int curArmorMode = (int)Config.ArmorMode;
        _widgets.ComboBox("ar_mode", "armor bar", curArmorMode, (i) => Config.ArmorMode = (ArmorBarMode)i, _armorModes);

        if (Config.ArmorMode != ArmorBarMode.Disabled)
        {
            _widgets.Label("primary color");
            _widgets.ColorPicker("c_ar1", ToRColor(Config.ArmorColor1), c => Config.ArmorColor1 = ToSysColor(c));

            if (Config.ArmorMode == ArmorBarMode.Gradient)
            {
                _widgets.Label("secondary color");
                _widgets.ColorPicker("c_ar2", ToRColor(Config.ArmorColor2), c => Config.ArmorColor2 = ToSysColor(c));
            }
        }

        _widgets.EndPanel();

        _widgets.BeginPanel("world", col2_x, marginTop, columnWidth, totalPanelHeight);

        _widgets.Checkbox("dropped weapons", ref Config.EspDroppedWeapons);
        _widgets.ColorPicker("c_drop", ToRColor(Config.ColorDrop), c => Config.ColorDrop = ToSysColor(c));

        if (Config.EspDroppedWeapons)
        {
            _widgets.Checkbox("ammo count", ref Config.EspWorldWeaponAmmo);
            _widgets.ColorPicker("c_drop_ammo", ToRColor(Config.ColorDropAmmo), c => Config.ColorDropAmmo = ToSysColor(c));
        }

        _widgets.EndPanel();
    }

    private void DrawMisc(float offset)
    {
        float marginTop = HeaderHeight + 25 + offset;
        float columnWidth = Width - 30;

        _widgets.BeginPanel("settings", 15, marginTop, columnWidth, Height - marginTop - 60);
        _widgets.Label("menu accent", RColor.White);
        _widgets.ColorPicker("theme_accent", _widgets.CurrentTheme.Accent, c => _widgets.CurrentTheme.Accent = c);

        _widgets.EndPanel();
    }

    private void DrawTabs(float dt)
    {
        float lineY = Height - FooterHeight;
        var theme = _widgets.CurrentTheme;

        _renderer.FillRect(0, lineY, Width, FooterHeight, new RColor(12, 12, 12, 255));
        _renderer.DrawGradientLine(10, lineY, Width - 20, theme.Accent);

        string[] names = { "combat", "visuals", "misc" };
        float padding = 40.0f;
        float totalWidth = 0;
        foreach (var n in names) totalWidth += _renderer.MeasureText(n);
        totalWidth += padding * (names.Length - 1);
        float startX = (Width - totalWidth) / 2.0f;

        for (int i = 0; i < names.Length; i++)
        {
            float textW = _renderer.MeasureText(names[i]);
            bool isHover = _input.IsHovering(startX - 10, lineY, textW + 20, FooterHeight);
            if (isHover && _input.IsMouseClicked) ActiveTab = i;

            float focus = _anim.Lerp("tab_focus_" + i, ActiveTab == i ? 1.0f : 0.0f, 15f, dt);

            RColor c = isHover ? theme.TextLight : theme.TextDark;
            byte r = (byte)(c.R + (255 - c.R) * focus);
            byte g = (byte)(c.G + (255 - c.G) * focus);
            byte b = (byte)(c.B + (255 - c.B) * focus);

            _renderer.DrawText(names[i], (int)startX, (int)(lineY + FooterHeight / 2 - 8), new RColor((byte)r, (byte)g, (byte)b, (byte)255));

            if (focus > 0.01f)
                _renderer.FillRect(startX + textW / 2 - (textW + 10) * focus / 2, lineY + FooterHeight / 2 + 10, (textW + 10) * focus, 1, theme.Accent);

            startX += textW + padding;
        }
    }

    private RColor ToRColor(Color c) => new RColor(c.R, c.G, c.B, c.A);
    private Color ToSysColor(RColor c) => Color.FromArgb(c.A, c.R, c.G, c.B);
}