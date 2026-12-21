using System;
using Minecraft.Domain.Blocks;
using Minecraft.Domain.Contracts;

namespace Minecraft.Domain.Items
{
    /// <summary>
    /// Vật phẩm công cụ hoặc vũ khí hỗ trợ khai thác tài nguyên và chiến đấu.
    /// <para>
    /// <b>Nguyên lý OOP &amp; Quy tắc nghiệp vụ (dùng khi vấn đáp):</b>
    /// <list type="bullet">
    ///   <item><b>Kế thừa &amp; Đa hình (Inheritance &amp; Polymorphism - Tiêu chí 14):</b> Kế thừa từ <see cref="Item"/>.</item>
    ///   <item><b>Quy tắc R6 (Tiêu chí 3):</b> Mọi công cụ đều có số lượng xếp chồng tối đa là 1 (<c>MaxStackSize = 1</c>).</item>
    ///   <item><b>Quy tắc R4 (Tiêu chí 3):</b> Thời gian đào một khối được tính bằng công thức: <c>Thời gian đào = Độ cứng / Hệ số công cụ</c>. Khối không hợp công cụ đào với tốc độ cơ bản; ở chế độ Creative đào tức thì (0 giây); Bedrock không thể đào (vô cực).</item>
    /// </list>
    /// </para>
    /// </summary>
    public sealed class ToolItem : Item
    {
        private readonly ToolType _toolCategory;
        private readonly float _miningSpeedMultiplier;
        private readonly int _attackDamage;
        private readonly ToolTier _tier;
        private readonly int _maxDurability;

        /// <summary>Chủng loại công cụ.</summary>
        public ToolType ToolCategory => _toolCategory;

        /// <summary>Cấp bậc chất liệu của công cụ (Tier 1..4).</summary>
        public ToolTier Tier => _tier;

        /// <summary>Độ bền tối đa của công cụ trước khi bị gãy nát.</summary>
        public int MaxDurability => _maxDurability;

        /// <summary>Hệ số nhân tốc độ khai thác khối tương thích (> 0).</summary>
        public float MiningSpeedMultiplier => _miningSpeedMultiplier;

        /// <summary>Sát thương vật lý khi tấn công quái vật / thực thể.</summary>
        public int AttackDamage => _attackDamage;

        /// <summary>
        /// Khởi tạo một công cụ với cấp bậc và độ bền xác định.
        /// </summary>
        public ToolItem(
            ItemId id,
            string name,
            ToolType toolCategory,
            float miningSpeedMultiplier,
            int attackDamage,
            ToolTier tier = ToolTier.Wood,
            int maxDurability = 59)
            : base(id, name, maxStackSize: 1)
        {
            if (miningSpeedMultiplier <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(miningSpeedMultiplier), "Hệ số tốc độ đào phải > 0.");
            }

            if (attackDamage < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(attackDamage), "Sát thương tấn công phải >= 1.");
            }

            if (maxDurability < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(maxDurability), "Độ bền tối đa phải >= 1.");
            }

            _toolCategory = toolCategory;
            _miningSpeedMultiplier = miningSpeedMultiplier;
            _attackDamage = attackDamage;
            _tier = tier;
            _maxDurability = maxDurability;
        }

        /// <summary>
        /// Tính toán thời gian cần thiết để đào vỡ một khối chuẩn công thức Minecraft 1.8 Wiki (Quy tắc R4):
        /// <c>Hardness * (canHarvest ? 1.5 : 5.0) / speedMultiplier</c>.
        /// </summary>
        public float GetMiningDuration(BlockType block, IGameMode mode)
        {
            return CalculateBreakTimeSeconds(block, this, mode);
        }

        /// <summary>
        /// Kiểm tra công cụ đang cầm (có thể null = tay không) có đủ điều kiện thu hoạch khối hay không.
        /// </summary>
        public static bool CanHarvestBlock(BlockType block, ToolItem heldTool)
        {
            if (block == null) throw new ArgumentNullException(nameof(block));
            if (block.RequiredToolTier <= ToolTier.Hand) return true;
            if (heldTool == null) return false;

            bool rightCategory = block.PreferredTool == ToolType.None || heldTool.ToolCategory == block.PreferredTool;
            return rightCategory && heldTool.Tier >= block.RequiredToolTier;
        }

        /// <summary>
        /// Tính thời gian phá khối (giây) chuẩn Minecraft 1.8 Wiki cho cả tay không (<paramref name="heldTool"/> = null) và mọi loại công cụ.
        /// </summary>
        public static float CalculateBreakTimeSeconds(BlockType block, ToolItem heldTool, IGameMode mode)
        {
            if (block == null)
            {
                throw new ArgumentNullException(nameof(block));
            }

            if (mode != null && mode.InstantBreak)
            {
                return 0f;
            }

            if (block.Hardness < 0f)
            {
                return float.PositiveInfinity;
            }

            if (block.Hardness <= 0f)
            {
                return 0f;
            }

            bool canHarvest = CanHarvestBlock(block, heldTool);
            float speedMultiplier = 1.0f;
            if (heldTool != null && block.PreferredTool != ToolType.None && heldTool.ToolCategory == block.PreferredTool)
            {
                speedMultiplier = heldTool.MiningSpeedMultiplier;
            }
            else if (heldTool != null && heldTool.ToolCategory == ToolType.Sword && block.Id == BlockId.Leaves)
            {
                speedMultiplier = 1.5f;
            }

            float baseFactor = canHarvest ? 1.5f : 5.0f;
            return (block.Hardness * baseFactor) / speedMultiplier;
        }

        /// <inheritdoc />
        public override bool Use(ItemUseContext context)
        {
            // Sử dụng công cụ (tấn công hoặc vung tay đào khối)
            return true;
        }
    }
}

