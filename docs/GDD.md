# MERGE IDLE BOSS *(Working Title)* — TÀI LIỆU THIẾT KẾ GAME (GDD)

- **Thể loại:** Hybrid-Casual Merge Idle kết hợp Thủ Thành, Công Thành & Nhập Vai Thủ Lĩnh
- **Nền tảng:** Mobile (Android — màn hình dọc Portrait `9:16`)
- **Đối tượng người chơi:** Người chơi Mobile yêu thích dòng Merge, Idle Tower Defense và thu thập/nâng cấp nhân vật; thời lượng phiên chơi linh hoạt `3–7 phút/lần`
- **Phong cách đồ họa:** 2D Pixel-Art tông sáng, nhiều màu sắc, giao diện hiện đại tối ưu thao tác một tay

---

## 1. Giới Thiệu Chung

**Merge Idle Boss** là tựa game nhàn rỗi ghép công trình (Merge Idle) màn hình dọc, kết hợp lối chơi **luân phiên hai giai đoạn Thủ Thành ↔ Công Thành** theo hành trình chiến dịch **4 Chương cốt truyện** trước khi mở khóa **Chế độ Vô Tận (Endless Mode)**.

Người chơi bắt đầu với bàn cờ **8 ô** (mở sẵn 3 ô), tự động sinh và kéo ghép hai công trình cùng cấp lên cấp cao hơn (tối đa **10 cấp**). Ở tầng dài hạn, người chơi phát triển **Thủ Lĩnh (Commander)** thông qua trang bị, kỹ năng gacha, các hầm ngục (Dungeon) tài nguyên và tranh tài trên **Bảng Xếp Hạng Đấu Trường (Asynchronous PvP)**.

### Giá trị cốt lõi của sản phẩm
1. **Nhịp chơi luân phiên Thủ Thành ↔ Công Thành (tổng 8 màn chiến dịch):**
   - **Pha Thủ Thành (Defense):** Ghép **10 cấp Tháp phòng thủ** sở hữu đặc tính chiến đấu khác nhau để tiêu diệt quái vật và rút cạn thanh tiến độ làn sóng xâm lược (`WAVE PROGRESS`).
   - **Pha Công Thành (Siege):** Ghép **10 cấp Doanh Trại**, xuất kích **10 chủng loại Lính** chia theo 3 vai trò (Chống chịu, Tầm xa, Xung kích) giao tranh trực diện và đánh sập Thành Địch (`ENEMY FORTRESS`).
2. **Mỗi Chương một môi trường, một cơ chế tương tác và một nâng cấp riêng:** Mỗi vùng đất mới thay đổi hoàn toàn bối cảnh, kiến trúc tòa thành, mở ra cơ chế tương tác tay riêng trên bàn cờ đi kèm một chỉ số nâng cấp đặc thù (tự đặt lại và biến đổi khi sang Chương mới).
3. **10 cấp công trình khác biệt rõ rệt về vai trò chiến đấu:** Nâng cấp bậc mới không chỉ tăng chỉ số mà còn mở khóa hiệu ứng chiến thuật (đẩy lùi, nổ lan AOE, làm chậm, bắn đôi, sét nhảy, lính tầm xa bắn hỗ trợ).
4. **Chiều sâu dài hạn & Mô hình kinh doanh hoàn chỉnh:** Kết hợp kinh tế Idle chuẩn mực (*Buy x1/x10/MAX*, mốc thưởng *Milestones*, **Tái sinh Prestige 10 chỉ mục**) cùng hệ thống **Thủ Lĩnh (Hero) + Rương Gacha + Dungeon + Đấu Trường Solo Bất Đồng Bộ (Async PvP)**.

---

## 2. Hành Trình Chiến Dịch 4 Chương → Chế Độ Vô Tận

Mỗi Chương gồm **2 giai đoạn liên tiếp**: *Phòng thủ giữ thành* → *Phản công chiếm pháo đài địch*. Khi chiếm được thành mới, viện binh đối phương kéo đến phản công đòi lại lãnh thổ, mở ra Chương tiếp theo ngay tại vùng đất vừa chinh phục.

| Chương | Vùng đất & Tòa thành | Cơ chế tương tác đặc trưng | Nâng cấp riêng của Chương |
| :--- | :--- | :--- | :--- |
| **Chương 1** | **Thảo Nguyên Xanh** *(Thành Cát)* | **Chạm tua nhanh Spawn:** Chạm trực tiếp vào thanh Auto-Spawn để rút ngắn thời gian sinh công trình (`-0.4s/lần`), tạo nhịp thao tác chủ động ngay từ phút đầu. | **Gold Bounty:** Tăng lượng Vàng rơi từ quái vật (`+12%/cấp`). |
| **Chương 2** | **Cao Nguyên Nắng Đỏ** *(Thành Đá Đỏ)* | **Ô Năng Lượng (`Solar Tile`):** Một ô trên bàn cờ phát sáng vàng và đổi vị trí định kỳ, nhân tốc độ bắn/xuất quân thực tế cho đơn vị đặt trên đó — khuyến khích kéo công trình cấp cao nhất vào ô sáng. | **Solar Tile:** Tăng hệ số tốc độ ô sáng (`×2.0 → ×4.5`) và kéo dài thời gian đứng yên (`18s → 38s`). |
| **Chương 3** | **Rừng Băng Tuyết** *(Thành Băng Xanh)* | **Đóng Băng (`Ice Freeze`):** Khí hậu lạnh giá định kỳ đóng băng một ô (làm chậm tốc độ bắn). Băng **tự tan sau khoảng 8 giây** để không cản trở treo máy; người chơi chạm nhanh vào ô để phá băng ngay lập tức và nhận **tăng tốc `+30%` trong 4 giây**. | **Ice Breaker:** Giảm số lần chạm phá băng (`3 → 2 → 1 chạm`), rút ngắn thời gian tự tan, giảm mức độ làm chậm và giãn chu kỳ đóng băng. |
| **Chương 4 (Hồi kết)** | **Vùng Nham Thạch** *(Hoàng Thành Hắc Diện)* | **Quá Nhiệt & Làm Mát (`Overheat`):** Hoạt động liên tục làm tích tụ nhiệt. Ở ngưỡng `60%–99%`, công trình đạt trạng thái **nòng nóng (`+20%` sát thương)**; chạm `100%` sẽ quá nhiệt (bắn chậm cho đến khi tự nguội). Chạm trực tiếp vào ô để làm mát ngay và duy trì hỏa lực tối ưu. | **Water Cooling:** Tăng hiệu quả làm mát mỗi lần thao tác (`-45% → -100%`), giảm lượng nhiệt tích mỗi phát bắn và tăng tốc độ tản nhiệt tự nhiên. |
| **Chương 5+ (Endless)** | **Chế Độ Vô Tận** | Mở khóa sau khi chinh phục Hoàng Thành Chương 4: xoay vòng 4 vùng đất với độ khó tăng tiến không giới hạn và **kích hoạt đồng thời cả 3 cơ chế môi trường**. | **Elemental Core:** Cường hóa đồng thời cả 3 cơ chế đặc biệt. |

---

## 3. Vòng Lặp Lối Chơi (Core Loop) & Trải Nghiệm Đầu Game

```mermaid
flowchart LR
    A["Tự động sinh / Chạm tua nhanh Spawn<br/>(Bàn 8 ô, mở sẵn 3 ô)"] --> B["Kéo ghép Merge<br/>(2 cấp T -> 1 cấp T+1, tối đa cấp 10)"]
    B --> C["Chiến đấu tự động + Kỹ năng riêng<br/>(Thủ Thành: 10 Tháp | Công Thành: 10 Lính)"]
    C --> D["Rút Thanh Tiến Độ & Kiếm Vàng<br/>(Kèm 3 mốc thưởng 75% / 50% / 25%)"]
    D --> E["Nâng cấp Pop-up & Mở khóa ô<br/>(Buy x1 / x10 / MAX + Nâng cấp riêng Chương)"]
    E --> A
    C -. "Nhiệm vụ phụ" .-> B5["Khiêu chiến 5 Boss & Dungeon<br/>(Vàng, Huân Chương, Chìa Gacha)"]
    D --> F["Hoàn thành mục tiêu Pha<br/>(Sang Công Thành / Chương mới)"]
    F --> G["Tái sinh (Prestige) & Nuôi Thủ Lĩnh<br/>(10 Meta Upgrades + Trang bị + Async PvP)"]
```

### Trải nghiệm 60 giây đầu tiên (FTUE)
- Người chơi bắt đầu với 3 ô mở sẵn trên Thảo Nguyên Xanh, chạm thanh Spawn để đẩy nhanh lượt sinh đầu tiên và thực hiện thao tác kéo ghép cặp tháp cấp 1 thành cấp 2.
- Sau 30–60 giây đầu tiên, người chơi đủ Vàng mua những cấp nâng cấp đầu tiên trong Pop-up `▲ UPGRADES`, mở ô thứ 4 và cảm nhận sự khác biệt rõ rệt về hiệu ứng khi ghép lên các bậc tháp cao hơn.

### Quy tắc trên bàn cờ 8 ô
- **Kéo thả tự do:** Thả vào ô trống để di chuyển; thả vào ô khác cấp để hoán đổi vị trí (hữu ích khi đưa tháp mạnh vào Ô Năng Lượng hoặc né đòn Boss); thả vào ô cùng cấp (`< 10`) để hợp nhất lên cấp cao hơn (`×2.6` sát thương mỗi bậc, tăng `+30%` tổng hỏa lực).
- **Chạm trực tiếp:** Chạm vào ô khóa tiếp theo để mở bằng Vàng; chạm vào ô đang mở để phá băng (Ch.3) hoặc làm mát khi tích nhiệt (Ch.4).

---

## 4. Hệ Thống Chiến Đấu, Vai Trò Đơn Vị & Nhiệm Vụ Phụ

### 4.1. Pha Thủ Thành (Defense) — 10 Cấp Tháp & 5 Chủng Loại Quái
Mỗi nhóm cấp Tháp mở khóa hiệu ứng chiến đấu riêng, tạo động lực rõ rệt cho từng mốc hợp nhất:

| Nhóm cấp Tháp | Tên đại diện | Hình thức tấn công & Đặc tính chiến đấu |
| :---: | :--- | :--- |
| **Cấp 1 – 2** | Chòi Gác Gỗ, Tháp Cung Thủ | **Mũi tên liên thanh (`0.68s/phát`):** Bắn mũi tên mảnh dài tốc độ cao, liên tục. |
| **Cấp 3 – 4** | Tháp Nỏ Ballista, Tháp Đá Răng Cưa | **Đạn đá đẩy lùi (`1.15s/phát`):** Phóng tảng đá xoay nặng đẩy quái giật lùi rõ rệt khỏi cổng thành. |
| **Cấp 5 – 6** | Tháp Pháo Đơn, Tháp Lửa | **Cầu lửa AOE + Thiêu Đốt (`1.30s/phát`):** Nổ quầng lửa rộng (`55%` sát thương sang tối đa 3 quái) và đốt cháy đỏ quái rút máu liên tục 3 giây. |
| **Cấp 7** | Tháp Phép Băng | **Tinh thể băng (`0.95s/phát`):** Nhuộm xanh mục tiêu và làm chậm **50%** tốc độ di chuyển trong 3 giây. |
| **Cấp 8** | Pháo Đôi | **Loạt đạn song song (`0.90s/phát`):** Xả cùng lúc 2 viên đạn từ 2 nòng pháo vào 2 mục tiêu. |
| **Cấp 9** | Tháp Sét Tesla | **Tia sét zigzag (`0.85s/phát`):** Phóng tia sét tức thì nối chuỗi từ tháp giật lan sang 3 quái vật (`55%` sát thương lan). |
| **Cấp 10** | Tháp Pha Lê | **Chùm tia Laser xuyên (`1.05s/phát`):** Bắn tia năng lượng xuyên thẳng, sở hữu sẵn `+30%` tỷ lệ chí mạng (`CRIT!`). |

- **5 chủng loại Quái vật** mở dần theo cấp tháp cao nhất đạt được: *Grunt* (cân bằng), *Runner* (chạy nhanh), *Swarm* (đi theo đàn), *Tank* (máu dày, đi chậm), *Elite* (tinh nhuệ). Quái lọt xuống cuối đường sẽ cướp một lượng nhỏ Vàng.
- **Mục tiêu pha:** Tiêu diệt quái để rút cạn thanh **`WAVE PROGRESS`** (có 3 mốc thưởng Vàng tại `75% / 50% / 25%`), mở đường tiến sang pha Công Thành.

### 4.2. Pha Công Thành (Siege) — 10 Cấp Doanh Trại & 3 Vai Trò Lính
Mỗi cấp Doanh Trại huấn luyện một chủng loại lính tương ứng, phối hợp theo **3 vai trò chiến thuật**:
- **Tuyến trước chống chịu (Tanker — Cấp 3 Kiếm Khiên, Cấp 8 Paladin, Cấp 10 Chiến Binh Rồng):** Sở hữu lượng máu cao hơn `45%` và có khả năng **đẩy lùi quân địch** khi giao tranh cận chiến.
- **Hỏa lực tầm xa (Ranged — Cấp 4 Cung Thủ, Cấp 9 Pháp Sư):** Dừng lại ở khoảng cách an toàn phía sau tuyến đầu để **bắn tên / cầu phép hỗ trợ** mà không chịu sát thương phản đòn cận chiến.
- **Đội quân xung kích (Vanguard — Cấp 1 Trinh Sát, Cấp 2 Chiến Binh, Cấp 5 Lính Thương, Cấp 6 Viking, Cấp 7 Kỵ Sĩ):** Tốc độ hành quân nhanh, dồn sát thương xuyên tuyến và húc trực diện vào thanh máu **`ENEMY FORTRESS`** (kèm 3 mốc phá tường `75% / 50% / 25%`) để chiếm thành.

### 4.3. Nhiệm Vụ Phụ: 5 Boss Săn Thưởng
- Truy cập qua nút **`BOSS`** ở cạnh phải màn hình ở cả pha Thủ và pha Công (thời lượng **40 giây/trận**).
- Độ khó của 5 con Boss được phân bổ đồng đều theo tiến trình phát triển đội hình từ cấp 1 đến cấp 10.
- **Cơ chế chiến thuật an toàn:** Trong trận Boss, tự sinh và hợp nhất tạm khóa; Boss định kỳ báo hiệu đỏ (`2.2s`) trước khi đập phá `1 → 4` ô, yêu cầu người chơi kéo chuyển vị trí tháp để bảo toàn hỏa lực hạ Boss trong 40 giây. **Trạng thái bàn cờ chính được khôi phục nguyên vẹn sau trận đấu**, giúp người chơi mạnh dạn thử sức mà không lo mất tháp quý. Hạ Boss lần đầu thưởng cục Vàng lớn và **Huân Chương vĩnh viễn**.

---

## 5. Kinh Tế Idle, Nâng Cấp & Hệ Thống Tái Sinh (Prestige)

### 5.1. Vàng & 5 Nâng Cấp Trong Vòng (`BUY: x1 / x10 / MAX`)
Chi phí tăng theo hàm mũ chuẩn dòng Idle Incremental, đi kèm các **mốc thưởng (Milestones)** tại cấp `10 / 25 / 50 / 75 / 100...`:
1. **Spawn:** Giảm thời gian tự sinh công trình (`5.0s → 1.1s`).
2. **Damage:** Tăng sát thương cơ bản, mỗi mốc thưởng nhân thêm `×1.75` sát thương.
3. **Offline:** Mở rộng thời gian tối đa tích lũy Vàng ngoại tuyến (giữ nguyên khi qua màn) và tăng hiệu suất treo máy theo mốc.
4. **Auto Merge:** Mở khóa tự động hợp nhất cặp thấp nhất và chống kẹt bàn đầy.
5. **Nâng cấp riêng của Chương (`[CH.X]`):** Tăng cường trực tiếp cơ chế đặc trưng của vùng đất hiện tại, tự đặt lại và biến hình sang chỉ số mới khi qua Chương.

### 5.2. Huân Chương & 10 Nâng Cấp Tái Sinh Vĩnh Viễn (Prestige / Meta)
Khi tiến độ chạm ngưỡng khó hoặc khi hoàn thành mục tiêu pha, người chơi có thể **Tái sinh (Prestige Reset)** để nhận **Huân Chương (Medals)** vĩnh viễn. Mỗi Huân Chương tích trữ tự động cộng **`+15%` sát thương & lượng Vàng**, đồng thời dùng để mở khóa **10 nâng cấp vĩnh viễn** có chi phí tăng sâu từ giai đoạn đầu đến hậu kỳ:
1. **War Banner** (`20 M`): Nhân sát thương vĩnh viễn (`×1.35`/cấp).
2. **Golden Vault** (`25 M`): Nhân lượng Vàng kiếm được (`×1.35`/cấp).
3. **Rapid Foundry** (`40 M`): Rút ngắn vĩnh viễn thời gian Auto-Spawn (hạ sàn xuống tới `0.65s`).
4. **Start Slots** (`60 M`): Mở sẵn `3 → 7` ô ngay giây đầu mỗi vòng mới.
5. **Keep Auto-Merge** (`80 M`): Giữ sẵn cấp độ Auto-Merge sau khi Tái sinh.
6. **Boss Slayer** (`120 M`): Tăng sát thương lên Boss và lượng thưởng Vàng/Huân Chương từ Boss.
7. **Critical Strike** (`180 M`): Mở tỷ lệ đánh chí mạng (tối đa `60%`) gây `×2.5` sát thương.
8. **Siege Breaker** (`260 M`): Tăng tốc độ rút thanh tiến độ làn sóng và thanh máu Thành Địch.
9. **Medal Magnet** (`450 M`): Tăng tỷ lệ Huân Chương nhận được sau mỗi lần Tái sinh và diệt Boss.
10. **Start Tier** (`800 M`): Tự động sinh trực tiếp công trình từ **cấp 2 đến cấp 6**.

---

## 6. Hệ Thống Mở Rộng Dài Hạn: Thủ Lĩnh, Gacha, Dungeon & Đấu Trường PvP (Phase 2)

Nhằm mở rộng chiều sâu giữ chân dài hạn (D7–D30+) và tạo trục kinh doanh bền vững tách biệt khỏi vòng lặp Vàng cơ bản, trò chơi phát triển thêm tầng Meta xoay quanh **Nhân Vật Thủ Lĩnh**:

### 6.1. Hệ Thống 4 Vị Tướng Thủ Lĩnh (Passive + Active Skill + Auto Skill)
- **4 Tướng có tạo hình & lối chơi riêng (mở khóa và chuyển đổi tự do trong `HeroModal`):**
  1. **Aldric (Royal Knight — Mở sẵn):** *Passive:* `+12%` (`+6%/cấp`) sát thương toàn quân. *Active — Royal Volley:* Mưa thiên thạch AOE toàn sân + `×1.5` tốc độ bắn/xuất quân cho cả 8 ô trong `6s` (`CD 18s`).
  2. **Lyra (Frost Archmage — `200 Gems`):** *Passive:* `+6%..30%` Chí mạng & `+15%` (`+6%/cấp`) sát thương đẩy thanh tiến độ pha. *Active — Blizzard Nova:* Nổ băng AOE toàn sân + làm chậm `50%` toàn bộ quái trong `5s` (`CD 16s`).
  3. **Garrick (Golden Warlord — `350 Gems`):** *Passive:* `+25%` (`+10%/cấp`) lượng Vàng kiếm được. *Active — War Greed:* Xung kích vàng AOE + **`×2.0` Gold Rush** trong `8s` (`CD 20s`).
  4. **Ignis (Dragon Sovereign — `500 Gems`):** *Passive:* `+18%` (`+8%/cấp`) sát thương toàn quân & `+20%` (`+6%/cấp`) sát thương Boss. *Active — Dragon Breath:* Phun lửa AOE `×1.6` sát thương + thiêu đốt Burn nặng trong `5s` (`CD 18s`).
- **Tự do ấn tay hoặc bật `AUTO SKILL`:** Nút **`SKILL`** ở cạnh trái cho phép người chơi chủ động tung chiêu đúng thời điểm mong muốn, đi kèm nút **`AUTO: ON/OFF`** ngay bên dưới để tự động xả chiêu mỗi khi đầy năng lượng `100%` khi chơi rảnh tay.
- **Nâng cấp cấp độ riêng (`Lv.1 → Lv.50`) & 4 Ô Trang Bị Gacha:** Dùng **Đá Cường Hóa (`Shards`)** nâng cấp từng tướng và cường hóa 4 ô trang bị (*Weapon*, *Armor*, *Banner*, *Ring* — 4 bậc hiếm *Common → Legendary*).

### 6.2. Hệ Thống Tiền Tệ Cao Cấp (Gems & Shards), Gian Hàng Gacha & Cốt Truyện
- **2 Dòng Tiền Vĩnh Viễn Mới (không mất khi Prestige Reset):**
  - **Kim Cương (`Gems`):** Nhận từ các mốc hội thoại cốt truyện (9 giai đoạn), hạ Boss lần đầu, quà tân thủ (`+150 Gems`) và Rương Quảng Cáo Miễn Phí. Dùng để mở Rương Gacha hoặc quy đổi tài nguyên.
  - **Đá Cường Hóa (`Shards`):** Nhận từ cốt truyện, hạ Boss lần đầu, gói quy đổi và **tự động phân rã trang bị trùng/cấp thấp** khi quay Gacha. Dùng để nâng cấp Thủ Lĩnh và 4 ô Trang bị.
- **Gian Hàng Hoàng Gia (`ShopModal`):**
  - *Rương Gacha:* Standard Gear Chest (`100 Gems`), Royal Gold Chest (`280 Gems` — đảm bảo bậc Rare trở lên, `12%` Legendary), Free Ad Supply Chest (quay miễn phí + `+20 Gems`).
  - *Quy đổi tài nguyên:* Royal Gold Pouch (`60 Gems` = 30 phút Vàng Idle), Hero Shard Bundle (`80 Gems` = `+25 Shards`), Mega Boost `×2` (`120 Gems` = `×2` tốc độ & vàng trong 5 phút).
- **Cốt Truyện 4 Chương Hoàn Chỉnh (`StoryModal`) & Hướng Dẫn Tân Thủ Spotlight (`TutorialOverlay`):**
  - 9 phân đoạn hội thoại dẫn dắt xuyên suốt 8 màn chiến dịch (4 Chương Thủ + Công) đến kết thúc chiến dịch mở khóa **Endless Mode (Chương 5+)**, mỗi phân đoạn thưởng ngay `Gems + Shards`.
  - Chuỗi hướng dẫn tân thủ 4 bước theo cơ chế **Spotlight khoét sáng đúng khu vực cần bấm + khung viền vàng nhấp nháy + ngón tay trỏ hoạt ảnh** (*tap-tap* và *kéo-thả* trực tiếp giữa 2 tháp cùng cấp), kèm nút `SKIP` và `REPLAY TUTORIAL` trong Cài đặt.
- **Lộ trình mở rộng tiếp theo (Dungeon & PvP Bất Đồng Bộ):**
  - *Dungeon Tài Nguyên (vé miễn phí mỗi ngày):* Hầm Vàng, Hầm Boss Tinh Anh, Hầm Cổ Vật.
  - *Nhiệm vụ Ngày / Tuần:* Thưởng Kim Cương và Đá Cường Hóa định kỳ.

### 6.3. Đấu Trường Solo Bất Đồng Bộ (Asynchronous PvP) & Bảng Xếp Hạng
- **Cơ chế vận hành gọn nhẹ (Không cần Online Realtime):** Hệ thống lưu bản chụp dữ liệu (*snapshot*) gồm chỉ số Thủ Lĩnh, bộ Trang bị, Kỹ năng và đội hình Lính của người chơi lên máy chủ nhẹ.
- **Trải nghiệm thi đấu:** Người chơi chọn đối thủ có thứ hạng tương đương trên bảng xếp hạng; máy tải dữ liệu đối thủ về và để **AI điều khiển phe địch giao tranh trực tiếp với đội hình của người chơi** (tận dụng trực tiếp cơ chế giao tranh hai đạo quân của pha Công Thành).
- **Bảng Xếp Hạng theo Mùa:** Phân hạng theo điểm Elo/Cúp và phát thưởng Kim Cương, Chìa khóa Gacha và danh hiệu định kỳ hằng tuần.

---

## 7. Giao Diện, Chơi Ngoại Tuyến & Mô Hình Kinh Doanh (Monetization)

- **Giao diện Màn Hình Ngang 3/4 (`1920×1080` Landscape — phong cách Kingdom Rush Pixel-Art):**
  - *Thanh trên cùng:* `Chương/DPS`, `Vàng`, `Kim Cương`, nút **`HERO`** (4 Tướng), **`SHOP`**, **`META`** và **`SET`**.
  - *Nửa trái (`0%..57.5%`):* Chiến trường ngang uốn lượn hình chữ S với cầu gỗ qua sông, thanh tiến độ mục tiêu ở đỉnh, Thủ Lĩnh đứng gác cổng thành bên phải chiến trường, và dải nút hành động chiến thuật ở đáy trái (`SKILL`, `AUTO: ON/OFF`, `BOSS`, `AD x2`, `NEXT MAP`).
  - *Nửa phải (`58%..99%`):* Bàn cờ **8 ô (`4×2`)** hiển thị 10 cấp Tháp **Pixel-Art 3/4 cao chéo (`32×32`) có đủ 8 frame animation tấn công**, kèm thanh `TAP! SPAWN`, thanh `AUTO MERGE`, nút **`▲ UPGRADES`** mở Drawer ngay bên phải để không che chiến trường.
- **Tiến độ ngoại tuyến (Offline Progress):** Tự động ghi nhận thời gian vắng mặt và trao thưởng Vàng tương ứng thực lực đội hình khi người chơi quay lại.
- **Mô hình Kinh doanh Hybrid (Quảng cáo tự chọn + IAP):**
  - **Rewarded Ads (không ép buộc):** Nút **`AD x2`** (nhân đôi tốc độ & vàng trong 60 giây), ×2 thưởng Offline khi quay lại, mở Rương Gacha miễn phí theo hồi chiêu và nhận thêm vé Dungeon/Đấu Trường.
  - **In-App Purchase (IAP — Phase 2):** Gói xóa quảng cáo (nhận thẳng quyền lợi `AD x2`), Gói khởi đầu Thủ Lĩnh, Battle Pass theo mùa, và các gói Kim Cương / Chìa khóa Rương Gacha.
