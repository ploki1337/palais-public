using ImGuiNET;
using palais.Core.Interop;
using palais.Menu.Core;
using System.Runtime.InteropServices;

namespace palais.Core;

public static unsafe class Input
{
    private static bool _init;
    private static IntPtr _originalWndProc;
    private static IntPtr _imGuiContext;
    private static readonly WndProcDelegate _hookDelegate = WndProcDetour;

    private delegate IntPtr WndProcDelegate(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW", CharSet = CharSet.Unicode)]
    private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

    [DllImport("user32.dll", EntryPoint = "CallWindowProcW", CharSet = CharSet.Unicode)]
    private static extern IntPtr CallWindowProc(IntPtr lpPrevWndFunc, IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    private static Dictionary<int, bool> _toggleStates = new();

    public static bool IsBindActive(int key, KeybindMode mode)
    {
        switch (mode)
        {
            case KeybindMode.Always:
                return true;
            case KeybindMode.Never:
                return false;
            case KeybindMode.Hold:
                if (key <= 0) return false;
                return (Native.GetAsyncKeyState(key) & 0x8000) != 0;
            case KeybindMode.Toggle:
                if (key <= 0) return false;
                if ((Native.GetAsyncKeyState(key) & 1) != 0)
                {
                    if (!_toggleStates.ContainsKey(key)) _toggleStates[key] = false;
                    _toggleStates[key] = !_toggleStates[key];
                }
                return _toggleStates.ContainsKey(key) && _toggleStates[key];
            default:
                return false;
        }
    }

    public static void Initialize(IntPtr hwnd, IntPtr imGuiContext)
    {
        if (_init) return;
        _imGuiContext = imGuiContext;
        IntPtr hookPtr = Marshal.GetFunctionPointerForDelegate(_hookDelegate);
        _originalWndProc = SetWindowLongPtr(hwnd, -4, hookPtr);
        _init = true;
    }

    private static IntPtr WndProcDetour(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
    {
        if (!_init) return CallWindowProc(_originalWndProc, hWnd, msg, wParam, lParam);

        var oldCtx = ImGui.GetCurrentContext();
        if (_imGuiContext != IntPtr.Zero && oldCtx != _imGuiContext)
        {
            ImGui.SetCurrentContext(_imGuiContext);
        }

        var io = ImGui.GetIO();

        switch (msg)
        {
            case 0x020A:
                io.AddMouseWheelEvent(0.0f, (short)((wParam.ToInt64() >> 16) & 0xFFFF) / 120.0f);
                break;
            case 0x0100:
            case 0x0104:
                if (wParam.ToInt64() < 256) io.AddKeyEvent(ConvertKey((int)wParam), true);
                break;
            case 0x0101:
            case 0x0105:
                if (wParam.ToInt64() < 256) io.AddKeyEvent(ConvertKey((int)wParam), false);
                break;
            case 0x0102:
                io.AddInputCharacter((uint)wParam);
                break;
        }

        if (io.WantCaptureKeyboard)
        {
            if (msg == 0x0100 || msg == 0x0102) return IntPtr.Zero;
        }

        return CallWindowProc(_originalWndProc, hWnd, msg, wParam, lParam);
    }

    private static ImGuiKey ConvertKey(int key)
    {
        switch (key)
        {
            case 0x09: return ImGuiKey.Tab;
            case 0x0D: return ImGuiKey.Enter;
            case 0x1B: return ImGuiKey.Escape;
            case 0x08: return ImGuiKey.Backspace;
            case 0x2E: return ImGuiKey.Delete;
            case 0x20: return ImGuiKey.Space;
            case 0x11: return ImGuiKey.ModCtrl;
            case 0x10: return ImGuiKey.ModShift;
            case 0x12: return ImGuiKey.ModAlt;
            default:
                if (key >= '0' && key <= '9') return ImGuiKey._0 + (key - '0');
                if (key >= 'A' && key <= 'Z') return ImGuiKey.A + (key - 'A');
                return ImGuiKey.None;
        }
    }
}