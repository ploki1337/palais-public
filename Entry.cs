using palais.Core;
using palais.Core.Interop;
using palais.Core.Renderer;
using palais.Utils;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace palais;

public static class Entry
{
    private static readonly CancellationTokenSource _cts = new();

    [UnmanagedCallersOnly(EntryPoint = "Init", CallConvs = [typeof(CallConvStdcall)])]
    public static void Init()
    {
        Task.Factory.StartNew(Thread, _cts.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
    }

    private static async Task Thread()
    {
        try
        {
            Initialize();

            if (!Memory.Initialize())
            {
                Logger.Error("memory initialization failed.");
                return;
            }

            if (!Memory.WaitCapture()) return;

            Logger.Log("searching for unity base...");

            Memory.Base = await WaitForGame(_cts.Token);
            Logger.Log($"base address: {Memory.Base:X}");

            await Task.Delay(3000, _cts.Token);

            Logger.Log("initializing features...");

            Overlay.Setup();

            Logger.Log("initialization complete.");

            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
            while (await timer.WaitForNextTickAsync(_cts.Token))
            {
                Memory.ClearCache();
            }
        }
        catch (Exception e)
        {
            Logger.Error(e.ToString());
        }
    }

    private static void Initialize()
    {
        Logger.Open();
        DllLoader.LoadLib();
        MinHook.MH_Initialize();
    }

    private static async Task<nuint> WaitForGame(CancellationToken token)
    {
        nuint addr;
        while ((addr = Scanner.FindLibUnity()) == 0)
        {
            await Task.Delay(2000, token);
        }
        return addr;
    }
}