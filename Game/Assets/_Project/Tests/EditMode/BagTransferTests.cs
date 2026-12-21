using Minecraft.Application.Survival;
using Minecraft.Domain.Blocks;
using Minecraft.Domain.Contracts;
using Minecraft.Domain.Crafting;
using Minecraft.Domain.Items;
using NUnit.Framework;

namespace Minecraft.Domain.Tests
{
    public sealed class BagTransferTests
    {
        private ItemRegistry _registry;
        private Inventory _bag;
        private int _events;
        private ItemStack Stack(ItemId id, int count, int wear = -1) =>
            new ItemStack(_registry.Get(id), count, wear);

        [SetUp]
        public void StartCase()
        {
            _bag = new Inventory();
            _registry = ItemRegistry.CreateDefault(BlockRegistry.CreateDefault());
            _events = 0;
            _bag.InventoryChanged += () => _events++;
        }

        [Test]
        public void MoveToLastSlot_KeepsHotbarSelection()
        {
            _bag.SetSlot(0, Stack(ItemId.Wood, 4));
            _events = 0;
            Assert.IsTrue(_bag.TryMove(0, 35));
            Assert.IsTrue(_bag.GetSlot(0).IsEmpty);
            Assert.AreEqual(4, _bag.GetSlot(35).Count);
            Assert.AreEqual(0, _bag.SelectedHotbarIndex);
            Assert.AreEqual(1, _events);
        }

        [Test]
        public void SwapTwoIdenticalTools_KeepsSeparateWear()
        {
            _bag.SetSlot(9, Stack(ItemId.WoodenPickaxe, 1, 52));
            _bag.SetSlot(8, Stack(ItemId.WoodenPickaxe, 1, 19));
            Assert.IsTrue(_bag.TryMove(9, 8));
            Assert.AreEqual(52, _bag.GetSlot(8).Durability);
            Assert.AreEqual(19, _bag.GetSlot(9).Durability);
        }

        [Test]
        public void PartialMerge_PreservesOverflow()
        {
            _bag.SetSlot(0, Stack(ItemId.Wood, 61));
            _bag.SetSlot(10, Stack(ItemId.Wood, 7));
            Assert.IsTrue(_bag.TryMove(10, 0));
            Assert.AreEqual(64, _bag.GetSlot(0).Count);
            Assert.AreEqual(4, _bag.GetSlot(10).Count);
            Assert.IsFalse(_bag.TryMove(10, 0));
            Assert.AreEqual(68, _bag.CountItem(ItemId.Wood));
        }

        [Test]
        public void SingleTransfer_MovesOneWithoutOverwriting()
        {
            _bag.SetSlot(2, Stack(ItemId.Wood, 3));
            _bag.SetSlot(9, Stack(ItemId.Dirt, 2));
            Assert.IsFalse(_bag.TryMove(2, 9, true));
            Assert.IsTrue(_bag.TryMove(2, 10, true));
            Assert.IsTrue(_bag.TryMove(2, 10, true));
            Assert.AreEqual(1, _bag.GetSlot(2).Count);
            Assert.AreEqual(2, _bag.GetSlot(10).Count);
            Assert.AreEqual(2, _bag.CountItem(ItemId.Dirt));
        }

        [Test]
        public void QuickMove_PrefersExistingStackThenFreeSlot()
        {
            _bag.SetSlot(35, Stack(ItemId.Wood, 61));
            _bag.SetSlot(8, Stack(ItemId.Wood, 4));
            Assert.IsTrue(_bag.TryQuickMove(8));
            Assert.AreEqual(64, _bag.GetSlot(35).Count);
            Assert.IsTrue(_bag.TryQuickMove(8));
            Assert.AreEqual(1, _bag.GetSlot(9).Count);
            Assert.IsTrue(_bag.TryQuickMove(9));
            Assert.AreEqual(1, _bag.GetSlot(0).Count);
        }

        [Test]
        public void RejectedMoves_LeaveInventoryAndEventsAlone()
        {
            _bag.SetSlot(9, Stack(ItemId.Wood, 2));
            for (int i = 0; i < 9; i++) _bag.SetSlot(i, Stack(ItemId.Dirt, 64));
            _events = 0;
            Assert.IsFalse(_bag.TryMove(-1, 2));
            Assert.IsFalse(_bag.TryMove(9, 36));
            Assert.IsFalse(_bag.TryMove(9, 9));
            Assert.IsFalse(_bag.TryMove(10, 9));
            Assert.IsFalse(_bag.TryQuickMove(9));
            Assert.AreEqual(2, _bag.CountItem(ItemId.Wood));
            Assert.AreEqual(0, _events);
        }

        [TestCase(1, 0, true)]
        [TestCase(2, 0, false)]
        [TestCase(2, 62, false)]
        [TestCase(2, 60, true)]
        public void Craft_ChecksCapacityAfterConsumption(int wood, int planks, bool valid)
        {
            for (int i = 0; i < 35; i++) _bag.SetSlot(i, Stack(ItemId.Dirt, 64));
            if (planks > 0) _bag.SetSlot(0, Stack(ItemId.Planks, planks));
            _bag.SetSlot(35, Stack(ItemId.Wood, wood));
            _events = 0;
            var service = new CraftingService(_registry);
            var recipe = RecipeBook.CreateDefault().Recipes[0];
            Assert.AreEqual(valid, service.CanCraft(recipe, _bag));
            Assert.AreEqual(0, _events);
            Assert.AreEqual(valid, service.TryCraft(recipe, _bag));
            Assert.AreEqual(valid ? 1 : 0, _events);
            Assert.AreEqual(valid ? wood - 1 : wood, _bag.CountItem(ItemId.Wood));
            Assert.AreEqual(valid ? planks + 4 : planks, _bag.CountItem(ItemId.Planks));
        }
    }
}
