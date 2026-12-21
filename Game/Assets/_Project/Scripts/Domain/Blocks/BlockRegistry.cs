using System;
using System.Collections.Generic;
using Minecraft.Domain.Contracts;
using Minecraft.Domain.Items;

namespace Minecraft.Domain.Blocks
{
    /// <summary>
    /// Sổ đăng ký và quản lý các loại khối (<see cref="BlockType"/>) trong thế giới.
    /// <para>
    /// <b>Nguyên lý OOP áp dụng (dùng khi vấn đáp):</b>
    /// <list type="bullet">
    ///   <item><b>Đóng gói (Encapsulation - Tiêu chí 13):</b> Bảng tra cứu <c>_definitions</c> được khai báo <c>private readonly</c>, bảo vệ danh mục khối khỏi việc sửa đổi bất hợp pháp ngoài luồng.</item>
    ///   <item><b>Thực thi quy tắc nghiệp vụ (Quy tắc R5 - Tiêu chí 3):</b> Khởi tạo bảng ánh xạ khối sang vật phẩm rơi khi bị phá hủy.</item>
    ///   <item><b>Dễ mở rộng (Open/Closed Principle - Tiêu chí 12):</b> Cho phép đăng ký thêm các khối mới (ví dụ: khối Quặng, Obsidian) mà không cần sửa đổi các hàm điều phối của World.</item>
    /// </list>
    /// </para>
    /// </summary>
    public sealed class BlockRegistry
    {
        private readonly Dictionary<BlockId, BlockType> _definitions = new Dictionary<BlockId, BlockType>();

        /// <summary>
        /// Đăng ký một kiểu khối mới vào sổ quản lý.
        /// </summary>
        /// <param name="blockType">Đối tượng kiểu khối cần đăng ký.</param>
        /// <exception cref="ArgumentNullException">Ném ra nếu <paramref name="blockType"/> null.</exception>
        /// <exception cref="ArgumentException">Ném ra nếu <see cref="BlockType.Id"/> đã được đăng ký trước đó.</exception>
        public void Register(BlockType blockType)
        {
            if (blockType == null)
            {
                throw new ArgumentNullException(nameof(blockType));
            }

            if (_definitions.ContainsKey(blockType.Id))
            {
                throw new ArgumentException($"Khối có ID '{blockType.Id}' đã tồn tại trong Registry.", nameof(blockType));
            }

            _definitions.Add(blockType.Id, blockType);
        }

        /// <summary>
        /// Lấy thông tin kiểu khối theo mã định danh.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Ném ra nếu ID chưa được đăng ký.</exception>
        public BlockType Get(BlockId id)
        {
            if (_definitions.TryGetValue(id, out BlockType type))
            {
                return type;
            }

            throw new KeyNotFoundException($"Không tìm thấy BlockType cho mã '{id}'.");
        }

        /// <summary>
        /// Thử lấy thông tin kiểu khối theo mã định danh.
        /// </summary>
        public bool TryGet(BlockId id, out BlockType blockType)
        {
            return _definitions.TryGetValue(id, out blockType);
        }

        /// <summary>
        /// Kiểm tra mã khối đã được đăng ký hay chưa.
        /// </summary>
        public bool Contains(BlockId id)
        {
            return _definitions.ContainsKey(id);
        }

        /// <summary>
        /// Khởi tạo Registry mặc định chứa toàn bộ các khối cốt lõi của trò chơi.
        /// Đáp ứng Quy tắc R5: Đá vỡ rơi Cobblestone, Cỏ rơi Đất, Lá rụng rơi Không khí, v.v.
        /// </summary>
        public static BlockRegistry CreateDefault()
        {
            BlockRegistry registry = new BlockRegistry();

            // Air
            registry.Register(new BlockType(
                id: BlockId.Air,
                name: "Air",
                isSolid: false,
                isTransparent: true,
                hardness: 0.0f,
                dropItemId: ItemId.None,
                topTextureIndex: 0,
                bottomTextureIndex: 0,
                sideTextureIndex: 0
            ));

            // Bedrock (Quy tắc R1: Hardness = -1 không thể phá trong Survival)
            registry.Register(new BlockType(
                id: BlockId.Bedrock,
                name: "Bedrock",
                isSolid: true,
                isTransparent: false,
                hardness: -1.0f,
                dropItemId: ItemId.None,
                topTextureIndex: 1,
                bottomTextureIndex: 1,
                sideTextureIndex: 1
            ));

            // Stone (Quy tắc R5: phá Stone rơi Cobblestone)
            registry.Register(new BlockType(
                id: BlockId.Stone,
                name: "Stone",
                isSolid: true,
                isTransparent: false,
                hardness: 1.5f,
                dropItemId: ItemId.Cobblestone,
                topTextureIndex: 2,
                bottomTextureIndex: 2,
                sideTextureIndex: 2,
                requiredToolTier: ToolTier.Wood,
                preferredTool: ToolType.Pickaxe
            ));

            // Dirt
            registry.Register(new BlockType(
                id: BlockId.Dirt,
                name: "Dirt",
                isSolid: true,
                isTransparent: false,
                hardness: 0.5f,
                dropItemId: ItemId.Dirt,
                topTextureIndex: 3,
                bottomTextureIndex: 3,
                sideTextureIndex: 3,
                preferredTool: ToolType.Shovel
            ));

            // Grass (Quy tắc R5: phá Grass rơi Dirt)
            registry.Register(new BlockType(
                id: BlockId.Grass,
                name: "Grass Block",
                isSolid: true,
                isTransparent: false,
                hardness: 0.6f,
                dropItemId: ItemId.Dirt,
                topTextureIndex: 4,
                bottomTextureIndex: 3,
                sideTextureIndex: 5,
                preferredTool: ToolType.Shovel
            ));

            // Wood (Thân gỗ)
            registry.Register(new BlockType(
                id: BlockId.Wood,
                name: "Wood Log",
                isSolid: true,
                isTransparent: false,
                hardness: 2.0f,
                dropItemId: ItemId.Wood,
                topTextureIndex: 7,
                bottomTextureIndex: 7,
                sideTextureIndex: 6,
                preferredTool: ToolType.Axe
            ));

            // Leaves (Tán lá - trong suốt, phá rơi None trừ khi dùng kéo)
            registry.Register(new BlockType(
                id: BlockId.Leaves,
                name: "Leaves",
                isSolid: true,
                isTransparent: true,
                hardness: 0.2f,
                dropItemId: ItemId.None,
                topTextureIndex: 8,
                bottomTextureIndex: 8,
                sideTextureIndex: 8
            ));

            // Sand
            registry.Register(new BlockType(
                id: BlockId.Sand,
                name: "Sand",
                isSolid: true,
                isTransparent: false,
                hardness: 0.5f,
                dropItemId: ItemId.Sand,
                topTextureIndex: 9,
                bottomTextureIndex: 9,
                sideTextureIndex: 9,
                preferredTool: ToolType.Shovel
            ));

            // Planks (Ván gỗ)
            registry.Register(new BlockType(
                id: BlockId.Planks,
                name: "Wood Planks",
                isSolid: true,
                isTransparent: false,
                hardness: 2.0f,
                dropItemId: ItemId.Planks,
                topTextureIndex: 10,
                bottomTextureIndex: 10,
                sideTextureIndex: 10,
                preferredTool: ToolType.Axe
            ));

            // Crafting Table
            registry.Register(new BlockType(
                id: BlockId.CraftingTable,
                name: "Crafting Table",
                isSolid: true,
                isTransparent: false,
                hardness: 2.5f,
                dropItemId: ItemId.CraftingTable,
                topTextureIndex: 11,
                bottomTextureIndex: 10,
                sideTextureIndex: 12,
                preferredTool: ToolType.Axe
            ));

            // Cobblestone (Đá cuội)
            registry.Register(new BlockType(
                id: BlockId.Cobblestone,
                name: "Cobblestone",
                isSolid: true,
                isTransparent: false,
                hardness: 2.0f,
                dropItemId: ItemId.Cobblestone,
                topTextureIndex: 13,
                bottomTextureIndex: 13,
                sideTextureIndex: 13,
                requiredToolTier: ToolTier.Wood,
                preferredTool: ToolType.Pickaxe
            ));

            // Coal Ore (Quặng than)
            registry.Register(new BlockType(
                id: BlockId.CoalOre,
                name: "Coal Ore",
                isSolid: true,
                isTransparent: false,
                hardness: 3.0f,
                dropItemId: ItemId.CoalOre,
                topTextureIndex: 14,
                bottomTextureIndex: 14,
                sideTextureIndex: 14,
                requiredToolTier: ToolTier.Wood,
                preferredTool: ToolType.Pickaxe
            ));

            // Iron Ore (Quặng sắt)
            registry.Register(new BlockType(
                id: BlockId.IronOre,
                name: "Iron Ore",
                isSolid: true,
                isTransparent: false,
                hardness: 3.0f,
                dropItemId: ItemId.IronOre,
                topTextureIndex: 15,
                bottomTextureIndex: 15,
                sideTextureIndex: 15,
                requiredToolTier: ToolTier.Stone,
                preferredTool: ToolType.Pickaxe
            ));

            // Gold Ore (Quặng vàng)
            registry.Register(new BlockType(
                id: BlockId.GoldOre,
                name: "Gold Ore",
                isSolid: true,
                isTransparent: false,
                hardness: 3.0f,
                dropItemId: ItemId.GoldOre,
                topTextureIndex: 16,
                bottomTextureIndex: 16,
                sideTextureIndex: 16,
                requiredToolTier: ToolTier.Iron,
                preferredTool: ToolType.Pickaxe
            ));

            // Diamond Ore (Quặng kim cương - chuẩn 1.8 Hardness = 3.0)
            registry.Register(new BlockType(
                id: BlockId.DiamondOre,
                name: "Diamond Ore",
                isSolid: true,
                isTransparent: false,
                hardness: 3.0f,
                dropItemId: ItemId.DiamondOre,
                topTextureIndex: 17,
                bottomTextureIndex: 17,
                sideTextureIndex: 17,
                requiredToolTier: ToolTier.Iron,
                preferredTool: ToolType.Pickaxe
            ));

            // Bricks (Gạch đỏ)
            registry.Register(new BlockType(
                id: BlockId.Bricks,
                name: "Bricks",
                isSolid: true,
                isTransparent: false,
                hardness: 2.0f,
                dropItemId: ItemId.Bricks,
                topTextureIndex: 18,
                bottomTextureIndex: 18,
                sideTextureIndex: 18,
                requiredToolTier: ToolTier.Wood,
                preferredTool: ToolType.Pickaxe
            ));

            // Glass (Kính trong suốt)
            registry.Register(new BlockType(
                id: BlockId.Glass,
                name: "Glass",
                isSolid: true,
                isTransparent: true,
                hardness: 0.3f,
                dropItemId: ItemId.Glass,
                topTextureIndex: 19,
                bottomTextureIndex: 19,
                sideTextureIndex: 19
            ));

            // Bookshelf (Tủ sách: mặt trên/dưới là ván gỗ 10, mặt bên là kệ sách 20)
            registry.Register(new BlockType(
                id: BlockId.Bookshelf,
                name: "Bookshelf",
                isSolid: true,
                isTransparent: false,
                hardness: 1.5f,
                dropItemId: ItemId.Bookshelf,
                topTextureIndex: 10,
                bottomTextureIndex: 10,
                sideTextureIndex: 20,
                preferredTool: ToolType.Axe
            ));

            // Glowstone (Đá phát sáng - chuẩn 1.8 Hardness = 0.3)
            registry.Register(new BlockType(
                id: BlockId.Glowstone,
                name: "Glowstone",
                isSolid: true,
                isTransparent: false,
                hardness: 0.3f,
                dropItemId: ItemId.Glowstone,
                topTextureIndex: 21,
                bottomTextureIndex: 21,
                sideTextureIndex: 21
            ));

            // Snow (Tuyết - chuẩn 1.8 Hardness = 0.2, dùng Xẻng nhanh hơn)
            registry.Register(new BlockType(
                id: BlockId.Snow,
                name: "Snow Block",
                isSolid: true,
                isTransparent: false,
                hardness: 0.2f,
                dropItemId: ItemId.Snow,
                topTextureIndex: 22,
                bottomTextureIndex: 22,
                sideTextureIndex: 22,
                preferredTool: ToolType.Shovel
            ));

            // Water (Hồ nước)
            registry.Register(new BlockType(
                id: BlockId.Water,
                name: "Water",
                isSolid: true,
                isTransparent: true,
                hardness: 1.0f,
                dropItemId: ItemId.Water,
                topTextureIndex: 23,
                bottomTextureIndex: 23,
                sideTextureIndex: 23
            ));

            // --- 20 Khối xây dựng & trang trí mở rộng (v1.7.0) + Lò nung (v1.9.0), chuẩn Hardness & ToolType Minecraft 1.8 ---
            registry.Register(new BlockType(BlockId.Obsidian, "Obsidian", true, false, 50.0f, ItemId.Obsidian, 24, 24, 24, ToolTier.Diamond, ToolType.Pickaxe));
            registry.Register(new BlockType(BlockId.StoneBricks, "Stone Bricks", true, false, 1.5f, ItemId.StoneBricks, 25, 25, 25, ToolTier.Wood, ToolType.Pickaxe));
            registry.Register(new BlockType(BlockId.MossyCobblestone, "Mossy Cobblestone", true, false, 2.0f, ItemId.MossyCobblestone, 26, 26, 26, ToolTier.Wood, ToolType.Pickaxe));
            registry.Register(new BlockType(BlockId.Sandstone, "Sandstone", true, false, 0.8f, ItemId.Sandstone, 27, 27, 28, ToolTier.Wood, ToolType.Pickaxe));
            registry.Register(new BlockType(BlockId.IronBlock, "Block of Iron", true, false, 5.0f, ItemId.IronBlock, 29, 29, 29, ToolTier.Stone, ToolType.Pickaxe));
            registry.Register(new BlockType(BlockId.GoldBlock, "Block of Gold", true, false, 3.0f, ItemId.GoldBlock, 30, 30, 30, ToolTier.Iron, ToolType.Pickaxe));
            registry.Register(new BlockType(BlockId.DiamondBlock, "Block of Diamond", true, false, 5.0f, ItemId.DiamondBlock, 31, 31, 31, ToolTier.Iron, ToolType.Pickaxe));
            registry.Register(new BlockType(BlockId.EmeraldBlock, "Block of Emerald", true, false, 5.0f, ItemId.EmeraldBlock, 32, 32, 32, ToolTier.Iron, ToolType.Pickaxe));
            registry.Register(new BlockType(BlockId.RedstoneBlock, "Block of Redstone", true, false, 5.0f, ItemId.RedstoneBlock, 33, 33, 33, ToolTier.Wood, ToolType.Pickaxe));
            registry.Register(new BlockType(BlockId.CoalBlock, "Block of Coal", true, false, 5.0f, ItemId.CoalBlock, 34, 34, 34, ToolTier.Wood, ToolType.Pickaxe));
            registry.Register(new BlockType(BlockId.Tnt, "TNT", true, false, 0.0f, ItemId.Tnt, 35, 35, 36));
            registry.Register(new BlockType(BlockId.Pumpkin, "Pumpkin", true, false, 1.0f, ItemId.Pumpkin, 37, 37, 38, ToolTier.Hand, ToolType.Axe));
            registry.Register(new BlockType(BlockId.Melon, "Melon", true, false, 1.0f, ItemId.Melon, 39, 39, 40, ToolTier.Hand, ToolType.Axe));
            registry.Register(new BlockType(BlockId.SprucePlanks, "Spruce Planks", true, false, 2.0f, ItemId.SprucePlanks, 41, 41, 41, ToolTier.Hand, ToolType.Axe));
            registry.Register(new BlockType(BlockId.BirchPlanks, "Birch Planks", true, false, 2.0f, ItemId.BirchPlanks, 42, 42, 42, ToolTier.Hand, ToolType.Axe));
            registry.Register(new BlockType(BlockId.NetherBricks, "Nether Bricks", true, false, 2.0f, ItemId.NetherBricks, 43, 43, 43, ToolTier.Wood, ToolType.Pickaxe));
            registry.Register(new BlockType(BlockId.QuartzBlock, "Block of Quartz", true, false, 0.8f, ItemId.QuartzBlock, 44, 44, 44, ToolTier.Wood, ToolType.Pickaxe));
            registry.Register(new BlockType(BlockId.WhiteWool, "White Wool", true, false, 0.8f, ItemId.WhiteWool, 45, 45, 45));
            registry.Register(new BlockType(BlockId.RedWool, "Red Wool", true, false, 0.8f, ItemId.RedWool, 46, 46, 46));
            registry.Register(new BlockType(BlockId.BlueWool, "Blue Wool", true, false, 0.8f, ItemId.BlueWool, 47, 47, 47));
            registry.Register(new BlockType(BlockId.Furnace, "Furnace", true, false, 3.5f, ItemId.Furnace, 48, 48, 49, ToolTier.Wood, ToolType.Pickaxe));

            return registry;
        }
    }
}

