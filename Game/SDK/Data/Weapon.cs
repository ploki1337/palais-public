namespace palais.Game.SDK.Data;

public static class Weapon
{
    public static string? GetName(int id)
    {
        return id switch
        {
            11 => "G22",
            12 => "USP",
            13 => "P350",
            15 => "Deagle",
            16 => "TEC-9",
            17 => "F/S",
            18 => "Berettas",
            19 => "WaterGun",

            32 => "UMP45",
            33 => "Akimbo Uzi",
            34 => "MP7",
            35 => "P90",
            36 => "MP5",
            37 => "Mac10",

            42 => "VAL",
            43 => "M4A1",
            44 => "AKR",
            45 => "AKR12",
            46 => "M4",
            47 => "M16",
            48 => "FAMAS",
            49 => "FN FAL",
            51 => "AWM",
            52 => "M40",
            53 => "M110",
            54 => "Mallard",

            62 => "SM1014",
            63 => "FabM",
            64 => "M60",
            65 => "SPAS",

            66 => "Railgun",
            68 => "SF-Shot",
            69 => "SF-P90",

            70 => "Knife",
            71 => "Bayonet",
            72 => "Karambit",
            73 => "Kommando",
            74 => "Rose",
            75 => "Butterfly",
            76 => "Survivor",
            77 => "Flip",
            78 => "Kunai",
            79 => "Scorpion",
            80 => "Tanto",
            81 => "Dagger",
            82 => "Kukri",
            83 => "Stilet",
            84 => "Candy",
            85 => "Mantis",
            86 => "Fang",
            88 => "Sting",
            89 => "Hands",

            91 => "HE",
            92 => "Smoke",
            93 => "Flash",
            94 => "Molotov",
            95 => "Inc",
            96 => "RoseNade",
            97 => "Ev-Molo",
            99 => "Snowball",

            100 => "C4",
            101 => "Defuser",
            102 => "Kit",

            110 => "Vest",
            111 => "Helmet",

            _ => null
        };
    }

    public static int GetMaxClip(int id)
    {
        return id switch
        {
            11 => 20, // G22
            12 => 12, // USP
            13 => 13, // P350
            15 => 7,  // Deagle
            16 => 18, // TEC-9
            17 => 20, // F/S
            18 => 60, // Berettas

            32 => 25, // UMP45
            33 => 80, // Akimbo Uzi
            34 => 30, // MP7
            35 => 50, // P90
            36 => 30, // MP5
            37 => 30, // Mac10

            42 => 25, // VAL
            43 => 25, // M4A1
            44 => 30, // AKR
            45 => 30, // AKR12
            46 => 30, // M4
            47 => 30, // M16
            48 => 30, // FAMAS
            49 => 30, // FN FAL

            51 => 5, // AWM
            52 => 7, // M40
            53 => 10, // M110
            54 => 2, // Mallard

            62 => 7,  // SM1014
            63 => 7,  // FabM
            64 => 100,// M60
            65 => 8,  // SPAS

            _ => 0
        };
    }
}