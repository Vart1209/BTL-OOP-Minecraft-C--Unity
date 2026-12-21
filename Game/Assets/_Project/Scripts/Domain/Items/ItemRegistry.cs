using System;
using System.Collections.Generic;
using Minecraft.Domain.Blocks;
using Minecraft.Domain.Contracts;

namespace Minecraft.Domain.Items
{
    /// <summary>
    /// Sổ đăng ký và quản lý danh mục toàn bộ các vật phẩm (<see cref="Item"/>) trong trò chơi.
    /// <para>
    /// <b>Nguyên lý OOP &amp; Kiến trúc áp dụng (dùng khi vấn đáp):</b>
    /// <list type="bullet">
    ///   <item><b>Đóng gói (Encapsulation - Tiêu chí 13):</b> Lưu danh mục trong <c>Dictionary&lt;ItemId, Item&gt;</c> private, bảo vệ dữ liệu cấu hình vật phẩm.</item>
    ///   <item><b>Liskov Substitution Principle (LSP - Tiêu chí 14):</b> Bảng quản lý lưu kiểu cha <see cref="Item"/>, mọi lớp con <see cref="BlockItem"/>, <see cref="ToolItem"/>, <see cref="FoodItem"/> đều hoạt động hoàn hảo khi được truy xuất qua kiểu <see cref="Item"/>.</item>
    /// </list>
    /// </para>
    /// </summary>
    public sealed class ItemRegistry
    {
        private readonly Dictionary<ItemId, Item> _items = new Dictionary<ItemId, Item>();

        /// <summary>
        /// Đăng ký một định nghĩa vật phẩm mới vào hệ thống.
        /// </summary>
        public void Register(Item item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            if (_items.ContainsKey(item.Id))
            {
                throw new ArgumentException($"Vật phẩm ID '{item.Id}' đã được đăng ký trước đó.", nameof(item));
            }

            _items.Add(item.Id, item);
        }

        /// <summary>
        /// Lấy đối tượng vật phẩm theo mã định danh.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Ném ra nếu ID chưa được đăng ký.</exception>
        public Item Get(ItemId id)
        {
            if (_items.TryGetValue(id, out Item item))
            {
                return item;
            }

            throw new KeyNotFoundException($"Không tìm thấy vật phẩm với mã '{id}'.");
        }

        /// <summary>Bí danh lấy đối tượng vật phẩm theo mã định danh.</summary>
        public Item GetItem(ItemId id) => Get(id);

        /// <summary>
        /// Thử lấy vật phẩm theo mã định danh.
        /// </summary>
        public bool TryGet(ItemId id, out Item item)
        {
            return _items.TryGetValue(id, out item);
        }

        /// <summary>
        /// Kiểm tra vật phẩm đã tồn tại trong Registry hay chưa.
        /// </summary>
        public bool Contains(ItemId id)
        {
            return _items.ContainsKey(id);
        }

        /// <summary>
        /// Tạo Registry mặc định đăng ký đầy đủ các vật phẩm khối, công cụ và thức ăn cốt lõi.
        /// </summary>
        /// <param name="blockRegistry">Danh mục khối dùng để đối sánh thuộc tính khối tương ứng.</param>
        public static ItemRegistry CreateDefault(BlockRegistry blockRegistry)
        {
            if (blockRegistry == null)
            {
                throw new ArgumentNullException(nameof(blockRegistry));
            }

            ItemRegistry registry = new ItemRegistry();

            // 1. Đăng ký các vật phẩm khối (BlockItem: dải ID 1..99 trùng khớp BlockId)
            registry.Register(new BlockItem(ItemId.Bedrock, "Bedrock", BlockId.Bedrock));
            registry.Register(new BlockItem(ItemId.Stone, "Stone", BlockId.Stone));
            registry.Register(new BlockItem(ItemId.Dirt, "Dirt", BlockId.Dirt));
            registry.Register(new BlockItem(ItemId.Grass, "Grass Block", BlockId.Grass));
            registry.Register(new BlockItem(ItemId.Wood, "Wood Log", BlockId.Wood));
            registry.Register(new BlockItem(ItemId.Leaves, "Leaves", BlockId.Leaves));
            registry.Register(new BlockItem(ItemId.Sand, "Sand", BlockId.Sand));
            registry.Register(new BlockItem(ItemId.Planks, "Wood Planks", BlockId.Planks));
            registry.Register(new BlockItem(ItemId.CraftingTable, "Crafting Table", BlockId.CraftingTable));
            registry.Register(new BlockItem(ItemId.Cobblestone, "Cobblestone", BlockId.Cobblestone));
            registry.Register(new BlockItem(ItemId.CoalOre, "Coal Ore", BlockId.CoalOre));
            registry.Register(new BlockItem(ItemId.IronOre, "Iron Ore", BlockId.IronOre));
            registry.Register(new BlockItem(ItemId.GoldOre, "Gold Ore", BlockId.GoldOre));
            registry.Register(new BlockItem(ItemId.DiamondOre, "Diamond Ore", BlockId.DiamondOre));
            registry.Register(new BlockItem(ItemId.Bricks, "Bricks", BlockId.Bricks));
            registry.Register(new BlockItem(ItemId.Glass, "Glass", BlockId.Glass));
            registry.Register(new BlockItem(ItemId.Bookshelf, "Bookshelf", BlockId.Bookshelf));
            registry.Register(new BlockItem(ItemId.Glowstone, "Glowstone", BlockId.Glowstone));
            registry.Register(new BlockItem(ItemId.Snow, "Snow Block", BlockId.Snow));
            registry.Register(new BlockItem(ItemId.Water, "Water", BlockId.Water));
            registry.Register(new BlockItem(ItemId.Obsidian, "Obsidian", BlockId.Obsidian));
            registry.Register(new BlockItem(ItemId.StoneBricks, "Stone Bricks", BlockId.StoneBricks));
            registry.Register(new BlockItem(ItemId.MossyCobblestone, "Mossy Cobblestone", BlockId.MossyCobblestone));
            registry.Register(new BlockItem(ItemId.Sandstone, "Sandstone", BlockId.Sandstone));
            registry.Register(new BlockItem(ItemId.IronBlock, "Block of Iron", BlockId.IronBlock));
            registry.Register(new BlockItem(ItemId.GoldBlock, "Block of Gold", BlockId.GoldBlock));
            registry.Register(new BlockItem(ItemId.DiamondBlock, "Block of Diamond", BlockId.DiamondBlock));
            registry.Register(new BlockItem(ItemId.EmeraldBlock, "Block of Emerald", BlockId.EmeraldBlock));
            registry.Register(new BlockItem(ItemId.RedstoneBlock, "Block of Redstone", BlockId.RedstoneBlock));
            registry.Register(new BlockItem(ItemId.CoalBlock, "Block of Coal", BlockId.CoalBlock));
            registry.Register(new BlockItem(ItemId.Tnt, "TNT", BlockId.Tnt));
            registry.Register(new BlockItem(ItemId.Pumpkin, "Pumpkin", BlockId.Pumpkin));
            registry.Register(new BlockItem(ItemId.Melon, "Melon", BlockId.Melon));
            registry.Register(new BlockItem(ItemId.SprucePlanks, "Spruce Planks", BlockId.SprucePlanks));
            registry.Register(new BlockItem(ItemId.BirchPlanks, "Birch Planks", BlockId.BirchPlanks));
            registry.Register(new BlockItem(ItemId.NetherBricks, "Nether Bricks", BlockId.NetherBricks));
            registry.Register(new BlockItem(ItemId.QuartzBlock, "Block of Quartz", BlockId.QuartzBlock));
            registry.Register(new BlockItem(ItemId.WhiteWool, "White Wool", BlockId.WhiteWool));
            registry.Register(new BlockItem(ItemId.RedWool, "Red Wool", BlockId.RedWool));
            registry.Register(new BlockItem(ItemId.BlueWool, "Blue Wool", BlockId.BlueWool));
            registry.Register(new BlockItem(ItemId.Furnace, "Furnace", BlockId.Furnace));

            // 2. Đăng ký nguyên liệu và công cụ (dải ID 100..199)
            registry.Register(new MaterialItem(ItemId.Stick, "Stick", maxStackSize: 64));
            registry.Register(new MaterialItem(ItemId.IronIngot, "Iron Ingot", maxStackSize: 64));
            registry.Register(new MaterialItem(ItemId.Coal, "Coal", maxStackSize: 64));
            registry.Register(new MaterialItem(ItemId.Charcoal, "Charcoal", maxStackSize: 64));
            registry.Register(new MaterialItem(ItemId.GoldIngot, "Gold Ingot", maxStackSize: 64));
            registry.Register(new MaterialItem(ItemId.Diamond, "Diamond", maxStackSize: 64));
            registry.Register(new MaterialItem(ItemId.Emerald, "Emerald", maxStackSize: 64));
            registry.Register(new MaterialItem(ItemId.Redstone, "Redstone Dust", maxStackSize: 64));
            registry.Register(new MaterialItem(ItemId.GlowstoneDust, "Glowstone Dust", maxStackSize: 64));
            registry.Register(new MaterialItem(ItemId.Flint, "Flint", maxStackSize: 64));
            registry.Register(new MaterialItem(ItemId.Leather, "Leather", maxStackSize: 64));
            registry.Register(new MaterialItem(ItemId.Feather, "Feather", maxStackSize: 64));
            registry.Register(new MaterialItem(ItemId.String, "String", maxStackSize: 64));
            registry.Register(new MaterialItem(ItemId.Bone, "Bone", maxStackSize: 64));
            registry.Register(new MaterialItem(ItemId.Gunpowder, "Gunpowder", maxStackSize: 64));
            registry.Register(new MaterialItem(ItemId.Bucket, "Bucket", maxStackSize: 16));
            registry.Register(new MaterialItem(ItemId.WaterBucket, "Water Bucket", maxStackSize: 1));
            registry.Register(new MaterialItem(ItemId.LavaBucket, "Lava Bucket", maxStackSize: 1));
            registry.Register(new MaterialItem(ItemId.Arrow, "Arrow", maxStackSize: 64));

            // Công cụ & vũ khí chuyên dụng (MaxStackSize = 1)
            registry.Register(new ToolItem(ItemId.WoodenPickaxe, "Wooden Pickaxe", ToolType.Pickaxe, miningSpeedMultiplier: 2.0f, attackDamage: 2, tier: ToolTier.Wood, maxDurability: 59));
            registry.Register(new ToolItem(ItemId.StonePickaxe, "Stone Pickaxe", ToolType.Pickaxe, miningSpeedMultiplier: 4.0f, attackDamage: 3, tier: ToolTier.Stone, maxDurability: 131));
            registry.Register(new ToolItem(ItemId.WoodenSword, "Wooden Sword", ToolType.Sword, miningSpeedMultiplier: 1.0f, attackDamage: 4, tier: ToolTier.Wood, maxDurability: 59));
            registry.Register(new ToolItem(ItemId.WoodenAxe, "Wooden Axe", ToolType.Axe, miningSpeedMultiplier: 2.0f, attackDamage: 3, tier: ToolTier.Wood, maxDurability: 59));
            registry.Register(new ToolItem(ItemId.DiamondPickaxe, "Diamond Pickaxe", ToolType.Pickaxe, miningSpeedMultiplier: 8.0f, attackDamage: 5, tier: ToolTier.Diamond, maxDurability: 1561));
            registry.Register(new ToolItem(ItemId.IronPickaxe, "Iron Pickaxe", ToolType.Pickaxe, miningSpeedMultiplier: 6.0f, attackDamage: 4, tier: ToolTier.Iron, maxDurability: 250));
            registry.Register(new ToolItem(ItemId.WoodenShovel, "Wooden Shovel", ToolType.Shovel, miningSpeedMultiplier: 2.0f, attackDamage: 2, tier: ToolTier.Wood, maxDurability: 59));
            registry.Register(new ToolItem(ItemId.StoneSword, "Stone Sword", ToolType.Sword, miningSpeedMultiplier: 1.0f, attackDamage: 5, tier: ToolTier.Stone, maxDurability: 131));
            registry.Register(new ToolItem(ItemId.StoneAxe, "Stone Axe", ToolType.Axe, miningSpeedMultiplier: 4.0f, attackDamage: 4, tier: ToolTier.Stone, maxDurability: 131));
            registry.Register(new ToolItem(ItemId.StoneShovel, "Stone Shovel", ToolType.Shovel, miningSpeedMultiplier: 4.0f, attackDamage: 3, tier: ToolTier.Stone, maxDurability: 131));
            registry.Register(new ToolItem(ItemId.IronSword, "Iron Sword", ToolType.Sword, miningSpeedMultiplier: 1.0f, attackDamage: 6, tier: ToolTier.Iron, maxDurability: 250));
            registry.Register(new ToolItem(ItemId.IronAxe, "Iron Axe", ToolType.Axe, miningSpeedMultiplier: 6.0f, attackDamage: 5, tier: ToolTier.Iron, maxDurability: 250));
            registry.Register(new ToolItem(ItemId.IronShovel, "Iron Shovel", ToolType.Shovel, miningSpeedMultiplier: 6.0f, attackDamage: 4, tier: ToolTier.Iron, maxDurability: 250));
            registry.Register(new ToolItem(ItemId.GoldenSword, "Golden Sword", ToolType.Sword, miningSpeedMultiplier: 1.0f, attackDamage: 4, tier: ToolTier.Wood, maxDurability: 32));
            registry.Register(new ToolItem(ItemId.GoldenPickaxe, "Golden Pickaxe", ToolType.Pickaxe, miningSpeedMultiplier: 12.0f, attackDamage: 2, tier: ToolTier.Wood, maxDurability: 32));
            registry.Register(new ToolItem(ItemId.GoldenAxe, "Golden Axe", ToolType.Axe, miningSpeedMultiplier: 12.0f, attackDamage: 3, tier: ToolTier.Wood, maxDurability: 32));
            registry.Register(new ToolItem(ItemId.GoldenShovel, "Golden Shovel", ToolType.Shovel, miningSpeedMultiplier: 12.0f, attackDamage: 2, tier: ToolTier.Wood, maxDurability: 32));
            registry.Register(new ToolItem(ItemId.DiamondSword, "Diamond Sword", ToolType.Sword, miningSpeedMultiplier: 1.0f, attackDamage: 7, tier: ToolTier.Diamond, maxDurability: 1561));
            registry.Register(new ToolItem(ItemId.DiamondAxe, "Diamond Axe", ToolType.Axe, miningSpeedMultiplier: 8.0f, attackDamage: 6, tier: ToolTier.Diamond, maxDurability: 1561));
            registry.Register(new ToolItem(ItemId.DiamondShovel, "Diamond Shovel", ToolType.Shovel, miningSpeedMultiplier: 8.0f, attackDamage: 5, tier: ToolTier.Diamond, maxDurability: 1561));
            registry.Register(new ToolItem(ItemId.Bow, "Bow", ToolType.Sword, miningSpeedMultiplier: 1.0f, attackDamage: 5, tier: ToolTier.Wood, maxDurability: 384));

            // Trứng sinh quái (Spawn Eggs, v1.9.0)
            registry.Register(new MaterialItem(ItemId.ZombieSpawnEgg, "Zombie Spawn Egg", maxStackSize: 64));
            registry.Register(new MaterialItem(ItemId.CowSpawnEgg, "Cow Spawn Egg", maxStackSize: 64));

            // 3. Đăng ký thức ăn (FoodItem: dải ID 200..299, MaxStackSize = 64)
            registry.Register(new FoodItem(ItemId.Apple, "Apple", hungerRestore: 4, healthRestore: 0));
            registry.Register(new FoodItem(ItemId.RawBeef, "Raw Beef", hungerRestore: 3, healthRestore: 0));
            registry.Register(new FoodItem(ItemId.CookedBeef, "Cooked Beef", hungerRestore: 8, healthRestore: 2));
            registry.Register(new FoodItem(ItemId.GoldenApple, "Golden Apple", hungerRestore: 4, healthRestore: 8));
            registry.Register(new FoodItem(ItemId.Bread, "Bread", hungerRestore: 5, healthRestore: 1));
            registry.Register(new FoodItem(ItemId.Carrot, "Carrot", hungerRestore: 3, healthRestore: 0));
            registry.Register(new FoodItem(ItemId.BakedPotato, "Baked Potato", hungerRestore: 5, healthRestore: 1));
            registry.Register(new FoodItem(ItemId.RawPorkchop, "Raw Porkchop", hungerRestore: 3, healthRestore: 0));
            registry.Register(new FoodItem(ItemId.CookedPorkchop, "Cooked Porkchop", hungerRestore: 8, healthRestore: 2));
            registry.Register(new FoodItem(ItemId.RawChicken, "Raw Chicken", hungerRestore: 2, healthRestore: 0));
            registry.Register(new FoodItem(ItemId.CookedChicken, "Cooked Chicken", hungerRestore: 6, healthRestore: 1));
            registry.Register(new FoodItem(ItemId.MelonSlice, "Melon Slice", hungerRestore: 2, healthRestore: 0));
            registry.Register(new FoodItem(ItemId.Cookie, "Cookie", hungerRestore: 2, healthRestore: 0));

            return registry;
        }
    }
}

