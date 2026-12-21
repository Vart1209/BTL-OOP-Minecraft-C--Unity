using System;
using Minecraft.Domain.Items;

namespace Minecraft.Domain.Crafting
{
    /// <summary>
    /// Lưới chế tạo vuông (2×2 trong túi đồ hoặc 3×3 trên Bàn chế tạo).
    /// Tầng Domain thuần C#, phát sự kiện <see cref="GridChanged"/> theo Observer Pattern.
    /// </summary>
    public sealed class CraftingGrid
    {
        private readonly int _size;
        private readonly ItemStack[] _cells;

        /// <summary>Kích thước cạnh lưới (2 hoặc 3).</summary>
        public int Size => _size;

        /// <summary>Tổng số ô trên lưới (4 hoặc 9).</summary>
        public int CellCount => _cells.Length;

        /// <summary>Sự kiện phát ra khi nội dung lưới chế tạo thay đổi.</summary>
        public event Action GridChanged;

        public CraftingGrid(int size)
        {
            if (size < 2 || size > 3)
            {
                throw new ArgumentOutOfRangeException(nameof(size), "Lưới chế tạo chỉ hỗ trợ kích thước 2x2 hoặc 3x3.");
            }

            _size = size;
            _cells = new ItemStack[size * size];
            for (int i = 0; i < _cells.Length; i++)
            {
                _cells[i] = ItemStack.Empty;
            }
        }

        public ItemStack GetCell(int index)
        {
            ValidateIndex(index);
            return _cells[index] ?? ItemStack.Empty;
        }

        public void SetCell(int index, ItemStack stack)
        {
            ValidateIndex(index);
            _cells[index] = stack ?? ItemStack.Empty;
            GridChanged?.Invoke();
        }

        public void Clear()
        {
            for (int i = 0; i < _cells.Length; i++)
            {
                _cells[i] = ItemStack.Empty;
            }

            GridChanged?.Invoke();
        }

        /// <summary>
        /// Di chuyển nguyên liệu từ một ô trong túi đồ vào ô trên lưới chế tạo.
        /// Nếu <paramref name="one"/> = true chỉ chuyển 1 đơn vị.
        /// </summary>
        public bool TryPlaceFromInventory(Inventory inventory, int invSlot, int cellIndex, bool one = false)
        {
            if (inventory == null)
            {
                return false;
            }

            ValidateIndex(cellIndex);
            ItemStack source = inventory.GetSlot(invSlot);
            if (source == null || source.IsEmpty)
            {
                return false;
            }

            ItemStack target = _cells[cellIndex];
            int amount = one ? 1 : source.Count;

            if (target.IsEmpty)
            {
                ItemStack placed = new ItemStack(source.Definition, amount, source.Durability);
                source.Remove(amount);
                if (source.Count == 0)
                {
                    inventory.SetSlot(invSlot, ItemStack.Empty);
                }
                else
                {
                    inventory.SetSlot(invSlot, source);
                }

                _cells[cellIndex] = placed;
                GridChanged?.Invoke();
                return true;
            }

            if (target.Definition.Id == source.Definition.Id && target.Definition.MaxStackSize > 1)
            {
                int space = target.Definition.MaxStackSize - target.Count;
                if (space <= 0)
                {
                    return false;
                }

                int move = Math.Min(space, amount);
                target.Add(move);
                source.Remove(move);
                inventory.SetSlot(invSlot, source.Count == 0 ? ItemStack.Empty : source);
                GridChanged?.Invoke();
                return true;
            }

            if (one)
            {
                return false;
            }

            // Hoán đổi toàn bộ 2 ô khác loại
            _cells[cellIndex] = source;
            inventory.SetSlot(invSlot, target);
            GridChanged?.Invoke();
            return true;
        }

        /// <summary>
        /// Trả vật phẩm ở một ô trên lưới về lại túi đồ (giữ phần dư nếu túi đầy).
        /// </summary>
        public bool TryReturnCellToInventory(int cellIndex, Inventory inventory)
        {
            if (inventory == null)
            {
                return false;
            }

            ValidateIndex(cellIndex);
            ItemStack cell = _cells[cellIndex];
            if (cell.IsEmpty)
            {
                return false;
            }

            int remainder = inventory.AddItem(cell.Definition, cell.Count);
            if (remainder == cell.Count)
            {
                return false;
            }

            if (remainder == 0)
            {
                _cells[cellIndex] = ItemStack.Empty;
            }
            else
            {
                _cells[cellIndex] = new ItemStack(cell.Definition, remainder, cell.Durability);
            }

            GridChanged?.Invoke();
            return true;
        }

        /// <summary>
        /// Hoàn trả toàn bộ vật phẩm đang nằm trên lưới về túi đồ khi đóng giao diện.
        /// </summary>
        public void ReturnAllToInventory(Inventory inventory)
        {
            if (inventory == null)
            {
                return;
            }

            bool changed = false;
            for (int i = 0; i < _cells.Length; i++)
            {
                ItemStack cell = _cells[i];
                if (cell.IsEmpty)
                {
                    continue;
                }

                int remainder = inventory.AddItem(cell.Definition, cell.Count);
                if (remainder < cell.Count)
                {
                    changed = true;
                }

                _cells[i] = remainder == 0
                    ? ItemStack.Empty
                    : new ItemStack(cell.Definition, remainder, cell.Durability);
            }

            if (changed)
            {
                GridChanged?.Invoke();
            }
        }

        /// <summary>
        /// Trừ đúng 1 nguyên liệu ở mỗi ô đang có đồ sau khi chế tạo thành công.
        /// </summary>
        public void ConsumeOnePerOccupiedCell()
        {
            for (int i = 0; i < _cells.Length; i++)
            {
                ItemStack cell = _cells[i];
                if (cell.IsEmpty)
                {
                    continue;
                }

                cell.Remove(1);
                if (cell.Count == 0)
                {
                    _cells[i] = ItemStack.Empty;
                }
            }

            GridChanged?.Invoke();
        }

        private void ValidateIndex(int index)
        {
            if (index < 0 || index >= _cells.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(index), $"Chỉ số ô lưới phải nằm trong [0, {_cells.Length - 1}].");
            }
        }
    }
}
