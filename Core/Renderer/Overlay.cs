using ImGuiNET;
using palais.Core.Interop;
using palais.Features.Combat;
using palais.Features.Visuals;
using palais.Features.Visuals.World;
using palais.Menu.Core;
using palais.Menu.Graphics;
using palais.Menu.Input;
using palais.Menu.UI;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace palais.Core.Renderer;

internal static unsafe class Overlay
{
    private static bool _init;
    private static IntPtr _hwnd;
    private static bool _showMenu = true;
    private delegate bool SwapBuffersDelegate(IntPtr hdc);
    private static SwapBuffersDelegate _originalSwapBuffers = null!;

    private static ImGuiRender _renderer = null!;

    private static EngineTime _menuTime = null!;
    private static InputService _menuInput = null!;
    private static ImGuiRenderer _menuRenderer = null!;
    private static WidgetSystem _widgetSystem = null!;
    private static Menu.CheatMenu _menu = null!;
    private static AnimationController _animController = null!;

    private static Esp _esp = null!;
    private static Aimbot _aimbot = null!;
    private static Triggerbot _triggerbot = null!;
    private static DropEsp _dropEsp = null!;

    public static void Setup()
    {
        _esp = new Esp();
        _aimbot = new Aimbot();
        _triggerbot = new Triggerbot();
        _dropEsp = new DropEsp();

        IntPtr module = NativeLibrary.Load("opengl32.dll");
        IntPtr addr = NativeLibrary.GetExport(module, "wglSwapBuffers");

        void* pOrig;
        MinHook.MH_CreateHook((void*)addr, (delegate* unmanaged[Stdcall]<IntPtr, bool>)&DetourSwapBuffers, &pOrig);
        _originalSwapBuffers = Marshal.GetDelegateForFunctionPointer<SwapBuffersDelegate>((IntPtr)pOrig);
        MinHook.MH_EnableHook((void*)addr);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static bool DetourSwapBuffers(IntPtr hdc)
    {
        if (!_init)
        {
            _hwnd = Native.WindowFromDC(hdc);
            if (_hwnd != IntPtr.Zero)
            {
                GL.LoadProcs();
                _renderer = new ImGuiRender();
                Input.Initialize(_hwnd, _renderer.Context);

                _menuTime = new EngineTime();
                _menuInput = new InputService();
                _menuRenderer = new ImGuiRenderer();
                _animController = new AnimationController();
                _widgetSystem = new WidgetSystem(_menuRenderer, _menuInput, _animController);
                _menu = new Menu.CheatMenu(_menuRenderer, _menuInput, _widgetSystem, _animController);

                _init = true;
            }
        }

        if (!_init) return _originalSwapBuffers(hdc);

        Native.GetClientRect(_hwnd, out var rect);
        Vector2 screenSize = new Vector2(rect.Right - rect.Left, rect.Bottom - rect.Top);

        if (_renderer != null)
        {
            var io = ImGui.GetIO();

            io.NativePtr->IniFilename = null;

            if (Native.GetCursorPos(out var p) && Native.ScreenToClient(_hwnd, ref p))
                io.AddMousePosEvent((float)p.X, (float)p.Y);

            io.MouseDown[0] = (Native.GetAsyncKeyState(0x01) & 0x8000) != 0;
            io.MouseDown[1] = (Native.GetAsyncKeyState(0x02) & 0x8000) != 0;

            if ((Native.GetAsyncKeyState(0x2D) & 1) != 0 || (Native.GetAsyncKeyState(0x2E) & 1) != 0)
            {
                _showMenu = !_showMenu;
                io.MouseDrawCursor = false;
                io.WantCaptureMouse = _showMenu;
                io.WantCaptureKeyboard = _showMenu;
            }

            _renderer.Render(screenSize, () =>
            {
                _esp?.Run(screenSize);
                _dropEsp?.Run(screenSize);
                _aimbot?.Run(screenSize);
                _triggerbot?.Run();

                _menuTime.Update();
                _menuInput.Update();

                ImGui.SetNextWindowPos(Vector2.Zero);
                ImGui.SetNextWindowSize(screenSize);
                ImGui.Begin("palais_overlay",
                    ImGuiWindowFlags.NoTitleBar |
                    ImGuiWindowFlags.NoResize |
                    ImGuiWindowFlags.NoMove |
                    ImGuiWindowFlags.NoBackground |
                    ImGuiWindowFlags.NoInputs |
                    ImGuiWindowFlags.NoScrollbar |
                    ImGuiWindowFlags.NoBringToFrontOnFocus);

                _menuRenderer.SetDrawList(ImGui.GetWindowDrawList());
                _menuRenderer.SetOffset(Vector2.Zero);
                _menuInput.SetOffset(Vector2.Zero);

                _menu.RenderOverlay(_menuTime.DeltaTime, _showMenu);

                ImGui.End();

                float targetAlpha = _showMenu ? 1.0f : 0.0f;
                float menuAlpha = _animController.Lerp("global_menu_fade", targetAlpha, 12f, _menuTime.DeltaTime);

                if (menuAlpha > 0.01f)
                {
                    ImGui.SetNextWindowSize(new Vector2(800, 650), ImGuiCond.FirstUseEver);

                    ImGuiWindowFlags flags = ImGuiWindowFlags.NoTitleBar |
                                           ImGuiWindowFlags.NoResize |
                                           ImGuiWindowFlags.NoBackground |
                                           ImGuiWindowFlags.NoScrollbar |
                                           ImGuiWindowFlags.NoMove;

                    if (!_showMenu) flags |= ImGuiWindowFlags.NoInputs;

                    ImGui.Begin("palais", flags);

                    var winPos = ImGui.GetWindowPos();
                    if (_showMenu)
                    {
                        var mousePos = ImGui.GetMousePos();
                        bool onHeader = (mousePos.X >= winPos.X && mousePos.X <= winPos.X + 800) &&
                                        (mousePos.Y >= winPos.Y && mousePos.Y <= winPos.Y + 40);

                        if (onHeader && io.MouseDown[0] && !_widgetSystem.IsInteracting)
                        {
                            ImGui.SetWindowPos(winPos + io.MouseDelta);
                        }
                    }

                    var drawList = ImGui.GetWindowDrawList();
                    winPos = ImGui.GetWindowPos();

                    _menuRenderer.SetDrawList(drawList);
                    _menuRenderer.SetOffset(winPos);
                    _menuInput.SetOffset(winPos);

                    _menuRenderer.PushOpacity(menuAlpha, 0, 0, 0, 0);

                    _widgetSystem.BeginFrame(_menuTime.DeltaTime);
                    _menu.RenderMenu(_menuTime.DeltaTime);
                    _widgetSystem.RenderOverlay();

                    _menuRenderer.PopOpacity();

                    ImGui.End();
                }
            });
        }
        return _originalSwapBuffers(hdc);
    }
}