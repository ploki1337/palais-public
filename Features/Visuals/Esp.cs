using palais.Core.Renderer;
using palais.Core;
using palais.Game.SDK.Data;
using palais.Game.SDK.Entities;
using palais.Game.SDK.Services;
using System.Numerics;
using palais.Game.Engine.Il2Cpp;

namespace palais.Features.Visuals;

public sealed class Esp
{
    private uint GetCamera()
    {
        if (!Memory.Read(Memory.Base + Offsets.TypeInfo.GameController, out uint klass) || klass == 0) return 0;

        if (!Memory.Read(klass + Helper.OffsetOf<Il2CppClass>("static_fields"), out uint statics) || statics == 0) return 0;

        if (!Memory.Read(statics + 0x4, out uint gameController) || gameController == 0) return 0;

        if (!Memory.Read(gameController + Offsets.GameController.Camera, out uint camera) || camera == 0) return 0;

        return camera;
    }

    public void Run(Vector2 screenSize)
    {
        uint manager = PlayerManager.GetInstance(Memory.Base);
        if (manager == 0) return;

        var localPlayer = PlayerManager.GetLocalPlayer(manager);

        bool isSpectating = !localPlayer.IsValid || localPlayer.Health <= 0;

        Game.Engine.Unity.Matrix4x4 mtx;
        uint cam = GetCamera();

        if (cam != 0)
        {
            var camera = new Camera(cam);
            mtx = camera.GetMatrix();
        }
        else if (!isSpectating)
        {
            var camera = localPlayer.GetCamera();
            if (camera.BaseAddress == 0) return;
            mtx = camera.GetMatrix();
        }
        else
        {
            return;
        }

        byte localTeam = isSpectating ? (byte)255 : localPlayer.Team;
        var players = PlayerManager.GetPlayers(manager);

        foreach (var player in players)
        {
            if (!isSpectating && player.BaseAddress == localPlayer.BaseAddress) continue;
            if (!isSpectating && player.Team == localTeam) continue;
            if (player.Health <= 0) continue;

            Vector3 posFeet = player.Position;
            if (posFeet == Vector3.Zero) continue;
            Vector3 posHead = posFeet; posHead.Y += 1.8f;

            if (Camera.WorldToScreen(mtx, posFeet, screenSize, out Vector2 sFeet) &&
                Camera.WorldToScreen(mtx, posHead, screenSize, out Vector2 sHead))
            {
                float height = Math.Abs(sHead.Y - sFeet.Y);
                float width = height / 2.0f;
                float x = sHead.X - (width / 2);
                float y = sHead.Y;

                DrawEsp(MathF.Floor(x), MathF.Floor(y), MathF.Floor(width), MathF.Floor(height), player);

                if (Config.EspSkeleton && player.IsVisibleByAnimator)
                {
                    DrawSkeleton(player, mtx, screenSize);
                }
            }
        }
    }

    private void DrawEsp(float x, float y, float w, float h, Player player)
    {
        int health = Math.Clamp(player.Health, 0, 100);
        int armor = Math.Clamp(player.Armor, 0, 100);
        string name = player.Name;
        if (string.IsNullOrEmpty(name)) name = "@palaisdlc";

        if (Config.EspBox)
        {
            RenderDraw.Box(x - 1, y - 1, w + 2, h + 2, Color.Black);
            RenderDraw.Box(x + 1, y + 1, w - 2, h - 2, Color.Black);
            RenderDraw.Box(x, y, w, h, Config.ColorBox);
        }

        if (Config.HealthMode != HealthBarMode.Disabled)
        {
            float barX = x - 5;
            float hpPercent = health / 100.0f;
            float barH = MathF.Floor(h * hpPercent);
            float barY = y + (h - barH);

            RenderDraw.FillBox(barX - 1, y - 1, 4, h + 2, Color.Black);

            switch (Config.HealthMode)
            {
                case HealthBarMode.Solid:
                    RenderDraw.FillBox(barX, barY, 2, barH, Config.HealthColor1);
                    break;
                case HealthBarMode.Gradient:
                    RenderDraw.GradientBox(barX, barY, 2, barH, Config.HealthColor1, Config.HealthColor2);
                    break;
            }

            if (health < 100)
            {
                string hpText = health.ToString();
                float txtW = RenderDraw.CalcTextWidth(hpText, ImGuiRender.FontPixel);
                float txtX = MathF.Floor(barX + (2.0f - txtW) / 2.0f);
                float textY = y + (h - MathF.Floor(h * hpPercent)) - 6;

                if (textY < y - 5) textY = y - 5;
                if (textY > y + h - 10) textY = y + h - 10;

                RenderDraw.String(txtX, textY, hpText, Color.White, center: false, outline: true, font: ImGuiRender.FontPixel);
            }
        }

        if (Config.EspName)
        {
            float contentBottomY = y - 3;
            float avatarSize = 12;
            float gap = 3;

            int avatarId = Config.EspAvatar ? player.Avatar : 0;

            if (avatarId != 0)
            {
                float nameW = RenderDraw.CalcTextWidth(name, ImGuiRender.FontRegular);
                float totalW = avatarSize + gap + nameW;
                float startX = MathF.Floor(x + (w - totalW) / 2.0f);
                float drawY = MathF.Floor(contentBottomY - avatarSize);

                RenderDraw.Image(avatarId, startX, drawY, avatarSize, avatarSize);
                RenderDraw.String(startX + avatarSize + gap, drawY - 2, name, Config.ColorName, center: false, outline: false, shadow: true, font: ImGuiRender.FontRegular);
            }
            else
            {
                float nameW = RenderDraw.CalcTextWidth(name, ImGuiRender.FontRegular);
                float nameX = MathF.Floor(x + (w - nameW) / 2.0f);
                float drawY = contentBottomY - 12;
                RenderDraw.String(nameX, drawY, name, Config.ColorName, center: false, outline: false, shadow: true, font: ImGuiRender.FontRegular);
            }
        }

        float bottomY = y + h + 2;

        if (Config.ArmorMode != ArmorBarMode.Disabled && armor > 0)
        {
            RenderDraw.FillBox(x - 1, bottomY, w + 2, 4, Color.Black);
            float armFill = MathF.Floor(w * (armor / 100.0f));

            if (Config.ArmorMode == ArmorBarMode.Gradient)
                RenderDraw.GradientBoxHorizontal(x, bottomY + 1, armFill, 2, Config.ArmorColor1, Config.ArmorColor2);
            else
                RenderDraw.FillBox(x, bottomY + 1, armFill, 2, Config.ArmorColor1);

            bottomY += 4;
        }

        if (Config.EspWeapon)
        {
            string weaponName = player.WeaponName;
            if (!string.IsNullOrEmpty(weaponName))
            {
                weaponName = weaponName.ToUpperInvariant();
                float weaponY = MathF.Floor((Config.ArmorMode != ArmorBarMode.Disabled && armor > 0) ? bottomY + 1 : y + h + 2);
                float weaponX = MathF.Floor(x + w * 0.5f);
                RenderDraw.String(weaponX, weaponY, weaponName, Config.ColorWeapon, center: true, outline: true, font: ImGuiRender.FontPixel);
            }
        }
    }

    private void DrawSkeleton(Player player, Game.Engine.Unity.Matrix4x4 mtx, Vector2 screenSize)
    {
        uint bipedMap = player.GetBipedMap();
        if (bipedMap == 0) return;

        Span<Vector2> joints = stackalloc Vector2[Bones.Ids.Length];

        for (int i = 0; i < Bones.Ids.Length; i++)
        {
            joints[i] = Vector2.Zero;
            if (Memory.Read(bipedMap + (uint)Bones.Ids[i], out uint bonePtr) && bonePtr != 0)
            {
                if (Game.Engine.Unity.Utils.GetTransformData(bonePtr, out var tfData, isInternal: false))
                {
                    if (tfData.Position != Vector3.Zero)
                    {
                        if (Camera.WorldToScreen(mtx, tfData.Position, screenSize, out Vector2 screenPos))
                        {
                            joints[i] = screenPos;
                        }
                    }
                }
            }
        }

        foreach (var (idx1, idx2) in Bones.Connections)
        {
            Vector2 s1 = joints[idx1];
            Vector2 s2 = joints[idx2];
            if (s1 != Vector2.Zero && s2 != Vector2.Zero)
            {
                RenderDraw.Line(s1.X, s1.Y, s2.X, s2.Y, Config.ColorSkeleton, 1.0f);
            }
        }
    }
}