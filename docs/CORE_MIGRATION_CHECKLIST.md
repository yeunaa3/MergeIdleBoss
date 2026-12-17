# Core Migration Checklist (Từ `../idle-zombie-outpost/Eatventure` sang `MergeIdleBoss`)

Checklist này giúp lập trình viên hoặc AI khác port đúng tầng **Core Infrastructure** sạch sẽ từ `../idle-zombie-outpost/Eatventure`, tuyệt đối **không** mang theo code gameplay cũ (Restaurant/Stalls, Customers, PVP Arena, Looting, Live-Ops Events).

---

> **Cập nhật 2026-12-11 (chiều):** Người dùng chốt đi theo cấu trúc **AOGremake** thay vì port Core từ Eatventure, và chọn "AI viết lại Core theo mô tả". Tầng Core hiện nằm ở `Assets/Script/Core` (UI / PubSub / Pool / Assets), **tự viết, không dùng ZBase**. Checklist port Eatventure bên dưới chỉ còn giá trị tham khảo; thư mục `Assets/_Game` cũ đã bị xóa.

## 0. Package ZBase đang bị gỡ TẠM (2026-12-11)

Sau khi mở project bằng **Unity 6.3 (`6000.3.21f1`)**, các package ZBase gây lỗi nên đã bị xoá khỏi `Packages/manifest.json` để chạy được prototype (`Assets/_Game/Scripts/Runtime/Prototype/`, không dùng ZBase):

1. `com.zbase.unityscreennavigator` — `Modal.cs` cần `Sirenix` (Odin Inspector) mà `Assets/Plugins/Sirenix` chưa được copy (mục 1 bên dưới). Lỗi này xảy ra **trên cả 2022.3 lẫn Unity 6** nếu thiếu Odin.
2. `com.zbase.foundation`, `.pubsub`, `.pooling` — có `[RuntimeInitializeOnLoadMethod] static void Init()` nằm trong **generic class** (`Enum<T>`, `Subscription<TMessage>`...). Unity 6 báo lỗi: "Method 'Init' is in a generic class, but [RuntimeInitializeOnLoad] methods cannot be in generic classes". Các package này viết cho 2022.3.

Dòng đã xoá (khôi phục khi port Core, sau khi chọn xong phiên bản Unity):
```json
"com.zbase.collections.pooled": "https://github.com/Chidt12/ZBase.Collections.Pooled.git?path=Packages/ZBase.Collections.Pooled#2.8.1",
"com.zbase.foundation": "https://github.com/Chidt12/ZBase.Foundation.git?path=Packages/ZBase.Foundation#1.0.5",
"com.zbase.foundation.enum-extensions": "https://github.com/Chidt12/ZBase.Foundation.EnumExtensions.git?path=Packages/ZBase.Foundation.EnumExtensions#1.2.1",
"com.zbase.foundation.pooling": "https://github.com/Chidt12/ZBase.Foundation.Pooling.git?path=Packages/ZBase.Foundation.Pooling#2.3.1",
"com.zbase.foundation.pubsub": "https://github.com/Chidt12/ZBase.Foundation.PubSub.git?path=Packages/ZBase.Foundation.PubSub#1.1.3",
"com.zbase.unityscreennavigator": "https://github.com/Chidt12/ZBase.UnityScreenNavigator.git?path=Packages/ZBase.UnityScreenNavigator#1.5.23",
```
**Quyết định còn mở trước khi port Core:** (a) quay về Unity `2022.3.62f2` (ZBase + Eatventure đang chạy ổn ở đó), hoặc (b) ở Unity 6 và tự sửa/fork ZBase (bỏ `[RuntimeInitializeOnLoadMethod]` khỏi class generic, nếu dùng `com.unity.addressables` 2.x thì kiểm tra API khác 1.22).

---

## 1. Asset Store Plugins cần copy vào `Assets/Plugins/`

Copy các thư mục sau từ `../idle-zombie-outpost/Eatventure/Assets/Plugins/` sang `MergeIdleBoss/Assets/Plugins/`:

- [ ] `Demigiant/` — **DOTween** (animation & tweening)
- [ ] `Sirenix/` — **Odin Inspector** (`SerializedScriptableObject`, `[Button]`, `[ShowIf]`)
- [ ] `CsvReader/` — Attribute & importer đọc CSV vào ScriptableObject
- [ ] `CodeStage/` — **Anti-Cheat Toolkit** (`ObscuredInt`, `ObscuredLong`, `ObscuredBigInt`, `ObscuredPrefs`)
- [ ] `NotchSolution/` — Safe Area cho điện thoại màn hình dọc tai thỏ/Dynamic Island

> **Không copy:** `AllIn13DShader`, `AstarPathfindingProject`, `Cloud Shader`, `FlatKit`, `MeshBaker`, `mobile_touch_camera`, `PathCreator`, `PolyFew`, `Quirky Series Ultimate` (chỉ phục vụ 3D / camera pan-zoom của Eatventure).

---

## 2. Core Scripts cần copy & tinh gọn từ `../idle-zombie-outpost/Eatventure/Assets/_Game/Scripts/Runtime/`

### Copy giữ nguyên (gần như 100%)
- [ ] `_Core/Adapter/Json/` (`JsonService.cs`, các `*Converter.cs` cho `ObscuredBigInt`, `ObscuredInt`, `ObscuredLong`)
- [ ] `_Core/Adapter/Hash/HashService.cs`
- [ ] `_Core/Helper/` (`NumberExtensions.cs`, `TimeExtensions.cs`, `CollectionExtensions.cs`, `UIExtensions.cs` — chứa `SetClickListener`, `CanvasGroupExtensions.cs`, `StringExtensions.cs`, `MathHelper.cs`, `EnumExtensions.cs`, `TransformExtensions.cs`)
- [ ] `_Core/Pool/` (`PoolManager.cs`, `AssetLoader.cs`, `AutoReturnPool.cs`, `ReturnPool*.cs`)
- [ ] `_Manager/Time/` (`TimeManager.cs`, `IUpdateTime.cs`, `TimeConstant.cs`, `TimeTickSecond.cs`)
- [ ] `DataConfig/DataConfigManager.cs` + `IShouldConvertConfig` (lược bỏ các hàm helper riêng như `LoadHelperConfig`)
- [ ] `Gameplay/Character/Stats/EntityStat.cs` & `EntityStatBuff.cs` → chuyển sang `Gameplay/Stats/` (giữ nguyên `EntityStat`, `EntityStatBig`, `StatModifyType`, tinh gọn `EntityBuffSourceType` cho game mới)

### Copy làm mẫu và viết lại phiên bản gọn cho `MergeIdleBoss`
- [ ] `_PubSub/WorldMessenger.cs` — Bỏ `EquipmentSubscriber` cũ, giữ khung `Messenger` + `Initialize()` + `OnApplicationQuit()`.
- [ ] `_Manager/UI/UIManager.cs` & `UIScreenNavigatorLauncher.cs` + `UI/_Base/` (`BaseScreen`, `BaseModal`, `BaseSheet`) — Gỡ các dependency vào `GameplayManager` / `Tutorial` / `HomeProgress` cũ.
- [ ] `DataPlayer/BasePlayerComponent.cs` — Bỏ `[FirestoreData]` / `[FirestoreProperty]` nếu chưa gắn Firebase ở giai đoạn đầu (hoặc giữ dạng interface sẵn sàng mở rộng cloud save sau).
- [ ] `DataPlayer/_Service/Save/DeviceSaveService.cs`, `PrefsWriteBatch.cs`, `_Service/Load/DeviceLoadService.cs` — Làm local save chuẩn (JSON + Anti-Cheat + Hash).
- [ ] `DataPlayer/SaveLoadManager.cs` — Viết bản tinh gọn chỉ quản lý 4 component mới (`Resource`, `Board`, `Stage`, `Progression`).
- [ ] `Gameplay/Offline/OnlineTimer.cs` — Viết bản gọn chỉ cập nhật `LastOnlineUnixSeconds` và kích hoạt auto-save local.
- [ ] `_Manager/GameManager.cs` — Viết bản bootstrap sạch: `Setup()` (60fps, width 1080) → `WorldMessenger` → `DataConfigManager` → `SaveLoadManager` → `TimeManager` → `PoolManager` → `UIManager` → `MergeGameplayManager` → `OfflineProgressService`.

---

## 3. Cấu hình Unity 2D sau khi mở project lần đầu

1. Mở `MergeIdleBoss` bằng **Unity Hub (**Unity 6.3 LTS**, `6000.3.x` mới nhất; Unity sẽ tự nâng package built-in và ghi lại `ProjectVersion.txt`)** để Unity resolve `Packages/manifest.json` và sinh `ProjectSettings/` đầy đủ.
2. Tạo **URP 2D Renderer Asset** (`Assets/_Game/Settings/URP2D/`) và gán trong `Project Settings > Graphics` & `Quality`.
3. Thiết lập **Player Settings**:
   - Default Orientation: `Portrait`
   - Allowed Orientations: chỉ tích `Portrait`
4. Thiết lập **Addressables** (`Window > Asset Management > Addressables > Groups`) và tạo `UnityScreenNavigator` settings trong `Assets/_Game/Settings/UnityScreenNavigator/`.
5. Tạo scene khởi chạy `Assets/_Game/Scenes/Main.unity` (Single Scene Architecture giống Eatventure).
