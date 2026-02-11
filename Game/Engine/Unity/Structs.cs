using System.Numerics;
using System.Runtime.InteropServices;

namespace palais.Game.Engine.Unity;

[StructLayout(LayoutKind.Sequential)]
public struct Matrix4x4
{
    public float M11, M12, M13, M14;
    public float M21, M22, M23, M24;
    public float M31, M32, M33, M34;
    public float M41, M42, M43, M44;
}

[StructLayout(LayoutKind.Sequential)]
internal struct TransformMatrix
{
    public Vector4 Position;
    public Vector4 Rotation;
    public Vector4 Scale;
}