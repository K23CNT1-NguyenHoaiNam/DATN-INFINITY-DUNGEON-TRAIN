# TÀI LIỆU HƯỚNG DẪN CHUYỂN ĐỔI TOÀN DIỆN SANG UNITY (C#)
## DỰ ÁN: INFINITY DUNGEON TRAIN (ĐỒ ÁN TỐT NGHIỆP)

---

### 1. TỔNG QUAN KIẾN TRÚC MỚI (UNITY 2D C#)

Toàn bộ hệ thống logic trò chơi từ nền tảng Web (TypeScript / Phaser 3) đã được chuyển đổi sang nền tảng **Unity 2022.3 LTS / Unity 6** theo kiến trúc chuẩn công nghiệp:
- **Ngôn ngữ:** C# (.NET / Unity Engine).
- **Mô hình Dữ liệu (Data-Driven):** Kết hợp giữa **ScriptableObjects** (dành cho Designer cấu hình trên Inspector) và **Static Databases/Instances** (cấp phát động an toàn, chống ô nhiễm tham chiếu).
- **Hệ thống Thực thể (Entities):** Chia tách rõ ràng giữa `Controller` (vật lý, máu, sát thương) và `AI Component` (hành vi máy trạng thái).
- **Giao diện Người dùng (UI):** Sử dụng **UGUI (Unity UI) + TextMeshPro** kết hợp giao diện kéo thả (`IDragHandler`, `IBeginDragHandler`, `IEndDragHandler`) và tương tác chuột phải/chuột trái.

---

### 2. CẤU TRÚC THƯ MỤC DỰ ÁN TRÊN UNITY

Dự án đã được tổ chức trực tiếp tại thư mục gốc để mở ngay lập tức trên Unity Hub:

```text
DATN - INFINITY DUNGEON TRAIN/
├── Packages/
│   └── manifest.json             # Khai báo URP, 2D Tilemap, TextMeshPro, Physics2D, UGUI
├── ProjectSettings/
│   └── ProjectVersion.txt        # Phiên bản Unity 2022.3.20f1 / Unity 6
├── Assets/
│   ├── Art/                      # Toàn bộ tài nguyên gốc (Characters, Enemies, Tiles, Weapons, UI, Audio)
│   │   ├── audio/
│   │   ├── characters/
│   │   ├── effects/
│   │   ├── enemies/
│   │   ├── fonts/
│   │   ├── projectiles/
│   │   ├── tiles/
│   │   ├── ui/
│   │   └── weapons/
│   └── Scripts/
│       ├── InfiniteDungeon.asmdef # Unity Assembly Definition giúp biên dịch siêu tốc
│       ├── Core/
│       │   ├── Enums.cs           # Rarity, EnemyRole, WeaponKind, EquipmentSlot, RuneType, PetRole...
│       │   ├── GameConstants.cs   # Bảng hằng số cân bằng, độ bền, tỷ lệ rơi, kích thước phòng
│       │   └── DataModels.cs      # PlayerStats, WeaponStats, EquipmentModifier, SkillData...
│       ├── Data/
│       │   ├── ScriptableObjects/ # WeaponDataSO, EquipmentDataSO, RuneDataSO, PetDataSO, EnemyDataSO...
│       │   ├── Instances/         # WeaponItemInstance, EquipmentItemInstance, RuneItemInstance...
│       │   └── Database/          # WeaponDatabase, EquipmentDatabase, RuneDatabase, PetDatabase, EnemyDatabase...
│       ├── Systems/
│       │   └── RunState.cs        # Trái tim quản lý tiến trình, túi đồ, độ bền, khảm rune, ghép đồ
│       ├── Combat/
│       │   ├── DamageCalculator.cs# Tính toán sát thương, chí mạng, hút máu
│       │   ├── Projectile2D.cs    # Đường đạn vật lý, xuyên thấu, va chạm
│       │   └── StatusEffectManager.cs # Quản lý thiêu đốt, trúng độc, làm chậm, suy yếu
│       ├── Entities/
│       │   ├── PlayerController2D.cs # Di chuyển, auto-attack, chuột trái/phải, phím 1-4, túi đồ B
│       │   ├── EnemyController2D.cs  # Máu quái, nhận đòn, chớp đỏ, rơi đồ, va chạm gây hại
│       │   ├── EnemyAI2D.cs          # Máy trạng thái 6 Role: Cận chiến, Bắn tỉa, Phép AOE, Triệu hồi, Tank, Buff
│       │   └── PetCompanion2D.cs     # Pet đi theo, bắn hỗ trợ, phát hào quang debuff/buff
│       ├── Dungeon/
│       │   ├── CarriageManager.cs    # Tiến trình toa tàu, wave scaling (+15% sát thương), mở cửa
│       │   ├── LootDropManager.cs    # Rơi đồ sàn (đếm lùi 100s tự biến mất), tỷ lệ rơi rương
│       │   └── FloorItemPickup2D.cs  # Vật thể sàn cho phép người chơi bước qua nhặt đồ
│       └── UI/
│           ├── InventorySlotUI.cs    # Ô kéo thả đồ, thanh đo độ bền, đếm stack x10, click chuột phải
│           ├── InventoryUI.cs        # Khung túi đồ B, chỉ số nhân vật, khảm rune, ghép vũ khí/pet
│           └── HUDManager.cs         # Thanh máu, số toa/đợt, hotkey phím 1-4 & chuột phải
└── docs/                             # Tài liệu kiến trúc và hướng dẫn đồ án
```

---

### 3. BẢNG ÁNH XẠ LOGIC (TỪ TYPESCRIPT SANG C# UNITY)

| Hệ thống / Tính năng | TypeScript (Phaser 3) | C# (Unity Engine) |
|---|---|---|
| **Quản lý trạng thái Run** | `RunState.ts` | `Assets/Scripts/Systems/RunState.cs` |
| **Độ bền trang bị & vỡ đồ an toàn** | `takeDamage()`, `GEAR_BASE_DURABILITY` | `RunState.TakeDamage()`, `GameConstants.GEAR_BASE_DURABILITY` |
| **Khảm & tháo Rune** | `socketRuneToGear()`, `unsocketRune()` | `RunState.SocketRuneToGear()`, `RunState.UnsocketRuneFromGear()` |
| **Ghép vũ khí giữ nguyên Rune** | `fuseWeapons()` | `WeaponDatabase.FuseWeapons()` |
| **Cộng dồn thức ăn & Rune (Max 10)** | `addToInventory()` | `RunState.AddToInventory()` |
| **Ghép Pet & bảo toàn 100% chỉ số ăn** | `fusePets()` | `PetDatabase.FusePets()` |
| **Trang bị tối đa 3 Pet** | `equippedPets[0..2]` | `RunState.equippedPets[0..2]` & `PetCompanion2D.cs` |
| **Phân chia 6 Role của Quái** | `EnemyRole` (Melee, Sniper, Caster, Summoner, Tank, Buff) | `EnemyAI2D.cs` xử lý hành vi theo `EnemyRole` |
| **Hồi máu giảm 50% toàn cục** | `heal() * 0.5` | `RunState.Heal()` nhân `HEALING_REDUCTION_FACTOR = 0.50f` |
| **Đồ rơi sàn biến mất sau 100s** | `ITEM_DESPAWN_MS = 100000` | `LootDropManager.cs` (`GameConstants.ITEM_FLOOR_DESPAWN_TIME = 100f`) |
| **Kỹ năng Chuột Phải & Phím 1-4** | `handleActiveSkill()` | `PlayerController2D.cs` (`Input.GetMouseButtonDown(1)` & `KeyCode.Alpha1..4`) |
| **Giao diện kéo thả túi đồ** | `InventoryScene.ts` | `InventoryUI.cs` & `InventorySlotUI.cs` (UGUI EventSystem) |

---

### 4. HƯỚNG DẪN THỰC THI DỰ ÁN TRÊN UNITY EDITOR

#### Bước 1: Mở dự án trong Unity Hub
1. Khởi chạy **Unity Hub**.
2. Nhấn nút **Add** (hoặc **Open**) ➔ **Add project from disk**.
3. Chọn thư mục: `c:\Users\MSI\Documents\DATN - INFINITY DUNGEON TRAIN`.
4. Chọn phiên bản Unity (khuyên dùng **2022.3 LTS** hoặc **Unity 6**).
5. Unity Hub sẽ tự động giải nén Packages từ `Packages/manifest.json` và biên dịch Assembly `InfiniteDungeon.asmdef`.

#### Bước 2: Thiết lập Sorting Layers (Thứ tự hiển thị 2D)
Vào **Edit ➔ Project Settings ➔ Tags and Layers ➔ Sorting Layers**, thêm các layer theo thứ tự từ trên xuống:
1. `Default`
2. `Floor` (Sàn toa tàu)
3. `Obstacles` (Cột đá, thùng gỗ vỡ)
4. `Pickups` (Vàng, XP, Đồ rơi sàn)
5. `Enemies` (Kẻ địch & Boss)
6. `Player` (Người chơi)
7. `Pets` (Thú cưng đồng hành)
8. `Projectiles` (Đạn & Tia phép)
9. `VFX` (Hiệu ứng chém, vòng lửa)
10. `UI` (Canvas giao diện)

#### Bước 3: Thiết lập Input & Canvas
- Hệ thống hỗ trợ cả phím di chuyển truyền thống (`WASD`, mũi tên) và chuột.
- Giao diện túi đồ kích hoạt bằng phím **B**, tạm dừng game và hiển thị lưới kéo thả đồ.
- Các kỹ năng vũ khí Huyền Thoại kích hoạt bằng **Chuột phải**, kỹ năng giáp kích hoạt bằng các nút **1, 2, 3, 4**.
