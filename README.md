# Merge Idle Boss (Unity 2D Portrait)

Game **Merge Idle Boss** màn hình dọc (2D URP, `1080×1920`), được tách thành dự án độc lập và kế thừa trực tiếp tầng **Core Infrastructure** từ dự án `Idle Zombie Outpost` (`../idle-zombie-outpost/Eatventure`).

## Trạng thái hiện tại
- [x] Khởi tạo thư mục gốc & cấu trúc folder chuẩn Unity 2D
- [x] Khai báo cấu hình nền (`ProjectVersion.txt`, `Packages/manifest.json`, `.gitignore`)
- [x] Lưu tài liệu kiến trúc & handoff cho AI (`AGENTS.md`, `.github/copilot-instructions.md`, `docs/`)
- [ ] Port Core scripts & Asset Store plugins từ `../idle-zombie-outpost/Eatventure` (xem `docs/CORE_MIGRATION_CHECKLIST.md`)
- [ ] Chốt chi tiết cơ chế game với Designer/Owner (xem `docs/GAME_DESIGN_TBD.md`)
- [x] Prototype chơi thử theo cấu trúc AOGremake: 1 scene `Assets/Scenes/Main.unity`, code trong `Assets/Script/{Core,MergeBoss,Editor}`, prefab UI trong `Assets/Resources/UI`, đấu trường `Assets/Resources/Gameplay/Arena` (sinh bằng menu **Merge Idle Boss > Build Prototype**, tự chạy khi mở Unity). Xem `AGENTS.md`.
- [ ] Dựng code khung gameplay chính thức (Milestone 1+)

## Thông tin kỹ thuật nhanh
- **Engine:** Unity `Unity 6.3 LTS` (6000.3.x, URP 2D Renderer)
- **Orientation:** Portrait (`9:16`, target width `1080`)
- **Core Stack:** `ZBase.Foundation` (Singletons, PubSub, Pooling, UnityScreenNavigator), `UniTask`, `ZString`, `Addressables`, `DOTween`, `Odin Inspector`, `CsvReader` / `BakingSheet`, `System.Numerics.BigInteger`

## Tài liệu chính
- [`AGENTS.md`](./AGENTS.md) — Hướng dẫn chung cho mọi AI agent khi làm việc trên repo này
- [`.github/copilot-instructions.md`](./.github/copilot-instructions.md) — Quy ước code & pattern chuẩn cho IDE/Copilot
- [`docs/ARCHITECTURE.md`](./docs/ARCHITECTURE.md) — Kiến trúc tổng thể (2D Portrait, Data/Logic/PubSub/View)
- [`docs/CORE_MIGRATION_CHECKLIST.md`](./docs/CORE_MIGRATION_CHECKLIST.md) — Danh sách file & plugin cần copy từ `../idle-zombie-outpost/Eatventure`
- [`docs/GAME_DESIGN_TBD.md`](./docs/GAME_DESIGN_TBD.md) — Tóm tắt core loop hiện có & các mục đang chờ người dùng bổ sung chi tiết
