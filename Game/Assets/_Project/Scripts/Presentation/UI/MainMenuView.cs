using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Minecraft.Domain.Contracts;
using Minecraft.Domain.GameModes;

namespace Minecraft.Presentation.UI
{
    /// <summary>
    /// Giao diện Menu chính (Tạo thế giới, Chọn Seed, Chế độ chơi, 4 Độ khó, Quản lý nhiều bản lưu)
    /// và Pause Menu (Esc) chuẩn Minecraft chạy bằng OnGUI.
    /// </summary>
    public sealed class MainMenuView : MonoBehaviour
    {
        public sealed class SavedWorldSummary
        {
            public string FilePath;
            public string SaveName;
            public int Seed;
            public string GameMode;
            public string Difficulty;
            public string SavedAtDisplay;
        }

        public enum MenuState
        {
            MainMenu,
            Playing,
            Paused
        }

        private MenuState _state = MenuState.MainMenu;
        private Func<List<SavedWorldSummary>> _listSavedWorlds;
        private Action<string, int, IGameMode, GameDifficulty> _onCreateWorld;
        private Action<string> _onLoadWorld;
        private Action<string> _onDeleteWorld;
        private Func<bool> _onSaveCurrentWorld;
        private Action<GameDifficulty> _onChangeDifficulty;
        private Func<GameDifficulty> _getCurrentDifficulty;
        private Func<string> _getCurrentWorldInfo;
        private Func<bool> _isHudPanelOpen;
        private Action<bool> _onMenuVisibilityChanged;

        private List<SavedWorldSummary> _savedWorlds = new List<SavedWorldSummary>();
        private Vector2 _worldListScroll;

        // Form tạo thế giới mới
        private string _newWorldName = "My World";
        private string _newWorldSeedText = "";
        private int _selectedModeIdx = 0; // 0: Survival, 1: Creative, 2: Adventure
        private GameDifficulty _selectedDifficulty = GameDifficulty.Normal;
        private string _statusMessage = "";
        private float _statusTimer;

        private Texture2D _whiteTex;
        private GUIStyle _titleStyle;
        private GUIStyle _subStyle;
        private GUIStyle _hdrStyle;
        private GUIStyle _bodyStyle;
        private GUIStyle _btnStyle;
        private GUIStyle _btnPrimaryStyle;
        private GUIStyle _btnDangerStyle;
        private GUIStyle _fieldStyle;

        public MenuState State => _state;
        public bool IsMenuBlockingGameplay => _state != MenuState.Playing;

        public void Initialize(
            Func<List<SavedWorldSummary>> listSavedWorlds,
            Action<string, int, IGameMode, GameDifficulty> onCreateWorld,
            Action<string> onLoadWorld,
            Action<string> onDeleteWorld,
            Func<bool> onSaveCurrentWorld,
            Action<GameDifficulty> onChangeDifficulty,
            Func<GameDifficulty> getCurrentDifficulty,
            Func<string> getCurrentWorldInfo,
            Func<bool> isHudPanelOpen,
            Action<bool> onMenuVisibilityChanged)
        {
            _listSavedWorlds = listSavedWorlds;
            _onCreateWorld = onCreateWorld;
            _onLoadWorld = onLoadWorld;
            _onDeleteWorld = onDeleteWorld;
            _onSaveCurrentWorld = onSaveCurrentWorld;
            _onChangeDifficulty = onChangeDifficulty;
            _getCurrentDifficulty = getCurrentDifficulty;
            _getCurrentWorldInfo = getCurrentWorldInfo;
            _isHudPanelOpen = isHudPanelOpen;
            _onMenuVisibilityChanged = onMenuVisibilityChanged;

            RefreshSavedWorlds();
            SetState(MenuState.MainMenu);
        }

        public void RefreshSavedWorlds()
        {
            _savedWorlds = _listSavedWorlds != null ? _listSavedWorlds() : new List<SavedWorldSummary>();
        }

        public void SetState(MenuState newState)
        {
            _state = newState;
            if (_state == MenuState.MainMenu)
            {
                RefreshSavedWorlds();
            }
            _onMenuVisibilityChanged?.Invoke(IsMenuBlockingGameplay);
        }

        private void Update()
        {
            if (_statusTimer > 0f)
            {
                _statusTimer -= Time.unscaledDeltaTime;
                if (_statusTimer <= 0f) _statusMessage = "";
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (_state == MenuState.Playing)
                {
                    // Chỉ mở Pause Menu khi HUD túi đồ / chế tạo đang đóng
                    if (_isHudPanelOpen == null || !_isHudPanelOpen())
                    {
                        SetState(MenuState.Paused);
                    }
                }
                else if (_state == MenuState.Paused)
                {
                    SetState(MenuState.Playing);
                }
            }
        }

        private void OnGUI()
        {
            if (_state == MenuState.Playing) return;

            EnsureStyles();
            GUI.depth = -100;

            // Tự động scale giao diện theo độ phân giải thực tế (HiDPI / Retina 2K-4K & cửa sổ nhỏ)
            float uiScale = Mathf.Clamp(Mathf.Min(Screen.width / 1280f, Screen.height / 760f), 0.75f, 2.6f);
            float virtW = Screen.width / uiScale;
            float virtH = Screen.height / uiScale;

            Matrix4x4 prevMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(uiScale, uiScale, 1f));
            try
            {
                // Nền tối bán trong suốt che màn hình
                DrawRect(new Rect(0, 0, virtW, virtH), _state == MenuState.MainMenu
                    ? new Color(0.06f, 0.09f, 0.14f, 0.94f)
                    : new Color(0.05f, 0.08f, 0.12f, 0.78f));

                if (_state == MenuState.MainMenu)
                {
                    DrawMainMenu(virtW, virtH);
                }
                else if (_state == MenuState.Paused)
                {
                    DrawPauseMenu(virtW, virtH);
                }
            }
            finally
            {
                GUI.matrix = prevMatrix;
            }
        }

        private void DrawMainMenu(float virtW, float virtH)
        {
            float pw = Mathf.Min(980f, virtW - 40f);
            float ph = Mathf.Min(600f, virtH - 40f);
            float px = (virtW - pw) * 0.5f;
            float py = (virtH - ph) * 0.5f;

            // Tiêu đề chính
            GUI.Label(new Rect(px, py, pw, 46f), "MINECRAFT VOXEL OOP", _titleStyle);
            GUI.Label(new Rect(px, py + 44f, pw, 24f), "v1.9.7  •  41 Khối  •  96 Vật phẩm  •  88 mục công thức  •  HyperRealistic", _subStyle);

            float contentY = py + 82f;
            float contentH = ph - 118f;
            float gap = 18f;
            float leftW = pw * 0.52f;
            float rightW = pw - leftW - gap;

            // === CỘT TRÁI: DANH SÁCH THẾ GIỚI ĐÃ LƯU ===
            Rect leftCard = new Rect(px, contentY, leftW, contentH);
            DrawCard(leftCard, new Color(0.10f, 0.15f, 0.22f, 0.98f), new Color(0.24f, 0.36f, 0.48f, 1f));
            GUI.Label(new Rect(leftCard.x + 16, leftCard.y + 12, leftCard.width - 32, 26), $"THẾ GIỚI ĐÃ LƯU ({_savedWorlds.Count})", _hdrStyle);

            Rect listRect = new Rect(leftCard.x + 14, leftCard.y + 44, leftCard.width - 28, leftCard.height - 104);
            if (_savedWorlds.Count == 0)
            {
                GUI.Label(new Rect(listRect.x, listRect.y + 40, listRect.width, 60),
                    "Chưa có thế giới nào được lưu.\nHãy tạo thế giới mới ở khung bên phải!", _subStyle);
            }
            else
            {
                float itemH = 74f;
                Rect viewRect = new Rect(0, 0, listRect.width - 18, Mathf.Max(listRect.height, _savedWorlds.Count * (itemH + 8)));
                _worldListScroll = GUI.BeginScrollView(listRect, _worldListScroll, viewRect);
                for (int i = 0; i < _savedWorlds.Count; i++)
                {
                    SavedWorldSummary w = _savedWorlds[i];
                    Rect row = new Rect(0, i * (itemH + 8), viewRect.width, itemH);
                    DrawCard(row, new Color(0.14f, 0.21f, 0.30f, 1f), new Color(0.28f, 0.42f, 0.55f, 1f));

                    GUI.Label(new Rect(row.x + 12, row.y + 8, row.width - 155, 22), w.SaveName, _hdrStyle);
                    GUI.Label(new Rect(row.x + 12, row.y + 30, row.width - 155, 20),
                        $"Seed: {w.Seed}  •  {w.GameMode}  •  {w.Difficulty}", _bodyStyle);
                    GUI.Label(new Rect(row.x + 12, row.y + 49, row.width - 155, 18),
                        $"Lưu: {w.SavedAtDisplay}", _subStyle);

                    if (GUI.Button(new Rect(row.xMax - 134, row.y + 18, 72, 36), "Chơi", _btnPrimaryStyle))
                    {
                        _onLoadWorld?.Invoke(w.FilePath);
                        SetState(MenuState.Playing);
                        GUI.EndScrollView();
                        return;
                    }
                    if (GUI.Button(new Rect(row.xMax - 56, row.y + 18, 46, 36), "Xóa", _btnDangerStyle))
                    {
                        _onDeleteWorld?.Invoke(w.FilePath);
                        RefreshSavedWorlds();
                        ShowStatus($"Đã xóa thế giới '{w.SaveName}'.");
                        GUI.EndScrollView();
                        return;
                    }
                }
                GUI.EndScrollView();
            }

            if (GUI.Button(new Rect(leftCard.x + 14, leftCard.yMax - 48, leftCard.width - 28, 36), "▶ Chơi nhanh (Thế giới mặc định Seed 20261107)", _btnStyle))
            {
                _onCreateWorld?.Invoke("QuickWorld", 20261107, new SurvivalMode(), GameDifficulty.Normal);
                SetState(MenuState.Playing);
            }

            // === CỘT PHẢI: TẠO THẾ GIỚI MỚI ===
            Rect rightCard = new Rect(px + leftW + gap, contentY, rightW, contentH);
            DrawCard(rightCard, new Color(0.10f, 0.15f, 0.22f, 0.98f), new Color(0.24f, 0.36f, 0.48f, 1f));
            float rx = rightCard.x + 16;
            float rw = rightCard.width - 32;
            float y = rightCard.y + 12;

            GUI.Label(new Rect(rx, y, rw, 26), "TẠO THẾ GIỚI MỚI", _hdrStyle);
            y += 38;

            GUI.Label(new Rect(rx, y, rw, 20), "Tên thế giới:", _bodyStyle);
            y += 22;
            _newWorldName = GUI.TextField(new Rect(rx, y, rw, 32), _newWorldName, 32, _fieldStyle);
            y += 44;

            GUI.Label(new Rect(rx, y, rw, 20), "Seed (để trống = tự sinh ngẫu nhiên):", _bodyStyle);
            y += 22;
            _newWorldSeedText = GUI.TextField(new Rect(rx, y, rw - 110, 32), _newWorldSeedText, 16, _fieldStyle);
            if (GUI.Button(new Rect(rx + rw - 102, y, 102, 32), "Ngẫu nhiên", _btnStyle))
            {
                _newWorldSeedText = UnityEngine.Random.Range(100000, 99999999).ToString();
            }
            y += 46;

            GUI.Label(new Rect(rx, y, rw, 20), "Chế độ chơi (GameMode):", _bodyStyle);
            y += 24;
            string[] modes = { "Survival", "Creative", "Adventure" };
            float mw = (rw - 12) / 3f;
            for (int i = 0; i < 3; i++)
            {
                bool active = _selectedModeIdx == i;
                if (GUI.Button(new Rect(rx + i * (mw + 6), y, mw, 32), modes[i], active ? _btnPrimaryStyle : _btnStyle))
                {
                    _selectedModeIdx = i;
                }
            }
            y += 46;

            GUI.Label(new Rect(rx, y, rw, 20), "Độ khó (Difficulty):", _bodyStyle);
            y += 24;
            GameDifficulty[] diffs = { GameDifficulty.Peaceful, GameDifficulty.Easy, GameDifficulty.Normal, GameDifficulty.Hard };
            string[] diffLabels = { "Peaceful", "Easy", "Normal", "Hard" };
            float dw = (rw - 18) / 4f;
            for (int i = 0; i < 4; i++)
            {
                bool active = _selectedDifficulty == diffs[i];
                if (GUI.Button(new Rect(rx + i * (dw + 6), y, dw, 32), diffLabels[i], active ? _btnPrimaryStyle : _btnStyle))
                {
                    _selectedDifficulty = diffs[i];
                }
            }
            y += 40;

            GameDifficultyProfile prof = GameDifficultyProfile.For(_selectedDifficulty);
            string diffHint = _selectedDifficulty == GameDifficulty.Peaceful
                ? "Hòa bình: Không sinh Zombie, không trừ đói."
                : $"Quái tối đa: {prof.MaxHostileMobs}  •  Đói: {prof.HungerDrainIntervalSeconds:0}s/1  •  Sát thương ×{prof.HostileDamageMultiplier:0.##}";
            GUI.Label(new Rect(rx, y, rw, 22), diffHint, _subStyle);

            if (GUI.Button(new Rect(rx, rightCard.yMax - 54, rw, 42), "▶ TẠO THẾ GIỚI & VÀO CHƠI", _btnPrimaryStyle))
            {
                int seed = ParseOrRandomSeed(_newWorldSeedText);
                string cleanName = string.IsNullOrWhiteSpace(_newWorldName) ? $"World_{seed % 10000}" : _newWorldName.Trim();
                IGameMode mode = _selectedModeIdx == 1
                    ? (IGameMode)new CreativeMode()
                    : (_selectedModeIdx == 2 ? (IGameMode)new AdventureMode() : new SurvivalMode());

                _onCreateWorld?.Invoke(cleanName, seed, mode, _selectedDifficulty);
                SetState(MenuState.Playing);
            }

            if (!string.IsNullOrEmpty(_statusMessage))
            {
                GUI.Label(new Rect(px, py + ph - 26f, pw, 24f), _statusMessage, _hdrStyle);
            }
        }

        private void DrawPauseMenu(float virtW, float virtH)
        {
            float pw = Mathf.Min(440f, virtW - 40f), ph = 350f;
            float px = (virtW - pw) * 0.5f;
            float py = (virtH - ph) * 0.5f;

            DrawCard(new Rect(px, py, pw, ph), new Color(0.10f, 0.15f, 0.22f, 0.98f), new Color(0.32f, 0.52f, 0.68f, 1f));
            GUI.Label(new Rect(px + 20, py + 16, pw - 40, 34), "TẠM DỪNG TRÒ CHƠI", _titleStyle);

            string info = _getCurrentWorldInfo != null ? _getCurrentWorldInfo() : "";
            GUI.Label(new Rect(px + 20, py + 54, pw - 40, 22), info, _subStyle);

            float bx = px + 26, bw = pw - 52, y = py + 92;

            if (GUI.Button(new Rect(bx, y, bw, 40), "▶ Tiếp tục chơi (Esc)", _btnPrimaryStyle))
            {
                SetState(MenuState.Playing);
                return;
            }
            y += 52;

            GUI.Label(new Rect(bx, y, bw, 20), "Đổi độ khó trực tiếp:", _bodyStyle);
            y += 24;
            GameDifficulty curDiff = _getCurrentDifficulty != null ? _getCurrentDifficulty() : GameDifficulty.Normal;
            GameDifficulty[] diffs = { GameDifficulty.Peaceful, GameDifficulty.Easy, GameDifficulty.Normal, GameDifficulty.Hard };
            string[] labels = { "Peaceful", "Easy", "Normal", "Hard" };
            float dw = (bw - 18) / 4f;
            for (int i = 0; i < 4; i++)
            {
                if (GUI.Button(new Rect(bx + i * (dw + 6), y, dw, 32), labels[i], curDiff == diffs[i] ? _btnPrimaryStyle : _btnStyle))
                {
                    _onChangeDifficulty?.Invoke(diffs[i]);
                    ShowStatus($"Đã đổi độ khó sang {labels[i]}!");
                }
            }
            y += 48;

            if (GUI.Button(new Rect(bx, y, bw, 38), "Lưu thế giới hiện tại (F5)", _btnStyle))
            {
                bool ok = _onSaveCurrentWorld != null && _onSaveCurrentWorld();
                ShowStatus(ok ? "Đã lưu thế giới thành công!" : "Lưu thế giới thất bại!");
            }
            y += 48;

            if (GUI.Button(new Rect(bx, y, bw, 38), "Lưu & Quay về Menu chính", _btnDangerStyle))
            {
                _onSaveCurrentWorld?.Invoke();
                SetState(MenuState.MainMenu);
                return;
            }

            if (!string.IsNullOrEmpty(_statusMessage))
            {
                GUI.Label(new Rect(bx, py + ph - 30, bw, 22), _statusMessage, _hdrStyle);
            }
        }

        private void ShowStatus(string msg)
        {
            _statusMessage = msg;
            _statusTimer = 3.0f;
        }

        private static int ParseOrRandomSeed(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return UnityEngine.Random.Range(100000, 99999999);
            }

            if (int.TryParse(text.Trim(), out int parsed))
            {
                return parsed;
            }

            return Math.Abs(text.Trim().GetHashCode());
        }

        private void DrawRect(Rect r, Color c)
        {
            Color prev = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, _whiteTex);
            GUI.color = prev;
        }

        private void DrawCard(Rect r, Color bg, Color border)
        {
            DrawRect(r, border);
            DrawRect(new Rect(r.x + 2, r.y + 2, r.width - 4, r.height - 4), bg);
        }

        private void EnsureStyles()
        {
            if (_whiteTex != null) return;
            _whiteTex = new Texture2D(1, 1);
            _whiteTex.SetPixel(0, 0, Color.white);
            _whiteTex.Apply();

            _titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            _titleStyle.normal.textColor = new Color(0.95f, 0.80f, 0.25f);

            _subStyle = new GUIStyle(GUI.skin.label) { fontSize = 13, alignment = TextAnchor.MiddleCenter };
            _subStyle.normal.textColor = new Color(0.72f, 0.82f, 0.90f);

            _hdrStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            _hdrStyle.normal.textColor = Color.white;

            _bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 13, alignment = TextAnchor.MiddleLeft };
            _bodyStyle.normal.textColor = new Color(0.86f, 0.92f, 0.96f);

            _btnStyle = new GUIStyle(GUI.skin.button) { fontSize = 13, fontStyle = FontStyle.Bold };
            _btnPrimaryStyle = new GUIStyle(GUI.skin.button) { fontSize = 13, fontStyle = FontStyle.Bold };
            _btnPrimaryStyle.normal.textColor = new Color(0.55f, 1.0f, 0.72f);

            _btnDangerStyle = new GUIStyle(GUI.skin.button) { fontSize = 13, fontStyle = FontStyle.Bold };
            _btnDangerStyle.normal.textColor = new Color(1.0f, 0.62f, 0.62f);

            _fieldStyle = new GUIStyle(GUI.skin.textField) { fontSize = 14, alignment = TextAnchor.MiddleLeft };
        }
    }
}
