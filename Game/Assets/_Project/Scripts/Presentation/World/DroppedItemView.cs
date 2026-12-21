using System;
using UnityEngine;
using Minecraft.Domain.Contracts;
using Minecraft.Domain.Entities;
using Minecraft.Domain.Items;

namespace Minecraft.Presentation.World
{
    /// <summary>
    /// Đối tượng hiển thị 3D cho thực thể vật phẩm rơi trên mặt đất (DroppedItemEntity).
    /// <para>
    /// <b>Nguyên lý OOP &amp; Hiệu năng (dùng khi vấn đáp):</b>
    /// <list type="bullet">
    ///   <item><b>Single Responsibility Principle (SRP - Tiêu chí 8):</b> Tách biệt tuyệt đối giữa mô hình dữ liệu thực thể (<see cref="DroppedItemEntity"/> trong Domain) và đối tượng trực quan hóa 3D trong không gian Unity Scene.</item>
    ///   <item><b>Mô phỏng chuyển động &amp; Xúc giác (Kinematics &amp; Tactile Feel):</b> Vật phẩm xoay đều 90°/s quanh trục Y, nhấp nhô sóng Sin và kích hoạt gia tốc lực hút nam châm (Magnetic Acceleration) lao về phía người chơi khi ở cự ly gần (&lt; 2.2m).</item>
    ///   <item><b>Vòng đời tự dọn dẹp:</b> Tự động tiêu hủy GameObject khi thực thể hết hạn (<c>IsExpired</c>) hoặc đã được nhặt sạch (<c>Payload.IsEmpty</c>).</item>
    /// </list>
    /// </para>
    /// </summary>
    public sealed class DroppedItemView : MonoBehaviour
    {
        private DroppedItemEntity _entity;
        private Transform _playerTransform;
        private ResourcePackView _resourcePackView;
        private Material _material;
        private MeshFilter _meshFilter;
        private Mesh _cubeMesh;
        private bool _usesAtlasTexture;
        private Rect _blockUvRect;
        private float _phaseOffset;
        private float _flySpeed = 3.5f;

        /// <summary>Thực thể dữ liệu Domain liên kết với View hiển thị này.</summary>
        public DroppedItemEntity Entity => _entity;

        /// <summary>
        /// Khởi tạo đối tượng hiển thị 3D cho vật phẩm rơi.
        /// </summary>
        /// <param name="entity">Thực thể vật phẩm rơi từ Domain.</param>
        /// <param name="playerTransform">Transform của người chơi để tính cự ly lực hút nam châm.</param>
        /// <param name="blockRegistry">Sổ đăng ký khối để tra chỉ số texture (tùy chọn).</param>
        /// <param name="resourcePackView">View quản lý atlas Resource Pack hiện hành (tùy chọn).</param>
        public void Initialize(
            DroppedItemEntity entity,
            Transform playerTransform,
            Minecraft.Domain.Blocks.BlockRegistry blockRegistry = null,
            ResourcePackView resourcePackView = null)
        {
            _entity = entity ?? throw new ArgumentNullException(nameof(entity));
            _playerTransform = playerTransform;
            _resourcePackView = resourcePackView;
            _phaseOffset = UnityEngine.Random.Range(0f, Mathf.PI * 2f);

            transform.position = new Vector3(_entity.Position.X, _entity.Position.Y + 0.15f, _entity.Position.Z);
            transform.localScale = Vector3.one * 0.28f;

            // Tạo hình khối lập phương 3D thu nhỏ đại diện cho vật phẩm
            _meshFilter = gameObject.AddComponent<MeshFilter>();
            GameObject primitive = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _cubeMesh = primitive.GetComponent<MeshFilter>().sharedMesh;
            _meshFilter.sharedMesh = _cubeMesh;
            Destroy(primitive);

            MeshRenderer mr = gameObject.AddComponent<MeshRenderer>();
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            _material = new Material(shader)
            {
                name = $"DroppedItem_{_entity.Payload.Definition.Name}"
            };

            if (_material.HasProperty("_Glossiness")) _material.SetFloat("_Glossiness", 0f);
            if (_material.HasProperty("_Smoothness")) _material.SetFloat("_Smoothness", 0f);

            if (_entity.Payload.Definition is BlockItem blockItem &&
                blockRegistry != null &&
                _resourcePackView != null &&
                blockRegistry.TryGet(blockItem.PlaceBlockId, out Minecraft.Domain.Blocks.BlockType blockType))
            {
                _usesAtlasTexture = true;
                _blockUvRect = ResourcePackView.GetTileUvRect(blockType.SideTextureIndex);
                ApplyAtlasTexture(_resourcePackView.ActiveAtlasTexture);
                _resourcePackView.AtlasTextureChanged += OnAtlasTextureChanged;
            }
            else if (_resourcePackView != null)
            {
                ApplyItemOrFallbackAppearance();
                _resourcePackView.AtlasTextureChanged += OnAtlasTextureChanged;
            }
            else
            {
                Color itemColor = GetColorForItem(_entity.Payload.Definition);
                _material.color = itemColor;
                if (_material.HasProperty("_BaseColor")) _material.SetColor("_BaseColor", itemColor);
            }

            mr.sharedMaterial = _material;
        }

        private void OnAtlasTextureChanged(Texture2D atlas)
        {
            if (_usesAtlasTexture)
            {
                ApplyAtlasTexture(atlas);
            }
            else
            {
                ApplyItemOrFallbackAppearance();
            }
        }

        private void ApplyItemOrFallbackAppearance()
        {
            if (_material == null || _entity == null)
            {
                return;
            }

            Texture2D itemTex = _resourcePackView != null ? _resourcePackView.GetItemTexture(_entity.Payload.Definition.Id) : null;
            if (itemTex != null)
            {
                if (_meshFilter != null) _meshFilter.sharedMesh = ResourcePackView.GetSharedDoubleSidedQuadMesh();
                transform.localScale = new Vector3(0.42f, 0.42f, 1f);
                _material.color = Color.white;
                _material.mainTexture = itemTex;
                _material.mainTextureOffset = Vector2.zero;
                _material.mainTextureScale = Vector2.one;
                if (_material.HasProperty("_BaseColor")) _material.SetColor("_BaseColor", Color.white);
                if (_material.HasProperty("_BaseMap"))
                {
                    _material.SetTexture("_BaseMap", itemTex);
                    _material.SetTextureOffset("_BaseMap", Vector2.zero);
                    _material.SetTextureScale("_BaseMap", Vector2.one);
                }
                if (_material.HasProperty("_AlphaClip")) _material.SetFloat("_AlphaClip", 1f);
                if (_material.HasProperty("_Cutoff")) _material.SetFloat("_Cutoff", 0.4f);
                _material.EnableKeyword("_ALPHATEST_ON");
            }
            else
            {
                if (_meshFilter != null && _cubeMesh != null) _meshFilter.sharedMesh = _cubeMesh;
                transform.localScale = Vector3.one * 0.28f;
                Color itemColor = GetColorForItem(_entity.Payload.Definition);
                _material.mainTexture = null;
                _material.color = itemColor;
                if (_material.HasProperty("_BaseMap")) _material.SetTexture("_BaseMap", null);
                if (_material.HasProperty("_BaseColor")) _material.SetColor("_BaseColor", itemColor);
                if (_material.HasProperty("_AlphaClip")) _material.SetFloat("_AlphaClip", 0f);
                _material.DisableKeyword("_ALPHATEST_ON");
            }
        }

        private void ApplyAtlasTexture(Texture2D atlas)
        {
            if (_material == null || atlas == null)
            {
                return;
            }

            _material.color = Color.white;
            _material.mainTexture = atlas;
            _material.mainTextureOffset = _blockUvRect.position;
            _material.mainTextureScale = _blockUvRect.size;
            if (_material.HasProperty("_BaseColor")) _material.SetColor("_BaseColor", Color.white);
            if (_material.HasProperty("_BaseMap"))
            {
                _material.SetTexture("_BaseMap", atlas);
                _material.SetTextureOffset("_BaseMap", _blockUvRect.position);
                _material.SetTextureScale("_BaseMap", _blockUvRect.size);
            }
        }

        private void OnDestroy()
        {
            if (_resourcePackView != null)
            {
                _resourcePackView.AtlasTextureChanged -= OnAtlasTextureChanged;
            }
        }

        private void Update()
        {
            if (_entity == null || !_entity.IsAlive || _entity.IsExpired || _entity.Payload.IsEmpty)
            {
                Destroy(gameObject);
                return;
            }

            // 1. Tự xoay đều 90°/s quanh trục thẳng đứng Y
            transform.Rotate(Vector3.up, 90f * Time.deltaTime, Space.World);

            // 2. Kiểm tra khoảng cách tới người chơi để hút nam châm
            if (_playerTransform != null)
            {
                Vector3 playerChest = _playerTransform.position + Vector3.up * 0.8f;
                float distance = Vector3.Distance(transform.position, playerChest);

                if (distance <= 2.2f)
                {
                    // Lực hút nam châm: Tăng dần tốc độ khi lao về phía người chơi
                    _flySpeed = Mathf.Min(_flySpeed + 12f * Time.deltaTime, 16f);
                    transform.position = Vector3.MoveTowards(transform.position, playerChest, _flySpeed * Time.deltaTime);

                    // Đồng bộ hóa tọa độ Domain để dịch vụ DeathDropService.CollectNearbyDrops thu nhặt
                    _entity.MoveTo(new System.Numerics.Vector3(transform.position.x, transform.position.y, transform.position.z));
                    return;
                }
            }

            // 3. Nếu chưa vào tầm hút: Nhấp nhô bồng bềnh hình sin trên mặt đất
            _flySpeed = 3.5f;
            float bob = Mathf.Sin((Time.time + _phaseOffset) * 3.2f) * 0.08f;
            Vector3 groundPos = new Vector3(_entity.Position.X, _entity.Position.Y, _entity.Position.Z);
            transform.position = groundPos + new Vector3(0f, bob + 0.18f, 0f);
        }

        private static Color GetColorForItem(Item item)
        {
            if (item == null)
            {
                return Color.white;
            }

            if (item is BlockItem blockItem && blockItem.PlaceBlockId != Domain.Contracts.BlockId.Air)
            {
                return ResourcePackView.GetBlockColor(blockItem.PlaceBlockId);
            }

            switch (item.Id)
            {
                case ItemId.Stick: return new Color(0.58f, 0.42f, 0.22f, 1f);
                case ItemId.WoodenPickaxe:
                case ItemId.WoodenSword:
                case ItemId.WoodenAxe: return new Color(0.62f, 0.46f, 0.26f, 1f);
                case ItemId.StonePickaxe: return new Color(0.55f, 0.55f, 0.55f, 1f);
                case ItemId.IronIngot:
                case ItemId.IronPickaxe: return new Color(0.84f, 0.85f, 0.88f, 1f);
                case ItemId.DiamondPickaxe: return new Color(0.28f, 0.84f, 0.90f, 1f);
                case ItemId.Apple: return new Color(0.85f, 0.16f, 0.16f, 1f);
                case ItemId.RawBeef: return new Color(0.72f, 0.24f, 0.24f, 1f);
                case ItemId.CookedBeef: return new Color(0.48f, 0.26f, 0.18f, 1f);
                default: return new Color(0.80f, 0.80f, 0.80f, 1f);
            }
        }
    }
}
