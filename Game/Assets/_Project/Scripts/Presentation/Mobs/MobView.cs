using System.Collections.Generic;
using UnityEngine;
using Minecraft.Domain.Entities.Mobs;

namespace Minecraft.Presentation.Mobs
{
    /// <summary>
    /// Thành phần hiển thị trực quan 3D kiểu Voxel có texture pixel-art cho sinh vật (Mob View) trong không gian Unity 3D.
    /// <para>
    /// <b>Nguyên lý OOP &amp; Kiến trúc áp dụng (dùng khi vấn đáp):</b>
    /// <list type="bullet">
    ///   <item><b>Mô hình MVC / MVP (Presentation Layer - Tiêu chí 4):</b> <c>MobView</c> chỉ là lớp hiển thị, lắng nghe sự thay đổi của thực thể <see cref="Mob"/> tầng Domain và đồng bộ Transform.</item>
    ///   <item><b>Đa hình (Polymorphism):</b> Gắn kết với lớp cha trừu tượng <see cref="Mob"/>, tự động dựng mô hình khối 3D và áp texture pixel-art đặc trưng cho từng loài (<see cref="Zombie"/>, <see cref="Cow"/>, <see cref="Skeleton"/>).</item>
    /// </list>
    /// </para>
    /// </summary>
    public sealed class MobView : MonoBehaviour
    {
        private static readonly Dictionary<string, Texture2D> TextureCache = new Dictionary<string, Texture2D>();

        private Mob _mobModel;
        private readonly List<Renderer> _partRenderers = new List<Renderer>();
        private readonly List<Transform> _swingLimbs = new List<Transform>();
        private float _hitFlashTimer;
        private int _lastKnownHealth;
        private float _walkPhase;

        /// <summary>Thực thể dữ liệu Domain liên kết với View này.</summary>
        public Mob MobModel => _mobModel;

        /// <summary>
        /// Khởi tạo và liên kết View với đối tượng sinh vật Domain, đồng thời dựng hình khối 3D có texture tương ứng.
        /// </summary>
        public void Initialize(Mob mobModel)
        {
            _mobModel = mobModel;
            if (_mobModel != null)
            {
                _lastKnownHealth = _mobModel.Health.Current;
                transform.position = new Vector3(_mobModel.Position.X, _mobModel.Position.Y, _mobModel.Position.Z);
                BuildVoxelMobVisuals(_mobModel);
            }
        }

        private void BuildVoxelMobVisuals(Mob mob)
        {
            BoxCollider rootCol = gameObject.GetComponent<BoxCollider>();
            if (rootCol == null)
            {
                rootCol = gameObject.AddComponent<BoxCollider>();
            }
            rootCol.center = new Vector3(0f, 0.9f, 0f);
            rootCol.size = new Vector3(0.8f, 1.8f, 0.8f);

            if (mob is Cow)
            {
                // Mô hình Bò 4 chân có texture da bò đốm trắng, mặt bò (mắt + mõm hồng + 2 sừng) và chân có móng
                Texture2D cowHide = GetOrCreateTexture("cow_hide", BuildCowHideTexture);
                Texture2D cowFace = GetOrCreateTexture("cow_face", BuildCowFaceTexture);
                Texture2D cowLeg = GetOrCreateTexture("cow_leg", BuildCowLegTexture);
                Texture2D cowHorn = GetOrCreateTexture("cow_horn", BuildCowHornTexture);

                CreatePart("Body", new Vector3(0f, 0.78f, 0f), new Vector3(0.84f, 0.64f, 1.24f), cowHide);
                CreatePart("Head", new Vector3(0f, 1.02f, 0.74f), new Vector3(0.54f, 0.54f, 0.50f), cowFace);
                CreatePart("HornL", new Vector3(-0.22f, 1.32f, 0.70f), new Vector3(0.10f, 0.20f, 0.10f), cowHorn);
                CreatePart("HornR", new Vector3(0.22f, 1.32f, 0.70f), new Vector3(0.10f, 0.20f, 0.10f), cowHorn);
                _swingLimbs.Add(CreatePart("LegFL", new Vector3(-0.26f, 0.25f, 0.42f), new Vector3(0.24f, 0.50f, 0.24f), cowLeg));
                _swingLimbs.Add(CreatePart("LegFR", new Vector3(0.26f, 0.25f, 0.42f), new Vector3(0.24f, 0.50f, 0.24f), cowLeg));
                _swingLimbs.Add(CreatePart("LegBL", new Vector3(-0.26f, 0.25f, -0.42f), new Vector3(0.24f, 0.50f, 0.24f), cowLeg));
                _swingLimbs.Add(CreatePart("LegBR", new Vector3(0.26f, 0.25f, -0.42f), new Vector3(0.24f, 0.50f, 0.24f), cowLeg));
            }
            else if (mob is Skeleton)
            {
                // Mô hình Skeleton xương trắng có hốc mắt đen, xương sườn và tay/chân xương
                Texture2D skelFace = GetOrCreateTexture("skel_face", BuildSkeletonFaceTexture);
                Texture2D skelBody = GetOrCreateTexture("skel_body", BuildSkeletonBodyTexture);
                Texture2D skelBone = GetOrCreateTexture("skel_bone", BuildSkeletonBoneTexture);

                CreatePart("Head", new Vector3(0f, 1.55f, 0f), new Vector3(0.50f, 0.50f, 0.50f), skelFace);
                CreatePart("Body", new Vector3(0f, 1.00f, 0f), new Vector3(0.46f, 0.65f, 0.24f), skelBody);
                CreatePart("ArmL", new Vector3(-0.34f, 1.16f, 0.30f), new Vector3(0.16f, 0.18f, 0.65f), skelBone);
                CreatePart("ArmR", new Vector3(0.34f, 1.16f, 0.30f), new Vector3(0.16f, 0.18f, 0.65f), skelBone);
                _swingLimbs.Add(CreatePart("LegL", new Vector3(-0.14f, 0.35f, 0f), new Vector3(0.16f, 0.70f, 0.16f), skelBone));
                _swingLimbs.Add(CreatePart("LegR", new Vector3(0.14f, 0.35f, 0f), new Vector3(0.16f, 0.70f, 0.16f), skelBone));
            }
            else
            {
                // Mô hình Zombie cổ điển: mặt xanh pixel (mắt đen + miệng), áo xanh ngọc rách, quần chàm
                Texture2D zombieFace = GetOrCreateTexture("zombie_face", BuildZombieFaceTexture);
                Texture2D zombieShirt = GetOrCreateTexture("zombie_shirt", BuildZombieShirtTexture);
                Texture2D zombieArm = GetOrCreateTexture("zombie_arm", BuildZombieArmTexture);
                Texture2D zombiePants = GetOrCreateTexture("zombie_pants", BuildZombiePantsTexture);

                CreatePart("Head", new Vector3(0f, 1.56f, 0f), new Vector3(0.52f, 0.52f, 0.52f), zombieFace);
                CreatePart("Body", new Vector3(0f, 1.00f, 0f), new Vector3(0.52f, 0.66f, 0.28f), zombieShirt);
                CreatePart("ArmL", new Vector3(-0.38f, 1.18f, 0.32f), new Vector3(0.22f, 0.22f, 0.68f), zombieArm);
                CreatePart("ArmR", new Vector3(0.38f, 1.18f, 0.32f), new Vector3(0.22f, 0.22f, 0.68f), zombieArm);
                _swingLimbs.Add(CreatePart("LegL", new Vector3(-0.14f, 0.35f, 0f), new Vector3(0.22f, 0.70f, 0.24f), zombiePants));
                _swingLimbs.Add(CreatePart("LegR", new Vector3(0.14f, 0.35f, 0f), new Vector3(0.22f, 0.70f, 0.24f), zombiePants));
            }
        }

        private Transform CreatePart(string partName, Vector3 localPos, Vector3 scale, Texture2D texture)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = partName;
            part.transform.SetParent(transform, worldPositionStays: false);
            part.transform.localPosition = localPos;
            part.transform.localScale = scale;

            Collider col = part.GetComponent<Collider>();
            if (col != null)
            {
                Destroy(col);
            }

            Renderer r = part.GetComponent<Renderer>();
            if (r != null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                Material mat = new Material(shader) { color = Color.white };
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
                if (texture != null)
                {
                    mat.mainTexture = texture;
                    if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", texture);
                }
                if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0f);
                if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0f);
                r.sharedMaterial = mat;
                _partRenderers.Add(r);
            }

            return part.transform;
        }

        private void Update()
        {
            if (_mobModel == null)
            {
                return;
            }

            if (!_mobModel.IsAlive)
            {
                Destroy(gameObject);
                return;
            }

            // Nháy đỏ khi nhận sát thương
            if (_mobModel.Health.Current < _lastKnownHealth)
            {
                _lastKnownHealth = _mobModel.Health.Current;
                _hitFlashTimer = 0.22f;
                SetPartsTint(new Color(1f, 0.25f, 0.25f));
            }

            if (_hitFlashTimer > 0f)
            {
                _hitFlashTimer -= Time.deltaTime;
                if (_hitFlashTimer <= 0f)
                {
                    SetPartsTint(Color.white);
                }
            }

            // Cập nhật vị trí, hướng nhìn và hoạt ảnh bước chân
            Vector3 targetPos = new Vector3(_mobModel.Position.X, _mobModel.Position.Y, _mobModel.Position.Z);
            Vector3 moveDelta = targetPos - transform.position;
            moveDelta.y = 0f;
            float speedSq = moveDelta.sqrMagnitude;
            if (speedSq > 0.0005f)
            {
                Quaternion targetRot = Quaternion.LookRotation(moveDelta.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 8f);
                _walkPhase += Time.deltaTime * 9f;
                float swing = Mathf.Sin(_walkPhase) * 24f;
                for (int i = 0; i < _swingLimbs.Count; i++)
                {
                    if (_swingLimbs[i] != null)
                    {
                        float dir = (i % 2 == 0) ? 1f : -1f;
                        _swingLimbs[i].localRotation = Quaternion.Euler(swing * dir, 0f, 0f);
                    }
                }
            }
            else
            {
                for (int i = 0; i < _swingLimbs.Count; i++)
                {
                    if (_swingLimbs[i] != null)
                    {
                        _swingLimbs[i].localRotation = Quaternion.Slerp(_swingLimbs[i].localRotation, Quaternion.identity, Time.deltaTime * 8f);
                    }
                }
            }

            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * 10f);
        }

        private void SetPartsTint(Color tint)
        {
            for (int i = 0; i < _partRenderers.Count; i++)
            {
                if (_partRenderers[i] != null && _partRenderers[i].sharedMaterial != null)
                {
                    Material mat = _partRenderers[i].sharedMaterial;
                    mat.color = tint;
                    if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", tint);
                }
            }
        }

        // --- Bộ sinh Texture Pixel-Art 16x16 chuẩn phong cách Minecraft (cached, FilterMode.Point) ---

        private static Texture2D GetOrCreateTexture(string key, System.Func<Texture2D> factory)
        {
            if (TextureCache.TryGetValue(key, out Texture2D existing) && existing != null)
            {
                return existing;
            }

            Texture2D tex = factory();
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply(updateMipmaps: false, makeNoLongerReadable: false);
            TextureCache[key] = tex;
            return tex;
        }

        private static Texture2D CreateNoisyBase(Color32 c1, Color32 c2, Color32 c3, int seed)
        {
            var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            for (int y = 0; y < 16; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    int h = ((x * 73856093) ^ (y * 19349663) ^ (seed * 83492791)) & 7;
                    Color32 col = h < 3 ? c1 : (h < 6 ? c2 : c3);
                    tex.SetPixel(x, y, col);
                }
            }
            return tex;
        }

        private static void FillRect(Texture2D tex, int x0, int y0, int w, int h, Color32 color)
        {
            for (int y = y0; y < y0 + h && y < tex.height; y++)
            {
                for (int x = x0; x < x0 + w && x < tex.width; x++)
                {
                    if (x >= 0 && y >= 0) tex.SetPixel(x, y, color);
                }
            }
        }

        private static Texture2D BuildZombieFaceTexture()
        {
            Texture2D tex = CreateNoisyBase(
                new Color32(74, 126, 62, 255),
                new Color32(84, 140, 70, 255),
                new Color32(62, 108, 52, 255), 11);
            // Tóc đậm viền trên
            FillRect(tex, 0, 13, 16, 3, new Color32(46, 82, 40, 255));
            // Hai mắt đen sâu đặc trưng Zombie
            FillRect(tex, 2, 8, 4, 2, new Color32(18, 26, 18, 255));
            FillRect(tex, 10, 8, 4, 2, new Color32(18, 26, 18, 255));
            // Mũi & miệng
            FillRect(tex, 6, 6, 4, 2, new Color32(52, 92, 46, 255));
            FillRect(tex, 5, 3, 6, 2, new Color32(36, 64, 34, 255));
            return tex;
        }

        private static Texture2D BuildZombieShirtTexture()
        {
            Texture2D tex = CreateNoisyBase(
                new Color32(34, 134, 152, 255),
                new Color32(42, 148, 166, 255),
                new Color32(28, 114, 132, 255), 23);
            // Cổ áo chữ V lộ da xanh
            FillRect(tex, 6, 13, 4, 3, new Color32(74, 126, 62, 255));
            FillRect(tex, 7, 12, 2, 1, new Color32(62, 108, 52, 255));
            // Vết rách áo
            FillRect(tex, 2, 3, 3, 2, new Color32(56, 98, 50, 255));
            return tex;
        }

        private static Texture2D BuildZombieArmTexture()
        {
            Texture2D tex = CreateNoisyBase(
                new Color32(74, 126, 62, 255),
                new Color32(84, 140, 70, 255),
                new Color32(62, 108, 52, 255), 37);
            // Tay áo xanh ngọc phần vai
            FillRect(tex, 0, 11, 16, 5, new Color32(34, 134, 152, 255));
            return tex;
        }

        private static Texture2D BuildZombiePantsTexture()
        {
            Texture2D tex = CreateNoisyBase(
                new Color32(56, 48, 118, 255),
                new Color32(64, 56, 132, 255),
                new Color32(46, 40, 102, 255), 41);
            // Giày xám đậm ở đáy chân
            FillRect(tex, 0, 0, 16, 3, new Color32(52, 52, 58, 255));
            return tex;
        }

        private static Texture2D BuildCowHideTexture()
        {
            Texture2D tex = CreateNoisyBase(
                new Color32(78, 52, 36, 255),
                new Color32(92, 62, 42, 255),
                new Color32(66, 44, 30, 255), 53);
            // Đốm trắng kem kiểu bò Minecraft
            Color32 cream = new Color32(228, 224, 214, 255);
            FillRect(tex, 2, 9, 5, 5, cream);
            FillRect(tex, 9, 3, 5, 6, cream);
            FillRect(tex, 1, 2, 3, 3, cream);
            return tex;
        }

        private static Texture2D BuildCowFaceTexture()
        {
            Texture2D tex = CreateNoisyBase(
                new Color32(84, 56, 38, 255),
                new Color32(96, 66, 46, 255),
                new Color32(72, 48, 32, 255), 59);
            // Vệt trắng trán bò
            FillRect(tex, 6, 10, 4, 5, new Color32(228, 224, 214, 255));
            // Mắt bò trắng + đồng tử đen
            FillRect(tex, 2, 9, 3, 2, new Color32(240, 240, 240, 255));
            FillRect(tex, 3, 9, 2, 2, new Color32(22, 22, 24, 255));
            FillRect(tex, 11, 9, 3, 2, new Color32(240, 240, 240, 255));
            FillRect(tex, 11, 9, 2, 2, new Color32(22, 22, 24, 255));
            // Mõm bò hồng kem + 2 lỗ mũi
            FillRect(tex, 3, 2, 10, 5, new Color32(216, 178, 168, 255));
            FillRect(tex, 5, 4, 2, 2, new Color32(86, 62, 58, 255));
            FillRect(tex, 9, 4, 2, 2, new Color32(86, 62, 58, 255));
            return tex;
        }

        private static Texture2D BuildCowLegTexture()
        {
            Texture2D tex = CreateNoisyBase(
                new Color32(74, 50, 34, 255),
                new Color32(86, 58, 40, 255),
                new Color32(64, 42, 28, 255), 67);
            FillRect(tex, 0, 0, 16, 3, new Color32(42, 34, 30, 255));
            return tex;
        }

        private static Texture2D BuildCowHornTexture()
        {
            return CreateNoisyBase(
                new Color32(190, 186, 176, 255),
                new Color32(170, 166, 156, 255),
                new Color32(204, 200, 190, 255), 71);
        }

        private static Texture2D BuildSkeletonFaceTexture()
        {
            Texture2D tex = CreateNoisyBase(
                new Color32(212, 212, 206, 255),
                new Color32(198, 198, 192, 255),
                new Color32(224, 224, 218, 255), 79);
            FillRect(tex, 2, 8, 4, 3, new Color32(34, 34, 38, 255));
            FillRect(tex, 10, 8, 4, 3, new Color32(34, 34, 38, 255));
            FillRect(tex, 7, 6, 2, 2, new Color32(72, 72, 78, 255));
            FillRect(tex, 4, 3, 8, 2, new Color32(42, 42, 46, 255));
            return tex;
        }

        private static Texture2D BuildSkeletonBodyTexture()
        {
            Texture2D tex = CreateNoisyBase(
                new Color32(192, 192, 186, 255),
                new Color32(176, 176, 170, 255),
                new Color32(206, 206, 200, 255), 83);
            // Xương sườn đen xen kẽ
            for (int y = 3; y <= 11; y += 3)
            {
                FillRect(tex, 2, y, 5, 1, new Color32(62, 62, 66, 255));
                FillRect(tex, 9, y, 5, 1, new Color32(62, 62, 66, 255));
            }
            return tex;
        }

        private static Texture2D BuildSkeletonBoneTexture()
        {
            return CreateNoisyBase(
                new Color32(208, 208, 202, 255),
                new Color32(192, 192, 186, 255),
                new Color32(220, 220, 214, 255), 89);
        }
    }
}
