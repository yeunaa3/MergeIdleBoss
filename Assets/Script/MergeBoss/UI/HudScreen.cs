using System.Collections.Generic;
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
        [SerializeField] private Button diamondPlusButton;
        [SerializeField] private Button purpleGemPlusButton;
        [SerializeField] private Button profileButton;
        [SerializeField] private Image profileAvatarImage;
        [SerializeField] private Text profileNameText;
        [SerializeField] private Button skillButton;
        [SerializeField] private Text skillLabel;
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
        [SerializeField] private Text tutorialText;
        [SerializeField] private Button tutorialActionButton;
        [SerializeField] private Text tutorialActionLabel;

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
        private static readonly HashSet<int> _seenMapIntros = new HashSet<int>();
        private static readonly HashSet<int> _seenBossWarnings = new HashSet<int>();
        private static bool _seenUpdateGuide;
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
                if (metaButton != null) metaButton.SetClickListener(OnMetaClicked);
                if (adBoostButton != null) adBoostButton.SetClickListener(OnAdBoostClicked);
                if (nextPhaseButton != null) nextPhaseButton.SetClickListener(OnNextPhaseClicked);
                if (heroButton != null) heroButton.SetClickListener(OnHeroClicked);
                if (shopButton != null) shopButton.SetClickListener(OnShopClicked);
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
                    if (startLoadingText != null) startLoadingText.text = "LOADING... 0%";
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
                if (unitInfoPortrait != null) unitInfoPortrait.sprite = art.Tower(tier);
                if (unitInfoName != null) unitInfoName.text = GameBalance.TowerName(tier) + "  LV." + tier;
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
                if (unitInfoStat4Text != null) unitInfoStat4Text.text = "DPS " + NumberFormat.Format(dps);
            }
            else if (_inspectMode == 2)
            {
                HeroDef hdef = _game.ActiveHeroDef;
                int hlv = _game.HeroLevel;
                bool dead = _game.HeroIsDead;
                unitInfoPanel.SetActive(true);
                if (unitInfoPortrait != null) unitInfoPortrait.sprite = art.HeroAvatar((int)_game.SelectedHero);
                if (unitInfoName != null) unitInfoName.text = hdef.Name + "  LV." + hlv + "/" + GameBalance.HeroMaxLevel;
                if (unitInfoSub != null)
                {
                    unitInfoSub.text = dead
                        ? ("DOWNED - Reviving in " + Mathf.CeilToInt(_game.HeroRespawnLeft) + "s...")
                        : (hdef.Role + "  -  Tap map to move!");
                    unitInfoSub.color = dead ? new Color(1f, 0.45f, 0.42f, 1f) : new Color(0.55f, 1f, 0.72f, 1f);
                }
                if (unitInfoStat1Icon != null) unitInfoStat1Icon.sprite = art.IconHeartSprite;
                if (unitInfoStat1Text != null)
                    unitInfoStat1Text.text = dead ? ("REV " + Mathf.CeilToInt(_game.HeroRespawnLeft) + "s") : (Mathf.CeilToInt(_game.HeroCurrentHp) + "/" + Mathf.CeilToInt(_game.HeroMaxHp));
                if (unitInfoStat2Icon != null) unitInfoStat2Icon.sprite = art.IconStatSword;
                if (unitInfoStat2Text != null) unitInfoStat2Text.text = "+" + Mathf.RoundToInt((float)((_game.HeroDamageMult - 1.0) * 100.0)) + "% DMG";
                if (unitInfoStat3Icon != null) unitInfoStat3Icon.sprite = art.IconStatSpeed;
                if (unitInfoStat3Text != null) unitInfoStat3Text.text = Mathf.RoundToInt(_game.HeroSkillCooldown) + "s CD";
                if (unitInfoStat4Icon != null) unitInfoStat4Icon.sprite = art.IconStatTarget;
                if (unitInfoStat4Text != null) unitInfoStat4Text.text = GameBalance.HeroIsRanged(_game.SelectedHero) ? "RANGED" : "MELEE";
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
            UpdateSpawnBar();
            UpdateAutoMerge();
            UpdateAdBoost();
            UpdateHeroSkillButton();
            UpdateHeroPortraitAnim(Time.unscaledDeltaTime);
            if (_inspectMode == 2) RefreshUnitInfo();
            UpdateStartOverlay(Time.unscaledDeltaTime);
            UpdateMapLoadingOverlay(Time.unscaledDeltaTime);
            UpdateDialogueSpotlight(Time.unscaledDeltaTime);
            UpdateTutorialSpotlight(Time.unscaledDeltaTime);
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
                heroPortraitLevelText.text = "LV." + _game.HeroLevel;
            if (heroButtonLabel != null) heroButtonLabel.text = "HERO";
            if (autoSkillLabel != null)
            {
                bool autoOn = _game.AutoSkillEnabled;
                autoSkillLabel.text = autoOn ? "AUTO\nON" : "AUTO\nOFF";
                if (_autoSkillBg != null) _autoSkillBg.color = autoOn ? AutoOnColor : AutoOffColor;
            }
            _skillKey = -1; // cap nhat lai ten skill neu nguoi choi vua doi Tuong!
            MapDef mdef = _game.CurrentMapDef;
            titleText.text = boss
                ? "BOSS " + _game.BossStage + "/" + _game.MaxBossStage
                : "WAVE " + _game.CurrentWave + "/" + GameBalance.WavesPerMap + "  •  " + mdef.Name;
            if (bossButtonLabel != null) bossButtonLabel.text = boss ? "FLEE" : "BOSS";

            if (nextPhaseButton != null)
            {
                bool showNext = !boss && _game.CanAdvancePhase;
                if (nextPhaseButton.gameObject.activeSelf != showNext)
                    nextPhaseButton.gameObject.SetActive(showNext);
                if (showNext && nextPhaseLabel != null)
                    nextPhaseLabel.text = "NEXT MAP";
            }

            if (metaButtonLabel != null)
            {
                var pending = _game.PendingMedals;
                metaButtonLabel.text = pending.Sign > 0
                    ? "META +" + NumberFormat.Format(pending)
                    : "META " + NumberFormat.Format(_game.Medals);
            }
            if (buyModeLabel != null)
            {
                string mode = _game.CurrentBuyMode == BuyMode.X1 ? "x1" : (_game.CurrentBuyMode == BuyMode.X10 ? "x10" : "MAX");
                buyModeLabel.text = "BUY: " + mode;
            }
            bool anyAffordable = false;
            for (int r = 0; r < upgradeRows.Length; r++)
            {
                upgradeRows[r].Refresh(_game);
                if (_game.CanBuyUpgrade((UpgradeId)r)) anyAffordable = true;
            }
            UpdateToggleLabel(anyAffordable);
            UpdateTutorialBanner();
            RefreshUnitInfo();
        }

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
            if (key == _skillKey) return;
            _skillKey = key;

            string shortName = _game.ActiveHeroDef.ActiveShort;
            if (key == -7)
            {
                skillLabel.text = "LOCKED\nSKILLS";
                if (_skillBg != null) _skillBg.color = SkillChargeColor;
            }
            else if (key >= 1000)
            {
                skillLabel.text = shortName + "\n" + (key - 1000) + "s!";
                if (_skillBg != null) _skillBg.color = SkillBuffColor;
            }
            else if (key == 999)
            {
                skillLabel.text = shortName + "\nREADY!";
                if (_skillBg != null) _skillBg.color = SkillReadyColor;
            }
            else
            {
                skillLabel.text = shortName + "\n" + key + "%";
                if (_skillBg != null) _skillBg.color = SkillChargeColor;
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

            int step = _game.TutorialStep;
            switch (step)
            {
                case 1:
                    tutorialText.text = "STEP 1/4: Towers Auto-Spawn on the map! Wait for 2 Lv.1 Towers to appear.";
                    tutorialActionLabel.text = "SKIP";
                    break;
                case 2:
                    tutorialText.text = "STEP 2/4: Drag a Tower onto another same-level Tower to MERGE!";
                    tutorialActionLabel.text = "SKIP";
                    break;
                case 3:
                    tutorialText.text = _drawerOpen
                        ? "STEP 3/4: Tap any green BUY button to purchase your first Upgrade!"
                        : "STEP 3/4: Tap 'UPGRADES' at the bottom to open the Upgrade Panel!";
                    tutorialActionLabel.text = "SKIP";
                    break;
                case 4:
                    tutorialText.text = "STEP 4/4: Recruit 4 HEROES, toggle AUTO SKILL & open SHOP Chests!";
                    tutorialActionLabel.text = "CLAIM +150G";
                    break;
            }
        }

        /// <summary>
        /// Khoet sang dung khu vuc can thao tac (4 tam Dim xung quanh + khung vien vang nhap nhay)
        /// va di chuyen ngon tay tro (Tap-Tap hoac Keo-Tha tu O A -> O B) cho bo cuc Man Hinh Ngang 1920x1080.
        /// </summary>
        private void UpdateTutorialSpotlight(float dt)
        {
            if (tutorialOverlay == null || !tutorialOverlay.activeSelf) return;
            _tutAnimTime += Mathf.Min(dt, 0.1f);

            int step = _game.TutorialStep;
            float hx0, hy0, hx1, hy1;
            float bx0 = 0.03f, by0 = 0.42f, bx1 = 0.545f, by1 = 0.62f;
            Vector2 handAnchor;
            bool isDragMode = false;
            Vector2 dragFrom = Vector2.zero;
            Vector2 dragTo = Vector2.zero;

            if (step == 1)
            {
                // Khoet sang thanh TAP! SPAWN (goc duoi-trai)
                hx0 = 0.095f; hy0 = 0.068f; hx1 = 0.430f; hy1 = 0.145f;
                bx0 = 0.22f; by0 = 0.45f; bx1 = 0.78f; by1 = 0.63f;
                handAnchor = new Vector2(0.26f, 0.105f);
            }
            else if (step == 2)
            {
                int slotA, slotB;
                bool hasPair = _game.FindMergeablePair(out slotA, out slotB);
                if (hasPair)
                {
                    // Khoet sang khu vuc giua ban do chua 8 bai dat thap & ngon tay keo tu O A -> O B!
                    hx0 = 0.12f; hy0 = 0.18f; hx1 = 0.88f; hy1 = 0.84f;
                    bx0 = 0.22f; by0 = 0.845f; bx1 = 0.78f; by1 = 0.985f;
                    isDragMode = true;
                    dragFrom = SlotAnchorCenter(slotA);
                    dragTo = SlotAnchorCenter(slotB);
                    handAnchor = dragFrom;
                }
                else
                {
                    hx0 = 0.095f; hy0 = 0.068f; hx1 = 0.430f; hy1 = 0.145f;
                    bx0 = 0.22f; by0 = 0.45f; bx1 = 0.78f; by1 = 0.63f;
                    handAnchor = new Vector2(0.26f, 0.105f);
                }
            }
            else if (step == 3)
            {
                if (!_drawerOpen)
                {
                    // Khoet sang nut UPDATE (Icon Bua nen den) o goc tren-phai
                    hx0 = 0.695f; hy0 = 0.865f; hx1 = 0.770f; hy1 = 0.992f;
                    bx0 = 0.16f; by0 = 0.44f; bx1 = 0.76f; by1 = 0.62f;
                    handAnchor = new Vector2(0.732f, 0.925f);
                }
                else
                {
                    hx0 = 0.545f; hy0 = 0.140f; hx1 = 0.990f; hy1 = 0.855f;
                    bx0 = 0.03f; by0 = 0.44f; bx1 = 0.525f; by1 = 0.62f;
                    handAnchor = new Vector2(0.89f, 0.68f);
                }
            }
            else
            {
                // Buoc 4: Khoet sang cum nut HERO / SHOP / SET nen den goc tren-phai + tay tro vao CLAIM!
                hx0 = 0.770f; hy0 = 0.865f; hx1 = 0.995f; hy1 = 0.992f;
                bx0 = 0.14f; by0 = 0.38f; bx1 = 0.86f; by1 = 0.58f;
                handAnchor = new Vector2(0.77f, 0.475f);
            }

            // Cap nhat 4 tam man toi xung quanh lo sang (vung giua trong suot, bam xuyen qua duoc!)
            SetAnchors(tutDimTop, 0f, hy1, 1f, 1f);
            SetAnchors(tutDimBottom, 0f, 0f, 1f, hy0);
            SetAnchors(tutDimLeft, 0f, hy0, hx0, hy1);
            SetAnchors(tutDimRight, hx1, hy0, 1f, hy1);

            // Khung vien sang vang nhap nhay quanh khu vuc muc tieu
            if (tutHighlight != null)
            {
                SetAnchors(tutHighlight, hx0, hy0, hx1, hy1);
                if (tutHighlightImage != null)
                {
                    float pulse = 0.65f + 0.35f * Mathf.Sin(_tutAnimTime * 7f);
                    tutHighlightImage.color = new Color(1f, 0.88f, 0.22f, pulse);
                }
            }

            if (tutorialBannerRect != null)
            {
                SetAnchors(tutorialBannerRect, bx0, by0, bx1, by1);
            }

            // Hoat anh ngon tay tro (Tap-Tap hoac Keo-Tha)
            if (tutHand != null)
            {
                if (isDragMode)
                {
                    float cyc = (_tutAnimTime * 0.72f) % 1f;
                    float moveT = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((cyc - 0.12f) / 0.66f));
                    Vector2 p = Vector2.Lerp(dragFrom, dragTo, moveT);
                    tutHand.anchorMin = p;
                    tutHand.anchorMax = p;
                    tutHand.anchoredPosition = new Vector2(26f, -32f);
                    float press = (cyc >= 0.10f && cyc <= 0.82f) ? 0.88f : 1.05f;
                    tutHand.localScale = new Vector3(press, press, 1f);
                }
                else
                {
                    float tap = Mathf.Abs(Mathf.Sin(_tutAnimTime * 5.2f));
                    tutHand.anchorMin = handAnchor;
                    tutHand.anchorMax = handAnchor;
                    tutHand.anchoredPosition = new Vector2(24f, -30f - tap * 20f);
                    float s = 0.90f + 0.16f * tap;
                    tutHand.localScale = new Vector3(s, s, 1f);
                }
            }
        }

        private Vector2 SlotAnchorCenter(int slot)
        {
            if (_game != null && _game.CurrentMapDef != null)
            {
                float[][] anchors = _game.CurrentMapDef.SlotAnchors;
                if (slot >= 0 && slot < anchors.Length)
                    return new Vector2(anchors[slot][0], anchors[slot][1]);
            }
            return new Vector2(0.5f, 0.5f);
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
            adBoostLabel.text = secs > 0 ? "x2 " + secs + "s" : "AD x2";
        }

        private void SetDrawerOpen(bool open)
        {
            _drawerOpen = open;
            if (upgradeDrawer != null) upgradeDrawer.SetActive(open);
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
            if (_drawerOpen) upgradeToggleLabel.text = "CLOSE";
            else upgradeToggleLabel.text = anyAffordable ? "UPDATE!" : "UPDATE";
        }

        private void UpdateSpawnBar()
        {
            if (_game.Mode == GameMode.Boss)
            {
                spawnFill.anchorMax = new Vector2(0.001f, 1f);
                if (_spawnKey != -5)
                {
                    _spawnKey = -5;
                    spawnText.text = "BOSS FIGHT - SPAWN PAUSED";
                }
                return;
            }

            float p = _game.SpawnProgress;
            spawnFill.anchorMax = new Vector2(Mathf.Max(0.001f, p), 1f);

            bool full = _game.BoardFull;
            int key = full ? -2 : Mathf.CeilToInt(_game.SpawnInterval * (1f - p) * 10f);
            if (key == _spawnKey) return;
            _spawnKey = key;
            spawnText.text = full
                ? "BOARD FULL - MERGE!"
                : "AUTO SPAWN  " + (key / 10f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "s";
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
                autoText.text = off == -4 ? "BOSS FIGHT - MERGE LOCKED" : "AUTO MERGE  (upgrade to unlock)";
                return;
            }

            autoFill.anchorMax = new Vector2(Mathf.Max(0.001f, p), 1f);
            int secs = Mathf.CeilToInt(GameBalance.AutoMergeInterval(_game.GetLevel(UpgradeId.AutoMerge)) * (1f - p));
            if (_autoKey == secs) return;
            _autoKey = secs;
            autoText.text = "AUTO MERGE  " + secs + "s";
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
            _game.TryBuyUpgrade(id);
        }

        private void OnBossClicked()
        {
            SetDrawerOpen(false);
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
            SetDrawerOpen(false);
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new NextPhaseButtonPressedMessage(), logger: WorldMessenger.QuietLogger);
        }

        private void OnSpawnBarClicked()
        {
            // Da bo Tap Spawn!
        }

        private void OnToggleUpgrades()
        {
            SetDrawerOpen(!_drawerOpen);
        }

        private void OnCloseUpgrades()
        {
            SetDrawerOpen(false);
        }

        private void OnSettingsClicked()
        {
            SettingsModal.Show(_game);
        }

        private void OnHeroClicked()
        {
            SetDrawerOpen(false);
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new HeroButtonPressedMessage(), logger: WorldMessenger.QuietLogger);
        }

        private void OnShopClicked()
        {
            SetDrawerOpen(false);
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new ShopButtonPressedMessage(), logger: WorldMessenger.QuietLogger);
        }

        private void OnProfileClicked()
        {
            SetDrawerOpen(false);
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new ProfileButtonPressedMessage(), logger: WorldMessenger.QuietLogger);
        }

        private void OnHeroSkillClicked()
        {
            if (_game != null && !_game.IsActiveSkillUnlocked(_game.SelectedHero))
            {
                ToastActivity.Show("Unlock Active Skill in HERO > SKILLS (1 Skill Point)!");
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

        private void UpdateStartOverlay(float dt)
        {
            if (startOverlay == null || !startOverlay.activeSelf) return;
            if (!_startLoadReady)
            {
                _startLoadProgress = Mathf.Min(1f, _startLoadProgress + dt / 1.05f);
                if (startLoadingFill != null)
                    startLoadingFill.anchorMax = new Vector2(Mathf.Max(0.015f, _startLoadProgress), 1f);
                if (startLoadingText != null)
                    startLoadingText.text = "LOADING... " + Mathf.RoundToInt(_startLoadProgress * 100f) + "%";
                if (_startLoadProgress >= 1f)
                {
                    _startLoadReady = true;
                    if (startLoadingBarRoot != null) startLoadingBarRoot.SetActive(false);
                    if (startPlayButton != null) startPlayButton.gameObject.SetActive(true);
                }
            }
            else if (startPlayButton != null)
            {
                _startPulseT += dt * 3.8f;
                float s = 1.0f + 0.042f * Mathf.Sin(_startPulseT);
                startPlayButton.transform.localScale = new Vector3(s, s, 1f);
            }
        }

        private void OnStartPlayClicked()
        {
            _startDismissed = true;
            if (startOverlay != null) startOverlay.SetActive(false);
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
            SetDrawerOpen(false);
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
            if (mapLoadBarText != null) mapLoadBarText.text = "LOADING MAP... 0%";

            mapLoadingOverlay.SetActive(true);
            SyncStoryPause();
        }

        private void UpdateMapLoadingOverlay(float dt)
        {
            if (!_mapLoadActive || mapLoadingOverlay == null || !mapLoadingOverlay.activeSelf) return;
            if (!_mapLoadReady)
            {
                _mapLoadProgress = Mathf.Min(1f, _mapLoadProgress + dt / 1.25f);
                if (mapLoadBarFill != null)
                    mapLoadBarFill.anchorMax = new Vector2(Mathf.Max(0.015f, _mapLoadProgress), 1f);
                if (mapLoadBarText != null)
                    mapLoadBarText.text = "LOADING MAP... " + Mathf.RoundToInt(_mapLoadProgress * 100f) + "%";
                if (_mapLoadProgress >= 1f)
                {
                    _mapLoadReady = true;
                    if (mapLoadBarRoot != null) mapLoadBarRoot.SetActive(false);
                    if (mapLoadContinueButton != null) mapLoadContinueButton.gameObject.SetActive(true);
                }
            }
            else if (mapLoadContinueButton != null)
            {
                _startPulseT += dt * 3.8f;
                float s = 1.0f + 0.036f * Mathf.Sin(_startPulseT);
                mapLoadContinueButton.transform.localScale = new Vector3(s, s, 1f);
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
            if (dialogueTapHintText != null) dialogueTapHintText.text = "TAP ANYWHERE TO CONTINUE";
            ApplyDialogueSpotlight(line.Focus);
        }

        private void ApplyDialogueSpotlight(GuideFocusTarget focus)
        {
            float hx0 = 0f, hy0 = 0f, hx1 = 0f, hy1 = 0f;
            bool hasSpot = focus != GuideFocusTarget.None;
            Vector2 handPos = Vector2.zero;

            switch (focus)
            {
                case GuideFocusTarget.HeroPortrait:
                    hx0 = 0.008f; hy0 = 0.014f; hx1 = 0.078f; hy1 = 0.128f;
                    handPos = new Vector2(0.043f, 0.130f);
                    break;
                case GuideFocusTarget.SpawnMergeBar:
                    hx0 = 0.080f; hy0 = 0.016f; hx1 = 0.310f; hy1 = 0.114f;
                    handPos = new Vector2(0.195f, 0.116f);
                    break;
                case GuideFocusTarget.SkillButtons:
                    hx0 = 0.858f; hy0 = 0.012f; hx1 = 0.992f; hy1 = 0.134f;
                    handPos = new Vector2(0.942f, 0.136f);
                    break;
                case GuideFocusTarget.UpdateButton:
                    hx0 = 0.694f; hy0 = 0.862f; hx1 = 0.770f; hy1 = 0.992f;
                    handPos = new Vector2(0.732f, 0.860f);
                    break;
                case GuideFocusTarget.HeroButton:
                    hx0 = 0.769f; hy0 = 0.862f; hx1 = 0.845f; hy1 = 0.992f;
                    handPos = new Vector2(0.807f, 0.860f);
                    break;
                case GuideFocusTarget.ShopButton:
                    hx0 = 0.844f; hy0 = 0.862f; hx1 = 0.920f; hy1 = 0.992f;
                    handPos = new Vector2(0.882f, 0.860f);
                    break;
                case GuideFocusTarget.MapCenter:
                    hx0 = 0.12f; hy0 = 0.28f; hx1 = 0.88f; hy1 = 0.82f;
                    handPos = new Vector2(0.50f, 0.54f);
                    break;
            }

            if (!hasSpot)
            {
                // Toi den xung quanh toan man hinh, chi tap trung vao hop hoi thoai!
                SetAnchors(dlgDimTop, 0f, 0f, 1f, 1f);
                SetAnchors(dlgDimBottom, 0f, 0f, 0f, 0f);
                SetAnchors(dlgDimLeft, 0f, 0f, 0f, 0f);
                SetAnchors(dlgDimRight, 0f, 0f, 0f, 0f);
            }
            else
            {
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
                bool showHand = hasSpot && focus != GuideFocusTarget.MapCenter;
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
                if (focus == GuideFocusTarget.MapCenter)
                    SetAnchors(dlgBoxRect, 0.125f, 0.055f, 0.875f, 0.245f);
                else
                    SetAnchors(dlgBoxRect, 0.125f, 0.165f, 0.875f, 0.355f);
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
                dlgHand.anchoredPosition = new Vector2(18f, -26f - tap * 16f);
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
            if (_game.TutorialStep == 4)
            {
                if (_game.ClaimTutorialGift())
                {
                    ToastActivity.Show("STARTER GIFT! +150 GEMS & +15 SHARDS! Try a Chest!");
                    ShopModal.Show(_game);
                }
            }
            else
            {
                _game.SkipTutorial();
            }
        }
    }
}
