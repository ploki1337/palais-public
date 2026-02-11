using palais.Core.Interop;
using palais.Core.Renderer;
using palais.Game.Engine.Il2Cpp;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace palais.Core;

public static unsafe class Memory
{
    public static nuint Base { get; set; }

    private static void* _vm;
    private static volatile bool _captured;
    private static bool _init;

    private static readonly ConcurrentDictionary<nuint, nuint> _pageCache = new();

    private static delegate* unmanaged[Cdecl]<void*, nuint, void*, nuint, int> _orgRead;
    private static delegate* unmanaged[Cdecl]<void*, nuint, void*, nuint, int> _orgWrite;

    private static class Target
    {
        public static void* Read;
        public static void* Write;
        public static delegate* unmanaged[Cdecl]<void*, nuint, nuint*, int> Convert;
        public static delegate* unmanaged[Cdecl]<void*, int, void*> GetCpu;
    }

    public static bool Initialize()
    {
        if (_init) return true;
        if (!LoadTargets()) return false;
        if (!CreateHooks()) return false;
        _init = true;
        return true;
    }

    public static void Shutdown()
    {
        if (!_init) return;
        _captured = false;
        _pageCache.Clear();
        MinHook.MH_DisableHook(MinHook.MH_ALL);
        MinHook.MH_Uninitialize();
        _init = false;
    }

    public static void ClearCache()
    {
        _pageCache.Clear();
    }

    public static bool WaitCapture(int timeout = 5000)
    {
        var start = DateTime.UtcNow;
        var spin = new SpinWait();
        while (!_captured)
        {
            if ((DateTime.UtcNow - start).TotalMilliseconds > timeout) return false;
            spin.SpinOnce();
        }
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Translate(nuint virtAddr, out nuint physAddr)
    {
        physAddr = 0;
        if (_vm == null || virtAddr == 0) return false;

        nuint vpn = virtAddr >> 12;
        nuint offset = virtAddr & 0xFFF;

        if (_pageCache.TryGetValue(vpn, out nuint cachedPageBase))
        {
            physAddr = cachedPageBase + offset;
            return true;
        }

        for (int retry = 0; retry < 2; retry++)
        {
            for (int i = 0; i < 4; i++) // если парсить кол-во ядер в эмуляторе, то можно ставить их кол-во, но мне лень.
            {
                void* cpu = Target.GetCpu(_vm, i);
                if (cpu == null) continue;

                nuint tempPhys = 0;
                int status = Target.Convert(cpu, virtAddr, &tempPhys);

                if (status == 0 && tempPhys != 0)
                {
                    nuint physPageBase = tempPhys - offset;
                    _pageCache[vpn] = physPageBase;
                    physAddr = tempPhys;
                    return true;
                }
            }
            if (retry == 0) Thread.Yield();
        }
        return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool ReadSpan(nuint address, Span<byte> buffer)
    {
        if (!_captured || buffer.IsEmpty || address < 0x10000) return false;

        fixed (byte* pBuf = buffer)
        {
            byte* currentBuf = pBuf;
            nuint currentAddr = address;
            nuint bytesRemaining = (nuint)buffer.Length;

            while (bytesRemaining > 0)
            {
                nuint bytesUntilPageBoundary = 0x1000 - (currentAddr & 0xFFF);
                nuint bytesToRead = (bytesRemaining < bytesUntilPageBoundary) ? bytesRemaining : bytesUntilPageBoundary;

                if (!Translate(currentAddr, out nuint physAddr))
                {
                    _pageCache.TryRemove(currentAddr >> 12, out _);

                    if (!Translate(currentAddr, out physAddr))
                        return false;
                }

                if (_orgRead(_vm, physAddr, currentBuf, bytesToRead) != 0)
                {
                    _pageCache.TryRemove(currentAddr >> 12, out _);
                    return false;
                }

                bytesRemaining -= bytesToRead;
                currentAddr += bytesToRead;
                currentBuf += bytesToRead;
            }
        }
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool WriteSpan(nuint address, ReadOnlySpan<byte> buffer)
    {
        if (Config.SafeMode) return false;

        if (!_captured || buffer.IsEmpty || address < 0x10000) return false;

        fixed (byte* pBuf = buffer)
        {
            byte* pValue = pBuf;
            nuint currentAddr = address;
            nuint bytesRemaining = (nuint)buffer.Length;

            while (bytesRemaining > 0)
            {
                nuint bytesUntilPageBoundary = 0x1000 - (currentAddr & 0xFFF);
                nuint bytesToWrite = (bytesRemaining < bytesUntilPageBoundary) ? bytesRemaining : bytesUntilPageBoundary;

                if (!Translate(currentAddr, out nuint physAddr))
                {
                    _pageCache.TryRemove(currentAddr >> 12, out _);
                    if (!Translate(currentAddr, out physAddr)) return false;
                }

                if (_orgWrite(_vm, physAddr, pValue, bytesToWrite) != 0)
                {
                    _pageCache.TryRemove(currentAddr >> 12, out _);
                    return false;
                }

                bytesRemaining -= bytesToWrite;
                currentAddr += bytesToWrite;
                pValue += bytesToWrite;
            }
        }
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Read<T>(nuint addr, out T result) where T : unmanaged
    {
        Unsafe.SkipInit(out result);
        return ReadSpan(addr, new Span<byte>(Unsafe.AsPointer(ref result), sizeof(T)));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Write<T>(nuint addr, T value) where T : unmanaged
    {
        return WriteSpan(addr, new ReadOnlySpan<byte>(Unsafe.AsPointer(ref value), sizeof(T)));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint ReadPtr(nuint addr, params ReadOnlySpan<int> offsets)
    {
        if (!Read(addr, out uint ptr) || ptr == 0) return 0;
        foreach (int offset in offsets)
        {
            if (!Read(ptr + (uint)offset, out ptr) || ptr == 0) return 0;
        }
        return ptr;
    }

    public static string ReadString(uint ptr)
    {
        if (ptr == 0) return string.Empty;
        if (!Read(ptr + Helper.OffsetOf<Il2CppString>("length"), out int len)) return string.Empty;
        if (len <= 0 || len > 256) return string.Empty;

        int byteLen = len * 2;
        Span<byte> buffer = byteLen <= 512 ? stackalloc byte[byteLen] : new byte[byteLen];
        if (!ReadSpan(ptr + Helper.OffsetOf<Il2CppString>("start_char"), buffer)) return string.Empty;

        return Encoding.Unicode.GetString(buffer);
    }

    private static bool LoadTargets()
    {
        if (!NativeLibrary.TryLoad("BstkVMM.dll", out IntPtr mod)) return false;

        bool ok = true;
        ok &= GetFunc(mod, "PGMPhysRead", out Target.Read);
        ok &= GetFunc(mod, "PGMPhysSimpleWriteGCPhys", out Target.Write);

        void* ptrConv;
        ok &= GetFunc(mod, "PGMPhysGCPtr2GCPhys", out ptrConv);
        Target.Convert = (delegate* unmanaged[Cdecl]<void*, nuint, nuint*, int>)ptrConv;

        void* ptrCpu;
        ok &= GetFunc(mod, "VMMGetCpuById", out ptrCpu);
        Target.GetCpu = (delegate* unmanaged[Cdecl]<void*, int, void*>)ptrCpu;

        return ok;
    }

    private static bool GetFunc(IntPtr mod, string name, out void* ptr)
    {
        if (NativeLibrary.TryGetExport(mod, name, out IntPtr addr)) { ptr = (void*)addr; return true; }
        ptr = null; return false;
    }

    private static bool CreateHooks()
    {
        if (_orgRead != null) return true;
        void* orgR;
        if (MinHook.MH_CreateHook(Target.Read, (delegate* unmanaged[Cdecl]<void*, nuint, void*, nuint, int>)&DetourRead, &orgR) != 0) return false;
        _orgRead = (delegate* unmanaged[Cdecl]<void*, nuint, void*, nuint, int>)orgR;

        void* orgW;
        if (MinHook.MH_CreateHook(Target.Write, (delegate* unmanaged[Cdecl]<void*, nuint, void*, nuint, int>)&DetourWrite, &orgW) != 0) return false;
        _orgWrite = (delegate* unmanaged[Cdecl]<void*, nuint, void*, nuint, int>)orgW;

        return MinHook.MH_EnableHook(MinHook.MH_ALL) == 0;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static int DetourRead(void* vm, nuint addr, void* buf, nuint size)
    {
        if (!_captured) { _vm = vm; _captured = true; }
        return _orgRead(vm, addr, buf, size);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static int DetourWrite(void* vm, nuint addr, void* buf, nuint size)
    {
        return _orgWrite(vm, addr, buf, size);
    }
}