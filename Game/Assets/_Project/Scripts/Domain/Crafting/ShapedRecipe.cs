using System;
using Minecraft.Domain.Contracts;
using Minecraft.Domain.Items;

namespace Minecraft.Domain.Crafting
{
    /// <summary>
    /// Công thức chế tạo theo hình dạng (Shaped Recipe) chuẩn Minecraft 1.12.
    /// Tự động cắt biên rỗng (trimmed bounding box) nên công thức 1×2 (Stick) hay 2×2 (CraftingTable)
    /// có thể xếp ở bất kỳ vị trí nào trên cả lưới 2×2 lẫn lưới 3×3.
    /// </summary>
    public sealed class ShapedRecipe
    {
        private readonly string _recipeId;
        private readonly int _width;
        private readonly int _height;
        private readonly ItemId[] _pattern;
        private readonly ItemId _outputItemId;
        private readonly int _outputCount;

        public string RecipeId => _recipeId;
        public int Width => _width;
        public int Height => _height;
        public ItemId OutputItemId => _outputItemId;
        public int OutputCount => _outputCount;

        public ShapedRecipe(
            string recipeId,
            int width,
            int height,
            ItemId[] pattern,
            ItemId outputItemId,
            int outputCount = 1)
        {
            if (string.IsNullOrWhiteSpace(recipeId))
            {
                throw new ArgumentException("Mã công thức không được để trống.", nameof(recipeId));
            }

            if (width < 1 || width > 3 || height < 1 || height > 3)
            {
                throw new ArgumentOutOfRangeException(nameof(width), "Kích thước mẫu phải nằm trong [1, 3].");
            }

            if (pattern == null || pattern.Length != width * height)
            {
                throw new ArgumentException("Mảng mẫu phải có độ dài bằng width * height.", nameof(pattern));
            }

            if (outputCount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(outputCount), "Số lượng thành phẩm phải > 0.");
            }

            _recipeId = recipeId;
            _width = width;
            _height = height;
            _pattern = (ItemId[])pattern.Clone();
            _outputItemId = outputItemId;
            _outputCount = outputCount;
        }

        /// <summary>
        /// Kiểm tra xem lưới chế tạo hiện tại có khớp chính xác với hình dạng công thức hay không.
        /// </summary>
        public bool Matches(CraftingGrid grid)
        {
            if (grid == null)
            {
                return false;
            }

            int size = grid.Size;
            int minR = size, maxR = -1, minC = size, maxC = -1;

            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    ItemStack stack = grid.GetCell(r * size + c);
                    if (!stack.IsEmpty)
                    {
                        if (r < minR) minR = r;
                        if (r > maxR) maxR = r;
                        if (c < minC) minC = c;
                        if (c > maxC) maxC = c;
                    }
                }
            }

            if (maxR < 0)
            {
                return false;
            }

            int boxW = maxC - minC + 1;
            int boxH = maxR - minR + 1;
            if (boxW != _width || boxH != _height)
            {
                return false;
            }

            for (int r = 0; r < _height; r++)
            {
                for (int c = 0; c < _width; c++)
                {
                    ItemStack stack = grid.GetCell((minR + r) * size + (minC + c));
                    ItemId actual = stack.IsEmpty ? ItemId.None : stack.Definition.Id;
                    if (actual != _pattern[r * _width + c])
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
