using ImGuiNET;
using System.Numerics;
using palais.Menu.Core;
using palais.Core.Interop;

namespace palais.Menu.Input;

public class InputService : IInputService
{
    private Vector2 _offset = Vector2.Zero;
    private Vector2 _absMousePos;

    public Vector2 MousePos => _absMousePos - _offset;
    public bool IsMouseDown { get; private set; }
    public bool IsMouseClicked { get; private set; }
    public bool IsRightMouseClicked { get; private set; }
    public int MouseWheelDelta { get; private set; }
    public List<char> InputBuffer { get; } = new List<char>();

    public void SetOffset(Vector2 offset) => _offset = offset;
    public Vector2 GetOffset() => _offset;

    public void Update()
    {
        var io = ImGui.GetIO();
        _absMousePos = io.MousePos;
        IsMouseDown = io.MouseDown[0];
        IsMouseClicked = io.MouseClicked[0];
        IsRightMouseClicked = io.MouseClicked[1];
        MouseWheelDelta = (int)(io.MouseWheel * 120);

        InputBuffer.Clear();
        for (int i = 0; i < io.InputQueueCharacters.Size; i++)
        {
            InputBuffer.Add((char)io.InputQueueCharacters[i]);
        }
    }

    public bool IsHovering(float x, float y, float w, float h)
    {
        return MousePos.X >= x && MousePos.X <= x + w && MousePos.Y >= y && MousePos.Y <= y + h;
    }

    public bool IsKeyDown(ImGuiKey key) => ImGui.IsKeyDown(key);
    public bool IsKeyPressed(ImGuiKey key) => ImGui.IsKeyPressed(key, false);

    public bool IsKeyHeld(int vk)
    {
        if (vk <= 0) return false;
        return (Native.GetAsyncKeyState(vk) & 0x8000) != 0;
    }

    public bool IsKeyClicked(int vk)
    {
        if (vk <= 0) return false;
        return (Native.GetAsyncKeyState(vk) & 1) != 0;
    }

    public int GetFirstPressedKey()
    {
        for (int i = 1; i < 255; i++)
        {
            if (i == 1 || i == 2) continue;

            if ((Native.GetAsyncKeyState(i) & 1) != 0)
            {
                return i;
            }
        }
        return 0;
    }
}