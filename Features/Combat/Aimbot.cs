using System.Numerics;
using palais.Core;
using palais.Core.Interop;
using palais.Core.Renderer;
using palais.Game.SDK.Data;
using palais.Game.SDK.Entities;
using palais.Game.SDK.Services;

namespace palais.Features.Combat;

public sealed class Aimbot
{
    private float _residueX = 0f;
    private float _residueY = 0f;
    private readonly Random _rng = new Random();

    private static readonly int[] _boneMap =
    {
        Offsets.Bones.Head,
        Offsets.Bones.Neck,
        Offsets.Bones.Spine1,
        Offsets.Bones.Hip
    };

    public void Run(Vector2 screenSize)
    {
        if (!Config.Aimbot.Enabled) return;

        bool isActive = Input.IsBindActive(Config.Aimbot.Key, Config.Aimbot.Mode);

        if (Config.Aimbot.DrawFov)
        {
            RenderDraw.Circle(screenSize.X / 2f, screenSize.Y / 2f, Config.Aimbot.Fov, Color.White, 64, 1.0f);
        }

        if (!isActive)
        {
            _residueX = 0f;
            _residueY = 0f;
            return;
        }

        uint manager = PlayerManager.GetInstance(Memory.Base);
        if (manager == 0) return;

        var localPlayer = PlayerManager.GetLocalPlayer(manager);
        if (!localPlayer.IsValid) return;

        var camera = localPlayer.GetCamera();
        if (camera.BaseAddress == 0) return;
        var mtx = camera.GetMatrix();

        var players = PlayerManager.GetPlayers(manager);

        Player? bestTarget = null;
        Vector2 bestBoneScreenPos = Vector2.Zero;

        float minFovDist = Config.Aimbot.Fov;
        Vector2 screenCenter = screenSize / 2f;

        var visMode = Config.Aimbot.VisibilityMode;

        foreach (var player in players)
        {
            if (player.BaseAddress == localPlayer.BaseAddress || player.Team == localPlayer.Team) continue;
            if (player.Health < 1) continue;

            if (!CheckVisibility(player, visMode)) continue;

            uint bipedMap = player.GetBipedMap();
            if (bipedMap == 0) continue;

            for (int i = 0; i < Config.Aimbot.TargetBones.Length; i++)
            {
                if (!Config.Aimbot.TargetBones[i]) continue;

                int boneId = _boneMap[i];

                if (!Memory.Read(bipedMap + (uint)boneId, out uint bonePtr) || bonePtr == 0) continue;
                if (!Game.Engine.Unity.Utils.GetTransformData(bonePtr, out var tfData, isInternal: false)) continue;

                Vector3 worldPos = tfData.Position;
                if (worldPos.LengthSquared() < 0.1f) continue;

                if (Camera.WorldToScreen(mtx, worldPos, screenSize, out Vector2 screenPos))
                {
                    float dist = Vector2.Distance(screenCenter, screenPos);

                    if (dist < minFovDist)
                    {
                        minFovDist = dist;
                        bestTarget = player;
                        bestBoneScreenPos = screenPos;
                    }
                }
            }
        }

        if (bestTarget.HasValue)
        {
            AimAtTargetMouse(bestBoneScreenPos, screenCenter);
        }
        else
        {
            _residueX = 0f;
            _residueY = 0f;
        }
    }

    public static bool CheckVisibility(Player player, VisibleCheckMode mode)
    {
        switch (mode)
        {
            case VisibleCheckMode.Occlusion: return player.IsVisible;
            case VisibleCheckMode.Animator: return player.IsVisibleByAnimator;
            default: return true;
        }
    }

    private void AimAtTargetMouse(Vector2 targetPos, Vector2 screenCenter)
    {
        if (targetPos == Vector2.Zero) return;

        float deltaX = targetPos.X - screenCenter.X;
        float deltaY = targetPos.Y - screenCenter.Y;
        float dist = MathF.Sqrt(deltaX * deltaX + deltaY * deltaY);

        if (dist < 2.0f)
        {
            _residueX = 0f; _residueY = 0f;
            return;
        }

        float baseSmooth = Math.Max(1.0f, Config.Aimbot.Smooth);
        float dynamicSmooth = baseSmooth;

        if (dist < 10.0f) dynamicSmooth = baseSmooth * 1.5f;
        else if (dist > 150.0f) dynamicSmooth = Math.Max(1.0f, baseSmooth * 0.7f);

        const float sensitivityProxy = 2.0f;

        float moveX = (deltaX / dynamicSmooth) / sensitivityProxy;
        float moveY = (deltaY / dynamicSmooth) / sensitivityProxy;

        moveX += _residueX;
        moveY += _residueY;

        int intX = (int)moveX;
        int intY = (int)moveY;

        _residueX = moveX - intX;
        _residueY = moveY - intY;

        if (Config.Aimbot.Smooth > 5.0f && dist > 20f)
        {
            if (_rng.Next(0, 100) > 90) intX += _rng.Next(-1, 2);
            if (_rng.Next(0, 100) > 90) intY += _rng.Next(-1, 2);
        }

        if (intX != 0 || intY != 0)
        {
            Native.mouse_event(0x0001, (uint)intX, (uint)intY, 0, IntPtr.Zero);
        }
    }
}