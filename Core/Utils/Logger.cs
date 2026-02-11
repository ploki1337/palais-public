using Microsoft.Win32.SafeHandles;
using palais.Core.Interop;

namespace palais.Utils;

internal static class Logger
{
    public static void Open()
    {
        if (!Native.AttachConsole(0xFFFFFFFF)) Native.AllocConsole();

        var hOut = Native.GetStdHandle(-11);
        if (hOut != IntPtr.Zero)
        {
            var writer = new StreamWriter(new FileStream(new SafeFileHandle(hOut, false), FileAccess.Write)) { AutoFlush = true };
            Console.SetOut(writer);
        }
        Console.Title = "@palaisdlc // powered by zeroavg hypervisor";
        Console.OutputEncoding = System.Text.Encoding.UTF8;
    }

    public static void Log(string msg) => Console.WriteLine($"[+] {msg}");
    public static void Error(string msg) => Console.WriteLine($"[!] {msg}");
}