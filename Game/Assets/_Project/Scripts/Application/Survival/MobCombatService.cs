using System;
using System.Collections.Generic;
using System.Numerics;
using Minecraft.Domain.Entities;
using Minecraft.Domain.Entities.Mobs;

namespace Minecraft.Application.Survival
{
    /// <summary>
    /// Dịch vụ ứng dụng xử lý tương tác chiến đấu giữa người chơi và quái vật (Use Case UC08).
    /// <para>
    /// <b>Nguyên lý OOP &amp; Quy tắc nghiệp vụ áp dụng (dùng khi vấn đáp):</b>
    /// <list type="bullet">
    ///   <item><b>Single Responsibility Principle (SRP - Tiêu chí 16):</b> Chuyên trách tính toán khoảng cách va chạm, gây sát thương và kết liễu thực thể.</item>
    ///   <item><b>Phân quyền tác nhân (Quy tắc R12, Tiêu chí 4):</b> Khi người chơi ở chế độ Creative, nhận sát thương từ Mob sẽ bị chặn hoàn toàn (<c>CanTakeDamage == false</c>).</item>
    ///   <item><b>Quy tắc R9:</b> Nếu đòn đánh của Mob làm máu người chơi về 0, sự kiện tử vong được kích hoạt để đưa người chơi về điểm hồi sinh.</item>
    /// </list>
    /// </para>
    /// </summary>
    public sealed class MobCombatService
    {
        /// <summary>Thời gian hồi đòn / bất tử tạm thời (i-frame) mặc định sau khi người chơi trúng đòn (giây).</summary>
        public const float DefaultAttackCooldown = 1.0f;

        private readonly float _attackRange;
        private readonly float _attackCooldown;
        private float _playerHitCooldown;
        private float _damageMultiplier = 1.0f;

        /// <summary>Hệ số sát thương quái theo độ khó (Peaceful=0, Easy=0.67, Normal=1.0, Hard=1.67).</summary>
        public float DamageMultiplier
        {
            get => _damageMultiplier;
            set => _damageMultiplier = Math.Max(0f, value);
        }

        /// <summary>Cự ly tối đa để đòn đánh cận chiến có hiệu lực.</summary>
        public float AttackRange => _attackRange;

        /// <summary>Khoảng nghỉ tối thiểu giữa hai lần người chơi nhận sát thương từ quái (giây).</summary>
        public float AttackCooldown => _attackCooldown;

        /// <summary>Thời gian bất tử tạm thời còn lại của người chơi (giây).</summary>
        public float PlayerInvulnerabilityRemaining => _playerHitCooldown;

        /// <summary>
        /// Khởi tạo dịch vụ chiến đấu với tầm đánh và thời gian hồi đòn chỉ định.
        /// </summary>
        public MobCombatService(float attackRange = 2.0f, float attackCooldown = DefaultAttackCooldown)
        {
            if (attackRange <= 0f) throw new ArgumentOutOfRangeException(nameof(attackRange));
            if (attackCooldown < 0f) throw new ArgumentOutOfRangeException(nameof(attackCooldown));
            _attackRange = attackRange;
            _attackCooldown = attackCooldown;
        }

        /// <summary>
        /// Cấp thời gian miễn nhiễm sát thương tạm thời (ví dụ ngay sau khi hồi sinh) để tránh bị quái đánh chết liên hoàn.
        /// </summary>
        public void GrantRespawnInvulnerability(float durationSeconds)
        {
            if (durationSeconds > _playerHitCooldown)
            {
                _playerHitCooldown = durationSeconds;
            }
        }

        /// <summary>
        /// Duyệt danh sách sinh vật đang hoạt động và cho các quái vật thù địch (<c>IsHostile == true</c>) tấn công người chơi nếu trong tầm đánh.
        /// </summary>
        /// <param name="activeMobs">Danh sách Mob đang hoạt động trong thế giới.</param>
        /// <param name="player">Thực thể người chơi.</param>
        /// <returns>Số lượng đòn tấn công trúng đích trong lượt kiểm tra.</returns>
        public int ProcessHostileAttacks(IReadOnlyList<Mob> activeMobs, Player player)
        {
            return ProcessHostileAttacks(activeMobs, player, 0f);
        }

        /// <summary>
        /// Duyệt danh sách sinh vật thù địch và tấn công người chơi có áp dụng hồi chiêu / bất tử tạm thời (i-frame) theo <paramref name="deltaTime"/>.
        /// </summary>
        public int ProcessHostileAttacks(IReadOnlyList<Mob> activeMobs, Player player, float deltaTime)
        {
            if (deltaTime > 0f && _playerHitCooldown > 0f)
            {
                _playerHitCooldown = Math.Max(0f, _playerHitCooldown - deltaTime);
            }

            if (activeMobs == null || player == null || !player.IsAlive || _playerHitCooldown > 0f)
            {
                return 0;
            }

            int attacksCount = 0;
            for (int i = 0; i < activeMobs.Count; i++)
            {
                Mob mob = activeMobs[i];
                if (mob != null && mob.IsAlive && mob.IsHostile)
                {
                    int healthBefore = player.Health.Current;
                    if (TryMobAttackPlayer(mob, player))
                    {
                        attacksCount++;
                        if (player.Health.Current < healthBefore)
                        {
                            _playerHitCooldown = _attackCooldown;
                            break;
                        }
                    }
                }
            }

            return attacksCount;
        }

        /// <summary>
        /// Quái vật thực hiện đòn tấn công cận chiến vào người chơi.
        /// </summary>
        public bool TryMobAttackPlayer(Mob mob, Player player)
        {
            if (mob == null || player == null)
            {
                return false;
            }

            if (!mob.IsAlive || !player.IsAlive)
            {
                return false;
            }

            float distance = Vector3.Distance(mob.Position, player.Position);
            if (distance > _attackRange)
            {
                return false;
            }

            // Gây sát thương xét theo chế độ chơi và hệ số độ khó (Quy tắc R12)
            if (_damageMultiplier <= 0f)
            {
                return false;
            }

            int scaledDamage = Math.Max(1, (int)Math.Round(mob.AttackDamage * _damageMultiplier));
            player.Health.TakeDamage(scaledDamage, player.CurrentGameMode);
            return true;
        }

        /// <summary>
        /// Người chơi thực hiện đòn tấn công vào một sinh vật (Mob).
        /// </summary>
        public bool TryPlayerAttackMob(Player player, Mob targetMob, int weaponDamage)
        {
            if (player == null || targetMob == null)
            {
                return false;
            }

            if (!player.IsAlive || !targetMob.IsAlive)
            {
                return false;
            }

            float distance = Vector3.Distance(player.Position, targetMob.Position);
            if (distance > 3.5f) // Tầm đánh tay/vũ khí của người chơi
            {
                return false;
            }

            targetMob.Health.TakeDamage(weaponDamage);
            return true;
        }
    }
}
