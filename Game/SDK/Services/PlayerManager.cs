using palais.Core;
using palais.Game.Engine.Il2Cpp;
using palais.Game.Engine.Unity;
using palais.Game.SDK.Data;
using palais.Game.SDK.Entities;

namespace palais.Game.SDK.Services;

public static class PlayerManager
{
    public static uint GetInstance(nuint baseAddr)
    {
        if (!Memory.Read(baseAddr + Offsets.TypeInfo.PlayerManager, out uint klass) || klass == 0) return 0;

        if (!Memory.Read(klass + Helper.OffsetOf<Il2CppClass>("parent"), out uint parent) || parent == 0) return 0;

        if (!Memory.Read(parent + Helper.OffsetOf<Il2CppClass>("static_fields"), out uint statics) || statics == 0) return 0; 

        if (!Memory.Read(statics, out uint instance)) return 0;

        return instance;
    }

    public static Player GetLocalPlayer(uint manager)
    {
        Memory.Read(manager + Offsets.Player.LocalPlayer, out uint ptr);
        return new Player(ptr);
    }

    public static List<Player> GetPlayers(uint manager)
    {
        var list = new List<Player>();
        if (manager == 0) return list;

        if (!Memory.Read(manager + Offsets.Player.PlayerList, out uint dictPtr))
            return list;

        Dictionary.ReadValuesInto(dictPtr, list);
        return list;
    }
}