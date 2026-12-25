# Minecraft Voxel Survival & Creative — Bài Tập Lớn OOP (MI4090 • Nhóm 103) `v1.9.9`

Dự án game thế giới Voxel kiểu Minecraft (hỗ trợ đầy đủ **Menu Đa Thế giới**, **4 Độ khó `Peaceful–Hard`**, **3 Chế độ chơi `Survival` / `Creative` / `Adventure`**, **Phá khối chuẩn Minecraft 1.8**, **Chế tạo 2×2 / Bàn 3×3**, **Lò nung**, **Trứng sinh quái** & **Mob Pixel-Art 16×16**) xây dựng bằng **C# trên Unity 6**, thiết kế theo **Clean Architecture 4 Assembly** (`Domain` / `Application` / `Infrastructure` / `Presentation`) bám sát **20/20 tiêu chí Barem [S2]**.

- **Nhóm thực hiện:** Nhóm 103 — **Ngô Ngọc Thái** (`202418984`, Phân hệ A: Thế giới & Hạ tầng) & **Trần Vũ Anh** (`202418840`, Phân hệ B: Người chơi, Chế tạo & Sinh tồn).

---

## 📦 Tải Bản Chạy & Mã Nguồn Đóng Gói (GitHub Releases)

👉 **Tải trực tiếp tại trang phát hành:** [GitHub Releases — `v1.9.2`](https://github.com/Vart1209/BTL-OOP-Minecraft-C--Unity/releases/tag/v1.9.2)

| Gói tải về | Mô tả | Cách chạy |
| :--- | :--- | :--- |
| **`ProjectMinecraftOPP_macOS.app.zip`** | Bản thực thi **macOS (`.app`)** đã đóng gói đầy đủ `StreamingAssets` (`HyperRealistic`, `OptimumRealism_64x`, `config.json`) | Giải nén → mở `ProjectMinecraftOPP.app` *(nếu macOS chặn Gatekeeper: chuột phải → Open)* |
| **`ProjectMinecraftOPP_Windows.zip`** | Bản thực thi **Windows 64-bit (`.exe`)** đã đóng gói đầy đủ `StreamingAssets` và thư mục data | Giải nén cả thư mục → chạy `ProjectMinecraftOPP.exe` |
| **`Minecraft_Voxel_OOP_Source_v1.9.2.zip`** | **1 thư mục mã nguồn sạch** (`Game/`, `docs/`, `README.md`, `CHANGELOG.md`, không dính `Library/`/`Temp/`) | Giải nén → mở thư mục `Game` bằng **Unity Hub (Unity 6)** |

---

## 📊 Thống kê Tổng quan Dự án (`v1.9.9`)

| Hạng mục | Chỉ số Đạt được | Yêu cầu Barem [S2] |
| :--- | :--- | :--- |
| **Kiến trúc Phân tầng (`.asmdef`)** | **4 tầng độc lập** (`Domain` & `Application` bật `noEngineReferences: true`, 0 `using UnityEngine`) | $\ge 3$ tầng (TC 8) |
| **Tổng số file mã nguồn C#** | **95 tệp `.cs`** (`Domain` 64, `Application` 12, `Infrastructure` 4, `Presentation` 15) + **18 tệp kiểm thử** | Mỗi lớp 1 tệp riêng |
| **Số lượng Use Case** | **12 Use Cases** (6 UC Phân hệ A + 6 UC Phân hệ B) | $\ge 8$ Use Cases (TC 1) |
| **Nội dung trong game** | **41 loại khối** (ngoài `Air`), **96 vật phẩm**, **92 mục công thức** (**41 trong sổ + 51 theo hình 2×2/3×3**), **8 công thức Lò nung**, **4 độ khó**, **2 Trứng sinh Mob** | $\ge 15$ lớp (TC 2) |
| **Quy tắc nghiệp vụ** | **17 quy tắc (R1–R17)** + công thức phá khối chuẩn **Minecraft 1.8 Wiki** | $\ge 8$ quy tắc (TC 3) |
| **Design Patterns áp dụng** | **5 Patterns**: Strategy, Observer, State, Factory, Repository (**0 Singleton**) | $\ge 3$ Patterns (TC 9–12) |
| **Kiểm thử tự động (NUnit)** | **117 ca EditMode** | $\ge 20$ Test Cases (TC 18) |

---

## 🗺️ Sơ đồ UML Tương tác & Tài liệu Dự án

- 🌐 **Sơ đồ UML Tổng thể Tương tác (HTML — kéo thả, zoom, lọc Phân hệ A/B, lọc 5 Design Pattern, xuất SVG):**
  [`docs/uml/So_Do_UML_Tong_The_v1.5.3.html`](docs/uml/So_Do_UML_Tong_The_v1.5.3.html) *(tải về hoặc mở trực tiếp bằng trình duyệt)*
- 📐 **Sơ đồ Use Case & Đặc tả 12 Use Case:** [`docs/uml/use-case-diagram.md`](docs/uml/use-case-diagram.md)
- 🏗️ **Sơ đồ Lớp UML & 5 Mối quan hệ OOP:** [`docs/uml/class-diagram.md`](docs/uml/class-diagram.md)
- 🔄 **Bộ 4 Sơ đồ Tuần tự (Sequence Diagrams A1, A2, B1, B2):** [`docs/uml/sequence-diagrams.md`](docs/uml/sequence-diagrams.md)
- 🛡️ **Cẩm nang Bảo vệ & Ánh xạ 20 Tiêu chí:** [`docs/defense-guide.md`](docs/defense-guide.md)
- 📝 **Nhật ký Phiên bản Tự động (`v0.1.0` → `v1.9.9`):** [`CHANGELOG.md`](CHANGELOG.md)
- 📋 **Barem chấm điểm:** [`Barem cham diem/Checklist_BTL_LTHDT_v2.xlsx`](Barem%20cham%20diem/Checklist_BTL_LTHDT_v2.xlsx)

---

## 🚀 Hướng dẫn Mở Mã nguồn & Chạy trong Unity 6

1. Mở **Unity Hub** → **Add project from disk** → chọn thư mục **`Game`** (khuyến nghị **Unity 6 `6000.6.x`**).
2. Mở Scene `Assets/_Project/Scenes/Game.unity` (hoặc vào menu **`Minecraft OOP → 1. Auto-Setup Playable Game Scene`** để tự động nối toàn bộ Dependency Injection vào `GameBootstrap`).
3. Nhấn **Play (▶)** — **Menu Chính** sẽ hiện lên cho phép **Tạo thế giới mới** (tùy chọn Seed ngẫu nhiên, GameMode, 4 Độ khó), **Tải / Xóa thế giới đã lưu** hoặc **Chơi nhanh (Seed gốc `20261107`)**.

---

## 🎮 Phím tắt & Tính năng Chính

| Phím / Thao tác | Chức năng trong Game |
| :--- | :--- |
| **`W, A, S, D` + `Chuột`** | Di chuyển góc nhìn thứ nhất (`Space`: Nhảy / Bay ở Creative; `Left Shift`: Hạ độ cao) |
| **`Giữ Chuột trái (LMB)`** | Đánh Mob (có i-frame 1s, nháy đỏ) hoặc **Giữ để đào khối** theo thời gian & tier chuẩn **Minecraft 1.8** (thanh tiến độ dưới tâm ngắm) |
| **`Chuột phải (RMB)`** | Ăn thức ăn / Dùng **Trứng sinh quái** (`Zombie`, `Cow`) / Mở **Bàn chế tạo 3×3** hoặc **Lò nung** / Đặt khối |
| **`Phím 1 .. 9` / `Con lăn`** | Chọn ô trên thanh Hotbar |
| **`E` hoặc `Tab`** | Mở **Túi đồ 36 ô** + lưới chế tạo **2×2** (kéo thả chia đều, chuột phải thả 1, Shift+click chuyển nhanh; Creative có Kho sáng tạo) |
| **`C`** | Mở **Sổ công thức** (tra cứu công thức; chế tạo 3×3 bắt buộc đặt & chuột phải vào **Crafting Table**) |
| **`Esc`** | Mở **Menu Tạm dừng**: Tiếp tục, đổi **Độ khó** trực tiếp (`Peaceful`/`Easy`/`Normal`/`Hard`), Lưu thế giới, Lưu & Về Menu chính |
| **`F1` / `F2` / `F5` / `F9`** | Đổi GameMode (`Survival → Creative → Adventure`) / Đổi Resource Pack (`HyperRealistic → OptimumRealism_64x → default`) / Lưu nhanh / Tải nhanh |

---

### Tách khối nguyên liệu

Đặt một khối vào ô bất kỳ trên lưới 2×2 hoặc bàn 3×3 và để trống các ô khác. Mỗi lần nhận cần đủ chỗ cho cả 9 vật phẩm. Mỗi công thức dưới đây có một mục trong sổ (`C`) và một mẫu trên lưới.

| Khối đầu vào | Thành phẩm |
| --- | --- |
| 1 khối sắt | 9 thỏi sắt |
| 1 khối vàng | 9 thỏi vàng |
| 1 khối kim cương | 9 viên kim cương |
| 1 khối ngọc lục bảo | 9 viên ngọc lục bảo |
| 1 khối than | 9 viên than |

---

## 🧪 Kiểm thử tự động (Unity EditMode)

Toàn bộ **117 ca kiểm thử** nằm trong **18 tệp NUnit** tại [`Game/Assets/_Project/Tests/EditMode/`](Game/Assets/_Project/Tests/EditMode/):

| Nhóm kiểm thử | Số tệp | Số ca | Phạm vi kiểm chứng |
| :--- | :---: | :---: | :--- |
| **1. Thế giới, Voxel & Phá khối (Phân hệ A)** | 4 | **30** | `DomainContractsTests`, `WorldDomainTests`, `VoxelInteractionTests`, `TieredMiningAndDurabilityApplicationTests` |
| **2. Lưu/Tải, Cấu hình & Môi trường (Phân hệ A)** | 4 | **15** | `PersistenceTests`, `ResourcePackTests`, `ConfigLoaderTests`, `DayNightCycleTests` |
| **3. Túi đồ, Chế tạo 2×2/3×3 & Lò nung (Phân hệ B)** | 5 | **43** | `CraftingGridTests` (16), `SurvivalAndCraftingTests` (8), `BagTransferTests` (6 + 4 `[TestCase]`), `InventoryAndItemsTests` (6), `ToolDurabilityAndTierDomainTests` (3) |
| **4. Mob, Chiến đấu, Độ khó & GameMode (Phân hệ B)** | 5 | **29** | `MobCombatAndGameModeServiceTests` (11), `MobHierarchyTests` (5), `MobSpawnerTests` (5), `DeathDropAndAtmosphereTests` (5), `GameModeTests` (3) |
| **Tổng cộng** | **18** | **117** | 5 ca tách khối mới so với v1.9.4 |

- **Cách chạy:** Trong Unity Editor chọn **Window → General → Test Runner → EditMode → Run All**.

---

## 🗂️ Cấu trúc Thư mục

```text
MINECRAFT/
├── README.md                                 # Hướng dẫn cài đặt, tải bản chạy, điều khiển & tổng quan
├── CHANGELOG.md                              # Nhật ký phiên bản tự động (v0.1.0 -> v1.9.9)
├── AGENTS.md                                 # Quy tắc kiến trúc OOP & quy chuẩn nhóm
├── docs/
│   ├── defense-guide.md                      # Cẩm nang bảo vệ & ánh xạ 20 tiêu chí
│   └── uml/
│       ├── So_Do_UML_Tong_The_v1.5.3.html    # Sơ đồ UML tổng thể tương tác (HTML offline)
│       ├── use-case-diagram.md               # Sơ đồ Use Case & đặc tả 12 UC
│       ├── class-diagram.md                  # Sơ đồ Lớp UML
│       └── sequence-diagrams.md              # 4 Sơ đồ Tuần tự (A1, A2, B1, B2)
└── Game/                                     # Unity 6 Project
    └── Assets/
        ├── _Project/
        │   ├── Scripts/
        │   │   ├── Domain/                   # 64 tệp C# thuần (noEngineReferences: true)
        │   │   ├── Application/              # 12 tệp Services (noEngineReferences: true)
        │   │   ├── Infrastructure/           # 4 tệp JSON Save/Load, Config, ResourcePack
        │   │   └── Presentation/             # 15 tệp Views, Controllers, Menu, Bootstrap
        │   ├── Scenes/                       # Game.unity & các Scene sandbox
        │   └── Tests/EditMode/               # 18 tệp NUnit (117 ca)
        └── StreamingAssets/
            ├── config.json
            └── ResourcePacks/                # HyperRealistic (mặc định) & OptimumRealism_64x
```

---

## 📜 Ghi nhận Tài nguyên
- Các gói tài nguyên mẫu (`HyperRealistic/`, `OptimumRealism_64x/`) được tích hợp phục vụ mục đích học tập cho học phần **Lập trình Hướng Đối tượng (MI4090 — ĐHBK Hà Nội)**.
