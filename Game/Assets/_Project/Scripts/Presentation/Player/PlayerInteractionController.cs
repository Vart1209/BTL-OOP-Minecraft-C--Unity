using System;
using UnityEngine;
using Minecraft.Application.World;
using Minecraft.Application.Survival;
using Minecraft.Domain.Blocks;
using Minecraft.Domain.Contracts;
using Minecraft.Domain.Entities;
using Minecraft.Domain.Entities.Mobs;
using Minecraft.Domain.Items;
using Minecraft.Domain.World;
using Minecraft.Presentation.Mobs;
using Minecraft.Presentation.World;

namespace Minecraft.Presentation.Player
{
    /// <summary>
    /// Điều khiển các tương tác nhắm tia, khung viền chọn khối 3D, tay cầm vật phẩm góc nhìn thứ nhất, phá/đặt block, đánh Mob và ăn thức ăn (Presentation Layer).
    /// <para>
    /// <b>Nguyên lý OOP &amp; Kiến trúc phân tầng (dùng khi vấn đáp):</b>
    /// <list type="bullet">
    ///   <item><b>Ủy quyền nghiệp vụ (Delegation):</b> Controller chỉ nhận tín hiệu chuột từ người dùng và ủy quyền xử lý nghiệp vụ cho <see cref="BlockInteractionService"/>, <see cref="MobCombatService"/> và <see cref="SurvivalService"/>.</item>
    ///   <item><b>Quy tắc R7:</b> Sử dụng <see cref="VoxelRaycaster"/> với tầm với tối đa 5 block.</item>
    /// </list>
    /// </para>
    /// </summary>
    public sealed class PlayerInteractionController : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float _reachDistance = 5.0f;
        [SerializeField] private Transform _cameraTransform;

        private Domain.Entities.Player _player;
        private VoxelRaycaster _raycaster;
        private BlockInteractionService _blockInteractionService;
        private SurvivalService _survivalService;
        private MobCombatService _combatService;
        private ItemRegistry _itemRegistry;
        private VoxelParticleEmitter _particleEmitter;
        private IWorldReader _worldReader;
        private DeathDropService _deathDropService;
        private FirstPersonPlayerController _fpsController;
        private BlockRegistry _blockRegistry;
        private ResourcePackView _resourcePackView;

        /// <summary>Sự kiện phát ra khi người chơi chuột phải vào khối Bàn chế tạo (CraftingTable).</summary>
        public event Action CraftingTableOpened;
        public event Action FurnaceOpened;
        public event Action<ItemId, BlockPos> SpawnEggUsed;

        private bool _isMining;
        private BlockPos _miningPos;
        private float _miningElapsed;
        private float _miningDuration;
        private int _miningSlotIndex = -1;
        private float _miningParticleTimer;

        /// <summary>Đang giữ chuột trái để đào một khối hay không.</summary>
        public bool IsMining => _isMining;

        /// <summary>Tiến độ phá khối hiện tại từ 0 đến 1 (chuẩn công thức Minecraft 1.8).</summary>
        public float MiningProgress => (_isMining && _miningDuration > 0f) ? Mathf.Clamp01(_miningElapsed / _miningDuration) : 0f;

        private void ResetMining()
        {
            _isMining = false;
            _miningElapsed = 0f;
            _miningDuration = 0f;
            _miningParticleTimer = 0f;
            if (_highlightLine != null && _highlightLine.sharedMaterial != null)
            {
                _highlightLine.sharedMaterial.color = new Color(0.05f, 0.05f, 0.05f, 0.9f);
            }
        }

        private VoxelRaycastHit _currentHit;
        private LineRenderer _highlightLine;
        private Transform _handPivot;
        private MeshFilter _heldItemMeshFilter;
        private Mesh _heldCubeMesh;
        private Renderer _heldItemRenderer;
        private float _swingTimer;

        /// <summary>Kết quả dò tia Voxel hiện tại để HUD hiển thị thông tin khối đang nhắm.</summary>
        public VoxelRaycastHit CurrentHit => _currentHit;

        private void Awake()
        {
            if (_cameraTransform == null && Camera.main != null)
            {
                _cameraTransform = Camera.main.transform;
            }

            _fpsController = GetComponent<FirstPersonPlayerController>();
            CreateBlockHighlightWireframe();
            CreateFirstPersonHeldItemVisual();
        }

        /// <summary>
        /// Khởi tạo phụ thuộc của Controller từ GameBootstrap.
        /// </summary>
        public void Initialize(
            Domain.Entities.Player player,
            VoxelRaycaster raycaster,
            BlockInteractionService blockInteractionService,
            SurvivalService survivalService,
            MobCombatService combatService = null,
            ItemRegistry itemRegistry = null,
            VoxelParticleEmitter particleEmitter = null,
            IWorldReader worldReader = null,
            DeathDropService deathDropService = null,
            BlockRegistry blockRegistry = null,
            ResourcePackView resourcePackView = null)
        {
            _player = player ?? throw new ArgumentNullException(nameof(player));
            _raycaster = raycaster ?? throw new ArgumentNullException(nameof(raycaster));
            _blockInteractionService = blockInteractionService ?? throw new ArgumentNullException(nameof(blockInteractionService));
            _survivalService = survivalService ?? throw new ArgumentNullException(nameof(survivalService));
            _combatService = combatService;
            _itemRegistry = itemRegistry;
            _particleEmitter = particleEmitter;
            _worldReader = worldReader;
            _deathDropService = deathDropService;
            _blockRegistry = blockRegistry;
            _resourcePackView = resourcePackView;
        }

        private void CreateBlockHighlightWireframe()
        {
            GameObject highlightGo = new GameObject("VoxelBlockSelectionWireframe");
            _highlightLine = highlightGo.AddComponent<LineRenderer>();
            _highlightLine.useWorldSpace = true;
            _highlightLine.loop = false;
            _highlightLine.startWidth = 0.025f;
            _highlightLine.endWidth = 0.025f;
            _highlightLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _highlightLine.receiveShadows = false;

            Shader lineShader = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Standard");
            Material lineMat = new Material(lineShader)
            {
                color = new Color(0.05f, 0.05f, 0.05f, 0.9f)
            };
            _highlightLine.sharedMaterial = lineMat;
            _highlightLine.enabled = false;
        }

        private void CreateFirstPersonHeldItemVisual()
        {
            if (_cameraTransform == null && Camera.main != null)
            {
                _cameraTransform = Camera.main.transform;
            }

            if (_cameraTransform == null)
            {
                return;
            }

            GameObject pivotGo = new GameObject("FirstPersonHandPivot");
            pivotGo.transform.SetParent(_cameraTransform, worldPositionStays: false);
            pivotGo.transform.localPosition = new Vector3(0.46f, -0.36f, 0.65f);
            pivotGo.transform.localRotation = Quaternion.Euler(15f, -35f, 10f);
            _handPivot = pivotGo.transform;

            GameObject itemCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            itemCube.name = "HeldItemMesh";
            itemCube.transform.SetParent(_handPivot, worldPositionStays: false);
            itemCube.transform.localPosition = Vector3.zero;
            itemCube.transform.localScale = new Vector3(0.28f, 0.28f, 0.28f);

            Collider col = itemCube.GetComponent<Collider>();
            if (col != null)
            {
                Destroy(col);
            }

            _heldItemMeshFilter = itemCube.GetComponent<MeshFilter>();
            if (_heldItemMeshFilter != null)
            {
                _heldCubeMesh = _heldItemMeshFilter.sharedMesh;
            }

            _heldItemRenderer = itemCube.GetComponent<Renderer>();
            if (_heldItemRenderer != null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                Material mat = new Material(shader) { color = new Color(0.88f, 0.72f, 0.56f) };
                if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0f);
                if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0f);
                _heldItemRenderer.sharedMaterial = mat;
                _heldItemRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }

        private void Update()
        {
            if (_player == null || !_player.IsAlive)
            {
                return;
            }

            if (_cameraTransform == null && Camera.main != null)
            {
                _cameraTransform = Camera.main.transform;
                if (_handPivot == null)
                {
                    CreateFirstPersonHeldItemVisual();
                }
            }

            if (_cameraTransform == null)
            {
                return;
            }

            // Đồng bộ tọa độ Position trong Domain với vị trí thực tế trong Unity
            _player.MoveTo(new System.Numerics.Vector3(transform.position.x, transform.position.y, transform.position.z));

            // Cập nhật hiển thị vật phẩm trên tay phải và hiệu ứng vung tay
            UpdateHeldItemVisual();

            // Dò tia từ Camera nhìn ra trước
            System.Numerics.Vector3 rayOrigin = new System.Numerics.Vector3(_cameraTransform.position.x, _cameraTransform.position.y, _cameraTransform.position.z);
            System.Numerics.Vector3 rayDir = new System.Numerics.Vector3(_cameraTransform.forward.x, _cameraTransform.forward.y, _cameraTransform.forward.z);

            _currentHit = _raycaster.Raycast(rayOrigin, rayDir, _reachDistance);
            UpdateHighlightWireframe(_currentHit);

            // Không thực hiện đập/đặt khối khi đang mở bảng UI Chế tạo / Lò nung
            if (_fpsController != null && _fpsController.IsUiOpen)
            {
                ResetMining();
                return;
            }

            // Chuột trái: Đánh sinh vật (UC08) hoặc Giữ chuột để phá khối theo thời gian chuẩn Minecraft 1.8 (UC03)
            if (Input.GetMouseButtonDown(0))
            {
                _swingTimer = 0.22f;

                if (TryAttackTargetedMob())
                {
                    ResetMining();
                    return;
                }
            }

            if (Input.GetMouseButton(0) && _currentHit.IsHit)
            {
                BlockPos targetPos = _currentHit.BlockPosition;
                int selectedSlot = _player.Inventory.SelectedHotbarIndex;

                if (!_isMining || !_miningPos.Equals(targetPos) || _miningSlotIndex != selectedSlot)
                {
                    _miningPos = targetPos;
                    _miningSlotIndex = selectedSlot;
                    _miningElapsed = 0f;
                    _miningParticleTimer = 0f;
                    _miningDuration = _blockInteractionService.CalculateBreakTimeSeconds(targetPos, _player.Inventory, _player.CurrentGameMode);
                    _isMining = !float.IsPositiveInfinity(_miningDuration);
                }

                if (_isMining)
                {
                    if (_swingTimer <= 0.02f) _swingTimer = 0.22f;
                    _miningElapsed += Time.deltaTime;
                    _miningParticleTimer += Time.deltaTime;

                    if (_highlightLine != null && _highlightLine.sharedMaterial != null)
                    {
                        float p = MiningProgress;
                        _highlightLine.sharedMaterial.color = Color.Lerp(new Color(0.05f, 0.05f, 0.05f, 0.9f), new Color(1.0f, 0.3f, 0.1f, 0.95f), p);
                    }

                    if (_miningParticleTimer >= 0.18f && _particleEmitter != null && _worldReader != null)
                    {
                        _miningParticleTimer = 0f;
                        BlockId chipBlock = _worldReader.GetBlock(targetPos);
                        if (chipBlock != BlockId.Air)
                        {
                            Vector3 chipCenter = new Vector3(targetPos.X + 0.5f, targetPos.Y + 0.5f, targetPos.Z + 0.5f);
                            _particleEmitter.SpawnBreakParticles(chipCenter, ResourcePackView.GetBlockColor(chipBlock));
                        }
                    }

                    if (_miningElapsed >= _miningDuration)
                    {
                        BlockId targetBlock = _worldReader != null ? _worldReader.GetBlock(targetPos) : BlockId.Stone;
                        bool broken = _blockInteractionService.TryBreakBlock(
                            targetPos,
                            _player.Inventory,
                            _player.CurrentGameMode,
                            out ItemId droppedItem,
                            out bool toolBroke);

                        if (broken && _particleEmitter != null && targetBlock != BlockId.Air)
                        {
                            Vector3 center = new Vector3(targetPos.X + 0.5f, targetPos.Y + 0.5f, targetPos.Z + 0.5f);
                            Color blockColor = ResourcePackView.GetBlockColor(targetBlock);
                            _particleEmitter.SpawnBreakParticles(center, blockColor);
                        }

                        ResetMining();
                    }
                }
            }
            else if (_isMining)
            {
                ResetMining();
            }

            // Chuột phải: Ăn thức ăn (UC10), Dùng Trứng sinh quái, Mở Bàn chế tạo / Lò nung, hoặc Đặt khối (UC04)
            if (Input.GetMouseButtonDown(1))
            {
                _swingTimer = 0.22f;

                ItemStack held = _player.Inventory.GetSelectedSlot();
                if (_currentHit.IsHit && !held.IsEmpty && held.Definition != null &&
                    (held.Definition.Id == ItemId.ZombieSpawnEgg || held.Definition.Id == ItemId.CowSpawnEgg))
                {
                    SpawnEggUsed?.Invoke(held.Definition.Id, _currentHit.AdjacentPosition);
                    if (_player.CurrentGameMode.ConsumesItemsOnPlace)
                    {
                        int left = held.Count - 1;
                        _player.Inventory.SetSlot(
                            _player.Inventory.SelectedHotbarIndex,
                            left > 0 ? new ItemStack(held.Definition, left, held.Durability) : ItemStack.Empty);
                    }
                    return;
                }

                bool ateFood = _survivalService.TryEatSelectedFood(_player);
                if (!ateFood && _currentHit.IsHit)
                {
                    BlockId clickedBlock = _worldReader != null ? _worldReader.GetBlock(_currentHit.BlockPosition) : BlockId.Air;
                    if (clickedBlock == BlockId.CraftingTable)
                    {
                        CraftingTableOpened?.Invoke();
                        return;
                    }
                    if (clickedBlock == BlockId.Furnace)
                    {
                        FurnaceOpened?.Invoke();
                        return;
                    }

                    BlockPos playerFootPos = new BlockPos(
                        (int)Math.Floor(transform.position.x),
                        (int)Math.Floor(transform.position.y),
                        (int)Math.Floor(transform.position.z));
                    BlockPos playerHeadPos = playerFootPos.Offset(0, 1, 0);

                    _blockInteractionService.TryPlaceBlock(_currentHit.AdjacentPosition, playerFootPos, playerHeadPos, _player.Inventory, _player.CurrentGameMode);
                }
            }
        }

        private bool TryAttackTargetedMob()
        {
            if (_combatService == null || _cameraTransform == null)
            {
                return false;
            }

            MobView mobView = null;
            Ray unityRay = new Ray(_cameraTransform.position, _cameraTransform.forward);
            if (Physics.Raycast(unityRay, out RaycastHit hitInfo, 3.5f))
            {
                mobView = hitInfo.collider.GetComponentInParent<MobView>();
            }

            // Fallback khi camera nằm rất sát hoặc bên trong BoxCollider của quái (Physics.Raycast bỏ qua mặt trong)
            if (mobView == null || mobView.MobModel == null || !mobView.MobModel.IsAlive)
            {
                Collider[] nearby = Physics.OverlapSphere(_cameraTransform.position + _cameraTransform.forward * 0.6f, 0.9f);
                float bestDistSq = float.MaxValue;
                for (int i = 0; i < nearby.Length; i++)
                {
                    MobView candidate = nearby[i].GetComponentInParent<MobView>();
                    if (candidate == null || candidate.MobModel == null || !candidate.MobModel.IsAlive)
                    {
                        continue;
                    }

                    Vector3 toMob = (candidate.transform.position + Vector3.up * 0.9f) - _cameraTransform.position;
                    float distSq = toMob.sqrMagnitude;
                    if (distSq > 0.001f && Vector3.Dot(_cameraTransform.forward, toMob.normalized) < 0.35f)
                    {
                        continue;
                    }

                    if (distSq < bestDistSq)
                    {
                        bestDistSq = distSq;
                        mobView = candidate;
                    }
                }
            }

            if (mobView != null && mobView.MobModel != null && mobView.MobModel.IsAlive)
            {
                int damage = 2;
                ItemStack held = _player.Inventory.GetSlot(_player.Inventory.SelectedHotbarIndex);
                if (!held.IsEmpty && held.Definition is ToolItem tool)
                {
                    damage = tool.AttackDamage;
                }

                bool attacked = _combatService.TryPlayerAttackMob(_player, mobView.MobModel, damage);
                if (attacked)
                {
                    // Đẩy lùi quái nhẹ theo hướng ngang để tránh dính vào camera
                    Vector3 pushDir = new Vector3(
                        mobView.MobModel.Position.X - _player.Position.X,
                        0f,
                        mobView.MobModel.Position.Z - _player.Position.Z);
                    if (pushDir.sqrMagnitude > 0.001f)
                    {
                        pushDir.Normalize();
                        mobView.MobModel.MoveTo(new System.Numerics.Vector3(
                            mobView.MobModel.Position.X + pushDir.x * 0.8f,
                            mobView.MobModel.Position.Y,
                            mobView.MobModel.Position.Z + pushDir.z * 0.8f));
                    }

                    Debug.Log($"[Combat] Đánh trúng {mobView.MobModel.Type}! Sát thương: {damage}, HP còn: {mobView.MobModel.Health.Current}/{mobView.MobModel.Health.Max}");

                    // Trừ 1 độ bền vũ khí/công cụ ở chế độ Survival
                    if (_player.CurrentGameMode.ConsumesItemsOnPlace && !held.IsEmpty && held.Definition is ToolItem)
                    {
                        held.TryDamageTool(1, out bool toolBroke);
                        if (toolBroke)
                        {
                            _player.Inventory.SetSlot(_player.Inventory.SelectedHotbarIndex, ItemStack.Empty);
                        }
                    }

                    if (!mobView.MobModel.IsAlive && mobView.MobModel is Cow && _itemRegistry != null)
                    {
                        Item rawBeef = _itemRegistry.Get(ItemId.RawBeef);
                        if (_deathDropService != null)
                        {
                            _deathDropService.SpawnDrop(
                                new System.Numerics.Vector3(mobView.MobModel.Position.X, mobView.MobModel.Position.Y + 0.3f, mobView.MobModel.Position.Z),
                                new ItemStack(rawBeef, 2));
                        }
                        else
                        {
                            _player.Inventory.AddItem(rawBeef, 2);
                        }
                    }
                }

                return attacked;
            }

            return false;
        }

        private void UpdateHighlightWireframe(VoxelRaycastHit hit)
        {
            if (_highlightLine == null)
            {
                return;
            }

            if (!hit.IsHit)
            {
                _highlightLine.enabled = false;
                return;
            }

            _highlightLine.enabled = true;
            const float pad = 0.004f;
            float x0 = hit.BlockPosition.X - pad;
            float y0 = hit.BlockPosition.Y - pad;
            float z0 = hit.BlockPosition.Z - pad;
            float x1 = hit.BlockPosition.X + 1f + pad;
            float y1 = hit.BlockPosition.Y + 1f + pad;
            float z1 = hit.BlockPosition.Z + 1f + pad;

            Vector3[] pts =
            {
                new Vector3(x0, y0, z0), new Vector3(x1, y0, z0), new Vector3(x1, y0, z1), new Vector3(x0, y0, z1), new Vector3(x0, y0, z0),
                new Vector3(x0, y1, z0), new Vector3(x1, y1, z0), new Vector3(x1, y0, z0), new Vector3(x1, y1, z0),
                new Vector3(x1, y1, z1), new Vector3(x1, y0, z1), new Vector3(x1, y1, z1),
                new Vector3(x0, y1, z1), new Vector3(x0, y0, z1), new Vector3(x0, y1, z1), new Vector3(x0, y1, z0)
            };

            _highlightLine.positionCount = pts.Length;
            _highlightLine.SetPositions(pts);
        }

        private void UpdateHeldItemVisual()
        {
            if (_handPivot == null || _heldItemRenderer == null || _player == null)
            {
                return;
            }

            ItemStack selected = _player.Inventory.GetSlot(_player.Inventory.SelectedHotbarIndex);
            bool usingSpriteQuad = false;

            if (selected.IsEmpty)
            {
                // Hiển thị cánh tay nhân vật khi ô Hotbar trống
                SetHeldMesh(useQuad: false);
                _heldItemRenderer.transform.localScale = new Vector3(0.16f, 0.18f, 0.42f);
                SetHeldColor(new Color(0.88f, 0.70f, 0.56f));
            }
            else if (selected.Definition is ToolItem)
            {
                Texture2D itemTex = _resourcePackView != null ? _resourcePackView.GetItemTexture(selected.Definition.Id) : null;
                if (itemTex != null)
                {
                    usingSpriteQuad = true;
                    SetHeldMesh(useQuad: true);
                    _heldItemRenderer.transform.localScale = new Vector3(0.42f, 0.42f, 1f);
                    SetHeldItemTexture(itemTex);
                }
                else
                {
                    // Hiển thị hình dáng công cụ/vũ khí thon dài
                    SetHeldMesh(useQuad: false);
                    _heldItemRenderer.transform.localScale = new Vector3(0.10f, 0.38f, 0.12f);
                    SetHeldColor(GetItemPreviewColor(selected.Definition.Id));
                }
            }
            else
            {
                if (selected.Definition is BlockItem blockItem &&
                    _resourcePackView != null &&
                    _resourcePackView.ActiveAtlasTexture != null &&
                    _blockRegistry != null &&
                    _blockRegistry.TryGet(blockItem.PlaceBlockId, out BlockType blockType))
                {
                    // Hiển thị khối 3D thu nhỏ trên tay (lấy trực tiếp texture từ Resource Pack)
                    SetHeldMesh(useQuad: false);
                    _heldItemRenderer.transform.localScale = new Vector3(0.28f, 0.28f, 0.28f);
                    SetHeldAtlasTexture(_resourcePackView.ActiveAtlasTexture, ResourcePackView.GetTileUvRect(blockType.SideTextureIndex));
                }
                else
                {
                    Texture2D itemTex = _resourcePackView != null ? _resourcePackView.GetItemTexture(selected.Definition.Id) : null;
                    if (itemTex != null)
                    {
                        usingSpriteQuad = true;
                        SetHeldMesh(useQuad: true);
                        _heldItemRenderer.transform.localScale = new Vector3(0.34f, 0.34f, 1f);
                        SetHeldItemTexture(itemTex);
                    }
                    else
                    {
                        SetHeldMesh(useQuad: false);
                        _heldItemRenderer.transform.localScale = new Vector3(0.28f, 0.28f, 0.28f);
                        SetHeldColor(GetItemPreviewColor(selected.Definition.Id));
                    }
                }
            }

            Vector3 basePos = usingSpriteQuad ? new Vector3(0.36f, -0.24f, 0.65f) : new Vector3(0.46f, -0.36f, 0.65f);
            Quaternion baseRot = usingSpriteQuad ? Quaternion.Euler(4f, -18f, 0f) : Quaternion.Euler(15f, -35f, 10f);

            if (_swingTimer > 0f)
            {
                _swingTimer -= Time.deltaTime;
                float phase = Mathf.Sin((_swingTimer / 0.22f) * Mathf.PI);
                _handPivot.localRotation = baseRot * Quaternion.Euler(phase * 48f, -phase * 25f, 0f);
                _handPivot.localPosition = basePos + new Vector3(-phase * 0.08f, phase * 0.06f, phase * 0.08f);
            }
            else
            {
                float idleBob = Mathf.Sin(Time.time * 2.5f) * 0.012f;
                _handPivot.localRotation = baseRot;
                _handPivot.localPosition = basePos + new Vector3(0f, idleBob, 0f);
            }
        }

        private void SetHeldMesh(bool useQuad)
        {
            if (_heldItemMeshFilter == null)
            {
                return;
            }

            Mesh target = useQuad ? ResourcePackView.GetSharedDoubleSidedQuadMesh() : _heldCubeMesh;
            if (target != null && _heldItemMeshFilter.sharedMesh != target)
            {
                _heldItemMeshFilter.sharedMesh = target;
            }
        }

        private void SetHeldColor(Color c)
        {
            if (_heldItemRenderer != null && _heldItemRenderer.sharedMaterial != null)
            {
                Material mat = _heldItemRenderer.sharedMaterial;
                mat.mainTexture = null;
                mat.mainTextureOffset = Vector2.zero;
                mat.mainTextureScale = Vector2.one;
                mat.color = c;
                if (mat.HasProperty("_BaseMap"))
                {
                    mat.SetTexture("_BaseMap", null);
                    mat.SetTextureOffset("_BaseMap", Vector2.zero);
                    mat.SetTextureScale("_BaseMap", Vector2.one);
                }
                if (mat.HasProperty("_BaseColor"))
                {
                    mat.SetColor("_BaseColor", c);
                }
                if (mat.HasProperty("_AlphaClip")) mat.SetFloat("_AlphaClip", 0f);
                mat.DisableKeyword("_ALPHATEST_ON");
            }
        }

        private void SetHeldAtlasTexture(Texture2D atlas, Rect uv)
        {
            if (_heldItemRenderer != null && _heldItemRenderer.sharedMaterial != null && atlas != null)
            {
                Material mat = _heldItemRenderer.sharedMaterial;
                mat.color = Color.white;
                mat.mainTexture = atlas;
                mat.mainTextureOffset = uv.position;
                mat.mainTextureScale = uv.size;
                if (mat.HasProperty("_BaseColor"))
                {
                    mat.SetColor("_BaseColor", Color.white);
                }
                if (mat.HasProperty("_BaseMap"))
                {
                    mat.SetTexture("_BaseMap", atlas);
                    mat.SetTextureOffset("_BaseMap", uv.position);
                    mat.SetTextureScale("_BaseMap", uv.size);
                }
                if (mat.HasProperty("_AlphaClip")) mat.SetFloat("_AlphaClip", 0f);
                mat.DisableKeyword("_ALPHATEST_ON");
            }
        }

        private void SetHeldItemTexture(Texture2D tex)
        {
            if (_heldItemRenderer != null && _heldItemRenderer.sharedMaterial != null && tex != null)
            {
                Material mat = _heldItemRenderer.sharedMaterial;
                mat.color = Color.white;
                mat.mainTexture = tex;
                mat.mainTextureOffset = Vector2.zero;
                mat.mainTextureScale = Vector2.one;
                if (mat.HasProperty("_BaseColor"))
                {
                    mat.SetColor("_BaseColor", Color.white);
                }
                if (mat.HasProperty("_BaseMap"))
                {
                    mat.SetTexture("_BaseMap", tex);
                    mat.SetTextureOffset("_BaseMap", Vector2.zero);
                    mat.SetTextureScale("_BaseMap", Vector2.one);
                }
                if (mat.HasProperty("_AlphaClip")) mat.SetFloat("_AlphaClip", 1f);
                if (mat.HasProperty("_Cutoff")) mat.SetFloat("_Cutoff", 0.4f);
                mat.EnableKeyword("_ALPHATEST_ON");
            }
        }

        private static Color GetItemPreviewColor(ItemId id)
        {
            switch (id)
            {
                case ItemId.Grass: return new Color(0.36f, 0.72f, 0.24f);
                case ItemId.Dirt: return new Color(0.54f, 0.37f, 0.23f);
                case ItemId.Stone:
                case ItemId.Cobblestone: return new Color(0.52f, 0.53f, 0.55f);
                case ItemId.Wood: return new Color(0.46f, 0.32f, 0.18f);
                case ItemId.Planks:
                case ItemId.CraftingTable: return new Color(0.68f, 0.52f, 0.32f);
                case ItemId.Sand: return new Color(0.88f, 0.84f, 0.58f);
                case ItemId.Bricks: return new Color(0.72f, 0.32f, 0.24f);
                case ItemId.Glass: return new Color(0.78f, 0.94f, 1.0f);
                case ItemId.Glowstone: return new Color(0.98f, 0.86f, 0.35f);
                case ItemId.DiamondOre:
                case ItemId.DiamondPickaxe: return new Color(0.25f, 0.88f, 0.92f);
                case ItemId.GoldOre: return new Color(0.95f, 0.80f, 0.25f);
                case ItemId.Apple:
                case ItemId.RawBeef: return new Color(0.88f, 0.22f, 0.20f);
                default: return new Color(0.65f, 0.55f, 0.42f);
            }
        }
    }
}

