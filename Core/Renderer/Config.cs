using palais.Menu.Core;

namespace palais.Core.Renderer;

public enum VisibleCheckMode
{
    Occlusion = 0,
    Animator = 1
}

public enum HealthBarMode
{
    Disabled = 0,
    Solid = 1,
    Gradient = 2,
}

public enum ArmorBarMode
{
    Disabled = 0,
    Solid = 1,
    Gradient = 2
}

public static class Config
{
    public static bool SafeMode = true;

    public static bool EspBox = false;
    public static Color ColorBox = Color.White;

    public static bool EspSkeleton = false;
    public static Color ColorSkeleton = Color.White;

    public static bool EspName = false;
    public static bool EspAvatar = false;
    public static Color ColorName = Color.White;

    public static bool EspWeapon = false;
    public static Color ColorWeapon = Color.White;

    public static HealthBarMode HealthMode = HealthBarMode.Disabled;
    public static Color HealthColor1 = Color.LimeGreen;
    public static Color HealthColor2 = Color.Red;

    public static ArmorBarMode ArmorMode = ArmorBarMode.Disabled;
    public static Color ArmorColor1 = Color.FromArgb(255, 70, 150, 255);
    public static Color ArmorColor2 = Color.White;

    public static bool EspDroppedWeapons = false;
    public static Color ColorDrop = Color.White;

    public static bool EspWorldWeaponAmmo = false;
    public static Color ColorDropAmmo = Color.FromArgb(255, 60, 145, 255);

    public static class Aimbot
    {
        public static bool Enabled = false;

        public static VisibleCheckMode VisibilityMode = VisibleCheckMode.Occlusion;

        public static bool DrawFov = true;
        public static float Fov = 100.0f;
        public static float Smooth = 5.0f;

        public static bool[] TargetBones = { true, false, false, false };

        public static bool OnKey = true;
        public static int Key = 0x06;
        public static KeybindMode Mode = KeybindMode.Hold;
    }

    public static class Trigger
    {
        public static bool Enabled = false;

        public static VisibleCheckMode VisibilityMode = VisibleCheckMode.Occlusion;

        public static bool OnKey = true;
        public static int Key = 0x05;
        public static KeybindMode Mode = KeybindMode.Hold;
        public static int Delay = 0;
    }
}