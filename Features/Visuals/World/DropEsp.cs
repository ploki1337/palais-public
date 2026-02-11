using palais.Core;
using palais.Core.Renderer;
using palais.Game.Engine.Unity;
using palais.Game.SDK.Data;
using palais.Game.SDK.Entities;
using palais.Game.SDK.Services;
using System.Numerics;

namespace palais.Features.Visuals.World;

public sealed class DropEsp
{
    public void Run(Vector2 screenSize)
    {
        uint manager = WeaponDropManager.GetInstance(Memory.Base);
        if (manager == 0) return;

        if (!Memory.Read(manager + Offsets.WeaponDropManager.WeaponsDict, out uint weaponsDict) || weaponsDict == 0) return;

        var local = PlayerManager.GetLocalPlayer(PlayerManager.GetInstance(Memory.Base));
        if (!local.IsValid) return;

        var camera = local.GetCamera();
        var mtx = camera.GetMatrix();

        Dictionary.Iterate(weaponsDict, (keyPtr, valPtr) =>
        {
            if (valPtr == 0) return true;

            Vector3 worldPos = Vector3.Zero;
            if (Memory.Read(valPtr + Offsets.WeaponDropController.Transform, out uint managedTransform) && managedTransform != 0)
            {
                worldPos = Game.Engine.Unity.Utils.GetTransformPosition(managedTransform, isInternal: false);
            }

            if (worldPos == Vector3.Zero) return true;

            if (Camera.WorldToScreen(mtx, worldPos, screenSize, out Vector2 screenPos))
            {
                if (Memory.Read(valPtr + Offsets.WeaponDropController.DropData, out uint dataPtr) && dataPtr != 0)
                {
                    if (Memory.Read(dataPtr + Offsets.DropData.WeaponId, out int weaponId) && weaponId > 0)
                    {
                        Memory.Read(dataPtr + Offsets.DropData.AmmoInClip, out short ammo);
                        DrawDrop(screenPos, weaponId, ammo);
                    }
                }
            }

            return true;
        });
    }

    private void DrawDrop(Vector2 pos, int id, int ammo)
    {
        string textToDraw = Game.SDK.Data.Weapon.GetName(id) ?? null!;
        if (string.IsNullOrEmpty(textToDraw)) textToDraw = $"W:{id}";

        float rootX = MathF.Floor(pos.X);
        float rootY = MathF.Floor(pos.Y + 4f);

        float nameW = RenderDraw.CalcTextWidth(textToDraw, ImGuiRender.FontPixel);
        float nameX = MathF.Floor(rootX - (nameW / 2.0f));

        if (Config.EspDroppedWeapons)
            RenderDraw.String(
                nameX,
                rootY,
                textToDraw,
                Config.ColorDrop,
                center: false,
                outline: true,
                shadow: false,
                font: ImGuiRender.FontPixel
            );

        if (Config.EspWorldWeaponAmmo)
        {
            int maxAmmo = Weapon.GetMaxClip(id);
            if (maxAmmo > 0)
            {
                float barHeight = 2.0f;
                float rawBarW = Math.Max(nameW + 2.0f, 30.0f);
                float barWidth = MathF.Floor(rawBarW);

                float barX = MathF.Floor(rootX - (barWidth / 2.0f));
                float barY = rootY + 14.0f;

                RenderDraw.FillBox(barX - 1, barY - 1, barWidth + 2, barHeight + 2, Color.FromArgb(180, 10, 10, 10));

                float percent = Math.Clamp((float)ammo / maxAmmo, 0.0f, 1.0f);
                float fillWidth = MathF.Floor(barWidth * percent);

                if (fillWidth > 0)
                {
                    RenderDraw.FillBox(barX, barY, fillWidth, barHeight, Config.ColorDropAmmo);
                }

                string ammoText = ammo.ToString();
                float ammoW = RenderDraw.CalcTextWidth(ammoText, ImGuiRender.FontPixel);

                float ammoX = MathF.Floor(rootX - (ammoW / 2.0f));
                float ammoY = barY - 3.0f;

                RenderDraw.String(
                    ammoX,
                    ammoY,
                    ammoText,
                    Color.White,
                    center: false,
                    outline: true,
                    shadow: false,
                    font: ImGuiRender.FontPixel
                );
            }
        }
    }
}