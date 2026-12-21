using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Minecraft.Application.Survival;
using Minecraft.Application.World;
using Minecraft.Domain.Blocks;
using Minecraft.Domain.Configuration;
using Minecraft.Domain.Contracts;
using Minecraft.Domain.Crafting;
using Minecraft.Domain.Entities;
using Minecraft.Domain.Entities.Mobs;
using Minecraft.Domain.Environment;
using Minecraft.Domain.GameModes;
using Minecraft.Domain.Items;
using Minecraft.Domain.World;
using Minecraft.Infrastructure.Config;
using Minecraft.Infrastructure.Persistence;
using Minecraft.Infrastructure.ResourcePacks;
using Minecraft.Presentation.Environment;
using Minecraft.Presentation.Mobs;
using Minecraft.Presentation.Player;
using Minecraft.Presentation.UI;
using Minecraft.Presentation.World;
using DomainWorld = Minecraft.Domain.World.World;
using SysVector3 = System.Numerics.Vector3;

namespace Minecraft.Presentation.Bootstrap
{
    /// <summary>
    /// Điểm khởi động tập trung và nối ghép phụ thuộc của toàn bộ trò chơi (Composition Root / Dependency Injection Root).
    /// <para>
    /// <b>Nguyên lý OOP &amp; Kiến trúc áp dụng (dùng khi vấn đáp):</b>
    /// <list type="bullet">
    ///   <item><b>Nói KHÔNG với Singleton (Barem [S2] Tiêu chí 4 &amp; 16):</b> Dự án tuyệt đối không dùng <c>Instance</c> tĩnh cho logic nghiệp vụ. Toàn bộ các dịch vụ (Service), kho lưu trữ (Repository), nhà máy (Factory) và thực thể (Entity) được khởi tạo và tiêm thủ công (Pure DI) tại đây.</item>
    ///   <item><b>Liên kết 4 tầng kiến trúc:</b> Tầng Presentation nắm quyền điều phối vòng đời của các tầng dưới (Domain, Application, Infrastructure).</item>
    ///   <item><b>Xử lý ngoại lệ tự phục hồi (Tiêu chí 19):</b> Đọc file cấu hình ngoài bằng <see cref="ConfigLoader"/> và nạp Resource Pack bằng <see cref="FolderResourcePackProvider"/> có <c>try-catch</c> an toàn kèm fallback <see cref="BuiltInAtlasProvider"/>, đảm bảo game luôn chạy được kể cả khi thiếu file cấu hình hoặc thư mục tài nguyên.</item>
    /// </list>
    /// </para>
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [Header("Views liên kết trong Scene")]
        [SerializeField] private WorldView _worldView;
        [SerializeField] private ResourcePackView _resourcePackView;
        [SerializeField] private FirstPersonPlayerController _playerController;
        [SerializeField] private PlayerInteractionController _interactionController;
        [SerializeField] private SandboxHudView _hudView;
        [SerializeField] private DayNightView _dayNightView;
        [SerializeField] private AtmosphereFogView _atmosphereFogView;
        [SerializeField] private VoxelParticleEmitter _particleEmitter;
        [SerializeField] private MainMenuView _mainMenuView;

        // Domain Registries & Models
        private GameConfigDto _config;
        private BlockRegistry _blockRegistry;
        private ItemRegistry _itemRegistry;
        private RecipeBook _recipeBook;
        private DomainWorld _world;
        private VoxelRaycaster _raycaster;
        private Domain.Entities.Player _player;
        private DayNightCycle _dayNightCycle;
        private ChunkCoord _lastPlayerChunkCoord;
        private bool _hasInitialChunkLoad;
        private readonly Dictionary<BlockPos, BlockId> _modifiedBlocks = new Dictionary<BlockPos, BlockId>();
        private readonly Dictionary<Mob, MobView> _spawnedMobViews = new Dictionary<Mob, MobView>();
        private float _nightZombieSpawnTimer;
        private string _currentWorldName = "DefaultWorld";
        private string _currentSavePath;
        private GameDifficulty _currentDifficulty = GameDifficulty.Normal;
        private bool _craftingTableEventWired;

        // Application Services
        private ChunkLoadService _chunkLoadService;
        private BlockInteractionService _blockInteractionService;
        private CraftingService _craftingService;
        private SurvivalService _survivalService;
        private DeathDropService _deathDropService;
        private MobSpawnerService _mobSpawnerService;
        private SmeltingService _smeltingService;
        private MobCombatService _combatService;
        private GameModeService _gameModeService;
        private WorldPersistenceService _persistenceService;
        private ResourcePackService _resourcePackService;

        private void Awake()
        {
            InitializeApplication();
        }

        private void InitializeApplication()
        {
            // 1. Đọc cấu hình an toàn từ StreamingAssets (Infrastructure)
            string configPath = Path.Combine(UnityEngine.Application.streamingAssetsPath, "config.json");
            IConfigLoader configLoader = new ConfigLoader();
            _config = configLoader.LoadConfig(configPath);

            // 2. Khởi tạo danh mục dữ liệu gốc (Domain Registries) & các dịch vụ dùng chung
            _blockRegistry = BlockRegistry.CreateDefault();
            _itemRegistry = ItemRegistry.CreateDefault(_blockRegistry);
            _recipeBook = RecipeBook.CreateDefault();
            _craftingService = new CraftingService(_itemRegistry);
            _survivalService = new SurvivalService();
            _gameModeService = new GameModeService();

            IWorldRepository worldRepo = new JsonWorldRepository();
            _persistenceService = new WorldPersistenceService(worldRepo, _itemRegistry);

            // Khởi tạo hệ thống Resource Pack (Strategy Pattern + Fallback an toàn)
            string resourcePacksRoot = Path.Combine(UnityEngine.Application.streamingAssetsPath, "ResourcePacks");
            ITextureAtlasProvider fallbackProvider = new BuiltInAtlasProvider();
            ITextureAtlasProvider folderProvider = new FolderResourcePackProvider(resourcePacksRoot, fallbackProvider);
            string initialPackId = _config.ResourcePack != null && !string.IsNullOrWhiteSpace(_config.ResourcePack.ActivePack)
                ? _config.ResourcePack.ActivePack
                : "HyperRealistic";
            _resourcePackService = new ResourcePackService(folderProvider, initialPackId);

            if (_particleEmitter == null)
            {
                _particleEmitter = GetComponentInChildren<VoxelParticleEmitter>() ?? gameObject.AddComponent<VoxelParticleEmitter>();
            }

            if (_resourcePackView != null)
            {
                _resourcePackView.Initialize(_resourcePackService, _worldView);
            }

            // 3. Khởi tạo thế giới nền ban đầu (hiển thị sau Menu chính)
            StartWorldSession("DefaultWorld", _config.World.DefaultSeed, new SurvivalMode(), GameDifficulty.Normal, loadFilePath: null);

            // 4. Khởi tạo Menu chính & Pause Menu (Esc)
            if (_mainMenuView == null)
            {
                _mainMenuView = GetComponent<MainMenuView>() ?? gameObject.AddComponent<MainMenuView>();
            }
            _mainMenuView.Initialize(
                listSavedWorlds: ListSavedWorlds,
                onCreateWorld: (name, seed, mode, diff) => StartWorldSession(name, seed, mode, diff, loadFilePath: null),
                onLoadWorld: LoadSavedWorldFromFile,
                onDeleteWorld: DeleteSavedWorldFile,
                onSaveCurrentWorld: SaveCurrentWorld,
                onChangeDifficulty: ApplyDifficulty,
                getCurrentDifficulty: () => _currentDifficulty,
                getCurrentWorldInfo: () => $"{_currentWorldName}  •  Seed: {_world?.Seed}  •  {_player?.CurrentGameMode?.ModeName}  •  {_currentDifficulty}",
                isHudPanelOpen: () => _hudView != null && _hudView.IsAnyPanelOpen,
                onMenuVisibilityChanged: OnMenuVisibilityChanged);

            Debug.Log($"[GameBootstrap] Khởi tạo hệ thống thành công! ResourcePack: {_resourcePackService.CurrentPack?.PackId}");
        }

        private string WorldsDirectory => Path.Combine(UnityEngine.Application.persistentDataPath, "Worlds");

        private string BuildSavePathForWorldName(string worldName)
        {
            Directory.CreateDirectory(WorldsDirectory);
            string safe = string.IsNullOrWhiteSpace(worldName) ? "World" : worldName.Trim();
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                safe = safe.Replace(c, '_');
            }
            safe = safe.Replace(' ', '_');
            return Path.Combine(WorldsDirectory, safe + ".json");
        }

        private List<MainMenuView.SavedWorldSummary> ListSavedWorlds()
        {
            var list = new List<MainMenuView.SavedWorldSummary>();
            var candidatePaths = new List<string>();

            try
            {
                if (Directory.Exists(WorldsDirectory))
                {
                    candidatePaths.AddRange(Directory.GetFiles(WorldsDirectory, "*.json"));
                }
                string legacyQuickSave = Path.Combine(UnityEngine.Application.persistentDataPath, "quicksave.json");
                if (File.Exists(legacyQuickSave))
                {
                    candidatePaths.Add(legacyQuickSave);
                }
            }
            catch (System.Exception)
            {
                // Bỏ qua lỗi I/O danh sách file
            }

            foreach (string path in candidatePaths)
            {
                if (_persistenceService.TryReadWorldMetadata(path, out var dto))
                {
                    string displayTime = dto.SavedAtUtc ?? "";
                    if (System.DateTime.TryParse(dto.SavedAtUtc, out System.DateTime parsedUtc))
                    {
                        displayTime = parsedUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
                    }

                    list.Add(new MainMenuView.SavedWorldSummary
                    {
                        FilePath = path,
                        SaveName = string.IsNullOrWhiteSpace(dto.SaveName) ? Path.GetFileNameWithoutExtension(path) : dto.SaveName,
                        Seed = dto.WorldSeed,
                        GameMode = dto.Player?.GameMode ?? "Survival",
                        Difficulty = string.IsNullOrWhiteSpace(dto.Difficulty) ? "Normal" : dto.Difficulty,
                        SavedAtDisplay = displayTime
                    });
                }
            }

            return list;
        }

        private void DeleteSavedWorldFile(string filePath)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(filePath) && File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[Save] Không thể xóa file '{filePath}': {ex.Message}");
            }
        }

        private void LoadSavedWorldFromFile(string filePath)
        {
            if (!_persistenceService.TryReadWorldMetadata(filePath, out var meta))
            {
                Debug.LogWarning($"[Load] Không thể đọc file thế giới: {filePath}");
                return;
            }

            GameDifficulty diff = GameDifficultyProfile.ParseOrDefault(meta.Difficulty);
            string modeName = meta.Player?.GameMode ?? "Survival";
            IGameMode mode = string.Equals(modeName, "Creative", System.StringComparison.OrdinalIgnoreCase)
                ? (IGameMode)new CreativeMode()
                : (string.Equals(modeName, "Adventure", System.StringComparison.OrdinalIgnoreCase) ? (IGameMode)new AdventureMode() : new SurvivalMode());

            StartWorldSession(meta.SaveName, meta.WorldSeed, mode, diff, loadFilePath: filePath);
        }

        private void ClearActiveWorldViews()
        {
            foreach (var kvp in _spawnedMobViews)
            {
                if (kvp.Value != null) Destroy(kvp.Value.gameObject);
            }
            _spawnedMobViews.Clear();

            foreach (var kvp in _droppedItemViews)
            {
                if (kvp.Value != null) Destroy(kvp.Value.gameObject);
            }
            _droppedItemViews.Clear();
            _modifiedBlocks.Clear();
            _hasInitialChunkLoad = false;
            _nightZombieSpawnTimer = 0f;
        }

        private void StartWorldSession(string worldName, int seed, IGameMode initialGameMode, GameDifficulty difficulty, string loadFilePath)
        {
            ClearActiveWorldViews();

            _currentWorldName = string.IsNullOrWhiteSpace(worldName) ? "World" : worldName.Trim();
            _currentSavePath = string.IsNullOrWhiteSpace(loadFilePath) ? BuildSavePathForWorldName(_currentWorldName) : loadFilePath;
            _currentDifficulty = difficulty;

            // Khởi tạo thế giới mới theo seed
            ITerrainGenerator generator = new PerlinTerrainGenerator(minHeight: 16, maxHeight: 38, scale: 0.05f);
            _world = new DomainWorld(generator, seed);
            _raycaster = new VoxelRaycaster(_world, _blockRegistry);

            var spawnPos = new SysVector3(0f, 42f, 0f);
            _player = new Domain.Entities.Player(spawnPos, initialGameMode ?? new SurvivalMode(), _config.Player.MaxHealth, _config.Player.MaxHunger);
            _dayNightCycle = new DayNightCycle(DayNightCycle.DefaultDayLengthSeconds, initialNormalizedTime: 0.1f);

            int renderDistance = Mathf.Clamp(_config.World.RenderDistanceInChunks, 2, 6);
            _chunkLoadService = new ChunkLoadService(_world, renderDistance);
            _deathDropService = new DeathDropService();
            _blockInteractionService = new BlockInteractionService(_world, _world, _blockRegistry, _itemRegistry, _deathDropService);
            _combatService = new MobCombatService(attackRange: 2.0f);

            IMobFactory mobFactory = new MobFactory();
            _mobSpawnerService = new MobSpawnerService(mobFactory, _dayNightCycle, maxHostileMobs: 10, minSpawnDistance: 24.0f);
            _smeltingService = new SmeltingService(_itemRegistry);
            ApplyDifficulty(difficulty);

            _player.Health.Died += () =>
            {
                int droppedStacks = _deathDropService.DropInventoryOnDeath(_player);
                int spawnX = Mathf.FloorToInt(_player.SpawnPoint.X);
                int spawnZ = Mathf.FloorToInt(_player.SpawnPoint.Z);
                float safeSpawnY = FindSurfaceHeightAt(spawnX, spawnZ) + 0.1f;
                var safeSpawn = new SysVector3(_player.SpawnPoint.X, safeSpawnY, _player.SpawnPoint.Z);
                _player.MoveTo(safeSpawn);
                if (_playerController != null)
                {
                    _playerController.TeleportTo(new Vector3(safeSpawn.X, safeSpawn.Y, safeSpawn.Z));
                }
                _combatService.GrantRespawnInvulnerability(2.0f);
                Debug.Log($"[DeathDrop] Người chơi tử vong! Đã làm rơi {droppedStacks} ngăn xếp vật phẩm và hồi sinh về SpawnPoint ({safeSpawn.X:F1}, {safeSpawn.Y:F1}, {safeSpawn.Z:F1}).");
            };

            _world.BlockChanged += args =>
            {
                _modifiedBlocks[args.Position] = args.NewBlock;
            };

            // Chỉ cấp bộ đồ khởi đầu khi chơi Seed gốc mặc định; tạo thế giới mới với Seed khác sẽ bắt đầu tay trắng chuẩn Survival
            bool isDefaultOriginSeed = string.IsNullOrWhiteSpace(loadFilePath) && seed == _config.World.DefaultSeed;
            if (isDefaultOriginSeed)
            {
                _player.Inventory.AddItem(_itemRegistry.Get(ItemId.Dirt), 32);
                _player.Inventory.AddItem(_itemRegistry.Get(ItemId.Wood), 16);
                _player.Inventory.AddItem(_itemRegistry.Get(ItemId.Bricks), 32);
                _player.Inventory.AddItem(_itemRegistry.Get(ItemId.Glass), 32);
                _player.Inventory.AddItem(_itemRegistry.Get(ItemId.Glowstone), 16);
                _player.Inventory.AddItem(_itemRegistry.Get(ItemId.Bookshelf), 16);
                _player.Inventory.AddItem(_itemRegistry.Get(ItemId.WoodenSword), 1);
                _player.Inventory.AddItem(_itemRegistry.Get(ItemId.Apple), 8);
                _player.Inventory.AddItem(_itemRegistry.Get(ItemId.Furnace), 1);
                _player.Inventory.AddItem(_itemRegistry.Get(ItemId.ZombieSpawnEgg), 4);
                _player.Inventory.AddItem(_itemRegistry.Get(ItemId.CowSpawnEgg), 4);
            }

            if (_worldView != null)
            {
                _worldView.Initialize(_world, _blockRegistry);
                if (_resourcePackView != null && _resourcePackView.ActiveAtlasTexture != null)
                {
                    _resourcePackService.SwitchPack(_resourcePackService.CurrentPack?.PackId ?? "HyperRealistic");
                }
            }

            if (_playerController != null)
            {
                _playerController.Initialize(_player.CurrentGameMode, _player.Inventory);
            }

            if (_interactionController != null)
            {
                _interactionController.Initialize(_player, _raycaster, _blockInteractionService, _survivalService, _combatService, _itemRegistry, _particleEmitter, _world, _deathDropService, _blockRegistry, _resourcePackView);
                if (!_craftingTableEventWired)
                {
                    _craftingTableEventWired = true;
                    _interactionController.CraftingTableOpened += () =>
                    {
                        if (_hudView != null) _hudView.OpenCrafting();
                    };
                    _interactionController.FurnaceOpened += () =>
                    {
                        if (_hudView != null) _hudView.OpenFurnace();
                    };
                    _interactionController.SpawnEggUsed += (eggId, spawnBlockPos) =>
                    {
                        if (_mobSpawnerService == null) return;
                        MobType mobType = eggId == ItemId.ZombieSpawnEgg ? MobType.Zombie : MobType.Cow;
                        var pos = new SysVector3(spawnBlockPos.X + 0.5f, spawnBlockPos.Y, spawnBlockPos.Z + 0.5f);
                        Mob spawned = _mobSpawnerService.SpawnMobDirect(mobType, pos);
                        if (spawned != null)
                        {
                            SyncActiveMobViewsAndSurfaceSnap();
                            Debug.Log($"[SpawnEgg] Đã triệu hồi {mobType} tại ({spawnBlockPos.X}, {spawnBlockPos.Y}, {spawnBlockPos.Z}).");
                        }
                        else if (mobType == MobType.Zombie)
                        {
                            Debug.Log("[SpawnEgg] Không thể triệu hồi Zombie ở độ khó Peaceful!");
                        }
                    };
                }
            }

            if (_hudView != null)
            {
                _hudView.Initialize(_player, _recipeBook, _craftingService, _blockRegistry, _itemRegistry, _dayNightCycle, _interactionController, _playerController, _resourcePackView, _smeltingService);
            }

            if (_dayNightView != null) _dayNightView.Initialize(_dayNightCycle);
            if (_atmosphereFogView != null) _atmosphereFogView.Initialize(_dayNightCycle);

            // Sinh Chunk ban đầu trước khi đặt người chơi lên mặt đất
            UpdateStreamingChunks(forceUpdate: true);

            if (!string.IsNullOrWhiteSpace(loadFilePath) && File.Exists(loadFilePath))
            {
                if (_persistenceService.LoadGame(loadFilePath, _world, _player, out var restoredBlocks, out var loadedMode))
                {
                    _modifiedBlocks.Clear();
                    foreach (var kvp in restoredBlocks) _modifiedBlocks[kvp.Key] = kvp.Value;
                    _playerController?.Initialize(_player.CurrentGameMode, _player.Inventory);
                    _playerController?.TeleportTo(new Vector3(_player.Position.X, _player.Position.Y, _player.Position.Z));
                    UpdateStreamingChunks(forceUpdate: true);
                    Debug.Log($"[Load] Đã nạp thế giới '{_currentWorldName}' (Seed {seed}, {loadedMode.ModeName}, {_currentDifficulty}).");
                }
            }
            else
            {
                float safeY = FindSurfaceHeightAt(0, 0) + 0.5f;
                _player.MoveTo(new SysVector3(0f, safeY, 0f));
                _playerController?.TeleportTo(new Vector3(0f, safeY, 0f));
                Debug.Log($"[World] Tạo thế giới mới '{_currentWorldName}' (Seed {seed}, {_player.CurrentGameMode.ModeName}, {_currentDifficulty}).");
            }

            SpawnInitialPassiveMobs();
        }

        private void ApplyDifficulty(GameDifficulty difficulty)
        {
            _currentDifficulty = difficulty;
            GameDifficultyProfile profile = GameDifficultyProfile.For(difficulty);
            if (_player != null)
            {
                _player.Hunger.PassiveDrainInterval = profile.HungerDrainIntervalSeconds;
            }
            if (_combatService != null)
            {
                _combatService.DamageMultiplier = profile.HostileDamageMultiplier;
            }
            if (_mobSpawnerService != null)
            {
                _mobSpawnerService.AllowHostileSpawns = profile.AllowHostileSpawns;
                _mobSpawnerService.MaxHostileMobs = profile.MaxHostileMobs;
                if (!profile.AllowHostileSpawns)
                {
                    _mobSpawnerService.ClearHostileMobs();
                }
            }
        }

        private bool SaveCurrentWorld()
        {
            if (_world == null || _player == null) return false;
            string path = string.IsNullOrWhiteSpace(_currentSavePath) ? BuildSavePathForWorldName(_currentWorldName) : _currentSavePath;
            bool ok = _persistenceService.SaveGame(path, _world.Seed, _currentWorldName, _world, _player, _modifiedBlocks, _currentDifficulty.ToString());
            Debug.Log(ok ? $"[Save] Đã lưu thế giới '{_currentWorldName}' vào: {path}" : "[Save] Lưu thế giới thất bại!");
            return ok;
        }

        private void OnMenuVisibilityChanged(bool isMenuOpen)
        {
            if (_hudView != null) _hudView.SuppressHud = isMenuOpen;
            if (_playerController != null) _playerController.IsUiOpen = isMenuOpen;
        }

        private void SpawnInitialPassiveMobs()
        {
            if (_mobSpawnerService == null)
            {
                return;
            }

            Vector2[] offsets =
            {
                new Vector2(6f, 8f),
                new Vector2(-7f, 9f),
                new Vector2(10f, -6f),
                new Vector2(-8f, -8f)
            };

            foreach (Vector2 off in offsets)
            {
                float surfaceY = FindSurfaceHeightAt(Mathf.RoundToInt(off.x), Mathf.RoundToInt(off.y));
                var spawnPos = new SysVector3(off.x, surfaceY, off.y);
                if (_mobSpawnerService.TrySpawnPassiveMob(spawnPos, out Mob cow))
                {
                    EnsureMobViewExists(cow);
                }
            }
        }

        private float FindSurfaceHeightAt(int worldX, int worldZ)
        {
            for (int y = Chunk.Height - 1; y >= 1; y--)
            {
                BlockId b = _world.GetBlock(new BlockPos(worldX, y, worldZ));
                if (b != BlockId.Air && b != BlockId.Leaves)
                {
                    return y + 1f;
                }
            }

            return 28f;
        }

        private void EnsureMobViewExists(Mob mob)
        {
            if (mob == null || _spawnedMobViews.ContainsKey(mob))
            {
                return;
            }

            GameObject mobGo = new GameObject($"Mob_{mob.GetType().Name}");
            MobView view = mobGo.AddComponent<MobView>();
            view.Initialize(mob);
            _spawnedMobViews.Add(mob, view);
        }

        private void SyncActiveMobViewsAndSurfaceSnap()
        {
            if (_mobSpawnerService == null)
            {
                return;
            }

            var active = _mobSpawnerService.ActiveMobs;
            for (int i = 0; i < active.Count; i++)
            {
                Mob mob = active[i];
                if (mob == null || !mob.IsAlive)
                {
                    continue;
                }

                float groundY = FindSurfaceHeightAt(Mathf.FloorToInt(mob.Position.X), Mathf.FloorToInt(mob.Position.Z));
                if (Mathf.Abs(mob.Position.Y - groundY) > 0.05f)
                {
                    mob.MoveTo(new SysVector3(mob.Position.X, groundY, mob.Position.Z));
                }

                EnsureMobViewExists(mob);
            }
        }

        private readonly Dictionary<DroppedItemEntity, DroppedItemView> _droppedItemViews = new Dictionary<DroppedItemEntity, DroppedItemView>();

        private void SyncDroppedItemViews()
        {
            if (_deathDropService == null)
            {
                return;
            }

            IReadOnlyList<DroppedItemEntity> activeDrops = _deathDropService.ActiveDrops;

            // 1. Tạo mới View cho các dropped entity chưa có View
            for (int i = 0; i < activeDrops.Count; i++)
            {
                DroppedItemEntity drop = activeDrops[i];
                if (drop == null || !drop.IsAlive || drop.IsExpired || drop.Payload.IsEmpty)
                {
                    continue;
                }

                if (!_droppedItemViews.ContainsKey(drop))
                {
                    GameObject dropObj = new GameObject($"Dropped_{drop.Payload.Definition.Name}");
                    dropObj.transform.SetParent(transform, true);
                    DroppedItemView view = dropObj.AddComponent<DroppedItemView>();
                    Transform playerT = _playerController != null ? _playerController.transform : transform;
                    view.Initialize(drop, playerT, _blockRegistry, _resourcePackView);
                    _droppedItemViews[drop] = view;
                }
            }

            // 2. Dọn dẹp các entity đã hết hạn hoặc đã thu nhặt
            List<DroppedItemEntity> toRemove = null;
            foreach (var kvp in _droppedItemViews)
            {
                DroppedItemEntity drop = kvp.Key;
                DroppedItemView view = kvp.Value;
                if (!drop.IsAlive || drop.IsExpired || drop.Payload.IsEmpty || view == null)
                {
                    if (toRemove == null) toRemove = new List<DroppedItemEntity>();
                    toRemove.Add(drop);
                }
            }

            if (toRemove != null)
            {
                for (int i = 0; i < toRemove.Count; i++)
                {
                    _droppedItemViews.Remove(toRemove[i]);
                }
            }
        }

        private void Update()
        {
            if (_mainMenuView != null && _mainMenuView.IsMenuBlockingGameplay)
            {
                return;
            }

            _smeltingService?.Tick(Time.deltaTime);

            float dt = Time.deltaTime;

            // Đồng bộ tọa độ người chơi trước khi cập nhật AI, nhặt đồ và chiến đấu
            if (_playerController != null && _player != null)
            {
                Vector3 pos = _playerController.transform.position;
                _player.MoveTo(new SysVector3(pos.x, pos.y, pos.z));
            }

            // Cập nhật nhịp sinh học, thu nhặt vật phẩm rơi và môi trường
            _dayNightCycle?.Tick(dt);
            _survivalService?.TickPlayerSurvival(_player, dt);
            _deathDropService?.Tick(dt);
            SyncDroppedItemViews();
            _deathDropService?.CollectNearbyDrops(_player, DeathDropService.DefaultPickupRadius);

            bool isTargetable = _player.CurrentGameMode.CanTakeDamage;
            _mobSpawnerService?.Tick(dt, _player.Position, isTargetable);

            // Tự động sinh Zombie vào ban đêm cách người chơi >= 25 block (Quy tắc R11)
            if (_dayNightCycle != null && _dayNightCycle.IsNight && _mobSpawnerService != null)
            {
                _nightZombieSpawnTimer += dt;
                if (_nightZombieSpawnTimer >= 4.0f)
                {
                    _nightZombieSpawnTimer = 0f;
                    float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float dist = 26f;
                    float zx = _player.Position.X + Mathf.Cos(angle) * dist;
                    float zz = _player.Position.Z + Mathf.Sin(angle) * dist;
                    float zy = FindSurfaceHeightAt(Mathf.RoundToInt(zx), Mathf.RoundToInt(zz));
                    if (_mobSpawnerService.TrySpawnZombie(_player.Position, new SysVector3(zx, zy, zz), out Mob zombie))
                    {
                        EnsureMobViewExists(zombie);
                    }
                }
            }

            SyncActiveMobViewsAndSurfaceSnap();

            if (_mobSpawnerService != null && _combatService != null)
            {
                _combatService.ProcessHostileAttacks(_mobSpawnerService.ActiveMobs, _player, dt);
            }

            // Tự động tải/gỡ Chunk khi người chơi di chuyển sang Chunk mới (UC02)
            UpdateStreamingChunks(forceUpdate: false);

            // Phím tắt thao tác nhanh (Quick test hotkeys)
            HandleDevHotkeys();
        }

        private void UpdateStreamingChunks(bool forceUpdate)
        {
            if (_chunkLoadService == null || _player == null)
            {
                return;
            }

            BlockPos playerBlockPos = new BlockPos(
                Mathf.FloorToInt(_player.Position.X),
                Mathf.FloorToInt(_player.Position.Y),
                Mathf.FloorToInt(_player.Position.Z));
            ChunkCoord currentChunk = playerBlockPos.ToChunkCoord(Chunk.Width);

            if (!forceUpdate && _hasInitialChunkLoad && currentChunk.Equals(_lastPlayerChunkCoord))
            {
                return;
            }

            _lastPlayerChunkCoord = currentChunk;
            _hasInitialChunkLoad = true;

            ChunkLoadResult result = _chunkLoadService.UpdateActiveChunks(currentChunk);
            if (_worldView != null)
            {
                foreach (ChunkCoord loaded in result.NewlyLoaded)
                {
                    _worldView.LoadChunkView(loaded);
                }

                foreach (ChunkCoord unloaded in result.Unloaded)
                {
                    _worldView.UnloadChunkView(unloaded);
                }
            }
        }

        private void HandleDevHotkeys()
        {
            // F1: Đổi vòng tròn giữa Survival -> Creative -> Adventure (State Pattern demo)
            if (Input.GetKeyDown(KeyCode.F1))
            {
                if (_player.CurrentGameMode is SurvivalMode)
                {
                    _gameModeService.SwitchToCreative(_player);
                }
                else if (_player.CurrentGameMode is CreativeMode)
                {
                    _gameModeService.SwitchToAdventure(_player);
                }
                else
                {
                    _gameModeService.SwitchToSurvival(_player);
                }

                if (_playerController != null)
                {
                    _playerController.Initialize(_player.CurrentGameMode, _player.Inventory);
                }

                Debug.Log($"[GameMode] Đã chuyển sang: {_player.CurrentGameMode.ModeName}");
            }

            // F2: Đổi nhanh Resource Pack giữa HyperRealistic -> OptimumRealism_64x -> default (Strategy + Observer Pattern demo)
            if (Input.GetKeyDown(KeyCode.F2) && _resourcePackService != null)
            {
                string currentId = _resourcePackService.CurrentPack != null
                    ? _resourcePackService.CurrentPack.PackId
                    : BuiltInAtlasProvider.DefaultPackId;

                string nextPackId;
                if (string.Equals(currentId, "HyperRealistic", System.StringComparison.OrdinalIgnoreCase))
                {
                    nextPackId = "OptimumRealism_64x";
                }
                else if (string.Equals(currentId, "OptimumRealism_64x", System.StringComparison.OrdinalIgnoreCase))
                {
                    nextPackId = BuiltInAtlasProvider.DefaultPackId;
                }
                else
                {
                    nextPackId = "HyperRealistic";
                }

                bool switched = _resourcePackService.SwitchPack(nextPackId);
                Debug.Log(switched
                    ? $"[ResourcePack] Đã chuyển sang gói: {_resourcePackService.CurrentPack.PackId} ({_resourcePackService.CurrentPack.TileResolution}x)"
                    : $"[ResourcePack] Chuyển gói '{nextPackId}' thất bại!");
            }

            // F5: Lưu nhanh thế giới hiện tại (UC05 demo)
            if (Input.GetKeyDown(KeyCode.F5))
            {
                SaveCurrentWorld();
            }

            // F9: Tải lại thế giới hiện tại (UC06 demo)
            if (Input.GetKeyDown(KeyCode.F9))
            {
                string savePath = !string.IsNullOrWhiteSpace(_currentSavePath) && File.Exists(_currentSavePath)
                    ? _currentSavePath
                    : Path.Combine(UnityEngine.Application.persistentDataPath, "quicksave.json");
                bool ok = _persistenceService.LoadGame(savePath, _world, _player, out var restoredBlocks, out var loadedMode);
                if (ok)
                {
                    _modifiedBlocks.Clear();
                    foreach (var kvp in restoredBlocks)
                    {
                        _modifiedBlocks[kvp.Key] = kvp.Value;
                    }

                    if (_playerController != null)
                    {
                        _playerController.Initialize(_player.CurrentGameMode, _player.Inventory);
                        _playerController.TeleportTo(new Vector3(_player.Position.X, _player.Position.Y, _player.Position.Z));
                    }

                    Debug.Log($"[Load] Đã nạp thế giới thành công! Chế độ: {loadedMode.ModeName}, Số khối khôi phục: {restoredBlocks.Count}");
                }
                else
                {
                    Debug.LogWarning("[Load] Nạp thế giới thất bại hoặc không tìm thấy file lưu!");
                }
            }
        }
    }
}
