using System.Runtime.InteropServices;
using palais.Utils;

namespace palais.Core;

public static class Scanner
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int MessageBox(IntPtr hwnd, string text, string caption, uint type);

    public static nuint FindLibUnity()
    {
        const nuint preferred = 0x04000000;

        if (Check(preferred)) return preferred;

        Logger.Log("scanning for libunity...");

        for (nuint addr = 0x02000000; addr < 0xB0000000; addr += 0x100000)
        {
            if (Check(addr))
            {
                Logger.Log($"found: {addr:X}");

                if (addr != preferred)
                {
                    MessageBox(IntPtr.Zero, "allocation failed: failed to find libunity.so", "allocation error", 0);
                    Environment.Exit(1337);
                    return 0;
                }

                return addr;
            }
        }
        return 0;
    }

    private static bool Check(nuint addr)
    {
        if (Memory.Read(addr, out int header))
        {
            return header == 0x464C457F; // .elf
        }
        return false;
    }
}