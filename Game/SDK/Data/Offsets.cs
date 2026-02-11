namespace palais.Game.SDK.Data;

internal static class Offsets
{
    public static class TypeInfo
    {
        public const int WeaponDropManager = 118995596;
        public const int PlayerManager = 118988428;
        public const int GameController = 118978504;
    }

    public static class GameController
    {
        public const int Camera = 0x94;
    }

    public static class Player
    {
        public const int PlayerList = 0x18;
        public const int LocalPlayer = 0x3C;
        public const int Team = 0x3D;
        public const int Weaponry = 0x48;
        public const int View = 0x68;
        public const int PlayerMainCamera = 0x78;
        public const int Photon = 0xC4;
        public const int BipedMap = 0x24;
        public const int LodGroup = 0x20;
        public const int AimController = 0x44;
        public const int PlayerOcclusionController = 0x5C;
    }

    public static class LodGroup
    {
        public const int IsVisible = 0x14;
    }

    public static class AimController
    {
        public const int AimingData = 0x5C;
    }

    public static class AimingData
    {
        public const int Pitch = 0x10;
        public const int Yaw = 0x20;
    }

    public static class Photon
    {
        public const int Name = 0x10;
        public const int Properties = 0x1C;
    }

    public static class Weapon
    {
        public const int WeaponController = 0x58;
        public const int WeaponParametrs = 0x64;
    }

    public static class WeaponParameters
    {
        public const int WeaponName = 0x10;
    }

    public static class Bones
    {
        public const int Head = 0x10;
        public const int Neck = 0x14;
        public const int Spine1 = 0x1C;
        public const int LeftUpperArm = 0x28;
        public const int LeftForeArm = 0x2C;
        public const int LeftHand = 0x30;
        public const int RightUpperArm = 0x38;
        public const int RightForeArm = 0x3C;
        public const int RightHand = 0x40;
        public const int Hip = 0x44;
        public const int LeftLeg = 0x4C;
        public const int LeftFoot = 0x50;
        public const int RightLeg = 0x5C;
        public const int RightFoot = 0x60;
    }

    public static class WeaponDropManager
    {
        public const int WeaponsDict = 0x18;
    }

    public static class WeaponDropController
    {
        public const int DropData = 0x5C;
        public const int Transform = 0x50;
    }

    public static class DropData
    {
        public const int WeaponId = 0x8;
        public const int AmmoInClip = 0x48;
    }
}