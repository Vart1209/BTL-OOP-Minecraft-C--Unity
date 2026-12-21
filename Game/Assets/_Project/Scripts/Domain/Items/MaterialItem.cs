using Minecraft.Domain.Contracts;

namespace Minecraft.Domain.Items
{
    /// <summary>
    /// Vật phẩm nguyên liệu trung gian dùng để chế tạo (ví dụ: Que gỗ, Thỏi sắt).
    /// Tách riêng khỏi <see cref="BlockItem"/> để đảm bảo ngữ nghĩa OOP chính xác (không đặt ra thế giới được).
    /// </summary>
    public sealed class MaterialItem : Item
    {
        public MaterialItem(ItemId id, string name, int maxStackSize = 64)
            : base(id, name, maxStackSize)
        {
        }

        /// <inheritdoc />
        public override bool Use(ItemUseContext context)
        {
            return false;
        }
    }
}
