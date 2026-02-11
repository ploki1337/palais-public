using palais.Core;
using palais.Game.Engine.Il2Cpp;
using palais.Game.SDK.Entities;

namespace palais.Game.Engine.Unity;

internal static class Dictionary
{
    public static void Iterate(uint dictPtr, Func<uint, uint, bool> callback)
    {
        if (dictPtr == 0) return;

        if (!Memory.Read(dictPtr + Helper.OffsetOf<Il2CppDictionary>("entries"), out uint entriesArray) || entriesArray == 0) return;
        if (!Memory.Read(dictPtr + Helper.OffsetOf<Il2CppDictionary>("count"), out int count) || count <= 0) return;

        if (count > 10000) return;

        uint entriesDataPtr = entriesArray + (uint)System.Runtime.InteropServices.Marshal.SizeOf<Il2CppDictionaryEntry>();
        uint entrySize = (uint)System.Runtime.InteropServices.Marshal.SizeOf<Il2CppDictionaryEntry>();

        for (int i = 0; i < count; i++)
        {
            uint entryAddr = entriesDataPtr + (uint)(i * entrySize);

            if (!Memory.Read(entryAddr + Helper.OffsetOf<Il2CppDictionaryEntry>("key"), out uint keyPtr)) continue;

            Memory.Read(entryAddr + Helper.OffsetOf<Il2CppDictionaryEntry>("value"), out uint valuePtr);

            if (!callback(keyPtr, valuePtr)) break;
        }
    }

    public static void ReadValuesInto(uint dictPtr, List<Player> targetList)
    {
        Iterate(dictPtr, (_, valPtr) =>
        {
            if (valPtr != 0)
            {
                targetList.Add(new Player(valPtr));
            }
            return true;
        });
    }
}