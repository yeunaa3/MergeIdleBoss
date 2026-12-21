# AGENTS.md — AI Collaboration Guide (Merge Idle Boss)

Tài liệu này dành cho mọi AI agent (Claude Code, Cursor, Codex, Copilot...) tham gia phát triển **Merge Idle Boss**. Đọc tệp này, `docs/ARCHITECTURE.md` và `docs/GAME_DESIGN_TBD.md` trước khi viết code.

## 1. Bối cảnh dự án
- **Thể loại:** Merge Idle + thủ thành (tower defense) + Tướng chủ động, **2D màn hình NGANG (Landscape 16:9, 1920×1080)** — đã đổi từ dọc sang ngang ở bản v34. **Toàn bộ chữ hiển thị là TIẾNG VIỆT ngắn gọn** (người dùng yêu cầu 2026-12-17); tên riêng giữ nguyên (Aldric, Sylva, Aelin, Vexia, Eldoria).
- **Unity:** `Unity 6.3 LTS` (`6000.3.21f1`, URP 2D). Mục tiêu Android.
- **Kiến trúc tham chiếu: dự án `AOGremake` (cùng ổ D, `D:\AOGremake`).** Người dùng chốt (2026-12-11): MergeIdleBoss đi theo cấu trúc của AOGremake — **1 scene, UI bằng prefab trong `Resources/UI`, mở/đóng qua PubSub, đấu trường là prefab riêng do `StageController` tạo**. Tầng Core **port gần nguyên xi từ AOG** (namespace `AOG.Core.*` → `Core.*`) và dùng **ZBase.UnityScreenNavigator + ZBase.Foundation.PubSub thật** (người dùng chốt 2026-12-11). Người dùng đã mở quyền đọc `D:\AOGremake` — khi cần đối chiếu cứ đọc trực tiếp (có `D:\AOGremake\CORE_ARCHITECTURE.md`).
- **Thiết kế chưa chốt hết** — kiểm tra `docs/GAME_DESIGN_TBD.md` trước khi implement rule cân bằng/gameplay; không tự bịa mechanic khi người dùng chưa xác nhận.

## 2a. Game hiện tại (cập nhật 2026-12-17 — ĐỌC TRƯỚC mục 2 bên dưới, mục 2 là bản cũ)
- **5 màn** (Đồng Xanh, Thảo Nguyên Vàng, Thung Lũng Băng, Rừng Bóng Tối, Núi Lửa), mỗi màn 10 đợt cố định, Đợt 5 trùm nhỏ, Đợt 10 trùm màn. Thành có **3 mạng**; hết mạng quay lại Đợt 1 cày vàng. Số ô đất = 5 + số màn (6..10).
- **4 Tướng** (Aldric, Sylva, Aelin, Vexia): kỹ năng chủ động + nội tại, Rune, trang bị, trang phục; **Cửa hàng** (rương, cổ vật); 3 loại tiền: Vàng, Kim Cương, Gem Tím.
- **AUTO của Tướng (`MergeGame.TickHeroAutoPilot`)**: tìm quái gần nhất → có kỹ năng thì tung chiêu → không thì chạy bám đuổi và đánh thường. Người chơi bấm di chuyển tay sẽ HỦY chiêu đang chạy tới (hoàn lại năng lượng) và AUTO nhường tới khi Tướng tới nơi.
- **Quái:** 32 loài thường + 5 trùm màn. Phân loại cận/xa phải khớp art (`GameBalance.MonsterIsRanged`: 01,02,06,10,17,18,23,25,27 đánh xa). Quái thường có 2 trạng thái thật: ĐI (2 khung) và ĐÁNH (gồng đòn → vung đòn), sinh bởi `MonsterIsoArt.GenerateMonsterPose`, ráp trong `MonsterView.SetupStates`.
- **Mở khóa dần (2026-12-21):** xem `docs/GAME_DESIGN_TBD.md` mục cuối; tutorial thực tế có 8 bước, bước 3/4–6 chờ người chơi thua lần 1/lần 2.
- **Hướng dẫn tận tay 7 bước** (`MergeGame.TutorialStep` 1..7, 8 = xong): Gọi tháp → Ghép → Nâng cấp → Ra lệnh cho Tướng → Bật Tự động → Mở Tướng → Nhận quà. Mỗi bước chỉ qua khi người chơi LÀM THẬT. Khung sáng và ngón tay `HudScreen.UpdateTutorialSpotlight` lấy vị trí từ RectTransform thật của nút (`ResolveFocus`/`NormRect`), KHÔNG dùng tọa độ gõ cứng. Đầu ngón trỏ nằm ở góc trên-trái ảnh tay (`HandTipOffset*`). Lời hướng dẫn: `StoryScript.TutorialTitle/TutorialBody`.
- **Cốt truyện "Vương Miện Vỡ"** và hướng dẫn của Sir Aldric nằm hết trong `StoryScript.cs` (Màn 1 là bài hướng dẫn đầy đủ, các màn sau chỉ dạy cơ chế mới).
- **Đấu Trường (offline, 2026-12-17):** nút giữa CỬA HÀNG và CÀI ĐẶT, mở khi qua Màn 1 (`ArenaSystem.IsUnlocked`). 5 lượt/ngày, 6 đối thủ sinh theo ngày (`ArenaSystem.BuildOpponents`), `ArenaModal` (danh sách + THÔNG TIN + 3 trang hướng dẫn một lần) và `ArenaBattleModal` (trận 1v1 tự đánh, mô phỏng `ArenaDuel`). Thưởng: điểm hạng + Kim Cương + Gem Tím. Dữ liệu lưu PlayerPrefs `MIB_ARENA_*`. Art: `ArenaArt.cs`.
- Mục 2 và `docs/GAME_DESIGN_TBD.md` phần đầu (Prestige/Medals/màn dọc) là **bản cũ**, phần cuối tài liệu (v24 → v53 trở đi) mới đúng.

## 2. Core loop (BẢN CŨ — giữ để tham khảo lịch sử)
1. **Idle = xây thành:** tháp tự spawn vào bàn merge 8 ô (lưới 4×2, mở sẵn 3 ô); kéo 2 tháp cùng cấp → 1 tháp cấp +1.
2. **Quái sinh theo thực lực** (tổng DPS bàn), chạy về tòa thành; tháp tự khóa quái gần thành nhất. Quái chết rơi vàng (đôi khi rơi tháp). Quái lọt trừ máu thành; thành hết máu thì trừ vàng (được âm).
3. **Boss là chế độ chủ động:** bấm BOSS → chọn màn → đánh trong thời gian giới hạn; Boss định kỳ đập vài ô, người chơi phải kéo tháp né.
4. **Nâng cấp** (bảng data-driven): Spawn, Damage, Offline, Auto Merge (auto-merge còn có chức năng chống kẹt khi bàn đầy), Castle HP. Vàng từ quái tính theo DPS, không theo máu quái; Boss đập số ô tăng dần 1→2→3 — chi tiết `docs/GAME_DESIGN_TBD.md` mục 2d. HUD có nút Settings (không còn nút Reset).
5. **Treo máy:** nhận vàng theo thời gian tắt máy (clamp theo giới hạn nâng cấp được).

## 3. Kiến trúc bắt buộc (theo AOGremake)
- **MỘT SCENE DUY NHẤT** `Assets/Scenes/Main.unity`. **Không dùng `SceneManager.LoadScene`.**
- **`StageController`** (`Assets/Script/MergeBoss/Core`) điều phối: tạo `MergeGame`, đặt prefab đấu trường `Resources/Gameplay/Arena` vào `ArenaRoot`, mở HUD/popup qua `UIManager`, tick logic.
- **UI:** mọi màn kế thừa `BaseScreen`, popup `BaseModal`, lớp phủ `BaseActivity` (`Assets/Script/Core/UI`). Prefab đặt trong **`Assets/Resources/UI/{Key}.prefab`**.
- **`UIManager` (theo hierarchy AOG, người dùng chụp):** **không đặt trong scene** — tự tạo lúc chạy thành `[Core] UIManager` trong `DontDestroyOnLoad`, dựng `NavigatorRootCanvas` (sortingOrder 100) với 3 container ZBase `Screens` / `Modals` / `Activities` (**Activities trên cùng**) + các ngăn `[Pool]`. View nạp từ `Resources/UI` theo key `"UI/{Tên}"`; khi đóng thì cất vào `[Pool]` để dùng lại — nên `OnInitialize(data)` phải đặt lại toàn bộ trạng thái view. Backdrop modal do container lo (`Resources/DefaultModalBackdrop`), root prefab modal để trong suốt.
- **Vòng đời view (ZBase):** `BaseScreen/BaseModal/BaseActivity` có `OnInitialize(object data)` → `OnShow()` → `OnHide()`; đăng ký PubSub bằng `TrackSubscription(...)` (tự hủy khi đóng); đóng modal bằng `CloseSelf()`. Mỗi view có `public const string ResourceKey = "UI/..."` và (modal/toast) hàm `static Show(data)` phát tin nhắn. Settings: `Resources/UI/UnityScreenNavigatorSettings.asset`, `WindowContainerSettings.asset`.
- **Scene `Main.unity` chỉ có:** `Main Camera`, `EventSystem`, `StageController` (+ `Arena` đặt sẵn để nhìn ở Scene view; `StageController` dùng lại hoặc tạo từ `Resources/Gameplay/Arena`). Prefab `Arena` tự có Canvas riêng **sortingOrder -100** (phải âm: ngăn `Screens` của UIManager dùng overrideSorting orderInLayer 0, nếu Arena cũng 0 thì Arena vẽ đè mất HUD). `NavigatorRootCanvas` dùng CanvasScaler 1080×1920 match width (game dọc; AOG là ngang 1920×1080).
- **Mở/đóng UI qua PubSub**, không gọi thẳng: `WorldMessenger.Publisher.Scope<UIScope>().Publish(new ShowScreenMessage(HudScreen.ResourceKey, data, playAnimation:false), logger: WorldMessenger.QuietLogger)` / `ShowModalMessage` / `ShowActivityMessage` / `Hide*Message`. Dùng helper `BossSelectModal.Show`, `OfflineRewardModal.Show`, `BossResultModal.Show`, `ToastActivity.Show`. Không còn `UIKeys`/`UINavigator`.
- **Logic tách khỏi View:** `MergeGame` là C# thuần, không biết UI; mọi thay đổi phát tin nhắn `GameplayScope` (`GameMessages.cs`). `ArenaView`/`HudScreen` chỉ đọc dữ liệu + nghe tin nhắn; ý định của người chơi gửi ngược bằng tin nhắn (vd `BossButtonPressedMessage`) hoặc gọi API của `MergeGame`.
- **PubSub (ZBase.Foundation.PubSub):** tin nhắn là `readonly struct : IMessage` (`using ZBase.Foundation.PubSub;`), scope là `readonly struct`. Phát: `WorldMessenger.Publisher.Scope<T>().Publish(msg, logger: WorldMessenger.QuietLogger)`; nghe: `WorldMessenger.Subscriber.Scope<T>().Subscribe<TMsg>(handler)`. Luôn lưu `ISubscription` và `Dispose()` (view UI dùng `TrackSubscription`).
- **Pool:** `PoolManager.Instance.Rent(prefab, position, rotation, parent)` / `PoolManager.Instance.Return(gameObject)` (ArenaView bọc bằng `RentFx/ReturnFx`).
- **Asset nạp theo tên:** `AssetLoader.Load<T>(path)` (bọc `Resources.Load` + cache). Chỉ thứ cần nạp bằng tên mới đặt trong `Resources/`.
- **Số lớn:** `System.Numerics.BigInteger` cho vàng, máu, sát thương, giá; định dạng bằng `NumberFormat.Format()`.
- **Đấu trường hiện là UGUI** (prefab UI trong `ArenaRoot` của Canvas), chưa phải world-space.

## 4. Cấu trúc thư mục
```
Assets/
  Scenes/Main.unity                 Scene duy nhat (do Editor builder sinh)
  Script/
    Core/                           Ha tang dung chung, khong biet gi ve gameplay
      UI/       UIManager, BaseUIView, BaseScreen, BaseModal, BaseActivity, UIMessages (+UINavigator), SafeAreaFitter, UIExtensions
      PubSub/   WorldMessenger, Messenger, IMessage/ISubscription
      Pool/     PoolManager, GameObjectPool, PooledObject
      Assets/   AssetLoader
    MergeBoss/                      Logic + UI game
      Core/     MergeGame, GameBalance, PlayerData(+SaveService), NumberFormat, GameMessages, StageController
      Data/     ArtConfig (ScriptableObject)
      Arena/    ArenaView, SlotView, MonsterView
      UI/       HudScreen, UpgradeRowView, OfflineRewardModal, BossSelectModal, BossResultModal, ToastActivity, UIKeys
    Editor/     MergeBossBuilder (sinh sprite/prefab/scene), ArtGenerator (ve pixel-art bang code), UIBuildKit, MergeBossMenu, MergeBossAutoBuild
  Resources/
    UI/         HudScreen, OfflineRewardModal, BossSelectModal, BossResultModal, ToastActivity (prefab)
    Gameplay/   Arena (prefab dau truong)
  Prefabs/      Prefab con khong nap theo ten: Slot, UpgradeRow, Monster, FxImage, FxText
  Art/Sprites/  PNG sinh boi ArtGenerator
  Data/         ArtConfig.asset, BuildVersion.txt
```
- **Namespace:** `Core.UI`, `Core.PubSub`, `Core.Pool`, `Core.Assets`; `MergeBoss.Core`, `MergeBoss.Data`, `MergeBoss.Arena`, `MergeBoss.UI`, `MergeBoss.EditorTools`.
- Lưu ý C#: bên trong `namespace MergeBoss.*` **không viết tên đủ `Core.X`** (sẽ hiểu thành `MergeBoss.Core`); chỉ dùng `using Core.X;` ở đầu file.

## 5. Prefab và scene được SINH BẰNG CODE
- Prefab/sprite/scene do `Assets/Script/Editor/MergeBossBuilder.cs` sinh ra. **Sửa layout = sửa builder** rồi tăng `MergeBossBuilder.BuildVersion`; `MergeBossAutoBuild` tự build lại khi Unity biên dịch xong. Chỉnh tay trong Unity sẽ bị ghi đè ở lần build sau.
- Menu Unity **Merge Idle Boss**: Build Prototype, Play Prototype, Open Main Scene, Reset Save, Fake Offline (+1 hour).
- Bài học: sau `EditorSceneManager.NewScene` phải **nạp lại asset bằng `AssetDatabase.LoadAssetAtPath`** trước khi gán vào scene (Unity giải phóng asset không còn tham chiếu → gán ra `{fileID: 0}`).

## 6. Coding conventions
- Nút bấm: `button.SetClickListener(...)` (Core.UI.UIExtensions), không `onClick.AddListener`.
- Timer/tick: `StageController.Update` gọi `MergeGame.Tick` + `ArenaView.Tick` (chưa có TimeManager riêng).
- Định dạng số thập phân luôn dùng `CultureInfo.InvariantCulture` (máy người dùng locale tiếng Việt).
- Không dùng `Rigidbody` cho đạn: nội suy `Vector3.MoveTowards`.
- Package: dùng đúng bộ của AOG (`Packages/manifest.json`): UniTask 2.5.10, Input System 1.20 (`activeInputHandler: 1`, EventSystem dùng `InputSystemUIInputModule`), `com.zbase.foundation` + `com.zbase.foundation.pubsub` (embedded trong `Packages/`), `com.zbase.collections.pooled` và `com.zbase.unityscreennavigator` (fork Zitga-Tech qua git). Không dùng Odin.

## 7. Kiểm tra biên dịch (không cần mở Unity)
Từ khi dùng ZBase/Input System, `dotnet build` ngoài Unity **không còn đáng tin** cho tới khi Unity resolve package và sinh lại csproj (Rider báo `Cannot resolve symbol 'ZBase'` là bình thường trước lúc đó). Hãy mở Unity, đợi import xong rồi xem Console.

## 8. Tài liệu tham chiếu
- Kiến trúc chi tiết: `docs/ARCHITECTURE.md`
- Thiết kế đã chốt / còn mở + số liệu tạm: `docs/GAME_DESIGN_TBD.md`
- Lịch sử port Core / package bị gỡ: `docs/CORE_MIGRATION_CHECKLIST.md`
- Khi có quyết định mới từ người dùng, **luôn cập nhật `docs/GAME_DESIGN_TBD.md` và `docs/ARCHITECTURE.md`**.

## 9. Môi trường IDE có lớp bảo vệ
- Lệnh PowerShell dùng biến (`$x`, `$_`) bị chặn hỏi lại; dùng lệnh đơn giản, đường dẫn cố định.
- Đọc ngoài thư mục project (vd `D:\AOGremake`) bị chặn kể cả khi gắn thư mục vào Rider.
- AI không chạy được Unity: mọi thay đổi UI/gameplay cần người dùng mở Unity xem (Play Mode).
