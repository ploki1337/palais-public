using System.Collections.Frozen;
using System.Numerics;

namespace palais.Game.SDK.Data;

public static class Bones
{
    public static readonly int[] Ids =
    [
        Offsets.Bones.Neck,
        Offsets.Bones.Spine1,
        Offsets.Bones.Hip,
        Offsets.Bones.LeftUpperArm,
        Offsets.Bones.LeftForeArm,
        Offsets.Bones.LeftHand,
        Offsets.Bones.RightUpperArm,
        Offsets.Bones.RightForeArm,
        Offsets.Bones.RightHand,
        Offsets.Bones.LeftLeg,
        Offsets.Bones.LeftFoot,
        Offsets.Bones.RightLeg,
        Offsets.Bones.RightFoot
    ];

    public static readonly (int, int)[] Connections =
    [
        (0, 1),
        (1, 2),
        (0, 3),
        (3, 4),
        (4, 5),
        (0, 6),
        (6, 7),
        (7, 8),
        (2, 9),
        (9, 10),
        (2, 11),
        (11, 12)
    ];

    public struct Hitbox
    {
        public bool IsBox;
        public Vector3 Center;
        public Vector3 Size;
        public float Radius;
        public float Height;
        public int Direction;
    }

    public static readonly FrozenDictionary<int, Hitbox> Hitboxes = new Dictionary<int, Hitbox>
    {
        [0x10] = new() { IsBox = false, Center = new Vector3(0.0000f, 0.1000f, -0.0150f), Radius = 0.1094f, Height = 0.3005f, Direction = 1 },
        [0x14] = new() { IsBox = false, Center = new Vector3(0.0000f, 0.0560f, -0.0230f), Radius = 0.0776f, Height = 0.1934f, Direction = 1 },
        [0x1C] = new() { IsBox = true, Center = new Vector3(0.0000f, -0.0100f, 0.0014f), Size = new Vector3(0.3254f, 0.1884f, 0.2497f) },
        [0x20] = new() { IsBox = true, Center = new Vector3(0.0000f, 0.1167f, 0.0013f), Size = new Vector3(0.3654f, 0.2567f, 0.2315f) },
        [0x24] = new() { IsBox = false, Center = new Vector3(-0.0933f, -0.0125f, 0.0000f), Radius = 0.0926f, Height = 0.2486f, Direction = 0 },
        [0x28] = new() { IsBox = false, Center = new Vector3(-0.1420f, 0.0000f, 0.0000f), Radius = 0.0700f, Height = 0.3124f, Direction = 0 },
        [0x2C] = new() { IsBox = false, Center = new Vector3(-0.1141f, 0.0000f, -0.0000f), Radius = 0.0600f, Height = 0.3460f, Direction = 0 },
        [0x30] = new() { IsBox = true, Center = new Vector3(-0.0466f, -0.0140f, -0.0090f), Size = new Vector3(0.1511f, 0.0798f, 0.0994f) },
        [0x34] = new() { IsBox = false, Center = new Vector3(0.0933f, 0.0162f, -0.0000f), Radius = 0.0926f, Height = 0.2486f, Direction = 0 },
        [0x38] = new() { IsBox = false, Center = new Vector3(0.1141f, -0.0000f, -0.0001f), Radius = 0.0600f, Height = 0.3460f, Direction = 0 },
        [0x3C] = new() { IsBox = false, Center = new Vector3(0.1420f, -0.0000f, -0.0000f), Radius = 0.0700f, Height = 0.3124f, Direction = 0 },
        [0x40] = new() { IsBox = true, Center = new Vector3(0.0466f, 0.0186f, 0.0090f), Size = new Vector3(0.1511f, 0.0798f, 0.0994f) },
        [0x44] = new() { IsBox = true, Center = new Vector3(0.0000f, 0.0000f, 0.0002f), Size = new Vector3(0.3390f, 0.1367f, 0.2543f) },
        [0x48] = new() { IsBox = false, Center = new Vector3(-0.2156f, 0.0067f, 0.0103f), Radius = 0.0980f, Height = 0.5744f, Direction = 0 },
        [0x4C] = new() { IsBox = false, Center = new Vector3(-0.2059f, -0.0079f, 0.0000f), Radius = 0.0830f, Height = 0.5760f, Direction = 0 },
        [0x54] = new() { IsBox = true, Center = new Vector3(0.0419f, 0.0227f, -0.0019f), Size = new Vector3(0.2887f, 0.0876f, 0.1218f) },
        [0x58] = new() { IsBox = false, Center = new Vector3(0.2156f, 0.0067f, -0.0103f), Radius = 0.0980f, Height = 0.5744f, Direction = 0 },
        [0x5C] = new() { IsBox = false, Center = new Vector3(0.2059f, -0.0079f, 0.0000f), Radius = 0.0830f, Height = 0.5760f, Direction = 0 },
        [0x64] = new() { IsBox = true, Center = new Vector3(-0.0374f, -0.0299f, 0.0025f), Size = new Vector3(0.2887f, 0.0876f, 0.1218f) },
    }.ToFrozenDictionary();
}