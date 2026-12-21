namespace Minecraft.Domain.Contracts
{
    /// <summary>
    /// Bảng mã định danh duy nhất cho các loại vật phẩm (Item) trong túi đồ (Inventory), Hotbar và công thức chế tạo (Recipe).
    /// <para>
    /// <b>Quy ước phân dải ID giữa 2 phân hệ:</b>
    /// <list type="bullet">
    ///   <item><b>0:</b> <see cref="None"/> (ô trống).</item>
    ///   <item><b>1 .. 99:</b> Các vật phẩm dạng khối (<c>BlockItem</c>) có mã số trùng khớp 1-1 với <see cref="BlockId"/> để chuyển đổi trực tiếp khi đặt/phá khối.</item>
    ///   <item><b>100 .. 199:</b> Nguyên liệu trung gian và công cụ/vũ khí (<c>ToolItem</c> - Quy tắc R4, R6: stack tối đa 1).</item>
    ///   <item><b>200 .. 299:</b> Thức ăn hồi phục thanh đói (<c>FoodItem</c> - Quy tắc R8).</item>
    /// </list>
    /// </para>
    /// </summary>
    public enum ItemId : ushort
    {
        /// <summary>Không có vật phẩm (ô trống trong Inventory).</summary>
        None = 0,

        // --- Dải 1..99: Vật phẩm khối (khớp trực tiếp với BlockId) ---
        Bedrock = 1,
        Stone = 2,
        Dirt = 3,
        Grass = 4,
        Wood = 5,
        Leaves = 6,
        Sand = 7,
        Planks = 8,
        CraftingTable = 9,
        Cobblestone = 10,
        CoalOre = 11,
        IronOre = 12,
        GoldOre = 13,
        DiamondOre = 14,
        Bricks = 15,
        Glass = 16,
        Bookshelf = 17,
        Glowstone = 18,
        Snow = 19,
        Water = 20,
        Obsidian = 21,
        StoneBricks = 22,
        MossyCobblestone = 23,
        Sandstone = 24,
        IronBlock = 25,
        GoldBlock = 26,
        DiamondBlock = 27,
        EmeraldBlock = 28,
        RedstoneBlock = 29,
        CoalBlock = 30,
        Tnt = 31,
        Pumpkin = 32,
        Melon = 33,
        SprucePlanks = 34,
        BirchPlanks = 35,
        NetherBricks = 36,
        QuartzBlock = 37,
        WhiteWool = 38,
        RedWool = 39,
        BlueWool = 40,
        Furnace = 41,

        // --- Dải 100..199: Nguyên liệu & Công cụ (ToolItem) ---
        /// <summary>Que gỗ dùng làm cán công cụ.</summary>
        Stick = 100,

        /// <summary>Cúp gỗ giúp đào đá nhanh hơn tay không (Quy tắc R4).</summary>
        WoodenPickaxe = 101,

        /// <summary>Cúp đá có tốc độ đào và độ bền cao hơn cúp gỗ.</summary>
        StonePickaxe = 102,

        /// <summary>Kiếm gỗ dùng chiến đấu với Zombie/Mob (Use Case của B).</summary>
        WoodenSword = 103,

        /// <summary>Rìu gỗ hỗ trợ chặt các khối gỗ nhanh hơn.</summary>
        WoodenAxe = 104,

        /// <summary>Cúp kim cương siêu cấp có tốc độ khai thác nhanh nhất.</summary>
        DiamondPickaxe = 105,

        /// <summary>Thỏi sắt thu được sau khi luyện quặng sắt với than.</summary>
        IronIngot = 106,

        /// <summary>Cúp sắt (Tier Iron, độ bền 250) cho phép khai thác Vàng và Kim cương.</summary>
        IronPickaxe = 107,

        // --- Nguyên liệu mở rộng (108..124) ---
        Coal = 108,
        Charcoal = 109,
        GoldIngot = 110,
        Diamond = 111,
        Emerald = 112,
        Redstone = 113,
        GlowstoneDust = 114,
        Flint = 115,
        Leather = 116,
        Feather = 117,
        String = 118,
        Bone = 119,
        Gunpowder = 120,
        Bucket = 121,
        WaterBucket = 122,
        LavaBucket = 123,
        Arrow = 124,

        // --- Bộ công cụ & vũ khí đầy đủ Gỗ / Đá / Sắt / Vàng / Kim cương / Cung (125..139) ---
        WoodenShovel = 125,
        StoneSword = 126,
        StoneAxe = 127,
        StoneShovel = 128,
        IronSword = 129,
        IronAxe = 130,
        IronShovel = 131,
        GoldenSword = 132,
        GoldenPickaxe = 133,
        GoldenAxe = 134,
        GoldenShovel = 135,
        DiamondSword = 136,
        DiamondAxe = 137,
        DiamondShovel = 138,
        Bow = 139,

        // --- Trứng sinh quái (Spawn Eggs, v1.9.0) ---
        ZombieSpawnEgg = 140,
        CowSpawnEgg = 141,

        // --- Dải 200..299: Thức ăn (FoodItem) ---
        /// <summary>Táo rơi ra từ tán lá cây, ăn để hồi điểm đói.</summary>
        Apple = 200,

        /// <summary>Thịt bò sống thu được từ Mob hiền lành (Cow).</summary>
        RawBeef = 201,

        /// <summary>Thịt bò chín hồi nhiều điểm đói hơn thịt sống.</summary>
        CookedBeef = 202,

        // --- Thức ăn mở rộng (203..212) ---
        GoldenApple = 203,
        Bread = 204,
        Carrot = 205,
        BakedPotato = 206,
        RawPorkchop = 207,
        CookedPorkchop = 208,
        RawChicken = 209,
        CookedChicken = 210,
        MelonSlice = 211,
        Cookie = 212
    }
}

