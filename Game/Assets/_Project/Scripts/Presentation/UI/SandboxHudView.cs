using System;
using System.Collections.Generic;
using UnityEngine;
using Minecraft.Application.Survival;
using Minecraft.Domain.Blocks;
using Minecraft.Domain.Contracts;
using Minecraft.Domain.Crafting;
using Minecraft.Domain.Entities;
using Minecraft.Domain.Environment;
using Minecraft.Domain.Items;
using Minecraft.Presentation.Player;
using Minecraft.Presentation.World;

namespace Minecraft.Presentation.UI
{
    // Process menu shortcuts before the movement and world interaction controllers.
    [DefaultExecutionOrder(-100)]
    public sealed class SandboxHudView : MonoBehaviour
    {
        private Domain.Entities.Player _player;
        private RecipeBook _recipeBook;
        private CraftingService _craftingService;
        private BlockRegistry _blockRegistry;
        private ItemRegistry _itemRegistry;
        private DayNightCycle _dayNightCycle;
        private PlayerInteractionController _interactionController;
        private FirstPersonPlayerController _fpsController;
        private ResourcePackView _resourcePackView;
        private SmeltingService _smeltingService;

        private int _currentHealth;
        private int _maxHealth = 20;

        private int _currentHunger;
        private int _maxHunger = 20;

        private enum Page { Closed, Bag, CraftingTable, Furnace, Recipes, Creative }
        private Page _page;
        private readonly CraftingGrid _bagGrid = new CraftingGrid(2);
        private readonly CraftingGrid _tableGrid = new CraftingGrid(3);
        private ItemStack _cursor = ItemStack.Empty;
        private bool _isDragDistributing;
        private int _dragButton = -1;
        private int _dragStartKey = -1;
        private ItemStack _dragBaseCursor = ItemStack.Empty;
        private readonly List<int> _dragSlotKeys = new List<int>();
        private readonly Dictionary<int, ItemStack> _dragOriginalSlots = new Dictionary<int, ItemStack>();
        private int _listPage, _lastHover = -1;
        private string _notice = "";
        private float _scale, _left, _top;
        private GUIStyle _text;
        private readonly InventoryIcons _icons = new InventoryIcons();
        private const int W = 728, WWide = 978, H = 518;
        private int CurrentW => (_page == Page.Bag || _page == Page.CraftingTable || _page == Page.Furnace) ? WWide : W;
        private static readonly Color Ink = new Color32(17, 29, 42, 255);
        private static readonly Color Slate = new Color32(35, 52, 69, 255);
        private static readonly Color Mint = new Color32(110, 230, 185, 255);
        private static readonly Color Gold = new Color32(255, 202, 102, 255);
        private static readonly Color Muted = new Color32(176, 198, 215, 255);
        private bool InCreative => _player.CurrentGameMode is Minecraft.Domain.GameModes.CreativeMode;

        /// <summary>Cho biết túi đồ hoặc bàn chế tạo đang mở.</summary>
        public bool IsAnyPanelOpen => _page != Page.Closed;

        /// <summary>Tạm ẩn HUD và chặn phím nóng túi đồ khi Menu chính hoặc Pause Menu đang hiển thị.</summary>
        public bool SuppressHud
        {
            get => _suppressHud;
            set
            {
                _suppressHud = value;
                if (_suppressHud && _page != Page.Closed)
                {
                    Show(Page.Closed);
                }
            }
        }
        private bool _suppressHud;

        private static readonly ItemId[] PaletteItems =
        {
            // Khối xây dựng & quặng (38 khối)
            ItemId.Grass, ItemId.Dirt, ItemId.Stone, ItemId.Cobblestone,
            ItemId.Wood, ItemId.Planks, ItemId.SprucePlanks, ItemId.BirchPlanks,
            ItemId.Leaves, ItemId.Sand, ItemId.Sandstone, ItemId.StoneBricks,
            ItemId.MossyCobblestone, ItemId.Bricks, ItemId.NetherBricks, ItemId.QuartzBlock,
            ItemId.Glass, ItemId.Bookshelf, ItemId.Glowstone, ItemId.Obsidian,
            ItemId.CoalOre, ItemId.IronOre, ItemId.GoldOre, ItemId.DiamondOre,
            ItemId.CoalBlock, ItemId.IronBlock, ItemId.GoldBlock, ItemId.DiamondBlock,
            ItemId.EmeraldBlock, ItemId.RedstoneBlock, ItemId.Tnt, ItemId.Pumpkin,
            ItemId.Melon, ItemId.WhiteWool, ItemId.RedWool, ItemId.BlueWool,
            ItemId.Snow, ItemId.CraftingTable, ItemId.Furnace,
            // Nguyên liệu & khoáng sản
            ItemId.Stick, ItemId.Coal, ItemId.Charcoal, ItemId.IronIngot,
            ItemId.GoldIngot, ItemId.Diamond, ItemId.Emerald, ItemId.Redstone,
            ItemId.GlowstoneDust, ItemId.Flint, ItemId.Leather, ItemId.Feather,
            ItemId.String, ItemId.Bone, ItemId.Gunpowder, ItemId.Bucket,
            ItemId.WaterBucket, ItemId.LavaBucket, ItemId.Arrow,
            // Vũ khí & công cụ (5 cấp chất liệu + Cung)
            ItemId.WoodenSword, ItemId.WoodenPickaxe, ItemId.WoodenAxe, ItemId.WoodenShovel,
            ItemId.StoneSword, ItemId.StonePickaxe, ItemId.StoneAxe, ItemId.StoneShovel,
            ItemId.IronSword, ItemId.IronPickaxe, ItemId.IronAxe, ItemId.IronShovel,
            ItemId.GoldenSword, ItemId.GoldenPickaxe, ItemId.GoldenAxe, ItemId.GoldenShovel,
            ItemId.DiamondSword, ItemId.DiamondPickaxe, ItemId.DiamondAxe, ItemId.DiamondShovel,
            ItemId.Bow,
            // Trứng sinh quái (Spawn Eggs)
            ItemId.ZombieSpawnEgg, ItemId.CowSpawnEgg,
            // Thức ăn
            ItemId.Apple, ItemId.GoldenApple, ItemId.Bread, ItemId.Carrot,
            ItemId.BakedPotato, ItemId.RawBeef, ItemId.CookedBeef,
            ItemId.RawPorkchop, ItemId.CookedPorkchop,
            ItemId.RawChicken, ItemId.CookedChicken, ItemId.MelonSlice, ItemId.Cookie
        };

        /// <summary>
        /// Khởi tạo phụ thuộc của HUD từ GameBootstrap.
        /// </summary>
        public void Initialize(
            Domain.Entities.Player player,
            RecipeBook recipeBook,
            CraftingService craftingService,
            BlockRegistry blockRegistry = null,
            ItemRegistry itemRegistry = null,
            DayNightCycle dayNightCycle = null,
            PlayerInteractionController interactionController = null,
            FirstPersonPlayerController fpsController = null,
            ResourcePackView resourcePackView = null,
            SmeltingService smeltingService = null)
        {
            if (_player != null)
            {
                _player.Health.HealthChanged -= OnHealthChanged;
                _player.Hunger.HungerChanged -= OnHungerChanged;
            }

            _player = player ?? throw new ArgumentNullException(nameof(player));
            _recipeBook = recipeBook ?? throw new ArgumentNullException(nameof(recipeBook));
            _craftingService = craftingService ?? throw new ArgumentNullException(nameof(craftingService));
            _blockRegistry = blockRegistry;
            _itemRegistry = itemRegistry;
            _dayNightCycle = dayNightCycle;
            _interactionController = interactionController;
            _fpsController = fpsController;
            _resourcePackView = resourcePackView;
            _smeltingService = smeltingService;

            _currentHealth = _player.Health.Current;
            _maxHealth = _player.Health.Max;

            _currentHunger = _player.Hunger.Current;
            _maxHunger = _player.Hunger.Max;

            _player.Health.HealthChanged += OnHealthChanged;
            _player.Hunger.HungerChanged += OnHungerChanged;
        }

        private void OnDestroy()
        {
            _icons.Dispose();
            if (_player != null)
            {
                _player.Health.HealthChanged -= OnHealthChanged;
                _player.Hunger.HungerChanged -= OnHungerChanged;
            }
        }

        private void OnHealthChanged(int current, int max)
        {
            _currentHealth = current;
            _maxHealth = max;
        }

        private void OnHungerChanged(int current, int max)
        {
            _currentHunger = current;
            _maxHunger = max;
        }

        private void ResetDrag()
        {
            _isDragDistributing = false;
            _dragButton = -1;
            _dragStartKey = -1;
            _dragBaseCursor = ItemStack.Empty;
            _dragSlotKeys.Clear();
            _dragOriginalSlots.Clear();
        }

        private void ReturnCursorToInventory()
        {
            if (_player == null || _cursor == null || _cursor.IsEmpty)
            {
                _cursor = ItemStack.Empty;
                return;
            }

            int remainder = _player.Inventory.AddItem(_cursor.Definition, _cursor.Count);
            if (remainder == 0)
            {
                _cursor = ItemStack.Empty;
            }
            else
            {
                _cursor = new ItemStack(_cursor.Definition, remainder, _cursor.Durability);
            }
        }

        private void ClearSelection()
        {
            ResetDrag();
        }

        /// <summary>Mở trực tiếp màn hình Bàn chế tạo 3×3 (khi chuột phải vào khối CraftingTable).</summary>
        public void OpenCrafting() => Show(Page.CraftingTable);

        /// <summary>Mở trực tiếp màn hình Lò nung (khi chuột phải vào khối Furnace).</summary>
        public void OpenFurnace() => Show(Page.Furnace);

        private void ReturnActiveGrids()
        {
            if (_player == null) return;
            ReturnCursorToInventory();
            _bagGrid.ReturnAllToInventory(_player.Inventory);
            _tableGrid.ReturnAllToInventory(_player.Inventory);
        }

        private void Show(Page page)
        {
            bool leavingGridView = page != Page.Bag && page != Page.CraftingTable;
            if (leavingGridView) ReturnCursorToInventory();
            if (_page == Page.Bag && page != Page.Bag) _bagGrid.ReturnAllToInventory(_player?.Inventory);
            if (_page == Page.CraftingTable && page != Page.CraftingTable) _tableGrid.ReturnAllToInventory(_player?.Inventory);
            ResetDrag();
            _notice = "";
            _listPage = 0;
            _page = page;
            if (_fpsController != null) _fpsController.IsUiOpen = page != Page.Closed;
        }

        private void OnDisable()
        {
            ReturnActiveGrids();
            if (_page != Page.Closed) Show(Page.Closed);
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) ResetDrag();
        }

        private void Update()
        {
            if (_player == null || _suppressHud) return;
            if (_page == Page.Creative && !InCreative) Show(Page.Bag);
            if (Input.GetKeyDown(KeyCode.Escape) && _page != Page.Closed)
                Show(Page.Closed);
            else if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Tab))
                Show(_page == Page.Bag ? Page.Closed : Page.Bag);
            else if (Input.GetKeyDown(KeyCode.C))
                Show(_page == Page.Recipes ? Page.Closed : Page.Recipes);
        }

        // All drawing and hit testing use the same coordinate transform, including small Game views.
        private Rect Box(float x, float y, float w, float h)
        {
            return new Rect(_left + x * _scale, _top + y * _scale, w * _scale, h * _scale);
        }

        private static void Fill(Rect r, Color c)
        {
            if (Event.current.type != EventType.Repaint) return;
            Color old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;
        }

        private void Label(Rect r, string value, Color color, int size = 15,
                           TextAnchor align = TextAnchor.MiddleLeft, bool bold = false)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (_text == null)
            {
                _text = new GUIStyle(GUI.skin.label);
                _text.padding = new RectOffset(0, 0, 0, 0);
                _text.clipping = TextClipping.Clip;
                _text.wordWrap = false;
            }
            _text.fontSize = Mathf.Max(7, Mathf.RoundToInt(size * _scale));
            _text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            _text.normal.textColor = color;
            _text.alignment = align;
            GUI.Label(r, value, _text);
        }

        private bool Button(Rect r, string title, bool active = false, bool enabled = true)
        {
            var e = Event.current;
            bool over = r.Contains(e.mousePosition);
            Fill(r, active ? Mint : over && enabled ? new Color32(59, 82, 99, 255) : Slate);
            Label(r, title, !enabled ? Muted : active ? Ink : Color.white, 15, TextAnchor.MiddleCenter, true);
            if (!enabled || !over || e.type != EventType.MouseDown || e.button != 0) return false;
            e.Use();
            return true;
        }

        private void OnGUI()
        {
            if (_player == null || _suppressHud || Screen.width <= 0 || Screen.height <= 0) return;
            if (Event.current.type == EventType.Layout) return;
            if (_page == Page.Closed)
            {
                if (Event.current.type == EventType.Repaint) DrawHud();
                return;
            }

            if (!InCreative && _page == Page.Creative) Show(Page.Bag);
            int winW = CurrentW;
            _scale = Mathf.Min(2.4f, Mathf.Min(Screen.width / (winW + 40f), Screen.height / (H + 40f)));
            _left = (Screen.width - winW * _scale) * .5f;
            _top = (Screen.height - H * _scale) * .5f;
            Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0.02f, 0.05f, 0.1f, .62f));
            Fill(Box(0, 0, winW, H), Ink);
            Fill(Box(0, 0, winW, 4), Mint);
            if (Button(Box(24, 20, 132, 36), "Túi đồ 2×2 [E]", _page == Page.Bag)) Show(Page.Bag);
            int nextTabX = 164;
            if (_page == Page.CraftingTable)
            {
                Button(Box(nextTabX, 20, 118, 36), "Bàn 3×3", true);
                nextTabX += 126;
            }
            else if (_page == Page.Furnace)
            {
                Button(Box(nextTabX, 20, 118, 36), "Lò nung", true);
                nextTabX += 126;
            }
            if (Button(Box(nextTabX, 20, 134, 36), "Sổ công thức [C]", _page == Page.Recipes)) Show(Page.Recipes);
            nextTabX += 142;
            if (InCreative && Button(Box(nextTabX, 20, 118, 36), "Kho sáng tạo", _page == Page.Creative))
                Show(Page.Creative);
            Label(Box(winW - 198, 20, 94, 36), _player.CurrentGameMode.ModeName, Mint, 15, TextAnchor.MiddleRight);
            if (Button(Box(winW - 96, 20, 72, 36), "Đóng"))
            {
                Show(Page.Closed);
                return;
            }
            if (_page == Page.Bag || _page == Page.CraftingTable)
            {
                CraftingGrid activeGrid = _page == Page.Bag ? _bagGrid : _tableGrid;
                int hoveredInv = DrawBag(activeGrid);
                int hoveredCraft = DrawCraftingPanel(activeGrid);
                int hoveredKey = hoveredInv >= 0 ? hoveredInv : hoveredCraft >= 0 ? 100 + hoveredCraft : -1;
                HandleUnifiedSlotInput(hoveredKey, activeGrid);
                DrawCursorStack();
            }
            else if (_page == Page.Furnace)
            {
                int hoveredInv = DrawBag(null);
                DrawFurnacePanel(hoveredInv);
            }
            else DrawCatalog();
        }

        private void DrawHud()
        {
            _scale = Mathf.Clamp(Screen.width / 1200f, 0.75f, 2.2f);
            _left = (Screen.width - W * _scale) / 2;
            _top = Screen.height - 112 * _scale;
            var center = new Vector2(Screen.width / 2f, Screen.height / 2f);
            float chLen = 6f * _scale;
            float chThick = Mathf.Max(2f, 1.5f * _scale);
            Fill(new Rect(center.x - chLen, center.y - chThick * 0.5f, chLen * 2f, chThick), Color.white);
            Fill(new Rect(center.x - chThick * 0.5f, center.y - chLen, chThick, chLen * 2f), Color.white);
            if (_interactionController != null && _interactionController.CurrentHit.IsHit)
                Label(new Rect(center.x - 150 * _scale, center.y + 14 * _scale, 300 * _scale, 22 * _scale),
                    _interactionController.CurrentHit.BlockPosition.ToString(), Color.white, 14, TextAnchor.MiddleCenter);
            if (_interactionController != null && _interactionController.IsMining)
            {
                float progress = _interactionController.MiningProgress;
                Rect barBg = new Rect(center.x - 46 * _scale, center.y + 38 * _scale, 92 * _scale, 8 * _scale);
                Fill(barBg, Ink);
                Fill(new Rect(barBg.x + 1, barBg.y + 1, (barBg.width - 2) * progress, barBg.height - 2),
                    Color.Lerp(Mint, Gold, progress));
            }
            string day = _dayNightCycle == null ? "" : _dayNightCycle.CurrentPhase.ToString();
            var pos = _player.Position;
            Fill(new Rect(10, 10, 380 * _scale, 54 * _scale), Ink);
            Label(new Rect(18, 12, 364 * _scale, 24 * _scale),
                $"{_player.CurrentGameMode.ModeName}   /   {day}   /   ({pos.X:0}, {pos.Y:0}, {pos.Z:0})", Mint);
            Label(new Rect(18, 35 * _scale + 10, 364 * _scale, 22 * _scale),
                "E  Túi đồ     C  Chế tạo     F1  Chế độ     F2  Gói", Muted, 14);
            Fill(Box(25, 0, 678, 28), Ink);
            Label(Box(37, 0, 140, 28), $"Máu   {_currentHealth}/{_maxHealth}", Color.white);
            Label(Box(555, 0, 136, 28), $"Đói   {_currentHunger}/{_maxHunger}", Gold, 15, TextAnchor.MiddleRight);
            Label(Box(178, 0, 372, 28), Describe(_player.Inventory.GetSelectedSlot()), Mint, 14, TextAnchor.MiddleCenter);
            for (int i = 0; i < Inventory.HotbarSlotCount; i++) Slot(i, 25 + i * 76, 34, false);
        }

        private static string Describe(ItemStack s)
        {
            if (s.IsEmpty) return "";
            return s.MaxDurability > 0 ? $"{s.Definition.Name}   ·   Độ bền  {s.Durability}/{s.MaxDurability}"
                                       : $"{s.Definition.Name}   ×{s.Count}";
        }

        private void Slot(int i, int x, int y, bool hover)
        {
            var inv = _player.Inventory;
            var s = inv.GetSlot(i);
            bool inDrag = _isDragDistributing && _dragSlotKeys.Contains(i);
            Color edge = inDrag ? Gold : i == inv.SelectedHotbarIndex ? Mint :
                hover ? Color.white : new Color32(54, 74, 92, 255);
            Fill(Box(x, y, 70, 66), edge);
            Fill(Box(x + 2, y + 2, 66, 62), s.IsEmpty ? new Color32(25, 40, 55, 255) : Slate);
            if (i < 9) Label(Box(x + 6, y + 3, 17, 16), (i + 1).ToString(), Muted, 13);
            if (s.IsEmpty) return;
            if (Event.current.type == EventType.Repaint)
                DrawItemIcon(Box(x + 15, y + 8, 40, 40), s.Definition);
            if (s.Definition.MaxStackSize > 1)
                Label(Box(x + 5, y + 43, 58, 19), s.Count.ToString(), Color.white, 16, TextAnchor.MiddleRight, true);
            if (s.MaxDurability <= 0) return;
            float f = Mathf.Clamp01((float)s.Durability / s.MaxDurability);
            Fill(Box(x + 8, y + 54, 54, 5), Ink);
            Fill(Box(x + 8, y + 54, 54 * f, 5), f > .6f ? Mint : f > .25f ? Gold : Color.red);
        }

        private int DrawBag(CraftingGrid activeGrid)
        {
            var inv = _player.Inventory;
            int hovered = -1, occupied = 0;
            var e = Event.current;
            for (int i = 0; i < Inventory.SlotCount; i++)
            {
                int x = 25 + i % 9 * 76;
                int y = i < 9 ? 354 : 100 + (i / 9 - 1) * 72;
                bool over = Box(x, y, 70, 66).Contains(e.mousePosition);
                if (over) hovered = i;
                if (!inv.GetSlot(i).IsEmpty) occupied++;
                Slot(i, x, y, over);
            }
            Label(Box(25, 67, 310, 26), "NGĂN CHÍNH", Muted, 14, TextAnchor.MiddleLeft, true);
            Label(Box(385, 67, 318, 26), $"{occupied} / 36 ô đã dùng", Muted, 14, TextAnchor.MiddleRight);
            Label(Box(25, 322, 300, 25), "THANH NHANH   •   1 – 9", Mint, 14, TextAnchor.MiddleLeft, true);
            Label(Box(355, 322, 348, 25), "Giữ chuột trái kéo để chia đều", Muted, 14, TextAnchor.MiddleRight);
            Fill(Box(25, 434, 678, 1), Slate);
            ItemStack inspect = !_cursor.IsEmpty ? _cursor : hovered >= 0 ? inv.GetSlot(hovered) : ItemStack.Empty;
            string detail = !inspect.IsEmpty ? Describe(inspect) : "Bấm vào đồ để nhấc lên tay";
            Label(Box(25, 441, 678, 29), _notice.Length > 0 ? _notice : detail, Gold, 17, TextAnchor.MiddleLeft, true);
            Label(Box(25, 474, 678, 28), "Click trái: nhấc / thả   •   Giữ kéo trái: chia đều   •   Click/kéo phải: thả 1   •   Shift+click: chuyển nhanh", Muted, 13);
            return hovered;
        }

        private void DrawGridSlot(ItemStack s, int x, int y, bool hover, bool highlightOutput = false, bool inDrag = false)
        {
            Color edge = highlightOutput ? Mint : inDrag ? Gold : hover ? Color.white : new Color32(54, 74, 92, 255);
            Fill(Box(x, y, 70, 66), edge);
            Fill(Box(x + 2, y + 2, 66, 62), s.IsEmpty ? new Color32(25, 40, 55, 255) : Slate);
            if (s.IsEmpty) return;
            if (Event.current.type == EventType.Repaint)
                DrawItemIcon(Box(x + 15, y + 8, 40, 40), s.Definition);
            if (s.Definition.MaxStackSize > 1)
                Label(Box(x + 5, y + 43, 58, 19), s.Count.ToString(), Color.white, 16, TextAnchor.MiddleRight, true);
        }

        private void DrawItemIcon(Rect rect, Item item)
        {
            if (_resourcePackView != null)
            {
                if (item is BlockItem blockItem &&
                    _resourcePackView.ActiveAtlasTexture != null &&
                    _blockRegistry != null &&
                    _blockRegistry.TryGet(blockItem.PlaceBlockId, out Minecraft.Domain.Blocks.BlockType blockType))
                {
                    Rect uv = ResourcePackView.GetTileUvRect(blockType.SideTextureIndex);
                    GUI.DrawTextureWithTexCoords(rect, _resourcePackView.ActiveAtlasTexture, uv);
                    return;
                }

                Texture2D itemTex = _resourcePackView.GetItemTexture(item.Id);
                if (itemTex != null)
                {
                    GUI.DrawTexture(rect, itemTex, ScaleMode.ScaleToFit, alphaBlend: true);
                    return;
                }
            }

            GUI.DrawTexture(rect, _icons.For(item));
        }

        private void DrawCursorStack()
        {
            if (_cursor == null || _cursor.IsEmpty || Event.current.type != EventType.Repaint) return;
            Vector2 m = Event.current.mousePosition;
            float size = 40 * _scale;
            Rect r = new Rect(m.x - size * 0.5f, m.y - size * 0.5f, size, size);
            DrawItemIcon(r, _cursor.Definition);
            if (_cursor.Definition.MaxStackSize > 1 && _cursor.Count > 1)
            {
                if (_text == null)
                {
                    _text = new GUIStyle(GUI.skin.label);
                    _text.padding = new RectOffset(0, 0, 0, 0);
                }
                _text.fontSize = Mathf.Max(9, Mathf.RoundToInt(15 * _scale));
                _text.fontStyle = FontStyle.Bold;
                _text.normal.textColor = Color.white;
                _text.alignment = TextAnchor.LowerRight;
                GUI.Label(new Rect(r.x, r.y, size + 4 * _scale, size + 2 * _scale), _cursor.Count.ToString(), _text);
            }
        }

        private int DrawCraftingPanel(CraftingGrid grid)
        {
            var e = Event.current;
            var inv = _player.Inventory;
            Fill(Box(712, 68, 2, 428), Slate);

            bool is3x3 = grid.Size == 3;
            Label(Box(726, 67, 224, 26), is3x3 ? "BÀN CHẾ TẠO 3×3" : "CHẾ TẠO 2×2 (TÚI ĐỒ)",
                Mint, 14, TextAnchor.MiddleCenter, true);

            int startX = is3x3 ? 726 : 762;
            int startY = is3x3 ? 100 : 104;
            int hoveredCell = -1;

            for (int r = 0; r < grid.Size; r++)
            {
                for (int c = 0; c < grid.Size; c++)
                {
                    int idx = r * grid.Size + c;
                    int x = startX + c * 76;
                    int y = startY + r * 72;
                    Rect rect = Box(x, y, 70, 66);
                    bool over = rect.Contains(e.mousePosition);
                    if (over) hoveredCell = idx;
                    bool inDrag = _isDragDistributing && _dragSlotKeys.Contains(100 + idx);
                    DrawGridSlot(grid.GetCell(idx), x, y, over, false, inDrag);
                }
            }

            // Ô kết quả thành phẩm
            ShapedRecipe match = _craftingService.FindShapedMatch(grid, _recipeBook);
            ItemStack preview = ItemStack.Empty;
            if (match != null && _itemRegistry != null && _itemRegistry.TryGet(match.OutputItemId, out Item outItem))
            {
                preview = new ItemStack(outItem, match.OutputCount);
            }

            int outX = is3x3 ? 768 : 800;
            int outY = is3x3 ? 326 : 278;
            if (is3x3)
                Label(Box(728, 342, 34, 34), "→", Gold, 22, TextAnchor.MiddleCenter, true);
            else
                Label(Box(762, 248, 146, 24), "↓", Gold, 22, TextAnchor.MiddleCenter, true);

            Rect outRect = Box(outX, outY, 70, 66);
            bool overOut = outRect.Contains(e.mousePosition);
            DrawGridSlot(preview, outX, outY, overOut, !preview.IsEmpty);
            if (!preview.IsEmpty && overOut && e.type == EventType.MouseDown && e.button == 0)
            {
                if (_craftingService.TryCraftShaped(grid, _recipeBook, inv, out Item crafted))
                    _notice = $"Đã chế tạo: {crafted.Name} ×{match.OutputCount}";
                else
                    _notice = "Túi đồ đầy, không thể chế tạo!";
                e.Use();
            }

            // Nút hoàn trả toàn bộ đồ trên lưới về túi
            Rect retRect = is3x3 ? Box(850, 342, 98, 34) : Box(754, 358, 162, 34);
            if (Button(retRect, is3x3 ? "Trả đồ" : "Trả đồ về túi"))
            {
                ReturnCursorToInventory();
                grid.ReturnAllToInventory(inv);
                _notice = "Đã trả nguyên liệu về túi.";
            }

            string hint = !preview.IsEmpty
                ? $"Bấm ô xanh để nhận {preview.Definition.Name}"
                : "Nhấc đồ → bấm hoặc kéo chia đều";
            Label(Box(726, 404, 224, 24), hint, Muted, 13, TextAnchor.MiddleCenter);
            return hoveredCell;
        }

        private static ItemStack CloneStack(ItemStack s)
        {
            if (s == null || s.IsEmpty) return ItemStack.Empty;
            return new ItemStack(s.Definition, s.Count, s.Durability);
        }

        private ItemStack GetSlotByKey(int key, CraftingGrid grid)
        {
            return key < 100 ? _player.Inventory.GetSlot(key) : grid.GetCell(key - 100);
        }

        private void SetSlotByKey(int key, ItemStack value, CraftingGrid grid)
        {
            if (key < 100) _player.Inventory.SetSlot(key, value ?? ItemStack.Empty);
            else grid.SetCell(key - 100, value ?? ItemStack.Empty);
        }

        private bool CanAcceptItem(int key, Item item, CraftingGrid grid)
        {
            ItemStack cur = GetSlotByKey(key, grid);
            if (cur.IsEmpty) return true;
            return cur.Definition.Id == item.Id && item.MaxStackSize > 1 && cur.Count < item.MaxStackSize;
        }

        private void SingleClickPlace(int key, bool one, CraftingGrid grid)
        {
            if (_cursor == null || _cursor.IsEmpty || key < 0) return;
            ItemStack target = GetSlotByKey(key, grid);

            if (one)
            {
                if (target.IsEmpty)
                {
                    SetSlotByKey(key, new ItemStack(_cursor.Definition, 1, _cursor.Durability), grid);
                    _cursor.Remove(1);
                    if (_cursor.Count == 0) _cursor = ItemStack.Empty;
                }
                else if (target.Definition.Id == _cursor.Definition.Id && target.Definition.MaxStackSize > 1 && target.Count < target.Definition.MaxStackSize)
                {
                    target.Add(1);
                    SetSlotByKey(key, target, grid);
                    _cursor.Remove(1);
                    if (_cursor.Count == 0) _cursor = ItemStack.Empty;
                }
                return;
            }

            if (target.IsEmpty)
            {
                SetSlotByKey(key, CloneStack(_cursor), grid);
                _cursor = ItemStack.Empty;
            }
            else if (target.Definition.Id == _cursor.Definition.Id && target.Definition.MaxStackSize > 1)
            {
                int space = target.Definition.MaxStackSize - target.Count;
                if (space <= 0) return;
                int move = Math.Min(space, _cursor.Count);
                target.Add(move);
                SetSlotByKey(key, target, grid);
                _cursor.Remove(move);
                if (_cursor.Count == 0) _cursor = ItemStack.Empty;
            }
            else
            {
                // Hoán đổi đồ đang cầm với đồ trong ô
                ItemStack oldTarget = CloneStack(target);
                SetSlotByKey(key, CloneStack(_cursor), grid);
                _cursor = oldTarget;
            }
        }

        private void ApplyEvenSplit(CraftingGrid grid)
        {
            if (_dragSlotKeys.Count == 0 || _dragBaseCursor.IsEmpty) return;
            int total = _dragBaseCursor.Count;
            int perSlot = total / _dragSlotKeys.Count;
            if (perSlot <= 0) return;

            int used = 0;
            for (int i = 0; i < _dragSlotKeys.Count; i++)
            {
                int key = _dragSlotKeys[i];
                ItemStack orig = _dragOriginalSlots[key];
                int origCount = orig.IsEmpty ? 0 : orig.Count;
                int maxStack = _dragBaseCursor.Definition.MaxStackSize;
                int space = maxStack - origCount;
                int add = Math.Min(space, perSlot);
                if (add > 0)
                {
                    int newCount = origCount + add;
                    int dur = orig.IsEmpty ? _dragBaseCursor.Durability : orig.Durability;
                    SetSlotByKey(key, new ItemStack(_dragBaseCursor.Definition, newCount, dur), grid);
                    used += add;
                }
            }

            int rem = total - used;
            _cursor = rem <= 0
                ? ItemStack.Empty
                : new ItemStack(_dragBaseCursor.Definition, rem, _dragBaseCursor.Durability);
        }

        private void TryIncludeDragSlot(int key, CraftingGrid grid)
        {
            if (key < 0 || _dragSlotKeys.Contains(key)) return;
            if (_dragButton == 0)
            {
                // Kiểm tra ô hợp lệ và còn đủ số lượng để chia >= 1 món/ô
                ItemStack cur = GetSlotByKey(key, grid);
                bool compat = cur.IsEmpty || (cur.Definition.Id == _dragBaseCursor.Definition.Id && _dragBaseCursor.Definition.MaxStackSize > 1 && cur.Count < _dragBaseCursor.Definition.MaxStackSize);
                if (!compat) return;
                if (_dragSlotKeys.Count + 1 > _dragBaseCursor.Count) return;

                _dragOriginalSlots[key] = CloneStack(cur);
                _dragSlotKeys.Add(key);
                ApplyEvenSplit(grid);
            }
            else if (_dragButton == 1 && !_cursor.IsEmpty)
            {
                if (!CanAcceptItem(key, _cursor.Definition, grid)) return;
                _dragSlotKeys.Add(key);
                SingleClickPlace(key, true, grid);
            }
        }

        private void HandleUnifiedSlotInput(int overKey, CraftingGrid grid)
        {
            var e = Event.current;
            if (overKey != _lastHover) { _notice = ""; _lastHover = overKey; }

            if (e.type == EventType.MouseDown && (e.button == 0 || e.button == 1))
            {
                _notice = "";
                if (overKey < 0) return;

                // Shift + Click: chuyển nhanh khi tay không
                if (e.shift && e.button == 0 && _cursor.IsEmpty)
                {
                    if (overKey < 100)
                    {
                        if (!_player.Inventory.TryQuickMove(overKey)) _notice = "Không có ô phù hợp ở ngăn kia.";
                    }
                    else
                    {
                        if (!grid.TryReturnCellToInventory(overKey - 100, _player.Inventory)) _notice = "Túi đồ đầy.";
                    }
                    e.Use();
                    return;
                }

                // Tay không -> nhấc đồ lên con trỏ
                if (_cursor.IsEmpty)
                {
                    ItemStack target = GetSlotByKey(overKey, grid);
                    if (target.IsEmpty) return;

                    if (e.button == 0)
                    {
                        _cursor = CloneStack(target);
                        SetSlotByKey(overKey, ItemStack.Empty, grid);
                    }
                    else
                    {
                        int take = (target.Count + 1) / 2;
                        _cursor = new ItemStack(target.Definition, take, target.Durability);
                        target.Remove(take);
                        SetSlotByKey(overKey, target.Count == 0 ? ItemStack.Empty : target, grid);
                    }
                    e.Use();
                    return;
                }

                // Đang cầm đồ -> bắt đầu theo dõi click đơn hoặc giữ kéo chia đều
                _isDragDistributing = true;
                _dragButton = e.button;
                _dragStartKey = overKey;
                _dragBaseCursor = CloneStack(_cursor);
                _dragSlotKeys.Clear();
                _dragOriginalSlots.Clear();

                if (e.button == 1)
                {
                    // Kéo phải: thả ngay 1 món vào ô đầu tiên
                    TryIncludeDragSlot(overKey, grid);
                }

                e.Use();
            }
            else if (e.type == EventType.MouseDrag && _isDragDistributing)
            {
                if (overKey >= 0)
                {
                    if (_dragButton == 0)
                    {
                        // Chỉ kích hoạt chia đều khi kéo sang ít nhất 2 ô
                        if (_dragSlotKeys.Count == 0 && overKey != _dragStartKey && _dragStartKey >= 0)
                        {
                            TryIncludeDragSlot(_dragStartKey, grid);
                        }
                        if (_dragSlotKeys.Count > 0)
                        {
                            TryIncludeDragSlot(overKey, grid);
                        }
                    }
                    else if (_dragButton == 1)
                    {
                        TryIncludeDragSlot(overKey, grid);
                    }
                }
                e.Use();
            }
            else if (e.type == EventType.MouseUp && _isDragDistributing && e.button == _dragButton)
            {
                // Case 1: Nhấn 1 lần không kéo qua ô thứ 2 -> đặt / gộp / hoán đổi
                if (_dragButton == 0 && _dragSlotKeys.Count == 0 && _dragStartKey >= 0)
                {
                    SingleClickPlace(_dragStartKey, false, grid);
                }
                ResetDrag();
                e.Use();
            }
        }

        private void DrawCatalog()
        {
            bool creative = _page == Page.Creative && InCreative;
            int total = creative ? PaletteItems.Length : _recipeBook.Recipes.Count;
            int pages = Mathf.Max(1, (total + 7) / 8);
            var e = Event.current;
            if (e.type == EventType.ScrollWheel)
            {
                _listPage += e.delta.y > 0 ? 1 : -1;
                e.Use();
            }
            if (Button(Box(25, 449, 94, 41), "Trước")) _listPage--;
            if (Button(Box(609, 449, 94, 41), "Sau")) _listPage++;
            _listPage = Mathf.Clamp(_listPage, 0, pages - 1);
            Label(Box(122, 449, 484, 41), $"Trang {_listPage+1}/{pages}    {_notice}", Muted, 14, TextAnchor.MiddleCenter);
            for (int row = 0; row < 8; row++)
            {
                int i = _listPage * 8 + row;
                if (i >= total) break;
                Rect r = Box(25, 78 + 45 * row, 678, 39);
                if (creative)
                {
                    if (_itemRegistry == null || !_itemRegistry.TryGet(PaletteItems[i], out Item item)) continue;
                    int count = item.MaxStackSize > 1 ? 16 : 1;
                    if (Button(r, $"+  {item.Name}   ×{count}") && InCreative)
                    {
                        int left = _player.Inventory.AddItem(item, count);
                        _notice = left > 0 ? $"Túi đầy, đã thêm {count-left}/{count}." : "Đã thêm vào túi.";
                    }
                }
                else
                {
                    Recipe recipe = _recipeBook.Recipes[i];
                    string ingredients = "";
                    foreach (var entry in recipe.Ingredients)
                    {
                        if (ingredients.Length > 0) ingredients += "  +  ";
                        ingredients += $"{entry.RequiredCount} {entry.ItemId}";
                    }
                    // Sổ công thức chỉ tra cứu; chế tạo phải xếp vào lưới 2×2 (Túi đồ) hoặc Bàn chế tạo 3×3 đặt trong thế giới
                    Button(r, $"{ingredients}    →    {recipe.OutputCount} {recipe.OutputItemId}", false, false);
                }
            }
        }

        private void DrawFurnacePanel(int hoveredInv)
        {
            Fill(Box(722, 68, 1, 426), Slate);
            Label(Box(740, 67, 220, 26), "LÒ NUNG (FURNACE)", Gold, 15, TextAnchor.MiddleLeft, true);

            if (_smeltingService == null)
            {
                Label(Box(740, 120, 220, 40), "Chưa khởi tạo SmeltingService.", Muted, 14);
                return;
            }

            var e = Event.current;
            var inv = _player.Inventory;

            // Click ô trong túi đồ để nạp nhanh vào Nguyên liệu nung hoặc Nhiên liệu
            if (hoveredInv >= 0 && e.type == EventType.MouseDown && e.button == 0)
            {
                ItemStack slot = inv.GetSlot(hoveredInv);
                if (!slot.IsEmpty && slot.Definition != null)
                {
                    if (_smeltingService.CanSmeltItem(slot.Definition.Id))
                    {
                        ItemStack cur = _smeltingService.InputSlot;
                        if (cur.IsEmpty)
                        {
                            _smeltingService.SetInputSlot(slot);
                            inv.SetSlot(hoveredInv, ItemStack.Empty);
                            _notice = $"Đã cho {slot.Definition.Name} vào lò nung.";
                        }
                        else if (cur.Definition.Id == slot.Definition.Id)
                        {
                            int add = Mathf.Min(slot.Count, cur.Definition.MaxStackSize - cur.Count);
                            if (add > 0)
                            {
                                _smeltingService.SetInputSlot(new ItemStack(cur.Definition, cur.Count + add));
                                int rem = slot.Count - add;
                                inv.SetSlot(hoveredInv, rem > 0 ? new ItemStack(slot.Definition, rem) : ItemStack.Empty);
                            }
                        }
                        e.Use();
                    }
                    else if (_smeltingService.IsFuel(slot.Definition.Id))
                    {
                        ItemStack cur = _smeltingService.FuelSlot;
                        if (cur.IsEmpty)
                        {
                            _smeltingService.SetFuelSlot(slot);
                            inv.SetSlot(hoveredInv, ItemStack.Empty);
                            _notice = $"Đã nạp nhiên liệu {slot.Definition.Name}.";
                        }
                        else if (cur.Definition.Id == slot.Definition.Id)
                        {
                            int add = Mathf.Min(slot.Count, cur.Definition.MaxStackSize - cur.Count);
                            if (add > 0)
                            {
                                _smeltingService.SetFuelSlot(new ItemStack(cur.Definition, cur.Count + add));
                                int rem = slot.Count - add;
                                inv.SetSlot(hoveredInv, rem > 0 ? new ItemStack(slot.Definition, rem) : ItemStack.Empty);
                            }
                        }
                        e.Use();
                    }
                    else
                    {
                        _notice = $"{slot.Definition.Name} không thể nung hoặc làm nhiên liệu.";
                        e.Use();
                    }
                }
            }

            // Ô Nguyên liệu (Input)
            Label(Box(740, 102, 100, 20), "NGUYÊN LIỆU", Muted, 12);
            bool overInput = Box(744, 126, 70, 66).Contains(e.mousePosition);
            DrawGridSlot(_smeltingService.InputSlot, 744, 126, overInput);
            if (overInput && e.type == EventType.MouseDown && e.button == 0 && !_smeltingService.InputSlot.IsEmpty)
            {
                ItemStack s = _smeltingService.InputSlot;
                int rem = inv.AddItem(s.Definition, s.Count);
                _smeltingService.SetInputSlot(rem > 0 ? new ItemStack(s.Definition, rem) : ItemStack.Empty);
                e.Use();
            }

            // Thanh lửa (Burn)
            Label(Box(740, 202, 100, 18), _smeltingService.IsBurning ? "ĐANG CHÁY" : "NHIÊN LIỆU", _smeltingService.IsBurning ? Gold : Muted, 12);
            Fill(Box(744, 224, 70, 8), Slate);
            Fill(Box(744, 224, 70 * _smeltingService.BurnNormalized, 8), Gold);

            // Ô Nhiên liệu (Fuel)
            bool overFuel = Box(744, 240, 70, 66).Contains(e.mousePosition);
            DrawGridSlot(_smeltingService.FuelSlot, 744, 240, overFuel);
            if (overFuel && e.type == EventType.MouseDown && e.button == 0 && !_smeltingService.FuelSlot.IsEmpty)
            {
                ItemStack s = _smeltingService.FuelSlot;
                int rem = inv.AddItem(s.Definition, s.Count);
                _smeltingService.SetFuelSlot(rem > 0 ? new ItemStack(s.Definition, rem) : ItemStack.Empty);
                e.Use();
            }

            // Thanh tiến độ nung -> Thành phẩm
            Fill(Box(824, 154, 46, 10), Slate);
            Fill(Box(824, 154, 46 * _smeltingService.CookNormalized, 10), Mint);
            Label(Box(824, 134, 46, 20), "→", Mint, 18, TextAnchor.MiddleCenter, true);

            // Ô Thành phẩm (Output)
            Label(Box(876, 102, 90, 20), "THÀNH PHẨM", Mint, 12);
            bool overOut = Box(880, 126, 70, 66).Contains(e.mousePosition);
            DrawGridSlot(_smeltingService.OutputSlot, 880, 126, overOut, !_smeltingService.OutputSlot.IsEmpty);
            if (overOut && e.type == EventType.MouseDown && e.button == 0 && !_smeltingService.OutputSlot.IsEmpty)
            {
                ItemStack taken = _smeltingService.TakeOutput();
                int rem = inv.AddItem(taken.Definition, taken.Count);
                if (rem > 0)
                {
                    // Nếu túi đầy, báo nhẹ (thực tế hiếm gặp)
                    _notice = $"Túi đầy, chỉ nhận được {taken.Count - rem}/{taken.Count}.";
                }
                else
                {
                    _notice = $"Đã nhận {taken.Definition.Name} ×{taken.Count}.";
                }
                e.Use();
            }

            Label(Box(740, 322, 224, 100),
                "Bấm đồ trong túi để nạp:\n• Nung: Quặng sắt/vàng,\n  Cát, Đá cuội, Gỗ, Thịt sống\n• Nhiên liệu: Than, Gỗ, Ván, Que",
                Muted, 12, TextAnchor.UpperLeft);
        }
    }
}
