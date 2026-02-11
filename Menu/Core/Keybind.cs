namespace palais.Menu.Core;

public enum KeybindMode
{
    Always,
    Hold,
    Toggle,
    Never
}

public class Keybind
{
    public int Key { get; set; } = 0;
    public KeybindMode Mode { get; set; } = KeybindMode.Hold;

    public Keybind(int key = 0, KeybindMode mode = KeybindMode.Hold)
    {
        Key = key;
        Mode = mode;
    }

    public string GetName()
    {
        if (Key == 0) return "none";

        if (Key >= 65 && Key <= 90) return ((char)Key).ToString();
        if (Key >= 48 && Key <= 57) return ((char)Key).ToString();
        if (Key >= 112 && Key <= 123) return "F" + (Key - 111);

        return Key switch
        {
            1 => "M1",
            2 => "M2",
            4 => "M3",
            5 => "M4",
            6 => "M5",
            8 => "back",
            9 => "tab",
            13 => "enter",
            16 => "shift",
            17 => "ctrl",
            18 => "alt",
            20 => "caps",
            27 => "esc",
            32 => "space",
            45 => "ins",
            46 => "del",
            _ => "Key" + Key
        };
    }
}