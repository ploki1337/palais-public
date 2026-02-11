using System.Numerics;
using palais.Core;

namespace palais.Game.SDK.Entities;

public readonly struct Camera(uint address)
{
    public readonly uint BaseAddress = address;

    public Engine.Unity.Matrix4x4 GetMatrix()
    {
        if (BaseAddress == 0) return default;

        if (!Memory.Read(BaseAddress + 0x8, out uint internalPtr) || internalPtr == 0)
            return default;

        if (!Memory.Read(internalPtr + 0xE8, out Engine.Unity.Matrix4x4 mtx))
            return default;

        return mtx;
    }

    public static bool WorldToScreen(Engine.Unity.Matrix4x4 mtx, Vector3 position, Vector2 screenSize, out Vector2 screenPos)
    {
        screenPos = Vector2.Zero;

        Vector3 forward = new Vector3(mtx.M14, mtx.M24, mtx.M34);
        Vector3 right = new Vector3(mtx.M11, mtx.M21, mtx.M31);
        Vector3 up = new Vector3(mtx.M12, mtx.M22, mtx.M32);

        float w = Vector3.Dot(forward, position) + mtx.M44;

        if (w < 1.0f) return false;

        float y = Vector3.Dot(up, position) + mtx.M42;
        float x = Vector3.Dot(right, position) + mtx.M41;

        float screenX = (screenSize.X / 2) * (1f + x / w);
        float screenY = (screenSize.Y / 2) * (1f - y / w);

        screenPos = new Vector2(screenX, screenY);
        return true;
    }
}