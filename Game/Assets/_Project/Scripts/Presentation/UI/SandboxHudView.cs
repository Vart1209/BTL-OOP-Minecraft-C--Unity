using System;
using UnityEngine;
using Minecraft.Application.Survival;
using Minecraft.Domain.Blocks;
using Minecraft.Domain.Contracts;
using Minecraft.Domain.Crafting;
using Minecraft.Domain.Entities;
using Minecraft.Domain.Environment;
using Minecraft.Domain.Items;
using Minecraft.Presentation.Player;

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

        private int _currentHealth;
        private int _maxHealth = 20;

        private int _currentHunger;
        private int _maxHunger = 20;

        private enum Page { Closed, Bag, CraftingTable, Recipes, Creative }
        private Page _page;
        private readonly CraftingGrid _bagGrid = new CraftingGrid(2);
        private readonly CraftingGrid _tableGrid = new CraftingGrid(3);
        private int _selected = -1, _pressed = -1;
        private ItemStack _selectedStack;
        private bool _dragging;
        private int _listPage, _lastHover = -1;
        private string _notice = "";
        private float _scale, _left, _top;
        private GUIStyle _text;
        private readonly InventoryIcons _icons = new InventoryIcons();
        private const int W = 728, WWide = 978, H = 518;
        private int CurrentW => (_page == Page.Bag || _page == Page.CraftingTable) ? WWide : W;
        private static readonly Color Ink = new Color32(17, 29, 42, 255);
        private static readonly Color Slate = new Color32(35, 52, 69, 255);
        private static readonly Color Mint = new Color32(110, 230, 185, 255);
        private static readonly Color Gold = new Color32(255, 202, 102, 255);
        private static readonly Color Muted = new Color32(176, 198, 215, 255);
        private bool InCreative => _player.CurrentGameMode is Minecraft.Domain.GameModes.CreativeMode;

        private static readonly ItemId[] PaletteItems =
        {
            ItemId.Grass, ItemId.Dirt, ItemId.Stone, ItemId.Cobblestone,
            ItemId.Wood, ItemId.Planks, ItemId.Leaves, ItemId.Sand,
            ItemId.Bricks, ItemId.Glass, ItemId.Bookshelf, ItemId.Glowstone,
            ItemId.CoalOre, ItemId.IronOre, ItemId.GoldOre, ItemId.DiamondOre,
            ItemId.Snow, ItemId.CraftingTable, ItemId.IronIngot, ItemId.IronPickaxe,
            ItemId.DiamondPickaxe, ItemId.Apple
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
            FirstPersonPlayerController fpsController = null)
        {
            _player = player ?? throw new ArgumentNullException(nameof(player));
            _recipeBook = recipeBook ?? throw new ArgumentNullException(nameof(recipeBook));
            _craftingService = craftingService ?? throw new ArgumentNullException(nameof(craftingService));
            _blockRegistry = blockRegistry;
            _itemRegistry = itemRegistry;
            _dayNightCycle = dayNightCycle;
            _interactionController = interactionController;
            _fpsController = fpsController;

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

        private void ClearSelection()
        {
            _selected = _pressed = -1;
            _selectedStack = null;
            _dragging = false;
        }

        /// <summary>Mở trực tiếp màn hình Bàn chế tạo 3×3 (khi chuột phải vào khối CraftingTable).</summary>
        public void OpenCrafting() => Show(Page.CraftingTable);

        private void ReturnActiveGrids()
        {
            if (_player == null) return;
            _bagGrid.ReturnAllToInventory(_player.Inventory);
            _tableGrid.ReturnAllToInventory(_player.Inventory);
        }

        private void Show(Page page)
        {
            if (_page == Page.Bag && page != Page.Bag) _bagGrid.ReturnAllToInventory(_player?.Inventory);
            if (_page == Page.CraftingTable && page != Page.CraftingTable) _tableGrid.ReturnAllToInventory(_player?.Inventory);
            ClearSelection();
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
            if (!focused) ClearSelection();
        }

        private void Update()
        {
            if (_player == null) return;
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
            if (_player == null || Screen.width <= 0 || Screen.height <= 0) return;
            if (Event.current.type == EventType.Layout) return;
            if (_page == Page.Closed)
            {
                if (Event.current.type == EventType.Repaint) DrawHud();
                return;
            }

            if (!InCreative && _page == Page.Creative) Show(Page.Bag);
            int winW = CurrentW;
            _scale = Mathf.Min(1.4f, Mathf.Min(Screen.width / (winW + 20f), Screen.height / (H + 20f)));
            _left = (Screen.width - winW * _scale) * .5f;
            _top = (Screen.height - H * _scale) * .5f;
            Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0.02f, 0.05f, 0.1f, .62f));
            Fill(Box(0, 0, winW, H), Ink);
            Fill(Box(0, 0, winW, 4), Mint);
            if (Button(Box(24, 20, 132, 36), "Túi đồ 2×2 [E]", _page == Page.Bag)) Show(Page.Bag);
            if (Button(Box(164, 20, 104, 36), "Bàn 3×3", _page == Page.CraftingTable)) Show(Page.CraftingTable);
            if (Button(Box(276, 20, 126, 36), "Công thức [C]", _page == Page.Recipes)) Show(Page.Recipes);
            if (InCreative && Button(Box(410, 20, 118, 36), "Kho sáng tạo", _page == Page.Creative))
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
                DrawBag();
                DrawCraftingPanel(activeGrid);
            }
            else DrawCatalog();
        }

        private void DrawHud()
        {
            _scale = Mathf.Min(1f, Screen.width / 716f);
            _left = (Screen.width - W * _scale) / 2;
            _top = Screen.height - 112 * _scale;
            var center = new Vector2(Screen.width / 2f, Screen.height / 2f);
            Fill(new Rect(center.x - 6, center.y - 1, 12, 2), Color.white);
            Fill(new Rect(center.x - 1, center.y - 6, 2, 12), Color.white);
            if (_interactionController != null && _interactionController.CurrentHit.IsHit)
                Label(new Rect(center.x - 150, center.y + 14, 300, 22),
                    _interactionController.CurrentHit.BlockPosition.ToString(), Color.white, 14, TextAnchor.MiddleCenter);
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
            Color edge = i == _selected ? Gold : i == inv.SelectedHotbarIndex ? Mint :
                hover ? Color.white : new Color32(54, 74, 92, 255);
            Fill(Box(x, y, 70, 66), edge);
            Fill(Box(x + 2, y + 2, 66, 62), s.IsEmpty ? new Color32(25, 40, 55, 255) : Slate);
            if (i < 9) Label(Box(x + 6, y + 3, 17, 16), (i + 1).ToString(), Muted, 13);
            if (s.IsEmpty) return;
            if (Event.current.type == EventType.Repaint)
                GUI.DrawTexture(Box(x + 15, y + 8, 40, 40), _icons.For(s.Definition));
            if (s.Definition.MaxStackSize > 1)
                Label(Box(x + 5, y + 43, 58, 19), s.Count.ToString(), Color.white, 16, TextAnchor.MiddleRight, true);
            if (s.MaxDurability <= 0) return;
            float f = Mathf.Clamp01((float)s.Durability / s.MaxDurability);
            Fill(Box(x + 8, y + 54, 54, 5), Ink);
            Fill(Box(x + 8, y + 54, 54 * f, 5), f > .6f ? Mint : f > .25f ? Gold : Color.red);
        }

        private void DrawBag()
        {
            var inv = _player.Inventory;
            if (_selected >= 0 && (!ReferenceEquals(_selectedStack, inv.GetSlot(_selected)) || _selectedStack.IsEmpty))
                ClearSelection();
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
            Label(Box(355, 322, 348, 25), "Chọn ô rồi nhấn 1–9 để chuyển", Muted, 14, TextAnchor.MiddleRight);
            Fill(Box(25, 434, 678, 1), Slate);
            int info = hovered >= 0 && !inv.GetSlot(hovered).IsEmpty ? hovered : _selected;
            string detail = info >= 0 ? Describe(inv.GetSlot(info)) : "Chọn một món để xem chi tiết";
            Label(Box(25, 441, 678, 29), _notice.Length > 0 ? _notice : detail, Gold, 17, TextAnchor.MiddleLeft, true);
            Label(Box(25, 474, 678, 28), "Kéo hoặc chọn hai ô   •   Chuột phải chuyển 1   •   Shift + nhấp chuyển nhanh   •   Esc đóng", Muted, 14);
            if (_dragging && _selectedStack != null && e.type == EventType.Repaint)
            {
                float size = 32 * _scale;
                GUI.DrawTexture(new Rect(e.mousePosition.x - size/2, e.mousePosition.y - size/2, size, size),
                    _icons.For(_selectedStack.Definition));
            }
            HandleBagInput(hovered);
        }

        private void DrawGridSlot(ItemStack s, int x, int y, bool hover, bool highlightOutput = false)
        {
            Color edge = highlightOutput ? Mint : hover ? Color.white : new Color32(54, 74, 92, 255);
            Fill(Box(x, y, 70, 66), edge);
            Fill(Box(x + 2, y + 2, 66, 62), s.IsEmpty ? new Color32(25, 40, 55, 255) : Slate);
            if (s.IsEmpty) return;
            if (Event.current.type == EventType.Repaint)
                GUI.DrawTexture(Box(x + 15, y + 8, 40, 40), _icons.For(s.Definition));
            if (s.Definition.MaxStackSize > 1)
                Label(Box(x + 5, y + 43, 58, 19), s.Count.ToString(), Color.white, 16, TextAnchor.MiddleRight, true);
        }

        private void DrawCraftingPanel(CraftingGrid grid)
        {
            var e = Event.current;
            var inv = _player.Inventory;
            Fill(Box(712, 68, 2, 428), Slate);

            bool is3x3 = grid.Size == 3;
            Label(Box(726, 67, 224, 26), is3x3 ? "BÀN CHẾ TẠO 3×3" : "CHẾ TẠO 2×2 (TÚI ĐỒ)",
                Mint, 14, TextAnchor.MiddleCenter, true);

            int startX = is3x3 ? 726 : 762;
            int startY = is3x3 ? 100 : 104;

            for (int r = 0; r < grid.Size; r++)
            {
                for (int c = 0; c < grid.Size; c++)
                {
                    int idx = r * grid.Size + c;
                    int x = startX + c * 76;
                    int y = startY + r * 72;
                    Rect rect = Box(x, y, 70, 66);
                    bool over = rect.Contains(e.mousePosition);
                    DrawGridSlot(grid.GetCell(idx), x, y, over);

                    if (over && e.type == EventType.MouseDown && (e.button == 0 || e.button == 1))
                    {
                        if (_selected >= 0 && !inv.GetSlot(_selected).IsEmpty)
                        {
                            bool ok = grid.TryPlaceFromInventory(inv, _selected, idx, e.button == 1);
                            _notice = ok ? "" : "Không thể đặt vào ô lưới này.";
                            if (inv.GetSlot(_selected).IsEmpty) ClearSelection();
                        }
                        else if (!grid.GetCell(idx).IsEmpty)
                        {
                            bool ok = grid.TryReturnCellToInventory(idx, inv);
                            _notice = ok ? "" : "Túi đồ đầy, chưa trả được đồ.";
                        }
                        e.Use();
                    }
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
            {
                Label(Box(728, 342, 34, 34), "→", Gold, 22, TextAnchor.MiddleCenter, true);
            }
            else
            {
                Label(Box(762, 248, 146, 24), "↓", Gold, 22, TextAnchor.MiddleCenter, true);
            }

            Rect outRect = Box(outX, outY, 70, 66);
            bool overOut = outRect.Contains(e.mousePosition);
            DrawGridSlot(preview, outX, outY, overOut, !preview.IsEmpty);
            if (!preview.IsEmpty && overOut && e.type == EventType.MouseDown && e.button == 0)
            {
                if (_craftingService.TryCraftShaped(grid, _recipeBook, inv, out Item crafted))
                {
                    _notice = $"Đã chế tạo: {crafted.Name} ×{match.OutputCount}";
                }
                else
                {
                    _notice = "Túi đồ đầy, không thể chế tạo!";
                }
                e.Use();
            }

            // Nút hoàn trả toàn bộ đồ trên lưới về túi
            Rect retRect = is3x3 ? Box(850, 342, 98, 34) : Box(754, 358, 162, 34);
            if (Button(retRect, is3x3 ? "Trả đồ" : "Trả đồ về túi"))
            {
                grid.ReturnAllToInventory(inv);
                _notice = "Đã trả nguyên liệu về túi.";
            }

            string hint = !preview.IsEmpty
                ? $"Bấm ô xanh để nhận {preview.Definition.Name}"
                : "Chọn đồ trong túi → bấm ô lưới";
            Label(Box(726, 404, 224, 24), hint, Muted, 13, TextAnchor.MiddleCenter);
        }

        private void Transfer(int to, bool one)
        {
            if (to == _selected || to < 0) { ClearSelection(); return; }
            bool ok = _player.Inventory.TryMove(_selected, to, one);
            _notice = ok ? "" : "Không thể chuyển vào ô này.";
            if (!one || _selectedStack.IsEmpty) ClearSelection();
        }

        private void HandleBagInput(int over)
        {
            var e = Event.current;
            if (over != _lastHover) { _notice = ""; _lastHover = over; }
            if (e.type == EventType.KeyDown && _selected >= 0)
            {
                int key = (int)e.keyCode - (int)KeyCode.Alpha1;
                if (key >= 0 && key < 9) { Transfer(key, false); e.Use(); }
                return;
            }
            if (e.type == EventType.MouseDown)
            {
                _notice = "";
                var inv = _player.Inventory;
                if (over < 0)
                {
                    // Chỉ bỏ chọn khi bấm hẳn ra ngoài vùng lưới chế tạo (x < 712)
                    if (e.mousePosition.x < _left + 712f * _scale) ClearSelection();
                    else return;
                }
                else if (e.shift && e.button == 0)
                {
                    ClearSelection();
                    if (!inv.TryQuickMove(over)) _notice = "Không có ô phù hợp ở ngăn kia.";
                }
                else if (_selected >= 0 && (e.button == 0 || e.button == 1)) Transfer(over, e.button == 1);
                else if (e.button == 0 && !inv.GetSlot(over).IsEmpty)
                {
                    _pressed = _selected = over;
                    _selectedStack = inv.GetSlot(over);
                }
                e.Use();
            }
            else if (e.type == EventType.MouseDrag && _pressed >= 0)
            {
                _dragging = true;
                e.Use();
            }
            else if (e.type == EventType.MouseUp && e.button == 0 && _pressed >= 0)
            {
                if (over != _pressed) Transfer(over, false);
                _pressed = -1;
                _dragging = false;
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
                    bool ok = _craftingService.CanCraft(recipe, _player.Inventory);
                    if (Button(r, $"{ingredients}    →    {recipe.OutputCount} {recipe.OutputItemId}", false, ok))
                        _notice = _craftingService.TryCraft(recipe, _player.Inventory) ? "Đã chế tạo." : "Không đủ chỗ hoặc nguyên liệu.";
                }
            }
        }
    }
}
