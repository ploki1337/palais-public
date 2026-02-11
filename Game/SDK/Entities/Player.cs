using System.Numerics;
using palais.Core;
using palais.Game.Engine.Unity;
using palais.Game.SDK.Data;
using palais.Game.SDK.Services;

namespace palais.Game.SDK.Entities;

public readonly struct Player(uint address)
{
    public readonly uint BaseAddress = address;
    public bool IsValid => BaseAddress != 0;

    public Photon Photon => new Photon(Memory.ReadPtr(BaseAddress + Offsets.Player.Photon));

    public string Name
    {
        get
        {
            var photon = Photon;
            return photon.IsValid ? photon.GetName() : "@palaisdlc";
        }
    }

    public string WeaponName
    {
        get
        {
            if (!Memory.Read(BaseAddress + Offsets.Player.Weaponry, out uint weaponry) || weaponry == 0)  return string.Empty;

            if (!Memory.Read(weaponry + Offsets.Weapon.WeaponController, out uint controller) || controller == 0) return string.Empty;

            if (!Memory.Read(controller + Offsets.Weapon.WeaponParametrs, out uint parameters) || parameters == 0) return string.Empty;

            if (!Memory.Read(parameters + Offsets.WeaponParameters.WeaponName, out uint name) || name == 0) return string.Empty;

            return Memory.ReadString(name);
        }
    }

    public int Avatar => Avatars.GetAvatarTexture(this);

    public int Health
    {
        get
        {
            var photon = Photon;
            if (!photon.IsValid) return 100;
            return photon.GetProperty<int>("health");
        }
    }

    public int Armor
    {
        get
        {
            var photon = Photon;
            if (!photon.IsValid) return 100;
            return photon.GetProperty<int>("armor");
        }
    }

    public byte Team
    {
        get
        {
            Memory.Read(BaseAddress + Offsets.Player.Team, out byte team);
            return team;
        }
    }

    public Vector3 Position
    {
        get
        {
            uint transform = Engine.Unity.Utils.GetTransform(BaseAddress);
            return Engine.Unity.Utils.GetTransformPosition(transform);
        }
    }

    public bool IsVisible
    {
        get
        {
            if (!Memory.Read(BaseAddress + Offsets.Player.PlayerOcclusionController, out uint objectOccludee) || objectOccludee == 0) return false;
            if (!Memory.Read(objectOccludee + 0x1C, out int state1)) return false; // <GADBHHAHADEBHCH>k__BackingField
            if (!Memory.Read(objectOccludee + 0x20, out int state2)) return false; // <BGHADBEGGGDDHBB>k__BackingField
            return state1 == 2 && state2 != 1;
        }
    }

    public bool IsVisibleByAnimator
    {
        get
        {
            if (!Memory.Read(BaseAddress + Offsets.Player.View, out uint view) || view == 0) return false;
            if (!Memory.Read(view + Offsets.Player.LodGroup, out uint lodGroup) || lodGroup == 0) return false;
            if (!Memory.Read(lodGroup + Offsets.LodGroup.IsVisible, out bool value)) return false;

            return value;
        }
    }

    public Camera GetCamera()
    {
        if (!Memory.Read(BaseAddress + Offsets.Player.PlayerMainCamera, out uint camHolder)) return default;
        Memory.Read(camHolder + 0x10, out uint cam); // DFHBEDBHECHFGHB
        return new Camera(cam);
    }

    public uint GetBipedMap()
    {
        if (!Memory.Read(BaseAddress + Offsets.Player.View, out uint view) || view == 0) return 0;
        Memory.Read(view + Offsets.Player.BipedMap, out uint map);
        return map;
    }

    public Vector2 GetViewAngles()
    {
        if (!Memory.Read(BaseAddress + Offsets.Player.AimController, out uint aimController) || aimController == 0)
            return Vector2.Zero;
        if (!Memory.Read(aimController + Offsets.AimController.AimingData, out uint aimingData) || aimingData == 0)
            return Vector2.Zero;

        Memory.Read(aimingData + Offsets.AimingData.Pitch, out float pitch);
        Memory.Read(aimingData + Offsets.AimingData.Yaw, out float yaw);
        return new Vector2(pitch, yaw);
    }
}