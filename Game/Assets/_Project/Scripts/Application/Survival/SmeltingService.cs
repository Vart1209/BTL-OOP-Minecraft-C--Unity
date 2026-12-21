using System;
using System.Collections.Generic;
using Minecraft.Domain.Contracts;
using Minecraft.Domain.Items;

namespace Minecraft.Application.Survival
{
    /// <summary>
    /// Dịch vụ nung luyện Lò nung (Furnace) 100% C# thuần trong tầng Application.
    /// Hỗ trợ nung quặng (IronOre, GoldOre), nấu thịt (RawBeef, RawPorkchop, RawChicken),
    /// cát -> kính, đá cuội -> đá mịn và gỗ -> than củi bằng nhiên liệu (Coal, Charcoal, Wood, Planks, Stick, CoalBlock).
    /// </summary>
    public sealed class SmeltingService
    {
        public const float DefaultCookDurationSeconds = 3.0f;

        private readonly ItemRegistry _itemRegistry;
        private readonly Dictionary<ItemId, ItemId> _recipes = new Dictionary<ItemId, ItemId>();
        private readonly Dictionary<ItemId, float> _fuelDurations = new Dictionary<ItemId, float>();

        private ItemStack _inputSlot = ItemStack.Empty;
        private ItemStack _fuelSlot = ItemStack.Empty;
        private ItemStack _outputSlot = ItemStack.Empty;

        private float _burnTimeRemaining;
        private float _burnTimeTotal;
        private float _cookProgress;
        private readonly float _cookDuration;

        public ItemStack InputSlot => _inputSlot;
        public ItemStack FuelSlot => _fuelSlot;
        public ItemStack OutputSlot => _outputSlot;
        public float BurnTimeRemaining => _burnTimeRemaining;
        public float BurnTimeTotal => _burnTimeTotal;
        public float CookProgress => _cookProgress;
        public float CookDuration => _cookDuration;
        public bool IsBurning => _burnTimeRemaining > 0f;
        public float BurnNormalized => _burnTimeTotal > 0f ? Math.Max(0f, Math.Min(1f, _burnTimeRemaining / _burnTimeTotal)) : 0f;
        public float CookNormalized => _cookDuration > 0f ? Math.Max(0f, Math.Min(1f, _cookProgress / _cookDuration)) : 0f;
        public IReadOnlyDictionary<ItemId, ItemId> Recipes => _recipes;

        public SmeltingService(ItemRegistry itemRegistry, float cookDurationSeconds = DefaultCookDurationSeconds)
        {
            _itemRegistry = itemRegistry ?? throw new ArgumentNullException(nameof(itemRegistry));
            _cookDuration = cookDurationSeconds > 0.1f ? cookDurationSeconds : DefaultCookDurationSeconds;

            // Công thức nung chuẩn Minecraft 1.8
            _recipes[ItemId.IronOre] = ItemId.IronIngot;
            _recipes[ItemId.GoldOre] = ItemId.GoldIngot;
            _recipes[ItemId.Sand] = ItemId.Glass;
            _recipes[ItemId.Cobblestone] = ItemId.Stone;
            _recipes[ItemId.Wood] = ItemId.Charcoal;
            _recipes[ItemId.RawBeef] = ItemId.CookedBeef;
            _recipes[ItemId.RawPorkchop] = ItemId.CookedPorkchop;
            _recipes[ItemId.RawChicken] = ItemId.CookedChicken;

            // Nhiên liệu (tính theo bội số của _cookDuration chuẩn Minecraft)
            _fuelDurations[ItemId.Coal] = _cookDuration * 8.0f;
            _fuelDurations[ItemId.Charcoal] = _cookDuration * 8.0f;
            _fuelDurations[ItemId.CoalBlock] = _cookDuration * 80.0f;
            _fuelDurations[ItemId.Wood] = _cookDuration * 1.5f;
            _fuelDurations[ItemId.Planks] = _cookDuration * 1.5f;
            _fuelDurations[ItemId.SprucePlanks] = _cookDuration * 1.5f;
            _fuelDurations[ItemId.BirchPlanks] = _cookDuration * 1.5f;
            _fuelDurations[ItemId.Stick] = _cookDuration * 0.5f;
            _fuelDurations[ItemId.LavaBucket] = _cookDuration * 100.0f;
        }

        public bool CanSmeltItem(ItemId id) => _recipes.ContainsKey(id);
        public bool IsFuel(ItemId id) => _fuelDurations.ContainsKey(id);

        public bool TryGetSmeltResult(ItemId inputId, out ItemId outputId)
        {
            return _recipes.TryGetValue(inputId, out outputId);
        }

        public void SetInputSlot(ItemStack stack)
        {
            _inputSlot = stack ?? ItemStack.Empty;
            if (!CanSmeltCurrentInput())
            {
                _cookProgress = 0f;
            }
        }

        public void SetFuelSlot(ItemStack stack)
        {
            _fuelSlot = stack ?? ItemStack.Empty;
        }

        public ItemStack TakeOutput()
        {
            ItemStack result = _outputSlot;
            _outputSlot = ItemStack.Empty;
            return result;
        }

        public bool CanSmeltCurrentInput()
        {
            if (_inputSlot.IsEmpty || _inputSlot.Definition == null) return false;
            if (!_recipes.TryGetValue(_inputSlot.Definition.Id, out ItemId resultId)) return false;
            if (!_itemRegistry.TryGet(resultId, out Item resultItem)) return false;

            if (_outputSlot.IsEmpty) return true;
            return _outputSlot.Definition.Id == resultId && _outputSlot.Count < resultItem.MaxStackSize;
        }

        /// <summary>Cập nhật tiến trình đốt nhiên liệu và nung vật phẩm theo deltaTime.</summary>
        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f) return;

            if (_burnTimeRemaining > 0f)
            {
                _burnTimeRemaining = Math.Max(0f, _burnTimeRemaining - deltaTime);
            }

            bool canSmelt = CanSmeltCurrentInput();
            if (!canSmelt)
            {
                _cookProgress = 0f;
                return;
            }

            // Tự động nạp thêm nhiên liệu nếu lửa đã tắt
            if (_burnTimeRemaining <= 0f && !_fuelSlot.IsEmpty && _fuelDurations.TryGetValue(_fuelSlot.Definition.Id, out float burnDuration))
            {
                _burnTimeTotal = burnDuration;
                _burnTimeRemaining = burnDuration;

                int remainingFuel = _fuelSlot.Count - 1;
                _fuelSlot = remainingFuel > 0
                    ? new ItemStack(_fuelSlot.Definition, remainingFuel, _fuelSlot.Durability)
                    : ItemStack.Empty;
            }

            if (_burnTimeRemaining <= 0f)
            {
                _cookProgress = Math.Max(0f, _cookProgress - deltaTime * 2f);
                return;
            }

            _cookProgress += deltaTime;
            while (_cookProgress >= _cookDuration && CanSmeltCurrentInput())
            {
                _cookProgress -= _cookDuration;
                CompleteOneSmelt();
            }
        }

        private void CompleteOneSmelt()
        {
            ItemId resultId = _recipes[_inputSlot.Definition.Id];
            Item resultItem = _itemRegistry.Get(resultId);

            int nextInputCount = _inputSlot.Count - 1;
            _inputSlot = nextInputCount > 0
                ? new ItemStack(_inputSlot.Definition, nextInputCount, _inputSlot.Durability)
                : ItemStack.Empty;

            if (_outputSlot.IsEmpty)
            {
                _outputSlot = new ItemStack(resultItem, 1);
            }
            else
            {
                _outputSlot = new ItemStack(_outputSlot.Definition, _outputSlot.Count + 1);
            }
        }
    }
}
