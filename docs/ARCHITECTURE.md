# Kiến Trúc Hệ Thống — Merge Idle Boss (Unity 2D Portrait)

## 0. KIẾN TRÚC HIỆN HÀNH (2026-12-11) — theo dự án AOGremake

> Người dùng chốt: cấu trúc theo AOGremake (`D:\AOGremake`). Các mục 1-6 bên dưới là bản kế hoạch cũ dựa trên Eatventure/ZBase; phần nào mâu thuẫn với mục 0 thì **mục 0 thắng**. Chi tiết thư mục/namespace: `AGENTS.md` mục 3-5.

```mermaid
flowchart TD
    subgraph Scene["Assets/Scenes/Main.unity: Main Camera, EventSystem, StageController"]
        SC["StageController"]
        AR["Arena (gốc scene, Canvas riêng sortingOrder 0)"]
    end
    subgraph DDOL["DontDestroyOnLoad (UIManager tự tạo lúc chạy)"]
        UIM["[Core] UIManager > NavigatorRootCanvas (10): Screens, [Pool] Screens, Modals, [Pool] Modals, Activities, [Pool] Activities"]
    end
    RES_ARENA["Resources/Gameplay/Arena.prefab (ArenaView)"]
    RES_UI["Resources/UI/*.prefab (HudScreen, OfflineRewardModal, BossSelectModal, BossResultModal, ToastActivity)"]
    GAME["MergeGame (C# thuần)"]
    WM["WorldMessenger: UIScope / GameplayScope"]

    SC -->|tạo| GAME
    SC -->|Instantiate vào| AR
    AR --- RES_ARENA
    SC -->|ShowScreen/ShowModal qua UIScope| WM
    WM --> UIM
    UIM -->|AssetLoader.Load| RES_UI
    GAME -->|tin nhắn GameplayScope| WM
    WM --> RES_ARENA
    WM --> RES_UI
    RES_UI -->|BossButtonPressedMessage| WM
    WM --> SC
```

- **Tầng Core** (`Assets/Script/Core`, tự viết, không phụ thuộc ZBase): `UIManager` + `BaseScreen/BaseModal/BaseActivity` + `UIMessages`, `WorldMessenger/Messenger`, `PoolManager`, `AssetLoader`.
- **Tầng game** (`Assets/Script/MergeBoss`): `MergeGame` (logic, phát tin nhắn), `StageController` (điều phối), `ArenaView` (đấu trường UGUI: nền, quái, thành, Boss, bàn merge, hiệu ứng), `HudScreen` (vàng, nút BOSS/RESET, thanh spawn/auto-merge, cột nâng cấp), các popup.
- **Thứ tự vẽ:** canvas của prefab `Arena` (sortingOrder 0) → `NavigatorRootCanvas` (10): `Screens` (HUD trong suốt, chỉ nút/panel nhận chạm) → `Modals` (popup) → `Activities` (toast, trên cùng) — theo hierarchy AOGremake. View ẩn/đóng được tắt và cất vào ngăn `[Pool]` để dùng lại.
- **Prefab + scene sinh bằng code** bởi `Assets/Script/Editor/MergeBossBuilder.cs` (tự chạy khi `BuildVersion` đổi).

Tài liệu kiến trúc chuẩn cho dự án **Merge Idle Boss (2D Portrait)**, kế thừa trực tiếp hạ tầng Core từ `../idle-zombie-outpost/Eatventure`.

---

## 1. Tổng Quan Kiến Trúc 3 Tầng

```mermaid
flowchart TD
    subgraph Infra["Tầng 1: Core Infrastructure (Port từ Eatventure)"]
        GM["GameManager (Bootstrap & Lifecycle)"]
        DC["DataConfigManager (SO / Addressables)"]
        SL["SaveLoadManager (PlayerData + Operations)"]
        TM["TimeManager (IUpdateTime + ServerTime)"]
        PM["PoolManager (AddressGameObjectPool)"]
        WM["WorldMessenger (ZBase Scoped PubSub)"]
        UIM["UIManager (UnityScreenNavigator)"]
    end

    subgraph Gameplay["Tầng 2: Core Gameplay Logic (Thuần C# / Decoupled)"]
        MGM["MergeGameplayManager (Orchestrator)"]
        STAT["PlayerStatManager (EntityStat / Buffs)"]
        BOARD["MergeBoardController (8 Slots, Unlock, Move/Merge/Swap)"]
        SPAWN["TowerSpawnerController (Auto-Spawn Timer)"]
        COMBAT["CombatController (Auto-Fire + 2D Projectile + Hit)"]
        BOSS["BossController (Stage HP, Death, Next Stage)"]
        UPG["UpgradeController (Buy Upgrade + Recalc Stats)"]
        OFF["OfflineProgressService (AFK Time & Reward)"]
    end

    subgraph View["Tầng 3: 2D Presentation & Portrait UI"]
        ARENA["2D Arena & Board View (Top Boss / Bottom 8 Slots)"]
        INPUT["DragMerge2DInputHandler (EventSystem / ScreenToWorld)"]
        HUD["GameplayScreen HUD (Stage, Boss HP, Gold, Spawn Bar)"]
        MODALS["Modals (Upgrades, OfflineReward, UnlockSlot)"]
    end

    GM --> MGM
    DC --> MGM
    SL --> MGM
    TM --> SPAWN
    TM --> COMBAT
    TM --> OFF

    INPUT --> BOARD
    SPAWN --> BOARD
    BOARD --> COMBAT
    COMBAT --> BOSS
    BOSS --> SL
    UPG --> STAT
    STAT --> SPAWN
    STAT --> COMBAT
    STAT --> OFF

    BOARD -.-> WM
    BOSS -.-> WM
    UPG -.-> WM
    SL -.-> WM
    WM -.-> ARENA
    WM -.-> HUD
    WM -.-> MODALS
    PM --> ARENA
    UIM --> HUD
    UIM --> MODALS
```

### Quản lý UI: 1 scene, 100% prefab, `UIManager` 3 ngăn
- Scene `Main.unity` chỉ chứa Camera, EventSystem, Canvas và `UIManager`; mọi màn/popup/thông báo là **prefab** do `UIManager` Instantiate vào đúng ngăn.
- 3 ngăn (dưới lên trên): `ScreenLayer` (`BaseScreen`) → `ActivityLayer` (`BaseActivity`, toast/banner) → `ModalLayer` (`BaseModal<TData>`, chặn input). Tương ứng thư mục `Prefabs/UI/Screens | Activities | Modals`.
- API: `ShowScreen<T>()`, `ShowActivity<T>()`, `ShowModal<TModal, TData>(data)`, `CloseModal(...)`. Prefab tìm theo kiểu qua `UIPrefabCatalog` (bản thật: Addressables, key = `typeof(T)`).
- Hiện dùng bộ `Base*` tự viết trong `Runtime.UI`; khi port Core sẽ thay bằng `ZBase.UnityScreenNavigator` (xem `docs/CORE_MIGRATION_CHECKLIST.md` mục 0).

### Quy tắc phụ thuộc
1. **Logic tách khỏi View/UI:** `Board`, `Combat`, `Boss`, `Upgrade`, `Offline` không tham chiếu tới UI hay SpriteView; chỉ cập nhật `PlayerData` (qua `*Operation`) và phát sự kiện qua `WorldMessenger`.
2. **UI & 2D View hoàn toàn Reactive:** Nhận PubSub message để render/chạy DOTween animation, và gọi method của Controller khi người chơi thao tác.
3. **Config là Read-Only, PlayerData là Single Source of Truth.**

---

## 2. Thiết Kế Không Gian 2D Màn Hình Dọc (Portrait 9:16 — 1080×1920)

- **Art Direction:** Neon Geometric + **Pixel art** + tông sáng nhiều màu (xem `GAME_DESIGN_TBD.md` mục 1). Hệ quả kỹ thuật: sprite import `Filter Mode = Point`, `Compression = None`, thống nhất `Pixels Per Unit`; camera dùng **Pixel Perfect Camera** (URP 2D) với reference resolution theo 1080 width; sprite placeholder sinh bằng code và nạp qua Addressables.
- **Camera 2D Orthographic cố định** (không cần pan/zoom). Dùng scale theo chiều rộng chuẩn (`1080` width) để bảo toàn bố cục ngang trên mọi tỷ lệ màn hình mobile (`16:9`, `19.5:9`, `20:9`).
- **Sorting Layers đề xuất cho 2D:**
  1. `Background` (nền sân đấu theo Stage)
  2. `Board` (khung 8 ô slot, trạng thái khóa/mở, highlight ô hợp lệ khi kéo)
  3. `Entities` (Boss phía trên, các tháp trên 8 ô phía dưới)
  4. `Projectiles` (đạn 2D bay từ tháp lên Boss)
  5. `VFX` (hiệu ứng merge, hit flash, nổ Boss)
  6. `WorldUI` (floating damage, floating gold, HP bar)
  7. `CanvasUI` (HUD chính, Upgrade panel, Modals, Safe Area với `NotchSolution`)

```text
+-----------------------------------+
|  [Stage N]     [Gold]       [⚙]   |  <- Top Safe Area HUD (~10%)
+-----------------------------------+
|       [=== BOSS HP BAR ===]       |
|            ( 2D BOSS )            |  <- Top Zone: Boss Arena (~32%)
|         Hit VFX / Gold Drop       |
+-----------------------------------+
|  [Slot 0] [Slot 1] [Slot 2] [🔒3] |
|                                   |  <- Mid-Bottom: Merge Board (~28%)
|  [🔒 4  ] [🔒 5  ] [🔒 6  ] [🔒7] |     (8 Slots = 2x4, mở sẵn 0..2)
+-----------------------------------+
|   [ Auto-Spawn: ▓▓▓▓░░ 3.2s ]     |  <- Spawn Progress (~8%)
+-----------------------------------+
|   [Upgrades]   [...]   [...]      |  <- Bottom Panel (~22%)
+-----------------------------------+
```

### Input Kéo-Thả 2D (`DragMerge2DInputHandler`)
- Có 2 lựa chọn triển khai (chọn 1 và giữ đồng nhất):
  - **Phương án A (Khuyến nghị — 2D World + Orthographic Camera):** Board và Boss nằm trong 2D World Space (`SpriteRenderer`); input dùng `PointerDown / Drag / PointerUp` quy đổi `Camera.ScreenToWorldPoint` sang tọa độ slot (kiểm tra bằng khoảng cách tâm slot hoặc `Bounds`, không cần tạo nhiều `Collider2D` nặng).
  - **Phương án B (Pure UGUI):** Toàn bộ Board 8 slot nằm trên Canvas (`GridLayoutGroup` + `IBeginDragHandler / IDragHandler / IEndDragHandler`). Dễ căn lề theo mọi tỷ lệ màn hình, tích hợp thẳng với UI animation.

---

## 3. Data Schema (Config & SaveData)

### 3.1. DataConfig (`Assets/_Game/Scripts/Runtime/DataConfig/`)
- `TowerConfig`: `tier`, `spriteAddress` / `prefabAddress`, `projectileAddress`, `baseDamage` (`BigInteger`), `attackInterval`, `baseGoldPerHit` (`BigInteger`), `projectileSpeed`.
- `StageBossConfig`: `stageId`, `bossPrefabAddress`, `maxHp` (`BigInteger`), `clearBonusGold` (`BigInteger`), `goldDropMultiplier`.
- `BoardConfig`: `totalSlots = 8`, `initialUnlockedSlots = 3`, `SlotUnlockRule[]` (chờ chốt quy tắc mở khóa ở `GAME_DESIGN_TBD.md`).
- `UpgradeConfig`: Danh sách nâng cấp data-driven (`UpgradeId`, `GameStatType`, `StatModifyType`, `maxLevel`, công thức `GetCost(level)`, `GetEffectValue(level)`).
- `GameBalanceConfig`: Giá trị mặc định toàn cục (`baseSpawnInterval`, `minSpawnIntervalCap`, `baseMaxOfflineSeconds`, `baseOfflineEfficiency`, `minOfflineSecondsToShowModal`).

### 3.2. PlayerData (`Assets/_Game/Scripts/Runtime/DataPlayer/`)
4 `BasePlayerComponent` gọn nhẹ:
1. `PlayerResourceData`: `Gold` (`BigInteger`), `Gem` (`BigInteger`).
2. `PlayerMergeBoardData`: `UnlockedSlotCount` (mặc định `3`), `SlotTowerTiers` (`int[8]`, `0` = trống), `HighestTierDiscovered`, `SpawnTimerProgress`.
3. `PlayerStageData`: `CurrentStageId`, `CurrentBossHp` (`BigInteger`), `HighestStageCleared`.
4. `PlayerProgressionData`: `Dictionary<int, int> UpgradeLevels`, `LastOnlineUnixSeconds` (`long`).

---

## 4. PubSub Scopes & Messages (`Assets/_Game/Scripts/Runtime/_PubSub/`)

| Scope | Messages chính |
| :--- | :--- |
| `DataScope` | `GoldChangedMessage`, `ResourceChangedMessage` |
| `MergeBoardScope` | `TowerSpawnedMessage`, `TowerMovedMessage`, `TowerSwappedMessage`, `TowerMergedMessage`, `SlotUnlockedMessage`, `BoardFullStateChangedMessage`, `SpawnTimerUpdatedMessage` |
| `BossScope` | `BossDamagedMessage`, `BossDefeatedMessage`, `StageLoadedMessage` |
| `UpgradeScope` | `UpgradePurchasedMessage`, `StatChangedMessage` |
| `UIScope` | `OfflineRewardReadyMessage`, `ShowFloatingTextMessage` |

---

## 5. Hệ Thống Chỉ Số Mở Rộng (`PlayerStatManager`)

Tái sử dụng trực tiếp `EntityStat` & `EntityStatBig` (từ `Eatventure`) để mọi nguồn buff cộng dồn nhất quán:

```csharp
public enum GameStatType
{
    SpawnInterval = 0,       // Đã chốt: giảm thời gian spawn tháp
    MaxOfflineDuration = 1,  // Đã chốt: tăng thời gian tối đa treo khi tắt máy
    // Các chỉ số mở rộng sẵn sàng bật khi thiết kế thêm:
    MinSpawnTier = 2,
    TowerDamage = 3,
    AttackSpeed = 4,
    GoldGain = 5,
    OfflineProfitRate = 6,
    CritChance = 7,
    CritDamage = 8,
}
```

---

## 6. Công Thức Tính Offline Progress (`OfflineProgressService`)

- `rawOfflineSec = Max(0, TimeManager.NowInSeconds - LastOnlineUnixSeconds)`
- `maxOfflineSec = PlayerStatManager.GetStat(GameStatType.MaxOfflineDuration)`
- `effectiveSec = Min(rawOfflineSec, maxOfflineSec)`
- Tổng thu nhập vàng/giây trên bàn cờ:
  $$\text{GPS}_{\text{board}} = \sum_{i \in \text{OccupiedSlots}} \frac{\text{GoldPerHit}(\text{tier}_i) \times \text{GoldMultiplier}}{\text{AttackInterval}(\text{tier}_i)}$$
- Thưởng vàng treo máy:
  $$\text{OfflineGold} = \text{GPS}_{\text{board}} \times \text{OfflineEfficiency} \times \text{effectiveSec}$$

*(Chi tiết có cho trừ máu Boss khi offline hay không sẽ chốt trong `docs/GAME_DESIGN_TBD.md`.)*
