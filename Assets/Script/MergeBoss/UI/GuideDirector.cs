using System;
using System.Collections.Generic;
using Core.UI;
using MergeBoss.Core;
using MergeBoss.Data;
using UnityEngine;
using UnityEngine.UI;

namespace MergeBoss.UI
{
    /// <summary>
    /// HUONG DAN TIEP SAU QUA TAN THU (chay xuyen suot HUD / Cua Hang / bang Tuong): moi buoc khoet sang DUNG 1 nut that tren man hinh,
    /// ngon tay chi tan noi, chan cac nut khac, chi sang buoc ke khi nguoi choi LAM THAT.
    /// Thu tu: Co vat -> Ruong bau (ruong mien phi dau tien +100 KC + 2 Rune) -> Cuong hoa Rune -> Ghep Rune -> Gan Rune -> Len cap Tuong -> Mo ky nang.
    /// Trang thai luu o PlayerData.GuideStep (0 = chua bat dau, 1..N = dang lam, 100 = xong). Overlay tu dung o canvas tren cung, khong can prefab.
    /// </summary>
    public sealed class GuideDirector : MonoBehaviour
    {
        public const int DoneStep = 100;

        private sealed class StepDef
        {
            public string Key, Text, FbKey, FbText;
            public Func<MergeGame, bool> Done;
            public Action<MergeGame> Enter;
            public Action<MergeGame> Tick;
        }

        private static GuideDirector _inst;
        private static readonly Dictionary<string, Func<RectTransform>> Reg = new Dictionary<string, Func<RectTransform>>();
        private static readonly HashSet<string> Events = new HashSet<string>();

        private MergeGame _game;
        private ArtConfig _art;
        private Font _font;
        private StepDef[] _steps;

        private RectTransform _root;
        private Image _dimTop, _dimBottom, _dimLeft, _dimRight, _frame, _hand, _boxBg;
        private Text _boxText;
        private int _enteredStep = -1;
        private float _animT;
        private bool _selDone;
        private int _startHeroLevel;
        private bool _uiBuilt;

        public static void Register(string key, Func<RectTransform> getter) { Reg[key] = getter; }
        public static void Notify(string evt) { Events.Add(evt); }

        public static void Ensure(MergeGame game, ArtConfig art, Font font)
        {
            if (_inst == null)
            {
                var go = new GameObject("[Core] GuideDirector");
                DontDestroyOnLoad(go);
                _inst = go.AddComponent<GuideDirector>();
            }
            _inst._game = game;
            if (art != null) _inst._art = art;
            if (font != null) _inst._font = font;
        }

        private static RectTransform Resolve(string key)
        {
            Func<RectTransform> g;
            if (string.IsNullOrEmpty(key) || !Reg.TryGetValue(key, out g)) return null;
            RectTransform rt = null;
            try { rt = g(); } catch (Exception) { rt = null; }
            if (rt == null || !rt.gameObject.activeInHierarchy) return null;
            // Nut cua man hinh chinh (hud.*) bi Cua Hang / popup toan man che mat -> coi nhu khong thay
            if (key.StartsWith("hud.") && UIManager.HasInstance && UIManager.Instance.IsAnyFullscreenModalOpen) return null;
            return rt;
        }

        private static bool ShopOpen { get { return UIManager.HasInstance && UIManager.Instance.IsModalOpen(ShopModal.ResourceKey); } }

        private void BuildSteps()
        {
            _steps = new[]
            {
                new StepDef { // 1
                    Key = "hud.tabRelic", Text = "Bấm tab CỔ VẬT để tăng sức mạnh vĩnh viễn cho tháp.",
                    Done = g => HudScreen.RelicTabActive,
                    Enter = g => EnsureRelicGems(g) },
                new StepDef { // 2
                    Key = "hud.relicBuy0", Text = "Bấm MUA để nâng cấp cổ vật đầu tiên. Ta đã tặng đủ Kim Cương!",
                    FbKey = "hud.tabRelic", FbText = "Bấm lại tab CỔ VẬT nhé.",
                    Done = g => g.GetTowerRelicLevel((TowerRelicId)0) >= 1,
                    Tick = g => EnsureRelicGems(g) },
                new StepDef { // 3
                    Key = "hud.chest", Text = "Đây là RƯƠNG BÁU! Chấm đỏ nghĩa là còn rương miễn phí. Chạm vào nhé.",
                    Done = g => ShopOpen },
                new StepDef { // 4
                    Key = "shop.adChest", Text = "Bấm RƯƠNG MIỄN PHÍ. Rương đầu tiên tặng 100 Kim Cương và Rune đặc biệt!",
                    FbKey = "hud.chest", FbText = "Chạm vào RƯƠNG BÁU để mở cửa hàng.",
                    Done = g => Events.Contains("adChest") || g.IsAdChestClaimedToday() },
                new StepDef { // 5
                    Key = "shop.openHero", Text = "Bạn có vật phẩm mới: 2 RUNE! Bấm TÚI TƯỚNG để xem.",
                    FbKey = "hud.heroButton", FbText = "Bấm tab TƯỚNG để xem Rune mới.",
                    Enter = g => { int a, b; g.GrantGuideRunes(out a, out b); ToastActivity.Show("Có vật phẩm mới: 2 Rune!"); },
                    Done = g => HeroModal.IsOpen },
                new StepDef { // 6
                    Key = "hero.enhUp", Text = "Ta chọn sẵn 1 Rune cho bạn. Bấm CƯỜNG HÓA +1 để tăng cấp Rune.",
                    FbKey = "hud.heroButton", FbText = "Bấm tab TƯỚNG để tiếp tục.",
                    Enter = g => _selDone = false,
                    Tick = g => { SelectGuideRune(g, g.Data.GuideRuneA); g.GuideEnsureResources(GameBalance.RuneEnhanceDiaCost(1) + 20, GameBalance.RuneEnhanceGemCost(1) + 5); },
                    Done = g => Events.Contains("enhanced") },
                new StepDef { // 7
                    Key = "hero.enhMerge", Text = "Bạn có 2 Rune GIỐNG NHAU. Bấm GHÉP để thành 1 Rune sao cao hơn!",
                    FbKey = "hud.heroButton", FbText = "Bấm tab TƯỚNG để tiếp tục.",
                    Enter = g => _selDone = false,
                    Tick = g => { SelectGuideRune(g, g.Data.GuideRuneA); g.GuideEnsureResources(GameBalance.RuneMergeDiaCost(3) + 20, GameBalance.RuneMergeGemCost(3) + 5); },
                    Done = g => Events.Contains("merged") },
                new StepDef { // 8
                    Key = "hero.cellBest", Text = "Chạm vào Rune vừa ghép để chọn nó.",
                    FbKey = "hud.heroButton", FbText = "Bấm tab TƯỚNG để tiếp tục.",
                    Enter = g => _selDone = false,
                    Tick = g =>
                    {
                        if (!_selDone && HeroModal.IsOpen && HeroModal.Current != null) { HeroModal.Current.GuideClearSelection(); _selDone = true; }
                    },
                    Done = g => Events.Contains("cellTap") },
                new StepDef { // 9
                    Key = "hero.slotEmpty", Text = "Các ô đang lắc: chạm vào 1 ô để GẮN Rune cho Tướng.",
                    FbKey = "hud.heroButton", FbText = "Bấm tab TƯỚNG để tiếp tục.",
                    Tick = g =>
                    {
                        if (HeroModal.IsOpen && HeroModal.Current != null && HeroModal.Current.GuideSelectedRuneId <= 0)
                        {
                            int best = HeroModal.Current.GuideBestRuneId();
                            if (best > 0) HeroModal.Current.GuideSelectRune(best);
                        }
                    },
                    Done = g => AnyRuneEquipped(g) },
                new StepDef { // 10
                    Key = "hero.levelUp", Text = "Bấm LÊN CẤP: mỗi cấp Tướng cho 1 điểm kỹ năng!",
                    FbKey = "hud.heroButton", FbText = "Bấm tab TƯỚNG để tiếp tục.",
                    Enter = g => _startHeroLevel = g.HeroLevelOf(g.SelectedHero),
                    Tick = g => g.GuideEnsureResources(0, GameBalance.HeroLevelUpShardCost(Math.Max(1, g.HeroLevelOf(g.SelectedHero))) + 2),
                    Done = g => g.HeroLevelOf(g.SelectedHero) > _startHeroLevel },
                new StepDef { // 11
                    Key = "hero.tabSkills", Text = "Bấm tab KỸ NĂNG để mở chiêu mới.",
                    FbKey = "hud.heroButton", FbText = "Bấm tab TƯỚNG để tiếp tục.",
                    Done = g => HeroModal.IsOpen && HeroModal.ActiveTabIndex == 0 },
                new StepDef { // 12
                    Key = "hero.skillUp0", Text = "Bấm nút + để mở KỸ NĂNG đầu tiên. Xong rồi là bạn chiến được!",
                    FbKey = "hero.tabSkills", FbText = "Bấm tab KỸ NĂNG.",
                    Done = g => AnySkillUnlocked(g) },
            };
        }

        private static void EnsureRelicGems(MergeGame g)
        {
            TowerRelicDef def = GameBalance.GetTowerRelic((TowerRelicId)0);
            int cost = GameBalance.TowerRelicCost((TowerRelicId)0, 0) + 5;
            if (def.UsePurpleGem) g.GuideEnsureResources(0, cost); else g.GuideEnsureResources(cost, 0);
        }

        private void SelectGuideRune(MergeGame g, int runeId)
        {
            if (_selDone || runeId <= 0 || !HeroModal.IsOpen || HeroModal.Current == null) return;
            if (g.GetRuneById(runeId) == null) { _selDone = true; return; }
            HeroModal.Current.GuideSelectRune(runeId);
            _selDone = true;
        }

        private static bool AnyRuneEquipped(MergeGame g)
        {
            for (int i = 0; i < GameBalance.HeroRuneSlotCount; i++)
                if (g.GetHeroRuneSlot(g.SelectedHero, i) > 0) return true;
            return false;
        }

        private static bool AnySkillUnlocked(MergeGame g)
        {
            for (int i = 0; i < GameBalance.HeroSkillsPerHero; i++)
                if (g.GetHeroSkillLevel(g.SelectedHero, i) > 0) return true;
            return false;
        }

        // ---------------- UI ----------------
        private Image MakeImg(string name, Transform parent, Color c, bool raycast)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = c;
            img.raycastTarget = raycast;
            return img;
        }

        private static void Anchors(RectTransform rt, float x0, float y0, float x1, float y1)
        {
            rt.anchorMin = new Vector2(x0, y0);
            rt.anchorMax = new Vector2(x1, y1);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private void BuildUi()
        {
            _uiBuilt = true;
            var canvasGo = new GameObject("GuideCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30000;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;
            _root = (RectTransform)canvasGo.transform;

            Color dim = new Color(0.02f, 0.04f, 0.08f, 0.74f);
            _dimTop = MakeImg("DimTop", _root, dim, true);
            _dimBottom = MakeImg("DimBottom", _root, dim, true);
            _dimLeft = MakeImg("DimLeft", _root, dim, true);
            _dimRight = MakeImg("DimRight", _root, dim, true);

            _frame = MakeImg("Frame", _root, new Color(1f, 0.88f, 0.22f, 1f), false);
            if (_art != null && _art.HighlightFrameSprite != null) { _frame.sprite = _art.HighlightFrameSprite; _frame.type = Image.Type.Sliced; }

            _boxBg = MakeImg("Box", _root, new Color(0.10f, 0.11f, 0.14f, 0.96f), false);
            var tgo = new GameObject("Text", typeof(RectTransform), typeof(Text));
            tgo.transform.SetParent(_boxBg.transform, false);
            _boxText = tgo.GetComponent<Text>();
            _boxText.font = _font;
            _boxText.fontSize = 34;
            _boxText.fontStyle = FontStyle.Bold;
            _boxText.alignment = TextAnchor.MiddleCenter;
            _boxText.color = Color.white;
            _boxText.raycastTarget = false;
            _boxText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _boxText.verticalOverflow = VerticalWrapMode.Truncate;
            _boxText.resizeTextForBestFit = true;
            _boxText.resizeTextMinSize = 22;
            _boxText.resizeTextMaxSize = 34;
            Anchors((RectTransform)tgo.transform, 0.03f, 0.06f, 0.97f, 0.94f);

            _hand = MakeImg("Hand", _root, Color.white, false);
            if (_art != null) _hand.sprite = _art.HandSprite;
            RectTransform hr = _hand.rectTransform;
            hr.pivot = new Vector2(0.5f, 0.5f);
            hr.sizeDelta = new Vector2(112f, 126f);
            SetVisible(false);
        }

        private void SetVisible(bool on)
        {
            if (!_uiBuilt) return;
            _dimTop.gameObject.SetActive(on);
            _dimBottom.gameObject.SetActive(on);
            _dimLeft.gameObject.SetActive(on);
            _dimRight.gameObject.SetActive(on);
            _frame.gameObject.SetActive(on);
            _hand.gameObject.SetActive(on);
            _boxBg.gameObject.SetActive(on);
        }

        private static bool ScreenRect(RectTransform t, out Vector4 r)
        {
            r = Vector4.zero;
            if (t == null || Screen.width < 2 || Screen.height < 2) return false;
            var c = new Vector3[4];
            t.GetWorldCorners(c);
            Canvas cv = t.GetComponentInParent<Canvas>();
            Camera cam = (cv != null && cv.renderMode != RenderMode.ScreenSpaceOverlay) ? cv.worldCamera : null;
            float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            for (int i = 0; i < 4; i++)
            {
                Vector2 sp = RectTransformUtility.WorldToScreenPoint(cam, c[i]);
                minX = Mathf.Min(minX, sp.x); maxX = Mathf.Max(maxX, sp.x);
                minY = Mathf.Min(minY, sp.y); maxY = Mathf.Max(maxY, sp.y);
            }
            if (maxX - minX < 4f || maxY - minY < 4f) return false;
            r = new Vector4(minX / Screen.width, minY / Screen.height, maxX / Screen.width, maxY / Screen.height);
            return true;
        }

        private void Update()
        {
            if (_game == null) return;
            if (_steps == null) BuildSteps();
            int step = _game.GuideStep;
            if (step <= 0 || step >= DoneStep || step > _steps.Length)
            {
                if (_uiBuilt) SetVisible(false);
                return;
            }
            if (!_uiBuilt) BuildUi();

            bool paused = _game.IsTutorialActive || HudScreen.StoryBusy || AldricGuideOverlay.AnyActive || (ShopModal.RevealBusy && ShopOpen)
                          || (UIManager.HasInstance && UIManager.Instance.IsModalOpen(QuestModal.ResourceKey));
            if (paused) { SetVisible(false); return; }

            StepDef def = _steps[step - 1];
            if (step != _enteredStep)
            {
                _enteredStep = step;
                Events.Clear();
                _selDone = false;
                if (def.Enter != null) def.Enter(_game);
            }
            if (def.Tick != null) def.Tick(_game);

            if (def.Done != null && def.Done(_game))
            {
                int next = step + 1;
                if (next > _steps.Length)
                {
                    _game.SetGuideStep(DoneStep);
                    ToastActivity.Show("Xong hướng dẫn! Chúc bạn chiến thắng cả 20 màn!");
                }
                else _game.SetGuideStep(next);
                SetVisible(false);
                return;
            }

            RectTransform target = Resolve(def.Key);
            string text = def.Text;
            if (target == null && !string.IsNullOrEmpty(def.FbKey))
            {
                target = Resolve(def.FbKey);
                if (target != null && !string.IsNullOrEmpty(def.FbText)) text = def.FbText;
            }
            if (target == null && ShopOpen)
            {
                // Dang o Cua Hang ma buoc can nut o man hinh chinh: chi nut TUI TUONG (neu can Tuong) hoac nut DONG
                bool wantHero = def.FbKey == "hud.heroButton";
                target = Resolve(wantHero ? "shop.openHero" : "shop.close");
                text = wantHero ? "Bấm TÚI TƯỚNG để sang bảng Tướng." : "Đóng Cửa hàng để quay lại màn hình chính.";
            }
            Vector4 r;
            if (target == null || !ScreenRect(target, out r)) { SetVisible(false); return; }

            _animT += Time.unscaledDeltaTime;
            SetVisible(true);
            const float padX = 0.006f, padY = 0.004f;
            float x0 = Mathf.Clamp01(r.x - padX), y0 = Mathf.Clamp01(r.y - padY), x1 = Mathf.Clamp01(r.z + padX), y1 = Mathf.Clamp01(r.w + padY);
            Anchors(_dimTop.rectTransform, 0f, y1, 1f, 1f);
            Anchors(_dimBottom.rectTransform, 0f, 0f, 1f, y0);
            Anchors(_dimLeft.rectTransform, 0f, y0, x0, y1);
            Anchors(_dimRight.rectTransform, x1, y0, 1f, y1);
            Anchors(_frame.rectTransform, x0, y0, x1, y1);
            float pulse = 0.65f + 0.35f * Mathf.Sin(_animT * 7f);
            _frame.color = new Color(1f, 0.88f, 0.22f, pulse);

            // Hop chu SAT muc tieu: muc tieu o nua tren -> hop o duoi, nua duoi -> hop o tren
            float cx = (x0 + x1) * 0.5f, cy = (y0 + y1) * 0.5f;
            const float bw = 0.90f, bh = 0.115f;
            float bx0 = Mathf.Clamp(cx - bw * 0.5f, 0.02f, 0.98f - bw);
            float by0 = cy >= 0.5f ? (y0 - 0.095f - bh) : (y1 + 0.075f);
            by0 = Mathf.Clamp(by0, 0.015f, 0.985f - bh);
            Anchors(_boxBg.rectTransform, bx0, by0, bx0 + bw, by0 + bh);
            _boxText.text = "HD " + step + "/" + _steps.Length + "  •  " + text;

            // Ngon tay: dau ngon tro o goc tren-trai anh tay
            RectTransform hr = _hand.rectTransform;
            hr.anchorMin = hr.anchorMax = new Vector2(cx, cy);
            float tap = Mathf.Abs(Mathf.Sin(_animT * 5.2f));
            hr.anchoredPosition = new Vector2(hr.rect.width * 0.38f, -hr.rect.height * 0.5f - tap * 16f);
            float sc = 0.94f + 0.10f * tap;
            hr.localScale = new Vector3(sc, sc, 1f);
        }
    }
}
