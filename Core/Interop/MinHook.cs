using System.Runtime.InteropServices;

namespace palais.Core.Interop;

internal static unsafe class MinHook
{
    [DllImport("MinHook.x64.dll", EntryPoint = "MH_Initialize")]
    public static extern int MH_Initialize();

    [DllImport("MinHook.x64.dll", EntryPoint = "MH_Uninitialize")]
    public static extern int MH_Uninitialize();

    [DllImport("MinHook.x64.dll", EntryPoint = "MH_CreateHook")]
    public static extern int MH_CreateHook(void* target, void* detour, void* original);

    [DllImport("MinHook.x64.dll", EntryPoint = "MH_EnableHook")]
    public static extern int MH_EnableHook(void* target);

    [DllImport("MinHook.x64.dll", EntryPoint = "MH_DisableHook")]
    public static extern int MH_DisableHook(void* target);

    public static readonly void* MH_ALL = null;
}