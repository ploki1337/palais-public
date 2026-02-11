using System.Runtime.InteropServices;

namespace palais.Game.Engine.Il2Cpp;

public static class Helper
{
    public static uint OffsetOf<T>(string fieldName) where T : struct
    {
        return (uint)Marshal.OffsetOf<T>(fieldName).ToInt32();
    }
}