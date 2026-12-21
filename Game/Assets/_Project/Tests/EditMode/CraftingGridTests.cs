using NUnit.Framework;
using Minecraft.Application.Survival;
using Minecraft.Domain.Blocks;
using Minecraft.Domain.Contracts;
using Minecraft.Domain.Crafting;
using Minecraft.Domain.Items;

namespace Minecraft.Domain.Tests
{
    [TestFixture]
    public class CraftingGridTests
    {
        private BlockRegistry _blocks;
        private ItemRegistry _items;
        private RecipeBook _recipes;
        private CraftingService _crafting;

        [SetUp]
        public void SetUp()
        {
            _blocks = BlockRegistry.CreateDefault();
            _items = ItemRegistry.CreateDefault(_blocks);
            _recipes = RecipeBook.CreateDefault();
            _crafting = new CraftingService(_items);
        }

        [Test]
        public void Grid2x2_CraftsPlanks_CraftingTable_And_Sticks_WithOffset()
        {
            var grid = new CraftingGrid(2);
            var inv = new Inventory();

            // 1 Wood in bottom-right of 2x2 -> 4 Planks
            grid.SetCell(3, new ItemStack(_items.Get(ItemId.Wood), 2));
            ShapedRecipe match = _crafting.FindShapedMatch(grid, _recipes);
            Assert.That(match, Is.Not.Null);
            Assert.That(match.OutputItemId, Is.EqualTo(ItemId.Planks));
            Assert.That(_crafting.TryCraftShaped(grid, _recipes, inv, out _), Is.True);
            Assert.That(inv.CountItem(ItemId.Planks), Is.EqualTo(4));
            Assert.That(grid.GetCell(3).Count, Is.EqualTo(1));

            // 2 Planks vertically in right column of 2x2 -> 4 Sticks
            grid.Clear();
            grid.SetCell(1, new ItemStack(_items.Get(ItemId.Planks), 1));
            grid.SetCell(3, new ItemStack(_items.Get(ItemId.Planks), 1));
            Assert.That(_crafting.TryCraftShaped(grid, _recipes, inv, out _), Is.True);
            Assert.That(inv.CountItem(ItemId.Stick), Is.EqualTo(4));
            Assert.That(grid.GetCell(1).IsEmpty, Is.True);
            Assert.That(grid.GetCell(3).IsEmpty, Is.True);

            // 4 Planks in 2x2 -> 1 CraftingTable
            for (int i = 0; i < 4; i++)
                grid.SetCell(i, new ItemStack(_items.Get(ItemId.Planks), 1));
            Assert.That(_crafting.TryCraftShaped(grid, _recipes, inv, out _), Is.True);
            Assert.That(inv.CountItem(ItemId.CraftingTable), Is.EqualTo(1));
        }

        [Test]
        public void Grid3x3_CraftsIronPickaxe_And_SwordWithOffset()
        {
            var grid3 = new CraftingGrid(3);
            var inv = new Inventory();

            // Iron Pickaxe: I I I / _ S _ / _ S _
            grid3.SetCell(0, new ItemStack(_items.Get(ItemId.IronIngot), 1));
            grid3.SetCell(1, new ItemStack(_items.Get(ItemId.IronIngot), 1));
            grid3.SetCell(2, new ItemStack(_items.Get(ItemId.IronIngot), 1));
            grid3.SetCell(4, new ItemStack(_items.Get(ItemId.Stick), 1));
            grid3.SetCell(7, new ItemStack(_items.Get(ItemId.Stick), 1));

            Assert.That(_crafting.TryCraftShaped(grid3, _recipes, inv, out _), Is.True);
            Assert.That(inv.CountItem(ItemId.IronPickaxe), Is.EqualTo(1));
            Assert.That(grid3.GetCell(0).IsEmpty, Is.True);
            Assert.That(grid3.GetCell(7).IsEmpty, Is.True);

            // Wooden Sword placed in right column (2, 5, 8) -> still matches 1x3!
            grid3.SetCell(2, new ItemStack(_items.Get(ItemId.Planks), 1));
            grid3.SetCell(5, new ItemStack(_items.Get(ItemId.Planks), 1));
            grid3.SetCell(8, new ItemStack(_items.Get(ItemId.Stick), 1));
            Assert.That(_crafting.TryCraftShaped(grid3, _recipes, inv, out _), Is.True);
            Assert.That(inv.CountItem(ItemId.WoodenSword), Is.EqualTo(1));
        }

        [Test]
        public void Grid_ReturnAllToInventory_And_FullBagRejectsCraftAtomically()
        {
            var grid = new CraftingGrid(2);
            var inv = new Inventory();
            // Fill all 36 slots with non-stackable Wooden Swords
            Item sword = _items.Get(ItemId.WoodenSword);
            for (int i = 0; i < Inventory.SlotCount; i++)
                inv.SetSlot(i, new ItemStack(sword, 1));

            grid.SetCell(0, new ItemStack(_items.Get(ItemId.Wood), 1));
            bool crafted = _crafting.TryCraftShaped(grid, _recipes, inv, out _);
            Assert.That(crafted, Is.False);
            Assert.That(grid.GetCell(0).Count, Is.EqualTo(1));

            // Clear 1 slot -> ReturnAll moves Wood back
            inv.SetSlot(0, ItemStack.Empty);
            grid.ReturnAllToInventory(inv);
            Assert.That(grid.GetCell(0).IsEmpty, Is.True);
            Assert.That(inv.CountItem(ItemId.Wood), Is.EqualTo(1));
        }

        [Test]
        public void Grid2x2_CannotMatchPickaxe_Requires3x3()
        {
            var grid2 = new CraftingGrid(2);
            grid2.SetCell(0, new ItemStack(_items.Get(ItemId.Planks), 1));
            grid2.SetCell(1, new ItemStack(_items.Get(ItemId.Planks), 1));
            grid2.SetCell(2, new ItemStack(_items.Get(ItemId.Stick), 1));
            grid2.SetCell(3, new ItemStack(_items.Get(ItemId.Stick), 1));
            Assert.That(_crafting.FindShapedMatch(grid2, _recipes), Is.Null);
        }
    }
}
