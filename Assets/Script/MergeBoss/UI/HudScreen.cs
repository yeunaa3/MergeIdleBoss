using System.Collections.Generic;
using Core.PubSub;
using Core.UI;
using MergeBoss.Arena;
using MergeBoss.Core;
using MergeBoss.Data;
using UnityEngine;
using UnityEngine.UI;
using ZBase.Foundation.PubSub;

namespace MergeBoss.UI
{
    /// <summary>
    /// Man HUD (Resources/UI/HudScreen) nam de len dau truong: suc manh/Boss, vang, nut BOSS/RESET, thanh spawn,
    /// thanh auto-merge, cot nang cap doc. Mo bang ShowScreenMessage(ResourceKey, MergeGame).
    /// </summary>
    public sealed class HudScreen : BaseScreen
    {
        public const string ResourceKey = "UI/HudScreen";

        [Header("Art & Tren cung")]
        [SerializeField] private ArtConfig art;
        [SerializeField] private Text livesText;
        [SerializeField] private Text titleText;
        [SerializeField] private Text goldText;
        [SerializeField] private Text gemsText;
        [SerializeField] private Text shardsText;
        [SerializeField] private Image heroPortraitImage;
        [SerializeField] private Button heroPortraitButton;
        [SerializeField] private Image heroPortraitRing;   // vong sang vang: hien khi dang chon Tuong (mo bang thong tin)
        [SerializeField] private Text heroPortraitLevelText;
        [SerializeField] private Button metaButton;
        [SerializeField] private Text metaButtonLabel;
        [SerializeField] private Button settingsButton;

        [Header("Nut canh phai")]
        [SerializeField] private Button bossButton;
        [SerializeField] private Text bossButtonLabel;
        [SerializeField] private Button adBoostButton;
        [SerializeField] private Text adBoostLabel;
        [SerializeField] private Button nextPhaseButton;
        [SerializeField] private Text nextPhaseLabel;

        [Header("Nut canh trai (Hero / Shop / Skill / Auto)")]
        [SerializeField] private Button heroButton;
        [SerializeField] private Text heroButtonLabel;
        [SerializeField] private Button shopButton;
        [SerializeField] private Button arenaButton;
        [SerializeField] private Button dungeonButton;   // tab HAM NGUC (tam khoa)
        [SerializeField] private Image arenaIconImage;
        [SerializeField] private Text arenaLabel;
        [SerializeField] private GameObject arenaBadge;
        [SerializeField] private Button questButton;       // cot nut ben trai: NHIEM VU
        [SerializeField] private GameObject questBadge;    // cham do khi co nhiem vu cho nhan
        [SerializeField] private Button chestButton;       // RUONG BAU (duoi nut quang cao): mo Cua Hang tab Ruong
        [SerializeField] private GameObject chestDot;      // cham do khi con ruong mien phi chua mo
        /// <summary>True khi dang co hoi thoai / man loading / man start: huong dan tiep (GuideDirector) tam dung.</summary>
        public static bool StoryBusy;
        /// <summary>Dang o tab CO VAT cua bang Nang cap (GuideDirector doc).</summary>
        public static bool RelicTabActive;
        [SerializeField] private Text questBadgeText;
        [SerializeField] private Button diamondPlusButton;
        [SerializeField] private Button purpleGemPlusButton;
        [SerializeField] private Button profileButton;
        [SerializeField] private Image profileAvatarImage;
        [SerializeField] private Text profileNameText;
        [SerializeField] private Button skillButton;
        [SerializeField] private Text skillLabel;
        [SerializeField] private Image skillIconImage;      // Icon ky nang cua tuong dang chon
        [SerializeField] private Image skillCooldownFill;   // Lop toi quay tron giam dan khi hoi chieu
        [SerializeField] private Button autoSkillButton;
        [SerializeField] private Text autoSkillLabel;

        [Header("Huong dan tan thu (Spotlight Tutorial + Hand Pointer)")]
        [SerializeField] private GameObject tutorialOverlay;
        [SerializeField] private RectTransform tutDimTop;
        [SerializeField] private RectTransform tutDimBottom;
        [SerializeField] private RectTransform tutDimLeft;
        [SerializeField] private RectTransform tutDimRight;
        [SerializeField] private RectTransform tutHighlight;
        [SerializeField] private Image tutHighlightImage;
        [SerializeField] private RectTransform tutHand;
        [SerializeField] private RectTransform tutorialBannerRect;
        [SerializeField] private GameObject tutorialBanner;
        [SerializeField] private Text tutorialTitleText;
        [SerializeField] private Text tutorialText;
        [SerializeField] private Text tutorialStepText;
        [SerializeField] private Text tutorialHintText;
        [SerializeField] private Button tutorialActionButton;
        [SerializeField] private Text tutorialActionLabel;

        [Header("Goi y cua Tuong hien len dau man hinh (thua / co che man)")]
        [SerializeField] private RectTransform hintBanner;
        [SerializeField] private Image hintAvatar;
        [SerializeField] private Text hintText;
        [SerializeField] private RectTransform hintHand;
        [SerializeField] private RectTransform hintFrame;
        [SerializeField] private Image hintFrameImage;
        [SerializeField] private Button hintDismissButton;

        [Header("Thanh tien do")]
        [SerializeField] private Button spawnBarButton;
        [SerializeField] private RectTransform spawnFill;
        [SerializeField] private Text spawnText;
        [SerializeField] private RectTransform autoFill;
        [SerializeField] private Text autoText;

        [Header("Nang cap (Pop-up Drawer)")]
        [SerializeField] private GameObject upgradeDrawer;
        [SerializeField] private Button upgradeToggleButton;
        [SerializeField] private Text upgradeToggleLabel;
        [SerializeField] private Button upgradeCloseButton;
        [SerializeField] private Button buyModeButton;
        [SerializeField] private Text buyModeLabel;
        [SerializeField] private UpgradeRowView[] upgradeRows;
        [Header("Tab CO VAT trong bang Nang cap")]
        [SerializeField] private Button tabUpgradeButton;
        [SerializeField] private Button tabRelicButton;
        [SerializeField] private GameObject upgradeListPanel;
        [SerializeField] private GameObject relicListPanel;
        [SerializeField] private RectTransform relicScrollContent;
        [SerializeField] private Text[] hudRelicLvTexts;
        [SerializeField] private Text[] hudRelicBonusTexts;
        [SerializeField] private Button[] hudRelicBuyButtons;
        [SerializeField] private Text[] hudRelicBuyLabels;
        private bool _relicTab;

        [Header("O Thong So Thap / Hero (Ben trai nut NEXT MAP!)")]
        [SerializeField] private GameObject unitInfoPanel;
        [SerializeField] private Image unitInfoPortrait;
        [SerializeField] private Text unitInfoName;
        [SerializeField] private Text unitInfoSub;
        [SerializeField] private Image unitInfoStat1Icon;
        [SerializeField] private Text unitInfoStat1Text;
        [SerializeField] private Image unitInfoStat2Icon;
        [SerializeField] private Text unitInfoStat2Text;
        [SerializeField] private Image unitInfoStat3Icon;
        [SerializeField] private Text unitInfoStat3Text;
        [SerializeField] private Image unitInfoStat4Icon;
        [SerializeField] private Text unitInfoStat4Text;
        [SerializeField] private Button unitInfoCloseButton;

        [Header("Man hinh Start khi vao game (v68)")]
        [SerializeField] private GameObject startOverlay;
        [SerializeField] private GameObject startLoadingBarRoot;
        [SerializeField] private RectTransform startLoadingFill;
        [SerializeField] private Text startLoadingText;
        [SerializeField] private Button startPlayButton;

        [Header("Man hinh Loading cot truyen chuyen Map (v68)")]
        [SerializeField] private GameObject mapLoadingOverlay;
        [SerializeField] private Image mapLoadBgImage;
        [SerializeField] private Text mapLoadChapterText;
        [SerializeField] private Text mapLoadTitleText;
        [SerializeField] private Image mapLoadHeroAvatar;
        [SerializeField] private Text mapLoadHeroNameText;
        [SerializeField] private Text mapLoadStoryText;
        [SerializeField] private Text mapLoadTipText;
        [SerializeField] private GameObject mapLoadBarRoot;
        [SerializeField] private RectTransform mapLoadBarFill;
        [SerializeField] private Text mapLoadBarText;
        [SerializeField] private Button mapLoadContinueButton;

        [Header("Canh hanh trinh chuyen man: Tuong dang cam di tren duong toi cong thanh")]
        [SerializeField] private Image journeySky;
        [SerializeField] private RawImage journeyHills;
        [SerializeField] private RawImage journeyTrees;
        [SerializeField] private RawImage journeyRoad;
        [SerializeField] private Image journeyHero;
        [SerializeField] private Image journeyHeroShadow;
        [SerializeField] private Image journeySign;
        [SerializeField] private Text journeySignLabel;
        [SerializeField] private Image journeyFar;
        [SerializeField] private RawImage journeyClouds;
        [SerializeField] private RawImage journeyProps;
        [SerializeField] private Image[] journeyParticles;
        private Vector2[] _jpPos;
        private Vector2[] _jpVel;
        private float[] _jpLife;
        private float[] _jpMax;
        private float[] _jpSize;
        private float[] _jpPhase;
        private Color[] _jpCol;
        private int _journeyMap = 1;
        private float _journeyScroll;
        private float _journeyClock;

        [Header("Hop hoi thoai Sir Aldric huong dan & Spotlight (v69)")]
        [SerializeField] private GameObject dialogueOverlay;
        [SerializeField] private RectTransform dlgDimTop;
        [SerializeField] private RectTransform dlgDimBottom;
        [SerializeField] private RectTransform dlgDimLeft;
        [SerializeField] private RectTransform dlgDimRight;
        [SerializeField] private RectTransform dlgHighlight;
        [SerializeField] private Image dlgHighlightImage;
        [SerializeField] private RectTransform dlgHand;
        [SerializeField] private RectTransform dlgBoxRect;
        [SerializeField] private Image dialogueAvatarImage;
        [SerializeField] private Text dialogueSpeakerText;
        [SerializeField] private Text dialogueStepText;
        [SerializeField] private Text dialogueBodyText;
        [SerializeField] private Text dialogueTapHintText;
        [SerializeField] private Button dialogueTapButton;

        private MergeGame _game;
        private bool _wired;
        private bool _dirty = true;
        private bool _drawerOpen;
        private float _tabHoldUntil;   // sau khi bam 1 tab: giu 0.8s truoc khi tu mo lai tab NANG CAP (cho popup kip hien)

        // Mau o tab taskbar (theo anh mau: xam xanh dam; tab dang mo sang xanh)
        private static readonly Color TabNormalCol = new Color(0.13f, 0.15f, 0.16f, 1f);
        private static readonly Color TabSelectedCol = new Color(0.97f, 0.74f, 0.22f, 1f);
        private static readonly Color TabLockedCol = new Color(0.09f, 0.10f, 0.10f, 1f);
        private int _inspectMode; // 0 = an, 1 = Thap, 2 = Hero
        private int _inspectSlot = -1;
        private int _spawnKey = -1;
        private int _autoKey = -99;
        private int _adKey = -1;
        private int _skillKey = -1;
        private float _heroAnimT;
        private int _heroAnimFrame = -1;
        private static bool _startDismissed;
        private float _startPulseT;
        private float _startLoadProgress;
        private bool _startLoadReady;
        private bool _mapLoadActive;
        private int _mapLoadTargetMap = 1;
        private float _mapLoadProgress;
        private bool _mapLoadReady;
        private DialogueLine[] _dialogueQueue;
        private int _dialogueIndex;
        // Cac loi huong dan chi hien DUNG 1 LAN (nho lai ca khi tat/mo game, xem GuideMemory)
        private static readonly GuideMemory.SeenSet _seenMapIntros = new GuideMemory.SeenSet("intro");
        private static readonly GuideMemory.SeenSet _seenBossWarnings = new GuideMemory.SeenSet("boss");
        private static bool _seenUpdateGuide
        {
            get { return GuideMemory.Seen("update"); }
            set { if (value) GuideMemory.Mark("update"); else GuideMemory.Unmark("update"); }
        }
        private float _dlgAnimTime;
        private Image _skillBg;
        private Image _autoSkillBg;
        private float _tutAnimTime;

        public override void OnInitialize(object data)
        {
            var game = data as MergeGame;
            if (game != null) _game = game;
            if (_game == null)
            {
                Debug.LogError("[HudScreen] Can MergeGame trong ShowScreenMessage.Data");
                return;
            }

            if (!_wired)
            {
                _wired = true;
                for (int i = 0; i < upgradeRows.Length; i++) upgradeRows[i].Init((UpgradeId)i, OnBuyClicked);
                if (buyModeButton != null) buyModeButton.SetClickListener(OnBuyModeClicked);
                if (tabUpgradeButton != null) tabUpgradeButton.SetClickListener(() => SetDrawerTab(false));
                if (tabRelicButton != null) tabRelicButton.SetClickListener(() => SetDrawerTab(true));
                if (hudRelicBuyButtons != null)
                    for (int ri = 0; ri < hudRelicBuyButtons.Length; ri++)
                    {
                        int rid = ri;
                        if (hudRelicBuyButtons[ri] != null) hudRelicBuyButtons[ri].SetClickListener(() => OnBuyRelicClicked((TowerRelicId)rid));
                    }
                if (metaButton != null) metaButton.SetClickListener(OnMetaClicked);
                if (adBoostButton != null) adBoostButton.SetClickListener(OnAdBoostClicked);
                if (nextPhaseButton != null) nextPhaseButton.SetClickListener(OnNextPhaseClicked);
                if (heroButton != null) heroButton.SetClickListener(OnHeroClicked);
                if (shopButton != null) shopButton.SetClickListener(OnShopClicked);
                if (arenaButton != null) arenaButton.SetClickListener(OnArenaClicked);
                if (questButton != null) questButton.SetClickListener(OnQuestClicked);
                if (chestButton != null) chestButton.SetClickListener(OnChestClicked);
                RegisterGuideTargets();
                if (dungeonButton != null) dungeonButton.SetClickListener(OnDungeonClicked);
                if (diamondPlusButton != null) diamondPlusButton.SetClickListener(OnShopClicked);
                if (purpleGemPlusButton != null) purpleGemPlusButton.SetClickListener(OnShopClicked);
                if (profileButton != null) profileButton.SetClickListener(OnProfileClicked);
                if (heroPortraitButton != null) heroPortraitButton.SetClickListener(OnHeroPortraitClicked);
                if (unitInfoCloseButton != null) unitInfoCloseButton.SetClickListener(OnCloseUnitInfo);
                if (skillButton != null)
                {
                    skillButton.SetClickListener(OnHeroSkillClicked);
                    _skillBg = skillButton.GetComponent<Image>();
                }
                if (autoSkillButton != null)
                {
                    autoSkillButton.SetClickListener(OnAutoSkillClicked);
                    _autoSkillBg = autoSkillButton.GetComponent<Image>();
                }
                if (tutorialActionButton != null) tutorialActionButton.SetClickListener(OnTutorialActionClicked);
                if (hintDismissButton != null) hintDismissButton.SetClickListener(OnHintDismiss);
                if (hintBanner != null) hintBanner.gameObject.SetActive(false);
                if (hintHand != null) hintHand.gameObject.SetActive(false);
                if (hintFrame != null) hintFrame.gameObject.SetActive(false);

            if (startPlayButton != null) startPlayButton.SetClickListener(OnStartPlayClicked);
            if (mapLoadContinueButton != null) mapLoadContinueButton.SetClickListener(OnMapLoadContinueClicked);
            if (dialogueTapButton != null) dialogueTapButton.SetClickListener(OnDialogueTapClicked);
            if (mapLoadingOverlay != null) mapLoadingOverlay.SetActive(false);
            if (dialogueOverlay != null) dialogueOverlay.SetActive(false);
            if (startOverlay != null)
            {
                bool showStart = !_startDismissed;
                startOverlay.SetActive(showStart);
                if (showStart)
                {
                    _startLoadProgress = 0f;
                    _startLoadReady = false;
                    if (startLoadingBarRoot != null) startLoadingBarRoot.SetActive(true);
                    if (startPlayButton != null) startPlayButton.gameObject.SetActive(false);
                    if (startLoadingFill != null) startLoadingFill.anchorMax = new Vector2(0.01f, 1f);
                    if (startLoadingText != null) startLoadingText.text = "ĐANG TẢI... 0%";
                }
                SyncStoryPause();
            }
                if (upgradeToggleButton != null) upgradeToggleButton.SetClickListener(OnToggleUpgrades);
                if (upgradeCloseButton != null) upgradeCloseButton.SetClickListener(OnCloseUpgrades);
                if (spawnBarButton != null) spawnBarButton.interactable = false;
                if (settingsButton != null) settingsButton.SetClickListener(OnSettingsClicked);
                if (bossButton != null) bossButton.SetClickListener(OnBossClicked);
            }
            SetDrawerOpen(false);
            _dirty = true;
        }

        public override void OnShow()
        {
            base.OnShow();
            if (_game == null) return;

            TrackSubscription(WorldMessenger.Subscriber.Scope<GameplayScope>().Subscribe<GameChangedMessage>(OnChanged));
            TrackSubscription(WorldMessenger.Subscriber.Scope<GameplayScope>().Subscribe<TowerSelectedMessage>(OnTowerSelected));
            TrackSubscription(WorldMessenger.Subscriber.Scope<GameplayScope>().Subscribe<HeroInspectSelectedMessage>(OnHeroInspectSelected));
            TrackSubscription(WorldMessenger.Subscriber.Scope<GameplayScope>().Subscribe<MapChangedMessage>(OnMapChanged));
            TrackSubscription(WorldMessenger.Subscriber.Scope<GameplayScope>().Subscribe<MonsterSpawnedMessage>(OnMonsterSpawned));
            TrackSubscription(WorldMessenger.Subscriber.Scope<GameplayScope>().Subscribe<GameResetMessage>(OnGameReset));
            TrackSubscription(WorldMessenger.Subscriber.Scope<GameplayScope>().Subscribe<WaveAutoRestartMessage>(OnWaveAutoRestartHint));
            _dirty = true;
        }

        private void OnChanged(GameChangedMessage msg)
        {
            _dirty = true;
        }

        private void OnTowerSelected(TowerSelectedMessage msg)
        {
            if (msg.Slot < 0 || msg.Tier <= 0)
            {
                _inspectMode = 0;
                _inspectSlot = -1;
            }
            else
            {
                _inspectMode = 1;
                _inspectSlot = msg.Slot;
            }
            RefreshUnitInfo();
        }

        private void OnHeroInspectSelected(HeroInspectSelectedMessage msg)
        {
            _inspectMode = (_inspectMode == 2) ? 0 : 2;
            _inspectSlot = -1;
            RefreshUnitInfo();
        }

        private void OnHeroPortraitClicked()
        {
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new HeroInspectSelectedMessage(), logger: WorldMessenger.QuietLogger);
        }

        private void OnCloseUnitInfo()
        {
            _inspectMode = 0;
            _inspectSlot = -1;
            if (unitInfoPanel != null) unitInfoPanel.SetActive(false);
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new TowerSelectedMessage(-1, 0), logger: WorldMessenger.QuietLogger);
        }

        private void RefreshUnitInfo()
        {
            if (unitInfoPanel == null || _game == null || art == null) return;
            if (_inspectMode == 1)
            {
                int tier = _inspectSlot >= 0 ? _game.TierAt(_inspectSlot) : 0;
                if (tier <= 0)
                {
                    _inspectMode = 0;
                    _inspectSlot = -1;
                    unitInfoPanel.SetActive(false);
                    return;
                }
                unitInfoPanel.SetActive(true);
                if (unitInfoPortrait != null) { unitInfoPortrait.sprite = art.Tower(tier); unitInfoPortrait.color = Color.white; }
                if (unitInfoName != null) unitInfoName.text = GameBalance.TowerName(tier) + "  Lv." + tier;
                if (unitInfoSub != null)
                {
                    unitInfoSub.text = GameBalance.TowerDamageTypeLabel(tier);
                    unitInfoSub.color = new Color(1f, 0.88f, 0.36f, 1f);
                }
                var shotDmg = _game.GetTowerShotDamage(tier);
                var dps = GameBalance.TowerDamage(tier, _game.GetLevel(UpgradeId.TowerDamage), _game.Data.HighestBossCleared, _game.TotalDamageMult);
                if (unitInfoStat1Icon != null) unitInfoStat1Icon.sprite = art.IconStatSword;
                if (unitInfoStat1Text != null) unitInfoStat1Text.text = NumberFormat.Format(shotDmg);
                if (unitInfoStat2Icon != null) unitInfoStat2Icon.sprite = art.IconStatSpeed;
                if (unitInfoStat2Text != null) unitInfoStat2Text.text = GameBalance.TowerSpeedLabel(tier);
                if (unitInfoStat3Icon != null) unitInfoStat3Icon.sprite = art.IconStatTarget;
                if (unitInfoStat3Text != null) unitInfoStat3Text.text = GameBalance.TowerRangeLabel(tier);
                if (unitInfoStat4Icon != null) unitInfoStat4Icon.sprite = art.IconStatShield;
                if (unitInfoStat4Text != null) unitInfoStat4Text.text = "ST/giây " + NumberFormat.Format(dps);
            }
            else if (_inspectMode == 2)
            {
                HeroDef hdef = _game.ActiveHeroDef;
                int hlv = _game.HeroLevel;
                bool dead = _game.HeroIsDead;
                unitInfoPanel.SetActive(true);
                // Tuong CHAY ANIM trong khung (dung / tho nhe, doi sang chieu khi dang chet)
                if (unitInfoPortrait != null)
                {
                    int hClip = dead ? 0 : (_game.HeroIsMoving ? 1 : 0);
                    int hStep = Mathf.FloorToInt(Time.unscaledTime * (hClip == 1 ? 18f : 8f));
                    Sprite hf = art.HeroClipFrame((int)_game.SelectedHero, hClip, hStep);
                    if (hf != null) unitInfoPortrait.sprite = hf;
                    unitInfoPortrait.color = dead ? new Color(0.6f, 0.6f, 0.65f, 1f) : Color.white;
                }
                if (unitInfoName != null) unitInfoName.text = hdef.Name + "  Lv." + hlv + "/" + GameBalance.HeroMaxLevel;
                if (unitInfoSub != null)
                {
                    unitInfoSub.text = dead
                        ? ("GỤC - Hồi sinh sau " + Mathf.CeilToInt(_game.HeroRespawnLeft) + "s...")
                        : (hdef.Role + "  -  Hồi chiêu " + Mathf.RoundToInt(_game.HeroSkillCooldown) + "s");
                    unitInfoSub.color = dead ? new Color(1f, 0.45f, 0.42f, 1f) : new Color(0.55f, 1f, 0.72f, 1f);
                }
                if (unitInfoStat1Icon != null) unitInfoStat1Icon.sprite = art.IconHeartSprite;
                if (unitInfoStat1Text != null)
                    unitInfoStat1Text.text = dead ? ("Hồi " + Mathf.CeilToInt(_game.HeroRespawnLeft) + "s") : (Mathf.CeilToInt(_game.HeroCurrentHp) + "/" + Mathf.CeilToInt(_game.HeroMaxHp));
                if (unitInfoStat2Icon != null) unitInfoStat2Icon.sprite = art.IconStatSword;
                // Sát thương = con số thật mỗi đòn (không phải % thưởng); Tốc đánh = số đòn mỗi giây
                if (unitInfoStat2Text != null) unitInfoStat2Text.text = "ST " + NumberFormat.Format(_game.HeroNormalDamage);
                if (unitInfoStat3Icon != null) unitInfoStat3Icon.sprite = art.IconStatSpeed;
                if (unitInfoStat3Text != null) unitInfoStat3Text.text = _game.HeroAttacksPerSecond.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " đòn/giây";
                if (unitInfoStat4Icon != null) unitInfoStat4Icon.sprite = art.IconStatTarget;
                if (unitInfoStat4Text != null) unitInfoStat4Text.text = GameBalance.HeroIsRanged(_game.SelectedHero) ? "ĐÁNH XA" : "CẬN CHIẾN";
            }
            else
            {
                unitInfoPanel.SetActive(false);
            }
        }

        private void Update()
        {
            if (!IsShowing || _game == null) return;
            if (_dirty)
            {
                _dirty = false;
                Refresh();
            }
            UpdateTabStates();
            SkillTargetActive = Arena != null && Arena.SkillTargetMode;
            UpdateSpawnBar();
            UpdateAutoMerge();
            UpdateAdBoost();
            UpdateHeroSkillButton();
            UpdateHeroPortraitAnim(Time.unscaledDeltaTime);
            if (heroPortraitRing != null)
            {
                bool selected = _inspectMode == 2;
                if (heroPortraitRing.gameObject.activeSelf != selected) heroPortraitRing.gameObject.SetActive(selected);
                if (selected)
                {
                    Color rc = heroPortraitRing.color;
                    rc.a = 0.75f + 0.25f * Mathf.Sin(Time.unscaledTime * 6f);
                    heroPortraitRing.color = rc;
                }
            }
            if (_inspectMode == 2) RefreshUnitInfo();
            UpdateStartOverlay(Time.unscaledDeltaTime);
            UpdateMapLoadingOverlay(Time.unscaledDeltaTime);
            UpdateDialogueSpotlight(Time.unscaledDeltaTime);
            UpdateTutorialSpotlight(Time.unscaledDeltaTime);
            UpdateHint(Time.unscaledDeltaTime);
            UpdateMergeIdleHand(Time.unscaledDeltaTime);
            UpdateQuestBadge(Time.unscaledDeltaTime);
            UpdateChestDot();
            StoryBusy = IsAnyStoryOverlayActive();
            CheckSkillUseGuide();
        }

        /// <summary>Ngay khi mo duoc ky nang chu dong dau tien (sau bai huong dan tan thu), Sir Aldric chi nut ky nang va day cach dung.</summary>
        private void CheckSkillUseGuide()
        {
            return;   // da thay bang buoc huong dan DUNG KY NANG trong GuideDirector
            if (_game == null || !_game.HeroUnlocked || _game.IsTutorialActive || GuideMemory.Seen("skill_use_guide")) return;
            if (!_game.IsActiveSkillUnlocked(_game.SelectedHero)) return;
            if (IsAnyStoryOverlayActive()) return;
            if (startOverlay != null && startOverlay.activeSelf) return;
            if (HeroModal.IsOpen) return;   // dang mo bang Tuong: doi dong bang roi moi hien, khong che bang
            if (_game.GuideStep > 0 && _game.GuideStep < GuideDirector.DoneStep) return;   // doi xong chuoi huong dan tiep
            GuideMemory.Mark("skill_use_guide");
            StartDialogue(StoryScript.GetSkillUseGuideDialogue());
        }

        private float _questPoll;
        private int _questClaimable;

        private void OnQuestClicked()
        {
            QuestModal.Show(_game);
        }

        private void OnChestClicked()
        {
            if (_game != null) ShopModal.Show(_game);
        }

        private void RegisterGuideTargets()
        {
            if (tutorialBanner != null) { var tbi = tutorialBanner.GetComponent<Image>(); if (tbi != null && tbi.sprite != null) GuideDirector.PanelSprite = tbi.sprite; }
            GuideDirector.Ensure(_game, art, tutorialText != null ? tutorialText.font : null);
            _game.LockedNotify = msg => ToastActivity.Show(msg);
            GuideDirector.Register("hud.tabRelic", () => RectOf(tabRelicButton));
            GuideDirector.Register("hud.relicBuy0", () => hudRelicBuyButtons != null && hudRelicBuyButtons.Length > 0 ? RectOf(hudRelicBuyButtons[0]) : null);
            GuideDirector.Register("hud.chest", () => RectOf(chestButton));
            GuideDirector.Register("hud.heroButton", () => RectOf(heroButton));
            GuideDirector.Register("hud.skill", () => RectOf(skillButton));
        }

        private void UpdateChestDot()
        {
            if (chestDot == null || _game == null) return;
            bool on = !_game.IsAdChestClaimedToday();
            if (chestDot.activeSelf != on) chestDot.SetActive(on);
            if (on)
            {
                float k = 1f + 0.18f * Mathf.Sin(Time.unscaledTime * 6f);
                chestDot.transform.localScale = new Vector3(k, k, 1f);
            }
        }

        /// <summary>Hoi so nhiem vu cho nhan ~0.4s/lan, bat/tat cham do va nhip nhe cho de thay.</summary>
        private void UpdateQuestBadge(float dt)
        {
            if (questBadge == null) return;
            _questPoll -= dt;
            if (_questPoll <= 0f)
            {
                _questPoll = 0.4f;
                int n = QuestSystem.ClaimableCount(_game);
                if (n != _questClaimable || questBadge.activeSelf != (n > 0))
                {
                    _questClaimable = n;
                    questBadge.SetActive(n > 0);
                    if (questBadgeText != null) questBadgeText.text = n.ToString();
                }
            }
            if (_questClaimable > 0)
            {
                float k = 1f + 0.12f * Mathf.Sin(Time.unscaledTime * 6f);
                questBadge.transform.localScale = new Vector3(k, k, 1f);
            }
        }

        /// <summary>Mac dinh (khong bam gi) = tab NANG CAP mo; tab nao dang mo thi o tab do sang len nhu da bam.</summary>
        private void UpdateTabStates()
        {
            UIManager ui = UIManager.Instance;
            bool heroOpen = HeroModal.IsOpen;
            bool shopOpen = ui != null && ui.IsModalOpen(ShopModal.ResourceKey);
            bool arenaModalOpen = ui != null && (ui.IsModalOpen(ArenaModal.ResourceKey) || ui.IsModalOpen(ArenaBattleModal.ResourceKey));
            bool arenaOpen = arenaModalOpen && !ArenaModal.DungeonOpen;
            bool dungeonOpen = arenaModalOpen && ArenaModal.DungeonOpen;
            bool anyFull = ui != null && ui.IsAnyFullscreenModalOpen;

            // Bang NANG CAP luon mo san o phia sau: bang Tuong (opaque) / popup toan man che len tren, tat di la thay ngay, khong bi trong hay giat.
            if (!_drawerOpen) SetDrawerOpen(true);

            SetTabLook(upgradeToggleButton, _drawerOpen && !anyFull && !heroOpen);
            SetTabLook(heroButton, heroOpen);
            SetTabLook(shopButton, shopOpen);
            SetTabLook(arenaButton, arenaOpen);
            if (dungeonButton != null)
            {
                if (DungeonSystem.IsUnlocked(_game)) SetTabLook(dungeonButton, dungeonOpen);
                else if (dungeonButton.targetGraphic != null) dungeonButton.targetGraphic.color = TabLockedCol;
            }
        }

        private static void SetTabLook(Button b, bool selected)
        {
            if (b == null || b.targetGraphic == null) return;
            b.targetGraphic.color = selected ? TabSelectedCol : TabNormalCol;
            b.transform.localScale = selected ? new Vector3(1f, 1f, 1f) : new Vector3(0.97f, 0.97f, 1f);
        }

        private void UpdateHeroPortraitAnim(float dt)
        {
            if (heroPortraitImage == null || art == null || _game == null) return;
            bool casting = _game.HeroSkillBuffLeft > 0f;
            int hIdx = (int)_game.SelectedHero;
            if (_heroAnimFrame != hIdx)
            {
                _heroAnimFrame = hIdx;
                Sprite sp = art.HeroAvatar(hIdx);
                if (sp != null) heroPortraitImage.sprite = sp;
            }
            if (_game.HeroIsDead)
            {
                heroPortraitImage.color = new Color(0.45f, 0.45f, 0.52f, 0.85f);
            }
            else if (casting)
            {
                _heroAnimT += dt * 7f;
                float pulse = 0.5f + 0.5f * Mathf.Sin(_heroAnimT);
                heroPortraitImage.color = Color.Lerp(Color.white, new Color(1f, 0.94f, 0.65f, 1f), pulse * 0.42f);
            }
            else
            {
                heroPortraitImage.color = Color.white;
            }
        }

        private static readonly Color GoldColor = new Color(1f, 0.85f, 0.2f, 1f);
        private static readonly Color DebtColor = new Color(1f, 0.38f, 0.42f, 1f);
        private static readonly Color SkillReadyColor = new Color(0.95f, 0.56f, 0.10f, 1f);
        private static readonly Color SkillBuffColor = new Color(0.96f, 0.78f, 0.16f, 1f);
        private static readonly Color SkillChargeColor = new Color(0.28f, 0.32f, 0.40f, 0.92f);
        private static readonly Color AutoOnColor = new Color(0.24f, 0.76f, 0.38f, 1f);
        private static readonly Color AutoOffColor = new Color(0.26f, 0.28f, 0.36f, 0.92f);

        private void Refresh()
        {
            bool boss = _game.Mode == GameMode.Boss;
            if (livesText != null) livesText.text = _game.Lives.ToString();
            goldText.text = NumberFormat.Format(_game.Data.Gold);
            goldText.color = _game.Data.Gold.Sign < 0 ? DebtColor : GoldColor;
            if (gemsText != null) gemsText.text = _game.Gems.ToString();
            if (shardsText != null) shardsText.text = _game.Shards.ToString();
            if (profileAvatarImage != null && art != null)
                profileAvatarImage.sprite = art.PlayerAvatar(_game.PlayerAvatarIndex);
            if (profileNameText != null)
                profileNameText.text = _game.PlayerName;
            if (heroPortraitImage != null && art != null)
            {
                _heroAnimFrame = (int)_game.SelectedHero;
                Sprite hs = art.HeroAvatar(_heroAnimFrame);
                if (hs != null) heroPortraitImage.sprite = hs;
            }
            if (heroPortraitLevelText != null)
                heroPortraitLevelText.text = "Lv." + _game.HeroLevel;
            if (heroButtonLabel != null) heroButtonLabel.text = "TƯỚNG";
            RefreshArenaButton();
            RefreshDungeonIcon();
            if (autoSkillLabel != null)
            {
                bool autoOn = _game.AutoSkillEnabled;
                autoSkillLabel.text = autoOn ? "TỰ ĐỘNG\nBẬT" : "TỰ ĐỘNG\nTẮT";
                if (_autoSkillBg != null) _autoSkillBg.color = autoOn ? AutoOnColor : AutoOffColor;
            }
            _skillKey = -1; // cap nhat lai ten skill neu nguoi choi vua doi Tuong!
            MapDef mdef = _game.CurrentMapDef;
            titleText.text = boss
                ? "TRÙM " + _game.BossStage + "/" + _game.MaxBossStage
                : "ĐỢT " + _game.CurrentWave + "/" + GameBalance.WavesPerMap + "  •  " + mdef.Name;
            if (bossButtonLabel != null) bossButtonLabel.text = boss ? "BỎ CHẠY" : "TRÙM";

            if (nextPhaseButton != null)
            {
                bool showNext = !boss && _game.CanAdvancePhase;
                if (nextPhaseButton.gameObject.activeSelf != showNext)
                    nextPhaseButton.gameObject.SetActive(showNext);
                if (showNext && nextPhaseLabel != null)
                    nextPhaseLabel.text = "MÀN TIẾP";
            }

            if (metaButtonLabel != null)
            {
                var pending = _game.PendingMedals;
                metaButtonLabel.text = pending.Sign > 0
                    ? "THƯỞNG +" + NumberFormat.Format(pending)
                    : "HUY CHƯƠNG " + NumberFormat.Format(_game.Medals);
            }
            if (buyModeLabel != null)
            {
                string mode = _game.CurrentBuyMode == BuyMode.X1 ? "x1" : (_game.CurrentBuyMode == BuyMode.X10 ? "x10" : "MAX");
                buyModeLabel.text = "MUA: " + mode;
                if (buyModeButton != null && buyModeButton.targetGraphic != null)   // moi che do 1 mau de nhin la biet dang chon gi
                    buyModeButton.targetGraphic.color = _game.CurrentBuyMode == BuyMode.X1 ? new Color(0.55f, 0.85f, 0.50f, 1f) : (_game.CurrentBuyMode == BuyMode.X10 ? new Color(0.45f, 0.75f, 1f, 1f) : new Color(1f, 0.72f, 0.30f, 1f));
            }
            bool anyAffordable = false;
            for (int r = 0; r < upgradeRows.Length; r++)
            {
                upgradeRows[r].Refresh(_game);
                if (_game.CanBuyUpgrade((UpgradeId)r)) anyAffordable = true;
            }
            UpdateToggleLabel(anyAffordable);
            if (_relicTab) RefreshRelics();
            ApplyFeatureLocks();
            UpdateTutorialBanner();
            RefreshUnitInfo();
        }

        // ---------------- MO KHOA DAN: nut chua mo thi AN HAN (alpha 0, khong bam duoc, giu nguyen cho de khong xe dich bo cuc) ----------------
        private int _lastUnlockLevel = -1;
        private bool _lastUpgradeUnlocked, _lastHeroUnlocked, _lastShopUnlocked, _lastMiscUnlocked;

        private void ApplyFeatureLocks()
        {
            bool up = _game.UpgradeUnlocked, hero = _game.HeroUnlocked, shop = _game.ShopUnlocked, misc = _game.MiscUnlocked;
            if (_lastUnlockLevel >= 0)
            {
                // Chi bao khi vua mo them trong luc dang choi (khong bao luc moi vao game)
                if (up && !_lastUpgradeUnlocked) ToastActivity.Show("MỞ KHÓA: NÂNG CẤP!");
                else if (hero && !_lastHeroUnlocked) ToastActivity.Show(misc && !_lastMiscUnlocked ? "MỞ KHÓA: TƯỚNG, NHIỆM VỤ, RƯƠNG, ĐẤU TRƯỜNG!" : "MỞ KHÓA: TƯỚNG!");
                else if (shop && !_lastShopUnlocked) ToastActivity.Show("MỞ KHÓA: CỬA HÀNG!");
                else if (misc && !_lastMiscUnlocked) ToastActivity.Show("MỞ KHÓA: NHIỆM VỤ, RƯƠNG, ĐẤU TRƯỜNG!");
            }
            _lastUnlockLevel = _game.UnlockLevel;
            _lastUpgradeUnlocked = up; _lastHeroUnlocked = hero; _lastShopUnlocked = shop; _lastMiscUnlocked = misc;

            SetFeatureVisible(upgradeToggleButton, up);
            SetFeatureHidden(heroPortraitButton, hero);
            SetFeatureHidden(skillButton, hero);
            SetFeatureHidden(autoSkillButton, hero);
            SetFeatureVisible(heroButton, hero);
            SetFeatureVisible(shopButton, shop);
            SetFeatureVisible(arenaButton, misc);
            SetFeatureVisible(dungeonButton, misc);
            SetFeatureHidden(questButton, misc);
            SetFeatureHidden(chestButton, misc);   // Ruong mo cung luc voi cac tinh nang sau Man 1 (chuoi huong dan Ruong bat dau luc do)
            SetFeatureHidden(metaButton, misc);
            SetFeatureHidden(bossButton, misc);
            SetFeatureHidden(adBoostButton, misc);
            SetFeatureHidden(diamondPlusButton, shop);
            SetFeatureHidden(purpleGemPlusButton, shop);
            SetFeatureHidden(tabRelicButton, GuideDirector.RelicTabUnlocked);   // tab CO VAT chi mo khi huong dan da nhac toi no (can du tien mua mon dau)
        }

        private static void SetFeatureVisible(Button b, bool visible)
        {
            if (b == null) return;
            // Chua mo: van thay icon nhung bi PHU DEN MO va khong bam duoc (lop phu chan chuot, nut bi interactable = false)
            Transform shade = b.transform.Find(LockShadeName);
            if (visible)
            {
                if (shade != null && shade.gameObject.activeSelf) shade.gameObject.SetActive(false);
                if (!b.interactable) b.interactable = true;
                return;
            }
            if (shade == null)
            {
                var go = new GameObject(LockShadeName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                go.transform.SetParent(b.transform, false);
                var rt = (RectTransform)go.transform;
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                var img = go.GetComponent<Image>();
                var src = b.GetComponent<Image>();
                if (src != null && src.sprite != null) { img.sprite = src.sprite; img.type = src.type; }   // cung hinh dang voi nut
                img.color = new Color(0f, 0f, 0f, 0.68f);
                img.raycastTarget = true;
                shade = go.transform;
            }
            shade.SetAsLastSibling();
            if (!shade.gameObject.activeSelf) shade.gameObject.SetActive(true);
            if (b.interactable) b.interactable = false;
        }

        /// <summary>Nut KHONG nam tren thanh dieu huong: chua mo thi AN HAN khoi man hinh (khong de lai bong den).</summary>
        private static void SetFeatureHidden(Button b, bool visible)
        {
            if (b == null) return;
            var cg = b.GetComponent<CanvasGroup>();
            if (cg == null)
            {
                if (visible) return;
                cg = b.gameObject.AddComponent<CanvasGroup>();
            }
            float a = visible ? 1f : 0f;
            if (cg.alpha != a) cg.alpha = a;
            if (cg.interactable != visible) cg.interactable = visible;
            if (cg.blocksRaycasts != visible) cg.blocksRaycasts = visible;
        }

        private const string LockShadeName = "[LockShade]";

        private void UpdateHeroSkillButton()
        {
            if (skillLabel == null) return;
            bool unlocked = _game.IsActiveSkillUnlocked(_game.SelectedHero);
            int key;
            if (!unlocked)
            {
                key = -7;
            }
            else if (_game.HeroSkillBuffLeft > 0f)
            {
                key = 1000 + Mathf.CeilToInt(_game.HeroSkillBuffLeft);
            }
            else if (_game.HeroSkillReady)
            {
                key = 999;
            }
            else
            {
                key = Mathf.Clamp(Mathf.FloorToInt(_game.HeroSkillCharge * 100f), 0, 99);
            }
            // Nhap nhay phong to nhe khi ky nang san sang
            if (skillButton != null)
            {
                float pulse = key == 999 ? 1f + 0.06f * Mathf.Sin(Time.unscaledTime * 6f) : 1f;
                skillButton.transform.localScale = new Vector3(pulse, pulse, 1f);
            }

            if (key == _skillKey) return;
            _skillKey = key;

            if (skillIconImage != null && art != null)
            {
                Sprite ico = art.SkillIcon((int)_game.SelectedHero);
                if (ico != null) skillIconImage.sprite = ico;
                skillIconImage.color = key == -7 ? new Color(0.45f, 0.45f, 0.5f, 1f) : Color.white;
            }
            if (key == -7)
            {
                skillLabel.text = "KHÓA";
                if (_skillBg != null) _skillBg.color = SkillChargeColor;
                if (skillCooldownFill != null) skillCooldownFill.fillAmount = 1f;
            }
            else if (key >= 1000)
            {
                skillLabel.text = (key - 1000) + "s";
                if (_skillBg != null) _skillBg.color = SkillBuffColor;
                if (skillCooldownFill != null) skillCooldownFill.fillAmount = 0f;
            }
            else if (key == 999)
            {
                skillLabel.text = "SẴN SÀNG";
                if (_skillBg != null) _skillBg.color = SkillReadyColor;
                if (skillCooldownFill != null) skillCooldownFill.fillAmount = 0f;
            }
            else
            {
                skillLabel.text = key + "%";
                if (_skillBg != null) _skillBg.color = SkillChargeColor;
                if (skillCooldownFill != null) skillCooldownFill.fillAmount = 1f - key / 100f;
            }
        }

        private void UpdateTutorialBanner()
        {
            bool blockedByStory = IsAnyStoryOverlayActive();
            bool active = !blockedByStory && _game.IsTutorialActive && _game.Mode == GameMode.Idle;
            if (tutorialOverlay != null && tutorialOverlay.activeSelf != active)
                tutorialOverlay.SetActive(active);
            if (tutorialBanner != null && tutorialBanner.activeSelf != active)
                tutorialBanner.SetActive(active);
            if (!active) return;

            RefreshTutorialTexts();
        }

        private string _tutTitleCache;
        private string _tutBodyCache;

        /// <summary>Neu prefab chua duoc build lai: tao luc chay o dem buoc (ben phai tieu de) va dong goi y vang goc duoi-phai, de khong phu thuoc viec build prefab.</summary>
        private void EnsureTutorialExtras()
        {
            if (tutorialTitleText == null) return;
            if (tutorialStepText == null)
            {
                var go = Instantiate(tutorialTitleText.gameObject, tutorialTitleText.transform.parent);
                go.name = "TutStepCount";
                tutorialStepText = go.GetComponent<Text>();
                _tutTitleCache = null;
                tutorialStepText.alignment = TextAnchor.MiddleRight;
                tutorialStepText.color = new Color(0.84f, 0.86f, 0.92f, 0.85f);
                var r = tutorialStepText.rectTransform;
                var t = tutorialTitleText.rectTransform;
                r.anchorMin = new Vector2(0.70f, t.anchorMin.y); r.anchorMax = new Vector2(0.965f, t.anchorMax.y);
                r.offsetMin = t.offsetMin; r.offsetMax = t.offsetMax;
            }
            if (tutorialHintText == null)
            {
                var go = Instantiate(tutorialTitleText.gameObject, tutorialTitleText.transform.parent);
                go.name = "TutHint";
                tutorialHintText = go.GetComponent<Text>();
                tutorialHintText.alignment = TextAnchor.MiddleRight;
                tutorialHintText.color = new Color(1f, 0.92f, 0.48f, 1f);
                tutorialHintText.fontSize = 20;
                tutorialHintText.text = "CHẠM BẤT KỲ ĐÂU ĐỂ TIẾP TỤC";
                var r = tutorialHintText.rectTransform;
                r.anchorMin = new Vector2(0.30f, 0.02f); r.anchorMax = new Vector2(0.965f, 0.20f);
                r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
                go.SetActive(false);
            }
            var tr = tutorialTitleText.rectTransform;
            if (tr.anchorMax.x > 0.71f) tr.anchorMax = new Vector2(0.70f, tr.anchorMax.y);
        }

        /// <summary>Cap nhat tieu de + noi dung buoc huong dan (chi gan khi doi, de khong tao rac moi khung hinh).</summary>
        private void RefreshTutorialTexts()
        {
            EnsureTutorialExtras();
            if (_game == null || !_game.IsTutorialActive) return;
            int step = _game.TutorialStep;
            bool heroCmd = Arena != null && Arena.HeroCommandMode;
            string title = StoryScript.TutorialTitle(step, _drawerOpen);
            string body = StoryScript.TutorialBody(step, _drawerOpen, heroCmd);
            if (title != _tutTitleCache)
            {
                _tutTitleCache = title;
                string tl = title, tr = string.Empty;
                int sp = title.IndexOf("  \u2022  ");
                if (sp > 0) { tr = title.Substring(0, sp); tl = title.Substring(sp + 5); }
                if (tutorialTitleText != null) tutorialTitleText.text = tl;
                if (tutorialStepText != null) tutorialStepText.text = tr;
            }
            if (body != _tutBodyCache)
            {
                _tutBodyCache = body;
                if (tutorialText != null) tutorialText.text = body;
            }
            if (tutorialActionLabel != null)
                tutorialActionLabel.text = step == MergeGame.TutorialLastStep ? "NHẬN QUÀ" : "Bỏ qua";
            ApplySkipButtonStyle(step == MergeGame.TutorialLastStep);
            bool tapHint = step == 1 && _game.CountTowers() >= 2;
            if (tutorialHintText != null && tutorialHintText.gameObject.activeSelf != tapHint) tutorialHintText.gameObject.SetActive(tapHint);
            if (tutorialText != null) { var br = tutorialText.rectTransform; br.anchorMin = new Vector2(br.anchorMin.x, tapHint ? 0.22f : 0.04f); }
        }

        private float _step1ReadyAt = -1f;
        /// <summary>Buoc 1: du 2 thap -> game dung hinh, CHAM BAT KY DAU de tiep tuc (giong cac loi thoai khac).</summary>
        private void PollStep1TapAnywhere()
        {
            if (_game == null || _game.TutorialStep != 1 || _game.CountTowers() < 2) { _step1ReadyAt = -1f; return; }
            if (_step1ReadyAt < 0f) { _step1ReadyAt = Time.unscaledTime + 0.6f; return; }   // cho 0.6s de khong bam nham
            if (Time.unscaledTime < _step1ReadyAt) return;
            bool tap = (UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame)
                    || (UnityEngine.InputSystem.Touchscreen.current != null && UnityEngine.InputSystem.Touchscreen.current.primaryTouch.press.wasPressedThisFrame);
            if (tap) { _game.AckTutorialStep1(); _step1ReadyAt = -1f; }
        }

        /// <summary>Nut BO QUA dat o GOC TREN-PHAI man hinh (duoi banh rang) de khong bam nham; nut TIEP TUC / NHAN QUA van nam trong hop.</summary>
        private void PlaceSkipTopRight(RectTransform space)
        {
            if (tutorialActionButton == null || _skipBig || space == null) return;
            var rt = (RectTransform)tutorialActionButton.transform;
            Vector2 sz = space.rect.size;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(sz.x * 0.135f, sz.y * 0.035f);
            Vector3 local = new Vector3(space.rect.xMin + sz.x * 0.9175f, space.rect.yMin + sz.y * 0.9225f, 0f);
            rt.position = space.TransformPoint(local);
        }

        public static bool SkillTargetActive;   // dang chon diem tha chieu: huong dan tam an de nguoi choi cham duoc len ban do
        private bool _skipBig = true;
        private bool _skipStyleInit;
        private int _skipStyleFinal = -1;
        private Color _skipBtnColor, _skipLabelColor;
        private int _skipLabelSize;

        /// <summary>
        /// Nut BO QUA: nho, mo, nam goc tren-phai hop huong dan (khong thu hut nguoi choi bam). Buoc cuoi (NHAN QUA) giu nut to, noi bat.
        /// </summary>
        private void ApplySkipButtonStyle(bool finalStep)
        {
            if (tutorialActionButton == null) return;
            int f = finalStep ? 1 : 0;
            _skipBig = finalStep;
            if (_skipStyleFinal == f) return;
            var rt = (RectTransform)tutorialActionButton.transform;
            var img = tutorialActionButton.GetComponent<Image>();
            if (!_skipStyleInit)
            {
                _skipStyleInit = true;
                if (img != null) _skipBtnColor = img.color;
                if (tutorialActionLabel != null) { _skipLabelColor = tutorialActionLabel.color; _skipLabelSize = tutorialActionLabel.fontSize; }
            }
            _skipStyleFinal = f;
            if (finalStep)
            {
                rt.anchorMin = new Vector2(0.75f, 0.14f);
                rt.anchorMax = new Vector2(0.97f, 0.62f);
                if (img != null) img.color = _skipBtnColor;
                if (tutorialActionLabel != null) { tutorialActionLabel.color = _skipLabelColor; tutorialActionLabel.fontSize = _skipLabelSize; }
            }
            else
            {
                rt.anchorMin = new Vector2(0.85f, 0.76f);
                rt.anchorMax = new Vector2(0.985f, 0.97f);
                if (img != null) img.color = new Color(0.35f, 0.36f, 0.40f, 0.55f);
                if (tutorialActionLabel != null)
                {
                    tutorialActionLabel.color = new Color(1f, 1f, 1f, 0.6f);
                    tutorialActionLabel.fontSize = Mathf.Max(14, _skipLabelSize - 8);
                }
            }
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            // Chu rong ra khi nut nho (khong con nut to chiem ben phai)
            if (tutorialText != null)
            {
                var tr = tutorialText.rectTransform;
                tr.anchorMax = new Vector2(finalStep ? 0.73f : 0.965f, tr.anchorMax.y);
            }
            if (tutorialTitleText != null)
            {
                var tt = tutorialTitleText.rectTransform;
                tt.anchorMax = new Vector2(0.70f, tt.anchorMax.y);
            }
        }


        // ---------------- Man 1: lau khong ghep -> ngon tay luot tu thap nay sang thap kia (giong buoc 2 cua huong dan) ----------------
        private RectTransform _idleHand;     // ban sao cua ngon tay huong dan (cung hinh, cung kich thuoc), nam o lop goi y
        private bool _idleHandOn;
        private float _idleHandAge;
        private float _idleHandWait;
        private int _idleHandA = -1, _idleHandB = -1;
        private string _idleHandWhy = "?";

        private void UpdateMergeIdleHand(float dt)
        {
            const float WaitSeconds = 1.2f;
            int a = -1, b = -1;
            string why = null;
            if (_game == null || tutHand == null || hintBanner == null || Arena == null) why = "thieu tham chieu (tutHand/hintBanner/Arena)";
            else if (_game.Data.CurrentMap != 1) why = "khong phai Man 1 (map=" + _game.Data.CurrentMap + ")";
            else if (_game.Mode != GameMode.Idle) why = "Mode != Idle";
            else if (_game.IsTutorialActive) why = "dang huong dan buoc " + _game.TutorialStep;
            else if (_hintKey.Length != 0) why = "dang co goi y '" + _hintKey + "'";
            else if (IsAnyStoryOverlayActive()) why = "dang co overlay cot truyen/loading";
            else if (UIManager.HasInstance && UIManager.Instance.IsAnyModalOpen) why = "dang mo modal";
            else if (_game.DraggingSlot >= 0) why = "dang keo thap";
            else if (!_game.FindMergeablePair(out a, out b)) why = "chua co 2 thap cung cap";
            if (why != _idleHandWhy) { _idleHandWhy = why; Debug.Log("[IdleHand] " + (why ?? "DU DIEU KIEN -> cho " + WaitSeconds + "s roi hien tay")); }
            bool can = why == null;
            if (!can)
            {
                _idleHandWait = 0f;
                SetIdleHand(false);
                return;
            }
            if (a != _idleHandA || b != _idleHandB) { _idleHandA = a; _idleHandB = b; _idleHandWait = 0f; SetIdleHand(false); }
            _idleHandWait += Mathf.Min(dt, 0.1f);
            if (_idleHandWait < WaitSeconds) return;

            RectTransform space = (RectTransform)hintBanner.parent;
            Vector4 va, vb;
            if (!NormRect(space, Arena.SlotRect(a), out va) || !NormRect(space, Arena.SlotRect(b), out vb)) { SetIdleHand(false); return; }
            if (_idleHand == null)
            {
                var go = Object.Instantiate(tutHand.gameObject, space);
                go.name = "IdleMergeHand";
                _idleHand = (RectTransform)go.transform;
            }
            if (!_idleHandOn) { _idleHandOn = true; _idleHandAge = 0f; }
            _idleHandAge += Mathf.Min(dt, 0.1f);
            _idleHand.SetAsLastSibling();
            if (!_idleHand.gameObject.activeSelf) _idleHand.gameObject.SetActive(true);
            Vector2 tip = new Vector2(HandTipOffsetX(_idleHand), HandTipOffsetY(_idleHand));
            float cyc = (_idleHandAge * 0.72f) % 1f;
            float moveT = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((cyc - 0.12f) / 0.66f));
            Vector2 p = Vector2.Lerp(RectCenter(va), RectCenter(vb), moveT);
            _idleHand.anchorMin = p;
            _idleHand.anchorMax = p;
            _idleHand.anchoredPosition = tip;
            float press = (cyc >= 0.10f && cyc <= 0.82f) ? 0.88f : 1.05f;
            _idleHand.localScale = new Vector3(press, press, 1f);
        }

        private void SetIdleHand(bool on)
        {
            _idleHandOn = on;
            if (!on && _idleHand != null && _idleHand.gameObject.activeSelf) _idleHand.gameObject.SetActive(false);
        }

        /// <summary>
        /// Khoet sang dung khu vuc can thao tac (4 tam Dim xung quanh + khung vien vang nhap nhay)
        /// va di chuyen ngon tay tro (Tap-Tap hoac Keo-Tha tu O A -> O B) cho bo cuc Man Hinh Ngang 1920x1080.
        /// </summary>
        private void UpdateTutorialSpotlight(float dt)
        {
            if (_game != null && (tutorialOverlay == null || !tutorialOverlay.activeSelf)) _game.TutorialFreeze = false;
            if (tutorialOverlay == null || !tutorialOverlay.activeSelf) return;
            _tutAnimTime += Mathf.Min(dt, 0.1f);
            if (_relicTab) SetDrawerTab(false);   // huong dan chi nhac toi hang NANG CAP: dang o tab CO VAT thi tro ve tab NANG CAP

            // Buoc 6-7: dang mo bang TUONG (huong dan Tuong chay rieng) -> an hop huong dan tan thu, tranh nhan qua som
            {
                bool suppress = _game.TutorialStep >= 6 && AldricGuideOverlay.AnyActive;   // chi an trong luc huong dan Tuong dang chay
                if (tutorialBannerRect != null && tutorialBannerRect.gameObject.activeSelf == suppress)
                    tutorialBannerRect.gameObject.SetActive(!suppress);
                if (suppress)
                {
                    ClearSpotlight(tutDimTop, tutDimBottom, tutDimLeft, tutDimRight, tutHighlight, tutHand);
                    _game.TutorialFreeze = false;
                    return;
                }
            }

            // DUNG HINH game luc cho nguoi choi bam: moi buoc tru buoc 1 (cho thap sinh) va buoc 4 sau khi da chon Tuong (Tuong phai chay)
            {
                int fs = _game.TutorialStep;
                bool heroCmdNow = Arena != null && Arena.HeroCommandMode;
                int pa, pb;
                bool needPairButNone = fs == 2 && !_game.FindMergeablePair(out pa, out pb);   // chua co cap de ghep: de thap con sinh
                _game.TutorialFreeze = (fs >= 2 && !(fs == 4 && heroCmdNow) && !needPairButNone) || (fs == 1 && _game.CountTowers() >= 2);   // buoc 1: du 2 thap thi dung hinh cho nguoi choi bam TIEP TUC
            }

            RectTransform space = (RectTransform)tutorialOverlay.transform;
            int step = _game.TutorialStep;   // (dung chung cho vi tri hop huong dan o duoi)
            RefreshTutorialTexts();
            PlaceSkipTopRight(space);
            PollStep1TapAnywhere();

            // Toa do 0..1 trong khong gian lop huong dan, TINH TU CAC NUT THAT tren man hinh (khong con go cung)
            Vector4 hl = Vector4.zero;          // khung sang: minX, minY, maxX, maxY
            Vector2 handTarget = Vector2.zero;  // diem dau ngon tay chi vao
            bool drag = false;
            Vector2 dragFrom = Vector2.zero;
            Vector2 dragTo = Vector2.zero;
            bool ok = false;

            switch (step)
            {
                case 1:
                    // Buoc 1: khoanh sang 2 THANH (sinh thap + tu ghep) de nguoi choi tap trung nhin dem nguoc; khong co ngon tay
                    ok = ResolveFocus(GuideFocusTarget.SpawnMergeBar, space, out hl);
                    bool useBoard = !ok;
                    for (int si = 0; si < GameBalance.TotalSlots && useBoard && Arena != null; si++)   // du phong: khoanh ban co
                    {
                        Vector4 vs1;
                        if (!NormRect(space, Arena.SlotRect(si), out vs1)) continue;
                        hl = ok ? UnionRect(hl, vs1) : vs1;
                        ok = true;
                    }
                    break;
                case 2:
                {
                    int slotA, slotB;
                    if (_game.FindMergeablePair(out slotA, out slotB) && Arena != null)
                    {
                        Vector4 va, vb;
                        if (NormRect(space, Arena.SlotRect(slotA), out va) && NormRect(space, Arena.SlotRect(slotB), out vb))
                        {
                            hl = UnionRect(va, vb);
                            dragFrom = RectCenter(va);
                            dragTo = RectCenter(vb);
                            drag = true;
                            ok = true;
                        }
                    }
                    if (!ok)
                    {
                        // Chua co cap trung cap: khoanh vung cac o dat, cho thap tu sinh them
                        for (int si = 0; si < GameBalance.TotalSlots && Arena != null; si++)
                        {
                            Vector4 vs;
                            if (!NormRect(space, Arena.SlotRect(si), out vs)) continue;
                            hl = ok ? UnionRect(hl, vs) : vs;
                            ok = true;
                        }
                        if (ok) handTarget = RectCenter(hl);
                    }
                    break;
                }
                case 3:
                    if (!_drawerOpen)
                    {
                        ok = ResolveFocus(GuideFocusTarget.UpdateButton, space, out hl);
                        if (ok) handTarget = RectCenter(hl);
                    }
                    else
                    {
                        int row = (int)UpgradeId.AutoMerge;   // buoc 3: ep nang cap TU DONG GHEP truoc
                        if (_game.GetLevel(UpgradeId.AutoMerge) >= GameBalance.UpgradeMaxLevel(UpgradeId.AutoMerge))
                        {
                            row = 0;
                            for (int i = 0; i < upgradeRows.Length; i++)
                                if (_game.CanBuyUpgrade((UpgradeId)i)) { row = i; break; }
                        }
                        if (row < upgradeRows.Length && upgradeRows[row] != null
                            && NormRect(space, upgradeRows[row].transform as RectTransform, out hl))
                        {
                            ok = true;
                            // Nut MUA nam o ben phai hang
                            handTarget = new Vector2(hl.x + (hl.z - hl.x) * 0.84f, (hl.y + hl.w) * 0.5f);
                        }
                    }
                    break;
                case 4:
                    if (Arena != null && Arena.HeroCommandMode)
                    {
                        // Da chon Tuong: tay CHI vao vi tri tren con duong va cham-cham tai cho (khong keo-tha, tranh nguoi choi hieu nham la phai keo)
                        hl = new Vector4(0.36f, 0.40f, 0.64f, 0.58f);
                        handTarget = new Vector2(0.50f, 0.49f);
                        ok = true;
                    }
                    else
                    {
                        ok = ResolveFocus(GuideFocusTarget.HeroPortrait, space, out hl);
                        if (ok) handTarget = RectCenter(hl);
                    }
                    break;
                case 5:
                    ok = ResolveFocus(GuideFocusTarget.AutoButton, space, out hl);
                    if (ok) handTarget = RectCenter(hl);
                    break;
                case 6:
                    ok = ResolveFocus(GuideFocusTarget.HeroButton, space, out hl);
                    if (ok) handTarget = RectCenter(hl);
                    break;
                case 7:
                    // Buoc 7: chi vao tab CUA HANG
                    ok = ResolveFocus(GuideFocusTarget.ShopButton, space, out hl);
                    if (ok) handTarget = RectCenter(hl);
                    break;
                default:
                    // Buoc 8: cham dung nut NHAN QUA nam trong hop huong dan (khong chi nham tab Cua hang)
                    ok = tutorialActionButton != null && NormRect(space, tutorialActionButton.transform as RectTransform, out hl);
                    if (ok) handTarget = RectCenter(hl);
                    break;
            }

            if (!ok && step == 1)
            {
                // Buoc 1: TOI ca man hinh + bao nguoi choi cho thap tu moc (chan bam linh tinh)
                SetAnchors(tutDimTop, 0f, 0f, 1f, 1f);
                SetAnchors(tutDimBottom, 0f, 0f, 0f, 0f);
                SetAnchors(tutDimLeft, 0f, 0f, 0f, 0f);
                SetAnchors(tutDimRight, 0f, 0f, 0f, 0f);
                if (tutHighlight != null) tutHighlight.gameObject.SetActive(false);
                if (tutHand != null) tutHand.gameObject.SetActive(false);
                if (tutorialBannerRect != null) SetAnchors(tutorialBannerRect, 0.06f, 0.44f, 0.94f, 0.565f);
                return;
            }
            if (!ok)
            {
                // Chua tim thay muc tieu (vd bang dang mo): bo lam toi, an khung va ngon tay
                ClearSpotlight(tutDimTop, tutDimBottom, tutDimLeft, tutDimRight, tutHighlight, tutHand);
                return;
            }
            if (tutHighlight != null && !tutHighlight.gameObject.activeSelf) tutHighlight.gameObject.SetActive(true);
            if (tutHand != null && tutHand.gameObject.activeSelf != (step != 1)) tutHand.gameObject.SetActive(step != 1);   // buoc 1 khong co ngon tay (dung gan 2 nhanh nguoc nhau -> nhap nhay)

            hl = PadRect(hl, 0.004f, 0.008f);
            float hx0 = hl.x, hy0 = hl.y, hx1 = hl.z, hy1 = hl.w;

            // 4 tam man toi xung quanh lo sang
            SetAnchors(tutDimTop, 0f, hy1, 1f, 1f);
            SetAnchors(tutDimBottom, 0f, 0f, 1f, hy0);
            SetAnchors(tutDimLeft, 0f, hy0, hx0, hy1);
            SetAnchors(tutDimRight, hx1, hy0, 1f, hy1);

            if (tutHighlight != null)
            {
                SetAnchors(tutHighlight, hx0, hy0, hx1, hy1);
                if (tutHighlightImage != null)
                {
                    float pulse = 0.65f + 0.35f * Mathf.Sin(_tutAnimTime * 7f);
                    tutHighlightImage.color = new Color(1f, 0.88f, 0.22f, pulse);
                }
            }

            // Hop huong dan nam o nua doi dien muc tieu de khong che
            if (tutorialBannerRect != null)
            {
                // Hop chu nam SAT muc tieu (ngay duoi neu muc tieu o nua tren, ngay tren neu o nua duoi) de nguoi choi khong phai lia mat 2 phia
                const float bw = 0.88f, bh = 0.125f;
                float cx = (hx0 + hx1) * 0.5f;
                float cy = (hy0 + hy1) * 0.5f;
                float bx0 = Mathf.Clamp(cx - bw * 0.5f, 0.02f, 0.98f - bw);
                float by0;
                if (cy >= 0.5f) by0 = hy0 - 0.080f - bh;      // duoi muc tieu (chua cho ngon tay o duoi)
                else by0 = hy1 + 0.014f;                      // tren muc tieu
                by0 = Mathf.Clamp(by0, 0.015f, 0.985f - bh);
                if (step == MergeGame.TutorialLastStep)
                    SetAnchors(tutorialBannerRect, 0.06f, 0.40f, 0.94f, 0.40f + bh);   // buoc cuoi: hop o giua man hinh, nut NHAN QUA nam trong hop
                else
                    SetAnchors(tutorialBannerRect, bx0, by0, bx0 + bw, by0 + bh);
            }

            // Ngon tay: DAU NGON TRO nam o goc tren-trai cua anh -> dich tay xuong phai de dau ngon dung vao muc tieu
            if (tutHand != null && step != 1)
            {
                Vector2 tipOffset = new Vector2(HandTipOffsetX(tutHand), HandTipOffsetY(tutHand));
                if (drag)
                {
                    float cyc = (_tutAnimTime * 0.72f) % 1f;
                    float moveT = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((cyc - 0.12f) / 0.66f));
                    Vector2 p = Vector2.Lerp(dragFrom, dragTo, moveT);
                    tutHand.anchorMin = p;
                    tutHand.anchorMax = p;
                    tutHand.anchoredPosition = tipOffset;
                    float press = (cyc >= 0.10f && cyc <= 0.82f) ? 0.88f : 1.05f;
                    tutHand.localScale = new Vector3(press, press, 1f);
                }
                else
                {
                    float tap = Mathf.Abs(Mathf.Sin(_tutAnimTime * 5.2f));
                    tutHand.anchorMin = handTarget;
                    tutHand.anchorMax = handTarget;
                    tutHand.anchoredPosition = tipOffset + new Vector2(0f, -tap * 16f);
                    float s = 0.94f + 0.10f * tap;
                    tutHand.localScale = new Vector3(s, s, 1f);
                }
            }
        }

        // =====================================================================
        // GOI Y CUA TUONG hien len dau man hinh (khong chan thao tac):
        //  - Thua (het mang, quay lai Dot 1): nhac nang cap them
        //  - Man 2: O MAT TROI x2 toc danh -> keo thap manh nhat vao
        //  - Man 3: thap bi dong bang -> cham de pha bang
        //  - Man 5: thap qua nhiet -> cham de tuoi nuoc
        // =====================================================================
        private float _hintLeft;
        private float _hintAge;
        private string _hintKey = string.Empty;
        private string _hintDoneKey = string.Empty;
        private int _hintSlot = -1;
        private int _hintFromSlot = -1;
        private RectTransform _hintButtonTarget;
        private readonly Dictionary<int, int> _slotHintShown = new Dictionary<int, int>();
        private float _slotHintNext;
        private int _defeatCount;
        private int _solarHintCount;
        private int _solarHintMap = -1;

        private void ShowHint(string key, string text, float seconds, int slot, int fromSlot, RectTransform buttonTarget)
        {
            if (hintBanner == null) return;
            _hintKey = key;
            _hintLeft = seconds;
            _hintAge = 0f;
            _hintSlot = slot;
            _hintFromSlot = fromSlot;
            _hintButtonTarget = buttonTarget;
            if (hintText != null) hintText.text = text;
            if (hintAvatar != null && art != null && _game != null)
                hintAvatar.sprite = art.HeroAvatar((int)_game.SelectedHero);
            if (!hintBanner.gameObject.activeSelf) hintBanner.gameObject.SetActive(true);
        }

        private void HideHint()
        {
            _hintLeft = 0f;
            _hintKey = string.Empty;
            _hintSlot = -1;
            _hintFromSlot = -1;
            _hintButtonTarget = null;
            if (hintBanner != null && hintBanner.gameObject.activeSelf) hintBanner.gameObject.SetActive(false);
            if (hintHand != null && hintHand.gameObject.activeSelf) hintHand.gameObject.SetActive(false);
            if (hintFrame != null && hintFrame.gameObject.activeSelf) hintFrame.gameObject.SetActive(false);
        }

        private void OnHintDismiss()
        {
            _hintDoneKey = _hintKey;
            HideHint();
        }

        private void OnWaveAutoRestartHint(WaveAutoRestartMessage msg)
        {
            if (_game == null || hintBanner == null) return;
            if (GuideMemory.Seen("hint_defeat")) return;   // nhac nang cap khi thua chi 1 lan
            GuideMemory.Mark("hint_defeat");
            bool canAfford = false;
            for (int i = 0; i < upgradeRows.Length; i++)
            {
                if (_game.CanBuyUpgrade((UpgradeId)i)) { canAfford = true; break; }
            }
            ShowHint("defeat" + (++_defeatCount), StoryScript.DefeatHint(canAfford, _defeatCount), 9f, -1, -1, RectOf(upgradeToggleButton));
        }

        private int BestTowerSlot()
        {
            int best = -1, bestTier = 0;
            for (int i = 0; i < _game.Data.UnlockedSlots; i++)
            {
                int t = _game.TierAt(i);
                if (t > bestTier) { bestTier = t; best = i; }
            }
            return best;
        }

        private void UpdateHint(float dt)
        {
            if (hintBanner == null || _game == null) return;

            // Buoc 1-3 cua huong dan dang chi tay vao viec khac -> tam khong chen goi y; tu buoc 4 tro di van nhac mo o
            bool blocked = IsAnyStoryOverlayActive() || (_game.IsTutorialActive && _game.TutorialStep < 4) || _game.Mode != GameMode.Idle
                || (UIManager.HasInstance && UIManager.Instance.IsAnyModalOpen);
            if (blocked)
            {
                if (_hintKey.Length > 0) HideHint();
                return;
            }

            bool defeatActive = _hintKey.StartsWith("defeat");
            if (!defeatActive)
            {
                // Tim goi y theo co che cua man hien tai
                string wantKey = null, wantText = null;
                int slot = -1, from = -1;
                float dur = 7f;
                RectTransform btnTarget = null;
                int map = _game.CurrentMap;
                int n = _game.Data.UnlockedSlots;

                // Ban day tháp ma van chua nang cap TU GHEP: chi vao nut NANG CAP (hoac dong TU GHEP neu bang da mo)
                if (_game.BoardFull && _game.GetLevel(UpgradeId.AutoMerge) <= 0)
                {
                    wantKey = "auto:0";
                    wantText = "Bàn đầy tháp! Mua TỰ GHÉP ở NÂNG CẤP để tháp tự ghép.";
                    dur = 14f;
                    int ai = (int)UpgradeId.AutoMerge;
                    btnTarget = _drawerOpen && upgradeRows != null && ai < upgradeRows.Length && upgradeRows[ai] != null
                        ? upgradeRows[ai].transform as RectTransform
                        : RectOf(upgradeToggleButton);
                }
                if (_game.HasIceFreezeMechanic)
                {
                    for (int i = 0; i < n; i++)
                    {
                        if (_game.FreezeHitsAt(i) > 0) { wantKey = "ice:" + i; wantText = StoryScript.HintIce; slot = i; break; }
                    }
                }
                else if (_game.HasOverheatMechanic)
                {
                    for (int i = 0; i < n; i++)
                    {
                        if (_game.IsOverheatedAt(i)) { wantKey = "heat:" + i; wantText = StoryScript.HintHeat; slot = i; break; }
                    }
                }
                else if (_game.HasPowerTileMechanic)
                {
                    int ps = _game.PowerSlot;
                    int best = BestTowerSlot();
                    if (ps >= 0 && best >= 0 && best != ps && _game.TierAt(best) > _game.TierAt(ps))
                    {
                        wantKey = "solar:" + ps;
                        wantText = StoryScript.HintSolar;
                        slot = ps;
                        from = best;
                        dur = 9f;
                    }
                }

                // Ban day thap (khong con cap de ghep) hoac thap dat cap toi da: nhac mo them o moi (chi LAN DAU moi o)
                int shownCount;
                _slotHintShown.TryGetValue(n, out shownCount);
                if (wantKey == null && n < GameBalance.MapSlotCount(map) && shownCount < 3 && Time.unscaledTime >= _slotHintNext)
                {
                    int pa, pb;
                    bool canMerge = _game.FindMergeablePair(out pa, out pb);
                    int topSlot = BestTowerSlot();
                    bool maxed = topSlot >= 0 && _game.TierAt(topSlot) >= GameBalance.MaxTier;
                    // Bat ky luc nao BAN DAY (ke ca con cap ghep duoc) hoac thap max cap: chi cho nguoi choi mo o moi
                    if (_game.BoardFull || maxed)
                    {
                        wantKey = "slot:" + n;
                        wantText = StoryScript.HintNewSlot(NumberFormat.Format(GameBalance.SlotUnlockCost(n)), maxed, canMerge);
                        slot = n;
                        dur = 12f;
                    }
                }

                if (wantKey == null)
                {
                    // Dieu kien da het (vd da pha bang): tat goi y va cho phep hien lai o lan sau
                    if (_hintKey.Length > 0) HideHint();
                    _hintDoneKey = string.Empty;
                    return;
                }
                if (wantKey != _hintKey)
                {
                    if (wantKey == _hintDoneKey) return;      // da nhac roi, khong nhac lai
                    // Moi LOAI goi y (bang/lua/mat troi/mo o) chi nhac DUNG 1 LAN trong ca doi game
                    string hintCat = "hint_" + wantKey.Substring(0, wantKey.IndexOf(':'));
                    if (GuideMemory.Seen(hintCat)) return;
                    GuideMemory.Mark(hintCat);
                    if (wantKey.StartsWith("solar"))
                    {
                        if (_solarHintMap != map) { _solarHintMap = map; _solarHintCount = 0; }
                        if (_solarHintCount >= 4) return;     // chi nhac 4 lan moi lan vao man, tranh phien
                        _solarHintCount++;
                    }
                    if (wantKey.StartsWith("slot:"))
                    {
                        int c0;
                        _slotHintShown.TryGetValue(n, out c0);
                        _slotHintShown[n] = c0 + 1;
                        _slotHintNext = Time.unscaledTime + 40f;   // moi lan cach nhau it nhat 40s, toi da 3 lan cho moi o
                    }
                    ShowHint(wantKey, wantText, dur, slot, from, btnTarget);
                }
            }

            if (_hintKey.Length == 0) return;

            _hintAge += Mathf.Min(dt, 0.1f);
            _hintLeft -= dt;
            if (_hintLeft <= 0f)
            {
                _hintDoneKey = _hintKey;
                HideHint();
                return;
            }

            // BONG BONG THOAI nho ngay tren dau Tuong (bat len nhe), tu dich xuong duoi neu Tuong sat mep tren
            float e = Mathf.Clamp01(_hintAge / 0.25f);
            e = 1f - (1f - e) * (1f - e);
            RectTransform space = (RectTransform)hintBanner.parent;
            Vector4 hr;
            if (Arena != null && NormRect(space, Arena.HeroRect, out hr))
            {
                const float bw = 0.44f, bh = 0.072f;   // bong bong vua chu, chu to, it nen den thua
                float cx = Mathf.Clamp((hr.x + hr.z) * 0.5f, 0.02f + bw * 0.5f, 0.98f - bw * 0.5f);
                float y0 = hr.w + 0.008f;
                if (y0 + bh > 0.985f) y0 = Mathf.Max(0.01f, hr.y - 0.008f - bh);
                SetAnchors(hintBanner, cx - bw * 0.5f, y0, cx + bw * 0.5f, y0 + bh);
            }
            hintBanner.localScale = Vector3.one * (0.55f + 0.45f * e);

            // Khung sang + ngon tay chi vao muc tieu (o dat thap hoac nut)
            RectTransform target = _hintSlot >= 0 && Arena != null ? Arena.SlotRect(_hintSlot) : _hintButtonTarget;
            Vector4 r;
            if (target != null && NormRect(space, target, out r))
            {
                Vector4 pr = PadRect(r, 0.003f, 0.006f);
                if (hintFrame != null)
                {
                    if (!hintFrame.gameObject.activeSelf) hintFrame.gameObject.SetActive(true);
                    SetAnchors(hintFrame, pr.x, pr.y, pr.z, pr.w);
                    if (hintFrameImage != null)
                        hintFrameImage.color = new Color(1f, 0.88f, 0.22f, 0.55f + 0.45f * Mathf.Sin(_hintAge * 7f));
                }
                if (hintHand != null)
                {
                    if (!hintHand.gameObject.activeSelf) hintHand.gameObject.SetActive(true);
                    Vector2 tip = new Vector2(HandTipOffsetX(hintHand), HandTipOffsetY(hintHand));
                    Vector4 fr;
                    if (_hintFromSlot >= 0 && Arena != null && NormRect(space, Arena.SlotRect(_hintFromSlot), out fr))
                    {
                        // Keo tha tu thap manh nhat sang o dich
                        float cyc = (_hintAge * 0.7f) % 1f;
                        float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((cyc - 0.12f) / 0.66f));
                        Vector2 p = Vector2.Lerp(RectCenter(fr), RectCenter(r), t);
                        hintHand.anchorMin = p;
                        hintHand.anchorMax = p;
                        hintHand.anchoredPosition = tip;
                        float press = (cyc >= 0.10f && cyc <= 0.82f) ? 0.88f : 1.05f;
                        hintHand.localScale = new Vector3(press, press, 1f);
                    }
                    else
                    {
                        float tap = Mathf.Abs(Mathf.Sin(_hintAge * 5.2f));
                        Vector2 c = RectCenter(r);
                        hintHand.anchorMin = c;
                        hintHand.anchorMax = c;
                        hintHand.anchoredPosition = tip + new Vector2(0f, -tap * 14f);
                        float s = 0.94f + 0.10f * tap;
                        hintHand.localScale = new Vector3(s, s, 1f);
                    }
                }
            }
            else
            {
                if (hintFrame != null && hintFrame.gameObject.activeSelf) hintFrame.gameObject.SetActive(false);
                if (hintHand != null && hintHand.gameObject.activeSelf) hintHand.gameObject.SetActive(false);
            }
        }

        // ---------------- Toa do muc tieu huong dan (lay tu nut that) ----------------
        private ArenaView _arenaView;
        private ArenaView Arena
        {
            get
            {
                if (_arenaView == null) _arenaView = Object.FindFirstObjectByType<ArenaView>(FindObjectsInactive.Include);
                return _arenaView;
            }
        }

        // Dau ngon tro nam o ~12% chieu rong va dinh anh -> dich tay de dau ngon trung diem muc tieu
        private static float HandTipOffsetX(RectTransform hand) { return hand.rect.width * 0.38f; }
        private static float HandTipOffsetY(RectTransform hand) { return -hand.rect.height * 0.5f; }

        private static RectTransform RectOf(Component c)
        {
            return c != null ? c.transform as RectTransform : null;
        }

        /// <summary>Doi khung cua target sang toa do 0..1 trong khong gian cua `space`.</summary>
        private static bool NormRect(RectTransform space, RectTransform target, out Vector4 r)
        {
            r = Vector4.zero;
            if (space == null || target == null || !target.gameObject.activeInHierarchy) return false;
            Rect sp = space.rect;
            if (sp.width < 1f || sp.height < 1f) return false;
            var corners = new Vector3[4];
            target.GetWorldCorners(corners);
            float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            for (int i = 0; i < 4; i++)
            {
                Vector3 lp = space.InverseTransformPoint(corners[i]);
                float nx = (lp.x - sp.xMin) / sp.width;
                float ny = (lp.y - sp.yMin) / sp.height;
                minX = Mathf.Min(minX, nx); maxX = Mathf.Max(maxX, nx);
                minY = Mathf.Min(minY, ny); maxY = Mathf.Max(maxY, ny);
            }
            r = new Vector4(minX, minY, maxX, maxY);
            return true;
        }

        private static Vector4 UnionRect(Vector4 a, Vector4 b)
        {
            return new Vector4(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.z, b.z), Mathf.Max(a.w, b.w));
        }

        private static Vector4 PadRect(Vector4 r, float px, float py)
        {
            return new Vector4(Mathf.Clamp01(r.x - px), Mathf.Clamp01(r.y - py), Mathf.Clamp01(r.z + px), Mathf.Clamp01(r.w + py));
        }

        private static Vector2 RectCenter(Vector4 r)
        {
            return new Vector2((r.x + r.z) * 0.5f, (r.y + r.w) * 0.5f);
        }

        private static void ClearSpotlight(RectTransform dimT, RectTransform dimB, RectTransform dimL, RectTransform dimR,
            RectTransform highlight, RectTransform hand)
        {
            SetAnchors(dimT, 0f, 0f, 0f, 0f);
            SetAnchors(dimB, 0f, 0f, 0f, 0f);
            SetAnchors(dimL, 0f, 0f, 0f, 0f);
            SetAnchors(dimR, 0f, 0f, 0f, 0f);
            if (highlight != null) highlight.gameObject.SetActive(false);
            if (hand != null) hand.gameObject.SetActive(false);
        }

        /// <summary>Khung can khoet sang cho 1 muc tieu huong dan, lay tu RectTransform that cua nut.</summary>
        private bool ResolveFocus(GuideFocusTarget focus, RectTransform space, out Vector4 r)
        {
            r = Vector4.zero;
            Vector4 a, b;
            switch (focus)
            {
                case GuideFocusTarget.HeroPortrait:
                    return NormRect(space, RectOf(heroPortraitButton), out r);
                case GuideFocusTarget.SkillButtons:
                    return NormRect(space, RectOf(skillButton), out r);   // CHI nut ky nang
                case GuideFocusTarget.AutoButton:
                    return NormRect(space, RectOf(autoSkillButton), out r);   // CHI nut tu dong
                case GuideFocusTarget.UpdateButton:
                    return NormRect(space, RectOf(upgradeToggleButton), out r);
                case GuideFocusTarget.HeroButton:
                    return NormRect(space, RectOf(heroButton), out r);
                case GuideFocusTarget.ShopButton:
                    return NormRect(space, RectOf(shopButton), out r);
                case GuideFocusTarget.SpawnMergeBar:
                    if (NormRect(space, spawnText != null ? spawnText.rectTransform : null, out a))
                    {
                        r = NormRect(space, autoText != null ? autoText.rectTransform : null, out b) ? UnionRect(a, b) : a;
                        return true;
                    }
                    return false;
                case GuideFocusTarget.WaveInfo:
                {
                    Vector4 w1 = Vector4.zero, w2 = Vector4.zero;
                    bool h1 = NormRect(space, titleText != null ? titleText.rectTransform : null, out w1);
                    RectTransform lp = livesText != null ? livesText.transform.parent as RectTransform : null;
                    bool h2 = NormRect(space, lp, out w2);
                    if (!h1 && !h2) return false;
                    r = h1 && h2 ? UnionRect(w1, w2) : (h1 ? w1 : w2);
                    return true;
                }
                case GuideFocusTarget.MapCenter:
                    r = new Vector4(0.10f, 0.45f, 0.90f, 0.88f);
                    return true;
            }
            return false;
        }

        private static void SetAnchors(RectTransform rt, float minX, float minY, float maxX, float maxY)
        {
            if (rt == null) return;
            rt.anchorMin = new Vector2(minX, minY);
            rt.anchorMax = new Vector2(maxX, maxY);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private void UpdateAdBoost()
        {
            if (adBoostLabel == null) return;
            int secs = Mathf.CeilToInt(_game.AdBoostTimeLeft);
            if (secs == _adKey) return;
            _adKey = secs;
            adBoostLabel.text = secs > 0 ? secs + "s" : "x2";
        }

        private void SetDrawerTab(bool relic)
        {
            _relicTab = relic;
            RelicTabActive = relic;
            if (upgradeListPanel != null) upgradeListPanel.SetActive(!relic);
            if (relicListPanel != null) relicListPanel.SetActive(relic);
            if (buyModeButton != null) buyModeButton.gameObject.SetActive(!relic);
            SetTabButtonLook(tabUpgradeButton, !relic);
            SetTabButtonLook(tabRelicButton, relic);
            if (relic && relicScrollContent != null) relicScrollContent.anchoredPosition = Vector2.zero;
            RefreshRelics();
            _dirty = true;
        }

        private static void SetTabButtonLook(Button b, bool active)
        {
            if (b == null) return;
            var g = b.targetGraphic;
            // Dang CHON: sang vang am, chu den dam, to hon. Chua chon: toi xam xanh, chu mo, nho hon.
            if (g != null) g.color = active ? new Color(1f, 0.86f, 0.38f, 1f) : new Color(0.30f, 0.33f, 0.40f, 1f);
            var label = b.GetComponentInChildren<Text>(true);
            if (label != null) label.color = active ? new Color(0.20f, 0.12f, 0.02f, 1f) : new Color(0.78f, 0.80f, 0.86f, 0.85f);
            b.transform.localScale = active ? Vector3.one : new Vector3(0.92f, 0.92f, 1f);
        }

        private void RefreshRelics()
        {
            if (_game == null || hudRelicBuyButtons == null) return;
            int dia = _game.Gems, pgem = _game.Shards;
            for (int i = 0; i < hudRelicBuyButtons.Length && i < GameBalance.TowerRelicCount; i++)
            {
                TowerRelicId rid = (TowerRelicId)i;
                TowerRelicDef def = GameBalance.GetTowerRelic(rid);
                int lv = _game.GetTowerRelicLevel(rid);
                bool maxed = lv >= GameBalance.TowerRelicMaxLevel;
                int cost = GameBalance.TowerRelicCost(rid, lv);
                if (hudRelicLvTexts != null && i < hudRelicLvTexts.Length && hudRelicLvTexts[i] != null)
                    hudRelicLvTexts[i].text = "LV." + lv + "/" + GameBalance.TowerRelicMaxLevel;
                if (hudRelicBonusTexts != null && i < hudRelicBonusTexts.Length && hudRelicBonusTexts[i] != null)
                    hudRelicBonusTexts[i].text = lv > 0 ? def.BonusDesc(lv) : "Chưa mở: " + def.BonusDesc(1);
                if (hudRelicBuyLabels != null && i < hudRelicBuyLabels.Length && hudRelicBuyLabels[i] != null)
                    hudRelicBuyLabels[i].text = maxed ? "TỐI ĐA" : cost.ToString();
                if (hudRelicBuyButtons[i] != null)
                    hudRelicBuyButtons[i].interactable = !maxed && (def.UsePurpleGem ? pgem >= cost : dia >= cost);
            }
        }

        private void OnBuyRelicClicked(TowerRelicId id)
        {
            if (_game == null) return;
            TowerRelicDef def = GameBalance.GetTowerRelic(id);
            if (_game.TryUpgradeTowerRelic(id))
            {
                SoundManager.Play("upgrade", 0.8f, 0.05f);
                ToastActivity.Show(def.Name + " Lv." + _game.GetTowerRelicLevel(id) + ": " + def.BonusDesc(_game.GetTowerRelicLevel(id)));
            }
            else
            {
                string msg = _game.GetTowerRelicLevel(id) >= GameBalance.TowerRelicMaxLevel
                    ? def.Name + " đã tối đa!"
                    : (def.UsePurpleGem ? "Thiếu Gem Tím!" : "Thiếu Kim Cương!");
                SoundManager.Play("error", 0.7f, 0.1f);
                ToastActivity.Show(msg);
            }
            RefreshRelics();
        }

        private void SetDrawerOpen(bool open)
        {
            _drawerOpen = open;
            if (upgradeDrawer != null) upgradeDrawer.SetActive(open);
            if (open) SetDrawerTab(false);
            UpdateToggleLabel(false);
            _dirty = true;
            if (open && !_seenUpdateGuide && !IsAnyStoryOverlayActive())
            {
                _seenUpdateGuide = true;
                StartDialogue(StoryScript.GetUpdateGuideDialogue());
            }
        }

        private void UpdateToggleLabel(bool anyAffordable)
        {
            if (upgradeToggleLabel == null) return;
            upgradeToggleLabel.text = anyAffordable ? "NÂNG CẤP!" : "NÂNG CẤP";
        }

        private bool _spawnColorInit, _autoColorInit;
        private Color _spawnNormalColor, _autoNormalColor;

        private void UpdateSpawnBar()
        {
            if (_game.Mode == GameMode.Boss)
            {
                spawnFill.anchorMax = new Vector2(0.001f, 1f);
                if (_spawnKey != -5)
                {
                    _spawnKey = -5;
                    spawnText.text = "ĐANG ĐÁNH TRÙM - TẠM DỪNG SINH THÁP";
                }
                return;
            }

            float p = _game.SpawnProgress;
            spawnFill.anchorMax = new Vector2(Mathf.Max(0.001f, p), 1f);

            bool full = _game.BoardFull;
            // Ban day: thanh sinh doi sang cam, thanh tu ghep nhap nhay de nhac "hay ghep thap"
            Image spImg = spawnFill.GetComponent<Image>();
            if (spImg != null)
            {
                if (!_spawnColorInit) { _spawnNormalColor = spImg.color; _spawnColorInit = true; }
                spImg.color = full ? new Color(1f, 0.55f, 0.12f, 1f) : _spawnNormalColor;
            }
            int key = full ? -2 : Mathf.CeilToInt(_game.SpawnInterval * (1f - p) * 10f);
            if (key == _spawnKey) return;
            _spawnKey = key;
            spawnText.text = full
                ? "ĐẦY Ô - HÃY GHÉP THÁP!"
                : "TỰ SINH THÁP  " + (key / 10f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "s";
        }

        private void UpdateAutoMerge()
        {
            float p = _game.AutoMergeProgress;
            if (p < 0f)
            {
                autoFill.anchorMax = new Vector2(0.001f, 1f);
                int off = _game.Mode == GameMode.Boss ? -4 : -3;
                if (_autoKey == off) return;
                _autoKey = off;
                autoText.text = off == -4 ? "ĐANG ĐÁNH TRÙM - KHÓA TỰ GHÉP" : "TỰ GHÉP  (nâng cấp để mở)";
                return;
            }

            autoFill.anchorMax = new Vector2(Mathf.Max(0.001f, p), 1f);
            Image auImg = autoFill.GetComponent<Image>();
            if (auImg != null)
            {
                if (!_autoColorInit) { _autoNormalColor = auImg.color; _autoColorInit = true; }
                auImg.color = _game.BoardFull
                    ? Color.Lerp(_autoNormalColor, new Color(1f, 0.9f, 0.3f, 1f), 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 8f))
                    : _autoNormalColor;
            }

            int secs = Mathf.CeilToInt(GameBalance.AutoMergeInterval(_game.GetLevel(UpgradeId.AutoMerge)) * (1f - p));
            if (_autoKey == secs) return;
            _autoKey = secs;
            autoText.text = "TỰ GHÉP  " + secs + "s";
        }

        private void OnBuyModeClicked()
        {
            _game.CycleBuyMode();
        }

        private void OnMetaClicked()
        {
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new PrestigeButtonPressedMessage(), logger: WorldMessenger.QuietLogger);
        }

        private void OnBuyClicked(UpgradeId id)
        {
            SoundManager.Play(_game.TryBuyUpgrade(id) ? "upgrade" : "error", 0.8f, 0.05f);
        }

        private void OnBossClicked()
        {
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new BossButtonPressedMessage(), logger: WorldMessenger.QuietLogger);
        }

        private void OnAdBoostClicked()
        {
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new AdBoostButtonPressedMessage(), logger: WorldMessenger.QuietLogger);
        }

        private void OnNextPhaseClicked()
        {
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new NextPhaseButtonPressedMessage(), logger: WorldMessenger.QuietLogger);
        }

        private void OnSpawnBarClicked()
        {
            // Da bo Tap Spawn!
        }

        private void OnToggleUpgrades()
        {
            // Bang Tuong va ngan Nang Cap cung chiem vung dock -> khong mo cung luc. Tab NANG CAP luon mo khi khong co bang khac.
            // Bam tab NANG CAP: dong bang Tuong (neu dang mo) de lo ra bang NANG CAP da mo san phia sau
            HeroModal.CloseIfOpen();
            if (!_drawerOpen) SetDrawerOpen(true);
        }

        private void OnCloseUpgrades()
        {
            // bang NANG CAP luon mo san -> khong dong
        }

        private void OnSettingsClicked()
        {
            SettingsModal.Show(_game);
        }

        private void OnHeroClicked()
        {
            // Bam lai tab TUONG khi bang dang mo -> dong bang
            if (HeroModal.IsOpen)
            {
                HeroModal.CloseIfOpen();
                return;
            }
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new HeroButtonPressedMessage(), logger: WorldMessenger.QuietLogger);
        }

        private void OnShopClicked()
        {
            // (giu nguyen bang NANG CAP phia sau; UIManager tu dong dong bang Tuong khi Cua Hang mo)
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new ShopButtonPressedMessage(), logger: WorldMessenger.QuietLogger);
        }

        private void RefreshDungeonIcon()
        {
            if (dungeonButton == null) return;
            Transform t = dungeonButton.transform.Find("Icon");
            if (t == null) return;
            var img = t.GetComponent<Image>();
            if (img == null) return;
            bool open = DungeonSystem.IsUnlocked(_game);
            img.sprite = DungeonArt.Icon();
            img.preserveAspect = true;
            img.color = open ? Color.white : new Color(0.45f, 0.45f, 0.5f, 1f);
        }

        private void RefreshArenaButton()
        {
            if (arenaButton == null) return;
            bool open = ArenaSystem.IsUnlocked(_game);
            if (arenaIconImage != null) arenaIconImage.color = open ? Color.white : new Color(0.45f, 0.45f, 0.5f, 1f);
            if (arenaLabel != null) arenaLabel.text = open ? "ĐẤU TRƯỜNG" : "MÀN 2";
            if (arenaBadge != null) arenaBadge.SetActive(open && !GuideMemory.Seen(ArenaModal.GuideKey));
            if (open && !GuideMemory.Seen("arena_unlock_toast"))
            {
                GuideMemory.Mark("arena_unlock_toast");
                ToastActivity.Show("ĐẤU TRƯỜNG ĐÃ MỞ! Bấm tab ĐẤU TRƯỜNG ở thanh dưới cùng để thử sức.");
            }
        }

        private void OnDungeonClicked()
        {
            if (!DungeonSystem.IsUnlocked(_game))
            {
                ToastActivity.Show("Qua Màn 5 (vào Vùng Băng) để mở Hầm Ngục!");
                return;
            }
            SoundManager.Play("click", 0.6f, 0.05f);
            ArenaModal.ShowDungeon(_game);
        }

        private void OnArenaClicked()
        {
            if (!ArenaSystem.IsUnlocked(_game))
            {
                ToastActivity.Show("Qua Màn 1 để mở Đấu Trường!");
                return;
            }
            // (UIManager tu dong dong bang Tuong khi Dau Truong mo)
            SoundManager.Play("click", 0.6f, 0.05f);
            ArenaModal.Show(_game);
        }

        private void OnProfileClicked()
        {
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new ProfileButtonPressedMessage(), logger: WorldMessenger.QuietLogger);
        }

        private void OnHeroSkillClicked()
        {
            if (_game != null && !_game.IsActiveSkillUnlocked(_game.SelectedHero))
            {
                ToastActivity.Show("Mở kỹ năng chủ động tại TƯỚNG > KỸ NĂNG (1 điểm kỹ năng)!");
                HeroModal.Show(_game);
                return;
            }
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new HeroSkillButtonPressedMessage(), logger: WorldMessenger.QuietLogger);
        }

        private void OnAutoSkillClicked()
        {
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new AutoSkillToggledMessage(), logger: WorldMessenger.QuietLogger);
        }

        private bool IsAnyStoryOverlayActive()
        {
            return (startOverlay != null && startOverlay.activeSelf)
                || (mapLoadingOverlay != null && mapLoadingOverlay.activeSelf)
                || (dialogueOverlay != null && dialogueOverlay.activeSelf);
        }

        private void SyncStoryPause()
        {
            if (_game != null) _game.IsPausedForStart = IsAnyStoryOverlayActive();
            _dirty = true;
        }

        // =====================================================================
        // MAN START: ANH TINH (poster) - tuong, thap, quai dang hon chien tren nen map. Dung 1 lan, khong chuyen dong.
        // =====================================================================
        [Header("Man hinh Start: poster tinh")]
        [SerializeField] private Image[] startHeroes;
        [SerializeField] private Image[] startMonsters;
        [SerializeField] private Image[] startTowers;
        [SerializeField] private Image startBoss;
        [SerializeField] private Text[] startFx;
        [SerializeField] private Text startPressText;
        private bool _posterBuilt;

        private static void PlacePoster(Image img, Sprite sprite, Vector2 pos, float size, float flipX = 1f, float rot = 0f, Color? tint = null)
        {
            if (img == null) return;
            if (sprite != null) img.sprite = sprite;
            RectTransform r = img.rectTransform;
            // pos = vi tri CHAN nhan vat (pivot sat day) de moi nhan vat DUNG TREN DAT, khong lo lung tren troi
            r.pivot = new Vector2(0.5f, 0.10f);
            r.anchoredPosition = pos;
            r.sizeDelta = new Vector2(size, size);
            r.localScale = new Vector3(flipX, 1f, 1f);
            r.localRotation = Quaternion.Euler(0f, 0f, rot);
            img.color = tint ?? Color.white;
            img.gameObject.SetActive(true);
        }

        private void BuildStartPoster()
        {
            if (_posterBuilt || art == null) return;
            _posterBuilt = true;

            // Bo cuc nhu tranh minh hoa man hinh chinh: logo giua tren, Tuong can canh ben trai, Trum lon ben phai,
            // con rong/Trum khong lo mo xa tren troi.
            // 1) Trum khong lo mo o tren troi (bong xa, ngai kiu nui)
            PlacePoster(startBoss, art.MapBossFront(5), new Vector2(600f, -95f), 760f, -1f, 0f, new Color(0.52f, 0.64f, 0.84f, 0.55f));

            // 2) Thap cung thu ben trai, Quai Tuyet khong lo giua-phai, Tu Truong Sung can canh ben phai
            if (startTowers != null)
            {
                if (startTowers.Length > 0) PlacePoster(startTowers[0], art.Tower(3), new Vector2(-860f, -250f), 400f);
                if (startTowers.Length > 1) PlacePoster(startTowers[1], art.MapBossFront(3), new Vector2(420f, -285f), 600f, -1f, 0f, new Color(0.88f, 0.94f, 1f, 1f));
                if (startTowers.Length > 2) PlacePoster(startTowers[2], art.MapBossFront(1), new Vector2(830f, -480f), 880f, -1f);
            }

            // 3) Quai nho tren con duong phia truoc (Goblin, Orc, Nhen...) nhin ve phia Tuong
            if (startMonsters != null)
            {
                int[] species = { 15, 3, 19, 13, 16, 11 };
                Vector2[] mpos = { new Vector2(250f, -450f), new Vector2(600f, -330f), new Vector2(40f, -470f), new Vector2(-120f, -330f), new Vector2(190f, -240f), new Vector2(-30f, -250f) };
                float[] msize = { 290f, 300f, 210f, 230f, 240f, 220f };
                for (int i = 0; i < startMonsters.Length; i++)
                {
                    if (i >= species.Length) { if (startMonsters[i] != null) startMonsters[i].gameObject.SetActive(false); continue; }
                    int sp = species[i];
                    Sprite pose = (i % 2 == 0) ? art.MonsterPunch(sp) : art.MonsterWindup(sp);
                    PlacePoster(startMonsters[i], pose ?? art.MonsterFront(sp), mpos[i], msize[i], mpos[i].x > -200f ? -1f : 1f);
                }
            }

            // 4) Tuong can canh: Aldric khong lo goc trai-duoi, Sylva ban cung tren thap, Aelin lo lung, Vexia lao xuong
            Vector2[] hp = { new Vector2(-640f, -500f), new Vector2(-730f, -300f), new Vector2(-120f, -400f), new Vector2(-340f, -470f) };
            float[] hs = { 780f, 340f, 400f, 380f };
            int[] hstep = { 2, 4, 6, 2 };
            float[] hrot = { 0f, 0f, 0f, 0f };
            if (startHeroes != null)
                for (int i = 0; i < startHeroes.Length; i++)
                    PlacePoster(startHeroes[i], art.HeroClipFrame(i, 2, hstep[i % hstep.Length]), hp[i % hp.Length], hs[i % hs.Length], 1f, hrot[i % hrot.Length]);

            // (Khong dung chu "BUM!" nua: poster sang tuoi, chi co logo)
            if (startFx != null)
                for (int i = 0; i < startFx.Length; i++)
                    if (startFx[i] != null) startFx[i].gameObject.SetActive(false);
            if (startFx != null && false)
            {
                string[] words = { "BÙM!", "CHÁT!", "ÁI DA!", "KO!", "HI-YAH!", "PHẠCH!", "BÙM!", "OẢ!" };
                Vector2[] fp = { new Vector2(-250f, 120f), new Vector2(160f, 40f), new Vector2(-520f, -40f), new Vector2(520f, -230f), new Vector2(40f, 250f), new Vector2(-30f, -10f), new Vector2(620f, 80f), new Vector2(-690f, -300f) };
                Color[] fc = { new Color(1f, 0.92f, 0.30f, 1f), new Color(1f, 0.55f, 0.20f, 1f), new Color(0.55f, 0.95f, 1f, 1f), new Color(1f, 0.35f, 0.35f, 1f) };
                for (int i = 0; i < startFx.Length; i++)
                {
                    if (startFx[i] == null) continue;
                    if (i >= words.Length) { startFx[i].gameObject.SetActive(false); continue; }
                    startFx[i].text = words[i];
                    startFx[i].color = fc[i % fc.Length];
                    startFx[i].fontSize = 58 + (i % 3) * 10;
                    startFx[i].rectTransform.anchoredPosition = fp[i];
                    startFx[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, (i % 2 == 0 ? 1f : -1f) * (8f + i * 2f));
                    startFx[i].gameObject.SetActive(true);
                }
            }
        }

        private void UpdateStartOverlay(float dt)
        {
            if (startOverlay == null || !startOverlay.activeSelf) return;
            BuildStartPoster();
            if (!_startLoadReady)
            {
                _startLoadProgress = Mathf.Min(1f, _startLoadProgress + dt / 1.05f);
                if (startLoadingFill != null)
                    startLoadingFill.anchorMax = new Vector2(Mathf.Max(0.015f, _startLoadProgress), 1f);
                if (startLoadingText != null)
                    startLoadingText.text = "ĐANG TẢI... " + Mathf.RoundToInt(_startLoadProgress * 100f) + "%";
                if (_startLoadProgress >= 1f)
                {
                    _startLoadReady = true;
                    if (startLoadingBarRoot != null) startLoadingBarRoot.SetActive(false);
                    if (startPlayButton != null) startPlayButton.gameObject.SetActive(true);
                    if (startPressText != null) startPressText.gameObject.SetActive(true);
                }
            }
            UpdateGoogleButton();
            if (_startLoadReady && startPressText != null)
            {
                // chu "CHAM DE BAT DAU" nhap nhay
                _startPulseT += dt * 3.2f;
                float a = 0.45f + 0.55f * Mathf.Abs(Mathf.Sin(_startPulseT));
                float s = 1.0f + 0.04f * Mathf.Sin(_startPulseT * 2f);
                startPressText.color = new Color(1f, 0.96f, 0.80f, a);
                startPressText.rectTransform.localScale = new Vector3(s, s, 1f);
            }
        }

        // ---------------- Nut TIEP TUC VOI GOOGLE (tao luc chay, giong man Start cua AOG) ----------------
        private Button _googleBtn;
        private Text _googleLabel;

        private void UpdateGoogleButton()
        {
            if (_googleBtn == null)
            {
                if (!CloudSaveService.Available || startOverlay == null || startPressText == null) return;
                var go = new GameObject("ContinueWithGoogle", typeof(RectTransform), typeof(Image), typeof(Button));
                go.layer = startOverlay.layer;
                var rt = (RectTransform)go.transform;
                rt.SetParent(startOverlay.transform, false);
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.225f);
                rt.sizeDelta = new Vector2(430f, 70f);
                var img = go.GetComponent<Image>();
                img.sprite = PillSprite();
                img.type = Image.Type.Sliced;
                img.color = new Color(0.98f, 0.98f, 1f, 1f);
                var ol = go.AddComponent<Shadow>();
                ol.effectColor = new Color(0f, 0f, 0f, 0.45f);
                ol.effectDistance = new Vector2(0f, -5f);
                _googleBtn = go.GetComponent<Button>();
                _googleBtn.targetGraphic = img;

                var badge = new GameObject("G", typeof(RectTransform), typeof(Text));
                badge.layer = go.layer;
                var brt = (RectTransform)badge.transform;
                brt.SetParent(rt, false);
                brt.anchorMin = new Vector2(0f, 0f); brt.anchorMax = new Vector2(0f, 1f);
                brt.offsetMin = new Vector2(24f, 0f); brt.offsetMax = new Vector2(78f, 0f);
                var bt = badge.GetComponent<Text>();
                bt.font = startPressText.font; bt.text = "G"; bt.fontSize = 44; bt.fontStyle = FontStyle.Bold;
                bt.alignment = TextAnchor.MiddleCenter; bt.color = new Color(0.26f, 0.52f, 0.96f, 1f); bt.raycastTarget = false;

                var lbl = new GameObject("Label", typeof(RectTransform), typeof(Text));
                lbl.layer = go.layer;
                var lrt = (RectTransform)lbl.transform;
                lrt.SetParent(rt, false);
                lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one;
                lrt.offsetMin = new Vector2(80f, 4f); lrt.offsetMax = new Vector2(-26f, -4f);
                _googleLabel = lbl.GetComponent<Text>();
                _googleLabel.font = startPressText.font; _googleLabel.fontSize = 26; _googleLabel.fontStyle = FontStyle.Bold;
                _googleLabel.alignment = TextAnchor.MiddleCenter; _googleLabel.color = new Color(0.16f, 0.17f, 0.2f, 1f);
                _googleLabel.resizeTextForBestFit = true; _googleLabel.resizeTextMinSize = 14; _googleLabel.resizeTextMaxSize = 26;
                _googleLabel.raycastTarget = false;
                _googleBtn.SetClickListener(OnGoogleClicked);
            }
            if (_googleLabel == null) return;
            _googleBtn.gameObject.SetActive(_startLoadReady);
            if (CloudSaveService.IsGoogleLinked)
            {
                _googleLabel.text = "Đã đăng nhập: " + CloudSaveService.UserLabel;
                _googleBtn.interactable = false;
            }
            else if (!_googleBusy)
            {
                _googleLabel.text = "TIẾP TỤC VỚI GOOGLE";
                _googleBtn.interactable = true;
            }
        }

        private bool _googleBusy;

        private static Sprite _pill;

        private static Sprite PillSprite()
        {
            if (_pill != null) return _pill;
            const int S = 64;
            const float R = 30f;
            var px = new Color32[S * S];
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float cx = Mathf.Clamp(x + 0.5f, R, S - R), cy = Mathf.Clamp(y + 0.5f, R, S - R);
                    float d = Mathf.Sqrt((x + 0.5f - cx) * (x + 0.5f - cx) + (y + 0.5f - cy) * (y + 0.5f - cy));
                    float a = Mathf.Clamp01(R + 0.5f - d);
                    px[y * S + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels32(px);
            tex.Apply(false, true);
            _pill = Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(R, R, R, R));
            return _pill;
        }

        private void OnGoogleClicked()
        {
            if (_game == null || _googleBusy || CloudSaveService.IsGoogleLinked) return;
            SoundManager.Play("click", 0.6f, 0.05f);
            _googleBusy = true;
            _googleLabel.text = "ĐANG ĐĂNG NHẬP...";
            CloudSaveService.SignInGoogle((ok, msg) =>
            {
                _googleBusy = false;
                if (_game == null) return;
                ToastActivity.Show(ok ? "ĐÃ ĐĂNG NHẬP GOOGLE: " + msg : msg);
                if (ok) CloudSaveService.SyncOnStart(_game, ToastActivity.Show);
            });
        }

        private void OnStartPlayClicked()
        {
            _startDismissed = true;
            if (startOverlay != null) startOverlay.SetActive(false);
            // Bao cho StageController: bay gio moi duoc hien popup nhan vang treo may (khong hien de len man Start nua)
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new StartScreenDismissedMessage(), logger: WorldMessenger.QuietLogger);
            int curMap = _game != null ? _game.CurrentMap : 1;
            if (!_seenMapIntros.Contains(curMap))
            {
                _seenMapIntros.Add(curMap);
                StartDialogue(StoryScript.GetMapIntroDialogue(curMap));
            }
            else
            {
                SyncStoryPause();
            }
        }

        private void OnMapChanged(MapChangedMessage msg)
        {
            if (startOverlay != null && startOverlay.activeSelf) return;
            ShowMapLoading(msg.MapId);
        }

        private void OnMonsterSpawned(MonsterSpawnedMessage msg)
        {
            if (_game == null || msg.Monster == null || !msg.Monster.IsFinalBoss) return;
            int mapId = _game.CurrentMap;
            if (_seenBossWarnings.Contains(mapId)) return;
            if (IsAnyStoryOverlayActive()) return;
            _seenBossWarnings.Add(mapId);
            StartDialogue(StoryScript.GetBossWarningDialogue(mapId));
        }

        private void OnGameReset(GameResetMessage msg)
        {
            _seenMapIntros.Clear();
            _seenBossWarnings.Clear();
            GuideMemory.Unmark(ArenaModal.GuideKey);
            GuideMemory.Unmark("arena_unlock_toast");
            HideHint();
            _hintDoneKey = string.Empty;
            _slotHintShown.Clear();
            _slotHintNext = 0f;
            GuideMemory.Unmark("hint_ice"); GuideMemory.Unmark("hint_heat"); GuideMemory.Unmark("hint_solar");
            GuideMemory.Unmark("hint_slot"); GuideMemory.Unmark("hint_defeat");
            GuideMemory.Unmark("relic_tab"); GuideMemory.Unmark("relic_done"); GuideMemory.Unmark("relic_seen"); GuideMemory.Unmark("skill_use_guide");
            _seenUpdateGuide = false;
            HeroModal.ResetGuideSeen();
            ShopModal.ResetGuideSeen();
            if (mapLoadingOverlay != null) mapLoadingOverlay.SetActive(false);
            _mapLoadActive = false;
            if (dialogueOverlay != null) dialogueOverlay.SetActive(false);
            _dialogueQueue = null;
            if (startOverlay == null || !startOverlay.activeSelf)
            {
                _seenMapIntros.Add(1);
                StartDialogue(StoryScript.GetMapIntroDialogue(1));
            }
            else
            {
                SyncStoryPause();
            }
        }

        private void ShowMapLoading(int mapId)
        {
            if (mapLoadingOverlay == null)
            {
                if (!_seenMapIntros.Contains(mapId))
                {
                    _seenMapIntros.Add(mapId);
                    StartDialogue(StoryScript.GetMapIntroDialogue(mapId));
                }
                return;
            }
            if (dialogueOverlay != null) dialogueOverlay.SetActive(false);
            _dialogueQueue = null;

            _mapLoadTargetMap = Mathf.Clamp(mapId, 1, GameBalance.TotalMaps);
            _mapLoadActive = true;
            _mapLoadProgress = 0f;
            _mapLoadReady = false;

            MapStoryInfo info = StoryScript.GetMapStory(_mapLoadTargetMap);
            if (mapLoadBgImage != null && art != null) mapLoadBgImage.sprite = art.MapSprite(_mapLoadTargetMap);
            if (mapLoadChapterText != null) mapLoadChapterText.text = info.ChapterTag;
            if (mapLoadTitleText != null) mapLoadTitleText.text = info.MapTitle;
            if (mapLoadHeroAvatar != null && art != null) mapLoadHeroAvatar.sprite = art.HeroAvatar((int)info.Narrator);
            if (mapLoadHeroNameText != null) mapLoadHeroNameText.text = StoryScript.SpeakerDisplayName(info.Narrator);
            if (mapLoadStoryText != null) mapLoadStoryText.text = info.StoryBody;
            if (mapLoadTipText != null) mapLoadTipText.text = info.TacticalTip;

            if (mapLoadBarRoot != null) mapLoadBarRoot.SetActive(true);
            if (mapLoadContinueButton != null) mapLoadContinueButton.gameObject.SetActive(false);
            if (mapLoadBarFill != null) mapLoadBarFill.anchorMax = new Vector2(0.015f, 1f);
            if (mapLoadBarText != null) mapLoadBarText.text = "ĐANG TẢI MÀN... 0%";

            SetupJourney(_mapLoadTargetMap);
            mapLoadingOverlay.SetActive(true);
            SyncStoryPause();
        }

        private void UpdateMapLoadingOverlay(float dt)
        {
            if (!_mapLoadActive || mapLoadingOverlay == null || !mapLoadingOverlay.activeSelf) return;
            UpdateJourney(dt);
            if (!_mapLoadReady)
            {
                _mapLoadProgress = Mathf.Min(1f, _mapLoadProgress + dt / 3.4f);
                if (mapLoadBarFill != null)
                    mapLoadBarFill.anchorMax = new Vector2(Mathf.Max(0.015f, _mapLoadProgress), 1f);
                if (mapLoadBarText != null)
                    mapLoadBarText.text = "ĐANG TẢI MÀN... " + Mathf.RoundToInt(_mapLoadProgress * 100f) + "%";
                if (_mapLoadProgress >= 1f)
                {
                    // Tai xong thi TU DONG vao man (khong bat nguoi choi bam nut TIEP TUC nua)
                    _mapLoadReady = true;
                    if (mapLoadBarRoot != null) mapLoadBarRoot.SetActive(false);
                    OnMapLoadContinueClicked();
                    return;
                }
            }
            else if (mapLoadContinueButton != null)
            {
                _startPulseT += dt * 3.8f;
                float s = 1.0f + 0.036f * Mathf.Sin(_startPulseT);
                mapLoadContinueButton.transform.localScale = new Vector3(s, s, 1f);
            }
        }

        // ---------------- Canh hanh trinh (chuyen man) ----------------
        // Dai tile da ha 1/2 do phan giai (o pixel to gap doi) nen moi pixel = 12 don vi canvas, kich thuoc tren man hinh khong doi
        private const float JourneyTileScale = 12f;

        private void SetupJourney(int mapId)
        {
            if (art == null) return;
            _journeyMap = mapId;
            if (journeySky != null) journeySky.sprite = art.TransSkySprite(mapId);
            ApplyTile(journeyClouds, art.TransCloudsSprite(mapId));
            ApplyTile(journeyHills, art.TransHillsSprite(mapId));
            ApplyTile(journeyTrees, art.TransTreesSprite(mapId));
            ApplyTile(journeyRoad, art.TransRoadSprite(mapId));
            ApplyTile(journeyProps, art.TransPropsSprite(mapId));
            if (journeyFar != null)
            {
                journeyFar.sprite = art.TransFarSprite(mapId);
                // Nui lua nam ben phai phia sau doi; cac map khac: mat troi / trang o goc tren-trai
                Vector2 fp = mapId == 5 ? new Vector2(0.80f, 0.40f) : new Vector2(0.11f, 0.80f);
                journeyFar.rectTransform.anchorMin = fp;
                journeyFar.rectTransform.anchorMax = fp;
            }
            if (journeySign != null && art.TransSign != null) journeySign.sprite = art.TransSign;
            if (journeySignLabel != null) journeySignLabel.text = "MÀN " + mapId;
            _journeyScroll = 0f;
            _journeyClock = 0f;
            SetupJourneyParticles();
            UpdateJourney(0f);
        }

        /// <summary>Chieu rong 1 vong tile con duong (px canvas) = 256 pixel x JourneyTileScale.</summary>
        private float raw256Px()
        {
            float w = journeyRoad != null && journeyRoad.texture != null ? journeyRoad.texture.width : 128f;
            return w * JourneyTileScale;
        }

        private static void ApplyTile(RawImage raw, Sprite sprite)
        {
            if (raw == null || sprite == null) return;
            Texture tex = sprite.texture;
            tex.wrapMode = TextureWrapMode.Repeat;
            raw.texture = tex;
        }

        private static void ScrollTile(RawImage raw, float offset)
        {
            if (raw == null || raw.texture == null) return;
            float tilesX = raw.rectTransform.rect.width / (raw.texture.width * JourneyTileScale);
            raw.uvRect = new Rect(Mathf.Repeat(offset, 1f), 0.004f, Mathf.Max(0.01f, tilesX), 0.992f);   // thu nhe theo chieu doc: tranh lay mau vong sang hang pixel DUOI CUNG o mep tren (net den dut doan chay ngang)
        }

        private void UpdateJourney(float dt)
        {
            if (journeyHero == null || art == null || _game == null) return;
            bool walking = !_mapLoadReady;
            _journeyClock += dt;
            if (walking) _journeyScroll += dt * 0.37f;   // toc do cuon khop buoc chan

            ScrollTile(journeyRoad, _journeyScroll);
            ScrollTile(journeyProps, _journeyScroll * 0.85f);
            ScrollTile(journeyTrees, _journeyScroll * 0.55f);
            ScrollTile(journeyHills, _journeyScroll * 0.22f);
            ScrollTile(journeyClouds, _journeyScroll * 0.10f + _journeyClock * 0.012f);
            UpdateJourneyParticles(dt, walking);

            int hero = (int)_game.SelectedHero;
            float ax = Mathf.Lerp(0.10f, 0.76f, Mathf.SmoothStep(0f, 1f, _mapLoadProgress));
            Sprite frame = walking
                ? art.HeroClipFrame(hero, 1, Mathf.FloorToInt(_journeyClock * 18f))
                : art.HeroClipFrame(hero, 0, Mathf.FloorToInt(_journeyClock * 8f));
            if (frame != null) journeyHero.sprite = frame;

            float bob = walking ? Mathf.Abs(Mathf.Sin(_journeyClock * 11f)) * 16f : Mathf.Sin(_journeyClock * 2.2f) * 2f;
            float sway = walking ? Mathf.Sin(_journeyClock * 11f) * 4.5f : 0f;
            RectTransform hr = journeyHero.rectTransform;
            hr.anchorMin = new Vector2(ax, 0f);
            hr.anchorMax = new Vector2(ax, 0f);
            hr.anchoredPosition = new Vector2(0f, 52f + bob);
            hr.localRotation = Quaternion.Euler(0f, 0f, sway);

            if (journeyHeroShadow != null)
            {
                RectTransform sr = journeyHeroShadow.rectTransform;
                sr.anchorMin = new Vector2(ax, 0f);
                sr.anchorMax = new Vector2(ax, 0f);
                float sc = 1f - bob / 70f;
                sr.localScale = new Vector3(sc, sc, 1f);
            }

            if (journeySign != null)
            {
                // Bang chi duong lac nhe khi tuong toi noi
                float swing = _mapLoadReady ? Mathf.Sin(_journeyClock * 3f) * 3f : 0f;
                journeySign.rectTransform.localRotation = Quaternion.Euler(0f, 0f, swing);

                // Bien chi duong dung yen tren DUONG: troi tu mep phai vao theo dung toc do cuon cua con duong
                float roadPx = _journeyScroll * raw256Px();
                float totalPx = 3.4f * 0.37f * raw256Px();
                float offX = Mathf.Max(0f, totalPx - roadPx);
                Vector2 sp = journeySign.rectTransform.anchoredPosition;
                journeySign.rectTransform.anchoredPosition = new Vector2(offX, sp.y);
                if (journeySignLabel != null)
                {
                    Vector2 lp = journeySignLabel.rectTransform.anchoredPosition;
                    journeySignLabel.rectTransform.anchoredPosition = new Vector2(offX, lp.y);
                    journeySignLabel.rectTransform.localRotation = Quaternion.Euler(0f, 0f, swing);
                }
            }
        }

        // ---------------- Hat hieu ung theo map ----------------
        private void SetupJourneyParticles()
        {
            int n = journeyParticles != null ? journeyParticles.Length : 0;
            _jpPos = new Vector2[n];
            _jpVel = new Vector2[n];
            _jpLife = new float[n];
            _jpMax = new float[n];
            _jpSize = new float[n];
            _jpPhase = new float[n];
            _jpCol = new Color[n];
            for (int i = 0; i < n; i++)
            {
                SpawnJourneyParticle(i, true);
                if (journeyParticles[i] != null) journeyParticles[i].gameObject.SetActive(true);
            }
        }

        private Rect JourneyArea()
        {
            if (journeyParticles != null && journeyParticles.Length > 0 && journeyParticles[0] != null)
            {
                RectTransform parent = journeyParticles[0].rectTransform.parent as RectTransform;
                if (parent != null && parent.rect.width > 10f) return parent.rect;
            }
            return new Rect(0f, 0f, 1920f, 1080f);
        }

        private void SpawnJourneyParticle(int i, bool scatter)
        {
            Rect a = JourneyArea();
            float w = a.width, h = a.height;
            float rx = Random.Range(0f, w);
            _jpPhase[i] = Random.Range(0f, 6.28f);
            switch (_journeyMap)
            {
                case 2: // Bui cat bay ngang
                    _jpPos[i] = new Vector2(scatter ? rx : w + 20f, Random.Range(h * 0.12f, h * 0.5f));
                    _jpVel[i] = new Vector2(Random.Range(-260f, -150f), Random.Range(-8f, 12f));
                    _jpSize[i] = Random.Range(6f, 12f);
                    _jpCol[i] = new Color(0.98f, 0.82f, 0.5f, 0.5f);
                    _jpMax[i] = Random.Range(3f, 6f);
                    break;
                case 3: // Tuyet roi
                    _jpPos[i] = new Vector2(rx, scatter ? Random.Range(0f, h) : h + 12f);
                    _jpVel[i] = new Vector2(Random.Range(-30f, 10f), Random.Range(-120f, -55f));
                    _jpSize[i] = Random.Range(6f, 15f);
                    _jpCol[i] = new Color(1f, 1f, 1f, 0.9f);
                    _jpMax[i] = Random.Range(7f, 12f);
                    break;
                case 4: // Dom dom
                    _jpPos[i] = new Vector2(rx, Random.Range(h * 0.12f, h * 0.55f));
                    _jpVel[i] = new Vector2(Random.Range(-18f, 18f), Random.Range(-10f, 14f));
                    _jpSize[i] = Random.Range(9f, 16f);
                    _jpCol[i] = new Color(0.82f, 1f, 0.42f, 1f);
                    _jpMax[i] = Random.Range(4f, 9f);
                    break;
                case 5: // Tan lua bay len
                    _jpPos[i] = new Vector2(rx, scatter ? Random.Range(0f, h * 0.6f) : Random.Range(0f, h * 0.15f));
                    _jpVel[i] = new Vector2(Random.Range(-30f, 40f), Random.Range(70f, 170f));
                    _jpSize[i] = Random.Range(5f, 12f);
                    _jpCol[i] = Random.value < 0.5f ? new Color(1f, 0.62f, 0.2f, 1f) : new Color(1f, 0.85f, 0.35f, 1f);
                    _jpMax[i] = Random.Range(2f, 4.5f);
                    break;
                default: // Phan hoa / buom
                    _jpPos[i] = new Vector2(rx, Random.Range(h * 0.14f, h * 0.5f));
                    _jpVel[i] = new Vector2(Random.Range(-12f, 30f), Random.Range(6f, 24f));
                    _jpSize[i] = Random.Range(8f, 15f);
                    _jpCol[i] = Random.value < 0.4f ? new Color(1f, 0.78f, 0.9f, 0.95f) : new Color(1f, 0.96f, 0.55f, 0.95f);
                    _jpMax[i] = Random.Range(4f, 8f);
                    break;
            }
            _jpLife[i] = scatter ? Random.Range(0.3f, _jpMax[i]) : _jpMax[i];
        }

        private void UpdateJourneyParticles(float dt, bool walking)
        {
            if (journeyParticles == null || _jpLife == null || _jpLife.Length != journeyParticles.Length) return;
            Rect a = JourneyArea();
            for (int i = 0; i < journeyParticles.Length; i++)
            {
                Image img = journeyParticles[i];
                if (img == null) continue;
                _jpLife[i] -= dt;
                Vector2 p = _jpPos[i] + _jpVel[i] * dt;
                if (_journeyMap == 1 || _journeyMap == 3 || _journeyMap == 4)
                    p.x += Mathf.Sin(_journeyClock * 1.8f + _jpPhase[i]) * 22f * dt;
                if (walking) p.x -= (_journeyMap == 2 ? 20f : 90f) * dt;   // canh troi qua khi tuong di
                _jpPos[i] = p;
                if (_jpLife[i] <= 0f || p.y < -30f || p.y > a.height + 40f || p.x < -40f || p.x > a.width + 40f)
                {
                    SpawnJourneyParticle(i, false);
                    p = _jpPos[i];
                }
                float k = Mathf.Clamp01(_jpLife[i] / _jpMax[i]);
                float fade = Mathf.Min(1f, Mathf.Min(k * 6f, (1f - k) * 6f + 0.2f));
                Color c = _jpCol[i];
                float alpha = c.a * Mathf.Clamp01(fade);
                float size = _jpSize[i];
                if (_journeyMap == 4) alpha *= 0.45f + 0.55f * Mathf.Sin(_journeyClock * 3f + _jpPhase[i]);   // nhap nhay
                if (_journeyMap == 5) size *= 0.4f + 0.8f * k;                                                    // tan lua nho dan
                c.a = Mathf.Clamp01(alpha);
                img.color = c;
                RectTransform r = img.rectTransform;
                r.anchoredPosition = p;
                r.sizeDelta = _journeyMap == 2 ? new Vector2(size * 3f, size * 0.7f) : new Vector2(size, size);
            }
        }

        private void OnMapLoadContinueClicked()
        {
            _mapLoadActive = false;
            if (mapLoadingOverlay != null) mapLoadingOverlay.SetActive(false);
            if (!_seenMapIntros.Contains(_mapLoadTargetMap))
            {
                _seenMapIntros.Add(_mapLoadTargetMap);
                StartDialogue(StoryScript.GetMapIntroDialogue(_mapLoadTargetMap));
            }
            else
            {
                SyncStoryPause();
            }
        }

        private void StartDialogue(DialogueLine[] lines)
        {
            if (dialogueOverlay == null || lines == null || lines.Length == 0)
            {
                SyncStoryPause();
                return;
            }
            _dialogueQueue = lines;
            _dialogueIndex = 0;
            _dlgAnimTime = 0f;
            dialogueOverlay.SetActive(true);
            RefreshDialogueView();
            SyncStoryPause();
        }

        private void RefreshDialogueView()
        {
            if (_dialogueQueue == null || _dialogueIndex < 0 || _dialogueIndex >= _dialogueQueue.Length)
            {
                CloseDialogue();
                return;
            }
            DialogueLine line = _dialogueQueue[_dialogueIndex];
            if (dialogueAvatarImage != null && art != null)
                dialogueAvatarImage.sprite = art.HeroAvatar((int)HeroId.Aldric);
            if (dialogueSpeakerText != null) dialogueSpeakerText.text = StoryScript.CommanderTitle;
            if (dialogueStepText != null) dialogueStepText.text = (_dialogueIndex + 1) + "/" + _dialogueQueue.Length;
            if (dialogueBodyText != null) dialogueBodyText.text = line.Text;
            if (dialogueTapHintText != null) dialogueTapHintText.text = "CHẠM BẤT KỲ ĐÂU ĐỂ TIẾP TỤC";
            ApplyDialogueSpotlight(line.Focus);
        }

        private void ApplyDialogueSpotlight(GuideFocusTarget focus)
        {
            float hx0 = 0f, hy0 = 0f, hx1 = 0f, hy1 = 0f;
            Vector2 handPos = Vector2.zero;

            // Khung khoet sang lay tu RectTransform THAT cua nut (khong con toa do go cung bi lech)
            Vector4 rect = Vector4.zero;
            // MapCenter = ca ban do: KHONG khoet sang (khong chi vao dau ca). Chi khoet khi co dung mot nut / o can chi.
            bool hasSpot = focus != GuideFocusTarget.None && focus != GuideFocusTarget.MapCenter
                && dialogueOverlay != null
                && ResolveFocus(focus, (RectTransform)dialogueOverlay.transform, out rect);
            if (hasSpot)
            {
                rect = PadRect(rect, 0.004f, 0.008f);
                hx0 = rect.x; hy0 = rect.y; hx1 = rect.z; hy1 = rect.w;
                handPos = RectCenter(rect);
            }

            if (!hasSpot)
            {
                // Toi den xung quanh toan man hinh, chi tap trung vao hop hoi thoai!
                SetAnchors(dlgDimTop, 0f, 0f, 1f, 1f);
                if (dlgDimTop != null)
                {
                    var dimImg = dlgDimTop.GetComponent<Image>();
                    if (dimImg != null) { Color dc = dimImg.color; dc.a = 0.38f; dimImg.color = dc; }   // chi toi nhe khi khong chi vao dau
                }
                SetAnchors(dlgDimBottom, 0f, 0f, 0f, 0f);
                SetAnchors(dlgDimLeft, 0f, 0f, 0f, 0f);
                SetAnchors(dlgDimRight, 0f, 0f, 0f, 0f);
            }
            else
            {
                if (dlgDimTop != null)
                {
                    var dimImg2 = dlgDimTop.GetComponent<Image>();
                    if (dimImg2 != null) { Color dc2 = dimImg2.color; dc2.a = 0.68f; dimImg2.color = dc2; }
                }
                SetAnchors(dlgDimTop, 0f, hy1, 1f, 1f);
                SetAnchors(dlgDimBottom, 0f, 0f, 1f, hy0);
                SetAnchors(dlgDimLeft, 0f, hy0, hx0, hy1);
                SetAnchors(dlgDimRight, hx1, hy0, 1f, hy1);
            }

            if (dlgHighlight != null)
            {
                dlgHighlight.gameObject.SetActive(hasSpot);
                if (hasSpot) SetAnchors(dlgHighlight, hx0, hy0, hx1, hy1);
            }

            if (dlgHand != null)
            {
                bool showHand = false;   // loi thoai chi GIOI THIEU (cham dau cung duoc de doc tiep): khoet sang thoi, khong co ngon tay
                dlgHand.gameObject.SetActive(showHand);
                if (showHand)
                {
                    dlgHand.anchorMin = handPos;
                    dlgHand.anchorMax = handPos;
                }
            }

            if (dlgBoxRect != null)
            {
                // Dat hop hoi thoai gon o phia duoi (hoac giua thap neu MapCenter)
                if (!hasSpot)
                    SetAnchors(dlgBoxRect, 0.04f, 0.10f, 0.96f, 0.31f);
                else
                    SetAnchors(dlgBoxRect, 0.04f, 0.12f, 0.96f, 0.33f);
            }
        }

        private void UpdateDialogueSpotlight(float dt)
        {
            if (dialogueOverlay == null || !dialogueOverlay.activeSelf) return;
            _dlgAnimTime += Mathf.Min(dt, 0.1f);
            if (dlgHighlightImage != null && dlgHighlight != null && dlgHighlight.gameObject.activeSelf)
            {
                float pulse = 0.65f + 0.35f * Mathf.Sin(_dlgAnimTime * 7f);
                dlgHighlightImage.color = new Color(1f, 0.88f, 0.22f, pulse);
            }
            if (dlgHand != null && dlgHand.gameObject.activeSelf)
            {
                float tap = Mathf.Abs(Mathf.Sin(_dlgAnimTime * 5.2f));
                dlgHand.anchoredPosition = new Vector2(HandTipOffsetX(dlgHand), HandTipOffsetY(dlgHand) - tap * 14f);
                float s = 0.90f + 0.15f * tap;
                dlgHand.localScale = new Vector3(s, s, 1f);
            }
            if (dialogueTapHintText != null)
            {
                float a = 0.55f + 0.45f * Mathf.Abs(Mathf.Sin(_dlgAnimTime * 3.2f));
                dialogueTapHintText.color = new Color(1f, 0.92f, 0.48f, a);
            }
        }

        private void OnDialogueTapClicked()
        {
            if (_dialogueQueue == null)
            {
                CloseDialogue();
                return;
            }
            _dialogueIndex++;
            if (_dialogueIndex >= _dialogueQueue.Length) CloseDialogue();
            else RefreshDialogueView();
        }

        private void CloseDialogue()
        {
            _dialogueQueue = null;
            _dialogueIndex = 0;
            if (dialogueOverlay != null) dialogueOverlay.SetActive(false);
            SyncStoryPause();
        }

        private void OnTutorialActionClicked()
        {
            if (_game == null) return;
            if (_game.TutorialStep == MergeGame.TutorialLastStep)
            {
                if (_game.ClaimTutorialGift())
                {
                    ToastActivity.Show("QUÀ TÂN THỦ! +150 Kim Cương & +15 Gem Tím!");
                }
            }
            else if (false)
            {
                _game.AckTutorialStep1();   // buoc 1: nguoi choi tu bam TIEP TUC khi da xem xong 2 thanh
            }
            else
            {
                _game.SkipTutorial();
            }
        }
    }
}
