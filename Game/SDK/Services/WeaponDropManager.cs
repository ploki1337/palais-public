using palais.Core;
using palais.Game.Engine.Il2Cpp;
using palais.Game.SDK.Data;

namespace palais.Game.SDK.Services;

public static class WeaponDropManager
{
    public static uint GetInstance(nuint baseAddr)
    {
        if (!Memory.Read(baseAddr + Offsets.TypeInfo.WeaponDropManager, out uint klass) || klass == 0) return 0;

        if (!Memory.Read(klass + Helper.OffsetOf<Il2CppClass>("parent"), out uint parent) || parent == 0) return 0;

        if (!Memory.Read(parent + Helper.OffsetOf<Il2CppClass>("static_fields"), out uint statics) || statics == 0) return 0;

        if (!Memory.Read(statics, out uint instance)) return 0;

        return instance;
    }
}