using System.Numerics;
using ImGuiNET;

namespace palais.Menu.Core;

public interface IInputService
{
    Vector2 MousePos { get; }
    bool IsMouseDown { get; }
    bool IsMouseClicked { get; }
    bool IsRightMouseClicked { get; }
    int MouseWheelDelta { get; }
    List<char> InputBuffer { get; }

    bool IsKeyDown(ImGuiKey key);
    bool IsKeyPressed(ImGuiKey key);
    bool IsKeyHeld(int vk);
    bool IsKeyClicked(int vk);
    int GetFirstPressedKey();

    bool IsHovering(float x, float y, float w, float h);
    void Update();

    void SetOffset(Vector2 offset);
    Vector2 GetOffset();
}