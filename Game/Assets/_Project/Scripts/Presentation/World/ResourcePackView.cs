using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Minecraft.Application.World;
using Minecraft.Domain.Contracts;
using Minecraft.Domain.ResourcePacks;

namespace Minecraft.Presentation.World
{
    /// <summary>
    /// Thành phần hiển thị và áp dụng Gói Tài nguyên (Resource Pack) lên bề mặt địa hình trong Unity (Presentation Layer).
    /// <para>
    /// <b>Nguyên lý OOP &amp; Kiến trúc áp dụng (dùng khi vấn đáp):</b>
    /// <list type="bullet">
    ///   <item><b>Observer Pattern (Tiêu chí 9, 10, 11):</b> Lắng nghe sự kiện <see cref="ResourcePackService.ResourcePackChanged"/> để tự động đọc dữ liệu ảnh (<c>.png</c>) từ đĩa, ghép thành lưới Texture Atlas 16×16 ô và cập nhật vào <see cref="Material"/> của <see cref="WorldView"/> mà không làm tầng Application phụ thuộc vào <c>UnityEngine</c>.</item>
    ///   <item><b>Xử lý ngoại lệ an toàn (Tiêu chí 19):</b> Bọc <c>try-catch</c> khi đọc mảng byte tệp ảnh và giải mã bằng <see cref="ImageConversion.LoadImage(Texture2D, byte[])"/>, giữ bộ lọc <see cref="FilterMode.Point"/> để bảo toàn độ sắc nét của phong cách đồ họa Pixel Art / Voxel.</item>
    /// </list>
    /// </para>
    /// </summary>
    public sealed class ResourcePackView : MonoBehaviour
    {
        private const int AtlasGridSize = 16;

        [SerializeField] private WorldView _worldView;
        [SerializeField] private Material _targetMaterial;

        private ResourcePackService _resourcePackService;
        private Texture2D _activeAtlasTexture;
        private readonly Dictionary<ItemId, Texture2D> _itemTextures = new Dictionary<ItemId, Texture2D>();

        private static readonly IReadOnlyDictionary<ItemId, string> ItemFileNames = new Dictionary<ItemId, string>
        {
            { ItemId.Stick, "stick.png" },
            { ItemId.WoodenPickaxe, "wooden_pickaxe.png" },
            { ItemId.StonePickaxe, "stone_pickaxe.png" },
            { ItemId.IronPickaxe, "iron_pickaxe.png" },
            { ItemId.DiamondPickaxe, "diamond_pickaxe.png" },
            { ItemId.WoodenSword, "wooden_sword.png" },
            { ItemId.WoodenAxe, "wooden_axe.png" },
            { ItemId.IronIngot, "iron_ingot.png" },
            { ItemId.Apple, "apple.png" },
            { ItemId.RawBeef, "beef.png" },
            { ItemId.CookedBeef, "cooked_beef.png" },
            // --- 42 vật phẩm mở rộng (v1.6.0) ---
            { ItemId.Coal, "coal.png" },
            { ItemId.Charcoal, "charcoal.png" },
            { ItemId.GoldIngot, "gold_ingot.png" },
            { ItemId.Diamond, "diamond.png" },
            { ItemId.Emerald, "emerald.png" },
            { ItemId.Redstone, "redstone.png" },
            { ItemId.GlowstoneDust, "glowstone_dust.png" },
            { ItemId.Flint, "flint.png" },
            { ItemId.Leather, "leather.png" },
            { ItemId.Feather, "feather.png" },
            { ItemId.String, "string.png" },
            { ItemId.Bone, "bone.png" },
            { ItemId.Gunpowder, "gunpowder.png" },
            { ItemId.Bucket, "bucket.png" },
            { ItemId.WaterBucket, "water_bucket.png" },
            { ItemId.LavaBucket, "lava_bucket.png" },
            { ItemId.Arrow, "arrow.png" },
            { ItemId.WoodenShovel, "wooden_shovel.png" },
            { ItemId.StoneSword, "stone_sword.png" },
            { ItemId.StoneAxe, "stone_axe.png" },
            { ItemId.StoneShovel, "stone_shovel.png" },
            { ItemId.IronSword, "iron_sword.png" },
            { ItemId.IronAxe, "iron_axe.png" },
            { ItemId.IronShovel, "iron_shovel.png" },
            { ItemId.GoldenSword, "golden_sword.png" },
            { ItemId.GoldenPickaxe, "golden_pickaxe.png" },
            { ItemId.GoldenAxe, "golden_axe.png" },
            { ItemId.GoldenShovel, "golden_shovel.png" },
            { ItemId.DiamondSword, "diamond_sword.png" },
            { ItemId.DiamondAxe, "diamond_axe.png" },
            { ItemId.DiamondShovel, "diamond_shovel.png" },
            { ItemId.Bow, "bow.png" },
            { ItemId.GoldenApple, "golden_apple.png" },
            { ItemId.Bread, "bread.png" },
            { ItemId.Carrot, "carrot.png" },
            { ItemId.BakedPotato, "baked_potato.png" },
            { ItemId.RawPorkchop, "porkchop.png" },
            { ItemId.CookedPorkchop, "cooked_porkchop.png" },
            { ItemId.RawChicken, "chicken.png" },
            { ItemId.CookedChicken, "cooked_chicken.png" },
            { ItemId.MelonSlice, "melon_slice.png" },
            { ItemId.Cookie, "cookie.png" },
            { ItemId.ZombieSpawnEgg, "zombie_spawn_egg.png" },
            { ItemId.CowSpawnEgg, "cow_spawn_egg.png" }
        };

        /// <summary>Texture2D hiện hành đã nạp từ gói tài nguyên gần nhất.</summary>
        public Texture2D ActiveAtlasTexture => _activeAtlasTexture;

        /// <summary>Lấy texture 2D thật của vật phẩm rời từ thư mục <c>textures/item/</c> của gói hiện hành (nếu có).</summary>
        public Texture2D GetItemTexture(ItemId itemId)
        {
            return _itemTextures.TryGetValue(itemId, out Texture2D tex) ? tex : null;
        }

        /// <summary>Sự kiện phát ra mỗi khi Atlas Texture được dựng lại (ví dụ khi đổi Resource Pack bằng F2).</summary>
        public event Action<Texture2D> AtlasTextureChanged;

        /// <summary>
        /// Tính vùng UV chuẩn hóa (0..1) của một ô tile trong Atlas 16×16 để dùng cho UI, tay cầm và vật phẩm rơi.
        /// </summary>
        public static Rect GetTileUvRect(int tileIndex)
        {
            int clamped = Mathf.Clamp(tileIndex, 0, AtlasGridSize * AtlasGridSize - 1);
            int tileX = clamped % AtlasGridSize;
            int tileY = clamped / AtlasGridSize;
            float inv = 1f / AtlasGridSize;
            return new Rect(tileX * inv, (AtlasGridSize - 1 - tileY) * inv, inv, inv);
        }

        private static Mesh _sharedDoubleSidedQuad;

        /// <summary>
        /// Mesh mặt phẳng 2 chiều (double-sided quad) dùng chung cho các vật phẩm 2D (kiếm, cúp, rìu, táo, thịt, thỏi...)
        /// để tránh lỗi kéo dãn texture ở cạnh bên của Cube khi làm mỏng.
        /// </summary>
        public static Mesh GetSharedDoubleSidedQuadMesh()
        {
            if (_sharedDoubleSidedQuad != null)
            {
                return _sharedDoubleSidedQuad;
            }

            var mesh = new Mesh { name = "SharedDoubleSidedItemQuad" };
            mesh.vertices = new[]
            {
                new Vector3(-0.5f, -0.5f, 0f), new Vector3(0.5f, -0.5f, 0f),
                new Vector3(0.5f, 0.5f, 0f), new Vector3(-0.5f, 0.5f, 0f),
                new Vector3(0.5f, -0.5f, 0f), new Vector3(-0.5f, -0.5f, 0f),
                new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0f)
            };
            mesh.uv = new[]
            {
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f)
            };
            mesh.triangles = new[] { 0, 2, 1, 0, 3, 2, 4, 6, 5, 4, 7, 6 };
            mesh.RecalculateNormals();
            _sharedDoubleSidedQuad = mesh;
            return _sharedDoubleSidedQuad;
        }

        /// <summary>
        /// Khởi tạo và đăng ký lắng nghe dịch vụ đổi gói tài nguyên từ <c>GameBootstrap</c>.
        /// </summary>
        public void Initialize(ResourcePackService resourcePackService, WorldView worldView = null, Material targetMaterial = null)
        {
            if (_resourcePackService != null)
            {
                _resourcePackService.ResourcePackChanged -= OnResourcePackChanged;
            }

            _resourcePackService = resourcePackService ?? throw new ArgumentNullException(nameof(resourcePackService));
            if (worldView != null)
            {
                _worldView = worldView;
            }

            if (targetMaterial != null)
            {
                _targetMaterial = targetMaterial;
            }

            _resourcePackService.ResourcePackChanged += OnResourcePackChanged;

            if (_resourcePackService.CurrentPack != null)
            {
                OnResourcePackChanged(_resourcePackService.CurrentPack);
            }
        }

        private void OnDestroy()
        {
            if (_resourcePackService != null)
            {
                _resourcePackService.ResourcePackChanged -= OnResourcePackChanged;
            }

            if (_activeAtlasTexture != null)
            {
                Destroy(_activeAtlasTexture);
                _activeAtlasTexture = null;
            }

            ClearItemTextures();
        }

        private void OnResourcePackChanged(ResourcePackManifest manifest)
        {
            if (manifest == null)
            {
                return;
            }

            try
            {
                int tileRes = Mathf.Clamp(manifest.TileResolution, 16, 128);
                int atlasWidth = tileRes * AtlasGridSize;
                int atlasHeight = tileRes * AtlasGridSize;

                var atlas = new Texture2D(atlasWidth, atlasHeight, TextureFormat.RGBA32, mipChain: false)
                {
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Clamp,
                    name = $"Atlas_{manifest.PackId}_{tileRes}x"
                };

                // Bước 1: Vẽ sẵn toàn bộ 48 ô (indices 0..47) bằng texture màu sắc đặc trưng của từng loại khối (Procedural Pixel-Art)
                for (int tileIndex = 0; tileIndex < 48; tileIndex++)
                {
                    FillProceduralTile(atlas, tileIndex, tileRes);
                }

                // Bước 2: Nếu gói tài nguyên có file ảnh thật trên đĩa (như OptimumRealism_64x), nạp và đè lên đúng ô tileIndex tương ứng
                string blockDir = ResolveBlockTexturesDirectory(manifest);
                if (!string.IsNullOrEmpty(blockDir) && Directory.Exists(blockDir))
                {
                    TryLoadAndBlitTile(atlas, 1, Path.Combine(blockDir, "bedrock.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 2, Path.Combine(blockDir, "stone.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 3, Path.Combine(blockDir, "dirt.png"), tileRes, Color.white);
                    // Nạp mặt cỏ đỉnh (đã dùng texture cỏ sạch không chữ) với độ sáng tươi tự nhiên
                    string grassTopPath = File.Exists(Path.Combine(blockDir, "moss_block.png"))
                        ? Path.Combine(blockDir, "moss_block.png")
                        : Path.Combine(blockDir, "grass_block_top.png");
                    TryLoadAndBlitTile(atlas, 4, grassTopPath, tileRes, new Color(1.08f, 1.15f, 0.95f, 1f));
                    // Ghép mặt cỏ bên hông từ nền đất (dirt.png) và viền cỏ xanh phía trên để loại bỏ màu hồng xám của overlay thô
                    TryBuildGrassSideTile(atlas, 5, Path.Combine(blockDir, "dirt.png"), grassTopPath, tileRes);
                    TryLoadAndBlitTile(atlas, 6, Path.Combine(blockDir, "oak_log.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 7, Path.Combine(blockDir, "oak_log_top.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 8, Path.Combine(blockDir, "oak_leaves.png"), tileRes, new Color(0.38f, 0.72f, 0.28f, 1f));
                    TryLoadAndBlitTile(atlas, 9, Path.Combine(blockDir, "sand.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 10, Path.Combine(blockDir, "oak_planks.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 11, Path.Combine(blockDir, "crafting_table_top.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 12, Path.Combine(blockDir, "crafting_table_side.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 13, Path.Combine(blockDir, "cobblestone.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 14, Path.Combine(blockDir, "coal_ore.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 15, Path.Combine(blockDir, "iron_ore.png"), tileRes, new Color(1.05f, 0.96f, 0.88f, 1f));
                    TryLoadAndBlitTile(atlas, 16, Path.Combine(blockDir, "gold_ore.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 17, Path.Combine(blockDir, "diamond_ore.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 18, Path.Combine(blockDir, "bricks.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 19, Path.Combine(blockDir, "glass.png"), tileRes, new Color(0.78f, 0.92f, 1.0f, 1f));
                    TryLoadAndBlitTile(atlas, 20, Path.Combine(blockDir, "bookshelf.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 21, Path.Combine(blockDir, "glowstone.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 22, Path.Combine(blockDir, "snow.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 23, Path.Combine(blockDir, "blue_ice.png"), tileRes, new Color(0.24f, 0.60f, 0.96f, 1f));
                    // 20 khối mở rộng (v1.7.0 — tile indices 24..47)
                    TryLoadAndBlitTile(atlas, 24, Path.Combine(blockDir, "obsidian.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 25, Path.Combine(blockDir, "stone_bricks.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 26, Path.Combine(blockDir, "mossy_cobblestone.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 27, Path.Combine(blockDir, "sandstone_top.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 28, Path.Combine(blockDir, "sandstone.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 29, Path.Combine(blockDir, "iron_block.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 30, Path.Combine(blockDir, "gold_block.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 31, Path.Combine(blockDir, "diamond_block.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 32, Path.Combine(blockDir, "emerald_block.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 33, Path.Combine(blockDir, "redstone_block.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 34, Path.Combine(blockDir, "coal_block.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 35, Path.Combine(blockDir, "tnt_top.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 36, Path.Combine(blockDir, "tnt_side.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 37, Path.Combine(blockDir, "pumpkin_top.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 38, Path.Combine(blockDir, "pumpkin_side.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 39, Path.Combine(blockDir, "melon_top.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 40, Path.Combine(blockDir, "melon_side.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 41, Path.Combine(blockDir, "spruce_planks.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 42, Path.Combine(blockDir, "birch_planks.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 43, Path.Combine(blockDir, "nether_bricks.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 44, Path.Combine(blockDir, "quartz_block_side.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 45, Path.Combine(blockDir, "white_wool.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 46, Path.Combine(blockDir, "red_wool.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 47, Path.Combine(blockDir, "blue_wool.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 48, Path.Combine(blockDir, "furnace_top.png"), tileRes, Color.white);
                    TryLoadAndBlitTile(atlas, 49, Path.Combine(blockDir, "furnace_front.png"), tileRes, Color.white);
                }

                atlas.Apply(updateMipmaps: false, makeNoLongerReadable: false);

                if (_activeAtlasTexture != null)
                {
                    Destroy(_activeAtlasTexture);
                }

                _activeAtlasTexture = atlas;
                ApplyTextureToWorldMaterial(_activeAtlasTexture);
                ReloadItemTextures(manifest);
                AtlasTextureChanged?.Invoke(_activeAtlasTexture);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[ResourcePackView] Không thể nạp texture từ gói '{manifest.PackId}': {ex.Message}");
            }
        }

        private void ClearItemTextures()
        {
            foreach (Texture2D tex in _itemTextures.Values)
            {
                if (tex != null)
                {
                    Destroy(tex);
                }
            }

            _itemTextures.Clear();
        }

        private void ReloadItemTextures(ResourcePackManifest manifest)
        {
            ClearItemTextures();

            if (manifest == null || string.IsNullOrWhiteSpace(manifest.PackId))
            {
                return;
            }

            string itemDir = Path.Combine(
                UnityEngine.Application.streamingAssetsPath,
                "ResourcePacks",
                manifest.PackId,
                "assets",
                "minecraft",
                "textures",
                "item");

            if (!Directory.Exists(itemDir))
            {
                return;
            }

            foreach (var kvp in ItemFileNames)
            {
                string filePath = Path.Combine(itemDir, kvp.Value);
                if (!File.Exists(filePath))
                {
                    continue;
                }

                try
                {
                    byte[] rawBytes = File.ReadAllBytes(filePath);
                    Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false)
                    {
                        filterMode = FilterMode.Point,
                        wrapMode = TextureWrapMode.Clamp,
                        name = $"Item_{manifest.PackId}_{kvp.Key}"
                    };

                    if (ImageConversion.LoadImage(tex, rawBytes))
                    {
                        _itemTextures[kvp.Key] = tex;
                    }
                    else
                    {
                        Destroy(tex);
                    }
                }
                catch (Exception)
                {
                    // Bỏ qua nếu 1 file ảnh lỗi để fallback sang InventoryIcons
                }
            }
        }

        private static string ResolveBlockTexturesDirectory(ResourcePackManifest manifest)
        {
            if (manifest.TryGetTexturePath(BlockId.Stone, out string samplePath) &&
                !string.IsNullOrWhiteSpace(samplePath) &&
                File.Exists(samplePath))
            {
                return Path.GetDirectoryName(samplePath);
            }

            string fallbackDir = Path.Combine(
                UnityEngine.Application.streamingAssetsPath,
                "ResourcePacks",
                manifest.PackId,
                "assets",
                "minecraft",
                "textures",
                "block");
            return Directory.Exists(fallbackDir) ? fallbackDir : string.Empty;
        }

        private static void TryLoadAndBlitTile(Texture2D atlas, int tileIndex, string filePath, int tileRes, Color tint)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                return;
            }

            Texture2D temp = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false);
            try
            {
                byte[] rawBytes = File.ReadAllBytes(filePath);
                if (!ImageConversion.LoadImage(temp, rawBytes))
                {
                    return;
                }

                int tileX = tileIndex % AtlasGridSize;
                int tileY = tileIndex / AtlasGridSize;
                int startX = tileX * tileRes;
                int startY = (AtlasGridSize - 1 - tileY) * tileRes;

                Color[] blockPixels = new Color[tileRes * tileRes];
                for (int y = 0; y < tileRes; y++)
                {
                    float v = (y + 0.5f) / tileRes;
                    for (int x = 0; x < tileRes; x++)
                    {
                        float u = (x + 0.5f) / tileRes;
                        Color raw = temp.GetPixelBilinear(u, v);
                        Color c = new Color(
                            Mathf.Clamp01(raw.r * tint.r),
                            Mathf.Clamp01(raw.g * tint.g),
                            Mathf.Clamp01(raw.b * tint.b),
                            1f);

                        // Nếu pixel gốc trong suốt (ví dụ khe lá cây hoặc kính), lấp bằng màu nền phù hợp
                        if (raw.a < 0.35f)
                        {
                            c = tileIndex == 19
                                ? new Color(0.76f, 0.92f, 0.98f, 1f)
                                : new Color(0.16f, 0.34f, 0.12f, 1f);
                        }

                        // Tạo viền khối 1px nhẹ (Ambient Occlusion giả lập ở mép khối) để tách biệt rõ khối 3D
                        if (x == 0 || x == tileRes - 1 || y == 0 || y == tileRes - 1)
                        {
                            c.r *= 0.86f;
                            c.g *= 0.86f;
                            c.b *= 0.86f;
                        }

                        blockPixels[y * tileRes + x] = c;
                    }
                }

                atlas.SetPixels(startX, startY, tileRes, tileRes, blockPixels);
            }
            catch (Exception)
            {
                // Giữ nguyên ô procedural nếu 1 ảnh đơn lẻ bị lỗi
            }
            finally
            {
                Destroy(temp);
            }
        }

        private static void TryBuildGrassSideTile(Texture2D atlas, int tileIndex, string dirtPath, string grassTopPath, int tileRes)
        {
            if (!File.Exists(dirtPath) || !File.Exists(grassTopPath))
            {
                return;
            }

            Texture2D dirtTex = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false);
            Texture2D grassTex = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false);
            try
            {
                if (!ImageConversion.LoadImage(dirtTex, File.ReadAllBytes(dirtPath)) ||
                    !ImageConversion.LoadImage(grassTex, File.ReadAllBytes(grassTopPath)))
                {
                    return;
                }

                int tileX = tileIndex % AtlasGridSize;
                int tileY = tileIndex / AtlasGridSize;
                int startX = tileX * tileRes;
                int startY = (AtlasGridSize - 1 - tileY) * tileRes;

                Color[] blockPixels = new Color[tileRes * tileRes];
                for (int y = 0; y < tileRes; y++)
                {
                    float v = (y + 0.5f) / tileRes;
                    for (int x = 0; x < tileRes; x++)
                    {
                        float u = (x + 0.5f) / tileRes;
                        // Tạo đường viền cỏ rủ xuống tự nhiên ở 1/4 phía trên mặt bên (v >= 0.72)
                        int columnSlot = (x * 16) / tileRes;
                        float grassRimThreshold = 0.74f - ((columnSlot * 7 + 3) % 5) * 0.03f;

                        Color c;
                        if (v >= grassRimThreshold)
                        {
                            Color g = grassTex.GetPixelBilinear(u, v);
                            c = new Color(
                                Mathf.Clamp01(g.r * 1.08f),
                                Mathf.Clamp01(g.g * 1.15f),
                                Mathf.Clamp01(g.b * 0.95f),
                                1f);
                        }
                        else
                        {
                            Color d = dirtTex.GetPixelBilinear(u, v);
                            c = new Color(d.r, d.g, d.b, 1f);
                        }

                        if (x == 0 || x == tileRes - 1 || y == 0 || y == tileRes - 1)
                        {
                            c.r *= 0.86f;
                            c.g *= 0.86f;
                            c.b *= 0.86f;
                        }

                        blockPixels[y * tileRes + x] = c;
                    }
                }

                atlas.SetPixels(startX, startY, tileRes, tileRes, blockPixels);
            }
            catch (Exception)
            {
                // Giữ nguyên ô procedural nếu lỗi
            }
            finally
            {
                Destroy(dirtTex);
                Destroy(grassTex);
            }
        }

        private static void FillProceduralTile(Texture2D atlas, int tileIndex, int tileRes)
        {
            int tileX = tileIndex % AtlasGridSize;
            int tileY = tileIndex / AtlasGridSize;
            int startX = tileX * tileRes;
            int startY = (AtlasGridSize - 1 - tileY) * tileRes;

            Color baseColor = GetProceduralBaseColor(tileIndex);
            Color[] pixels = new Color[tileRes * tileRes];

            for (int y = 0; y < tileRes; y++)
            {
                for (int x = 0; x < tileRes; x++)
                {
                    // Tạo hạt nhiễu pixel-art 16x16 đặc trưng kiểu Minecraft cổ điển
                    int px = (x * 16) / tileRes;
                    int py = (y * 16) / tileRes;
                    uint hash = (uint)(px * 374761393 + py * 668265263 + tileIndex * 1442695041);
                    hash = (hash ^ (hash >> 13)) * 1274126177;
                    float variation = ((hash & 15) / 15f - 0.5f) * 0.14f;

                    Color pixelColor = new Color(
                        Mathf.Clamp01(baseColor.r + variation),
                        Mathf.Clamp01(baseColor.g + variation),
                        Mathf.Clamp01(baseColor.b + variation),
                        1f);

                    // Nếu là mặt bên của khối cỏ (tileIndex == 5), vẽ viền cỏ xanh ở 1/4 phía trên
                    if (tileIndex == 5 && py >= 12)
                    {
                        Color grassTop = new Color(0.36f, 0.72f, 0.24f, 1f);
                        pixelColor = new Color(
                            Mathf.Clamp01(grassTop.r + variation),
                            Mathf.Clamp01(grassTop.g + variation),
                            Mathf.Clamp01(grassTop.b + variation),
                            1f);
                    }

                    pixels[y * tileRes + x] = pixelColor;
                }
            }

            atlas.SetPixels(startX, startY, tileRes, tileRes, pixels);
        }

        /// <summary>
        /// Lấy màu sắc đặc trưng đại diện của một khối theo mã định danh khối (dùng cho hiệu ứng hạt vỡ khối, rơi đồ, UI).
        /// </summary>
        public static Color GetBlockColor(BlockId blockId)
        {
            switch (blockId)
            {
                case BlockId.Bedrock: return new Color(0.22f, 0.22f, 0.24f, 1f);
                case BlockId.Stone: return new Color(0.52f, 0.53f, 0.55f, 1f);
                case BlockId.Dirt: return new Color(0.54f, 0.37f, 0.23f, 1f);
                case BlockId.Grass: return new Color(0.36f, 0.72f, 0.24f, 1f);
                case BlockId.Wood: return new Color(0.42f, 0.30f, 0.18f, 1f);
                case BlockId.Leaves: return new Color(0.24f, 0.56f, 0.20f, 1f);
                case BlockId.Sand: return new Color(0.86f, 0.82f, 0.58f, 1f);
                case BlockId.Planks: return new Color(0.66f, 0.50f, 0.30f, 1f);
                case BlockId.CraftingTable: return new Color(0.58f, 0.38f, 0.22f, 1f);
                case BlockId.Cobblestone: return new Color(0.44f, 0.44f, 0.46f, 1f);
                case BlockId.CoalOre: return new Color(0.28f, 0.28f, 0.30f, 1f);
                case BlockId.IronOre: return new Color(0.64f, 0.56f, 0.50f, 1f);
                case BlockId.GoldOre: return new Color(0.84f, 0.72f, 0.26f, 1f);
                case BlockId.DiamondOre: return new Color(0.28f, 0.82f, 0.88f, 1f);
                case BlockId.Bricks: return new Color(0.68f, 0.32f, 0.24f, 1f);
                case BlockId.Glass: return new Color(0.76f, 0.92f, 0.98f, 0.7f);
                case BlockId.Bookshelf: return new Color(0.54f, 0.38f, 0.22f, 1f);
                case BlockId.Glowstone: return new Color(0.96f, 0.84f, 0.36f, 1f);
                case BlockId.Snow: return new Color(0.95f, 0.97f, 0.99f, 1f);
                case BlockId.Water: return new Color(0.20f, 0.52f, 0.92f, 0.75f);
                case BlockId.Obsidian: return new Color(0.12f, 0.08f, 0.18f, 1f);
                case BlockId.StoneBricks: return new Color(0.48f, 0.48f, 0.50f, 1f);
                case BlockId.MossyCobblestone: return new Color(0.38f, 0.48f, 0.36f, 1f);
                case BlockId.Sandstone: return new Color(0.84f, 0.78f, 0.58f, 1f);
                case BlockId.IronBlock: return new Color(0.86f, 0.86f, 0.88f, 1f);
                case BlockId.GoldBlock: return new Color(0.96f, 0.82f, 0.22f, 1f);
                case BlockId.DiamondBlock: return new Color(0.32f, 0.88f, 0.90f, 1f);
                case BlockId.EmeraldBlock: return new Color(0.18f, 0.80f, 0.36f, 1f);
                case BlockId.RedstoneBlock: return new Color(0.76f, 0.14f, 0.12f, 1f);
                case BlockId.CoalBlock: return new Color(0.14f, 0.14f, 0.16f, 1f);
                case BlockId.Tnt: return new Color(0.82f, 0.24f, 0.18f, 1f);
                case BlockId.Pumpkin: return new Color(0.86f, 0.50f, 0.14f, 1f);
                case BlockId.Melon: return new Color(0.56f, 0.74f, 0.22f, 1f);
                case BlockId.SprucePlanks: return new Color(0.46f, 0.33f, 0.19f, 1f);
                case BlockId.BirchPlanks: return new Color(0.80f, 0.74f, 0.54f, 1f);
                case BlockId.NetherBricks: return new Color(0.28f, 0.14f, 0.16f, 1f);
                case BlockId.QuartzBlock: return new Color(0.92f, 0.90f, 0.86f, 1f);
                case BlockId.WhiteWool: return new Color(0.93f, 0.93f, 0.93f, 1f);
                case BlockId.RedWool: return new Color(0.72f, 0.18f, 0.16f, 1f);
                case BlockId.BlueWool: return new Color(0.20f, 0.32f, 0.68f, 1f);
                default: return new Color(0.50f, 0.50f, 0.50f, 1f);
            }
        }

        private static Color GetProceduralBaseColor(int tileIndex)
        {
            switch (tileIndex)
            {
                case 1: return new Color(0.22f, 0.22f, 0.24f, 1f); // Bedrock
                case 2: return new Color(0.52f, 0.53f, 0.55f, 1f); // Stone
                case 3: return new Color(0.54f, 0.37f, 0.23f, 1f); // Dirt
                case 4: return new Color(0.36f, 0.72f, 0.24f, 1f); // Grass Top
                case 5: return new Color(0.54f, 0.37f, 0.23f, 1f); // Grass Side (base dirt + green rim)
                case 6: return new Color(0.42f, 0.30f, 0.18f, 1f); // Wood Bark
                case 7: return new Color(0.68f, 0.54f, 0.34f, 1f); // Wood Top
                case 8: return new Color(0.24f, 0.56f, 0.20f, 1f); // Leaves
                case 9: return new Color(0.86f, 0.82f, 0.58f, 1f); // Sand
                case 10: return new Color(0.66f, 0.50f, 0.30f, 1f); // Planks
                case 11: return new Color(0.58f, 0.38f, 0.22f, 1f); // Crafting Table Top
                case 12: return new Color(0.52f, 0.34f, 0.20f, 1f); // Crafting Table Side
                case 13: return new Color(0.44f, 0.44f, 0.46f, 1f); // Cobblestone
                case 14: return new Color(0.28f, 0.28f, 0.30f, 1f); // Coal Ore
                case 15: return new Color(0.64f, 0.56f, 0.50f, 1f); // Iron Ore
                case 16: return new Color(0.84f, 0.72f, 0.26f, 1f); // Gold Ore
                case 17: return new Color(0.28f, 0.82f, 0.88f, 1f); // Diamond Ore
                case 18: return new Color(0.68f, 0.32f, 0.24f, 1f); // Bricks
                case 19: return new Color(0.76f, 0.92f, 0.98f, 1f); // Glass
                case 20: return new Color(0.54f, 0.38f, 0.22f, 1f); // Bookshelf
                case 21: return new Color(0.96f, 0.84f, 0.36f, 1f); // Glowstone
                case 22: return new Color(0.95f, 0.97f, 0.99f, 1f); // Snow
                case 23: return new Color(0.20f, 0.52f, 0.92f, 1f); // Water
                case 24: return new Color(0.12f, 0.08f, 0.18f, 1f); // Obsidian
                case 25: return new Color(0.48f, 0.48f, 0.50f, 1f); // Stone Bricks
                case 26: return new Color(0.38f, 0.48f, 0.36f, 1f); // Mossy Cobblestone
                case 27: case 28: return new Color(0.84f, 0.78f, 0.58f, 1f); // Sandstone
                case 29: return new Color(0.86f, 0.86f, 0.88f, 1f); // Iron Block
                case 30: return new Color(0.96f, 0.82f, 0.22f, 1f); // Gold Block
                case 31: return new Color(0.32f, 0.88f, 0.90f, 1f); // Diamond Block
                case 32: return new Color(0.18f, 0.80f, 0.36f, 1f); // Emerald Block
                case 33: return new Color(0.76f, 0.14f, 0.12f, 1f); // Redstone Block
                case 34: return new Color(0.14f, 0.14f, 0.16f, 1f); // Coal Block
                case 35: case 36: return new Color(0.82f, 0.24f, 0.18f, 1f); // TNT
                case 37: case 38: return new Color(0.86f, 0.50f, 0.14f, 1f); // Pumpkin
                case 39: case 40: return new Color(0.56f, 0.74f, 0.22f, 1f); // Melon
                case 41: return new Color(0.46f, 0.33f, 0.19f, 1f); // Spruce Planks
                case 42: return new Color(0.80f, 0.74f, 0.54f, 1f); // Birch Planks
                case 43: return new Color(0.28f, 0.14f, 0.16f, 1f); // Nether Bricks
                case 44: return new Color(0.92f, 0.90f, 0.86f, 1f); // Quartz Block
                case 45: return new Color(0.93f, 0.93f, 0.93f, 1f); // White Wool
                case 46: return new Color(0.72f, 0.18f, 0.16f, 1f); // Red Wool
                case 47: return new Color(0.20f, 0.32f, 0.68f, 1f); // Blue Wool
                default: return new Color(0.50f, 0.50f, 0.50f, 1f);
            }
        }

        private void ApplyTextureToWorldMaterial(Texture2D texture)
        {
            if (_targetMaterial == null && _worldView != null)
            {
                _targetMaterial = _worldView.TerrainMaterial;
            }

            if (_targetMaterial == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                if (shader != null)
                {
                    _targetMaterial = new Material(shader);
                }
            }

            if (_targetMaterial != null)
            {
                _targetMaterial.color = Color.white;
                _targetMaterial.mainTexture = texture;
                if (_targetMaterial.HasProperty("_BaseMap"))
                {
                    _targetMaterial.SetTexture("_BaseMap", texture);
                }

                if (_targetMaterial.HasProperty("_BaseColor"))
                {
                    _targetMaterial.SetColor("_BaseColor", Color.white);
                }

                if (_targetMaterial.HasProperty("_Smoothness"))
                {
                    _targetMaterial.SetFloat("_Smoothness", 0.0f);
                }

                if (_targetMaterial.HasProperty("_Glossiness"))
                {
                    _targetMaterial.SetFloat("_Glossiness", 0.0f);
                }

                if (_worldView != null)
                {
                    _worldView.SetTerrainMaterial(_targetMaterial);
                }
            }
        }
    }
}
