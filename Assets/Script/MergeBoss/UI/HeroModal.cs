using System.Collections.Generic;
using System.Globalization;
using Core.PubSub;
using Core.UI;
using MergeBoss.Core;
using MergeBoss.Data;
using UnityEngine;
using UnityEngine.UI;
using ZBase.Foundation.PubSub;

namespace MergeBoss.UI
{
    /// <summary>
    /// Popup Anh Hung 4 Tab Pixel-Art (Resources/UI/HeroModal):
    ///   - Cot doc ben trai: 4 Anh Hung (Avatar Pixel + Cap do + Trang thai)
    ///   - Khung trai: The Anh Hung + 6 O An Thach (2 khoa + 4 gan ngoc) HOAC Bang Cuong Hoa An Thach (+1..+15)
    ///   - 4 Tab Pixel-Art o day: (0) KY NANG | (1) AN THACH | (2) TRANG PHUC | (3) CHI SO.
    /// </summary>
    public sealed class HeroModal : BaseModal
    {
        public const string ResourceKey = "UI/HeroModal";

        [SerializeField] private ArtConfig art;

        // Top bar
        [SerializeField] private Text statusText;
        [SerializeField] private Text diaText;
        [SerializeField] private Text gemText;
        [SerializeField] private Button closeButton;

        // Left vertical 4-Hero roster
        [SerializeField] private Button[] heroRosterButtons;
        [SerializeField] private Image[] heroRosterBgs;
        [SerializeField] private Image[] heroRosterIcons;
        [SerializeField] private Text[] heroRosterLvTexts;

        // Left Stage Mode A: Hero Card + 4 Active Rune Slots (2 top slots are locked padlocks)
        [SerializeField] private GameObject heroCardStage;
        [SerializeField] private Image portraitImage;
        [SerializeField] private Text heroNameText;
        [SerializeField] private Text heroRoleText;
        [SerializeField] private Button primaryActionButton;
        [SerializeField] private Text primaryActionLabel;
        [SerializeField] private Button levelUpButton;
        [SerializeField] private Text levelUpLabel;
        [SerializeField] private Button[] equippedRuneSlotButtons; // 4 active rune slots
        [SerializeField] private Image[] equippedRuneSlotBgs;
        [SerializeField] private Image[] equippedRuneSlotIcons;
        [SerializeField] private Text[] equippedRuneSlotLvs;
        [SerializeField] private Image[] equippedRuneSlotFrames; // vien mau theo so SAO cua rune (xam/xanh la/xanh/tim/vang)

        static readonly Color[] StarFrameColors =
        {
            new Color(0.62f, 0.62f, 0.66f, 1f),   // 1 sao
            new Color(0.40f, 0.86f, 0.46f, 1f),   // 2 sao
            new Color(0.40f, 0.85f, 0.50f, 1f),   // 3 sao
            new Color(0.78f, 0.46f, 1f, 1f),      // 4 sao
            new Color(1f, 0.82f, 0.24f, 1f),      // 5 sao tro len
        };

        // Left Stage Mode B: Rune Enhance Panel (when on Tab 1 Runes & a Rune is selected)
        [SerializeField] private GameObject runeEnhanceStage;
        [SerializeField] private Text enhTitleText;
        [SerializeField] private Button enhBackHeroButton;
        [SerializeField] private Image enhIconBg;
        [SerializeField] private Image enhIconImg;
        [SerializeField] private Text enhLvBadgeText;
        [SerializeField] private Text enhCurrentText;
        [SerializeField] private Text enhNextText;
        [SerializeField] private Text enhRateText;
        [SerializeField] private Text enhSetBonusText;
        [SerializeField] private Text enhCostText;
        [SerializeField] private Button enhUpgradeButton;
        [SerializeField] private Text enhUpgradeLabel;
        [SerializeField] private Button enhEquipButton;
        [SerializeField] private Text enhEquipLabel;
        [SerializeField] private Button enhMergeButton;
        [SerializeField] private Text enhMergeLabel;

        // 4 Bottom Pixel-Art Tabs
        [SerializeField] private Button[] subTabButtons;
        [SerializeField] private Image[] subTabBgs;
        [SerializeField] private GameObject[] rightTabPanels; // 0=Skills, 1=RunesBag, 2=Skins, 3=Stats

        // Right Tab 0: 3 Skills (3 pts max each = 9 pts total at Hero Lv.9)
        [SerializeField] private Text skillPointsHeaderText;
        [SerializeField] private Button resetSkillsButton;
        [SerializeField] private Text[] skillTitleTexts;
        [SerializeField] private Text[] skillTagTexts;
        [SerializeField] private Text[] skillDescTexts;
        [SerializeField] private Button[] skillUpButtons;
        [SerializeField] private Text[] skillUpLabels;
        [SerializeField] private Button openShopButton;

        // Right Tab 1: Rune Bag (24 reusable pixel rune cells)
        [SerializeField] private Text runeBagHeaderText;
        [SerializeField] private Text runeSelectedDescText;
        [SerializeField] private Button[] runeBagCellButtons;
        [SerializeField] private Image[] runeBagCellBgs;
        [SerializeField] private Image[] runeBagCellIcons;
        [SerializeField] private Text[] runeBagCellLvs;
        [SerializeField] private Text[] runeBagCellTags;

        // Right Tab 2: 3 Skins
        [SerializeField] private Image[] skinPreviewImages;
        [SerializeField] private Text[] skinNameTexts;
        [SerializeField] private Text[] skinBonusTexts;
        [SerializeField] private Button[] skinActionButtons;
        [SerializeField] private Text[] skinActionLabels;

        // Right Tab 3: 10 Full Stats
        [SerializeField] private Text[] statValueTexts; // 10 stat rows (HP, ATK, DEF, RES, SPD, RNG, CRIT, CDMG, REGEN, CDR)
        [SerializeField] private Text statsSetSummaryText;

        [Header("Huong dan lan dau mo HERO (v69)")]
        [SerializeField] private AldricGuideOverlay guideOverlay;

        private static bool _seenHeroGuide
        {
            get { return GuideMemory.Seen("hero"); }
            set { if (value) GuideMemory.Mark("hero"); else GuideMemory.Unmark("hero"); }
        }
        public static void ResetGuideSeen() { _seenHeroGuide = false; }

        private MergeGame _game;
        private HeroId _viewingHero = HeroId.Aldric;
        private int _activeTab = 1; // Mac dinh mo sang Tab An Thach de thay ngay he thong Rune ruc ro!
        private int _selectedRuneId;
        private readonly List<int> _bagRuneIds = new List<int>();
        private float _previewAnimT;
        private int _previewFrameKey = -1;

        static readonly Color TabActive = new Color(0.16f, 0.77f, 0.33f, 1f);
        static readonly Color TabIdle = new Color(0.24f, 0.26f, 0.30f, 1f);
        // Tab con (the kem): chua chon = kem trang, dang chon = vang am #F5B93A (chu nau dam)
        static readonly Color SubTabActive = new Color(0.961f, 0.725f, 0.227f, 1f);
        static readonly Color SubTabIdle = Color.white;
        static readonly Color RosterActive = new Color(0.961f, 0.725f, 0.227f, 1f);
        static readonly Color RosterUnlocked = Color.white;
        static readonly Color RosterLocked = new Color(0.72f, 0.70f, 0.64f, 1f);
        static readonly Color EmptySlotTint = new Color(0.93f, 0.90f, 0.82f, 1f);
        static readonly Color BrownInk = new Color(0.290f, 0.204f, 0.094f, 1f);   // #4A3418
        static readonly Color BrownSub = new Color(0.541f, 0.455f, 0.259f, 1f);   // #8A7442
        static readonly Color AccentInk = new Color(0.710f, 0.396f, 0.114f, 1f);  // #B5651D

        /// <summary>Mau nen pastel cho the kem: tron trang voi mau rune (khong nhan the kem voi mau toi, de chu nau van doc duoc).</summary>
        static Color PastelOf(Color c, float amount)
        {
            return Color.Lerp(Color.white, c, amount);
        }

        static readonly Color[] RuneTypeColors =
        {
            new Color(0.13f, 0.77f, 0.37f, 1f), // HP Green
            new Color(0.94f, 0.27f, 0.27f, 1f), // ATK Red
            new Color(0.96f, 0.62f, 0.04f, 1f), // DEF Gold
            new Color(0.55f, 0.72f, 0.20f, 1f), // SPD Lime (khong dung xanh ngoc)
            new Color(0.98f, 0.45f, 0.09f, 1f), // CRIT Orange
            new Color(0.66f, 0.33f, 0.97f, 1f), // CDR Purple
        };

        /// <summary>Bang Tướng nằm trong dock: không tối nền, không chặn taskbar, game vẫn chạy.</summary>
        public override bool IsDockPanel => true;

        /// <summary>Bang Tuong dang mo (GuideDirector doc de chi tay dung cho).</summary>
        public static HeroModal Current;
        public static int ActiveTabIndex { get { return Current != null ? Current._activeTab : -1; } }
        public static bool IsOpen => UIManager.HasInstance && UIManager.Instance.IsModalOpen(ResourceKey);

        /// <summary>Đóng bảng Tướng nếu đang mở (dùng khi bấm tab khác hoặc bấm lại tab Tướng).</summary>
        public static void CloseIfOpen()
        {
            if (!IsOpen) return;
            WorldMessenger.Publisher.Scope<UIScope>().Publish(
                new HideModalMessage(false),
                logger: WorldMessenger.QuietLogger);
        }

        public static void Show(MergeGame game)
        {
            WorldMessenger.Publisher.Scope<UIScope>().Publish(
                new ShowModalMessage(ResourceKey, game),
                logger: WorldMessenger.QuietLogger);
        }

        public override void OnInitialize(object data)
        {
            _fx.Clear();
            _game = data as MergeGame;
            if (_game == null)
            {
                Debug.LogError("[HeroModal] Thieu MergeGame");
                return;
            }

            Current = this;
            RegisterGuideTargets();
            _viewingHero = _game.SelectedHero;
            _activeTab = 1;
            _selectedRuneId = _game.GetHeroRuneSlot(_viewingHero, 0);
            if (_selectedRuneId <= 0 && _game.Data.RuneBag != null && _game.Data.RuneBag.Count > 0)
                _selectedRuneId = _game.Data.RuneBag[0].id;

            if (heroRosterButtons != null)
            {
                for (int i = 0; i < heroRosterButtons.Length; i++)
                {
                    int idx = i;
                    heroRosterButtons[i].SetClickListener(() => OnSelectRosterHero((HeroId)idx));
                }
            }

            if (subTabButtons != null)
            {
                for (int i = 0; i < subTabButtons.Length; i++)
                {
                    int idx = i;
                    subTabButtons[i].SetClickListener(() => SwitchSubTab(idx));
                }
            }

            if (primaryActionButton != null) primaryActionButton.SetClickListener(OnPrimaryActionClicked);
            if (levelUpButton != null) levelUpButton.SetClickListener(OnLevelUpClicked);
            if (openShopButton != null) openShopButton.SetClickListener(OnOpenShopClicked);
            if (closeButton != null) closeButton.SetClickListener(() => CloseSelf());

            if (equippedRuneSlotButtons != null)
            {
                for (int i = 0; i < equippedRuneSlotButtons.Length; i++)
                {
                    int slotIdx = i;
                    equippedRuneSlotButtons[i].SetClickListener(() => OnEquippedSlotClicked(slotIdx));
                }
            }

            if (enhBackHeroButton != null) enhBackHeroButton.SetClickListener(() => { _selectedRuneId = 0; Refresh(); });
            if (enhUpgradeButton != null) enhUpgradeButton.SetClickListener(OnEnhanceRuneClicked);
            if (enhEquipButton != null) enhEquipButton.SetClickListener(OnToggleEquipRuneClicked);
            if (enhMergeButton != null) enhMergeButton.SetClickListener(OnMergeRuneClicked);

            if (resetSkillsButton != null) resetSkillsButton.SetClickListener(OnResetSkillsClicked);
            if (skillUpButtons != null)
            {
                for (int i = 0; i < skillUpButtons.Length; i++)
                {
                    int sIdx = i;
                    skillUpButtons[i].SetClickListener(() => OnUpgradeSkillClicked(sIdx));
                }
            }

            if (runeBagCellButtons != null)
            {
                for (int i = 0; i < runeBagCellButtons.Length; i++)
                {
                    int cellIdx = i;
                    runeBagCellButtons[i].SetClickListener(() => OnBagCellClicked(cellIdx));
                }
            }

            if (skinActionButtons != null)
            {
                for (int i = 0; i < skinActionButtons.Length; i++)
                {
                    int skinIdx = i;
                    skinActionButtons[i].SetClickListener(() => OnSkinClicked(skinIdx));
                }
            }

            SetStatus("", Color.white);
            SwitchSubTab(0);
            if (guideOverlay != null)
            {
                if (!_seenHeroGuide)
                {
                    _seenHeroGuide = true;
                    guideOverlay.Show(StoryScript.GetHeroPopupGuideDialogue());
                }
                else
                {
                    guideOverlay.gameObject.SetActive(false);
                }
            }
        }

        private float _wiggleTime;
        private readonly RuneFx _fx = new RuneFx();
        private void EnsureFx()
        {
            if (runeEnhanceStage != null && enhIconBg != null) _fx.Bind((RectTransform)transform, enhIconBg.rectTransform, enhLvBadgeText != null ? enhLvBadgeText.font : null);
        }

        private void Update()
        {
            if (!IsShowing || art == null) return;
            float dt = Time.unscaledDeltaTime;
            EnsureFx(); _fx.Tick(dt);

            // 1. Hero standing preview animation (ALWAYS visible on Left Stage!)
            if (portraitImage != null && (heroCardStage == null || heroCardStage.activeSelf))
            {
                _previewAnimT += dt * 11f;
                int step = Mathf.FloorToInt(_previewAnimT) % 32;
                int clip = step < 16 ? 0 : (step < 24 ? 2 : 3);
                int sub = step % 8;
                int key = ((int)_viewingHero) * 32 + clip * 8 + sub;
                if (key != _previewFrameKey)
                {
                    _previewFrameKey = key;
                    Sprite sp = art.HeroClipFrame((int)_viewingHero, clip, sub);
                    if (sp != null) portraitImage.sprite = sp;
                }
            }

            // 2. Wiggle FX when a Rune is selected on RUNES tab:
            //    - Empty Hero Rune Slots wiggle & glow mint-green -> tap to equip directly!
            //    - Same-type & same-star Runes in Bag wiggle & glow gold -> merge partners!
            _wiggleTime += dt;
            RuneItem sel = (_activeTab == 1 && _game != null && _selectedRuneId > 0) ? _game.GetRuneById(_selectedRuneId) : null;
            bool canSocketHere = sel != null && _game.IsHeroUnlocked(_viewingHero) && _game.FindRuneOwnerHeroIndex(sel.id) != (int)_viewingHero;
            bool heroRunesFull = _game != null && HeroRunesFull();   // du 4 ngoc: ca 4 o lac len, cham o nao thi THE ngoc vao o do

            if (equippedRuneSlotButtons != null)
            {
                for (int s = 0; s < equippedRuneSlotButtons.Length && s < GameBalance.HeroRuneSlotCount; s++)
                {
                    if (equippedRuneSlotButtons[s] == null) continue;
                    Transform tf = equippedRuneSlotButtons[s].transform;
                    bool isEmpty = _game != null && _game.GetHeroRuneSlot(_viewingHero, s) <= 0;
                    if (canSocketHere && (isEmpty || heroRunesFull))
                    {
                        float angle = Mathf.Sin(_wiggleTime * 11.5f + s * 1.1f) * 7.5f;
                        float sc = 1.05f + 0.04f * Mathf.Sin(_wiggleTime * 8.0f + s);
                        tf.localRotation = Quaternion.Euler(0f, 0f, angle);
                        tf.localScale = new Vector3(sc, sc, 1f);
                        if (equippedRuneSlotBgs != null && s < equippedRuneSlotBgs.Length && equippedRuneSlotBgs[s] != null)
                        {
                            float glow = 0.5f + 0.5f * Mathf.Sin(_wiggleTime * 6.5f + s);
                            equippedRuneSlotBgs[s].color = Color.Lerp(new Color(0.82f, 0.96f, 0.80f, 1f), new Color(0.55f, 1f, 0.60f, 1f), glow);
                        }
                    }
                    else
                    {
                        tf.localRotation = Quaternion.identity;
                        tf.localScale = Vector3.one;
                    }
                }
            }

            if (runeBagCellButtons != null)
            {
                bool checkMerge = sel != null && sel.stars < GameBalance.RuneMaxStars;
                for (int i = 0; i < runeBagCellButtons.Length; i++)
                {
                    if (runeBagCellButtons[i] == null || !runeBagCellButtons[i].gameObject.activeSelf) continue;
                    Transform cellTf = runeBagCellButtons[i].transform;
                    Transform icoTf = (runeBagCellIcons != null && i < runeBagCellIcons.Length && runeBagCellIcons[i] != null)
                        ? runeBagCellIcons[i].transform : cellTf;

                    // O dang duoc an chon KHONG BAO GIO lac!
                    bool isSelectedCell = sel != null && i < _bagRuneIds.Count && _bagRuneIds[i] == sel.id;
                    bool isMergeMatch = false;
                    if (!isSelectedCell && checkMerge && i < _bagRuneIds.Count)
                    {
                        RuneItem cand = _game.GetRuneById(_bagRuneIds[i]);
                        if (cand != null && cand.id != sel.id && cand.type == sel.type && cand.stars == sel.stars)
                            isMergeMatch = true;
                    }

                    // Giu khung cell trong GridLayout luon thang hang, chi lac icon cua vien co the Merge (khong lac vien dang chon!)
                    cellTf.localRotation = Quaternion.identity;
                    cellTf.localScale = Vector3.one;
                    if (isMergeMatch)
                    {
                        float angle = Mathf.Sin(_wiggleTime * 12.0f + i * 0.9f) * 8.5f;
                        float sc = 1.05f + 0.04f * Mathf.Sin(_wiggleTime * 8.5f + i);
                        icoTf.localRotation = Quaternion.Euler(0f, 0f, angle);
                        icoTf.localScale = new Vector3(sc, sc, 1f);
                        if (runeBagCellBgs != null && i < runeBagCellBgs.Length && runeBagCellBgs[i] != null)
                        {
                            Color rc = RuneTypeColors[Mathf.Clamp(sel.type, 0, RuneTypeColors.Length - 1)];
                            float glow = 0.5f + 0.5f * Mathf.Sin(_wiggleTime * 7.0f + i);
                            runeBagCellBgs[i].color = Color.Lerp(PastelOf(rc, 0.45f), new Color(1f, 0.88f, 0.32f, 1f), glow * 0.65f);
                        }
                    }
                    else
                    {
                        icoTf.localRotation = Quaternion.identity;
                        icoTf.localScale = Vector3.one;
                    }
                }
            }
        }

        private void SetStatus(string msg, Color color)
        {
            if (statusText != null)
            {
                statusText.text = msg;
                statusText.color = new Color(color.r * 0.55f, color.g * 0.55f, color.b * 0.55f, 1f);   // thong bao nam tren nen kem: lam dam mau de doc duoc
            }
        }

        private void OnSelectRosterHero(HeroId id)
        {
            _viewingHero = id;
            _previewFrameKey = -1;
            if (_activeTab != 1) _selectedRuneId = 0;
            Refresh();
        }

        private void SwitchSubTab(int tab)
        {
            _activeTab = Mathf.Clamp(tab, 0, 3);
            if (_activeTab == 1 && _selectedRuneId <= 0 && _game != null && _game.Data.RuneBag != null && _game.Data.RuneBag.Count > 0)
            {
                int eq = _game.GetHeroRuneSlot(_viewingHero, 0);
                _selectedRuneId = eq > 0 ? eq : _game.Data.RuneBag[0].id;
            }
            if (rightTabPanels != null)
            {
                for (int i = 0; i < rightTabPanels.Length; i++)
                    if (rightTabPanels[i] != null) rightTabPanels[i].SetActive(i == _activeTab);
            }
            if (subTabBgs != null)
            {
                for (int i = 0; i < subTabBgs.Length; i++)
                    if (subTabBgs[i] != null) subTabBgs[i].color = i == _activeTab ? SubTabActive : SubTabIdle;
            }
            Refresh();
        }

        // ---------------- Ho tro GuideDirector (chi tay tung buoc) ----------------
        private static RectTransform RectOfBtn(Button b) { return b != null ? b.transform as RectTransform : null; }

        private void RegisterGuideTargets()
        {
            GuideDirector.Register("hero.enhUp", () => RectOfBtn(enhUpgradeButton));
            GuideDirector.Register("hero.enhMerge", () => RectOfBtn(enhMergeButton));
            GuideDirector.Register("hero.levelUp", () => RectOfBtn(levelUpButton));
            GuideDirector.Register("hero.close", () => RectOfBtn(closeButton));
            GuideDirector.Register("hero.tabSkills", () => subTabButtons != null && subTabButtons.Length > 0 ? RectOfBtn(subTabButtons[0]) : null);
            GuideDirector.Register("hero.tabRunes", () => subTabButtons != null && subTabButtons.Length > 1 ? RectOfBtn(subTabButtons[1]) : null);
            GuideDirector.Register("hero.skillUp0", () => skillUpButtons != null && skillUpButtons.Length > 0 ? RectOfBtn(skillUpButtons[0]) : null);
            GuideDirector.Register("hero.cellBest", () => GuideCellRect(GuideBestRuneId()));
            GuideDirector.Register("hero.cellA", () => GuideCellRect(_game != null ? _game.Data.GuideRuneA : 0));
            GuideDirector.Register("hero.slotEmpty", GuideFirstEmptySlotRect);
        }

        public int GuideSelectedRuneId { get { return _selectedRuneId; } }

        public void GuideSelectRune(int runeId)
        {
            _selectedRuneId = runeId;
            SwitchSubTab(1);
        }

        public void GuideRefresh() { Refresh(); }

        public void GuideClearSelection()
        {
            _selectedRuneId = 0;
            if (_activeTab != 1) SwitchSubTab(1); else Refresh();
        }

        /// <summary>Rune sao cao nhat chua gan cho ai (rune vua ghep).</summary>
        public int GuideBestRuneId()
        {
            if (_game == null || _game.Data.RuneBag == null) return 0;
            int best = 0, bestStars = -1;
            for (int i = 0; i < _game.Data.RuneBag.Count; i++)
            {
                RuneItem r = _game.Data.RuneBag[i];
                if (r == null || _game.FindRuneOwnerHeroIndex(r.id) >= 0) continue;
                if (r.stars > bestStars) { bestStars = r.stars; best = r.id; }
            }
            return best;
        }

        private RectTransform GuideCellRect(int runeId)
        {
            if (runeId <= 0 || runeBagCellButtons == null) return null;
            int idx = _bagRuneIds.IndexOf(runeId);
            if (idx < 0 || idx >= runeBagCellButtons.Length) return null;
            return RectOfBtn(runeBagCellButtons[idx]);
        }

        private RectTransform GuideFirstEmptySlotRect()
        {
            if (_game == null || equippedRuneSlotButtons == null) return null;
            for (int i = 0; i < equippedRuneSlotButtons.Length && i < GameBalance.HeroRuneSlotCount; i++)
                if (_game.GetHeroRuneSlot(_viewingHero, i) <= 0) return RectOfBtn(equippedRuneSlotButtons[i]);
            return null;
        }

        private bool HeroRunesFull()
        {
            for (int i = 0; i < GameBalance.HeroRuneSlotCount; i++)
                if (_game.GetHeroRuneSlot(_viewingHero, i) <= 0) return false;
            return true;
        }

        private void OnEquippedSlotClicked(int slotIdx)
        {
            if (_game == null) return;
            int rid = _game.GetHeroRuneSlot(_viewingHero, slotIdx);
            // Dang chon 1 ngoc o ngoai (chua gan cho tuong nay) + cham vao o DA CO ngoc -> THE ngoc vao o do (ngoc cu ve tui)
            if (rid > 0 && _activeTab == 1 && _selectedRuneId > 0 && _selectedRuneId != rid)
            {
                RuneItem pick = _game.GetRuneById(_selectedRuneId);
                if (pick != null && _game.FindRuneOwnerHeroIndex(pick.id) != (int)_viewingHero && _game.TryEquipRuneToSlot(_viewingHero, pick.id, slotIdx))
                {
                    SetStatus("Đã thế " + GameBalance.GetRuneDef((RuneType)pick.type).Name + " vào ô " + (slotIdx + 1) + "!", new Color(0.45f, 0.98f, 0.56f, 1f));
                    Refresh();
                    return;
                }
            }
            if (rid > 0)
            {
                if (_activeTab == 1 && _selectedRuneId == rid)
                {
                    OnToggleEquipRuneClicked();   // cham lai rune dang chon tren o = THAO ra
                    return;
                }
                _selectedRuneId = rid;
                SetStatus("Chạm lần nữa vào ô này để THÁO rune.", new Color(1f, 0.88f, 0.42f, 1f));
                SwitchSubTab(1);
                return;
            }
            // Empty slot clicked while a bag Rune is selected -> socket directly into this shaking slot!
            if (_activeTab == 1 && _selectedRuneId > 0)
            {
                RuneItem sel = _game.GetRuneById(_selectedRuneId);
                if (sel != null && _game.TryEquipRuneToSlot(_viewingHero, sel.id, slotIdx))
                {
                    SetStatus("Đã trang bị " + GameBalance.GetRuneDef((RuneType)sel.type).Name + "!", new Color(0.45f, 0.98f, 0.56f, 1f));
                    Refresh();
                    return;
                }
            }
            SwitchSubTab(1);
        }

        private void OnBagCellClicked(int cellIdx)
        {
            if (cellIdx < 0 || cellIdx >= _bagRuneIds.Count) return;
            // Cham LAN 2 vao rune dang chon = GAN / THAO nhanh (khong can tim nut o bang ben trai)
            if (_game != null && _selectedRuneId == _bagRuneIds[cellIdx] && _selectedRuneId > 0)
            {
                if (_game.FindRuneOwnerHeroIndex(_selectedRuneId) != (int)_viewingHero && HeroRunesFull())
                {
                    SetStatus("Đủ 4 ngọc rồi! Chạm vào 1 ô đang lắc để THẾ ngọc vào ô đó.", new Color(1f, 0.88f, 0.42f, 1f));
                    return;
                }
                OnToggleEquipRuneClicked();
                return;
            }
            _selectedRuneId = _bagRuneIds[cellIdx];
            GuideDirector.Notify("cellTap");
            if (_game != null)
            {
                RuneItem pr = _game.GetRuneById(_selectedRuneId);
                if (pr != null)
                {
                    bool eqHere = _game.FindRuneOwnerHeroIndex(pr.id) == (int)_viewingHero;
                    SetStatus(eqHere ? "Chạm lần nữa để THÁO rune này."
                        : (HeroRunesFull() ? "Đủ 4 ngọc: chạm vào 1 ô đang lắc để THẾ ngọc này vào."
                                           : "Chạm vào 1 ô đang lắc để GẮN ngọc này cho " + GameBalance.GetHero(_viewingHero).Name + "."), new Color(1f, 0.88f, 0.42f, 1f));
                }
            }
            if (runeBagCellIcons != null && cellIdx < runeBagCellIcons.Length && runeBagCellIcons[cellIdx] != null)
            {
                runeBagCellIcons[cellIdx].transform.localRotation = Quaternion.identity;
                runeBagCellIcons[cellIdx].transform.localScale = Vector3.one;
            }
            Refresh();
        }

        private void OnEnhanceRuneClicked()
        {
            if (_game == null || _selectedRuneId <= 0) return;
            RuneItem r = _game.GetRuneById(_selectedRuneId);
            if (r == null) return;
            bool ok;
            int rate;
            if (!_game.TryEnhanceRune(_selectedRuneId, out ok, out rate))
            {
                string msg = r.level >= GameBalance.RuneMaxLevel
                    ? ("Rune đã đạt cấp tối đa (+" + GameBalance.RuneMaxLevel + ")!")
                    : "Không đủ Kim Cương hoặc Gem Tím để cường hóa!";
                SetStatus(msg, new Color(1f, 0.62f, 0.62f, 1f));
                ToastActivity.Show(msg);
                return;
            }

            GuideDirector.Notify("enhanced");
            EnsureFx(); if (ok) _fx.EnhanceSuccess(r.level, enhIconImg != null ? enhIconImg.sprite : null); else _fx.EnhanceFail();
            SoundManager.Play(ok ? "upgrade" : "error", 0.9f, 0.05f);
            RuneDef def = GameBalance.GetRuneDef((RuneType)r.type);
            if (ok)
                SetStatus("THÀNH CÔNG! " + def.Name + " lên +" + r.level + " (" + def.StatLabel + " +" + GameBalance.RuneStatValue(r.type, r.level, r.stars) + def.Unit + ")!", new Color(0.45f, 0.98f, 0.56f, 1f));
            else
                SetStatus("Cường hóa thất bại (tỉ lệ " + rate + "%) - Rune vẫn giữ +" + r.level + "!", new Color(1f, 0.86f, 0.42f, 1f));
            Refresh();
        }

        private void OnToggleEquipRuneClicked()
        {
            if (_game == null || _selectedRuneId <= 0) return;
            bool equipped;
            if (_game.TryToggleEquipRune(_viewingHero, _selectedRuneId, out equipped))
            {
                RuneItem r = _game.GetRuneById(_selectedRuneId);
                string rName = r != null ? GameBalance.GetRuneDef((RuneType)r.type).Name : "Rune";
                string hName = GameBalance.GetHero(_viewingHero).Name;
                SetStatus(equipped ? ("Đã trang bị " + rName + " cho " + hName + "!") : ("Đã tháo " + rName + " khỏi " + hName + "."),
                    equipped ? new Color(0.45f, 0.98f, 0.56f, 1f) : new Color(1f, 0.86f, 0.42f, 1f));
                Refresh();
            }
        }

        private void OnMergeRuneClicked()
        {
            if (_game == null || _selectedRuneId <= 0) return;
            RuneItem r = _game.GetRuneById(_selectedRuneId);
            if (r == null) return;
            RuneDef def = GameBalance.GetRuneDef((RuneType)r.type);

            if (r.stars >= GameBalance.RuneMaxStars)
            {
                ToastActivity.Show("Rune đã đạt tối đa " + GameBalance.RuneMaxStars + " sao!");
                return;
            }
            if (_game.FindMergePartner(r.id) == null)
            {
                string msg = "Cần 2 " + def.Name + " (" + r.stars + " sao) trong túi để ghép!";
                SetStatus(msg, new Color(1f, 0.72f, 0.45f, 1f));
                ToastActivity.Show(msg);
                return;
            }

            int dia = GameBalance.RuneMergeDiaCost(r.stars);
            int gem = GameBalance.RuneMergeGemCost(r.stars);
            int newStars;
            if (_game.TryMergeRune(r.id, out newStars))
            {
                GuideDirector.Notify("merged");
                EnsureFx(); _fx.MergeSuccess(newStars, enhIconImg != null ? enhIconImg.sprite : null);
                SoundManager.Play("upgrade", 1f, 0.05f);
                SetStatus("ĐÃ GHÉP! " + def.Name + " lên " + newStars + " sao (" + def.StatLabel + " +" + GameBalance.RuneStatValue(r.type, r.level, r.stars) + def.Unit + ")!",
                    new Color(1f, 0.88f, 0.34f, 1f));
                Refresh();
            }
            else
            {
                string msg = "Ghép Rune cần " + dia + " Kim Cương + " + gem + " Gem Tím!";
                SetStatus(msg, new Color(1f, 0.56f, 0.56f, 1f));
                ToastActivity.Show(msg);
            }
        }

        private void OnPrimaryActionClicked()
        {
            if (_game == null) return;
            HeroDef def = GameBalance.GetHero(_viewingHero);
            if (!_game.IsHeroUnlocked(_viewingHero))
            {
                if (_game.TryUnlockHero(_viewingHero))
                {
                    SetStatus("ĐÃ MỞ KHÓA & RA TRẬN: " + def.Name + "!", new Color(0.45f, 0.98f, 0.56f, 1f));
                    Refresh();
                }
                else ToastActivity.Show("Cần " + def.UnlockGems + " Kim Cương để mở " + def.Name + "!");
                return;
            }
            if (_game.SelectedHero != _viewingHero && _game.TrySelectHero(_viewingHero))
            {
                SetStatus("RA TRẬN: " + def.Name + "!", new Color(0.45f, 0.98f, 0.56f, 1f));
                Refresh();
            }
        }

        private void OnLevelUpClicked()
        {
            if (_game == null) return;
            if (!_game.IsHeroUnlocked(_viewingHero)) { ToastActivity.Show("Hãy mở khóa tướng này trước!"); return; }
            if (_game.TryLevelUpHero(_viewingHero))
            {
                SetStatus(GameBalance.GetHero(_viewingHero).Name + " Lv." + _game.HeroLevelOf(_viewingHero) + "/9! +1 ĐIỂM KỸ NĂNG!", new Color(0.45f, 0.98f, 0.56f, 1f));
                Refresh();
            }
            else ToastActivity.Show("Thiếu Gem Tím! Mở rương ở CỬA HÀNG hoặc nhặt Gem trên bản đồ.");
        }

        private void OnUpgradeSkillClicked(int sIdx)
        {
            if (_game == null) return;
            int prevLv = _game.GetHeroSkillLevel(_viewingHero, sIdx);
            if (_game.TryUpgradeHeroSkill(_viewingHero, sIdx))
            {
                HeroSkillDef sk = GameBalance.HeroSkills[(int)_viewingHero][sIdx];
                int newLv = _game.GetHeroSkillLevel(_viewingHero, sIdx);
                string verb = prevLv <= 0 ? "ĐÃ MỞ " : "ĐÃ NÂNG ";
                SetStatus(verb + sk.Name + " (" + newLv + "/" + GameBalance.HeroSkillMaxLevel + ")!", new Color(0.45f, 0.98f, 0.56f, 1f));
                Refresh();
            }
            else
            {
                if (!_game.IsHeroUnlocked(_viewingHero)) ToastActivity.Show("Hãy mở khóa tướng này trước!");
                else if (prevLv >= GameBalance.HeroSkillMaxLevel) ToastActivity.Show("Kỹ năng đã tối đa (3/3)!");
                else ToastActivity.Show("Hết điểm kỹ năng! Lên cấp tướng (mỗi cấp 1 điểm, tối đa Lv.9).");
            }
        }

        private void OnResetSkillsClicked()
        {
            if (_game == null) return;
            if (_game.TryResetHeroSkills(_viewingHero))
            {
                SetStatus("Đã hoàn điểm kỹ năng! Chia lại " + _game.GetAvailableSkillPoints(_viewingHero) + " điểm.", new Color(1f, 0.88f, 0.42f, 1f));
                Refresh();
            }
        }

        private void OnSkinClicked(int skinIdx)
        {
            if (_game == null) return;
            bool bought;
            HeroSkinDef sk = GameBalance.GetHeroSkinDef(_viewingHero, skinIdx);
            if (_game.TrySelectOrBuyHeroSkin(_viewingHero, skinIdx, out bought))
            {
                SetStatus(bought ? ("Đã mở & mặc \"" + sk.Name + "\" (" + sk.BonusText + ")!") : ("Đã mặc trang phục \"" + sk.Name + "\"!"),
                    new Color(0.45f, 0.98f, 0.56f, 1f));
                Refresh();
            }
            else ToastActivity.Show("Cần " + sk.PriceDia + " Kim Cương để mở \"" + sk.Name + "\"!");
        }

        private void OnOpenShopClicked()
        {
            // UIManager tu dong dong bang dock truoc khi mo modal Cua Hang
            if (_game != null) ShopModal.Show(_game);
        }

        private void Refresh()
        {
            if (_game == null) return;

            if (diaText != null) diaText.text = _game.Gems.ToString();
            if (gemText != null) gemText.text = _game.Shards.ToString();

            // 1. Roster 4 Tuong ben trai
            if (heroRosterButtons != null)
            {
                for (int i = 0; i < heroRosterButtons.Length && i < GameBalance.HeroCount; i++)
                {
                    HeroId hid = (HeroId)i;
                    bool unlocked = _game.IsHeroUnlocked(hid);
                    bool viewing = _viewingHero == hid;
                    HeroSkinDef skin = GameBalance.GetHeroSkinDef(hid, _game.GetHeroSkin(hid));
                    if (heroRosterBgs != null && i < heroRosterBgs.Length && heroRosterBgs[i] != null)
                        heroRosterBgs[i].color = viewing ? RosterActive : (unlocked ? RosterUnlocked : RosterLocked);
                    if (heroRosterIcons != null && i < heroRosterIcons.Length && heroRosterIcons[i] != null && art != null)
                    {
                        heroRosterIcons[i].sprite = art.HeroAvatar(i);
                        heroRosterIcons[i].color = unlocked ? Color.white : new Color(0.45f, 0.45f, 0.50f, 1f);
                    }
                    if (heroRosterLvTexts != null && i < heroRosterLvTexts.Length && heroRosterLvTexts[i] != null)
                        heroRosterLvTexts[i].text = unlocked ? "Lv." + _game.HeroLevelOf(hid) : "KHÓA";
                }
            }

            HeroDef hdef = GameBalance.GetHero(_viewingHero);
            bool isUnlocked = _game.IsHeroUnlocked(_viewingHero);
            bool isDeployed = _game.SelectedHero == _viewingHero;
            int hlv = isUnlocked ? _game.HeroLevelOf(_viewingHero) : 1;
            HeroSkinDef curSkin = GameBalance.GetHeroSkinDef(_viewingHero, _game.GetHeroSkin(_viewingHero));

            // 2. Left Stage (Hero Card + 4 Rune Slots) is ALWAYS visible!
            //    Rune Info/Enhance panel lives in the bottom 1/2 of the RUNES tab on the right!
            RuneItem selRune = _activeTab == 1 ? _game.GetRuneById(_selectedRuneId) : null;
            if (heroCardStage != null) heroCardStage.SetActive(true);
            if (runeEnhanceStage != null) runeEnhanceStage.SetActive(selRune != null);

            if (portraitImage != null && art != null)
            {
                portraitImage.sprite = art.Hero((int)_viewingHero);
                portraitImage.color = new Color(curSkin.TintR, curSkin.TintG, curSkin.TintB, 1f);
            }
            if (heroNameText != null) heroNameText.text = hdef.Name + "  LV." + hlv;
            if (heroRoleText != null) heroRoleText.text = isUnlocked ? (hdef.Role + " - " + curSkin.Name) : "CHƯA MỞ";

            if (primaryActionButton != null && primaryActionLabel != null)
            {
                if (!isUnlocked)
                {
                    primaryActionButton.interactable = _game.Gems >= hdef.UnlockGems;
                    primaryActionLabel.text = "MỞ (" + hdef.UnlockGems + " KC)";
                }
                else if (!isDeployed)
                {
                    primaryActionButton.interactable = true;
                    primaryActionLabel.text = "RA TRẬN";
                }
                else
                {
                    primaryActionButton.interactable = false;
                    primaryActionLabel.text = "ĐANG RA TRẬN";
                }
            }

            if (levelUpButton != null && levelUpLabel != null)
            {
                if (!isUnlocked) { levelUpButton.interactable = false; levelUpLabel.text = "CHƯA MỞ"; }
                else if (hlv >= GameBalance.HeroMaxLevel) { levelUpButton.interactable = false; levelUpLabel.text = "CẤP TỐI ĐA"; }
                else
                {
                    int cost = GameBalance.HeroLevelUpShardCost(hlv);
                    levelUpButton.interactable = _game.Shards >= cost;
                    levelUpLabel.text = "LÊN CẤP (" + cost + " GEM)";
                }
            }

            // 4 Rune Slots around Hero Card (empty slots wiggle when a bag Rune is selected!)
            if (equippedRuneSlotButtons != null)
            {
                for (int s = 0; s < equippedRuneSlotButtons.Length && s < GameBalance.HeroRuneSlotCount; s++)
                {
                    RuneItem eq = _game.GetRuneById(_game.GetHeroRuneSlot(_viewingHero, s));
                    if (eq != null)
                    {
                        Color rc = RuneTypeColors[Mathf.Clamp(eq.type, 0, RuneTypeColors.Length - 1)];
                        bool isSel = selRune != null && eq.id == selRune.id;
                        if (equippedRuneSlotBgs != null && s < equippedRuneSlotBgs.Length && equippedRuneSlotBgs[s] != null)
                            equippedRuneSlotBgs[s].color = isSel ? PastelOf(rc, 0.75f) : PastelOf(rc, 0.45f);
                        if (equippedRuneSlotIcons != null && s < equippedRuneSlotIcons.Length && equippedRuneSlotIcons[s] != null && art != null)
                        {
                            equippedRuneSlotIcons[s].enabled = true;
                            equippedRuneSlotIcons[s].sprite = art.Rune(eq.type);
                        }
                        // CAP + SAO trong the toi o day o: "+3  5*" (sao mau vang), vien o doi mau theo so sao
                        if (equippedRuneSlotLvs != null && s < equippedRuneSlotLvs.Length && equippedRuneSlotLvs[s] != null)
                            equippedRuneSlotLvs[s].text = (eq.level > 1 ? "+" + eq.level + "  " : string.Empty) + "<color=#FFD43A>" + eq.stars + "*</color>";
                        if (equippedRuneSlotFrames != null && s < equippedRuneSlotFrames.Length && equippedRuneSlotFrames[s] != null)
                        {
                            equippedRuneSlotFrames[s].gameObject.SetActive(false);   // bo vien mau quanh o rune dang trang bi
                        }
                    }
                    else
                    {
                        if (equippedRuneSlotFrames != null && s < equippedRuneSlotFrames.Length && equippedRuneSlotFrames[s] != null)
                            equippedRuneSlotFrames[s].gameObject.SetActive(false);
                        if (equippedRuneSlotBgs != null && s < equippedRuneSlotBgs.Length && equippedRuneSlotBgs[s] != null)
                            equippedRuneSlotBgs[s].color = EmptySlotTint;
                        if (equippedRuneSlotIcons != null && s < equippedRuneSlotIcons.Length && equippedRuneSlotIcons[s] != null)
                            equippedRuneSlotIcons[s].enabled = false;
                        if (equippedRuneSlotLvs != null && s < equippedRuneSlotLvs.Length && equippedRuneSlotLvs[s] != null)
                            equippedRuneSlotLvs[s].text = "+";
                    }
                }
            }

            if (selRune != null)
                RefreshEnhancePanel(selRune, hdef.Name);

            // 3. Right Tab Content
            if (_activeTab == 0) RefreshSkillsTab(isUnlocked, hlv);
            else if (_activeTab == 1) RefreshRuneBagTab();
            else if (_activeTab == 2) RefreshSkinsTab();
            else RefreshStatsTab();
        }

        private void RefreshEnhancePanel(RuneItem r, string heroName)
        {
            RuneDef def = GameBalance.GetRuneDef((RuneType)r.type);
            Color rc = RuneTypeColors[Mathf.Clamp(r.type, 0, RuneTypeColors.Length - 1)];
            float curVal = GameBalance.RuneStatValue(r.type, r.level, r.stars);
            float nextVal = GameBalance.RuneStatValue(r.type, r.level + 1, r.stars);
            int rate = GameBalance.RuneEnhanceSuccessRate(r.level);
            int diaCost = GameBalance.RuneEnhanceDiaCost(r.level);
            int gemCost = GameBalance.RuneEnhanceGemCost(r.level);
            bool maxed = r.level >= GameBalance.RuneMaxLevel;

            if (enhTitleText != null)
            {
                enhTitleText.text = "+" + r.level + " " + def.Name + " (" + r.level + "/" + GameBalance.RuneMaxLevel + ")";
                enhTitleText.color = Color.Lerp(BrownInk, rc, 0.25f);
            }
            if (enhIconBg != null) enhIconBg.color = new Color(rc.r * 0.8f, rc.g * 0.8f, rc.b * 0.8f, 1f);
            if (enhIconImg != null && art != null) enhIconImg.sprite = art.Rune(r.type);
            if (enhLvBadgeText != null) enhLvBadgeText.text = r.level > 1 ? "+" + r.level : string.Empty;
            if (enhCurrentText != null) enhCurrentText.text = "HIỆN TẠI:  " + def.StatLabel + " +" + curVal.ToString("0.#", CultureInfo.InvariantCulture) + def.Unit;
            if (enhNextText != null) enhNextText.text = maxed ? "ĐÃ ĐẠT CẤP TỐI ĐA!" : ("CẤP SAU:  " + def.StatLabel + " +" + nextVal.ToString("0.#", CultureInfo.InvariantCulture) + def.Unit);
            if (enhRateText != null) enhRateText.text = "Tỉ lệ thành công: " + rate + "%  (" + r.stars + " sao)";
            if (enhSetBonusText != null) enhSetBonusText.text = def.Set2Desc;
            if (enhCostText != null) enhCostText.text = maxed ? "TỐI ĐA" : ("GIÁ:  " + diaCost + " KC  +  " + gemCost + " GEM");

            if (enhUpgradeButton != null)
                enhUpgradeButton.interactable = !maxed && _game.Gems >= diaCost && _game.Shards >= gemCost;
            if (enhUpgradeLabel != null)
                enhUpgradeLabel.text = maxed ? "TỐI ĐA" : "CƯỜNG HÓA +1";

            int ownerIdx = _game.FindRuneOwnerHeroIndex(r.id);
            bool equippedHere = ownerIdx == (int)_viewingHero;
            if (enhEquipLabel != null)
                enhEquipLabel.text = equippedHere ? "THÁO RA" : ("GẮN VÀO " + heroName);
            if (enhEquipButton != null)
            {
                Image img = enhEquipButton.GetComponent<Image>();
                if (img != null) img.color = equippedHere ? new Color(0.86f, 0.25f, 0.25f, 1f) : new Color(0.24f, 0.72f, 0.34f, 1f);
            }

            // Rune Merge button (requires 2x identical Type & Stars + Diamonds + Purple Gems!)
            if (enhMergeButton != null && enhMergeLabel != null)
            {
                if (r.stars >= GameBalance.RuneMaxStars)
                {
                    enhMergeButton.interactable = false;
                    enhMergeLabel.text = "GHÉP: TỐI ĐA " + GameBalance.RuneMaxStars + " SAO";
                }
                else
                {
                    bool hasPair = _game.FindMergePartner(r.id) != null;
                    int mDia = GameBalance.RuneMergeDiaCost(r.stars);
                    int mGem = GameBalance.RuneMergeGemCost(r.stars);
                    bool canPay = _game.Gems >= mDia && _game.Shards >= mGem;
                    enhMergeButton.interactable = hasPair && canPay;
                    enhMergeLabel.text = hasPair
                        ? ("GHÉP -> " + (r.stars + 1) + "*  (" + mDia + " KC + " + mGem + " GEM)")
                        : ("CẦN 2 RUNE " + r.stars + "* ĐỂ GHÉP (" + mDia + "KC+" + mGem + "G)");
                }
            }
        }

        private void RefreshSkillsTab(bool isUnlocked, int heroLv)
        {
            int avail = isUnlocked ? _game.GetAvailableSkillPoints(_viewingHero) : 0;
            int spent = isUnlocked ? _game.GetSpentSkillPoints(_viewingHero) : 0;

            if (skillPointsHeaderText != null)
            {
                skillPointsHeaderText.text = isUnlocked
                    ? ("ĐIỂM KỸ NĂNG: " + avail + " CÒN LẠI  (" + spent + "/9 ĐÃ DÙNG  -  TƯỚNG LV." + heroLv + "/9)")
                    : "MỞ KHÓA TƯỚNG ĐỂ DÙNG ĐIỂM KỸ NĂNG (TỐI ĐA 9)";
            }
            if (resetSkillsButton != null)
                resetSkillsButton.interactable = isUnlocked && spent > 0;

            HeroSkillDef[] skills = GameBalance.HeroSkills[(int)_viewingHero];
            for (int i = 0; i < skills.Length && skillTitleTexts != null && i < skillTitleTexts.Length; i++)
            {
                HeroSkillDef sk = skills[i];
                int slv = isUnlocked ? _game.GetHeroSkillLevel(_viewingHero, i) : 0;
                bool maxed = slv >= GameBalance.HeroSkillMaxLevel;

                if (skillTitleTexts[i] != null)
                {
                    skillTitleTexts[i].text = slv <= 0
                        ? (sk.Name + "  [CHƯA MỞ 0/3]")
                        : (sk.Name + "  (Lv." + slv + "/3)");
                    skillTitleTexts[i].color = slv <= 0 ? BrownSub : AccentInk;
                }
                if (skillTagTexts != null && i < skillTagTexts.Length && skillTagTexts[i] != null)
                    skillTagTexts[i].text = sk.Tag + (slv <= 0 ? "  -  CHƯA DÙNG" : "  -  ĐANG DÙNG");
                if (skillDescTexts != null && i < skillDescTexts.Length && skillDescTexts[i] != null)
                    skillDescTexts[i].text = sk.Desc(slv);
                if (skillUpButtons != null && i < skillUpButtons.Length && skillUpButtons[i] != null)
                {
                    skillUpButtons[i].interactable = isUnlocked && !maxed && avail > 0;
                    Image img = skillUpButtons[i].GetComponent<Image>();
                    if (img != null) img.color = maxed ? TabIdle : (slv <= 0 ? TabActive : new Color(0.55f, 0.25f, 0.85f, 1f));
                }
                if (skillUpLabels != null && i < skillUpLabels.Length && skillUpLabels[i] != null)
                {
                    if (!isUnlocked) skillUpLabels[i].text = "CHƯA MỞ";
                    else if (maxed) skillUpLabels[i].text = "TỐI ĐA 3/3";
                    else if (slv <= 0) skillUpLabels[i].text = "MỞ (1 ĐIỂM)";
                    else skillUpLabels[i].text = "UP +1 (1 PT)";
                }
            }
        }

        private void RefreshRuneBagTab()
        {
            _bagRuneIds.Clear();
            List<RuneItem> bag = _game.Data.RuneBag;
            int total = bag != null ? bag.Count : 0;
            if (runeBagHeaderText != null) runeBagHeaderText.text = "TÚI RUNE (" + total + ")";

            if (runeSelectedDescText != null) runeSelectedDescText.text = string.Empty;

            if (runeBagCellButtons == null) return;
            for (int i = 0; i < runeBagCellButtons.Length; i++)
            {
                if (i < total && bag[i] != null)
                {
                    RuneItem r = bag[i];
                    _bagRuneIds.Add(r.id);
                    runeBagCellButtons[i].gameObject.SetActive(true);
                    bool selected = r.id == _selectedRuneId;
                    Color rc = RuneTypeColors[Mathf.Clamp(r.type, 0, RuneTypeColors.Length - 1)];

                    if (runeBagCellBgs != null && i < runeBagCellBgs.Length && runeBagCellBgs[i] != null)
                        {
                            Color cellCol = selected ? PastelOf(rc, 0.75f) : PastelOf(rc, 0.40f);
                            if (_game.FindRuneOwnerHeroIndex(r.id) >= 0) cellCol = Color.Lerp(cellCol, new Color(0.45f, 0.95f, 0.50f, 1f), selected ? 0.35f : 0.55f);   // rune DA GAN: nen xanh la, de thay ngay
                            runeBagCellBgs[i].color = cellCol;
                        }
                    if (runeBagCellIcons != null && i < runeBagCellIcons.Length && runeBagCellIcons[i] != null && art != null)
                        runeBagCellIcons[i].sprite = art.Rune(r.type);
                    if (runeBagCellLvs != null && i < runeBagCellLvs.Length && runeBagCellLvs[i] != null)
                    {
                        // Rune chua cuong hoa (cap 1) khong can hien "+1": chi hien khi da len cap
                        runeBagCellLvs[i].text = "+" + r.level;
                        Transform pill = runeBagCellLvs[i].transform.parent;
                        if (pill != null) pill.gameObject.SetActive(r.level > 1);
                    }
                    if (runeBagCellTags != null && i < runeBagCellTags.Length && runeBagCellTags[i] != null)
                    {
                        int owner = _game.FindRuneOwnerHeroIndex(r.id);
                        // Luon hien SO SAO (to, ro). Rune dang trang bi: chu xanh ngoc de phan biet, khong con thay bang ten tuong
                        runeBagCellTags[i].text = r.stars + "*";
                        runeBagCellTags[i].color = owner >= 0 ? new Color(0.60f, 0.98f, 0.50f, 1f) : new Color(1f, 0.80f, 0.22f, 1f);
                    }
                }
                else
                {
                    runeBagCellButtons[i].gameObject.SetActive(false);
                }
            }
        }

        private void RefreshSkinsTab()
        {
            HeroSkinDef[] skins = GameBalance.HeroSkins[(int)_viewingHero];
            int curSkin = _game.GetHeroSkin(_viewingHero);
            for (int i = 0; i < skins.Length && skinNameTexts != null && i < skinNameTexts.Length; i++)
            {
                HeroSkinDef sk = skins[i];
                bool owned = _game.IsHeroSkinOwned(_viewingHero, i);
                bool active = curSkin == i;

                if (skinPreviewImages != null && i < skinPreviewImages.Length && skinPreviewImages[i] != null && art != null)
                {
                    skinPreviewImages[i].sprite = art.Hero((int)_viewingHero);
                    skinPreviewImages[i].color = new Color(sk.TintR, sk.TintG, sk.TintB, 1f);
                }
                if (skinNameTexts[i] != null) skinNameTexts[i].text = sk.Name;
                if (skinBonusTexts != null && i < skinBonusTexts.Length && skinBonusTexts[i] != null) skinBonusTexts[i].text = sk.BonusText;
                if (skinActionLabels != null && i < skinActionLabels.Length && skinActionLabels[i] != null)
                    skinActionLabels[i].text = active ? "ĐANG MẶC" : (owned ? "MẶC" : ("MỞ " + sk.PriceDia + " KC"));
                if (skinActionButtons != null && i < skinActionButtons.Length && skinActionButtons[i] != null)
                {
                    skinActionButtons[i].interactable = !active && (owned || _game.Gems >= sk.PriceDia);
                    Image img = skinActionButtons[i].GetComponent<Image>();
                    if (img != null) img.color = active ? TabIdle : (owned ? new Color(0.42f, 0.46f, 0.52f, 1f) : TabActive);
                }
            }
        }

        private void RefreshStatsTab()
        {
            HeroComputedStats st = _game.ComputeHeroStats(_viewingHero);
            if (statValueTexts != null && statValueTexts.Length >= 10)
            {
                statValueTexts[0].text = FmtStat(st.BaseHp + st.BonusHp, st.BonusHp, "");
                statValueTexts[1].text = FmtStat(st.BaseAtk + st.BonusAtk, st.BonusAtk, "");
                statValueTexts[2].text = FmtStat(st.BaseDef + st.BonusDef, st.BonusDef, "");
                statValueTexts[3].text = FmtStat(st.BaseRes + st.BonusRes, st.BonusRes, "");
                statValueTexts[4].text = (st.BaseSpd * (1f + st.BonusSpdPct * 0.01f)).ToString("0.00", CultureInfo.InvariantCulture)
                    + (st.BonusSpdPct > 0.05f ? " <color=#2E8B3A>(+" + Mathf.RoundToInt(st.BonusSpdPct) + "%)</color>" : "");
                statValueTexts[5].text = st.BaseRng.ToString("0.0", CultureInfo.InvariantCulture) + " (XA)";
                statValueTexts[6].text = FmtStat(st.BaseCrit + st.BonusCrit, st.BonusCrit, "%");
                statValueTexts[7].text = FmtStat(st.BaseCritDmg + st.BonusCritDmg, st.BonusCritDmg, "%");
                statValueTexts[8].text = st.BaseRegen.ToString("0.#", CultureInfo.InvariantCulture) + "/s";
                statValueTexts[9].text = FmtStat(st.BaseCdr + st.BonusCdr, st.BonusCdr, "%");
            }
            if (statsSetSummaryText != null)
                statsSetSummaryText.text = "BỘ RUNE ĐANG KÍCH HOẠT: " + st.ActiveSetsSummary;
        }

        static string FmtStat(float total, float bonus, string unit)
        {
            string main = total.ToString("0.#", CultureInfo.InvariantCulture) + unit;
            if (bonus <= 0.05f) return main;
            return main + " <color=#2E8B3A>(+" + bonus.ToString("0.#", CultureInfo.InvariantCulture) + unit + ")</color>";
        }
    }
}
