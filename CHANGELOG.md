# Nhật ký Phiên bản (Changelog)

Tất cả các thay đổi của dự án được AI và các thành viên ghi nhận tự động tại đây theo quy tắc trong [`AGENTS.md`](file:///Users/admin/Documents/CodeProJect/MINECRAFT/AGENTS.md).
Định dạng đánh số phiên bản: **Semantic Versioning (`vMAJOR.MINOR.PATCH`)**.

---

## [v1.9.9] - 2026-12-25 21:58 (+07:00) — Tách 1 khối than thành 9 viên than
- **Loại cập nhật:** Patch
- **Phân hệ:** Survival (B)
- **Thêm mới (Added):**
  - `Game/Assets/_Project/Scripts/Domain/Crafting/RecipeBook.cs` — đăng ký `unpack_coal_block` cho sổ tra cứu và lưới 2×2, 3×3.
  - `Game/Assets/_Project/Tests/EditMode/CraftingGridTests.cs` — kiểm tra mục trong sổ, xem trước ở lưới 2×2 và nhận trên bàn khi túi còn chỗ cho 8 hoặc 9 viên than.
- **Chỉnh sửa (Changed):**
  - `README.md`, `Game/Assets/_Project/Scripts/Presentation/UI/MainMenuView.cs`, `Game/ProjectSettings/ProjectSettings.asset` — đồng bộ phiên bản, thống kê và hướng dẫn sử dụng.
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - `RecipeBook` dùng lại `AddBlockUnpackingRecipe` để sổ và lưới cùng trả về 9 viên than. `CraftingService` kiểm tra sức chứa trước khi trừ khối.

---

## [v1.9.8] - 2026-12-25 21:58 (+07:00) — Tách 1 khối ngọc lục bảo thành 9 viên ngọc lục bảo
- **Loại cập nhật:** Patch
- **Phân hệ:** Survival (B)
- **Thêm mới (Added):**
  - `Game/Assets/_Project/Scripts/Domain/Crafting/RecipeBook.cs` — đăng ký `unpack_emerald_block` cho sổ tra cứu và lưới 2×2, 3×3.
  - `Game/Assets/_Project/Tests/EditMode/CraftingGridTests.cs` — kiểm tra mục trong sổ, xem trước ở lưới 2×2 và nhận trên bàn khi túi còn chỗ cho 8 hoặc 9 viên ngọc lục bảo.
- **Chỉnh sửa (Changed):**
  - `README.md`, `Game/Assets/_Project/Scripts/Presentation/UI/MainMenuView.cs`, `Game/ProjectSettings/ProjectSettings.asset` — đồng bộ phiên bản, thống kê và hướng dẫn sử dụng.
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - `RecipeBook` dùng lại `AddBlockUnpackingRecipe` để sổ và lưới cùng trả về 9 viên ngọc lục bảo. `CraftingService` kiểm tra sức chứa trước khi trừ khối.

---

## [v1.9.7] - 2026-12-25 21:58 (+07:00) — Tách 1 khối kim cương thành 9 viên kim cương
- **Loại cập nhật:** Patch
- **Phân hệ:** Survival (B)
- **Thêm mới (Added):**
  - `Game/Assets/_Project/Scripts/Domain/Crafting/RecipeBook.cs` — đăng ký `unpack_diamond_block` cho sổ tra cứu và lưới 2×2, 3×3.
  - `Game/Assets/_Project/Tests/EditMode/CraftingGridTests.cs` — kiểm tra mục trong sổ, xem trước ở lưới 2×2 và nhận trên bàn khi túi còn chỗ cho 8 hoặc 9 viên kim cương.
- **Chỉnh sửa (Changed):**
  - `README.md`, `Game/Assets/_Project/Scripts/Presentation/UI/MainMenuView.cs`, `Game/ProjectSettings/ProjectSettings.asset` — đồng bộ phiên bản, thống kê và hướng dẫn sử dụng.
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - `RecipeBook` dùng lại `AddBlockUnpackingRecipe` để sổ và lưới cùng trả về 9 viên kim cương. `CraftingService` kiểm tra sức chứa trước khi trừ khối.

---

## [v1.9.6] - 2026-12-25 21:58 (+07:00) — Tách 1 khối vàng thành 9 thỏi vàng
- **Loại cập nhật:** Patch
- **Phân hệ:** Survival (B)
- **Thêm mới (Added):**
  - `Game/Assets/_Project/Scripts/Domain/Crafting/RecipeBook.cs` — đăng ký `unpack_gold_block` cho sổ tra cứu và lưới 2×2, 3×3.
  - `Game/Assets/_Project/Tests/EditMode/CraftingGridTests.cs` — kiểm tra mục trong sổ, xem trước ở lưới 2×2 và nhận trên bàn khi túi còn chỗ cho 8 hoặc 9 thỏi vàng.
- **Chỉnh sửa (Changed):**
  - `README.md`, `Game/Assets/_Project/Scripts/Presentation/UI/MainMenuView.cs`, `Game/ProjectSettings/ProjectSettings.asset` — đồng bộ phiên bản, thống kê và hướng dẫn sử dụng.
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - `RecipeBook` dùng lại `AddBlockUnpackingRecipe` để sổ và lưới cùng trả về 9 thỏi vàng. `CraftingService` kiểm tra sức chứa trước khi trừ khối.

---

## [v1.9.5] - 2026-12-25 21:58 (+07:00) — Tách 1 khối sắt thành 9 thỏi sắt
- **Loại cập nhật:** Patch
- **Phân hệ:** Survival (B)
- **Thêm mới (Added):**
  - `Game/Assets/_Project/Scripts/Domain/Crafting/RecipeBook.cs` — đăng ký `unpack_iron_block` cho sổ tra cứu và lưới 2×2, 3×3.
  - `Game/Assets/_Project/Tests/EditMode/CraftingGridTests.cs` — kiểm tra mục trong sổ, xem trước ở lưới 2×2 và nhận trên bàn khi túi còn chỗ cho 8 hoặc 9 thỏi sắt.
- **Chỉnh sửa (Changed):**
  - `README.md`, `Game/Assets/_Project/Scripts/Presentation/UI/MainMenuView.cs`, `Game/ProjectSettings/ProjectSettings.asset` — đồng bộ phiên bản, thống kê và hướng dẫn sử dụng.
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - `RecipeBook` đóng gói hai cách đăng ký trong `AddBlockUnpackingRecipe` để sổ và lưới cùng trả về 9 thỏi sắt. `CraftingService` kiểm tra sức chứa trước khi trừ khối.

---

## [v1.9.4] - 2026-12-25 19:58 (+07:00) — Đồng bộ tuyệt đối số liệu, cấu hình build & tài liệu với Báo cáo Overleaf (`OOP-2026`)
- **Loại cập nhật:** Patch
- **Phân hệ:** Shared/Setup & Presentation
- **Thêm mới (Added):**
  - Không
- **Chỉnh sửa (Changed):**
  - `README.md` — Sửa phân nhóm 112 Unit Test phân hệ B từ `34 / 33` thành **`38 / 29`** (đếm đủ 4 `[TestCase]` vào `BagTransferTests`), cập nhật số công thức chế tạo (**82**: 36 danh sách + 46 theo hình + 8 công thức Lò nung), 17 quy tắc (`R1–R17`) và xác nhận gói `ProjectMinecraftOPP_Windows.zip` đã phát hành trên GitHub Release `v1.9.2`.
  - `Game/Assets/_Project/Scripts/Presentation/UI/MainMenuView.cs` — Cập nhật phụ đề Menu Chính từ `"v1.9.2 • ... • 81 Công thức"` thành **`"v1.9.4 • 41 Khối • 96 Vật phẩm • 82 Công thức • HyperRealistic"`**.
  - `Game/Assets/_Project/Tests/EditMode/MobCombatAndGameModeServiceTests.cs` & `CHANGELOG.md` (`v1.8.0`) — Chỉnh chú thích hệ số sát thương độ khó `Hard` từ `1.5×` sang **`1.67×`** cho khớp đúng `GameDifficulty.cs` (`1.67f`).
  - `Game/ProjectSettings/EditorBuildSettings.asset` & `ProjectSettings.asset` — Đưa cấu hình cảnh `Assets/_Project/Scenes/Game.unity` lên Git và đồng bộ `bundleVersion` từ `1.5.3` lên **`1.9.4`**.
- **Xóa bỏ (Removed):**
  - Không
- **Kiểm thử:**
  - `dotnet build VerifyAll.csproj`: **0 Error(s)**.
  - `dotnet test RunTests.csproj`: **112/112 Passed, 0 Failed (264 ms)**.
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Đồng bộ chặt chẽ giữa mã nguồn, cấu hình đóng gói Unity (`EditorBuildSettings.asset`, `ProjectSettings.asset`), tài liệu (`README.md`, `CHANGELOG.md`) và báo cáo học thuật giúp mọi chỉ số có thể kiểm chứng 1–1 trực tiếp tại commit mới nhất.

---

## [v1.9.3] - 2026-12-22 07:35 (+07:00) — Đẩy Sơ đồ UML HTML tương tác, viết lại `README.md` chuẩn `v1.9.2` & Đóng gói phát hành GitHub Release
- **Loại cập nhật:** Patch
- **Phân hệ:** Shared/Setup
- **Thêm mới (Added):**
  - `docs/uml/So_Do_UML_Tong_The_v1.5.3.html` — Đẩy sơ đồ UML tổng thể dạng HTML tương tác (kéo thả, zoom, lọc Phân hệ A/B, lọc 5 Design Pattern, xuất SVG) lên kho lưu trữ GitHub.
- **Chỉnh sửa (Changed):**
  - `README.md` — Viết lại toàn bộ theo mốc `v1.9.2` (95 tệp C#, 41 Block, 96 Item, 46 công thức theo hình, 8 công thức Lò nung, 4 Độ khó, Menu Đa Thế giới, 112/112 Unit Tests, link Sơ đồ UML HTML và link tải bản đóng gói `.app` / `.exe` / mã nguồn sạch trên GitHub Releases).
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Đóng gói tài nguyên thực thi (`.app` / `.zip` mã nguồn sạch không chứa `Library/`/`Temp/`) qua **GitHub Releases** giúp repository Git nhẹ, đúng chuẩn công nghiệp và tránh vượt giới hạn 100 MB/file của Git.

---

## [v1.9.2] - 2026-12-22 06:32 (+07:00) — Tự động phóng to (HiDPI / Retina Scaling) cho Menu Chính, Pause Menu, HUD & Túi đồ
- **Loại cập nhật:** Patch
- **Phân hệ:** Presentation (Shared)
- **Thêm mới (Added):**
  - Không
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Presentation/UI/MainMenuView.cs` — Áp dụng `GUI.matrix` theo độ phân giải thực tế (`uiScale = Clamp(Min(Screen.width / 1280, Screen.height / 760), 0.75, 2.6)`) để Menu Chính và Pause Menu hiển thị to, rõ, cân đối trên màn hình Retina 2K–4K khi xuất bản `.app`, đồng thời cập nhật phụ đề lên `v1.9.2 • 41 Khối • 96 Vật phẩm • 81 Công thức`.
  - `Game/Assets/_Project/Scripts/Presentation/UI/SandboxHudView.cs` — Mở trần `_scale` của HUD in-game (Hotbar, tâm ngắm, thanh tiến độ đào) lên `Clamp(Screen.width / 1200, 0.75, 2.2)` và trần cửa sổ Túi đồ / Chế tạo / Lò nung từ `1.4` lên `2.4`.
- **Xóa bỏ (Removed):**
  - Không
- **Kiểm thử:**
  - `dotnet build VerifyAll.csproj`: **0 Error(s)**.
  - `dotnet test RunTests.csproj`: **112/112 Passed, 0 Failed (185 ms)**.
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Separation of Concerns:** Toàn bộ xử lý phóng to giao diện HiDPI chỉ sửa trong 2 lớp View tầng Presentation (`MainMenuView`, `SandboxHudView`), không chạm tới bất kỳ lớp nào ở Domain/Application.

---

## [v1.9.1] - 2026-12-22 06:07 (+07:00) — Bổ sung Texture Pixel-Art 16×16 & hoạt ảnh bước chân cho toàn bộ Mob (`Zombie`, `Cow`, `Skeleton`)
- **Loại cập nhật:** Patch
- **Phân hệ:** Survival (B) & Presentation
- **Thêm mới (Added):**
  - Không
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Presentation/Mobs/MobView.cs` — Sinh texture pixel-art 16×16 (`FilterMode.Point`, cached theo bộ phận) cho tất cả 3 loài Mob (`Zombie`: mặt xanh mắt đen, áo xanh ngọc rách, quần chàm & giày; `Cow`: da nâu đốm trắng kem, mắt bò + mõm hồng + 2 sừng + móng chân; `Skeleton`: hộp sọ có hốc mắt, xương sườn, chân xương), kèm hoạt ảnh vung chân khi di chuyển và giữ hiệu ứng nháy đỏ khi trúng đòn.
- **Xóa bỏ (Removed):**
  - Không
- **Kiểm thử:**
  - `dotnet build VerifyAll.csproj`: **0 Error(s)**.
  - `dotnet test RunTests.csproj`: **112/112 Passed, 0 Failed (193 ms)**.
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Polymorphism & Separation of Concerns:** `MobView` tiếp tục phân nhánh dựng mô hình & texture theo lớp con cụ thể của `Mob` hoàn toàn trong tầng Presentation (`Minecraft.Presentation.Mobs`), giữ tầng Domain 100% độc lập khỏi đồ họa Unity.

---

## [v1.9.0] - 2026-12-22 05:57 (+07:00) — Thời gian phá khối chuẩn Minecraft 1.8, Lò nung (Furnace), Trứng sinh quái (Spawn Eggs), Quy tắc 2×2/3×3 & Túi khởi đầu theo Seed
- **Loại cập nhật:** Minor
- **Phân hệ:** World (A), Survival (B) & Presentation (Shared)
- **Thêm mới (Added):**
  - `Game/Assets/_Project/Scripts/Application/Survival/SmeltingService.cs` — Dịch vụ Lò nung 100% C# thuần hỗ trợ nung **8 công thức chuẩn Minecraft 1.8** (`IronOre → IronIngot`, `GoldOre → GoldIngot`, `Sand → Glass`, `Cobblestone → Stone`, `Wood → Charcoal`, `RawBeef → CookedBeef`, `RawPorkchop → CookedPorkchop`, `RawChicken → CookedChicken`) bằng **9 loại nhiên liệu** (`Coal`, `Charcoal`, `CoalBlock`, `Wood`, `Planks`, `SprucePlanks`, `BirchPlanks`, `Stick`, `LavaBucket`).
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Domain/Contracts/BlockId.cs` & `ItemId.cs` — Thêm khối `Furnace = 41` và 2 vật phẩm Trứng sinh quái `ZombieSpawnEgg = 140`, `CowSpawnEgg = 141`.
  - `Game/Assets/_Project/Scripts/Domain/Blocks/BlockType.cs` & `BlockRegistry.cs` — Bổ sung `PreferredTool` (`Pickaxe`/`Axe`/`Shovel`/`None`), rà chuẩn `Hardness` & `RequiredToolTier` theo Minecraft 1.8 Wiki cho toàn bộ **41 khối** (`Air` + 41 loại khối kể cả `Furnace`).
  - `Game/Assets/_Project/Scripts/Domain/Items/ToolItem.cs`, `ItemRegistry.cs` & `BlockInteractionService.cs` — Áp dụng công thức thời gian phá khối chuẩn Minecraft 1.8 (`Hardness × (canHarvest ? 1.5 : 5.0) / speedMultiplier`), đăng ký `Furnace`, `ZombieSpawnEgg`, `CowSpawnEgg`, và thêm `CalculateBreakTimeSeconds(...)`.
  - `Game/Assets/_Project/Scripts/Domain/Crafting/RecipeBook.cs` — Thêm công thức chế tạo `Furnace` (lưới 3×3: 8 Cobblestone bao quanh ô giữa trống).
  - `Game/Assets/_Project/Scripts/Application/Survival/MobSpawnerService.cs` — Thêm `SpawnMobDirect(MobType, Vector3)` phục vụ Trứng sinh quái (tôn trọng độ khó `Peaceful`).
  - `Game/Assets/_Project/Scripts/Presentation/World/ResourcePackView.cs` — Nạp thêm tile Atlas `48` (`furnace_top.png`), `49` (`furnace_front.png`) và texture item `zombie_spawn_egg.png`, `cow_spawn_egg.png` từ `HyperRealistic`.
  - `Game/Assets/_Project/Scripts/Presentation/Player/PlayerInteractionController.cs` — Đổi phá khối sang **giữ chuột trái để đào theo đúng thời gian 1.8** (vung tay liên tục, hạt vỡ, khung highlight đổi màu theo tiến độ), thêm chuột phải vào `Furnace` để mở Lò nung và chuột phải bằng Trứng sinh quái để triệu hồi `Zombie`/`Cow`.
  - `Game/Assets/_Project/Scripts/Presentation/UI/SandboxHudView.cs` — Khóa chế tạo trong túi đồ (`E`) **chỉ còn 2×2** (bỏ nút tắt Bàn 3×3 & chuyển Sổ công thức `C` sang chỉ đọc; bắt buộc đặt và chuột phải vào `CraftingTable` mới mở được 3×3), thêm giao diện **Lò nung (`Page.Furnace`)**, thêm thanh tiến độ phá khối dưới tâm ngắm và thêm `Furnace` + 2 Trứng sinh quái vào Kho Sáng tạo.
  - `Game/Assets/_Project/Scripts/Presentation/Bootstrap/GameBootstrap.cs` — Tách luật khởi đầu: chỉ **Seed gốc (`20261107`)** mới cấp bộ đồ mặc định (kèm `Furnace`, `ZombieSpawnEgg`, `CowSpawnEgg`), còn **tạo thế giới với Seed mới sẽ bắt đầu tay trắng**; nối sự kiện `FurnaceOpened`, `SpawnEggUsed` và tick `SmeltingService`.
  - `Game/Assets/_Project/Tests/EditMode/CraftingGridTests.cs` — Thêm 3 Unit Test kiểm chứng công thức phá khối 1.8, Lò nung 3×3 + nung quặng/thịt và Trứng sinh quái.
- **Xóa bỏ (Removed):**
  - Không
- **Kiểm thử:**
  - `dotnet build VerifyAll.csproj`: **0 Warning(s), 0 Error(s)**.
  - `dotnet test RunTests.csproj`: **112/112 Passed, 0 Failed (191 ms)**.
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Encapsulation & Single Responsibility:** Công thức tính thời gian phá khối chuẩn Minecraft 1.8 và logic nung luyện `SmeltingService` đều nằm hoàn toàn ở Domain/Application (C# thuần), không dính `UnityEngine`; Presentation chỉ đọc `MiningProgress` và `SmeltingService.CookNormalized`/`BurnNormalized` để hiển thị UI.

---

## [v1.8.0] - 2026-12-22 05:46 (+07:00) — Menu Chính, Quản lý Đa Thế giới (Tạo / Tải / Lưu / Xóa), 4 Độ khó & Menu Tạm dừng (`Esc`)
- **Loại cập nhật:** Minor
- **Phân hệ:** World (A), Survival (B) & Presentation (Shared)
- **Thêm mới (Added):**
  - `Game/Assets/_Project/Scripts/Domain/GameModes/GameDifficulty.cs` — Enum `GameDifficulty` (`Peaceful`, `Easy`, `Normal`, `Hard`) và cấu trúc cấu hình `GameDifficultyProfile` quy định cho phép sinh quái thù địch, giới hạn quái, hệ số sát thương (`0x`, `0.67x`, `1.0x`, `1.67x`) và tốc độ tụt độ đói thụ động (`0s`, `120s`, `90s`, `60s`), kèm `ParseOrDefault`.
  - `Game/Assets/_Project/Scripts/Presentation/UI/MainMenuView.cs` — Giao diện Menu Chính (chọn thế giới đã lưu từ `persistentDataPath/Worlds/*.json` & `quicksave.json` cũ, tạo thế giới mới với Tên, Seed ngẫu nhiên hoặc tự nhập, GameMode, 4 Độ khó, nút Chơi ngay, nút Xóa thế giới) và Menu Tạm dừng (`Esc`: Tiếp tục, đổi Độ khó trực tiếp, Lưu `F5`, Lưu & Về Menu chính).
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Domain/Persistence/WorldSaveDto.cs` — Thêm trường `Difficulty` (mặc định `"Normal"`) để lưu và khôi phục độ khó theo từng thế giới.
  - `Game/Assets/_Project/Scripts/Domain/Entities/Hunger.cs` — Thêm thuộc tính `PassiveDrainInterval` (`<= 0f` tắt tụt độ đói thụ động cho chế độ `Peaceful`).
  - `Game/Assets/_Project/Scripts/Application/Survival/MobCombatService.cs` — Thêm `DamageMultiplier` để nhân sát thương quái theo độ khó (`Peaceful` chặn hoàn toàn sát thương thù địch).
  - `Game/Assets/_Project/Scripts/Application/Survival/MobSpawnerService.cs` — Thêm `AllowHostileSpawns`, `MaxHostileMobs` có thể điều chỉnh động và `ClearHostileMobs()` để dọn sạch Zombie ngay khi chuyển sang `Peaceful`.
  - `Game/Assets/_Project/Scripts/Application/World/WorldPersistenceService.cs` — Mở rộng `SaveGame(..., difficulty)` và thêm `TryReadWorldMetadata(saveFilePath, out metadata)` để Menu Chính đọc nhanh tên/seed/chế độ/độ khó của từng file save.
  - `Game/Assets/_Project/Scripts/Presentation/World/WorldView.cs` & `SandboxHudView.cs` — Thêm `ClearAllChunkViews()`, hủy đăng ký sự kiện an toàn khi chuyển thế giới, thêm `IsAnyPanelOpen` và `SuppressHud` để ẩn HUD khi Menu đang mở.
  - `Game/Assets/_Project/Scripts/Presentation/Bootstrap/GameBootstrap.cs` — Tách hàm `StartWorldSession(...)` hỗ trợ tạo/tải/chuyển đổi nhiều thế giới trong cùng phiên chạy, `ApplyDifficulty(...)`, `SaveCurrentWorld()`, `ListSavedWorlds()`, `DeleteSavedWorldFile(...)`, tự động gắn `MainMenuView` (không cần sửa Unity Scene) và tạm dừng mô phỏng khi Menu mở.
  - `Game/Assets/_Project/Tests/EditMode/MobCombatAndGameModeServiceTests.cs` & `PersistenceTests.cs` — Bổ sung 3 Unit Test kiểm chứng `GameDifficultyProfile`, `Peaceful` chặn/dọn Zombie, nhân sát thương `Easy`/`Hard` và lưu/đọc metadata `Difficulty` qua JSON.
- **Xóa bỏ (Removed):**
  - Không
- **Kiểm thử:**
  - `dotnet build VerifyAll.csproj`: **0 Warning(s), 0 Error(s)**.
  - `dotnet test RunTests.csproj`: **109/109 Passed, 0 Failed (185 ms)**.
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Value Object & Separation of Concerns:** `GameDifficultyProfile` đóng gói toàn bộ quy tắc cân bằng độ khó trong `Minecraft.Domain` (100% C# thuần), sau đó `GameBootstrap` tiêm/áp dụng profile vào `Hunger`, `MobCombatService`, `MobSpawnerService` mà không làm phình to tầng Presentation.
  - **Repository Pattern & Metadata Projection:** `WorldPersistenceService.TryReadWorldMetadata` tái sử dụng `IWorldRepository` để liệt kê danh sách thế giới đã lưu theo định dạng JSON mà không cần sinh lại `Chunk` hay `World`.

---

## [v1.7.0] - 2026-12-22 05:35 (+07:00) — Mở rộng thêm 20 Khối xây dựng mới (tổng 40 Block, 93 Item, 80 Công thức) với texture `HyperRealistic` 256×256
- **Loại cập nhật:** Minor
- **Phân hệ:** World (A) & Survival (B)
- **Thêm mới (Added):**
  - Không
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Domain/Contracts/BlockId.cs` & `ItemId.cs` — Bổ sung **20 khối xây dựng & trang trí mới (`21..40`)**: `Obsidian`, `StoneBricks`, `MossyCobblestone`, `Sandstone`, `IronBlock`, `GoldBlock`, `DiamondBlock`, `EmeraldBlock`, `RedstoneBlock`, `CoalBlock`, `Tnt`, `Pumpkin`, `Melon`, `SprucePlanks`, `BirchPlanks`, `NetherBricks`, `QuartzBlock`, `WhiteWool`, `RedWool`, `BlueWool`.
  - `Game/Assets/_Project/Scripts/Domain/Blocks/BlockRegistry.cs` & `ItemRegistry.cs` — Đăng ký đủ 40 loại khối (ngoài `Air`) với đúng độ cứng, cấp cuốc (`Obsidian` cần `ToolTier.Diamond`), chỉ số tile mặt trên/bên (`24..47`) và 93 `Item` trong `ItemRegistry`.
  - `Game/Assets/_Project/Scripts/Presentation/World/ResourcePackView.cs` — Mở rộng Atlas từ 24 lên **48 ô tile (`0..47`)**, nạp đủ 24 ảnh PNG thật 256×256 từ `HyperRealistic/assets/minecraft/textures/block/` kèm màu procedural fallback cho gói `default`.
  - `Game/Assets/_Project/Scripts/Domain/Crafting/RecipeBook.cs` — Bổ sung **+9 công thức danh sách** (tổng **35**) và **+9 công thức theo hình 2×2 / 3×3** (tổng **45**): `StoneBricks`, `Sandstone`, `WhiteWool`, `IronBlock`, `GoldBlock`, `DiamondBlock`, `EmeraldBlock`, `CoalBlock`, `Tnt`.
  - `Game/Assets/_Project/Scripts/Presentation/UI/SandboxHudView.cs` — Đưa toàn bộ 20 khối mới vào danh mục Creative (`PaletteItems` lên **91 vật phẩm**).
  - `Game/Assets/_Project/Tests/EditMode/CraftingGridTests.cs` — Thêm test `BlockRegistry_RegistersEveryBlockIdAndCraftsNewBlocks` kiểm chứng đủ 41 `BlockId` và chế tạo `StoneBricks` (2×2) + `DiamondBlock` (3×3).
- **Xóa bỏ (Removed):**
  - Không
- **Kiểm thử:**
  - `dotnet build VerifyAll.csproj`: **0 Error(s)**.
  - `dotnet test RunTests.csproj`: **106/106 Passed, 0 Failed (178 ms)**.
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Open/Closed Principle & Data-Driven Design:** Mở rộng gấp đôi số loại khối (`20 → 40`) chỉ bằng đăng ký dữ liệu trong `BlockRegistry`/`ItemRegistry` và ánh xạ tile trong `ResourcePackView`, hoàn toàn không phải sửa `Chunk`, `World`, `ChunkMeshBuilder`, `VoxelRaycaster` hay `BlockInteractionService`.

---

## [v1.6.0] - 2026-12-22 05:18 (+07:00) — Mở rộng kho vật phẩm lên 73 Item (+42 vật phẩm mới) & 62 công thức chế tạo kèm texture thật `HyperRealistic`
- **Loại cập nhật:** Minor
- **Phân hệ:** Survival (B) & Presentation (Shared)
- **Thêm mới (Added):**
  - Không
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Domain/Contracts/ItemId.cs` — Bổ sung **42 `ItemId` mới** (nâng tổng từ 31 → **73 vật phẩm**):
    - **17 nguyên liệu & khoáng sản (`108..124`):** `Coal`, `Charcoal`, `GoldIngot`, `Diamond`, `Emerald`, `Redstone`, `GlowstoneDust`, `Flint`, `Leather`, `Feather`, `String`, `Bone`, `Gunpowder`, `Bucket`, `WaterBucket`, `LavaBucket`, `Arrow`.
    - **15 công cụ & vũ khí (`125..139`):** đủ bộ Kiếm / Cúp / Rìu / Xẻng cho 5 cấp **Gỗ, Đá, Sắt, Vàng, Kim cương** + **Cung (`Bow`)**.
    - **10 thức ăn (`203..212`):** `GoldenApple` (+4 đói, +8 HP), `Bread`, `Carrot`, `BakedPotato`, `RawPorkchop`, `CookedPorkchop`, `RawChicken`, `CookedChicken`, `MelonSlice`, `Cookie`.
  - `Game/Assets/_Project/Scripts/Domain/Items/ItemRegistry.cs` — Đăng ký đủ 73/73 vật phẩm với chỉ số độ bền, sát thương, tốc độ đào và điểm hồi đói/máu chuẩn Minecraft 1.12.
  - `Game/Assets/_Project/Scripts/Domain/Crafting/RecipeBook.cs` — Bổ sung **+13 công thức danh sách** (tổng **26**) và **+22 công thức theo hình 2×2 / 3×3** (tổng **36**), bao gồm đầy đủ bộ công cụ/vũ khí 5 cấp, `GoldenApple`, `Bucket`, `Bow`, `Arrow`, luyện `Coal`/`GoldIngot`/`Diamond`.
  - `Game/Assets/_Project/Scripts/Presentation/World/ResourcePackView.cs` — Ánh xạ toàn bộ 53 vật phẩm rời sang đúng 53 ảnh 128×128 thật trong `HyperRealistic/assets/minecraft/textures/item/`.
  - `Game/Assets/_Project/Scripts/Presentation/UI/SandboxHudView.cs` — Mở rộng danh mục Creative (`PaletteItems`) lên **71 vật phẩm** có phân trang tự động.
  - `Game/Assets/_Project/Tests/EditMode/CraftingGridTests.cs` — Thêm 3 unit test kiểm chứng đăng ký đủ 73/73 `ItemId`, chế tạo 3×3 (`DiamondSword`, `GoldenApple`, `Bucket`) và hiệu quả hồi máu/đói của `GoldenApple`.
- **Xóa bỏ (Removed):**
  - Không
- **Kiểm thử:**
  - `dotnet build VerifyAll.csproj`: **0 Error(s)**.
  - `dotnet test RunTests.csproj`: **105/105 Passed, 0 Failed (203 ms)**.
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Open/Closed Principle & LSP (Tiêu chí 12, 14):** Mở rộng gấp đôi số lượng vật phẩm (31 → 73) và công thức (27 → 62) mà không phải sửa một dòng nào trong `Inventory`, `CraftingService`, `SurvivalService` hay `MobCombatService` — tất cả chạy đa hình trên lớp cha `Item`, `ToolItem`, `FoodItem`, `MaterialItem`.

---

## [v1.5.8] - 2026-12-22 05:02 (+07:00) — Xuất file Word kịch bản thuyết trình Phần 4–5 & cẩm nang hiểu sâu Project (`v1.5.3`)
- **Loại cập nhật:** Patch
- **Phân hệ:** Shared/Setup
- **Thêm mới (Added):**
  - `docs/Kich_Ban_Thuyet_Trinh_Phan_4_5_v1.5.3.docx` — Bản Word A4 định dạng màu HUST gồm 3 phần: (A) Hiểu trọn Project trong 60 giây (bảng 4 tầng, 3 điểm nối A↔B, 5 mũi tên UML & 5 Design Pattern), (B) Kịch bản đọc trôi từng slide Trang 19–31 kèm 5 bước demo Unity, và (C) 8 câu hỏi vấn đáp tủ & cách trả lời 15 giây.
- **Chỉnh sửa (Changed):**
  - Không
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Tài liệu chuẩn bị thuyết trình & vấn đáp (Tiêu chí 20 barem [S2]) khớp 100% mã nguồn `v1.5.3` và bộ slide Canva.

---

## [v1.5.7] - 2026-12-22 03:51 (+07:00) — Mở rộng không gian sơ đồ UML tổng thể (`4780×3040`) cho đường nối cực thoáng
- **Loại cập nhật:** Patch
- **Phân hệ:** Shared/Setup
- **Thêm mới (Added):**
  - Không
- **Chỉnh sửa (Changed):**
  - `docs/uml/So_Do_UML_Tong_The_v1.5.3.html` — Giãn rộng toàn bộ canvas lên `4780×3040` (giữ nguyên kích thước hộp lớp để toàn bộ phần dư thành khoảng trắng), mở rộng hành lang giữa 4 tầng (`130px`), hành lang trung tâm A ↔ B (`+160px`), và tách 9 làn dây song song cách nhau `14px` với góc bo tròn `14px` (kiểm tra tự động: `0` overlap trên 64 node).
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Tối ưu khoảng thở cho bản đồ UML tổng thể khi chiếu phóng to/thu nhỏ trực tiếp trên trình duyệt.

---

## [v1.5.6] - 2026-12-22 03:45 (+07:00) — Sửa lỗi chồng chữ, rối mũi tên & làm nét biểu tượng UML trong sơ đồ tương tác
- **Loại cập nhật:** Patch
- **Phân hệ:** Shared/Setup
- **Thêm mới (Added):**
  - Không
- **Chỉnh sửa (Changed):**
  - `docs/uml/So_Do_UML_Tong_The_v1.5.3.html` — Tách rộng toàn bộ 4 tầng (`3360×2140`), chuyển nhãn `Phân hệ A / B` thành pill riêng không đè tiêu đề tầng (`0` cặp node chồng nhau trên toàn bộ 64 lớp/interface), phân bổ điểm nối riêng trên từng cạnh hộp (không chồng đầu mũi tên), đổi sang đường vuông góc bo tròn theo hành lang trống, phóng to & sắc nét cả 6 biểu tượng mũi tên UML (`markerUnits="userSpaceOnUse"`), thêm di chuột (hover) tự làm nổi bật quan hệ lân cận và chỉnh thanh chú giải dưới cùng gọn 1 hàng.
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Đảm bảo sơ đồ lớp tổng thể (TC5–TC6) trực quan, rõ ràng từng mũi tên Kế thừa / Thực thi / Hợp thành / Kết tập / Phụ thuộc khi trình chiếu trên máy chiếu.

---

## [v1.5.5] - 2026-12-22 03:38 (+07:00) — Tạo sơ đồ UML tổng thể tương tác toàn hệ thống (Pan/Zoom SVG HTML `v1.5.3`)
- **Loại cập nhật:** Patch
- **Phân hệ:** Shared/Setup
- **Thêm mới (Added):**
  - `docs/uml/So_Do_UML_Tong_The_v1.5.3.html` — Sơ đồ UML tổng thể 4 tầng Clean Architecture gồm **41 lớp/giao diện cốt lõi** trên nền SVG vector vô hạn (không bị giới hạn trang PDF), chạy offline trên trình duyệt với đầy đủ: kéo pan, cuộn zoom mượt, nút `Fit All / Zoom A / Zoom B / Xuất SVG`, bộ lọc làm nổi bật theo Phân hệ A/B, Điểm kết nối A ↔ B và 5 Design Pattern (`Strategy`, `Observer`, `State`, `Factory`, `Repository`), tìm kiếm nhanh theo tên lớp và bảng Inspector xem chi tiết quan hệ.
- **Chỉnh sửa (Changed):**
  - Không
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Minh họa trực quan cùng lúc 4 tầng phụ thuộc, đủ 5 loại quan hệ UML (Kế thừa, Thực thi, Hợp thành, Kết tập, Phụ thuộc) và đường nối giữa phân hệ A (`World`, `IWorldReader`, `IWorldWriter`, `BlockInteractionService`) với phân hệ B (`Player`, `Inventory`, `IGameMode`, `CraftingGrid`, `Mob`) phục vụ Tiêu chí 5, 6, 8–12 & 16.

---

## [v1.5.4] - 2026-12-22 03:07 (+07:00) — Đồng bộ `README.md`, `bundleVersion: 1.5.3` và cột Minh chứng trong Barem chấm điểm
- **Loại cập nhật:** Patch
- **Phân hệ:** Shared/Setup
- **Thêm mới (Added):**
  - Không
- **Chỉnh sửa (Changed):**
  - `README.md` — Cập nhật số liệu mới nhất (`v1.5.3`, 92 file C#, 18 file test, 102/102 test PASS, 20 block, 31 item, 13 công thức danh sách + 14 công thức theo hình, `HyperRealistic` mặc định, `F2` xoay 3 pack, `E`/`Tab` 2×2 + `C` 3×3).
  - `Game/ProjectSettings/ProjectSettings.asset` — Cập nhật `bundleVersion: 1.3.0` → `1.5.3` đồng bộ với slide thuyết trình.
  - `Barem cham diem/Checklist_BTL_LTHDT_v2.xlsx` — Điền đủ 20/20 ô cột `Minh chứng` (`H6:H25`) trên sheet `Nhóm 02 người` trỏ đúng trang trên bộ slide Canva.
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Đồng bộ hồ sơ bàn giao (README, metadata bản build, checklist đối chiếu slide) theo đúng Tiêu chí 20 trong barem [S2].

---

## [v1.5.3] - 2026-12-22 02:43 (+07:00) — Đồng bộ gói `HyperRealistic` (kèm `.meta`) và 4 file `.meta` còn thiếu lên GitHub
- **Loại cập nhật:** Patch
- **Phân hệ:** Shared/Setup
- **Thêm mới (Added):**
  - `Game/Assets/StreamingAssets/ResourcePacks/HyperRealistic/` & `HyperRealistic.meta` — Đẩy đầy đủ gói tài nguyên mặc định `HyperRealistic` (kèm toàn bộ `.meta` do Unity sinh) để đồng đội clone/pull về chạy ngay.
  - `Game/Assets/_Project/Scripts/Domain/Crafting/CraftingGrid.cs.meta`, `ShapedRecipe.cs.meta`, `Game/Assets/_Project/Scripts/Domain/Items/MaterialItem.cs.meta`, `Game/Assets/_Project/Tests/EditMode/CraftingGridTests.cs.meta` — Đồng bộ GUID Unity cho các file script/test từ `v1.3.2`–`v1.4.0`.
- **Chỉnh sửa (Changed):**
  - Không
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Commit kèm file `.meta` của Unity đảm bảo giữ nguyên `GUID` tham chiếu asset/script giữa các máy trong nhóm khi làm việc qua Git.

---

## [v1.5.2] - 2026-12-22 02:38 (+07:00) — Bổ sung cơ chế trừ độ đói tự nhiên (90s/1 điểm) và trừ thêm khi đang hồi máu
- **Loại cập nhật:** Patch
- **Phân hệ:** Survival (B)
- **Thêm mới (Added):**
  - Không
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Domain/Entities/Hunger.cs` — Thêm hằng `PassiveDrainIntervalSeconds = 90.0f` và bộ đếm `_drainTimer` (được reset trong `ResetToMax()`). Trong `Tick()` ở chế độ Survival: tự động trừ 1 điểm đói mỗi 90 giây; khi đang hồi máu (`Current >= 18` và `Health.Current < Health.Max`) mỗi chu kỳ 4s vừa hồi 1 máu vừa trừ thêm 1 điểm đói. Chế độ Creative vẫn miễn trừ.
  - `Game/Assets/_Project/Tests/EditMode/SurvivalAndCraftingTests.cs` — Thêm 3 unit test kiểm chứng trừ đói tự nhiên 90s/1 điểm, trừ thêm khi hồi máu và không trừ ở chế độ Creative.
- **Xóa bỏ (Removed):**
  - Không
- **Kiểm thử:**
  - `dotnet build VerifyAll.csproj`: **0 Error(s)**.
  - `dotnet test RunTests.csproj`: **102/102 Passed, 0 Failed (177 ms)**.
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Đóng gói nghiệp vụ tại Domain (`Hunger`):** Toàn bộ quy luật sinh tồn (đói tự nhiên, tiêu hao khi hồi máu, sát thương khi đói = 0) được đóng gói trong `Hunger.Tick(...)` thuần C#, dễ unit test không cần Unity và tự động cập nhật UI qua sự kiện Observer `HungerChanged`.

---

## [v1.5.1] - 2026-12-22 02:36 (+07:00) — Sửa lỗi vật phẩm 2D (kiếm, táo, dụng cụ, thỏi sắt) bị kéo dãn/cắt mép khi cầm tay và rơi
- **Loại cập nhật:** Patch
- **Phân hệ:** Presentation (Shared)
- **Thêm mới (Added):**
  - Không
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Presentation/World/ResourcePackView.cs` — Bổ sung `GetSharedDoubleSidedQuadMesh()` dùng chung (mesh 2 mặt sạch UV `0..1`, không có mặt cạnh bên).
  - `Game/Assets/_Project/Scripts/Presentation/Player/PlayerInteractionController.cs` — Chuyển đổi `MeshFilter` giữa `Cube` (khối 3D / tay không) và `DoubleSidedQuad` (vật phẩm 2D: kiếm, cúp, rìu, táo, thịt, que, thỏi sắt) và căn lại góc/vị trí cầm (`0.36, -0.24, 0.65`) để hiển thị trọn vẹn trong khung hình, hết hẳn vệt nâu kéo chéo và cắt cạnh phải.
  - `Game/Assets/_Project/Scripts/Presentation/World/DroppedItemView.cs` — Vật phẩm rơi 2D chuyển sang dùng `DoubleSidedQuad` để khi xoay 360° không bị vệt kéo dãn cạnh bên.
- **Xóa bỏ (Removed):**
  - Không
- **Kiểm thử:**
  - `dotnet build VerifyAll.csproj`: **0 Error(s)**.
  - `dotnet test RunTests.csproj`: **99/99 Passed, 0 Failed (187 ms)**.
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Tái sử dụng 1 instance mesh `SharedDoubleSidedItemQuad` duy nhất (Flyweight-style) qua `ResourcePackView.GetSharedDoubleSidedQuadMesh()` cho mọi vật phẩm 2D cầm tay và rơi trên đất, tránh cấp phát mesh trùng lặp và loại bỏ hoàn toàn lỗi UV mặt cạnh của `Cube`.

---

## [v1.5.0] - 2026-12-22 02:34 (+07:00) — Cài nguyên bản gói `HyperRealistic` (đủ 23/23 khối & 11/11 vật phẩm) làm mặc định và nạp texture thật cho kiếm/công cụ/thức ăn
- **Loại cập nhật:** Minor
- **Phân hệ:** Shared/Setup & Presentation
- **Thêm mới (Added):**
  - `Game/Assets/StreamingAssets/ResourcePacks/HyperRealistic/` — Giữ nguyên toàn bộ gói `Hyper-Realistic-Blocks-26.4.1` (159 MB, đầy đủ 1.322 ảnh `block/` 256×256 và 836 ảnh `item/` 128×128) để sẵn sàng mở rộng thêm block mới.
- **Chỉnh sửa (Changed):**
  - `Game/Assets/StreamingAssets/config.json` — Chuyển `activePack` mặc định sang `"HyperRealistic"` và thêm vào `availablePacks`.
  - `Game/Assets/_Project/Scripts/Infrastructure/ResourcePacks/FolderResourcePackProvider.cs` — Nhận diện gói `HyperRealistic` với độ phân giải Atlas `64x` sắc nét (không bị hạ xuống `16x`).
  - `Game/Assets/_Project/Scripts/Presentation/World/ResourcePackView.cs` — Nạp thêm toàn bộ 11 ảnh từ `assets/minecraft/textures/item/` (`stick`, `wooden_pickaxe`, `stone_pickaxe`, `iron_pickaxe`, `diamond_pickaxe`, `wooden_sword`, `wooden_axe`, `iron_ingot`, `apple`, `beef`, `cooked_beef`) qua `GetItemTexture(ItemId)`.
  - `Game/Assets/_Project/Scripts/Presentation/UI/SandboxHudView.cs` — `DrawItemIcon` hiển thị ảnh thật của vũ khí, công cụ, thức ăn, que, thỏi sắt từ gói hiện hành (tự fallback về `InventoryIcons` khi chuyển sang gói không có `item/`).
  - `Game/Assets/_Project/Scripts/Presentation/Player/PlayerInteractionController.cs` — Vật phẩm cầm tay (kiếm/cúp/rìu/táo/thịt/que/sắt) dùng ảnh PNG thật kèm cắt alpha (`_ALPHATEST_ON`) dạng mỏng sắc nét.
  - `Game/Assets/_Project/Scripts/Presentation/World/DroppedItemView.cs` — Vật phẩm rơi 3D dùng ảnh PNG thật kèm cắt alpha và tự cập nhật khi bấm `F2`.
  - `Game/Assets/_Project/Scripts/Presentation/Bootstrap/GameBootstrap.cs` — Fallback `initialPackId` sang `"HyperRealistic"` và phím **`F2`** xoay vòng `HyperRealistic → OptimumRealism_64x → default`.
- **Xóa bỏ (Removed):**
  - Không
- **Kiểm thử:**
  - `dotnet build VerifyAll.csproj`: **0 Error(s)**.
  - `dotnet test RunTests.csproj`: **99/99 Passed, 0 Failed (195 ms)**.
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Strategy + Observer Pattern & Fallback an toàn:** Cùng 1 giao diện `ITextureAtlasProvider`, game tự đổi giữa 3 gói (`HyperRealistic`, `OptimumRealism_64x`, `default`) qua `F2`; thiếu thư mục `textures/item/` ở gói cũ thì tự fallback về `InventoryIcons` mà không phát sinh lỗi.

---

## [v1.4.3] - 2026-12-22 02:12 (+07:00) — Áp dụng texture khối từ Resource Pack hiện hành lên Hotbar, Túi đồ, Bàn chế tạo, tay cầm và vật phẩm rơi
- **Loại cập nhật:** Patch
- **Phân hệ:** Shared/Setup & Presentation
- **Thêm mới (Added):**
  - Không
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Presentation/World/ResourcePackView.cs` — Bổ sung `AtlasTextureChanged` event và `GetTileUvRect(int tileIndex)` dùng chung cho mọi View khi cắt ô tile chuẩn hóa (0..1) từ Atlas 16×16.
  - `Game/Assets/_Project/Scripts/Presentation/UI/SandboxHudView.cs` — Bổ sung `DrawItemIcon(Rect, Item)` vẽ icon **khối** bằng `GUI.DrawTextureWithTexCoords` trực tiếp từ Atlas của Resource Pack đang chọn (`OptimumRealism_64x` / `default`); item rời (công cụ, táo, thịt, thỏi sắt...) fallback về `InventoryIcons`.
  - `Game/Assets/_Project/Scripts/Presentation/World/DroppedItemView.cs` — Khối rơi 3D dùng texture thật từ Atlas và lắng nghe `AtlasTextureChanged` để tự cập nhật ngay khi nhấn `F2` đổi Resource Pack.
  - `Game/Assets/_Project/Scripts/Presentation/Player/PlayerInteractionController.cs` — Khối cầm trên tay phải dùng texture thật từ Atlas (tự reset khi chuyển sang tay không / công cụ / thức ăn).
  - `Game/Assets/_Project/Scripts/Presentation/Bootstrap/GameBootstrap.cs` — Tiêm `_blockRegistry` và `_resourcePackView` vào `SandboxHudView`, `PlayerInteractionController`, `DroppedItemView`.
- **Xóa bỏ (Removed):**
  - Không
- **Kiểm thử:**
  - `dotnet build VerifyAll.csproj`: **0 Error(s)**.
  - `dotnet test RunTests.csproj`: **99/99 Passed, 0 Failed**.
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Observer Pattern + Single Source of Truth:** Toàn bộ địa hình, UI (Hotbar/Túi/Chế tạo), tay cầm và vật phẩm rơi đều dùng chung duy nhất `ActiveAtlasTexture` và ánh xạ `SideTextureIndex` từ `BlockRegistry`. Đổi gói bằng `F2` tự đồng bộ mọi bề mặt mà không tạo thêm bản sao `Texture2D`.

---

## [v1.4.2] - 2026-12-22 02:02 (+07:00) — Sửa lỗi vòng lặp chết liên hoàn (nhấp nháy Hotbar) & lỗi đánh Zombie không trừ máu
- **Loại cập nhật:** Patch
- **Phân hệ:** Survival (B) & Presentation (Shared)
- **Thêm mới (Added):**
  - Không
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Application/Survival/MobCombatService.cs` — Thêm thời gian hồi đòn / bất tử tạm thời (i-frame `DefaultAttackCooldown = 1.0f`) cho `ProcessHostileAttacks(activeMobs, player, deltaTime)` (giữ overload 2 tham số tương thích ngược) và `GrantRespawnInvulnerability(durationSeconds)` để ngăn quái đánh trừ máu mỗi frame (180 dmg/s) hoặc đánh dồn nhiều con cùng lúc.
  - `Game/Assets/_Project/Scripts/Domain/Entities/Mobs/Zombie.cs` — Tăng khoảng cách dừng của Zombie từ `1.0f` lên `1.25f` để không xuyên vào camera người chơi.
  - `Game/Assets/_Project/Scripts/Presentation/Player/FirstPersonPlayerController.cs` — Bổ sung `TeleportTo(Vector3)` tắt/bật `CharacterController` an toàn khi dịch chuyển hồi sinh.
  - `Game/Assets/_Project/Scripts/Presentation/Bootstrap/GameBootstrap.cs` — Khi tử vong (`_player.Health.Died`), dịch chuyển thực tế `transform` người chơi về mặt đất tại `SpawnPoint` và cấp `2.0f` giây miễn nhiễm sau hồi sinh; đồng bộ `_player.MoveTo(transform.position)` ngay đầu `Update()` và truyền `deltaTime` vào `ProcessHostileAttacks`.
  - `Game/Assets/_Project/Scripts/Presentation/Player/PlayerInteractionController.cs` — Bổ sung fallback `Physics.OverlapSphere` khi camera ở quá sát / nằm bên trong `BoxCollider` của quái (khắc phục lỗi `Physics.Raycast` bỏ qua mặt trong collider), thêm đẩy lùi (knockback `0.8f`) và log `Debug.Log` hiển thị sát thương & HP còn lại của quái.
  - `Game/Assets/_Project/Scripts/Presentation/Mobs/MobView.cs` — Cập nhật cả thuộc tính `_BaseColor` lẫn `.color` khi nháy đỏ nhận sát thương để hiển thị ổn định trên shader URP Lit.
  - `Game/Assets/_Project/Tests/EditMode/MobCombatAndGameModeServiceTests.cs` — Bổ sung 3 unit test mới kiểm chứng hồi đòn/i-frame, miễn nhiễm sau hồi sinh và đánh Zombie ở cự ly rất gần.
- **Xóa bỏ (Removed):**
  - Không
- **Kiểm thử:**
  - `dotnet build VerifyAll.csproj`: **0 Error(s)**.
  - `dotnet test RunTests.csproj`: **99/99 Passed, 0 Failed (173 ms)**.
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Đóng gói & Single Responsibility:** Cơ chế i-frame và miễn nhiễm hồi sinh được đặt trong `MobCombatService` (tầng Application thuần C#, dễ unit test độc lập không cần Unity) thay vì gắn timer rải rác trong `MonoBehaviour`.
  - **Tách biệt Domain – Presentation:** Lỗi cũ xuất phát từ việc `Player.Respawn()` chỉ cập nhật tọa độ Domain mà `GameBootstrap` chưa đồng bộ ngược về `CharacterController`, khiến `Update()` ghi đè lại vị trí chết ngay frame tiếp theo.

---

## [v1.4.1] - 2026-12-22 01:52 (+07:00) — Cải thiện thao tác kéo thả Túi đồ & Bàn chế tạo chuẩn Minecraft 1.12 (nhấc đồ lên con trỏ, click đặt/đổi & giữ kéo chia đều)
- **Loại cập nhật:** Patch
- **Phân hệ:** Survival (B) & Presentation (Shared)
- **Thêm mới (Added):**
  - Không
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Presentation/UI/SandboxHudView.cs` — Chuyển sang cơ chế **Cursor Stack (`_cursor`)** thống nhất giữa 36 ô túi đồ và lưới chế tạo 2×2 / 3×3:
    - Click trái khi tay không: nhấc cả chồng đồ lên con trỏ (icon + số lượng đi theo chuột). Click phải khi tay không: nhấc một nửa.
    - **Case 1 (Click 1 lần khi đang cầm đồ):** Click trái để đặt vào ô trống, gộp stack cùng loại hoặc hoán đổi; click phải thả 1 món.
    - **Case 2 (Giữ chuột trái & kéo qua nhiều ô):** Tự động chia đều số lượng từ con trỏ vào các ô đã kéo (giữ phần dư trên con trỏ, không mất hay nhân đôi đồ). Giữ chuột phải kéo sẽ thả mỗi ô 1 món.
    - Tự động hoàn trả đồ đang cầm trên con trỏ về túi khi đóng giao diện, đổi tab hoặc `OnDisable()`.
- **Xóa bỏ (Removed):**
  - Không
- **Kiểm thử:**
  - `dotnet build VerifyAll.csproj`: **0 Error(s)**.
  - `dotnet test RunTests.csproj`: **96/96 Passed, 0 Failed (184 ms)**.
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Hợp nhất thao tác của 2 cấu trúc dữ liệu khác nhau (`Inventory` 36 ô và `CraftingGrid` 2×2/3×3) qua khóa ô thống nhất (`0..35` và `100..108`) trong `HandleUnifiedSlotInput`, bảo toàn tính nhất quán số lượng và độ bền công cụ (`CloneStack`) khi chia đều.

---

## [v1.4.0] - 2026-12-22 01:42 (+07:00) — Bổ sung Lưới chế tạo 2×2 trong Túi đồ & Bàn chế tạo 3×3 (Shaped Recipes) chuẩn Minecraft 1.12
- **Loại cập nhật:** Minor
- **Phân hệ:** Survival (B) & Presentation (Shared)
- **Thêm mới (Added):**
  - `Game/Assets/_Project/Scripts/Domain/Crafting/CraftingGrid.cs` — Lưới chế tạo vuông (`2×2` hoặc `3×3`) thuần C#, hỗ trợ đặt từ túi đồ (trái cả stack / phải 1 món), trả từng ô hoặc hoàn trả toàn bộ khi đóng UI, trừ 1 nguyên liệu mỗi ô khi chế tạo và phát sự kiện `GridChanged`.
  - `Game/Assets/_Project/Scripts/Domain/Crafting/ShapedRecipe.cs` — Công thức chế tạo theo hình dạng tự động cắt biên rỗng (trimmed bounding box), cho phép xếp lệch vị trí giống Minecraft Java 1.12.
  - `Game/Assets/_Project/Tests/EditMode/CraftingGridTests.cs` — Kiểm thử lưới 2×2 (Planks, Sticks lệch cột, CraftingTable), 3×3 (IronPickaxe, WoodenSword lệch cột), từ chối chế tạo nguyên tử khi túi đầy, hoàn trả đồ và chặn công thức 3×3 trên lưới 2×2.
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Domain/Crafting/RecipeBook.cs` — Bổ sung `ShapedRecipes`, `AddShapedRecipe`, `FindMatchingShaped` và đăng ký **14 công thức Shaped** (7 công thức vừa 2×2 & 7 công thức bắt buộc Bàn chế tạo 3×3).
  - `Game/Assets/_Project/Scripts/Application/Survival/CraftingService.cs` — Bổ sung `FindShapedMatch` và `TryCraftShaped` (kiểm tra sức chứa túi đồ nguyên tử trước khi tiêu nguyên liệu trên lưới).
  - `Game/Assets/_Project/Scripts/Presentation/UI/SandboxHudView.cs` — Tích hợp **lưới 2×2 ngay cạnh túi đồ (`[E]`/`[Tab]`)**, tab **`Bàn 3×3`** (và mở trực tiếp khi chuột phải vào khối `CraftingTable`), giữ nguyên 36 ô túi đồ & tab `Công thức [C]`; tự hoàn trả đồ trên lưới về túi khi đóng/đổi tab.
- **Xóa bỏ (Removed):**
  - Không
- **Kiểm thử:**
  - `dotnet build VerifyAll.csproj`: **0 Error(s)**.
  - `dotnet test RunTests.csproj`: **96/96 Passed, 0 Failed (174 ms)**.
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Single Responsibility Principle (SRP) & Encapsulation:** `CraftingGrid` đóng gói `_cells` và vòng đời nguyên liệu; `ShapedRecipe` đóng gói thuật toán so khớp biên rỗng độc lập khỏi `CraftingService`; Presentation chỉ hiển thị và chuyển thao tác chuột.
  - **Open/Closed Principle (OCP):** Giữ nguyên `Recipe` danh sách cũ (`13` công thức) đồng thời mở rộng thêm `ShapedRecipe` (`14` công thức hình dạng) mà không phá vỡ bất kỳ test cũ nào (`96/96 PASS`).

---

## [v1.3.2] - 2026-12-22 01:33 (+07:00) — Vá kín vòng lặp Survival: Lưu/Tải độ bền công cụ, `MaterialItem`, `IronIngot`/`IronPickaxe`, trừ độ bền khi đánh Mob, `Cow` rơi thịt 3D & chuột phải mở Bàn chế tạo
- **Loại cập nhật:** Patch
- **Phân hệ:** World (A) & Survival (B) & Presentation (Shared)
- **Thêm mới (Added):**
  - `Game/Assets/_Project/Scripts/Domain/Items/MaterialItem.cs` — Lớp con nguyên liệu chế tạo (`Stick`, `IronIngot`) kế thừa `Item`, tách riêng khỏi `BlockItem` để chuẩn ngữ nghĩa OOP.
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Domain/Persistence/InventorySlotDto.cs` & `WorldPersistenceService.cs` — Bổ sung trường `Durability` (mặc định `-1`, tương thích ngược JSON cũ) khi lưu/tải `F5`/`F9`.
  - `Game/Assets/_Project/Scripts/Domain/Contracts/ItemId.cs`, `ItemRegistry.cs`, `RecipeBook.cs` — Bổ sung `IronIngot` (106), `IronPickaxe` (107, `ToolTier.Iron`, độ bền 250) và 3 công thức (`iron_ingot_from_ore`, `stick_from_planks`, `iron_pickaxe`), khép kín progression Gỗ → Đá → Sắt → Kim cương.
  - `Game/Assets/_Project/Scripts/Presentation/Player/PlayerInteractionController.cs` — Trừ 1 độ bền vũ khí/công cụ khi đánh Mob ở Survival; `Cow` chết rơi 2 `RawBeef` thành vật phẩm 3D qua `DeathDropService.SpawnDrop`; phát sự kiện `CraftingTableOpened` khi chuột phải vào khối `CraftingTable`.
  - `Game/Assets/_Project/Scripts/Presentation/UI/SandboxHudView.cs`, `GameBootstrap.cs`, `DroppedItemView.cs` — Bổ sung `OpenCrafting()`, đưa `IronIngot`/`IronPickaxe` vào Creative catalog & bảng màu đồ rơi 3D, nối `DeathDropService` và sự kiện `CraftingTableOpened`.
  - `Game/Assets/_Project/Tests/EditMode/PersistenceTests.cs` & `ToolDurabilityAndTierDomainTests.cs` — Kiểm thử lưu/tải độ bền cúp đá bị hao mòn và chuỗi `MaterialItem` / `IronPickaxe`.
- **Xóa bỏ (Removed):**
  - Không
- **Kiểm thử:**
  - `dotnet build VerifyAll.csproj`: **0 Error(s)**.
  - `dotnet test RunTests.csproj`: **92/92 Passed, 0 Failed**.
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Áp dụng **Liskov Substitution Principle (LSP)** và **Single Responsibility Principle (SRP)** khi tách `MaterialItem : Item` thay vì lạm dụng `BlockItem(..., BlockId.Air)`. Giao tiếp mở UI bàn chế tạo dùng **Observer (`event Action CraftingTableOpened`)** nối tại `GameBootstrap` để `PlayerInteractionController` không phụ thuộc cứng vào `SandboxHudView`.

---

## [v1.3.1] - 2026-12-22 01:08 (+07:00) — Bổ sung 5 tệp `.meta` Unity còn thiếu của các script `v1.2.0`
- **Loại cập nhật:** Patch
- **Phân hệ:** Shared/Setup
- **Thêm mới (Added):**
  - `Game/Assets/_Project/Scripts/Domain/Contracts/ToolTier.cs.meta` — Tệp GUID định danh asset cho `ToolTier.cs`.
  - `Game/Assets/_Project/Scripts/Presentation/World/DroppedItemView.cs.meta` — Tệp GUID định danh asset cho `DroppedItemView.cs`.
  - `Game/Assets/_Project/Scripts/Presentation/World/VoxelParticleEmitter.cs.meta` — Tệp GUID định danh asset cho `VoxelParticleEmitter.cs`.
  - `Game/Assets/_Project/Tests/EditMode/TieredMiningAndDurabilityApplicationTests.cs.meta` — Tệp GUID cho test phân cấp khai thác.
  - `Game/Assets/_Project/Tests/EditMode/ToolDurabilityAndTierDomainTests.cs.meta` — Tệp GUID cho test độ bền Domain.
- **Chỉnh sửa (Changed):**
  - Không
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Đồng bộ tệp `.meta` của Unity để đảm bảo các thành viên mở dự án trên các máy khác nhau giữ nguyên GUID của `MonoBehaviour` và assembly test (Tiêu chí 17: Đóng gói & chạy ổn định trên máy khác).

---

## [v1.3.0] - 2026-12-22 00:47 (+07:00) — Bổ sung túi đồ 36 ô, thao tác hotbar và craft không mất đầu ra
- **Loại cập nhật:** Minor
- **Phân hệ:** Survival (B)
- **Thêm mới (Added):**
  - `Game/Assets/_Project/Scripts/Presentation/UI/InventoryIcons.cs` — Tạo biểu tượng item nội bộ cho giao diện túi đồ.
  - `Game/Assets/_Project/Tests/EditMode/BagTransferTests.cs` — Kiểm thử chuyển/gộp/tách/quick-move và craft theo sức chứa sau khi tiêu nguyên liệu.
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Domain/Items/Inventory.cs` — Bổ sung `TryMove`, `TryQuickMove`, `TryExchange` để mọi trao đổi slot và craft là giao dịch nguyên tử ở Domain.
  - `Game/Assets/_Project/Scripts/Application/Survival/CraftingService.cs` — Điều phối chế tạo qua `Inventory.TryExchange`, không bỏ qua lượng đầu ra còn dư khi túi đầy.
  - `Game/Assets/_Project/Scripts/Presentation/UI/SandboxHudView.cs` — Thay HUD hotbar bằng UI 36 ô, điều khiển chuyển đồ, craft và catalog Creative theo mode.
  - `Game/Assets/_Project/Scripts/Presentation/Player/FirstPersonPlayerController.cs` — Khóa di chuyển/nhìn/hotbar khi UI đang mở và giao input UI cho HUD.
- **Xóa bỏ (Removed):**
  - Không.
- **Kiểm thử:**
  - Unity EditMode do thành viên nhóm vừa chạy: **91/91 Passed, 0 Failed**.
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Quy tắc giao dịch được đặt ở `Inventory` (Domain) để UI và `CraftingService` cùng dùng một bất biến; Application chỉ điều phối use case, Presentation chỉ thu/hiển thị input. Công cụ cùng loại vẫn là từng `ItemStack` riêng nên giữ độ bền độc lập khi đổi ô.

## [v1.2.1] - 2026-12-21 22:07 (+07:00) — Bổ sung hồ sơ kiểm thử, đánh giá Survival và UML hiện trạng
- **Loại cập nhật:** Patch
- **Phân hệ:** Shared/Setup
- **Thêm mới (Added):**
  - `KET_QUA_KIEM_THU_2026-12-21/` — Bộ tài liệu kiểm thử, hiện trạng, kế hoạch và UML PlantUML theo mã tại commit `48a27c5`.
- **Chỉnh sửa (Changed):**
  - `CHANGELOG.md` — Ghi nhận hoạt động đánh giá; không thay đổi mã nguồn, scene, prefab hay dữ liệu save sản phẩm.
- **Xóa bỏ (Removed):**
  - Không.
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Hồ sơ đối chiếu Dependency Inversion, Strategy, Observer, State, Factory và Repository với class/method thực tế; tách rõ hiện trạng và thiết kế dự kiến để không đánh đồng tài liệu với chức năng đã triển khai.

## [v1.2.0] - 2026-11-11 07:58 (+07:00) — Tactile Gameplay: Hiệu ứng Hạt vỡ khối (Voxel Particles), Vật phẩm 3D rơi lơ lửng & Hút nam châm, Phân cấp khai thác quặng (Tiered Mining) và Thanh độ bền công cụ trực quan
- **Loại cập nhật:** Minor
- **Phân hệ:** World (A) & Survival (B) & Presentation (Shared)
- **Thêm mới (Added):**
  - `Game/Assets/_Project/Scripts/Domain/Contracts/ToolTier.cs` — Enum phân cấp cấp bậc công cụ (`Hand = 0, Wood = 1, Stone = 2, Iron = 3, Diamond = 4`).
  - `Game/Assets/_Project/Scripts/Presentation/World/VoxelParticleEmitter.cs` — Bộ phát hạt mảnh vụn voxel vỡ khối (~16 khối mini 0.08m) bung theo hình nón ngược, gia tốc trọng lực và dọn dẹp sau 0.65s không gây rác bộ nhớ hay lag PhysX.
  - `Game/Assets/_Project/Scripts/Presentation/World/DroppedItemView.cs` — Thực thể hiển thị vật phẩm 3D thu nhỏ (0.28m) xoay đều quanh trục Y, nhấp nhô sóng Sin trên mặt đất và kích hoạt lực hút nam châm gia tốc lao về phía ngực người chơi khi ở cự ly gần (< 2.2m).
  - `Game/Assets/_Project/Tests/EditMode/ToolDurabilityAndTierDomainTests.cs` — Bộ kiểm thử tự động kiểm tra khởi tạo cấp bậc công cụ, độ bền tối đa và cơ chế trừ độ bền đến khi gãy.
  - `Game/Assets/_Project/Tests/EditMode/TieredMiningAndDurabilityApplicationTests.cs` — Bộ kiểm thử Use Case kiểm tra đào quặng bằng tay không không rơi quặng, đào đúng cấp cúp rơi quặng và trừ 1 độ bền, gãy cúp xóa ô Hotbar và sinh DroppedItemEntity qua DeathDropService.
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Domain/Items/ToolItem.cs` & `ItemStack.cs` — Mở rộng độ bền tối đa chuẩn 1.12 (Cúp gỗ: 59, Cúp đá: 131, Cúp kim cương: 1561) và phương thức `TryDamageTool(int damage, out bool isBroken)` đóng gói an toàn.
  - `Game/Assets/_Project/Scripts/Domain/Blocks/BlockType.cs` & `BlockRegistry.cs` — Bổ sung `RequiredToolTier` cho từng loại khối (`Stone`/`CoalOre`: Wood; `IronOre`: Stone; `GoldOre`/`DiamondOre`: Iron).
  - `Game/Assets/_Project/Scripts/Application/World/BlockInteractionService.cs` — Triển khai logic phân cấp khai thác quặng: sai công cụ/thiếu cấp bậc phá khối thành Air nhưng không rơi quặng; trừ độ bền công cụ khi phá khối; liên kết tiêm phụ thuộc với `DeathDropService` để sinh vật phẩm rơi 3D.
  - `Game/Assets/_Project/Scripts/Presentation/Player/PlayerInteractionController.cs` — Kích hoạt phát sinh hạt vỡ khối qua `VoxelParticleEmitter` lấy màu đặc trưng của từng khối từ `ResourcePackView`.
  - `Game/Assets/_Project/Scripts/Presentation/World/ResourcePackView.cs` — Bổ sung phương thức tĩnh `GetBlockColor(BlockId)` lấy mã màu RGB chuẩn xác đại diện cho từng loại khối.
  - `Game/Assets/_Project/Scripts/Presentation/Bootstrap/GameBootstrap.cs` — Tiêm phụ thuộc `DeathDropService` vào `BlockInteractionService`, đồng bộ danh sách `DroppedItemView` với `ActiveDrops`, và khởi tạo `VoxelParticleEmitter`.
  - `Game/Assets/_Project/Scripts/Presentation/UI/SandboxHudView.cs` — Vẽ thanh độ bền mỏng 46px x 4px trực quan dưới đáy ô Hotbar khi công cụ bị hao mòn (Xanh lá `> 60%` ➔ Vàng `> 25%` ➔ Đỏ `≤ 25%`).
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Liskov Substitution Principle (LSP - Tiêu chí 14):** `ToolItem` kế thừa `Item`, ghi đè các thuộc tính `MaxDurability` và `Tier`. Hệ thống túi đồ xử lý `Item` trừu tượng mà không bị vỡ logic.
  - **Single Responsibility Principle (SRP - Tiêu chí 8):** Phân tách độc lập giữa dữ liệu thực thể vật phẩm rơi (`DroppedItemEntity` trong Domain/Application) và hiển thị 3D xoay nhấp nhô / hút nam châm trên Unity (`DroppedItemView` trong Presentation).
  - **Đóng gói dữ liệu (Encapsulation - Tiêu chí 13):** Trường `_durability` trong `ItemStack` là `private readonly/encapsulated`, chỉ có thể biến đổi qua phương thức nghiệp vụ `TryDamageTool` kiểm tra biên hợp lệ.
  - **Dependency Injection (Tiêu chí 2):** Khởi tạo và tiêm `DeathDropService` vào `BlockInteractionService` qua constructor tại `GameBootstrap`, tuân thủ nguyên tắc không dùng Singleton toàn cục.

---

## [v1.1.0] - 2026-11-10 23:20 (+07:00) — Big Update: Quần xã Cây sồi 3D, Hồ nước, Đỉnh tuyết, Mỏ quặng, 20 loại Block, Mob 3D, Khung chọn khối & HUD mở rộng
- **Loại cập nhật:** Minor
- **Phân hệ:** World (A) & Survival (B) & Presentation (Shared)
- **Thêm mới (Added):**
  - `Game/Assets/_Project/Tests/EditMode/WorldDomainTests.cs` — Bổ sung bài test thứ 75 `LivingWorld_ExpandedBlocksOresAndTrees_AreRegisteredAndGeneratedDeterministically` kiểm chứng 10 loại khối mới, cây sồi 3D và mỏ quặng.
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Domain/Contracts/BlockId.cs` & `ItemId.cs` — Mở rộng danh mục lên 20 loại khối (`CoalOre`, `IronOre`, `GoldOre`, `DiamondOre`, `Bricks`, `Glass`, `Bookshelf`, `Glowstone`, `Snow`, `Water`) và `DiamondPickaxe`.
  - `Game/Assets/_Project/Scripts/Domain/Blocks/BlockRegistry.cs` & `ItemRegistry.cs` & `RecipeBook.cs` — Đăng ký đầy đủ 20 loại khối, vật phẩm tương ứng và 10 công thức chế tạo (`Glass`, `Bricks`, `Bookshelf`, `Glowstone`, `DiamondPickaxe`).
  - `Game/Assets/_Project/Scripts/Domain/World/PerlinTerrainGenerator.cs` — Nâng cấp thuật toán sinh thế giới sống động: tự động mọc Cây sồi 3D (thân gỗ `Wood` + tán lá `Leaves` 5×5×3), hồ nước (`Water`), bãi cát (`Sand`), đỉnh núi tuyết (`Snow`) và phân tầng mỏ quặng (`CoalOre`, `IronOre`, `GoldOre`, `DiamondOre`).
  - `Game/Assets/_Project/Scripts/Presentation/World/ResourcePackView.cs` — Ghép đầy đủ 23 ô Texture Atlas (`1..23`) từ gói `OptimumRealism_64x` và hệ màu Procedural 16×16.
  - `Game/Assets/_Project/Scripts/Presentation/Environment/DayNightView.cs` — Bổ sung khối Mặt Trời và Mặt Trăng vuông kiểu Minecraft quay trên bầu trời kèm bóng đổ mềm (`LightShadows.Soft`).
  - `Game/Assets/_Project/Scripts/Presentation/Player/FirstPersonPlayerController.cs` — Tự động khóa tâm chuột FPS (`CursorLockMode.Locked`) khi chơi và mở khóa khi bật bảng Chế tạo (`E` / `C` / `Tab` / `Esc`).
  - `Game/Assets/_Project/Scripts/Presentation/Player/PlayerInteractionController.cs` — Bổ sung khung viền đen 3D (`LineRenderer`) bao quanh khối đang nhắm, tay cầm vật phẩm/khối 3D góc phải dưới có hoạt ảnh vung tay, và hỗ trợ nhấp chuột trái đánh Mob trực tiếp.
  - `Game/Assets/_Project/Scripts/Presentation/Mobs/MobView.cs` & `GameBootstrap.cs` — Dựng mô hình Voxel 3D nhiều bộ phận cho Bò (`Cow`), `Zombie`, `Skeleton` kèm hiệu ứng nháy đỏ khi trúng đòn và tự động sinh đàn Bò quanh đồng cỏ / Zombie ban đêm.
  - `Game/Assets/_Project/Scripts/Presentation/UI/SandboxHudView.cs` — Nâng cấp HUD hiển thị thanh Tim (`♥`), thanh Đói (`♦`), tên khối đang nhắm dưới tâm ngắm, Bàn chế tạo 10 công thức và Kho Khối Mở Rộng (lấy nhanh 20 loại khối vào Hotbar).
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Minh chứng trực tiếp **Open/Closed Principle (OCP - Tiêu chí 12)**: Mở rộng từ 10 lên 20 loại khối, 10 công thức chế tạo và bổ sung sinh Cây cối / Quặng trong `PerlinTerrainGenerator` mà hoàn toàn không phải sửa đổi cấu trúc lưu trữ của `Chunk`, `World`, hay thuật toán `ChunkMeshBuilder`.

---

## [v1.0.4] - 2026-11-10 22:31 (+07:00) — Khắc phục lỗi chữ `"ENABLE CONNECTED TEXTURES"` trên cỏ, sửa góc nắng mặt trời chiếu từ dưới đất lên và ghép viền cỏ cạnh bên
- **Loại cập nhật:** Patch
- **Phân hệ:** World (A) & Presentation (Shared)
- **Thêm mới (Added):**
  - Không
- **Chỉnh sửa (Changed):**
  - `Game/Assets/StreamingAssets/ResourcePacks/OptimumRealism_64x/assets/minecraft/textures/block/grass_block_top.png` — Thay thế file placeholder có chữ `"ENABLE CONNECTED TEXTURES"` của OptiFine bằng texture cỏ thực tế `moss_block.png` 64×64 sạch 100%.
  - `Game/Assets/StreamingAssets/ResourcePacks/OptimumRealism_64x/assets/minecraft/textures/block/bedrock.png` — Thay thế file có chữ `"Optimum Realism"` bằng texture đá nền `deepslate.png` 64×64 sạch.
  - `Game/Assets/_Project/Scripts/Presentation/Environment/DayNightView.cs` — Sửa công thức góc chiếu `Directional Light` từ `(normalizedTime * 360f) - 90f` (khiến mặt trời ở góc âm `-54°` chiếu ngược từ dưới lòng đất lên lúc mới vào game làm tối mặt `Top` và gây ảo giác lõm/lồi) thành góc chiếu từ trên bầu trời xuống (`38° .. 142°`).
  - `Game/Assets/_Project/Scripts/Presentation/World/ResourcePackView.cs` — Bổ sung `TryBuildGrassSideTile` kết hợp nền `dirt.png` với viền cỏ xanh tự nhiên phía trên (loại bỏ màu hồng xám của overlay chưa nhuộm) và thêm viền khối 1px nhẹ (`0.86x`) giúp tách biệt rõ hình khối lập phương 3D.
  - `Game/Assets/_Project/Scripts/Domain/World/PerlinTerrainGenerator.cs` — Khuếch đại biên độ nhiễu Perlin (`* 1.6f`) để địa hình đồi núi có độ cao thấp rõ rệt hơn.
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Đảm bảo tính toàn vẹn hiển thị ở tầng Presentation (`DayNightView`, `ResourcePackView`) khi kết nối với dữ liệu của tầng Domain (`DayNightCycle`, `PerlinTerrainGenerator`).

---

## [v1.0.3] - 2026-11-09 23:45 (+07:00) — Khởi tạo và lưu trữ 4 Scene chuẩn (`MainMenu`, `Game`, `Sandbox_A`, `Sandbox_B`) vào `Assets/_Project/Scenes/`
- **Loại cập nhật:** Patch
- **Phân hệ:** Shared/Setup & Presentation
- **Thêm mới (Added):**
  - `Game/Assets/_Project/Scenes/Game.unity` — Scene chơi chính gắn sẵn `GameBootstrap`, `WorldRoot` (`WorldView`, `ResourcePackView`), `Player`, `HUD`, `Directional Light` (`DayNightView`, `AtmosphereFogView`).
  - `Game/Assets/_Project/Scenes/MainMenu.unity` — Scene khởi đầu dự án.
  - `Game/Assets/_Project/Scenes/Sandbox_A.unity` — Scene thử nghiệm phân hệ World (Thành viên A).
  - `Game/Assets/_Project/Scenes/Sandbox_B.unity` — Scene thử nghiệm phân hệ Survival (Thành viên B).
  - `Game/ProjectSettings/SceneTemplateSettings.json` — Cấu hình Scene Template của Unity Editor.
- **Chỉnh sửa (Changed):**
  - Không
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Hoàn tất đóng gói toàn bộ tài nguyên Scene vật lý được sinh tự động bởi `EditorSceneSetup`, đảm bảo khi clone repo về máy bất kỳ chỉ cần mở `Assets/_Project/Scenes/Game.unity` và nhấn Play là chạy ngay không cần cấu hình lại.

---

## [v1.0.2] - 2026-11-09 23:18 (+07:00) — Ghép lưới Texture Atlas 16×16 từ gói OptimumRealism_64x, nạp đúng gói mặc định từ config.json và tinh chỉnh sương mù
- **Loại cập nhật:** Patch
- **Phân hệ:** World (A) & Presentation (Shared)
- **Thêm mới (Added):**
  - Không
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Application/World/ResourcePackService.cs` — Hỗ trợ tham số tùy chọn `initialPackId = "default"` trên constructor và fallback về `"default"` nếu gói chỉ định không tồn tại.
  - `Game/Assets/_Project/Scripts/Presentation/Bootstrap/GameBootstrap.cs` — Truyền `config.ResourcePack.ActivePack` (`OptimumRealism_64x`) vào `ResourcePackService` khi khởi động thay vì mặc định `default`.
  - `Game/Assets/_Project/Scripts/Presentation/World/ResourcePackView.cs` — Nâng cấp bộ ghép Texture Atlas 16×16 ô khớp với chỉ số UV của `BlockRegistry` (từ `tileIndex` 1..13: `bedrock`, `stone`, `dirt`, `grass_block_top` nhuộm xanh lá, `grass_block_side`, `oak_log`, `oak_log_top`, `oak_leaves`, `sand`, `oak_planks`, `crafting_table_top`, `crafting_table_side`, `cobblestone`), kèm bộ sinh pixel-art màu sắc tự động cho gói `default` và gán cả `_BaseMap` (URP) lẫn `mainTexture` (Standard).
  - `Game/Assets/_Project/Scripts/Presentation/Environment/AtmosphereFogView.cs` — Giảm mật độ sương mù mặc định (`0.0025f` ban ngày / `0.0065f` ban đêm) để nhìn rõ bề mặt texture của các khối ở xa.
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Hoàn thiện cơ chế phối hợp giữa `ChunkMeshBuilder` (Domain tính UV theo lưới 16×16) và `ResourcePackView` (Presentation ghép các tệp `.png` từ gói `OptimumRealism_64x` vào đúng ô `tileIndex` trên `Texture2D` Atlas).

---

## [v1.0.1] - 2026-11-09 23:10 (+07:00) — Sửa lỗi CS1061 thiếu hàm `MobCombatService.ProcessHostileAttacks` khi biên dịch trong Unity Editor
- **Loại cập nhật:** Patch
- **Phân hệ:** Survival (B) & Presentation (Shared)
- **Thêm mới (Added):**
  - `Game/Assets/_Project/Scripts/Application/Survival/MobCombatService.cs` — Bổ sung phương thức `ProcessHostileAttacks(IReadOnlyList<Mob> activeMobs, Player player)` để khớp với lời gọi tại `GameBootstrap.cs(199,32)` và sơ đồ tuần tự số 4.
  - `Game/Assets/_Project/Tests/EditMode/MobCombatAndGameModeServiceTests.cs` — Bổ sung test case thứ 74 `MobCombat_ProcessHostileAttacks_DamagesPlayerOnlyFromHostileMobsInRange`.
- **Chỉnh sửa (Changed):**
  - Không
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Đảm bảo tính nhất quán hợp đồng giữa tầng `Presentation` (`GameBootstrap`) và dịch vụ điều phối Use Case ở tầng `Application` (`MobCombatService`), biên dịch sạch 100% (`0 Error`) cả 4 assembly trong Unity 6000.6.8f1.

---

## [v1.0.0] - 2026-11-09 23:03 (+07:00) — Phát hành Chính thức v1.0.0: Hoàn thiện 100% Dự án, Công cụ Tự động Dựng Scene 1-Click, Bộ Sơ đồ UML (Use Case, Class, 4 Sequence Diagrams) & Cẩm nang Bảo vệ 20/20 Tiêu chí Barem [S2]
- **Loại cập nhật:** Major
- **Phân hệ:** World (A), Survival (B) & Shared/Setup
- **Thêm mới (Added):**
  - `Game/Assets/_Project/Scripts/Presentation/Bootstrap/EditorSceneSetup.cs` — Công cụ Editor (`#if UNITY_EDITOR`) cung cấp 2 menu: `Minecraft OOP -> 1. Auto-Setup Playable Game Scene` (tự động tạo `Directional Light`, `WorldRoot`, `Player` tại `(0, 42, 0)`, `HUD`, `GameBootstrap` và nối sẵn toàn bộ các `SerializedProperty` chỉ trong 1 cú nhấp chuột) và `Minecraft OOP -> 2. Generate All 4 Scenes (MainMenu, Game, Sandbox_A, Sandbox_B)`.
  - `docs/uml/use-case-diagram.md` — Sơ đồ Use Case tổng thể bằng Mermaid (`flowchart LR`) thể hiện 3 tác nhân (`Người chơi Survival`, `Người chơi Creative`, `Hệ thống Tự động`), bảng đặc tả chi tiết 12 Use Case (6 UC Phân hệ A + 6 UC Phân hệ B) ánh xạ chính xác tới từng phương thức điều khiển, và giải thích cơ chế phân quyền tác nhân qua `IGameMode` (Đáp ứng Tiêu chí 1 & 4).
  - `docs/uml/class-diagram.md` — Sơ đồ lớp UML tổng thể bằng Mermaid (`classDiagram`) chứa 35 lớp/interface/struct thực tế, bảng giải thích ý nghĩa thuộc tính của 22 lớp thực thể/giá trị trong tầng Domain, và bảng phân tích đủ 5 mối quan hệ OOP (Kế thừa, Thực thi, Hợp thành, Kết tập, Phụ thuộc) xuyên suốt 2 phân hệ A & B (Đáp ứng Tiêu chí 2, 5, 6).
  - `docs/uml/sequence-diagrams.md` — Bộ 4 Sơ đồ Tuần tự (Sequence Diagrams bằng Mermaid `sequenceDiagram`) khớp 100% thứ tự gọi hàm runtime: (1) Dò tia DDA & Phá khối rơi vật phẩm, (2) Di chuyển sinh Chunk & Dựng lưới Face Culling, (3) Chế tạo vật phẩm Atomic theo R10, (4) Sinh quái ban đêm R11, chiến đấu, chết rơi đồ & hồi sinh R9 (Đáp ứng Tiêu chí 7).
  - `docs/defense-guide.md` — Cẩm nang bảo vệ và vấn đáp toàn diện: Bảng ánh xạ 20/20 tiêu chí Barem [S2], bảng 12 quy tắc nghiệp vụ (R1–R12), phân tích 5 Design Pattern (Strategy, Observer, State, Factory, Repository), hướng dẫn thực hành trực tiếp 3 bài mở rộng code ngay tại bàn vấn đáp trong < 5 phút/bài (Tiêu chí 12), kịch bản Demo 7 bước trên máy và 10 câu hỏi vấn đáp xoáy kèm đáp án mẫu cho Thành viên A & B (Đáp ứng Tiêu chí 3, 8–20).
  - `docs/superpowers/plans/2026-12-07-t5-final-uml-report-and-release-v1.md` — Kế hoạch triển khai chi tiết Tuần T5 & phát hành `v1.0.0`.
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Presentation/Bootstrap/GameBootstrap.cs` — Bổ sung tích hợp `ChunkLoadService` tự động sinh và nạp lưới Chunk theo vị trí di chuyển của người chơi (`UpdateStreamingChunks`), liên kết đầy đủ `FirstPersonPlayerController`, `PlayerInteractionController`, `SandboxHudView` và hỗ trợ phím `F1` xoay vòng cả 3 chế độ `Survival -> Creative -> Adventure`.
  - `README.md` — Cập nhật thống kê hoàn chỉnh của phiên bản `v1.0.0` (73 Unit Tests PASS 100%, 88 files C#, 4 tầng `.asmdef`), bảng phím tắt điều khiển, hướng dẫn sử dụng menu 1-click `EditorSceneSetup` và liên kết tới toàn bộ hồ sơ UML & cẩm nang vấn đáp.
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Đồng bộ hóa 100% Thiết kế UML ↔ Mã nguồn (Tiêu chí 1–8):** Toàn bộ sơ đồ Use Case, Class Diagram (35 lớp) và 4 Sequence Diagrams được trích xuất trực tiếp từ các lớp và phương thức thực tế trong 4 assembly `Minecraft.Domain`, `Minecraft.Application`, `Minecraft.Infrastructure`, `Minecraft.Presentation`.
  - **Pure Dependency Injection & Tự động hóa Scene (Tiêu chí 4, 16, 17):** `GameBootstrap` đóng vai trò Composition Root duy nhất khởi tạo và tiêm phụ thuộc qua constructor mà không dùng bất kỳ Singleton nào; `EditorSceneSetup` sử dụng `SerializedObject` để tự động hóa việc kết nối các View trên Unity Inspector, giúp dự án chạy ngay lập tức trên mọi máy tính.

---

## [v0.6.0] - 2026-11-09 22:48 (+07:00) — Hoàn thành Tuần T4: Hoàn thiện tầng "Nên có" & Đông cứng tính năng (Đổi Resource Pack Runtime, Rơi đồ khi chết & Tự động thu nhặt, Sương mù & Ánh sáng môi trường)
- **Loại cập nhật:** Minor
- **Phân hệ:** World (A), Survival (B) & Presentation (Shared)
- **Thêm mới (Added):**
  - **Phân hệ World & Infrastructure A (Thành viên A):**
    - `Game/Assets/_Project/Scripts/Domain/ResourcePacks/ResourcePackManifest.cs` — Thực thể bất biến lưu thông tin gói tài nguyên (`PackId`, `DisplayName`, `Description`, `PackFormat`, `TileResolution` 16x/64x, `BlockTexturePaths`), kiểm tra hợp lệ đầu vào nghiêm ngặt.
    - `Game/Assets/_Project/Scripts/Domain/Contracts/ITextureAtlasProvider.cs` — Hợp đồng Strategy Pattern cho việc truy vấn và nạp gói tài nguyên (`ProviderName`, `GetAvailablePacks`, `LoadPack`).
    - `Game/Assets/_Project/Scripts/Infrastructure/ResourcePacks/BuiltInAtlasProvider.cs` — Chiến lược 1: gói mặc định `default` 16×16 tích hợp sẵn với đầy đủ ánh xạ texture chuẩn cho toàn bộ `BlockId`.
    - `Game/Assets/_Project/Scripts/Infrastructure/ResourcePacks/FolderResourcePackProvider.cs` — Chiến lược 2: quét thư mục `StreamingAssets/ResourcePacks`, đọc `pack.mcmeta` bằng `System.Text.Json` bọc `try-catch` an toàn, kiểm tra các tệp `.png` trong `assets/minecraft/textures/block/` và tự động fallback sang `BuiltInAtlasProvider` khi thiếu thư mục hoặc lỗi tệp (Tiêu chí 19).
    - `Game/Assets/_Project/Scripts/Application/World/ResourcePackService.cs` — Dịch vụ điều phối Use Case UC06b (Đổi Resource Pack lúc chạy), cho phép hoán đổi `ITextureAtlasProvider` runtime và phát sự kiện Observer `ResourcePackChanged`.
    - `Game/Assets/_Project/Tests/EditMode/ResourcePackTests.cs` — 5 Unit Test NUnit kiểm thử `ResourcePackManifest`, `BuiltInAtlasProvider`, `FolderResourcePackProvider` (đọc thư mục thật/tạm, xử lý `pack.mcmeta` hỏng JSON, thư mục không tồn tại) và `ResourcePackService.SwitchPack`.
  - **Phân hệ Survival & Presentation B (Thành viên B):**
    - `Game/Assets/_Project/Scripts/Domain/Entities/DroppedItemEntity.cs` — Thực thể vật phẩm rơi trên mặt đất kế thừa `Entity` (`DroppedItemEntity : Entity`), đóng gói `ItemStack Payload`, bộ đếm `DespawnTimeSeconds` (mặc định 300s) và ghi đè `Tick(float deltaTime)` để tự hủy khi hết hạn.
    - `Game/Assets/_Project/Scripts/Application/Survival/DeathDropService.cs` — Dịch vụ quản lý `ActiveDrops`, thực thi `DropInventoryOnDeath(Player)` (làm rơi toàn bộ 36 ô túi đồ và xóa sạch túi đồ khi chết ở Survival rồi hồi sinh về `SpawnPoint`, nhưng giữ nguyên túi đồ ở Creative) và `CollectNearbyDrops(Player, pickupRadius = 2.0f)` tự động thu nhặt vật phẩm khi lại gần.
    - `Game/Assets/_Project/Scripts/Presentation/World/ResourcePackView.cs` — MonoBehaviour lắng nghe `ResourcePackService.ResourcePackChanged`, đọc byte ảnh bằng `File.ReadAllBytes` + `ImageConversion.LoadImage` với `FilterMode.Point` và áp dụng lên Material của `WorldView`.
    - `Game/Assets/_Project/Scripts/Presentation/Environment/AtmosphereFogView.cs` — MonoBehaviour lắng nghe `DayNightCycle.PhaseChanged` và `TimeChanged` để nội suy mượt mà màu sương mù (`RenderSettings.fogColor`, `RenderSettings.fogDensity`) và ánh sáng môi trường (`RenderSettings.ambientLight`) giữa Ban ngày, Hoàng hôn, Ban đêm và Bình minh.
    - `Game/Assets/_Project/Tests/EditMode/DeathDropAndAtmosphereTests.cs` — 5 Unit Test NUnit kiểm thử kế thừa và hết hạn của `DroppedItemEntity`, rơi đồ khi chết ở Survival vs giữ đồ ở Creative, và tự động nhặt lại đồ trong bán kính `2.0f`.
    - `docs/superpowers/plans/2026-11-30-t4-resource-packs-drops-polish.md` — Kế hoạch triển khai chi tiết Tuần T4.
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Domain/Environment/DayNightCycle.cs` — Bổ sung bí danh sự kiện `TimeChanged` bên cạnh `TimeUpdated` phục vụ đồng bộ hiệu ứng môi trường.
  - `Game/Assets/_Project/Scripts/Presentation/World/WorldView.cs` — Bổ sung thuộc tính `TerrainMaterial` và phương thức `SetTerrainMaterial` để cập nhật chất liệu đồng loạt cho các `ChunkView` khi đổi gói tài nguyên.
  - `Game/Assets/_Project/Scripts/Presentation/Bootstrap/GameBootstrap.cs` — Khởi tạo `FolderResourcePackProvider` (kèm fallback `BuiltInAtlasProvider`), `ResourcePackService`, `DeathDropService`, tự động rơi đồ khi `Player.Health.Died` và nối phím tắt `F2` để đổi nhanh giữa gói `default` (16x) và `OptimumRealism_64x` (64x) ngay trong game.
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Strategy Pattern & Đảo ngược phụ thuộc (Tiêu chí 9, 10, 11, 16):** `ResourcePackService` làm việc hoàn toàn qua giao diện `ITextureAtlasProvider`, cho phép chuyển đổi giữa gói tích hợp sẵn (`BuiltInAtlasProvider`) và gói đọc từ đĩa (`FolderResourcePackProvider`) lúc runtime mà không sửa đổi tầng nghiệp vụ.
  - **Observer Pattern (Tiêu chí 9, 10, 11):** Khi gọi `ResourcePackService.SwitchPack`, sự kiện `ResourcePackChanged` tự động kích hoạt `ResourcePackView` nạp lại Texture2D; tương tự, `DayNightCycle` phát sự kiện `PhaseChanged` và `TimeChanged` để `AtmosphereFogView` nội suy sương mù mà Domain vẫn thuần C# 100%.
  - **Kế thừa, Đa hình & Phân quyền theo GameMode (Tiêu chí 4, 6, 14):** Mở rộng cây kế thừa `Entity` với `DroppedItemEntity : Entity` bên cạnh `Player` và `Mob`; `DeathDropService` dựa vào `IGameMode.ConsumesItemsOnPlace` để phân biệt hành vi rơi toàn bộ túi đồ ở Survival với việc bảo toàn vật phẩm ở Creative.
  - **Xử lý ngoại lệ an toàn (Tiêu chí 19):** `FolderResourcePackProvider` bọc `try-catch` nhiều lớp khi đọc `pack.mcmeta` và quét thư mục, tự động phục hồi về mô tả mặc định hoặc ủy quyền sang `BuiltInAtlasProvider` khi gặp JSON hỏng hoặc thiếu thư mục.

---

## [v0.5.0] - 2026-11-09 22:36 (+07:00) — Hoàn thành Tuần T3: Mốc 2 – MVP Xong (Lưu/Tải JSON, Đọc cấu hình try-catch, Phân cấp Mob đa hình & AI, Vòng lặp Ngày/Đêm, Spawner R11, GameModes & GameBootstrap Pure DI)
- **Loại cập nhật:** Minor
- **Phân hệ:** World (A), Survival (B) & Presentation (Shared)
- **Thêm mới (Added):**
  - **Phân hệ World & Infrastructure A (Thành viên A):**
    - `Game/Assets/_Project/Scripts/Domain/GameModes/SurvivalMode.cs` — Thực thi `IGameMode` cho chế độ Sinh tồn, chặn phá Bedrock theo Quy tắc R1.
    - `Game/Assets/_Project/Scripts/Domain/GameModes/CreativeMode.cs` — Thực thi `IGameMode` cho chế độ Sáng tạo, miễn nhiễm sát thương, phá được Bedrock, không tốn khối theo Quy tắc R12.
    - `Game/Assets/_Project/Scripts/Domain/GameModes/AdventureMode.cs` — Thực thi `IGameMode` cho chế độ Phiêu lưu (Bài mở rộng luyện thi vấn đáp dòng 12), cấm phá mọi khối địa hình.
    - `Game/Assets/_Project/Scripts/Domain/Configuration/GameConfig.cs` — Các lớp DTO cấu hình thế giới (`WorldConfig`), người chơi (`PlayerConfig`), gói tài nguyên (`ResourcePackConfig`) và `GameConfigDto.CreateDefault()` dự phòng.
    - `Game/Assets/_Project/Scripts/Domain/Contracts/IConfigLoader.cs` — Hợp đồng dịch vụ nạp cấu hình trò chơi từ đĩa (DIP).
    - `Game/Assets/_Project/Scripts/Infrastructure/Config/ConfigLoader.cs` — Cài đặt đọc cấu hình JSON từ file `StreamingAssets/config.json`, bọc `try-catch` an toàn xử lý thiếu file hoặc hỏng JSON, tự động fallback về cấu hình mặc định (Tiêu chí 19).
    - `Game/Assets/_Project/Scripts/Domain/Persistence/BlockChangeDto.cs` — DTO lưu tọa độ và mã khối bị thay đổi (`X, Y, Z, BlockId`).
    - `Game/Assets/_Project/Scripts/Domain/Persistence/InventorySlotDto.cs` — DTO lưu dữ liệu một ô túi đồ (`SlotIndex, ItemId, Count`).
    - `Game/Assets/_Project/Scripts/Domain/Persistence/PlayerSaveDto.cs` — DTO lưu vị trí, máu, đói, chế độ chơi và túi đồ người chơi.
    - `Game/Assets/_Project/Scripts/Domain/Persistence/WorldSaveDto.cs` — DTO tổng thể chứa toàn bộ dữ liệu file lưu thế giới.
    - `Game/Assets/_Project/Scripts/Domain/Contracts/IWorldRepository.cs` — Hợp đồng Repository lưu/tải thế giới (Tiêu chí 16).
    - `Game/Assets/_Project/Scripts/Infrastructure/Persistence/JsonWorldRepository.cs` — Thực thi `IWorldRepository` sử dụng `System.Text.Json`, bọc `try-catch` toàn diện các lỗi I/O ghi đọc đĩa và JSON (Tiêu chí 19).
    - `Game/Assets/_Project/Scripts/Application/World/WorldPersistenceService.cs` — Dịch vụ điều phối Use Case UC05 (Lưu thế giới) và UC06 (Tải thế giới), chuyển đổi 2 chiều giữa Entity/Aggregate Domain và DTO.
    - `Game/Assets/_Project/Tests/EditMode/GameModeTests.cs` — 3 Unit Test NUnit kiểm thử quyền hạn và quy tắc của SurvivalMode, CreativeMode, AdventureMode.
    - `Game/Assets/_Project/Tests/EditMode/ConfigLoaderTests.cs` — 3 Unit Test NUnit kiểm thử đọc file JSON hợp lệ, fallback khi thiếu file và fallback khi file hỏng cú pháp.
    - `Game/Assets/_Project/Tests/EditMode/PersistenceTests.cs` — 3 Unit Test NUnit kiểm thử tính toàn vẹn DTO, khả năng chịu lỗi file hỏng và khôi phục trọn vẹn thế giới/người chơi.
  - **Phân hệ Survival, Mobs, Environment & Presentation B (Thành viên B):**
    - `Game/Assets/_Project/Scripts/Domain/Environment/DayNightPhase.cs` — Enum 4 giai đoạn chu kỳ ngày/đêm (`Day`, `Sunset`, `Night`, `Sunrise`).
    - `Game/Assets/_Project/Scripts/Domain/Environment/DayNightCycle.cs` — Bộ đếm thời gian chu kỳ tuần hoàn thuần C#, cung cấp Observer event `PhaseChanged` và `TimeUpdated`, cờ `IsNight` phục vụ Quy tắc R11.
    - `Game/Assets/_Project/Scripts/Domain/Entities/Mobs/MobType.cs` — Enum phân loại giống loài sinh vật (`Zombie`, `Cow`, `Skeleton`).
    - `Game/Assets/_Project/Scripts/Domain/Entities/Mobs/MobState.cs` — Enum các trạng thái hành vi AI (`Idle`, `Wander`, `Chase`).
    - `Game/Assets/_Project/Scripts/Domain/Entities/Mobs/Mob.cs` — Lớp trừu tượng (`abstract class`) kế thừa `Entity`, chứa chỉ số sinh vật và phương thức ảo thuần `UpdateAI`.
    - `Game/Assets/_Project/Scripts/Domain/Entities/Mobs/Zombie.cs` — Mob thù địch cận chiến kế thừa `Mob`, AI tự động áp sát và chuyển trạng thái `Chase` khi người chơi trong bán kính 16 block.
    - `Game/Assets/_Project/Scripts/Domain/Entities/Mobs/Cow.cs` — Mob hiền lành kế thừa `Mob`, AI chỉ đi dạo tự do (`Wander`), không bao giờ tấn công người chơi.
    - `Game/Assets/_Project/Scripts/Domain/Entities/Mobs/Skeleton.cs` — Mob thù địch tầm xa (Bài mở rộng luyện thi vấn đáp dòng 12), AI giữ khoảng cách an toàn 6 block để tấn công người chơi.
    - `Game/Assets/_Project/Scripts/Domain/Contracts/IMobFactory.cs` — Hợp đồng Factory tạo sinh vật theo mẫu thiết kế Factory Pattern.
    - `Game/Assets/_Project/Scripts/Domain/Entities/Mobs/MobFactory.cs` — Triển khai cụ thể `IMobFactory` tạo đối tượng từ `MobType`.
    - `Game/Assets/_Project/Scripts/Application/Survival/MobSpawnerService.cs` — Dịch vụ điều phối UC12, thực thi triệt để Quy tắc R11 (chỉ spawn Zombie ban đêm, cách người chơi >= 24 block, giới hạn số lượng tối đa).
    - `Game/Assets/_Project/Scripts/Application/Survival/MobCombatService.cs` — Dịch vụ điều phối UC08 (Chiến đấu với Mob), kiểm tra cự ly va chạm, xét quyền miễn nhiễm ở Creative (Quy tắc R12) và kích hoạt tử vong khi máu về 0 (Quy tắc R9).
    - `Game/Assets/_Project/Scripts/Application/Survival/GameModeService.cs` — Dịch vụ điều phối UC11 (Đổi GameMode), chuyển đổi trạng thái người chơi an toàn giữa Survival, Creative, Adventure.
    - `Game/Assets/_Project/Scripts/Presentation/Environment/DayNightView.cs` — MonoBehaviour kết nối Observer với `DayNightCycle`, điều khiển góc quay Directional Light và cường độ/màu sắc ánh sáng.
    - `Game/Assets/_Project/Scripts/Presentation/Mobs/MobView.cs` — MonoBehaviour liên kết với thực thể `Mob`, đồng bộ vị trí 3D mượt mà và tự tiêu hủy GameObject khi sinh vật chết.
    - `Game/Assets/_Project/Scripts/Presentation/Bootstrap/GameBootstrap.cs` — Điểm khởi động Composition Root, kết nối Dependency Injection toàn bộ 4 tầng kiến trúc bằng tay (Pure DI), không dùng Singleton; tích hợp phím tắt F1 (Đổi GameMode), F5 (Lưu nhanh), F9 (Tải nhanh).
    - `Game/Assets/_Project/Tests/EditMode/DayNightCycleTests.cs` — 3 Unit Test NUnit kiểm thử chu kỳ ngày/đêm và các sự kiện Observer.
    - `Game/Assets/_Project/Tests/EditMode/MobHierarchyTests.cs` — 5 Unit Test NUnit kiểm thử phân cấp Mob, đa hình AI truy đuổi của Zombie, Cow và Skeleton.
    - `Game/Assets/_Project/Tests/EditMode/MobSpawnerTests.cs` — 5 Unit Test NUnit kiểm thử MobFactory và các điều kiện sinh quái theo Quy tắc R11.
    - `Game/Assets/_Project/Tests/EditMode/MobCombatAndGameModeServiceTests.cs` — 5 Unit Test NUnit kiểm thử chiến đấu, miễn nhiễm sát thương ở Creative (R12) và chuyển đổi chế độ chơi (UC11).
    - `docs/superpowers/plans/2026-11-23-t3-mvp-save-load-mobs.md` — Kế hoạch triển khai chi tiết Tuần T3.
- **Chỉnh sửa (Changed):**
  - `Game/Assets/_Project/Scripts/Domain/Entities/Health.cs` — Thêm bí danh `CurrentHealth`, hàm `TakeDamage(amount)` và `SetCurrentHealth(value)` phục vụ khôi phục trạng thái khi nạp save.
  - `Game/Assets/_Project/Scripts/Domain/Entities/Hunger.cs` — Thêm bí danh `CurrentHunger`, `ConsumeHunger(amount)` và `SetCurrentHunger(value)`.
  - `Game/Assets/_Project/Scripts/Domain/Items/Inventory.cs` — Thêm phương thức `Clear()` để làm trống túi đồ trước khi nạp lại dữ liệu từ save file.
  - `Game/Assets/_Project/Scripts/Domain/Items/ItemStack.cs` — Thêm thuộc tính bí danh `Item` trỏ tới `Definition`.
  - `Game/Assets/_Project/Scripts/Domain/Items/ItemRegistry.cs` — Thêm phương thức `GetItem(id)` trỏ tới `Get(id)`.
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **State Pattern & Phân quyền tác nhân (Tiêu chí 4, 9, 10, 11):** Thể hiện sự khác biệt rành mạch giữa các tác nhân (Người chơi Survival, Creative, Adventure) thông qua hợp đồng `IGameMode` và các lớp cụ thể `SurvivalMode`, `CreativeMode`, `AdventureMode`, loại bỏ hoàn toàn câu lệnh `if/else` phân tán trên View.
  - **Factory Pattern (Tiêu chí 9, 10, 11):** `MobFactory` đóng gói khởi tạo các lớp con `Zombie`, `Cow`, `Skeleton` từ `MobType`, giúp `MobSpawnerService` không phụ thuộc vào các constructor cụ thể.
  - **Kế thừa & Đa hình (Tiêu chí 6, 14, 15):** Cây phân cấp `Entity -> Mob -> (Zombie, Cow, Skeleton)` cho phép quản lý danh sách sinh vật thống nhất qua kiểu cha `Mob` (LSP), trong khi mỗi loài tự quyết định hành vi AI và tầm đánh riêng biệt qua `UpdateAI` (Polymorphism).
  - **Repository Pattern & DIP (Tiêu chí 16):** `WorldPersistenceService` phụ thuộc vào `IWorldRepository`, cho phép chuyển đổi định dạng lưu từ JSON sang nhị phân mà không sửa đổi một dòng logic nghiệp vụ nào.
  - **Xử lý ngoại lệ an toàn & Khả năng chịu lỗi (Tiêu chí 19):** Cả `ConfigLoader` và `JsonWorldRepository` đều được bọc `try-catch` nhiều tầng, xử lý biệt hóa `JsonException` và `IOException`, tự động fallback cấu hình mặc định giúp game không bao giờ sập khi gặp file hỏng.
  - **Pure Dependency Injection (Tiêu chí 4, 8, 16):** Tuyệt đối không dùng Singleton cho logic nghiệp vụ; toàn bộ các phân hệ được `GameBootstrap` khởi tạo và tiêm thủ công qua constructor.

---

## [v0.4.0] - 2026-11-09 22:10 (+07:00) — Hoàn thành Tuần T2: Mốc 1 – Sandbox chơi được (Dò tia Voxel, Tương tác Thế giới, Sinh tồn, Chế tạo & HUD)
- **Loại cập nhật:** Minor
- **Phân hệ:** World (A) & Survival (B)
- **Thêm mới (Added):**
  - **Phân hệ World & Application A (Thành viên A):**
    - `Game/Assets/_Project/Scripts/Domain/World/VoxelRaycastHit.cs` — Struct bất biến (`readonly struct`) lưu trữ kết quả va chạm dò tia Voxel (`IsHit`, `BlockPosition`, `AdjacentPosition`, `HitFace`, `Distance`).
    - `Game/Assets/_Project/Scripts/Domain/World/VoxelRaycaster.cs` — Thuật toán 3D DDA (Amanatides & Woo) thuần C# với `System.Numerics.Vector3`, giới hạn tầm với 5.0 block theo Quy tắc R7.
    - `Game/Assets/_Project/Scripts/Application/World/BlockInteractionService.cs` — Dịch vụ điều phối UC03 (Phá block) và UC04 (Đặt block), thực thi Quy tắc R1 & R12 (Bedrock ở Survival vs Creative), R2 (chặn đặt đè lên chân/đầu người chơi), R3 (biên độ cao) và R5 (rơi vật phẩm vào túi đồ).
    - `Game/Assets/_Project/Scripts/Application/World/ChunkLoadResult.cs` — Gói dữ liệu kết quả sau chu kỳ nạp/gỡ Chunk.
    - `Game/Assets/_Project/Scripts/Application/World/ChunkLoadService.cs` — Dịch vụ điều phối UC02 (Sinh và khám phá Chunk theo vị trí người chơi), tự động giải phóng các Chunk ngoài bán kính tầm nhìn.
    - `Game/Assets/_Project/Tests/EditMode/VoxelInteractionTests.cs` — Bộ 6 Unit Test NUnit kiểm thử thuật toán DDA raycast và các dịch vụ tương tác khối, nạp Chunk.
  - **Phân hệ Survival, Crafting & Presentation B (Thành viên B):**
    - `Game/Assets/_Project/Scripts/Domain/Entities/Health.cs` — Đóng gói máu (0..Max), miễn nhiễm sát thương ở Creative (Quy tắc R12), phát sự kiện `HealthChanged` và `Died` (Quy tắc R9).
    - `Game/Assets/_Project/Scripts/Domain/Entities/Hunger.cs` — Đóng gói thanh đói, chu kỳ 4.0s: đói = 0 trừ máu, đói >= 18 hồi máu (Quy tắc R8).
    - `Game/Assets/_Project/Scripts/Domain/Entities/Entity.cs` — Lớp cơ sở trừu tượng (`abstract class`) cho mọi thực thể có vị trí và máu trong không gian 3 chiều.
    - `Game/Assets/_Project/Scripts/Domain/Entities/Player.cs` — Thực thể người chơi kế thừa `Entity`, Hợp thành `Health`/`Hunger`/`Inventory`, State Pattern theo `IGameMode` và phương thức `Respawn()` hồi sinh về SpawnPoint (Quy tắc R9).
    - `Game/Assets/_Project/Scripts/Domain/Crafting/RecipeIngredient.cs` — Struct bất biến đại diện cho thành phần nguyên liệu và số lượng yêu cầu.
    - `Game/Assets/_Project/Scripts/Domain/Crafting/Recipe.cs` — Thực thể công thức chế tạo gồm nguyên liệu đầu vào và sản phẩm đầu ra.
    - `Game/Assets/_Project/Scripts/Domain/Crafting/RecipeBook.cs` — Quan hệ Kết tập `RecipeBook ◇ Recipe`, đăng ký 5 công thức cơ bản (Ván gỗ, Bàn chế tạo, Cúp gỗ, Kiếm gỗ, Cúp đá).
    - `Game/Assets/_Project/Scripts/Application/Survival/CraftingService.cs` — Dịch vụ điều phối UC09 (Chế tạo vật phẩm) theo Quy tắc R10 ("đủ hết hoặc không làm gì" - Atomic Transaction).
    - `Game/Assets/_Project/Scripts/Application/Survival/SurvivalService.cs` — Dịch vụ điều phối UC10 (Ăn thức ăn) và cập nhật nhịp sinh tồn thời gian thực.
    - `Game/Assets/_Project/Scripts/Presentation/World/WorldView.cs` — MonoBehaviour lắng nghe Observer `World.BlockChanged`, quản lý các `ChunkView` và cập nhật lại lưới khi đặt/phá block.
    - `Game/Assets/_Project/Scripts/Presentation/Player/PlayerInteractionController.cs` — Controller bắt phím chuột, dùng `VoxelRaycaster` để phá block (chuột trái), ăn thức ăn / đặt block (chuột phải).
    - `Game/Assets/_Project/Scripts/Presentation/UI/SandboxHudView.cs` — HUD OnGUI kết nối Observer hiển thị tâm ngắm, thanh Máu, thanh Đói, 9 ô Hotbar và bảng chế tạo nhanh.
    - `Game/Assets/_Project/Tests/EditMode/SurvivalAndCraftingTests.cs` — Bộ 5 Unit Test NUnit kiểm thử độc lập hệ thống Máu, Đói, Player, Chế tạo và Sinh tồn.
    - `docs/superpowers/plans/2026-11-09-t2-raycast-interaction-survival-crafting.md` — Kế hoạch triển khai chi tiết Tuần T2.
- **Chỉnh sửa (Changed):**
  - Không
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Dependency Injection & Inversion (Tiêu chí 2, 16):** Toàn bộ các Application Service (`BlockInteractionService`, `ChunkLoadService`, `CraftingService`, `SurvivalService`) nhận các giao diện và thực thể Domain qua constructor, giúp các tầng độc lập hoàn toàn và dễ kiểm thử cô lập.
  - **Quan hệ Kế thừa & Hợp thành (Tiêu chí 6, 14):** `Player : Entity` (Kế thừa); `Player ◆ Inventory, Health, Hunger` (Hợp thành); `RecipeBook ◇ Recipe` (Kết tập).
  - **Thuật toán DDA thuần C# (Tiêu chí 4, 8):** `VoxelRaycaster` chạy độc lập với Unity Physics, bảo đảm tầng Domain tuân thủ `noEngineReferences: true`.
  - **Atomic Transaction (Quy tắc R10):** Phương thức `CraftingService.TryCraft` kiểm tra đầy đủ nguyên liệu trước khi tiến hành trừ, tránh mất mát vật phẩm nếu thiếu nguyên liệu.

---

## [v0.3.1] - 2026-11-09 21:52 (+07:00) — Khôi phục tiêu đề phiên bản v0.2.0 trong CHANGELOG và đồng bộ định dạng xuống dòng cuối file
- **Loại cập nhật:** Patch
- **Phân hệ:** Shared/Setup
- **Thêm mới (Added):**
  - Không
- **Chỉnh sửa (Changed):**
  - `CHANGELOG.md` — Khôi phục dòng phân cách và tiêu đề `## [v0.2.0]` bị ghi đè khi ghép nhật ký Tuần T1.
  - Chuẩn hóa ký tự xuống dòng cuối file (`insert_final_newline = true` theo `.editorconfig`) cho 19 file C# của Tuần T1.
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - Duy trì tính toàn vẹn của tài liệu truy vết phiên bản (`CHANGELOG.md`) và tuân thủ đồng nhất Coding Convention (`.editorconfig`) giữa các thành viên (Tiêu chí 15, 20).

---

## [v0.3.0] - 2026-11-09 20:20 (+07:00) — Hoàn thành Tuần T1: Triển khai Hệ thống World/Chunk/Mesh (Phân hệ A) và Items/Inventory/Player (Phân hệ B)
- **Loại cập nhật:** Minor
- **Phân hệ:** World (A) & Survival (B)
- **Thêm mới (Added):**
  - **Phân hệ World (Thành viên A):**
    - `Game/Assets/_Project/Scripts/Domain/Blocks/BlockFace.cs` — Enum định danh 6 mặt khối (`Top`, `Bottom`, `North`, `South`, `East`, `West`).
    - `Game/Assets/_Project/Scripts/Domain/Blocks/BlockType.cs` — Thực thể kiểu khối, đóng gói toàn bộ thuộc tính, kiểm tra hợp lệ độ cứng và ánh xạ chỉ số texture theo từng mặt.
    - `Game/Assets/_Project/Scripts/Domain/Blocks/BlockRegistry.cs` — Bảng tra cứu danh mục khối, hàm `CreateDefault()` cài đặt Quy tắc R5 (phá Stone rơi Cobblestone, Grass rơi Dirt, Leaves rơi None).
    - `Game/Assets/_Project/Scripts/Domain/World/Chunk.cs` — Cấu trúc dữ liệu khối 16x64x16 với mảng 1D tối ưu hóa cache, quản lý cờ trạng thái bẩn `IsDirty` và kiểm tra biên tọa độ nghiêm ngặt.
    - `Game/Assets/_Project/Scripts/Domain/World/FlatTerrainGenerator.cs` — Thực thi `ITerrainGenerator` (Strategy Pattern) cho địa hình phẳng phục vụ kiểm thử và sandbox.
    - `Game/Assets/_Project/Scripts/Domain/World/PerlinTerrainGenerator.cs` — Thực thi `ITerrainGenerator` bằng thuật toán nhiễu Perlin thuần C# tất định kết hợp đa thức nội suy mượt bậc 5 (không phụ thuộc UnityEngine).
    - `Game/Assets/_Project/Scripts/Domain/World/World.cs` — Thực thi `IWorldReader` và `IWorldWriter` (quan hệ Hợp thành `World ◆ Chunk`), quản lý sinh/tải Chunk, kiểm soát biên độ cao (Quy tắc R3) và phát sự kiện `BlockChanged` (Observer Pattern).
    - `Game/Assets/_Project/Scripts/Domain/World/ChunkMeshData.cs` — Gói hình học lưới 3D thuần C# (`Vertices`, `Triangles`, `Uvs`, `Normals`) sử dụng `System.Numerics`.
    - `Game/Assets/_Project/Scripts/Domain/World/ChunkMeshBuilder.cs` — Thuật toán dựng lưới với Face Culling loại bỏ mặt khuất kề nhau, giảm mạnh số lượng tam giác render.
    - `Game/Assets/_Project/Tests/EditMode/WorldDomainTests.cs` — Bộ 9 Unit Test NUnit kiểm thử độc lập phân hệ World.
  - **Phân hệ Survival & Presentation (Thành viên B):**
    - `Game/Assets/_Project/Scripts/Domain/Items/ToolType.cs` — Enum phân loại công cụ (`None`, `Pickaxe`, `Axe`, `Shovel`, `Sword`).
    - `Game/Assets/_Project/Scripts/Domain/Items/ItemUseContext.cs` — Parameter Object đóng gói ngữ cảnh kích hoạt vật phẩm.
    - `Game/Assets/_Project/Scripts/Domain/Items/Item.cs` — Lớp trừu tượng định nghĩa vật phẩm, kiểm soát số lượng xếp chồng 1..64 (Quy tắc R6) và phương thức thuần ảo đa hình `Use()`.
    - `Game/Assets/_Project/Scripts/Domain/Items/BlockItem.cs` — Lớp con kế thừa `Item`, ghi đè `Use()` kiểm tra ô trống và đặt khối vào thế giới (Quy tắc R2).
    - `Game/Assets/_Project/Scripts/Domain/Items/ToolItem.cs` — Lớp con kế thừa `Item` với `MaxStackSize = 1` (Quy tắc R6), tính thời gian đào theo loại công cụ và độ cứng khối (Quy tắc R4).
    - `Game/Assets/_Project/Scripts/Domain/Items/FoodItem.cs` — Lớp con kế thừa `Item` với thuộc tính hồi điểm đói và máu (Quy tắc R8).
    - `Game/Assets/_Project/Scripts/Domain/Items/ItemRegistry.cs` — Sổ đăng ký danh mục toàn bộ vật phẩm (BlockItem, ToolItem, FoodItem).
    - `Game/Assets/_Project/Scripts/Domain/Items/ItemStack.cs` — Quan hệ Kết tập `ItemStack ◇ Item`, đóng gói phương thức `Add()` và `Remove()` chống tràn stack.
    - `Game/Assets/_Project/Scripts/Domain/Items/Inventory.cs` — Quản lý 36 ô túi đồ (9 Hotbar + 27 ô chính), tự động cộng dồn trước khi chiếm ô mới, chọn ô Hotbar, sự kiện `InventoryChanged` và phương thức `RemoveItem` atomic (Quy tắc R10).
    - `Game/Assets/_Project/Tests/EditMode/InventoryAndItemsTests.cs` — Bộ 6 Unit Test NUnit kiểm thử đa hình vật phẩm và logic túi đồ.
    - `Game/Assets/_Project/Scripts/Presentation/World/ChunkView.cs` — MonoBehaviour chuyển đổi `ChunkMeshData` sang `UnityEngine.Mesh` gán vào MeshFilter & MeshCollider.
    - `Game/Assets/_Project/Scripts/Presentation/Player/FirstPersonPlayerController.cs` — MonoBehaviour điều khiển FPS camera, di chuyển/nhảy/bay theo `IGameMode.CanFly` (phân quyền tác nhân) và đổi ô Hotbar qua phím 1..9 / con lăn chuột.
    - `docs/superpowers/plans/2026-11-07-t1-world-and-inventory.md` — Kế hoạch triển khai chi tiết Tuần T1.
- **Chỉnh sửa (Changed):**
  - Không
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Kế thừa, Đa hình & Liskov Substitution (Tiêu chí 14):** `BlockItem`, `ToolItem`, `FoodItem` kế thừa lớp cha `Item`, ghi đè phương thức `Use()` để thể hiện các hành vi nghiệp vụ đặc thù nhưng đều có thể thay thế hoàn hảo cho `Item` trong `ItemStack` và `Inventory`.
  - **Quan hệ Hợp thành & Kết tập (Tiêu chí 6):** `World ◆ Chunk` và `Inventory ◆ ItemStack` (Hợp thành - quản lý vòng đời trực tiếp); `ItemStack ◇ Item` (Kết tập - ngăn xếp chỉ giữ tham chiếu tới định nghĩa vật phẩm).
  - **Strategy Pattern (Tiêu chí 9, 10, 11):** Thuật toán sinh địa hình phân tách thành `FlatTerrainGenerator` và `PerlinTerrainGenerator` cùng thực thi `ITerrainGenerator`, dễ dàng thay đổi chiến lược sinh thế giới lúc runtime.
  - **Observer Pattern (Tiêu chí 9, 10, 11):** Sử dụng C# event `World.BlockChanged` và `Inventory.InventoryChanged` giúp tầng Domain phát tín hiệu mà không hề biết tới UI hay GameObject tầng Presentation.
  - **Single Responsibility & Face Culling (Tiêu chí 15):** `Chunk` chỉ giữ dữ liệu khối, `ChunkMeshBuilder` đảm nhận dựng hình và khử mặt khuất tiếp xúc giữa các khối kề nhau.
  - **Atomic Transaction (Quy tắc R10):** Phương thức `Inventory.RemoveItem` kiểm tra đủ tổng số lượng trước khi tiến hành trừ, đảm bảo nguyên tắc chế tạo không bị mất vật phẩm nửa chừng nếu thiếu tài nguyên.

---

## [v0.2.0] - 2026-11-07 11:09 (+07:00) — Hoàn thành Tuần T0: Chuẩn hóa Unity 6000.6.8f1, tích hợp Resource Pack và xây dựng Bộ Hợp đồng chung tầng Domain
- **Loại cập nhật:** Minor
- **Phân hệ:** Shared/Setup (Hợp đồng chung giữa Thành viên A & Thành viên B)
- **Thêm mới (Added):**
  - `Game/ProjectSettings/ProjectVersion.txt` — Chốt phiên bản Unity Editor `6000.6.8f1 (237b6593792b)` có sẵn trên máy.
  - `Game/Assets/_Project/Scripts/Domain/Contracts/ChunkCoord.cs` — Kiểu giá trị bất biến (`readonly struct`) biểu diễn tọa độ Chunk 2D `(X, Z)`, thực thi `IEquatable<ChunkCoord>`.
  - `Game/Assets/_Project/Scripts/Domain/Contracts/BlockPos.cs` — Kiểu giá trị bất biến biểu diễn tọa độ khối 3D `(X, Y, Z)` thuần C# thay thế `Vector3Int`, hỗ trợ phép chia `FloorDiv`/`FloorMod` xử lý chính xác tọa độ âm khi quy đổi sang `ChunkCoord` và tọa độ cục bộ.
  - `Game/Assets/_Project/Scripts/Domain/Contracts/BlockId.cs` — Enum định danh các loại khối (`byte`, `Air = 0`, `Bedrock = 1`, `Stone`, `Dirt`, `Grass`, `Wood`, `Leaves`, `Sand`, `Planks`, `CraftingTable`, `Cobblestone`).
  - `Game/Assets/_Project/Scripts/Domain/Contracts/ItemId.cs` — Enum định danh vật phẩm (`ushort`), đồng bộ mã số 1-1 với `BlockId` cho dải `1..99` và tách dải công cụ (`100+`), thức ăn (`200+`).
  - `Game/Assets/_Project/Scripts/Domain/Contracts/BlockChangedEventArgs.cs` — Gói dữ liệu sự kiện bất biến dùng cho Observer Pattern khi khối trong thế giới thay đổi.
  - `Game/Assets/_Project/Scripts/Domain/Contracts/IWorldReader.cs` — Hợp đồng chỉ đọc trạng thái thế giới (`MaxHeight`, `IsInBounds`, `GetBlock`, sự kiện `BlockChanged`).
  - `Game/Assets/_Project/Scripts/Domain/Contracts/IWorldWriter.cs` — Hợp đồng ghi/cập nhật khối trong thế giới (`SetBlock`).
  - `Game/Assets/_Project/Scripts/Domain/Contracts/ITerrainGenerator.cs` — Hợp đồng Strategy Pattern cho thuật toán sinh địa hình theo seed (`GetBlockAt`).
  - `Game/Assets/_Project/Scripts/Domain/Contracts/IGameMode.cs` — Hợp đồng State Pattern & phân quyền tác nhân giữa Survival và Creative (`CanTakeDamage`, `ConsumesItemsOnPlace`, `InstantBreak`, `CanFly`, `CanBreakBlock`).
  - `Game/Assets/_Project/Tests/EditMode/DomainContractsTests.cs` — Bộ 10 Unit Test NUnit kiểm thử toàn diện hợp đồng chung tầng Domain.
  - `docs/superpowers/plans/2026-11-07-t0-setup-and-domain-contracts.md` — Kế hoạch triển khai chi tiết Tuần T0 theo quy trình TDD.
- **Chỉnh sửa (Changed):**
  - `docs/brainstorm.md`, `README.md` — Cập nhật yêu cầu phiên bản Unity sang `6000.6.8f1` (hoặc bản Unity 6 mới nhất thống nhất giữa 2 máy).
  - `Game/Assets/StreamingAssets/config.json` — Bổ sung cấu hình `OptimumRealism_64x` vào danh sách resource pack.
  - `Game/Assets/_Project/Scripts/Domain/Contracts/ChunkCoord.cs` — Chuẩn hóa XML comment hoàn toàn sang tiếng Việt thuần.
  - Tối ưu gói `Game/Assets/StreamingAssets/ResourcePacks/OptimumRealism_64x`: chỉ giữ lại `pack.mcmeta`, `pack.png`, `credits.txt` và texture khối gốc trong `textures/block/`, loại bỏ các file normal/specular map và các thư mục chưa dùng để giảm dung lượng xuống ~9.1 MB; dọn sạch index git bị stage nhầm từ thư mục ngoài.
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Đóng gói & Bất biến (Encapsulation & Immutability - Tiêu chí 13):** Mọi trường dữ liệu trong `BlockPos`, `ChunkCoord`, `BlockChangedEventArgs` đều là `private readonly`, truy cập qua Property và có kiểm tra hợp lệ đầu vào (`chunkWidth <= 0` ném `ArgumentOutOfRangeException`).
  - **Phân tách Interface & Đảo ngược phụ thuộc (ISP & DIP - Tiêu chí 15, 16):** Tách `IWorldReader` khỏi `IWorldWriter` để các lớp chỉ đọc (AI Mob, Raycaster, MeshBuilder) không thể làm hỏng dữ liệu khối; giúp Thành viên B tạo thế giới giả lập (`FakeContractWorld`) để test độc lập mà không cần chờ Thành viên A code xong `World`.
  - **Mẫu thiết kế (Strategy, Observer, State - Tiêu chí 4, 9, 10, 11):** Định nghĩa rõ hợp đồng `ITerrainGenerator` (Strategy), `IWorldReader.BlockChanged` (Observer) và `IGameMode` (State + Phân quyền tác nhân Survival/Creative).

---

## [v0.1.0] - 2026-11-07 10:08 (+07:00) — Khởi tạo kế hoạch Brainstorm, Rule AI và khung kiến trúc 3 tầng Unity
- **Loại cập nhật:** Minor (Khởi tạo dự án `v0.1.0`)
- **Phân hệ:** Shared/Setup (Cả 2 thành viên A & B)
- **Thêm mới (Added):**
  - `docs/brainstorm.md` — Tài liệu tổng hợp toàn bộ tiêu chí barem [S2], phạm vi MVP/Nên có/Mở rộng, danh sách 21 lớp thực thể, 4 Design Pattern, 12 quy tắc nghiệp vụ, lộ trình 5,5 tuần và ánh xạ 20 tiêu chí.
  - `AGENTS.md` — Quy tắc bắt buộc cho AI: tự động cập nhật `CHANGELOG.md` kèm ngày giờ, đánh số phiên bản Major/Minor/Patch, và giữ nghiêm ngặt ranh giới 4 tầng `.asmdef` + chuẩn OOP.
  - `CHANGELOG.md` — File nhật ký theo dõi từng phiên bản cập nhật của dự án.
  - `README.md` — Hướng dẫn cấu trúc dự án, cách cài Unity 6.3 LTS (`6000.3.28f1`) và cấu hình Git cho 2 thành viên.
  - `.gitignore`, `.editorconfig` — Bộ lọc file rác Unity/macOS và chuẩn định dạng code C# thống nhất giữa 2 máy.
  - `Game/Assets/_Project/Scripts/Domain/Minecraft.Domain.asmdef` — Assembly tầng Domain (bật `noEngineReferences: true` để trình biên dịch chặn mọi phụ thuộc vào `UnityEngine`).
  - `Game/Assets/_Project/Scripts/Application/Minecraft.Application.asmdef` — Assembly tầng Application (chỉ phụ thuộc `Minecraft.Domain`).
  - `Game/Assets/_Project/Scripts/Infrastructure/Minecraft.Infrastructure.asmdef` — Assembly tầng Infrastructure (lưu/tải file, đọc config, resource pack).
  - `Game/Assets/_Project/Scripts/Presentation/Minecraft.Presentation.asmdef` — Assembly tầng Presentation (MonoBehaviour, ScriptableObject, UI).
  - `Game/Assets/_Project/Tests/EditMode/Minecraft.Domain.Tests.asmdef` — Assembly kiểm thử NUnit EditMode.
  - `Game/Assets/StreamingAssets/config.json` — File cấu hình thông số thế giới, người chơi và resource pack (đáp ứng tiêu chí tách file cấu hình, không gán cứng đường dẫn).
  - Cây thư mục con trong `Game/Assets/_Project/` (`World`, `Blocks`, `Entities`, `Items`, `Crafting`, `GameModes`, `Data`, `Scenes`, `Prefabs`, `Art`).
- **Chỉnh sửa (Changed):**
  - Không
- **Xóa bỏ (Removed):**
  - Không
- **Giải thích OOP / AI (dùng khi vấn đáp):**
  - **Kiến trúc phân tầng (Tiêu chí 8):** Tách 4 file `.asmdef` giúp kiểm soát chiều gọi lệnh ngay từ trình biên dịch: `Presentation -> Application -> Domain`, trong đó `Domain` là C# thuần không chạm tới `UnityEngine`, giúp viết ≥20 Unit Test dễ dàng và chứng minh rõ ranh giới hệ thống (Tiêu chí 4, 18).
  - **Quản lý cấu hình & đường dẫn tương đối (Tiêu chí 17, 19):** Đặt `config.json` trong `StreamingAssets` để khi build ra macOS hoặc Windows đều đọc được qua `Application.streamingAssetsPath`.
