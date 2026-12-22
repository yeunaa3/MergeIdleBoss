# Game Design Spec & Open Decisions (TBD)

Tệp này ghi nhận **những gì người dùng đã chốt** và **những cơ chế đang để mở (TBD)** để mọi AI cộng tác không tự ý đoán hay code cứng sai ý đồ thiết kế.

> **Quy tắc cho AI:** Luôn cập nhật tệp này mỗi khi người dùng bổ sung hoặc chốt một cơ chế mới.

---

## 1. Đã Chốt (Confirmed)

- **Kiến trúc & Dự án:** Tách sang dự án Unity mới độc lập (`MergeIdleBoss/`), kế thừa tầng Core từ `../idle-zombie-outpost/Eatventure`.
- **Đồ họa & Màn hình:** **2D**, màn hình dọc (**Portrait**).
- **Bố cục gameplay:**
  - Nửa trên: **1 con Boss** là mục tiêu của màn hiện tại, có lượng máu (HP) tương ứng từng màn.
  - Nửa dưới: **8 slot** đặt tháp, ban đầu **chỉ mở khóa 3 slot** (5 slot còn lại bị khóa).
- **Core Loop (Merge Idle):**
  - Nhiều màn chơi nối tiếp nhau (hạ Boss màn này sang màn tiếp theo).
  - Cứ **2 tháp cùng cấp** merge lại ra **1 tháp mới cao hơn 1 cấp**.
  - Tháp cấp cao hơn → **damage bắn đau hơn** → **tiền rơi ra nhiều hơn**.
- **Art Direction (chốt ngày 2026-12-11):**
  - **Theme:** Trừu tượng / Neon Geometric — tháp và Boss là các hình khối hình học (không có nhân vật cụ thể).
  - **Kỹ thuật vẽ:** **Pixel art** (sprite nhỏ, nét vuông, `Filter Mode = Point`, không nén, dùng Pixel Perfect Camera của URP 2D).
  - **Tông màu:** **Sáng, nhiều màu, vui nhộn** (màu bão hòa, nền sáng/pastel). Không dùng nền đen u ám.
  - **Hiện thực:** Giai đoạn đầu **sinh sprite placeholder bằng code** (không có họa sĩ). Mọi sprite lấy qua địa chỉ trong config (`spriteAddress`, `bossPrefabAddress`) để thay art thật sau mà không sửa code.
  - *Ghi chú diễn giải:* "Neon" ở đây hiểu là hình khối hình học viền sáng + hiệu ứng glow nhẹ cho merge/hit, nhưng trên nền sáng; nếu người dùng muốn nền tối thật sự thì phải chốt lại.
- **Nâng cấp (Upgrades) đã nêu ban đầu:**
  - Giảm **thời gian spawn tháp** (`SpawnInterval`).
  - Tăng **thời gian tối đa treo khi tắt máy** (`MaxOfflineDuration`).

---

## 2. Chờ Chốt Chi Tiết (TBD — Người dùng sẽ bổ sung sau)

| Hạng mục | Câu hỏi / Phương án cần chốt | Trạng thái |
| :--- | :--- | :--- |
| **Cách mở khóa 5 slot còn lại** | Mở bằng Gold tăng dần, mở theo mốc Stage, hay kết hợp cả hai? | `TBD` |
| **Xử lý khi bàn cờ đầy (Board Full)** | Dừng thanh spawn ở 100%, cho bán/hủy tháp, hay có hàng chờ (Queue/Crate)? | `TBD` |
| **Danh sách đầy đủ các Upgrade** | Ngoài `SpawnInterval` và `MaxOfflineDuration`, còn những chỉ số nào (VD: `MinSpawnTier`, `TowerDamage`, `GoldMultiplier`, `Crit`, `OfflineProfit`, `AutoMerge`, `TapSpeedUp`...)? | `TBD` |
| **Cơ chế rơi tiền** | Tiền cộng trực tiếp mỗi phát bắn trúng Boss, rơi coin bay về HUD, hay chia theo % máu Boss + thưởng kết liễu Boss? | `TBD` |
| **Cơ chế Boss** | Boss chỉ đứng chịu đòn (DPS check thuần Idle), hay có giới hạn thời gian / cơ chế phản đòn / thanh khiên / Mini-Boss mỗi 5–10 màn? | `TBD` |
| **Offline Progress với Boss** | Khi tắt máy quay lại chỉ nhận Gold treo máy, hay có tự động trừ máu/vượt màn Boss trong lúc offline? | `TBD` |
| **Tháp & Kỹ năng** | Tháp chỉ khác cấp (Tier 1..N) và hình ảnh/chỉ số, hay có nhiều hệ/class tháp (Bắn nhanh, AOE, Chí mạng, Độc...)? | `TBD` |
| **Chủ đề Art & UI (Theme)** | ĐÃ CHỐT hướng chung (xem mục 1: Neon Geometric + Pixel art + tông sáng). Còn mở chi tiết: kích thước sprite / Pixels Per Unit, bảng màu cụ thể, font pixel, hình dáng tháp từng tier, hình Boss từng màn. | `Một phần` |
| **Meta / Vòng lặp dài hạn** | Có Prestige/Rebirth, Equipment/Card, Gacha, Active Skills, hay Ads/IAP ở giai đoạn đầu không? | `TBD` |
| **2D Board Implementation** | Dựng Board bằng **2D World Space (`SpriteRenderer`)** hay **UGUI (`Canvas`)**? (Prototype tạm dùng UGUI, xem mục 3) | `TBD` |

---

## 2b. Hướng Core Loop Mới (người dùng nêu 2026-12-11) — THAY THẾ mô hình "luôn đánh 1 Boss"

**Đã nêu (người dùng xác nhận ý tưởng, chưa chốt chi tiết):**
- **Core loop = xây thành:** người chơi spawn + merge để có bộ tháp mạnh nhất có thể, đặt trong **tòa thành** (bàn merge). Không còn Boss trong core loop.
- **Thay Boss bằng quái sinh ngẫu nhiên theo thực lực:** ít tháp/tháp yếu → sinh ít quái cấp thấp; nhiều tháp/tháp mạnh → sinh nhiều quái cấp cao. Mục tiêu: cảm giác "phù hợp hiện trạng".
- **Quái chạy về tòa thành** để tấn công, nhưng **thường chết giữa đường** do tháp bắn.
- **Boss là chế độ riêng:** người chơi **chủ động chọn Boss để đánh** khi muốn.
- Ý tưởng tương lai: nâng cấp **tự động merge** sau một khoảng thời gian.

**Đã chốt thêm (người dùng trả lời 2026-12-11):**
- **Quái chạm thành:** tòa thành có **thanh máu**; hết máu thì **trừ tiền, được phép âm tiền** (người dùng muốn làm khó người chơi).
- **Tháp:** tự khóa **quái gần nhất**, bắn mọi quái trên đường, **vị trí slot không quan trọng** khi đánh quái. Quái có **máu riêng**.
- **Quái chết phải có thưởng** (tiền, tháp... AI chọn tiền + đôi khi tháp miễn phí).
- **Sinh quái:** theo tổng DPS bàn, tự cân để ~70-80% chết giữa đường.
- **Chế độ Boss:** nút Boss, chọn màn, **có giới hạn thời gian**; thắng → thưởng + mở màn tiếp, thua → không mất gì. **Không gợi ý** số tháp tối thiểu để đánh Boss.
- **Boss phải thao tác tay:** cứ mỗi khoảng thời gian Boss **tấn công vài ô nhất định**, người chơi phải **di chuyển tháp có chiến thuật** để không bị mất tháp.

**Còn mở (cũ, một phần đã được trả lời ở trên):** quái chạm thành thì hậu quả gì; tháp có tầm bắn / vị trí slot có ý nghĩa không; cách vào và luật của chế độ Boss (thời gian, thưởng, thua thì sao); công thức sinh quái theo thực lực; tiền rơi từ quái hay từ Boss; offline giờ tính theo quái.

**Ý tưởng tương tác AI đã đề xuất (CHƯA chọn):** combo merge + Lucky Merge, điểm yếu, thùng quà bay ngang, buff kề bên theo vị trí, hệ màu, kỹ năng hồi chiêu, prestige, bộ sưu tập tháp.

> Prototype hiện tại (mục 3) vẫn là mô hình cũ "1 Boss mỗi màn", **chưa refactor** theo hướng này. Các dòng TBD "Cơ chế Boss", "Cơ chế rơi tiền", "Offline với Boss" bên trên bị ảnh hưởng và sẽ được viết lại khi chốt.

---

> **Đổi tên sau tái cấu trúc theo AOGremake (2026-12-11):** code đã chuyển sang `Assets/Script/...`: `ProtoGame` → `MergeGame`, `ProtoBalance` → `GameBalance`, `ProtoPlayerData` → `PlayerData`, `ProtoNumber` → `NumberFormat`, `ProtoArtConfig` → `ArtConfig`, `ProtoRunner` → `StageController`, `GameplayScreen` tách thành `ArenaView` (prefab `Resources/Gameplay/Arena`) + `HudScreen` (`Resources/UI/HudScreen`), `ProtoBuilder/ProtoArt/ProtoUI` → `MergeBossBuilder/ArtGenerator/UIBuildKit`. Các tên cũ còn sót trong mục 2c/3 hiểu theo bảng đổi tên này; số liệu cân bằng không đổi.

## 2c. Prototype v2 — quái + thành + Boss thao tác tay (GIÁ TRỊ TẠM, chưa phải quyết định)

Code: `ProtoGame.cs` (logic), `ProtoBalance.cs` (mọi con số), `GameplayScreen.cs` + `MonsterView.cs` + `BossSelectModal.cs` (view). Save key `MIB_PROTO_SAVE_V2` (không tương thích save cũ).

| Hạng mục | Giá trị tạm |
| :--- | :--- |
| Thực lực | `DPS` = tổng damage các tháp trên bàn mỗi giây |
| Sinh quái | Không có tháp thì không sinh. Chu kỳ cơ sở `max(0.45, 2.6 - 0.3 * số tháp)` giây. Mỗi đợt sinh chọn **thể loại** và **cấp** theo bảng tỉ lệ (`ProtoBalance.MonsterTypes`, `LevelOffsetWeights`). Tổng máu vào mỗi giây ~ `DPS * load` (load ngẫu nhiên 0.25-0.7, đã giảm để core loop nhẹ nhàng), đợt nào tổng máu lớn thì chờ lâu hơn đợt sau |
| Thể loại quái (mở theo "Era" = cấp tháp cao nhất từng đạt) | Grunt (Era 1, tỉ lệ 50), Runner nhanh x1.8 máu x0.6 (Era 2, 25), Swarm đàn 4-6 con nhỏ (Era 3, 20), Tank chậm x0.6 máu x2.2 (Era 4, 20), Elite máu x3 sát thương thành x2.5 (Era 6, 8). Mỗi thể loại 1 hình dáng riêng; màu theo cấp |
| Cấp quái | `Era - độ chênh`, độ chênh 0..4 với tỉ lệ 8/14/22/28/28 (quái ngang cấp cao nhất rất hiếm). Cấp thấp ít máu (x0.6 mỗi cấp), cấp cao nhiều máu |
| Bố cục | Cụm giao diện dưới (bàn merge, thanh spawn, nâng cấp) chiếm **0-40%** chiều cao màn hình; chiến trường 41-92.5%. Panel nâng cấp **cuộn dọc** (hiện ~3 hàng, còn lại cuộn) để chứa thêm chỉ số |
| Nhịp game (kéo dài) | Spawn tháp đầu game nhanh (1.5s) rồi nâng cấp chỉ tăng ti mỉ: Spawn -2.5%/level (min 0.6s), Damage +8%/level, Offline +5 phút/level. Mỗi tier tháp x2.6 sát thương (gộp 2 tháp chỉ lời ~30%); giá nâng cấp tăng 1.45-1.6 mỗi level; mở slot `100 * 3.5^(slot-3)`; HP Boss x1.6 mỗi màn |
| Auto-merge (nâng cấp) | Nâng cấp `Auto Merge`: level 0 = tắt; có level thì cứ `max(4, 25 * 0.9^(level-1))` giây tự gộp 1 cặp thấp nhất đang có 2 tháp cùng cấp. Tạm dừng khi đánh Boss. Có thanh tiến độ dưới thanh spawn. **Chức năng ẩn chống kẹt (người dùng nêu):** khi bàn đầy mà không còn cặp nào trùng cấp (mỗi ô một số khác nhau), auto-merge tự nâng tháp cấp thấp nhất lên 1 bậc để game tiếp tục. Merge tay vẫn là cách nhanh và chủ động hơn |
| Bố trí slot | lưới 4x2 ô VUÔNG bợ góc mềm (người dùng chốt lại: ô tròn cụm lục giác quá nhỏ, khó kéo), nằm trên sân gạch đá ngay dưới tường thành |
| Art phong cảnh v2 | Nhiều loại cây (thông, sồi, bạch dương, bụi quả đỏ, cây lá vàng), hoa, đá, **sông chảy ngang có cầu gỗ** nối đường đất, tòa thành cát màu cát: tường gạch, cổng vòm, 2 tháp tròn xây gạch có răng cưa (không mái nón), cầu gỗ thẳng qua sông. Nền cỏ + đường kéo lên tận đỉnh màn hình, nằm dưới HUD chỉ số |
| Màn đánh Boss (bản 2) | Boss "gồng sức" (to dần, rung, đỏ dần) trong lúc báo hiệu; ô sắp bị đập nhấp nháy đỏ kèm **đếm ngược giây**; khi đập Boss lao xuống, màn hình nháy đỏ + bụi đá ở các ô bị đánh. Kết thúc hiện **màn kết quả** (VICTORY + thưởng + mở Boss tiếp / TIME'S UP có nút RETRY); bấm FLEE thì không hiện |
| Giao diện mềm |
| Đàn quái / vị trí | Đàn Swarm 3-4 con. Chu kỳ sinh `max(0.9, 3.6 - 0.3 * số tháp)`. Vị trí ngang ngẫu nhiên trên cả đường, tránh sát đợt trước; mỗi con tốc độ lệch ±10%, lệch thời điểm ngẫu nhiên và lắc nhẹ để không thành cụm |
| Kích thước tháp | Tỉ lệ thuận với cấp: scale `0.5 + 0.045 * tier` (tier 1 nhỏ, tier 12 to gấp ~2 lần). Đạn cũng to theo cấp |
| Bố cục mới | Chiến trường 30-92.5% (62%), cụm dưới 0-30%: bàn merge trái, **cột nâng cấp dọc bên phải** (cuộn được, chứa nhiều chỉ số hơn), thanh spawn + auto-merge dưới bàn |
| Art nền trận | Pixel-art sinh bằng code: cỏ, cây thông, hoa, đá, đường đất ở giữa, tường thành có cổng + 2 tháp góc ở cuối chiến trường; bàn merge = sân gạch đá của thành (xem `ProtoArt.Battlefield`) |
| Giao diện mềm | Khung/nút/thanh dùng sprite 9-slice **bo tròn mềm**, anti-alias, đổ bóng nhẹ (`ProtoArt.SoftPanel`, Bilinear) thay cho ô vuông pixel; tower/quái/Boss vẫn pixel-art |
| Thêm chỉ số nâng cấp | (1) thêm giá trị cuối enum `ProtoUpgradeId`; (2) thêm 1 dòng cùng thứ tự vào bảng `ProtoBalance.Upgrades` (tên, max level, giá gốc, hệ số tăng giá, mô tả hiệu ứng); (3) đọc `GetLevel(id)` ở nơi chỉ số có tác dụng; (4) build lại prefab — UI tự sinh thêm hàng |
| Quái di chuyển | Từ trên xuống thành trong 9 giây, thẳng, lệch ngang ngẫu nhiên |
| Tháp bắn | Mỗi 1.0s, nhắm quái gần thành nhất chưa bị "chốt" bởi đạn đang bay (đỡ phí đạn); đạn bay đuổi theo quái |
| Thưởng khi quái chết | `máu quái` Gold (quái ít máu hơn nhưng thưởng tăng để thu nhập giữ nguyên) + 4% rơi 1 tháp tier 1 vào ô trống |
| Thành | 20 máu, hồi 0.15/giây. Quái lọt trừ `1 + (cấp-1)*0.5` máu. Hết máu: trừ `max(100, 20 * DPS)` Gold (CÓ THỂ ÂM), máu thành về 50% |
| Chế độ Boss | Nút `BOSS` → modal chọn màn đã mở (màn cao nhất = đã qua + 1). HP `300 * 1.7^(màn-1)`, giới hạn 40s. Thắng: thưởng Gold = HP, mở màn tiếp. Thua/hết giờ/bấm FLEE: không mất gì. Trong lúc đánh Boss quái thường tạm dừng, tháp vẫn tự spawn |
| Boss tấn công | Đợt đầu sau 5s, sau đó mỗi `max(3.5, 6 - 0.2*(màn-1))`s. Báo hiệu 1.8s (ô nhấp nháy đỏ) rồi đánh `min(1 + (màn-1)/2, 4)` ô, ưu tiên ô có tháp. Tháp trong ô bị đánh **bị phá hủy**; kéo tháp sang ô khác (không bị báo) trước khi đánh để tránh |
| Offline | Vẫn chỉ nhận Gold: `DPS/2 * 50% * min(thời gian tắt, MaxOffline)`, không tính quái/thành |

### 2d. Chỉnh cân bằng theo phản hồi người dùng (2026-12-11) — thay thế các dòng tương ứng ở bảng 2c

| Hạng mục | Quyết định hiện tại |
|---|---|
| Vàng | **Theo thực lực (DPS), không theo máu quái.** Mỗi đợt quái mang tổng vàng `DPS × thời gian chờ đợt × 1.5` (`GoldPerDpsSecond`), chia đều cho từng con; kill ≈ thu nhập `DPS × 1.5`/giây. Offline dùng cùng hệ số (`DPS × 1.5 × 50% × thời gian`) |
| Tốc độ spawn / merge | Auto Merge Lv1 = 2.0s/lần, giảm 4%/cấp, sàn = sàn Spawn (0.6s). Spawn gốc 1.5s → hai tốc độ gần nhau ở đầu game |
| Nút Reset | **Bỏ khỏi HUD.** Thay bằng nút `SETTINGS` → `SettingsModal` (Sound, Vibration — mới chỉ lưu cờ, chưa có âm thanh/rung — và `RESET PROGRESS` bấm 2 lần để xác nhận). Cài đặt lưu riêng PlayerPrefs, reset tiến độ không xóa cài đặt |
| Boss tung chiêu | Chậm lại: đợt đầu sau 7s, nghỉ `max(6, 9 − 0.25×(màn−1))`s, báo hiệu 2.2s |
| Số ô bị đập | **Tăng dần trong 1 trận**: đợt 1 = 1 ô, đợt 2 = 2 ô, đợt 3 = 3 ô… tối đa `min(3 + (màn−1)/4, 4)` ô — không bao giờ đập 3 ô ngay từ đầu |
| Nâng cấp mới `Castle HP` | Tối đa 50 cấp, mỗi cấp +6 máu tối đa (gốc 20), mua xong thành được cộng ngay +6; giá gốc 60 ×1.5/cấp. Hồi máu thành = 0.75% máu tối đa/giây |

### 2e. Định hướng Map 1 (10 Boss) → Map 2 Phản Công / Merge Lính & Art (2026-12-14)

- **Chuyển giai đoạn liên Map (chốt hướng):** Map 1 là **Thủ Thành (Merge Tháp)** tối đa **10 Boss** (`Boss 1..10`). Hạ xong **Boss 10** mở khóa và cho chuyển sang **Map 2 — Phản Công đánh Căn Cứ Địch (Merge Doanh Trại / Lính)**; khi chuyển Map sẽ reset vòng chơi của Map (giữ lại `MaxOfflineDuration`).
- **Luật đánh Boss mới (chốt):** Trong lúc đánh Boss **tắt hoàn toàn Auto-Spawn và khóa cả Merge tay/Auto-Merge** — chỉ được kéo di chuyển / hoán đổi vị trí để né chiêu Boss.
- **Cân bằng lại Map 1 (nhịp Chậm → Nhanh dần → Bùng nổ ở Boss 10):**
  - `TowerBaseDamage`: nhân gốc ×10 (`20 × 2.8^(tier−1)`) để tránh mất damage do chia nguyên `BigInteger` ở các cấp đầu.
  - `TowerDamage`: `+10%/lv`, **mỗi mốc 10 cấp nhân ×2** (cộng hưởng), và **mỗi Boss đã hạ tăng +15% damage, +12% vàng, -3% thời gian spawn**.
  - `BaseSpawnInterval = 2.8s` (giảm 4.5%/lv, sàn `0.5s`); `AutoMerge Lv1 = 2.6s` (giảm 5.5%/lv, sàn `0.5s`).
  - `BossHp` Map 1 (`1..10`): `1,200 × 2.85^(stage−1)` (Boss 1: `1.2K` → Boss 5: `79K` → Boss 10 Final Boss: `~14.9M`). Thưởng lần đầu `×3 HP`, đánh lại `0.5× HP`.
  - Số ô Boss đập: Boss 1–3 tối đa 2 ô, Boss 4–7 tối đa 3 ô, Boss 8–10 tối đa 4 ô (tăng dần từ 1 ô trong trận).
- **Vòng lặp Reset & Chương vô tận (chốt ngày 2026-12-14):**
  - **Mạch truyện ngắn gọn (1 dòng):** `Giữ thành (Thủ — Merge Tháp)` → hạ đủ **10 Boss** phá vòng vây → `Đem quân đi chiếm thành địch (Công — Merge Doanh Trại & Lính)` → hạ đủ **10 Boss** chiếm thành → *Viện binh địch kéo tới phản công đòi lại thành vừa chiếm!* → **Reset sang Chương tiếp theo** bắt đầu lại pha `Thủ Thành` tại chính tòa thành mới chiếm (nhận điểm Meta vĩnh viễn).
  - **Tái sử dụng gọn nhẹ (không tạo nhiều map rời):** Chỉ cần đúng **2 chế độ** (`Defense` & `Siege`) + **2 mẫu địa hình gốc**, sang mỗi Chương mới sẽ **thay đổi Background (tông màu / cảnh vật) và ngoại hình Tòa Thành** theo Theme để tạo cảm giác mới mẻ liên tục.
- **Art Map 2 & 12 Doanh Trại (`ArtGenerator` / `MergeBossBuilder` v17):**
  - Đã sinh `Battlefield_Map2.png` (chiến tuyến biên ải vàng nắng, suối ốc đảo + cầu, **Căn Cứ Địch** ở đỉnh, **mép xuất quân mở của Doanh Trại** ở đáy — không vẽ tường thành/chòi gác ở phía ta), `Ground_Map2.png`, `CampFloor_Map2.png`, và 12 sprite Doanh Trại tiến hóa `Barracks_01.png` → `Barracks_12.png` (`20×20` pixel-art).
  - Đã vẽ lại toàn bộ **12 Tháp phòng thủ Map 1 (`20×20`)**, **5 chủng loại Quái/Boss (`32×32`)** và **đạn `7×7`** cho đồng bộ chất lượng pixel-art.
- **Pha Công Thành — 12 Loại Lính khớp 1–1 với 12 Cấp Doanh Trại & 4 Theme Chương (`MergeBossBuilder` v18):**
  - **12 chủng loại Lính (`Soldier_01..12.png`, `20×20` pixel-art):** 1. Trinh sát (gậy) → 2. Chiến binh (rìu nhỏ) → 3. Kiếm khiên → 4. Cung thủ → 5. Lính thương → 6. Chiến binh rìu chiến Viking → 7. Kỵ sĩ giáp bạc → 8. Paladin búa tạ → 9. Pháp sư chiến trận → 10. Chiến binh rồng (cánh rồng) → 11. Hộ vệ hoàng kim → 12. Chiến thần ánh sáng.
  - **Cơ chế chiến đấu pha Công Thành (`MergeGame.TickSiegeDeploy` & `TickAllies`):** Mỗi ô Doanh Trại định kỳ (`1.15s`) xuất kích lính đúng cấp `Tier 1..12` hành quân ngược từ dưới lên trên; đụng quái địch giữa đường sẽ giao tranh trực diện, lính sống sót húc thẳng vào **Căn Cứ Địch** ở đỉnh màn hình kiếm vàng thưởng (hoặc lao thẳng vào đánh Boss trong chế độ Boss).
  - **Vòng lặp Chương (`Chapter 1, 2, 3, 4...`):** Hạ Boss 10 pha Thủ → bấm `LAUNCH SIEGE` sang pha Công; hạ Boss 10 pha Công → bấm `CH.X DEFENSE` sang Chương kế tiếp (**nhân ×2 sức mạnh vĩnh viễn** mỗi Chương + tự đổi **Background & màu Tòa Thành** theo 4 Theme: *Thảo Nguyên → Cao Nguyên Nắng Đỏ → Rừng Băng Tuyết → Vùng Nham Thạch*).
- **Cân bằng mật độ quân, kinh tế & mục tiêu Reset (chốt ngày 2026-12-14, `MergeBossBuilder` v21):**
  - **Bỏ thanh máu thành ta & nâng cấp `Castle HP`** (còn 4 nâng cấp: `Spawn`, `Damage`, `Offline`, `Auto Merge`): quái lọt xuống đáy chỉ trừ nhẹ ít vàng (`max(5, monsterGold / 2)`, hiển thị `-Gold` đỏ).
  - **Reset Point tách rõ giữa 2 Map:**
    - **Map 1 (Thủ Thành):** Giết hết **10 Boss** → mở khóa chuyển sang Map 2.
    - **Map 2 (Công Thành):** **Thanh máu lớn của Thành Địch** (`ENEMY FORTRESS`, `25M HP` ở Chương 1, `×2.5` mỗi Chương) đặt nổi bật phía trên chiến trường. Lính vượt qua quân địch húc vào thành sẽ trừ thẳng máu Thành Địch → hết máu là **Chiếm Thành** → chuyển sang Chương tiếp theo (`×2` sức mạnh vĩnh viễn + đổi Background/Tòa Thành).
  - **Mật độ quái & lính cân xứng:**
    - Map 1: trần `18` quái, nhịp sinh `3.4s → 1.95s` (`1–2` con/đợt) → hết cảnh đông nghẹt cuối Map.
    - Map 2: giãn nhịp xuất lính mỗi Doanh Trại lên `2.6s` (trần `16` lính trên sân, nhưng mỗi con khỏe gấp `×2.6` để giữ nguyên DPS), đồng thời đẩy nhịp quái địch lên `2.45s → 1.25s` để 2 đạo quân đông ngang ngửa và giao tranh cân xứng.
  - **Siết kinh tế chống thừa tiền:** Giảm `GoldPerDpsSecond` từ `1.5 → 0.22`; nâng độ dốc giá nâng cấp (`1.68 – 2.0`) và giá mở slot (`350 → 3.5K → 35K → 350K → 3.5M`); thưởng Boss lần đầu `0.45× HP` (~30–45s thu nhập Idle).
- **Áp dụng *The Math of Idle Games* & Hệ thống Prestige / Meta thật sự (`MergeBossBuilder` v22, 2026-12-14):**
  - **Chi phí hàm mũ chuẩn ($r = 1.12 – 1.15$):** Hạ độ dốc giá nâng cấp về `Spawn r=1.13 (Max 100)`, `Damage r=1.12 (Max 200)`, `Offline r=1.15 (Max 50)`, `Auto Merge r=1.14 (Max 50)` để người chơi bấm mua liên tục tới các mốc tròn.
  - **Mua sỉ `BUY: x1 / x10 / MAX`:** Cài đặt công thức tổng cấp số nhân (`UpgradeBulkCost`) và đảo ngược Logarit (`UpgradeMaxAffordable`) trong `GameBalance.cs`; đặt nút chuyển đổi ngay đầu cột nâng cấp trên `HudScreen`.
  - **Mốc thưởng (Milestones) rõ ràng:** Mốc `10 / 25 / 50 / 75 / 100...` nhân `×2` Damage (hiển thị ngay `Lv.X → Lv.10 x2!` trên từng hàng nâng cấp), giảm thêm 10% thời gian Spawn/Auto-Merge, tăng +25% hiệu suất Offline. Trên thanh máu Thành Địch Map 2 có **3 mốc phá tường (75%, 50%, 25%)** nổ hiệu ứng & thưởng cục vàng lớn.
  - **Prestige & Meta (`PrestigeModal` — nút `META` trên HUD):**
    - Tiền tệ vĩnh viễn **`Medals` (Huân Chương)** tính theo hàm căn từ tổng vàng vòng chơi + Boss đã hạ + `%` máu Thành Địch đã phá. Mỗi Huân Chương đang giữ cộng thẳng **`+20%` Damage & Gold vĩnh viễn**.
    - Có thể bấm **`PRESTIGE RESET`** chủ động bất cứ lúc nào khi đụng tường (hoặc tự thu hoạch khi chuyển pha/Chương).
    - **4 nâng cấp vĩnh viễn:** `War Banner` (`×1.5` DMG & Gold/lv), `Start Slots` (`3 → 6` ô mở sẵn từ đầu), `Keep Auto-Merge` (giữ sẵn Auto-Merge sau Reset), `Start Tier` (spawn thẳng Tier `2 → 5`!).
- **Chốt thiết kế lớn v24 (2026-12-15, `MergeBossBuilder` v24):**
  - **Chốt trần `MaxTier = 10`** (bỏ Tier 11–12 cho gọn) và **5 Boss phụ (`Map1MaxBoss = 5`)** tách ra làm nhiệm vụ phụ săn Vàng + Huân Chương lần đầu, độ khó chia đều từ đội hình full Tier 1 → full Tier 10 (`5K → 45K → 405K → 3.64M → 32.8M`).
  - **Thanh tiến độ pha chung ở đỉnh chiến trường:** Map 1 có thanh **`WAVE PROGRESS`** (`8M HP × 2.8^(ch-1)`), diệt quái rút dần về `0` để mở sang Map 2; Map 2 có thanh **`ENEMY FORTRESS`** (`18M HP × 2.8^(ch-1)`), phá về `0` sang Chương mới.
  - **3 cơ chế thao tác đặc trưng theo Chương:**
    - **Chương 2 (Cao Nguyên):** Ô Năng Lượng **`x2 SPD`** đổi vị trí định kỳ — nhân đôi tốc độ bắn/xuất quân thật sự của ô đó (kéo tháp/doanh trại cấp càng cao vào càng lời).
    - **Chương 3 (Rừng Tuyết):** Đóng băng ngẫu nhiên (`ICE 3`, làm chậm còn 35% tốc độ & thu nhập nếu không phá) — chạm 3 lần để đập vỡ băng.
    - **Chương 4 (Núi Lửa):** Bắn liên tục tích nhiệt (`+9%/phát`), chạm 100% bị **Overheat** (`HOT! TAP`, chậm còn 30%) — chạm thẳng vào ô để **tưới nước hạ nhiệt** (`-45%`, hiệu ứng `COOL!`).
    - **Chương 5+ (Endless):** Kích hoạt cả 3 cơ chế cùng lúc.
  - **Bố cục Portrait mới:** 8 ô bàn cờ tràn đều toàn chiều ngang màn hình (`0.02..0.98`); bảng nâng cấp ẩn gọn sau nút mũi tên Pop-up ở đáy (`▲ UPGRADES` / `▼ CLOSE UPGRADES`); nút **`BOSS`** dời sang cạnh phải màn hình cùng nút **`AD x2`** (boost tạm 60s `×2` tốc độ & vàng, chuẩn bị cho Rewarded Ads) và nút **`NEXT MAP / NEXT CH.`**.
  - **Siết cân bằng chống quá nhanh / quá dễ:** `BaseSpawnInterval = 5.0s → 1.1s`, `AutoMerge` giá gốc `1,200` (`r = 1.22`, `7.0s → 1.4s`), `GoldPerDpsSecond = 0.12`, nâng độ dốc chi phí (`r = 1.15–1.22`), mốc thưởng `×1.75`.
- **Nâng cấp riêng cho từng Chương/Map (`UpgradeId.ChapterSpecial`, `MergeBossBuilder` v25, 2026-12-15):**
  - Thêm dòng nâng cấp thứ 5 (nổi bật màu cam `[CH.X]` trong Pop-up `▲ UPGRADES`), **tự động reset về `Lv.0` và biến hình sang chỉ số đặc trưng của Chương mới** mỗi khi chuyển Chương (kể cả khi bấm `TEST: CHAPTER X -> CH.Y` trong Settings):
    - **Ch.1 (`Gold Bounty`):** `+12%/lv` vàng rơi từ quái.
    - **Ch.2 (`Solar Tile`):** tăng tốc ô năng lượng `x2.0 → x4.5` (`+0.1×/lv`, cập nhật trực tiếp chữ `x2.5 SPD` trên ô sáng!) + giữ ô sáng lâu hơn (`18s + 0.8s/lv`).
    - **Ch.3 (`Ice Breaker`):** giảm số chạm phá băng (`3 → 2 ở Lv.6 → 1 ở Lv.15`) + bớt bị làm chậm khi đóng băng (`35% → 85%`) + giãn chu kỳ đóng băng (`14s + 0.6s/lv`).
    - **Ch.4 (`Water Cooling`):** tăng lượng hạ nhiệt mỗi lần chạm tưới nước (`-45% → -100%`), giảm nhiệt tích mỗi phát bắn (`9% → 3%`) và tự nguội nhanh hơn (`+6%/lv`).
    - **Ch.5+ (`Elemental Core`):** nâng đồng thời cả 3 cơ chế trong Endless Mode.
- **Mở rộng Prestige / Meta lên 10 chỉ mục giá cao & khó mở (`MergeBossBuilder` v26, 2026-12-15):**
  - Nâng cấp `PrestigeModal` sang khung **cuộn dọc (`ScrollRect`)** chứa đủ **10 nâng cấp Meta vĩnh viễn** tăng độ khó từ Early (`20 M`) → Endgame (`800 M`, `r = 1.75–3.80`): `War Banner`, `Golden Vault`, `Rapid Foundry`, `Start Slots (3→7)`, `Keep Auto-Merge (1..10)`, `Boss Slayer`, `Critical Strike (x2.5)`, `Siege Breaker`, `Medal Magnet`, `Start Tier (2→6)`. Giảm bonus mỗi Medal giữ trong kho từ `+20% → +15%` để khuyến khích đầu tư lâu dài.
- **Nâng chất Core Gameplay & Khác biệt 10 cấp Tháp/Lính (`MergeBossBuilder` v27, 2026-12-15):**
  - **Ch.1 Tap Spawn Bar:** Thanh `TAP! SPAWN` bấm được để tua nhanh `-0.4s`/chạm ngay từ giây đầu.
  - **Ch.3 Băng tự tan + Buff phá băng:** Ô bị đóng băng tự tan sau `8s` (rút ngắn khi nâng `Ice Breaker`), còn chạm tay phá vỡ ngay sẽ tặng buff `+30%` tốc độ bắn trong `4s`.
  - **Ch.4 Nòng nóng (Hot Barrel):** Nhiệt ở mức `60%–99%` tăng `+20%` sát thương; chạm `100%` mới Overheat (và tự nguội dần hoặc chạm làm mát ngay).
  - **Khác biệt thực chiến cho 10 cấp Tháp & 10 loại Lính:**
    - Tháp Map 1: `1–2` bắn đơn → `3–4` đẩy lùi (Knockback) → `5–6` nổ lan AOE (`45%`, tối đa 2 mục tiêu + vòng lửa) → `7–8` làm chậm `35%` 2.2s (+ Tier 8 bắn loạt đôi 2 viên) → `9–10` sét nhảy 2 mục tiêu (`55%`) + Tier 10 có sẵn `+25%` chí mạng.
    - Lính Map 2: `Tanker (3, 8, 10)` `+45%` máu + đẩy lùi quái; `Tầm xa (4 Cung thủ, 9 Pháp sư)` đứng từ xa bắn hỗ trợ không chịu phản đòn cận chiến; `Xung kích (1, 2, 5, 6, 7)` tốc độ cao húc thành.
  - **An toàn bàn cờ khi đánh Boss phụ:** Lưu snapshot bàn cờ trước khi vào trận Boss 40s và khôi phục nguyên vẹn sau trận — né đòn vẫn quyết định DPS thắng/thua trong 40s nhưng không bị xóa vĩnh viễn tháp ngoài Idle.
  - **Định hướng Phase 2 trong GDD:** Chốt hướng mở rộng sang **Thủ Lĩnh (Hero/Commander) + Trang bị & Rương Gacha + Dungeon tài nguyên + Đấu Trường Async PvP (đấu snapshot đội hình người chơi khác do Bot điều khiển) & Bảng Xếp Hạng**.
- **Nâng cấp thị giác & cảm giác bắn khác biệt 10 cấp Tháp (`MergeBossBuilder` v28, 2026-12-15):**
  - Sinh thêm 4 sprite đạn pixel-art riêng (`Arrow`, `Boulder`, `Fireball`, `IceBolt`) + nhịp bắn khác nhau theo nhóm cấp (`0.68s → 1.30s`) và vẽ trực tiếp **Tia Sét Zigzag** (Tier 9 Tesla) & **Tia Laser Xuyên** (Tier 10 Pha Lê).
  - Thêm trạng thái nhuộm màu trên `MonsterView` (Xanh băng khi bị Slow 50% từ Tier 7, Đỏ cam khi bị Burn 3s từ Tier 5–6), Pháo đôi Tier 8 bắn song song từ 2 nòng (`±26px`), và chữ `CRIT!` vàng rực khi nổ chí mạng.

---

## 3. Prototype Chơi Thử (BẢN CŨ — các dòng Boss/rơi tiền/máu Boss đã bị mục 2c thay thế) (2026-12-11) — GIÁ TRỊ TẠM, CHƯA PHẢI QUYẾT ĐỊNH

Code: `Assets/_Game/Scripts/Runtime/Prototype/` (namespace `Runtime.Prototype`). Tự khởi động khi nhấn Play ở bất kỳ scene nào, **chỉ cần Unity built-in** (không phụ thuộc ZBase/DOTween/Odin). Người dùng yêu cầu "tạo bừa để có bản chơi thử", nên mọi rule dưới đây là **mặc định của AI để chơi được**, cần người dùng xác nhận/đổi. Con số nằm trong `ProtoBalance.cs`.

| Hạng mục | Giá trị tạm trong prototype |
| :--- | :--- |
| Board | UGUI (Canvas 1080x1920, match theo chiều rộng), 8 slot lưới 4x2, mở sẵn 3 |
| Mở khóa slot | Bấm vào slot khóa, trả Gold, mở theo thứ tự; giá `60 * 3^(i-3)` |
| Spawn | Ra tháp Tier 1 vào slot trống ngẫu nhiên, mốc 3.0s |
| Bàn đầy | Thanh spawn dừng ở 100%, chờ người chơi merge (chưa có bán/hàng chờ) |
| Merge/Swap | Kéo-thả: slot trống = di chuyển; cùng tier = merge lên tier+1; khác tier = hoán đổi. Max Tier 12 |
| Damage tháp | `2 * 3^(tier-1)`, bắn mỗi 1.0s (mỗi tier x3 → gộp 2 tháp = x1.5 giá trị) |
| Rơi tiền | Mỗi viên đạn trúng Boss cộng `damage/2` Gold (min 1) + thưởng kết liễu `HP/4` |
| Boss | Chỉ đứng chịu đòn, HP `60 * 1.55^(stage-1)`, hạ xong sang màn tiếp ngay |
| Upgrade | `SpawnInterval` (x0.93/level, min 0.5s), `MaxOfflineDuration` (30 phút + 15 phút/level), và **`TowerDamage`** (+25%/level, **tự thêm**, chưa phải quyết định của người dùng) |
| Offline | Chỉ nhận Gold: `GPS_board * 50% * min(thời gian tắt, MaxOffline)`; hiện modal nếu >= 10s; **không** trừ máu Boss |
| Lưu game | `PlayerPrefs` (JSON), tự lưu mỗi 5s + khi thoát/pause. Nút `RESET` trên HUD xoá save |
| Art | Pixel art sinh bằng code rồi xuất ra PNG (`ArtGenerator.cs` trong Editor): tháp 12 hình khối/màu theo tier, Boss 5 dạng x 9 màu theo màn, nền caro pastel |

**Test nhanh:** menu `Merge Idle Boss` trên thanh menu Unity: `Build Prototype (Sprites + Prefabs + Scene)` (sinh PNG sprite, ScriptableObject, prefab và scene `Assets/_Game/Scenes/Main.unity`; chạy lại khi muốn sinh lại), `Play Prototype` (mở `Main.unity` rồi Play, tự build nếu chưa có), `Reset Prototype Save`, `Fake Offline (+1 hour)` (lùi mốc online cuối 1 giờ để thấy modal thưởng offline khi Play lại). Code: `Assets/_Game/Scripts/Editor/ProtoMenu.cs`.

**Kiến trúc (theo yêu cầu: 1 scene, 100% prefab, UIManager 3 ngăn):** scene `Main.unity` chỉ có Camera, EventSystem, Canvas, `GameplayScreen` (prefab instance đặt sẵn trong `ScreenLayer` để nhìn/chỉnh trong Scene view; `UIManager.ShowScreen` dùng lại nó), `UIManager` (3 ngăn `ScreenLayer` → `ActivityLayer` → `ModalLayer`) và `ProtoRunner`. Mọi UI là prefab trong `Assets/_Game/Prefabs/` (`UI/Screens/GameplayScreen`, `UI/Modals/OfflineRewardModal`, `UI/Activities/ToastActivity`, `Board/Slot`, `UI/Components/UpgradeRow`, `VFX/FxImage|FxText`), đăng ký trong `UIPrefabCatalog` (tạm thay Addressables). Logic: `ProtoGame` (thuần C#, phát event) → `GameplayScreen` (prefab, chỉ đọc dữ liệu + nghe event). Sprite là PNG import Point filter, tra theo tier/màn qua `ProtoArtConfig`. Code sinh asset nằm ở `Assets/_Game/Scripts/Editor/ProtoBuilder.cs` (`ProtoArt`, `ProtoUI` chỉ dùng trong Editor). Khi port Core thật: event → `WorldMessenger`, `ProtoRunner.Update` → `IUpdateTime`/`TimeManager`, `PlayerPrefs` → `SaveLoadManager`, sprite code → Addressables, helper số → `NumberExtensions`.


### 2f. Bản v32 — Cốt truyện hoàn chỉnh, Thủ Lĩnh (Hero), 2 dòng tiền Gems/Shards, Shop Gacha & Tutorial (2026-12-16)
- **Phong cách đồ họa chốt giữ nguyên:** 100% Pixel-Art sinh bằng code (`ArtGenerator.cs`), không dùng AI raster hay 3D.
- **Cốt truyện hoàn chỉnh (`StoryModal`):** 9 phân đoạn hội thoại của Commander Aldric (Stage 1..8 tương ứng 4 Chương Thủ + Công, Stage 9 kết chiến dịch mở Endless Mode), mỗi mốc thưởng thẳng `Gems + Shards`.
- **Nhân vật chính (`HeroModal` + `ArenaView`):** Thủ Lĩnh Aldric đứng tại tiền tuyến/cổng thành, có chiêu chủ động `ROYAL VOLLEY` (AOE toàn sân + `×1.5` tốc độ 8 ô trong 6s), cấp độ `Lv.1..50` và 4 ô Trang bị (`Weapon`, `Armor`, `Banner`, `Ring`, 4 bậc hiếm `Common → Legendary`).
- **2 dòng tiền vĩnh viễn mới:** `Gems` (Kim Cương — hiển thị trên Top Bar) và `Shards` (Đá Cường Hóa — nâng cấp Hero & Trang bị, tự phân rã từ đồ Gacha trùng/thấp hơn).
- **Gian hàng (`ShopModal`):** 3 Rương Gacha (`Standard 100G`, `Royal Gold 280G`, `Free Ad +20G`) + 3 gói quy đổi (`Gold Pouch 60G`, `Shard Bundle 80G`, `Mega Boost x2 5m 120G`) + khung báo kết quả quay Gacha ngay trong shop.
- **Tutorial tân thủ (`HudScreen`):** Banner nổi 4 bước không chặn thao tác (`Tap Spawn → Merge → Mua Upgrade → Nhận +150 Gems +15 Shards mở Rương đầu tiên`), kèm nút `REPLAY TUTORIAL` trong `SettingsModal`.


### 2g. Bản v33 — 4 Tướng (Mỗi con 1 Passive + 1 Active Skill + Auto Skill) & Tutorial Spotlight + Ngón Tay Trỏ (2026-12-16)
- **4 Vị Tướng Thủ Lĩnh (`GameBalance.Heroes` / `HeroModal`):**
  1. `Aldric` (Royal Knight — mở sẵn): Passive `+DMG`, Active `ROYAL VOLLEY` (AOE + `×1.5` tốc độ 8 ô trong 6s).
  2. `Lyra` (Frost Archmage — `200 Gems`): Passive `+Crit & Wave/Fort DMG`, Active `BLIZZARD NOVA` (AOE Băng + làm chậm 50% toàn sân 5s).
  3. `Garrick` (Golden Warlord — `350 Gems`): Passive `+Gold`, Active `WAR GREED` (AOE Vàng + `×2.0` Gold Rush 8s).
  4. `Ignis` (Dragon Sovereign — `500 Gems`): Passive `+DMG & Boss DMG`, Active `DRAGON BREATH` (`×1.6` Mega Fire AOE + Burn 5s).
- **Nút `AUTO: ON/OFF` ngay dưới nút `SKILL`:** Ấn tay bất cứ lúc nào thích, hoặc bật `AUTO: ON` để tự xả chiêu khi đầy 100% và có mục tiêu.
- **Spotlight Tutorial (`TutorialOverlay` trong `HudScreen`):** 4 tấm Dim tối xung quanh khoét sáng đúng khu vực mục tiêu + khung viền vàng nhấp nháy + **ngón tay trỏ Pixel-Art** có animation *tap-tap* và *kéo-thả thực tế từ Ô A → Ô B* khi hướng dẫn Merge (và tự đổi vùng sáng khi mở Drawer Nâng cấp).


### 2h. Bản v34 — Đổi sang Màn Hình Ngang (`1920×1080`) + Tháp Pixel-Art 3/4 Cao Chéo 8 Frame Animation (2026-12-16)
- **Hướng màn hình & Bố cục (`1920×1080` Landscape):**
  - Nửa trái (`0..57.5%`): Chiến trường ngang uốn lượn chữ S 3/4 kiểu Kingdom Rush (`ArtGenerator.HorizontalBattlefield`), quái đi từ Trái → Phải, lính ta công từ Phải → Trái, Thủ Lĩnh đứng gác trước cổng thành bên phải chiến trường, thanh kỹ năng & chiến sự (`SKILL / AUTO / BOSS / AD x2 / NEXT`) nằm dọc đáy trái.
  - Nửa phải (`58..99%`): Bàn cờ Merge 8 ô (`4×2`) chĩa nòng chéo sang Trái-Trên thẳng vào chiến trường + `TAP! SPAWN`, `AUTO MERGE`, `▲ UPGRADES` (mở Drawer ở nửa phải không che chiến trường). Toàn bộ 8 Modal và Spotlight Tutorial đã chỉnh chuẩn kích thước Landscape.
- **Tháp Pixel-Art 3/4 (`32×32`) × 8 Frame Animation (`TowerIsoArt.cs` + `ArtConfig.TowerFrames[80]` + `SlotView.cs`):**
  - 10 cấp Tháp vẽ góc nhìn 3/4 cao từ sau-phải (rõ 3 mặt sáng/trung/tối + bóng đổ đất + viền mực), lấy cảm hứng từ ảnh mẫu Kingdom Rush (*Tháp Gỗ 4 cột Ballista, Nỏ Thép, Máy Bắn Đá, Golem Đá cổ ngữ cam, Pháo Đồng, Lò Dung Nham, Tháp Băng Xanh vòng mana, Pháo Đôi giật luân phiên, Cuộn Sét Tesla, Tháp Pha Lê 2 cánh mở Laser*).
  - Mỗi cấp xuất đủ **8 frame animation tấn công (`F0..F7`)** phát mượt ~16.7 FPS mỗi lần khai hỏa trong `SlotView.cs`.


### 2i. Bản v36 — 5 Map Full-Screen Empire Warriors Style + 8 Ô Đất Đặt Tháp Trực Tiếp Trên Map + 10 Wave Cố Định + 10 Máu Tự Lặp + Giao Diện Icon Nền Đen + 3 Tiền Tệ (2026-12-16)
- **Bỏ hẳn khung Board tách riêng — 5 Map Full-Screen HD Pixel-Art (`384×216`, `MapPixelArt.cs`):**
  1. `GREEN MEADOW` (Đồng Cỏ Xanh): Thành đá trắng hào nước xanh + cầu đá + 2 tượng thiên thần góc trên-trái, đường đá sáng + nhánh phụ, đống gỗ & cừu trắng.
  2. `GOLDEN STEPPE` (Đồng Cỏ Vàng): Thảo nguyên vàng nắng, vách đá xám góc trái, 2 đường đất nâu hội tụ xuống điểm thủ thành dưới-trái, ổ dây leo phát sáng cam.
  3. `FROZEN VALLEY` (Thung Lũng Tuyết): Tuyết trắng, vách băng dựng đứng, 2 đường băng song song đổ về **2 điểm thủ thành vòng đá vương miện bên phải**, xoáy băng xanh.
  4. `SHADOW FOREST` (Rừng Bóng Đêm): Rừng rêu tối ma mị, ổ nhện tơ trắng khổng lồ bên trái, **3 lối quái hợp lưu** về điểm thủ thành dưới-phải.
  5. `VOLCANO LAVA` (Núi Dung Nham): Đá núi lửa + khe & thác dung nham cam-vàng rực cháy, 2 nhánh quái vòng quanh đảo đá đổ về **2 điểm thủ thành bên phải**.
- **8 Ô Đất Đặt Tháp nằm trực tiếp trên từng Map:** Tọa độ bãi đất đặt tháp (`SlotAnchors`) & màu sắc bãi đất tự đổi theo từng Map (vàng/nâu/tuyết/rêu/núi lửa), kéo-thả Merge trực tiếp trên bản đồ!
- **10 Wave cố định + 10 Máu Thành (`♥ 10`) + Auto-Restart về Wave 1 cày tiền:** HP & số quái đặt cố định theo `(Map 1..5, Wave 1..10)` (Wave 5 Mini-Boss, Wave 10 Final Boss); quái lọt trừ 1 máu (`MiniBoss -2`, `FinalBoss -3`), hết 10 máu tự hồi đầy và nhảy mượt về Wave 1 giữ nguyên toàn bộ Tháp & Vàng để farm tiếp!
- **3 Tiền tệ chốt cứng:** **Vàng** (nâng tháp/ô), **Kim Cương Xanh (`Diamonds`)** (mua Shop/Gacha/Mở Tướng), **Gem Tím (`Purple Gems`)** (chuyên nâng cấp Hero & Trang bị Hero).
- **Giao diện Empire Warriors (`HudScreen`):** Góc trên-trái `♥ Lives / Gold / ☠ Wave 1/10`; góc trên-phải `Kim Cương Xanh | Gem Tím` + **4 nút vuông nền đen có icon Pixel-Art 24×24** (`UPDATE` búa, `HERO` mũ giáp, `SHOP` quầy đá quý, `SET` bánh răng); góc dưới-trái khung Hero + `TAP! SPAWN / AUTO MERGE`; góc dưới-phải nút `SKILL` + `AUTO` + `META` + `BOSS` + `AD x2` + `NEXT MAP`.


### Da hoan thien o ban cap nhat v37 (Ban do HD 480x270 duong cong Catmull-Rom, Thap lat Trai/Phai, Ve lai Nong Ten/Phao, Xoa sach loi keo hien Doanh trai cu):
- **5 Ban do 480x270 goc xeo 45 do chi tiet cao (`MapPixelArt.cs` + `GameBalance.cs` + `ArenaView.cs`):**
  - Nang do phan giai map len `480x270` va noi suy duong uon luon bang **Catmull-Rom Spline** (`GameBalance.SampleSmoothPath`) dung chung giua anh map va `ArenaView.EvaluateMapPath` -> con duong cong mem mai tu nhien va quai di bam sat 100%.
  - Them bong do 45 do mep duong, bo co nhon, 420 bui co/soi, 85 cay/da sap xep theo do sau Y, va dia danh dac trung bam sat 7 anh mau Empire Warriors (Map 1 Thanh trang + Hao nuoc + Cau da + 2 Tuong Thien Than + Song xanh + Dong go + Bay cuu; Map 2 Rang nui tuyet + Phe tich vom vang + 3 O lua cam; Map 3 Day vach nui bang dung dung + 2 Cong hang go + 3 Xoay bang; Map 4 O nhen 5 ken to trang + Nam phat sang tim; Map 5 Ho lava + 2 Thac dung nham + Vien da ruc lua + Tinh the lua).
  - Phan bo lai deu 8 vi tri dat thap (`SlotAnchors`) doc theo 2 ben duong cong cho ca 5 ban do, tranh chong lan duong va tranh cum 1 cho.
- **Thap lat Trai / Phai thong minh theo huong quai (`SlotView.cs`):**
  - Khi ban quai ben Trai -> giu huong Trai (`+1`), khi ban quai ben Phai -> lat ngang sang Phai (`-1`) ma KHONG lam nguoc so cap (`tierText`), ket hop goc nghieng doc chinh xac (`-dyNorm * 7° * _facing`).
- **Thiet ke lai nong ban thap sac net (`TowerIsoArt.cs`):**
  - Ve lai han **Thap Tier 1 (No Go / Ballista)** va **Tier 2 (No Thep Lien Thanh)** voi 2 canh cung cong vuong goc than no, day cung chu V sang ro, mui ten sat/vang long do tho han ra phia truoc va anim keo-ban-giat 8 frame cuc ro rang.
  - Chuot lai nong phao **Tier 5 (Big Bertha)** va **Tier 8 (Phao Doi Twin)** thang ngang sang trai, co vanh dong, vet phan sang tren nong va lo nong den sau.
- **Sua dut diem loi nhac thap hien Doanh trai cu (`ArtConfig.cs` + `ArenaView.cs` + `MergeBossBuilder.cs`):**
  - `ArtConfig.SlotUnit`, `ArenaView.BeginDrag`, va `MergeBossBuilder` (`set.Barracks = set.Towers`) deu luon dung sprite Thap; tang `BuildVersion = 37` de Unity tu dong build lai toan bo anh map & thap moi.


### Da hoan thien o ban cap nhat v38 (4-Huong Truoc/Lung cho ca Thap & Quai, Bo Phao doi thanh Dragoons/Ancient of Fire/Ice Priestess/Hunters of the Moon, 15 Quai Empire Warriors nho 50%, Sua loi Thap bo quai & UI NEXT MAP / STAY):
- **Bo han "LAUNCH SIEGE" -> Popup `NEXT MAP` / `STAY` (`BossResultModal.cs` + `BossSelectModal.cs` + `StageController.cs` + `MergeGame.cs`):**
  - Go bo hoan toan `ApplyPhaseProgressDamage` cu trong `KillMonster`; tien trinh map tinh 100% theo **10 Wave**.
  - Khi pha xong Wave 10/10 -> hien popup `[TEN MAP] CLEARED!`, hien thuong Kim Cuong + Gem Tim va 2 nut ro rang **`NEXT MAP`** (sang map tiep theo) hoac **`STAY`** (o lai farm tiep).
- **Sua dut diem loi Thap thi thoang "dung im / quay lung khong ban" (`MergeGame.cs`):**
  - Sua `FindTarget()` va `FindSecondaryTarget()`: van uu tien chong ban thua (overkill) khi con nhieu quai, nhung **luon fallback ve con quai song gan thanh nhat (`bestUnclaimed ?? bestAny`)** nen thap KHONG BAO GIO ngung ban khi tren duong van con quai!
- **Nang diem ban dan len dung nong/tay/tinh the thap (`ArenaView.cs`):**
  - Bo sung `TowerMuzzleHeight(tier)` (+40..+52px tu tam o dat) de mui ten, tang da, ngoc luc bao, cau lua, thuong bang, song tien trang, set Tesla va tia Laser deu xuat phat ngay tu dau vu khi / ban tay phia tren thap.
- **Thiet ke lai Thap Tier 5–8 theo mau Empire Warriors + 4 Huong Truoc/Lung (`TowerIsoArt.cs` + `ArtConfig.cs` + `SlotView.cs`):**
  - **Tier 5 (thay Phao 1 nong):** **DRAGOONS** (Dien tho mai xuong rong om vien ngoc luc bao phat sang xanh).
  - **Tier 6 (nang cap Lua):** **ANCIENT OF FIRE** (Nguoi Lua da obsidian nut dung nham cam-vang, tay cam qua cau nham thach khong lo).
  - **Tier 7 (nang cap Bang):** **ICE PRIESTESS** (Tien Bang toc bac ao xanh ngoi dai sen pha le bang lo lung tren be xoáy bang).
  - **Tier 8 (thay Phao 2 nong):** **HUNTERS OF THE MOON** (Dien tho trang khuyet tim-bac voi 2 xa thu mat na so trang ban song tien nguyet quang).
  - **Ca 10 cap Thap** deu xuat du **2 mat (80 frame Truoc + 80 frame Lung = 160 frame)** -> tu dong chuyen 4 huong (Tren-Trai, Tren-Phai, Duoi-Trai, Duoi-Phai) theo vi tri quai!
- **15 Chung loai Quai Empire Warriors (nho 50%) + 4 Huong Di Chuyen (`MonsterIsoArt.cs` + `MonsterView.cs` + `ArenaView.cs` + `MergeBossBuilder.cs`):**
  - Tao moi 15 loai quai (Grando Swordsman, Grando Mage, Goblin Scout, Orc Warrior, Shadow Spider, Dire Wolf, Wolf Rider, Frost Yeti, Woolly Mammoth, Crimson Wyvern, Dark Cultist, Lava Golem, Shell Crusher, Void Wraith, Demon Warlord), moi loai co du **Mat Truoc + Mat Lung** (30 sprite), thu nho **50%** ty le chuan ban do ngang, tu dong xoay 4 huong theo tiep tuyen duong cong Catmull-Rom!
  - Tang `BuildVersion = 38` va xoa sach cache anh moi khi build lai.


### Da hoan thien o ban cap nhat v39 (5 Ban do 640x360 ghep tron 10 anh mau Top+Bottom, Kien truc Thap tach 2 lop De Co Dinh + Phan Tren quay 4 huong, Thap Tier 5 Phu Thuy Da Tim):
- **5 Ban do Ultra-HD Pixel-Art `640x360` bam sat tung chi tiet cua 10 anh mau (`MapPixelArt.cs` + `GameBalance.cs`):**
  - **Map 1 (`GREEN MEADOW` — ghep Anh 1+2):** Doanh trai quan doi goc Tren-Trai (3 leu vai trang + hang rao go nhon + bia tap ban + dong cui), phe tich cong da + thung go tren-giua, dien tho cay co thu om ho nuoc xanh + nha go ben phai, song xanh uon luon + cau da cong lon + thap canh da co duoc lua o goc duoi-phai, lua trai + phe tich goc duoi-trai, vong Vuong Mien ben Trai.
  - **Map 2 (`GOLDEN STEPPE` — ghep Anh 3+4):** 3 nhanh duong dat nau bo co vang gai nhon hoi tu ve Vong Vuong Mien ben Phai, rang nui da xam 3 goc, phe tich vom vang ben Trai, 2 o gai lua cam phat sang o giua, rung thong thu xanh-cam & thung go.
  - **Map 3 (`FROZEN VALLEY` — ghep Anh 5+6):** 3 nhanh duong bang chay cheo len phai, day vach nui bang dung dung + 2 cong hang go tuyet doc canh Tren-Trai, dinh nui tuyet mo xa goc Tren-Phai, 4 xoáy bang phat sang xanh, rung thong tuyet & Vong Vuong Mien ben Phai.
  - **Map 4 (`SHADOW FOREST` — ghep Anh 7+8):** 3 nhanh duong xam reu uon quanh **2 O Nhen To Trang Khong Lo** (trai & phai) hoi tu len Vong Vuong Mien Tren-Giua, 4 goc day gai goc nau xoan + cay hac am tim + hoc cay mat lua + hoa an thit do cam.
  - **Map 5 (`VOLCANO LAVA` — ghep Anh 9+10):** Tuong Phao Dai Hac Dien Thach khong lo doc canh tren voi **2 Cong Quai Do Ruc**, duoc lua, 2 thac dung nham tuong, vong dau sung quy + tinh the lua cam + ruong kho bau o giua; **Vuc Thac Dung Nham 3 dong** chia doi 2 nhanh duong o giua-duoi; vien dung nham cam-vang ruc doc toan bo mep duong va 2 Vong Vuong Mien (Duoi-Trai & Giua-Phai).
- **Kien truc Thap tach 2 phan (De Co Dinh + Phan Tren quay 4 huong doc lap) (`TowerIsoArt.cs` + `ArtConfig.cs` + `SlotView.cs` + `MergeBossBuilder.cs`):**
  - **6 cap tach 2 lop (`Base` co dinh + `Turret` quay 4 huong Truoc/Lung x Trai/Phai):** Tier 1 (No Go), Tier 2 (No Thep 2 Tang), Tier 3 (May Ban Da), **Tier 5 (Thap Phu Thuy Da Tim moi!)**, Tier 7 (Tien Bang), Tier 8 (2 Xa Thu Anh Trang) — de thap (thang, cua, bia ngam, dai sen, dien tho) dung vung 100% khong bao gio bi lat nguoc, chi vu khi/nhan vat tren dinh quay 4 huong va giat ban!
  - **4 cap nguyen khoi quay 4 huong:** Tier 4 (Golem Da), Tier 6 (Nguoi Lua Ancient of Fire), Tier 9 (Tesla), Tier 10 (Arcane Citadel).
- **Thap Tier 5 moi (`ARCANE STONE MAGE TOWER`):** De thap da xam vien co ngu & cua vom tim co dinh + **Phu Thuy ao tim mu chop nhon** cam gay pha le dung tren dinh quay 4 huong ban cau phep tim AOE. Tang `BuildVersion = 39`.


### Da hoan thien o ban cap nhat v45 (Giam 50% toc do quai + Ve lai DAY DU 32 Quai Vat 32x32 & 5 Boss Ban Do 48x48 chuan 4 huong):
- **Giam 50% toc do di chuyen cua quai (`MergeGame.cs` + `ArenaView.cs`):**
  - Chinh he so chia toc do tu `/ 11.5f` thanh `/ 23.0f` trong `MergeGame.cs` va dong bo chinh xac vao ham ban don dau `PredictMonsterFxPos(...)` trong `ArenaView.cs`.
- **Ve lai toan bo Bestiary 32 loai quai (32x32 HD) + 5 Boss Ban Do rieng (48x48 Ultra-HD) (`MonsterIsoArt.cs` + `ArtConfig.cs` + `ArenaView.cs` + `MergeBossBuilder.cs`):**
  - **32 Quai Thuong (`#00..#31`)** bam sat 7 dai anh mau, moi con co du **2 mat Truoc / Lung** (`Monster_00..31_F/B.png` = 64 sprite) xoay 4 huong theo tiep tuyen duong cong.
  - **5 Boss Ban Do (`Boss 1..5`, `48x48`)** bam sat 5 anh Boss cuoi: (1) Orc Warlord King, (2) Frost Yeti Behemoth, (3) Sylvan Wraith Empress, (4) Abyssal Skull Reaper, (5) Volcanic Demon Overlord — moi Boss co du 2 mat Truoc / Lung (`MapBoss_01..05_F/B.png` = 10 sprite), hien thi o Wave 10 cua moi Map.
  - Tang `BuildVersion = 45` de Unity tu dong build lai toan bo sprite & prefab moi.


### Da hoan thien o ban cap nhat v46 (Xoa sach 45 Boss cu + Bo nut Boss phu -> Boss ra chung Wave 10 + Nang cap 5 Boss 96x96 & 4 Hero 64x64 chi tiet gap doi x 8 frame gom ca chieu thuc dac biet!):
- **Xoa sach 45 anh Boss cu (`Boss_01..45.png`) & bo nut BOSS phu tren HUD (`MergeBossBuilder.cs` + `HudScreen.cs`):**
  - `CleanUnusedLegacySprites()` tu dong xoa sach 45 file `Boss_01..45.png`, `MapBoss_01..05_F/B.png` cu va `Hero_0..3.png` cu bang `AssetDatabase.DeleteAsset`.
  - Bo han nut BOSS phu goc duoi-phai HUD; Boss nay la thanh phan chinh thuc cua **Wave 10 moi Ban Do**, xuat hien o giua dot (vi tri thu 3) de hanh quan **CUNG DAN QUAI** di truoc va sau, co thanh mau do-vang, khang day lui va duoc tinh sat thuong Boss Slayer / Hero Boss DMG!
- **5 Boss Ban Do Ultra-HD `96x96` (chi tiet gap doi thap / gap 3 quai thuong!) x 8 frame x 2 mat Truoc/Lung = 80 sprite (`BossIsoArt.cs`):**
  - Frame `0..3`: Chu ky **Di bo** (chan buoc so le, giap vai/vu khi/ao choang/ngon lua chuyen dong).
  - Frame `4..7`: Chu ky **Tung Chieu Thuc Dac Biet** (`WARCRY CLEAVE`, `GLACIAL QUAKE`, `SPIRIT NOVA`, `SOUL REAP`, `MAGMA CATACLYSM`) tu dong trinh dien dinh ky khi Boss hanh quan tren duong (`MonsterView.TriggerSkillAnim` + `ArenaView.UpdateMonsters`).
- **4 Vi Tuong Ultra-HD `64x64` (chi tiet gap doi!) x 8 frame = 32 sprite (`HeroIsoArt.cs`):**
  - Frame `0..3`: Chu ky **Idle / San sang** (tho, ao choang bay, tinh the xoay, canh rong dap).
  - Frame `4..7`: Chu ky **Tung Tuyet Chieu** (`ROYAL VOLLEY`, `BLIZZARD NOVA`, `WAR GREED`, `DRAGON BREATH`) chay muot truc tiep tren chan dung HUD khi kich hoat skill va trong popup `HeroModal`.
  - Tang `BuildVersion = 46`.


### Da hoan thien o ban cap nhat v47 (Xoa day lui + co che o dat cu, Xoa nut META & 3 Prefab UI cu, Giam do den nut HUD, 2 o Diamond/Gem chuan anh mau co nut + xanh):
- **Xoa chuc nang cu cua Thap & O dat (`MergeGame.cs`):** Bo han hieu ung day lui (`KNOCK`) cua thap Tier 3-4 va tat toan bo co che o dat cu (`HasPowerTileMechanic`, `HasIceFreezeMechanic`, `HasOverheatMechanic`).
- **Bo han nut META thang thien & Xoa sach 3 Prefab UI cu khong dung (`MergeBossBuilder.cs` + `StageController.cs`):**
  - Xoa `BossSelectModal.prefab`, `PrestigeModal.prefab`, `StoryModal.prefab` khoi `Assets/Resources/UI/`.
  - Go bo nut `META` goc duoi-phai HUD.
- **Chinh HUD chuan anh mau Empire Warriors (`MergeBossBuilder.cs` + `HudScreen.cs`):**
  - Giam do den nen cac nut UI (`UPDATE`, `HERO`, `SHOP`, `SET`) tu `0.90` xuong `0.45` de nhin thoang ban do.
  - Thiet ke lai 2 o **Kim Cuong Xanh** va **Gem Tim**: thanh ngang den khoi vien dong-vang mong, icon vien ngoc troi ra mep trai, so trang in dam o giua, va nut `[+]` vuong xanh la tuoi sat canh phai (bam mo thang `ShopModal`).
  - Tang `BuildVersion = 47`.


### Da hoan thien o ban cap nhat v48 (Dai tu toan bo Popup theo Phong cach 1: Bang Go & Giay Da Co Dien Empire Warriors + Font Trung Co Fantasy):
- **Bo Sprite 9-Slice Bang Go & Giay Da moi (`UIStyleArt.cs` + `UIBuildKit.cs`):**
  - `WoodFrame.png` (khung go soi nau dam van go 3D + 4 nep dong dinh tan goc + nen giay da kem am), `ParchmentCard.png` (the giay da co vien nau), `DarkWoodInset.png` (khung go tram khac chim), `RibbonBanner.png` (dai ruy-bang do tham vien vang co duoi en tren dinh popup), `BevelButton.png` (nut bam 3D noi vien muc dam), `CloseSeal.png` (nut dong X hinh con dau sap do vien vang dong).
- **Dong bo Font chu Trung Co Fantasy (`Assets/Art/Fonts/`):**
  - Tu dong import `FantasyTitle.ttf` (`Palatino Linotype Bold`) cho tieu de ruy-bang / nut bam va `FantasyBody.ttf` (`Georgia Bold`) cho noi dung & chi so tren toan bo HUD va Popup (co vien muc nau dam de doc ro rang).
- **Ap dung dong bo len tat ca 7 Popup & Toast (`MergeBossBuilder.cs` + `ToastActivity.cs`):**
  - `UpgradeDrawer` + `UpgradeRow`, `HeroModal`, `ShopModal`, `SettingsModal`, `BossResultModal`, `OfflineRewardModal`, `ToastActivity` (bang go tram noi co CanvasGroup fade muot).
  - Tang `BuildVersion = 48`.


### Da hoan thien o ban cap nhat v49 (2 O Kim Cuong / Gem chuan 1:1 anh mau + Font Sans-Serif gon sac Trebuchet MS + Co chu nho gon de nhin):
- **2 O Kim Cuong Xanh & Gem Tim (`UIStyleArt.CurrencyBar`, `UIStyleArt.GreenPlusSquare`, `MergeBossBuilder.MakeCurrencyPill`):**
  - Thanh ngang den khoi mong gon (khong con vien vang day), **icon Kim Cuong / Gem to sac net troi han ra ngoai mep trai**, so trang gon o giua, va **nut `[+]` vuong xanh la tuoi co dau cong kem-vang day troi cao hon thanh ben phai**!
- **Font chu & ty le chu nho gon de nhin (`Trebuchet MS Bold` -> `Assets/Art/Fonts/GameFontBold.ttf` & `GameFontUI.ttf`):**
  - Xoa 2 file font Serif cu (`FantasyTitle.ttf`, `FantasyBody.ttf`), chuyen toan bo HUD & Popup sang font Sans-Serif gon sac, thu gon co chu (`18–26px` than/chi so, `30–40px` tieu de ruy-bang), giam vien outline xuong `1.6px` cho sac net.
  - Nen giay da am `#D8C296` + the kem sang `#F6ECD2` co bong do mong + nhan tieu de do gach am `#943D29` & muc nau dam `#332417` chuan anh mau 2.
  - Tang `BuildVersion = 49`.


### Da hoan thien o ban cap nhat v50 (Ve lai Gem Tim pha le luc giac 32x32 + Dong Vang Hoang Gia 32x32 + Avatar Hero / SKILL / AUTO hinh tron + 2 thanh Spawn/Merge mong gon den mo):
- **Gem Tim (`UIStyleArt.PurpleCrystalGem` 32x32):** Pha le luc giac doc thon cao, 3 mat cat 3D sang hong-tim ruc + vien tim den sac net chuan 1:1 anh mau.
- **Dong Vang (`UIStyleArt.RoyalGoldCoin` 32x32):** Dong xu vang 3D co be day canh, vanh doi vat sang, ranh chim, vet loe sang cheo va hoa tiet ngoi sao 4 canh noi giua dong xu (thay cho hinh tron 8x8 don dieu cu).
- **Avatar Hero, Nut SKILL, Nut AUTO deu la HINH TRON (`CircleMedallion` & `CircleButton` 72x72):**
  - Avatar Hero: khung tron vien vang dong nen den khoi mo goc duoi-trai.
  - Nut SKILL (118x118) & nut AUTO (78x78): nut tron 3D noi bo gon goc duoi-phai.
- **2 thanh `SpawnBar` & `AutoMergeBar` thu nho gon & dong bo voi thanh Wave:** Dung nen den khoi mo (`CurrencyBar`), cao mong 41px, chu trang gon 15-16px. Tang `BuildVersion = 50`.


### Da hoan thien o ban cap nhat v51 (Chuyen toan bo Popup sang Phong cach Phang Hien Dai — Khung Nau Ca Cao Bo Mem + Ruy-bang Xanh La Tuoi + Nut [X] tron chuan anh mau):
- **Lam muot anti-aliased (`FilterMode.Bilinear`) toan bo bo 6 sprite Popup (`UIStyleArt.cs` + `MergeBossBuilder.cs`):**
  - `WoodFrame.png`: Khung phang mau **nau ca cao am (`#634646`)** bo tron lon cuc min, khong vien den nang ne.
  - `RibbonBanner.png`: Dai ruy-bang **xanh la tuoi (`#28C454` + canh duoi en `#1FA144`)** bo mem troi tren dinh Popup voi chu trang sach.
  - `ParchmentCard.png` & `DarkWoodInset.png`: Cac the/o ben trong mau **nau socola chim (`#473030` & `#382323`)** bo tron mem.
  - `BevelButton.png`: Nut phang hien dai bo tron mem, day nhe khong vien den.
  - `CloseSeal.png`: Nut dong `[X]` hinh tron nau ca cao gon sach dat goc Tren-Phai moi Popup (`UpgradeDrawer`, `HeroModal`, `ShopModal`, `SettingsModal`).
- **Chu sach gon de nhin (`UIBuildKit.cs`):** Chu chinh trang sach, chu phu hong-kem am `#DBC2BF`, bo vien den tho tren chu popup. Tang `BuildVersion = 51`.


### Da hoan thien o ban cap nhat v52 (Bo tron hoan hao thanh Spawn/Merge + Sua loi thu tu cay Map 4 Shadow Forest + Avatar Tai Khoan Player & Popup Profile/Save-Load):
- **Bo tron con nhong hoan hao 2 thanh `SpawnBar` & `AutoMergeBar` (`UIStyleArt.PillTrack` + `MergeBossBuilder.cs`):** Thay khung ngoai goc vuong thanh `PillTrack.png` bo tron dau muot dong tam voi thanh xanh ben trong.
- **Sua dut diem loi thu tu cay Map 4 Shadow Forest (`MapPixelArt.cs`):**
  - Sap xep lai 5 cay trong `DrawThornyBriarCluster` theo chieu `Y` giam dan va ve re cay DUOI than cay.
  - Chan cay ngau nhien de len 4 cum cay gai goc & ve 2 cum cay tien canh (canh duoi) SAU danh sach `props` -> goc cay phia sau khong bao gio nhay len tan la cay phia truoc!
- **Them Avatar Tai Khoan Player goc Tren-Trai + Popup `ProfileModal` (`ProfileModal.cs` + `PlayerData.cs` + `MergeGame.cs` + `UIStyleArt.PlayerAvatar`):**
  - 4 mau Avatar hinh tron (Sao Do Vang, Khien Xanh, Vuong Mien Xanh La, Ngon Lua Tim), bam Avatar tren HUD mo Popup `PLAYER PROFILE` theo dung style phang Nau Ca Cao + Ruy-bang Xanh La Tuoi.
  - Ho tro doi Avatar (bam vao Avatar), doi Ten truc tiep (`InputField`), nut **`SAVE` / `LOAD`** Cloud Backup kem thoi gian luu gan nhat, bang thong so Rank / Tuong / Kim Cuong / Gem Tim / Vang / Map / Boss, va ID tai khoan + Phien ban. Tang `BuildVersion = 52`.


### Da hoan thien o ban cap nhat v53 (Tam Danh Thap tang dan theo cap Tier 1..10 + Vong Tam Danh + O Thong So Thap & Hero ben trai nut NEXT MAP + Cap nhat Shop Preview 100% Pixel-Art):
- **He thong Tam Danh Thap tang dan theo cap (`GameBalance.TowerRange`, `MergeGame.FindTargetInRange`):**
  - Tier 1 (`0.185` = Short) -> Tier 10 (`0.435` = Max), tinh khoang cach hinh tron chuan da bu ti le 16:9 (`dy * 9/16`) theo dung duong cong `GameBalance.EvaluateMapPath`.
- **Cham 1 lan vao Thap -> Hien Vong Tam Danh & O Thong So Thap (`SlotView.cs` + `ArenaView.cs` + `HudScreen.cs`):**
  - Cham 1 lan vao thap (khong anh huong keo-tha merge!) -> hien **Vong Tam Danh phat sang xanh (`RangeCircle.png`)** khop dung ban kinh ban va bat **O Thong So Thap** (`UnitInfoPanel`, phong cach den mo dong bo thanh Wave) dat ngay **ben trai nut `NEXT MAP`**!
  - Bo 4 icon chi so Pixel-Art (`IconStatSword`, `IconStatSpeed`, `IconStatTarget`, `IconStatShield`) hien thi Ten, He sat thuong, DMG, Speed, Range, DPS.
- **Ho tro san Thong So Hero ngay tai cung O Thong So nay:** Bam vao **Avatar Hero tron goc Duoi-Trai** se hien thong so Hero (`LV`, `+DMG%`, `CD`, `Active Skill`) y het anh mau `MIRIA`!
- Tang `BuildVersion = 53` va cap nhat ban xem truoc `shop_ui_preview.html` voi 100% icon Pixel-Art.

## v108. Cân bằng 25 map × 3 wave (2026-12-18) — số liệu mô phỏng, người dùng chốt hướng

Người dùng chốt: tổng **25 map**, mỗi map **3 wave** (`GameBalance.WavesPerMap = 3`: Wave 1 thường, Wave 2 có Mini-Boss, Wave 3 có Boss màn). Hiện mới có 5 map thật (`TotalMaps = 5`); khi thêm map chỉ cần tăng `TotalMaps` + thêm `MapDef`, bảng máu đã có sẵn tới map 25.

**Mô hình** (`.claudetools/BalanceSim`, chạy `dotnet run -c Release -- .. tune ts 2.5 te 10 tp 1.0 gr 0.03`):
- Vàng chỉ kiếm từ quái: `vàng = 3% máu quái` (tính theo từng con quái bị giết) (Mini-Boss x5.12, Boss x7.2), nhân hệ số vàng tướng/cổ vật (giả định 1.0 → 1.6 qua 25 map).
- **Tháp bị xóa sạch khi sang map mới** (giữ nâng cấp/vàng/ô) nên sức mạnh = ô mở + tốc độ sinh/ghép + `+3%/lv` sát thương + thời gian ở lại map (tháp ghép từ đầu; DPS tháp cấp t sụt dần theo cấp: 14,21,30,42,57,74,93,115,138,165).
- Vàng chia đều cho 4 chỉ số nâng cấp (Sinh tháp / Sát thương / Treo máy / Tự ghép), 40% vàng ưu tiên mở ô.
- Qua map khi DPS hiệu dụng (50% DPS bàn) ≥ DPS cần để hạ wave nặng nhất; mục tiêu mỗi map mất 1.4 chu kỳ wave (map 1) → 6 chu kỳ (map 25).

**Kết quả**: máu quái thường (Wave 1) theo map 1..25 = 101, 132, 147, 181, 205, 242, 267, 301, 338, 377, 405, 443, 487, 511, 566, 582, 615, 636, 669, 683, 726, 781, 819, 872, 894 (sau khi lam cham toc do sinh thap: 5.0s -> 2.60s o Lv.20, moi cap -0.12s); Wave w nhân `1+0.15(w-1)`; Mini-Boss x3.2, Boss màn x4.5. Số quái Wave 1/2/3 = 7/9/10 × `(1 + 0.045(k-1))` (map 25 ≈ 15/19/21 quái), khoảng cách spawn `1.45 − 0.035(k−1) − 0.10(w−1)` giây (≥0.55).
Thời gian chơi chủ động ≈ 2 giờ cho 25 map; vàng thu mỗi map ≈ 0.2k (map 1) → 26.9k (map 25); tổng ≈ 200k. Người dùng chốt: đa số người chơi sẽ THUA nhiều lần mỗi map rồi cày vàng (thua = quay lại Wave 1, giữ tháp/nâng cấp; mô phỏng: wave nào DPS chưa đủ thì thua, chỉ nhận vàng của những con quái đã bị giết trước khi thành mất hết 3 mạng). Thời gian chơi ≈ 3h20 cho 25 map.

**Quyết định (người dùng)**: với vàng = 10% máu quái thì 4 chỉ số nâng cấp đầy cấp quanh map 15–22 và dư ~400k vàng không có chỗ tiêu → **giảm vàng kiếm được xuống 3.5% máu quái**. Kết quả map 25: Sinh tháp 20/20, Sát thương 25/30, Treo máy 15/15, Tự ghép 14/15 (gần đầy đúng cuối game).

## v154. 10 MAP: 5 thao nguyen + 5 BANG (2026-12-18)
- GameBalance.TotalMaps = 10. Map 1..5 = thao nguyen, map 6..10 = BANG (Dong Tuyet, Ho Bang, Nui Tuyet, Rung Thong Bang, Dinh Bang Gia). GameBalance.ThemeOf(mapId) lap lai 5 chu de quai/trum/cot truyen cho map 6..10 (chua co art rieng).
- Duong/o dat/co/cong cua map bang lay tu 5 anh mau (.claudetools/map_ice, cong cu .claudetools/IceTrace): mat na duong = xam (da) + xanh ngoc (bang); luoi 3px sinh ra Assets/Script/Editor/MapPixelArt.IceData.cs; ve bang MapPixelArt.Ice.cs (GenerateIceMap).
- Chuyen map: man loading tu dong vao man khi tai xong (khong con nut TIEP TUC).


## v158. 15 MAP: them 5 map SA MAC (11..15) (2026-12-18)
- TotalMaps = 15: map 11..15 = SA MAC (Hoang Mac, Bai Xuong Kho, Thanh Co, Doi Cat Vang, Oc Dao). Anh mau .claudetools/map_sand (460x360), cong cu .claudetools/SandTrace (mat na duong = cat kem; cho ho nho giua 2 doan duong duoc noi bang 'cau' chi phi cao), luoi 2px sinh Assets/Script/Editor/MapPixelArt.SandData.cs, ve bang MapPixelArt.Sand.cs. Toa do duong dung RS(x,y) = x/460, 1 - y/360.
- Map nao cung 8 o dat, mo san 5 o (khoa 3 o). Canh chuyen man: map co = chu de 1, map bang = chu de 3, map sa mac = chu de 2.


## v159. CONG DICH CHUYEN (map sa mac) (2026-12-18)
- Duong di co the gom nhieu DOAN noi bang cong dich chuyen: diem waypoint co thanh phan thu 3 = 1 (GameBalance.RSJ) la DIEM RA cua cong - quai nhay thang tu diem truoc sang diem do (khong ton quang duong). GameBalance.PathJumpTs tra ve tien do t tai cac cong; MergeGame phat MonsterTeleportedMessage, ArenaView ve vong tim o cong vao/ra.
- Map 11 (Hoang Mac): duong xanh di qua 2 cap cong (da nut tren-phai -> da nut duoi-phai; da nut duoi-giua -> hang dong tren-trai) roi nhap lan hong. Cong ve trong MapPixelArt.Sand.cs (SandPortals). Map 12..15 chua co cong.


### v162 — 5 map NÚI LỬA (map 16..20)
- `TotalMaps = 20`. Map 16..20 vẽ theo 5 ảnh mẫu 453x343 (`.claudetools/map_lava`): đường đá lát xám trên nền tro tối, dung nham ở trên, cây chết, đá núi lửa, khe nứt phát sáng. Sinh bởi `MapPixelArt.Lava.cs` + `MapPixelArt.LavaData.cs` (lưới 2px từ `.claudetools/LavaTrace`).
- Mỗi map 8 ô đất; map 16/17/19/20 có 2 đường nhập lại, map 18 một cổng chia 2 nhánh (2 cờ phải + 2 cờ trái). Map 20 có 2 cờ trang trí bên phải (`LavaDecoFlags`). Không có cổng dịch chuyển.
- Chủ đề quái/trùm dùng `ThemeOf` (lặp 5 chủ đề); cảnh chuyển màn dùng chủ đề 5 (núi lửa).

### v164 — Trang trí thêm cho map 11..20
- `MapPixelArt.Deco.cs`: sa mạc thêm cọ, bụi khô, lều, cột đá gãy, thùng gỗ, sọ bò, gợn cát; núi lửa thêm hồ nham, tinh thể obsidian, lò lửa, đống xương, cột gãy, thùng, tàn lửa. Số vật trang trí rải thêm (46 / 42).

### Mở khóa dần (2026-12-21)
- Người chơi mới chỉ có tháp tự sinh + ghép tay (tutorial bước 1–2). Các nút chưa mở ở **thanh điều hướng dưới** (Đấu Trường, Hầm Ngục, Nâng cấp, Tướng, Cửa hàng) vẫn thấy icon nhưng phủ đen mờ, không bấm được (`[LockShade]`); mọi nút khác (chân dung Tướng, kỹ năng, Rương, Nhiệm vụ, AD, Huy chương, Boss, nút +) **ẩn hẳn** (CanvasGroup alpha 0) — `HudScreen.ApplyFeatureLocks`.
- **Thua = hết 3 mạng và reset màn** (`LeakMonster` → `RegisterDefeatUnlock`): thua lần 1 mở **NÂNG CẤP** (bước 3); thua lần 2 (chỉ tính khi đã xong bước 3) mở **TƯỚNG** (bước 4–6); mở bảng Tướng xong mở **CỬA HÀNG** (bước 7); nhận quà (bước 8) hoặc BỎ QUA → `AllUnlocked`. Nhiệm vụ, Đấu Trường, Huy chương, Boss, quảng cáo chỉ mở khi **QUA MÀN 1** (`UnlockStage = 3`, `MiscUnlocked`). Chuỗi chuỗi `GuideDirector` dạy Rune/Kỹ năng như cũ.
- Qua Màn 2 mà chưa thua: nhảy thẳng bước 6 và `UnlockStage = 2`.
- Dữ liệu: `PlayerData.UnlockStage` (0..2) + `AllUnlocked`, lưu `tutorialVersion = 4`. Save cũ (version < 4) mở hết (`UnlockStage = 3`).
- Bước tutorial 3 và 4–6 chỉ hiện khi cổng mở (`MergeGame.TutorialGateOpen`), nên giữa bước 2 và lần thua đầu người chơi tự do chơi.
- Nút "Chơi lại hướng dẫn" trong Cài đặt không khóa lại tính năng (AllUnlocked giữ nguyên).
- Chuỗi 10 bước chia 3 đợt, trải đều ở Màn 2 (`GuideDirector.GroupReady`): Rương (bước 1–2) ngay khi mở Màn 2; Rune (3–7) từ Đợt 4; Lên cấp + Kỹ năng (8–10) từ Đợt 8; sang Màn 3 thì không chờ nữa.
- Nút RƯƠNG BÁU mở cùng nhóm sau Màn 1. Chuỗi `GuideDirector` (Rương → Rune → Kỹ năng) **chỉ bắt đầu khi qua Màn 1** (`MiscUnlocked`) và đã xong tutorial đầu, không còn bắt đầu ngay sau quà tân thủ.
- Hướng dẫn Cổ vật tách khỏi chuỗi `GuideDirector` đầu (còn 10 bước: Rương → Rune → Kỹ năng): chỉ hiện 1 lần, khi đã xong chuỗi đầu và **đủ tiền mua cổ vật đầu** (`RelicGuideEligible`, lưu `GuideMemory` `relic_tab`/`relic_done`). Hộp chữ của `GuideDirector` dùng cùng khung/kiểu chữ với hộp tutorial đầu (tiêu đề vàng `n/N • TÊN`).
- Bảng Tướng: hàng 4 ô chọn Tướng căn đều (chân dung giữa ô, thanh `Lv.N`/`KHÓA` bên dưới), bỏ 2 ô khóa trang trí.

### Chỉnh lại luồng mở khóa (2026-12-21, bản mới nhất — thay các mục trên khi mâu thuẫn)
- **Màn 1 chỉ dạy 3 việc:** tháp tự sinh (bước 1) → ghép (bước 2) → NÂNG CẤP + Tự ghép (bước 3, sau lần thua đầu). **Không** giới thiệu Tướng và Cửa hàng ở Màn 1.
- **Sang Màn 2** (`UnlockStage = 3`): mở Tướng + Nhiệm vụ + Rương + Đấu Trường + các nút còn lại. Tutorial chạy tiếp bước 4–8 (ra lệnh Tướng → Tự động → mở Tướng → Cửa hàng → quà), sau đó chuỗi `GuideDirector` 10 bước trải 3 đợt.
- Hết 3 mạng lần 2 không còn mở thêm gì. Qua Màn 1 mà chưa thua: bỏ bước 3, nhảy bước 4.
- **Bảo vệ tiền (Kim Cương / Gem Tím) trước khi được hướng dẫn** (`MergeGame.SpendLocked(minStep)`, theo `GuideStep`): rương trả tiền mở từ bước 3, cường hóa Rune từ bước 4, ghép Rune từ bước 5, lên cấp Tướng từ bước 8; mở Tướng mới, trang bị, trang phục, gói shop, cổ vật, hồi mạng chỉ mở khi xong chuỗi (`GuideStep = 100`). Bấm vào khi còn khóa hiện toast "Chưa mở: sẽ có hướng dẫn riêng ở Màn 2!". Save cũ (version < 4, `GuideStep = 0`) được đặt 100 nên không bị khóa.

### Sinh tháp & Tự ghép thông minh (2026-12-21)
- **Chọn ô sinh có trọng số** (`MergeGame.PickSpawnSlot`): ô trống gần tháp cấp 1 được ưu tiên (dễ ghép); ô vừa ghép xong bị giảm xác suất ~1.2s để không đè hiệu ứng.
- **Báo trước ô sinh** (`NextSpawnSlot`, `SlotView.SetSpawnPreview`): khi thanh sinh đạt 70%, ô sắp nhận tháp nháy xanh lá.
- **Tự ghép** ưu tiên cặp CAO nhất khi còn >1 ô trống; gần đầy bàn thì ghép cặp THẤP nhất để dọn chỗ (chống kẹt).
- **Bàn đầy:** thanh sinh đổi cam, thanh tự ghép nhấp nháy vàng. Lời hướng dẫn bước 1 và 3 đã cập nhật (`StoryScript`).

### Rune: khóa gắn cho Tướng chưa mở + hiệu ứng (2026-12-21)
- Tướng CHƯA MỞ không gắn được Rune (`TryToggleEquipRune`/`TryEquipRuneToSlot` trả false + toast).
- Hiệu ứng bảng Cường hóa/Ghép Rune (`UI/RuneFx.cs`, chạy bằng code): cường hóa thành công = nổ hạt vàng + chữ "+N!" + icon nảy; thất bại = icon rung + hạt xám/đỏ + "THẤT BẠI"; ghép = 2 viên bay vào nhau rồi nổ hạt vàng/tím + "N SAO!".
- Chuỗi hướng dẫn Màn 2 giờ có **11 bước**: thêm bước "CHỌN RUNE" (người chơi tự chạm Rune đang sáng) trước CƯỜNG HÓA. Ngưỡng khóa chi tiêu dời theo: cường hóa ≥5, ghép Rune ≥6, lên cấp Tướng ≥9. Hiệu ứng Rune đã làm to hơn (chớp sáng, vành hạt, chữ lớn) và vẽ trên toàn bảng Tướng.

### Tốc độ Tướng, AUTO tung chiêu trúng hơn, bước hướng dẫn dùng chiêu (2026-12-22)
- Tốc độ chạy của Tướng ×1.5 (`GameBalance.HeroMoveSpeed`).
- AUTO tung chiêu (`MergeGame.PickSkillAim`): ĐOÁN vị trí quái lúc chiêu trúng (thời gian Tướng chạy tới + nhảy) rồi chọn tâm phủ NHIỀU quái nhất trong bán kính chiêu; trước đây ngắm vào vị trí quái lúc bấm nên hay hụt.
- Chuỗi hướng dẫn Màn 2 thêm bước 12 "DÙNG KỸ NĂNG" (bấm nút KỸ NĂNG rồi chạm bản đồ; chỉ tính lần tung TAY `ManualSkillCasts`, tự nạp đầy năng lượng chiêu). Hộp thoại "skill_use_guide" cũ bị tắt.

### Hồ sơ: chọn avatar + bước 1 hướng dẫn (2026-12-22)
- Avatar tài khoản chọn trong lưới 21 ảnh (4 huy hiệu + 4 Tướng + 5 Trùm + 8 Quái, lấy từ art có sẵn: `ArtConfig.PlayerAvatar`, `GameBalance.PlayerAvatarCount`). Bấm ảnh trong Hồ sơ mở bảng chọn (`ProfileModal.BuildPicker`); có nhãn "ĐỔI" ở ảnh và ô tên. Save cũ (chỉ số 0..3) vẫn hợp lệ.
- Bước 1 hướng dẫn: nút TIẾP TỤC nhỏ ở góc trên-phải, chỉ hiện khi đủ 2 tháp và game đóng băng cho tới khi bấm.

## Viết lại cốt truyện hướng dẫn (2026-12-22)
- Mạch thống nhất "Vương Miện Vỡ": Chúa Quỷ đập vỡ Vương Miện Eldoria thành 4 mảnh, mỗi vùng giữ 1 mảnh (Đồng Cỏ M1–5, Băng M6–10, Sa Mạc M11–15, Núi Lửa M16–20; M20 hạ Chúa Quỷ lấy mảnh cuối). Sir Aldric dẫn đường.
- Bỏ các câu đùa rời rạc (kem tan, mì, đèn ngủ, idol). Toàn bộ lời trong `StoryScript.cs` ngắn gọn, giữ nguyên thông tin cơ chế.

## HẦM NGỤC (2026-12-22)
- Mở khi qua Màn 5 (`DungeonSystem.UnlockMap = 6`), vào bằng tab HẦM NGỤC trên HUD. Dùng chung `ArenaModal` (chế độ `ShowDungeon`) và `ArenaBattleModal` (cờ `Dungeon`), nền hầm vẽ bằng code `UI/DungeonArt.cs`.
- 6 quái (`DungeonSystem.Monsters`), mỗi quái 1 kỹ năng: Giáp Dày, Hút Máu, Gây Độc, Đập Choáng, Phản Đòn, Nổi Điên (mô phỏng trong `ArenaDuel`). Thắng quái nào thì quái đó tăng 1 cấp độ khó (lực chiến mục tiêu ×1.22/cấp) và mở quái kế tiếp.
- 5 lượt/ngày. Thắng nhận +1 RƯƠNG HẦM NGỤC (+ ít Kim Cương); mở ở tab RƯƠNG của Cửa Hàng (nút tím hiện ở đáy khi có rương), ra Rune 4–5 sao, cấp Rune tăng theo độ khó cao nhất.
- Số liệu (700 lực chiến gốc, hệ số quái, tỉ lệ rương) là tạm, cần chỉnh khi chơi thử. Lưu PlayerPrefs `MIB_DUNGEON_*`.
