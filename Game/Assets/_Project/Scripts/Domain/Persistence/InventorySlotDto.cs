namespace Minecraft.Domain.Persistence
{
    /// <summary>
    /// Đối tượng DTO lưu thông tin một ô trong túi đồ người chơi.
    /// </summary>
    public sealed class InventorySlotDto
    {
        public int SlotIndex { get; set; }
        public string ItemId { get; set; }
        public int Count { get; set; }

        /// <summary>Độ bền hiện tại của công cụ (-1 nếu mặc định đầy độ bền hoặc không phải công cụ).</summary>
        public int Durability { get; set; } = -1;
    }
}
