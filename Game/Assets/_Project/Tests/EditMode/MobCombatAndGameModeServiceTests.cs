using System.Numerics;
using NUnit.Framework;
using Minecraft.Application.Survival;
using Minecraft.Domain.Contracts;
using Minecraft.Domain.Entities;
using Minecraft.Domain.Entities.Mobs;
using Minecraft.Domain.GameModes;

namespace Minecraft.Domain.Tests
{
    [TestFixture]
    public class MobCombatAndGameModeServiceTests
    {
        private MobCombatService _combatService;
        private GameModeService _gameModeService;

        [SetUp]
        public void SetUp()
        {
            _combatService = new MobCombatService(attackRange: 2.0f);
            _gameModeService = new GameModeService();
        }

        [Test]
        public void MobCombat_ZombieAttacksPlayerInSurvival_ReducesHealth()
        {
            var player = new Player(new Vector3(0f, 0f, 0f), new SurvivalMode(), maxHealth: 20);
            var zombie = new Zombie(new Vector3(1f, 0f, 0f)); // Khoảng cách 1.0 < 2.0

            bool hit = _combatService.TryMobAttackPlayer(zombie, player);

            Assert.IsTrue(hit);
            // Sát thương Zombie = 3 -> Máu người chơi còn 17
            Assert.AreEqual(17, player.Health.Current);
        }

        [Test]
        public void MobCombat_ZombieAttacksPlayerInCreative_PlayerTakesZeroDamage_RuleR12()
        {
            var player = new Player(new Vector3(0f, 0f, 0f), new CreativeMode(), maxHealth: 20);
            var zombie = new Zombie(new Vector3(1f, 0f, 0f));

            bool hit = _combatService.TryMobAttackPlayer(zombie, player);

            Assert.IsTrue(hit);
            // Quy tắc R12: Creative miễn nhiễm sát thương -> Máu vẫn nguyên 20
            Assert.AreEqual(20, player.Health.Current);
        }

        [Test]
        public void MobCombat_ZombieCannotAttackPlayerWhenTooFar()
        {
            var player = new Player(new Vector3(0f, 0f, 0f), new SurvivalMode(), maxHealth: 20);
            var zombie = new Zombie(new Vector3(5f, 0f, 0f)); // Khoảng cách 5.0 > 2.0

            bool hit = _combatService.TryMobAttackPlayer(zombie, player);

            Assert.IsFalse(hit);
            Assert.AreEqual(20, player.Health.Current);
        }

        [Test]
        public void MobCombat_PlayerAttacksMob_DamagesAndKillsMob()
        {
            var player = new Player(new Vector3(0f, 0f, 0f), new SurvivalMode());
            var cow = new Cow(new Vector3(1.5f, 0f, 0f)); // Máu ban đầu 10

            // Người chơi dùng vũ khí dame 5
            bool hit1 = _combatService.TryPlayerAttackMob(player, cow, weaponDamage: 5);
            Assert.IsTrue(hit1);
            Assert.AreEqual(5, cow.Health.Current);
            Assert.IsTrue(cow.IsAlive);

            // Đánh tiếp đòn thứ 2 dame 5 -> Máu về 0 -> Bò chết
            bool hit2 = _combatService.TryPlayerAttackMob(player, cow, weaponDamage: 5);
            Assert.IsTrue(hit2);
            Assert.AreEqual(0, cow.Health.Current);
            Assert.IsFalse(cow.IsAlive);
        }

        [Test]
        public void MobCombat_ProcessHostileAttacks_DamagesPlayerOnlyFromHostileMobsInRange()
        {
            var combatService = new MobCombatService(attackRange: 2.0f);
            var player = new Player(new Vector3(0, 10, 0), new SurvivalMode(), maxHealth: 20);

            var zombieNear = new Zombie(new Vector3(1.0f, 10, 0));     // Hostile, trong tầm -> gây 3 sát thương
            var zombieFar = new Zombie(new Vector3(15.0f, 10, 0));     // Hostile, ngoài tầm -> 0 sát thương
            var cowNear = new Cow(new Vector3(0.5f, 10, 0));           // Passive -> 0 sát thương

            int hitCount = combatService.ProcessHostileAttacks(new Mob[] { zombieNear, zombieFar, cowNear }, player);

            Assert.That(hitCount, Is.EqualTo(1));
            Assert.That(player.Health.CurrentHealth, Is.EqualTo(20 - zombieNear.AttackDamage));
        }

        [Test]
        public void MobCombat_ProcessHostileAttacks_RespectsAttackCooldownAndIFrames()
        {
            var combatService = new MobCombatService(attackRange: 2.0f, attackCooldown: 1.0f);
            var player = new Player(new Vector3(0, 10, 0), new SurvivalMode(), maxHealth: 20);
            var zombie1 = new Zombie(new Vector3(1.0f, 10, 0));
            var zombie2 = new Zombie(new Vector3(0.8f, 10, 0));

            // Frame 1: Chỉ chịu 1 đòn (i-frame ngăn cả 2 zombie đánh dồn 1 frame) -> 20 - 3 = 17
            int firstHits = combatService.ProcessHostileAttacks(new Mob[] { zombie1, zombie2 }, player, deltaTime: 0.016f);
            Assert.That(firstHits, Is.EqualTo(1));
            Assert.That(player.Health.Current, Is.EqualTo(17));

            // Nhiều frame liên tiếp trong thời gian hồi chiêu (< 1.0s): không nhận thêm sát thương
            for (int i = 0; i < 30; i++)
            {
                int blockedHits = combatService.ProcessHostileAttacks(new Mob[] { zombie1, zombie2 }, player, deltaTime: 0.016f);
                Assert.That(blockedHits, Is.EqualTo(0));
            }
            Assert.That(player.Health.Current, Is.EqualTo(17));

            // Hết thời gian hồi chiêu (>= 1.0s): nhận tiếp đúng 1 đòn -> 17 - 3 = 14
            int nextHits = combatService.ProcessHostileAttacks(new Mob[] { zombie1, zombie2 }, player, deltaTime: 0.6f);
            Assert.That(nextHits, Is.EqualTo(1));
            Assert.That(player.Health.Current, Is.EqualTo(14));
        }

        [Test]
        public void MobCombat_GrantRespawnInvulnerability_BlocksHostileDamageDuringGracePeriod()
        {
            var combatService = new MobCombatService(attackRange: 2.0f, attackCooldown: 1.0f);
            var player = new Player(new Vector3(0, 10, 0), new SurvivalMode(), maxHealth: 20);
            var zombie = new Zombie(new Vector3(1.0f, 10, 0));

            combatService.GrantRespawnInvulnerability(2.0f);

            Assert.That(combatService.ProcessHostileAttacks(new Mob[] { zombie }, player, deltaTime: 0.5f), Is.EqualTo(0));
            Assert.That(player.Health.Current, Is.EqualTo(20));

            Assert.That(combatService.ProcessHostileAttacks(new Mob[] { zombie }, player, deltaTime: 1.4f), Is.EqualTo(0));
            Assert.That(player.Health.Current, Is.EqualTo(20));

            Assert.That(combatService.ProcessHostileAttacks(new Mob[] { zombie }, player, deltaTime: 0.2f), Is.EqualTo(1));
            Assert.That(player.Health.Current, Is.EqualTo(17));
        }

        [Test]
        public void MobCombat_PlayerAttacksZombieAtPointBlank_ReducesZombieHealth()
        {
            var player = new Player(new Vector3(0f, 0f, 0f), new SurvivalMode());
            var zombie = new Zombie(new Vector3(0.2f, 0f, 0f)); // Rất sát mặt người chơi

            bool hit = _combatService.TryPlayerAttackMob(player, zombie, weaponDamage: 4);

            Assert.IsTrue(hit);
            Assert.AreEqual(16, zombie.Health.Current);
            Assert.IsTrue(zombie.IsAlive);
        }

        [Test]
        public void GameModeService_SwitchesGameModesSeamlessly()
        {
            var player = new Player(new Vector3(0f, 0f, 0f), new SurvivalMode());
            Assert.AreEqual("Survival", player.CurrentGameMode.ModeName);

            // Chuyển sang Creative
            _gameModeService.SwitchToCreative(player);
            Assert.AreEqual("Creative", player.CurrentGameMode.ModeName);
            Assert.IsFalse(player.CurrentGameMode.CanTakeDamage);

            // Chuyển sang Adventure (Bài mở rộng)
            _gameModeService.SwitchToAdventure(player);
            Assert.AreEqual("Adventure", player.CurrentGameMode.ModeName);
            Assert.IsFalse(player.CurrentGameMode.CanBreakBlock(BlockId.Stone));

            // Chuyển lại Survival
            _gameModeService.SwitchToSurvival(player);
            Assert.AreEqual("Survival", player.CurrentGameMode.ModeName);
        }
    }
}
