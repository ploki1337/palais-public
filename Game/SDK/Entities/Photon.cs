using palais.Core;
using palais.Game.Engine;
using palais.Game.SDK.Data;

namespace palais.Game.SDK.Entities;

public readonly struct Photon(uint address)
{
    public readonly uint BaseAddress = address;

    public bool IsValid => BaseAddress != 0;

    public string GetName()
    {
        if (!IsValid) return "unknown";
        if (!Memory.Read(BaseAddress + Offsets.Photon.Name, out uint namePtr) || namePtr == 0)
            return "@palaisdlc";

        return Memory.ReadString(namePtr);
    }

    public T GetProperty<T>(string propertyName) where T : unmanaged
    {
        if (!FindPropertyAddress(propertyName, out uint valPtr))
            return default;

        if (!Memory.Read(valPtr + 0x08, out T result))
            return default;

        return result;
    }

    private bool FindPropertyAddress(string property, out uint valPtr)
    {
        valPtr = 0;
        if (!IsValid) return false;

        if (!Memory.Read(BaseAddress + Offsets.Photon.Properties, out uint dictPtr) || dictPtr == 0) return false;

        if (!Memory.Read(dictPtr + 0x0C, out uint arrayPtr) || arrayPtr == 0) return false;

        if (!Memory.Read(arrayPtr + 0x0C, out int count)) return false;

        if (count <= 0 || count > 256) return false;

        for (int i = 0; i < count; i++)
        {
            uint entryAddr = arrayPtr + 0x10 + (uint)(i * 0x10);

            if (!Memory.Read(entryAddr + 0x08, out uint keyPtr) || keyPtr == 0) continue;

            string key = Memory.ReadString(keyPtr);

            if (key == property)
            {
                return Memory.Read(entryAddr + 0x0C, out valPtr) && valPtr != 0;
            }
        }
        return false;
    }

    public byte[]? GetByteArrayProperty(string propertyName)
    {
        if (!FindPropertyAddress(propertyName, out uint valPtr) || valPtr == 0)
            return null;

        if (!Memory.Read(valPtr + 0x0C, out int length)) return null;

        if (length <= 0 || length > 1024 * 1024) return null;

        byte[] buffer = new byte[length];

        if (!Memory.ReadSpan(valPtr + 0x10, buffer)) return null;

        return buffer;
    }
}