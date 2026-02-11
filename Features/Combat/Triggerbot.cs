using palais.Core.Interop;
using palais.Core;
using palais.Core.Renderer;
using palais.Game.SDK.Data;
using palais.Game.SDK.Entities;
using palais.Game.SDK.Services;
using System.Diagnostics;
using System.Numerics;

namespace palais.Features.Combat;

public sealed class Triggerbot
{
    private readonly Stopwatch _timer = new();
    private long _acquiredTime = 0;
    private bool _isWaitingForDelay = false;

    public Triggerbot()
    {
        _timer.Start();
    }

    public void Run()
    {
        if (!Config.Trigger.Enabled)
        {
            _isWaitingForDelay = false;
            return;
        }

        if (!Input.IsBindActive(Config.Trigger.Key, Config.Trigger.Mode))
        {
            _isWaitingForDelay = false;
            return;
        }

        Player? target = GetEntityInCrosshair();

        if (target.HasValue)
        {
            if (!_isWaitingForDelay)
            {
                _acquiredTime = Environment.TickCount64;
                _isWaitingForDelay = true;
            }

            long elapsed = Environment.TickCount64 - _acquiredTime;

            if (elapsed >= Config.Trigger.Delay)
            {
                if (_timer.ElapsedMilliseconds > 150)
                {
                    Fire();
                }
            }
        }
        else
        {
            _isWaitingForDelay = false;
        }
    }

    private void Fire()
    {
        Native.mouse_event(0x0002, 0, 0, 0, IntPtr.Zero);
        Native.mouse_event(0x0004, 0, 0, 0, IntPtr.Zero);

        _timer.Restart();
    }

    public static Player? GetEntityInCrosshair()
    {
        uint manager = PlayerManager.GetInstance(Memory.Base);
        if (manager == 0) return null;

        var local = PlayerManager.GetLocalPlayer(manager);
        if (!local.IsValid) return null;

        Vector2 myAngles = local.GetViewAngles();
        var camera = local.GetCamera();
        if (camera.BaseAddress == 0) return null;
        uint camTransform = Game.Engine.Unity.Utils.GetTransform(camera.BaseAddress);
        Vector3 camPos = Game.Engine.Unity.Utils.GetTransformPosition(camTransform, true);

        Vector3 lookDir = AnglesToVector(myAngles);

        var players = PlayerManager.GetPlayers(manager);
        var visMode = Config.Trigger.VisibilityMode;

        foreach (var player in players)
        {
            if (player.BaseAddress == local.BaseAddress || player.Team == local.Team || player.Health < 1) continue;

            if (!Aimbot.CheckVisibility(player, visMode)) continue;

            uint biped = player.GetBipedMap();
            if (biped == 0) continue;

            if (CheckHitboxes(biped, camPos, lookDir))
            {
                return player;
            }
        }
        return null;
    }

    private static bool CheckHitboxes(uint bipedMap, Vector3 rayOrigin, Vector3 rayDir)
    {
        foreach (var kvp in Bones.Hitboxes)
        {
            int boneId = kvp.Key;
            var hitbox = kvp.Value;

            if (!Memory.Read(bipedMap + (uint)boneId, out uint bonePtr) || bonePtr == 0) continue;

            if (!Game.Engine.Unity.Utils.GetTransformData(bonePtr, out var tf, isInternal: false)) continue;
            if (tf.Position == Vector3.Zero) continue;

            Vector3 worldCenter = tf.Position + Vector3.Transform(hitbox.Center, tf.Rotation);
            bool hit = false;

            if (hitbox.IsBox)
            {
                float maxDim = Math.Max(hitbox.Size.X, Math.Max(hitbox.Size.Y, hitbox.Size.Z));
                hit = IntersectRaySphere(rayOrigin, rayDir, worldCenter, maxDim * 0.5f);
            }
            else
            {
                Vector3 localUp = hitbox.Direction == 0 ? Vector3.UnitX : (hitbox.Direction == 1 ? Vector3.UnitY : Vector3.UnitZ);
                Vector3 up = Vector3.Transform(localUp, tf.Rotation);
                float cylinderLen = hitbox.Height - (hitbox.Radius * 2.0f);
                if (cylinderLen < 0) cylinderLen = 0;
                Vector3 start = worldCenter - (up * (cylinderLen * 0.5f));
                Vector3 end = worldCenter + (up * (cylinderLen * 0.5f));
                hit = IntersectRayCapsule(rayOrigin, rayDir, start, end, hitbox.Radius);
            }

            if (hit) return true;
        }
        return false;
    }

    private static bool IntersectRaySphere(Vector3 o, Vector3 d, Vector3 c, float r)
    {
        Vector3 m = o - c;
        float b = Vector3.Dot(m, d);
        float k = Vector3.Dot(m, m) - r * r;
        if (k > 0.0f && b > 0.0f) return false;
        return b * b - k >= 0.0f;
    }

    private static bool IntersectRayCapsule(Vector3 o, Vector3 d, Vector3 a, Vector3 b, float r)
    {
        Vector3 ba = b - a;
        Vector3 oa = o - a;
        float baba = Vector3.Dot(ba, ba);
        float bard = Vector3.Dot(ba, d);
        float baoa = Vector3.Dot(ba, oa);
        float rdoa = Vector3.Dot(d, oa);
        float oaoa = Vector3.Dot(oa, oa);
        float aa = baba - bard * bard;
        float bb = baba * rdoa - baoa * bard;
        float cc = baba * oaoa - baoa * baoa - r * r * baba;
        float h = bb * bb - aa * cc;
        if (h >= 0.0f)
        {
            float t = (-bb - MathF.Sqrt(h)) / aa;
            float y = baoa + t * bard;
            if (y > 0.0f && y < baba) return true;
            Vector3 oc = (y <= 0.0f) ? oa : o - b;
            return (Vector3.Dot(d, oc) * Vector3.Dot(d, oc) - (Vector3.Dot(oc, oc) - r * r)) >= 0.0f;
        }
        return false;
    }

    private static Vector3 AnglesToVector(Vector2 angles)
    {
        float pitch = angles.X * (MathF.PI / 180.0f);
        float yaw = angles.Y * (MathF.PI / 180.0f);
        float x = MathF.Cos(pitch) * MathF.Sin(yaw);
        float y = -MathF.Sin(pitch);
        float z = MathF.Cos(pitch) * MathF.Cos(yaw);
        return new Vector3(x, y, z);
    }
}