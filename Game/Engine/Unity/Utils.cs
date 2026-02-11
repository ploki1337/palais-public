using palais.Core;
using System.Numerics;

namespace palais.Game.Engine.Unity;

internal static class Utils
{
    public static uint GetTransform(uint component)
    {
        if (!Memory.Read(component + 0x08, out uint internalPtr) || internalPtr == 0) return 0;
        if (!Memory.Read(internalPtr + 0x1C, out uint gameObject) || gameObject == 0) return 0;
        if (!Memory.Read(gameObject + 0x1C, out uint componentList) || componentList == 0) return 0;
        Memory.Read(componentList + 0x04, out uint transform);
        return transform;
    }

    public struct TransformData
    {
        public Vector3 Position;
        public Quaternion Rotation;
    }

    public static Vector3 GetTransformPosition(uint transform, bool isInternal = true)
    {
        if (GetTransformData(transform, out var data, isInternal))
            return data.Position;
        return Vector3.Zero;
    }

    public static bool GetTransformData(uint transform, out TransformData result, bool isInternal = true)
    {
        result = new TransformData { Position = Vector3.Zero, Rotation = Quaternion.Identity };

        if (transform == 0) return false;

        if (!isInternal)
        {
            if (!Memory.Read(transform + 0x08, out transform) || transform == 0) return false;
        }

        if (!Memory.Read(transform + 0x20, out uint matrix) || matrix == 0) return false;
        if (!Memory.Read(transform + 0x24, out int index)) return false;
        if (!Memory.Read(matrix + 0x18, out uint matrixList) || matrixList == 0) return false;
        if (!Memory.Read(matrix + 0x1C, out uint matrixIndices) || matrixIndices == 0) return false;

        uint matrixEntryAddr = matrixList + (uint)(index * 0x30);

        if (!Memory.Read(matrixEntryAddr, out TransformMatrix localMat)) return false;

        result.Position = new Vector3(localMat.Position.X, localMat.Position.Y, localMat.Position.Z);
        result.Rotation = new Quaternion(localMat.Rotation.X, localMat.Rotation.Y, localMat.Rotation.Z, localMat.Rotation.W);

        if (!Memory.Read(matrixIndices + (uint)(index * 4), out int parentIndex)) return false;

        int safety = 0;
        while (parentIndex >= 0 && safety < 64)
        {
            uint parentAddr = matrixList + (uint)(parentIndex * 0x30);

            if (!Memory.Read(parentAddr, out TransformMatrix parentMat)) return false;

            Quaternion parentRot = new Quaternion(parentMat.Rotation.X, parentMat.Rotation.Y, parentMat.Rotation.Z, parentMat.Rotation.W);
            Vector3 parentScale = new Vector3(parentMat.Scale.X, parentMat.Scale.Y, parentMat.Scale.Z);
            Vector3 parentPos = new Vector3(parentMat.Position.X, parentMat.Position.Y, parentMat.Position.Z);

            result.Rotation = Quaternion.Multiply(parentRot, result.Rotation);
            Vector3 scaledPos = result.Position * parentScale;
            Vector3 rotatedPos = Vector3.Transform(scaledPos, parentRot);
            result.Position = parentPos + rotatedPos;

            if (!Memory.Read(matrixIndices + (uint)(parentIndex * 4), out parentIndex)) return false;
            safety++;
        }

        return true;
    }
}