using System.Reflection;
using System.Runtime.InteropServices;
using ImGuiNET;

namespace palais.Core.Interop;

internal static class DllLoader
{
    private static IntPtr _minHookHandle;
    private static IntPtr _cimguiHandle;

    public static void LoadLib()
    {
        if (_minHookHandle == IntPtr.Zero)
        {
            _minHookHandle = LoadEmbeddedDll("minhook", "mem_vm_minhook.dll");
        }

        if (_cimguiHandle == IntPtr.Zero)
        {
            _cimguiHandle = LoadEmbeddedDll("imgui", "mem_vm_cimgui.dll");
        }

        NativeLibrary.SetDllImportResolver(typeof(MinHook).Assembly, Resolve);

        NativeLibrary.SetDllImportResolver(typeof(ImGui).Assembly, Resolve);
    }

    private static IntPtr LoadEmbeddedDll(string resource, string tempFileName)
    {
        string path = Path.Combine(Path.GetTempPath(), tempFileName);

        if (!File.Exists(path) || !NativeLibrary.TryLoad(path, out IntPtr handle))
        {
            Extract(resource, path);
            if (NativeLibrary.TryLoad(path, out handle))
            {
                return handle;
            }
            return IntPtr.Zero;
        }
        return handle;
    }

    private static void Extract(string resource, string output)
    {
        try
        {
            using var s = typeof(DllLoader).Assembly.GetManifestResourceStream(resource);
            if (s == null) return;

            using var fs = File.Create(output);
            s.CopyTo(fs);
        }
        catch { }
    }

    private static IntPtr Resolve(string libName, Assembly assembly, DllImportSearchPath? dllImportSearchPath)
    {
        if (libName.Contains("MinHook") && _minHookHandle != IntPtr.Zero)
        {
            return _minHookHandle;
        }

        if (libName == "cimgui" && _cimguiHandle != IntPtr.Zero)
        {
            return _cimguiHandle;
        }

        return IntPtr.Zero;
    }
}