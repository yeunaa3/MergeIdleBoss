using System.Collections.Generic;
using Core.Pool;
using Core.PubSub;
using MergeBoss.Core;
using MergeBoss.Data;
using MergeBoss.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ZBase.Foundation.PubSub;
using BigInteger = System.Numerics.BigInteger;

namespace MergeBoss.Arena
{
    /// <summary>
    /// Prefab dau truong (Resources/Gameplay/Arena), StageController tao/gan: nen chien truong, quai di ve thanh,
    /// thanh mau thanh, Boss, ban merge 8 o, hieu ung. Chi doc MergeGame + nghe tin nhan GameplayScope.
    /// </summary>
    public sealed class ArenaView : MonoBehaviour
    {
        sealed class Projectile
        {
            public Image Img;
            public Monster Target;   // null = Boss
            public Vector3 Start;    // diem ban ban dau (tai dau nong/tay thap)
            public Vector3 Last;     // diem dich (co ban don dau cho Da/Cau lua, hoac bam muc tieu cho Ten/Phep)
            public Vector3 Offset;   // lech ngau nhien khi ban Boss
            public float T;          // tien do bay 0..1
            public float Duration;   // tong thoi gian bay co dinh T giay!
            public float ArcHeight;  // do cao vong cung Parabol: 4 * H * u * (1 - u)
            public bool LeadAim;     // true = Ban Don Dau (Da / Cau lua bay toi vi tri tuong lai cua quai!)
            public BigInteger Damage;
            public int Tier;
            public bool IsCrit;
            public bool RotateToVelocity;
            public float SpinSpeed;
            public Color Color;
            public float TrailTimer;
        }

        sealed class BeamFx
        {
            public Image Img;
            public float Life;
            public float MaxLife;
        }

        sealed class Particle
        {
            public Image Img;
            public Vector3 Vel;
            public float Gravity;
            public float Life;
            public float MaxLife;
        }

        sealed class RingFx
        {
            public Image Img;
            public float StartSize;
            public float EndSize;
            public float Life;
            public float MaxLife;
            public float Spin;
        }

        sealed class CoinFx
        {
            public Image Img;
            public Vector3 P0;
            public Vector3 P1;
            public Vector3 P2;
            public float T;
            public float Duration;
        }

        sealed class Floater
        {
            public Text Txt;
            public Vector3 Vel;
            public float Life;
            public float MaxLife;
        }

        const float ProjectileSpeed = 1400f;
        static readonly Color GoldColor = new Color(1f, 0.85f, 0.2f, 1f);
        static readonly Color RedColor = new Color(1f, 0.38f, 0.42f, 1f);
        static readonly Color AllyBarColor = new Color(0.25f, 0.78f, 1f, 1f);
        static readonly Color IceColor = new Color(0.45f, 0.90f, 1f, 1f);
        static readonly Color WaterColor = new Color(0.28f, 0.72f, 1f, 1f);
        static readonly Color WaveBarColor = new Color(0.24f, 0.74f, 0.92f, 1f);
        static readonly Color FortressBarColor = new Color(0.88f, 0.28f, 0.22f, 1f);

        [Header("Art")]
        [SerializeField] ArtConfig art;
        [SerializeField] Image backgroundImage;
        [SerializeField] Image battlefieldImage;
        [SerializeField] Image boardBricksImage;

        [Header("Chien truong")]
        [SerializeField] RectTransform monsterRoot;
        [SerializeField] RectTransform allyRoot;
        [SerializeField] Image heroImage;
        [SerializeField] MonsterView monsterPrefab;
        [SerializeField] GameObject fortressBarGroup;
        [SerializeField] RectTransform fortressFill;
        [SerializeField] Text fortressText;

        [Header("Boss")]
        [SerializeField] GameObject bossGroup;
        [SerializeField] RectTransform hpFill;
        [SerializeField] Text hpText;
        [SerializeField] RectTransform bossRect;
        [SerializeField] Image bossImage;

        [Header("Ban merge")]
        [SerializeField] SlotView[] slots;
        [SerializeField] Image rangeCircle;

        [Header("Fx")]
        [SerializeField] RectTransform fxRoot;
        [SerializeField] Image fxImagePrefab;
        [SerializeField] Text fxTextPrefab;
        [SerializeField] Image ghostImage;
        [SerializeField] Text ghostText;
        [SerializeField] Image strikeFlash;

        sealed class MapPointerCatcher : MonoBehaviour, IPointerClickHandler
        {
            public System.Action<PointerEventData> OnClicked;
            public void OnPointerClick(PointerEventData eventData)
            {
                if (OnClicked != null) OnClicked(eventData);
            }
        }

        sealed class MapGemView
        {
            public int DropId;
            public GameObject Go;
            public RectTransform Rect;
            public Image Img;
            public float Phase;
        }

        readonly List<Projectile> _projectiles = new List<Projectile>();
        readonly List<BeamFx> _beams = new List<BeamFx>();
        readonly List<Particle> _particles = new List<Particle>();
        readonly List<RingFx> _rings = new List<RingFx>();
        readonly List<CoinFx> _coins = new List<CoinFx>();
        readonly List<Floater> _floaters = new List<Floater>();
        readonly Dictionary<Monster, MonsterView> _monsterViews = new Dictionary<Monster, MonsterView>();
        readonly Dictionary<Monster, float> _bossSkillTimers = new Dictionary<Monster, float>();
        readonly Dictionary<AllyUnit, MonsterView> _allyViews = new Dictionary<AllyUnit, MonsterView>();
        readonly Dictionary<int, MapGemView> _mapGemViews = new Dictionary<int, MapGemView>();
        readonly List<int> _gemRemoveBuf = new List<int>();
        readonly List<ISubscription> _subscriptions = new List<ISubscription>();

        MergeGame _game;
        bool _bound;
        bool _dirty = true;
        int _bossHudKey = -1;
        string _lastFortressText;
        Image _fortressFillImage;

        float _bossTime;
        float _bossFlash;
        float _bossShake;
        float _bossSpawnT = 1f;
        float _bossLunge;
        float _flashT;
        float _arenaShake;
        float _arenaShakeMag;
        Vector2 _fieldBasePos;
        bool _hasFieldBasePos;
        enum HeroAnimState { Idle = 0, Walk = 1, Attack = 2, Skill = 3, Down = 4 }

        float _heroAnimTime;
        HeroAnimState _heroAnimState = HeroAnimState.Idle;
        float _heroSkillJump;
        float _heroSkillAnimLeft;
        float _heroAttackAnimLeft;
        float _heroHitFlash;
        int _heroLastFrameKey = -1;
        RectTransform _heroHpFill;
        Image _heroHpFillImg;
        Text _heroReviveText;
        sealed class SkillZoneFx
        {
            public Image Img;
            public Image BeamImg;
            public float Life;
            public float MaxLife;
            public float SpinSpeed;
            public bool FollowHero;
            public float SparkCd;
            public Color SparkColor;
            public Vector3 WorldPos;
        }

        readonly List<SkillZoneFx> _skillZones = new List<SkillZoneFx>(8);
        bool _heroCommandMode;
        bool _heroSkillTargetMode;
        public bool SkillTargetMode { get { return _heroSkillTargetMode; } }
        Vector2 _heroBasePos;
        bool _hasHeroBasePos;

        int _dragFrom = -1;
        int _dragTier;
        int _selectedSlot = -1;

        // =====================================================================
        // Bind / huy
        // =====================================================================
        public void Bind(MergeGame game)
        {
            _game = game;

            // xoa quai xem truoc dat san trong prefab (chi de nhin trong Scene view)
            for (int i = monsterRoot.childCount - 1; i >= 0; i--) Destroy(monsterRoot.GetChild(i).gameObject);

            for (int i = 0; i < slots.Length; i++) slots[i].Init(this, i, art);
            if (fortressFill != null) _fortressFillImage = fortressFill.GetComponent<Image>();
            if (ghostImage != null) ghostImage.gameObject.SetActive(false);
            if (strikeFlash != null) strikeFlash.color = new Color(1f, 0.15f, 0.1f, 0f);

            var g = WorldMessenger.Subscriber.Scope<GameplayScope>();
            _subscriptions.Add(g.Subscribe<GameChangedMessage>(OnChanged));
            _subscriptions.Add(g.Subscribe<GameResetMessage>(OnGameReset));
            _subscriptions.Add(g.Subscribe<TowerSpawnedMessage>(OnTowerSpawned));
            _subscriptions.Add(g.Subscribe<TowerMergedMessage>(OnTowerMerged));
            _subscriptions.Add(g.Subscribe<TowerDestroyedMessage>(OnTowerDestroyed));
            _subscriptions.Add(g.Subscribe<SlotUnlockedMessage>(OnSlotUnlocked));
            _subscriptions.Add(g.Subscribe<ProjectileFiredMessage>(OnProjectileFired));
            _subscriptions.Add(g.Subscribe<BeamFiredMessage>(OnBeamFired));
            _subscriptions.Add(g.Subscribe<MonsterSpawnedMessage>(OnMonsterSpawned));
            _subscriptions.Add(g.Subscribe<MonsterDamagedMessage>(OnMonsterDamaged));
            _subscriptions.Add(g.Subscribe<MonsterKilledMessage>(OnMonsterKilled));
            _subscriptions.Add(g.Subscribe<MonsterTeleportedMessage>(OnMonsterTeleported));
            _subscriptions.Add(g.Subscribe<MonsterLeakedMessage>(OnMonsterLeaked));
            _subscriptions.Add(g.Subscribe<MonstersClearedMessage>(OnMonstersCleared));
            _subscriptions.Add(g.Subscribe<EnemyFortressDamagedMessage>(OnEnemyFortressDamaged));
            _subscriptions.Add(g.Subscribe<FortressMilestoneMessage>(OnFortressMilestone));
            _subscriptions.Add(g.Subscribe<PhaseGoalCompletedMessage>(OnPhaseGoalCompleted));
            _subscriptions.Add(g.Subscribe<PowerTileChangedMessage>(OnPowerTileChanged));
            _subscriptions.Add(g.Subscribe<SlotIceHitMessage>(OnSlotIceHit));
            _subscriptions.Add(g.Subscribe<SlotWaterSplashMessage>(OnSlotWaterSplash));
            _subscriptions.Add(g.Subscribe<BossStartedMessage>(OnBossStarted));
            _subscriptions.Add(g.Subscribe<BossDamagedMessage>(OnBossDamaged));
            _subscriptions.Add(g.Subscribe<BossWarningMessage>(OnBossWarning));
            _subscriptions.Add(g.Subscribe<BossStruckMessage>(OnBossStruck));
            _subscriptions.Add(g.Subscribe<BossFinishedMessage>(OnBossFinished));
            _subscriptions.Add(g.Subscribe<MapChangedMessage>(OnMapChanged));
            _subscriptions.Add(g.Subscribe<AllySpawnedMessage>(OnAllySpawned));
            _subscriptions.Add(g.Subscribe<AllyDamagedMessage>(OnAllyDamaged));
            _subscriptions.Add(g.Subscribe<AllyRangedShotMessage>(OnAllyRangedShot));
            _subscriptions.Add(g.Subscribe<AllyRemovedMessage>(OnAllyRemoved));
            _subscriptions.Add(g.Subscribe<AlliesClearedMessage>(OnAlliesCleared));
            _subscriptions.Add(g.Subscribe<TowerEffectMessage>(OnTowerEffect));
            _subscriptions.Add(g.Subscribe<HeroSkillCastMessage>(OnHeroSkillCast));
            _subscriptions.Add(g.Subscribe<HeroMoveCommandMessage>(OnHeroMoveCommand));
            _subscriptions.Add(g.Subscribe<HeroAttackedMessage>(OnHeroAttacked));
            _subscriptions.Add(g.Subscribe<MonsterAttackedHeroMessage>(OnMonsterAttackedHero));
            _subscriptions.Add(g.Subscribe<HeroDownedMessage>(OnHeroDowned));
            _subscriptions.Add(g.Subscribe<HeroRevivedMessage>(OnHeroRevived));
            _subscriptions.Add(g.Subscribe<MapGemCollectedMessage>(OnMapGemCollected));
            _subscriptions.Add(g.Subscribe<TowerSelectedMessage>(OnExternalTowerSelected));
            _subscriptions.Add(g.Subscribe<HeroInspectSelectedMessage>(OnHeroInspectSelected));
            _subscriptions.Add(g.Subscribe<HeroSkillButtonPressedMessage>(OnHeroSkillButtonForTarget));
            _bound = true;

            if (rangeCircle != null && art != null && art.RangeCircleSprite != null)
                rangeCircle.sprite = art.RangeCircleSprite;
            if (battlefieldImage != null)
            {
                battlefieldImage.raycastTarget = true;
                Button oldBtn = battlefieldImage.GetComponent<Button>();
                if (oldBtn != null) Destroy(oldBtn);
                MapPointerCatcher catcher = battlefieldImage.GetComponent<MapPointerCatcher>();
                if (catcher == null) catcher = battlefieldImage.gameObject.AddComponent<MapPointerCatcher>();
                catcher.OnClicked = OnMapBackgroundPointerClick;
            }
            BuildHeroOverheadHpBar();
            ClearSlotSelection(true);
            ApplyMapVisuals();
            if (_game.Mode == GameMode.Boss) _bossSpawnT = 0f;
            Refresh();
        }

        void ApplyMapVisuals()
        {
            if (_game == null || art == null) return;
            int mapId = _game.CurrentMap;
            MapDef def = _game.CurrentMapDef;

            Sprite mapSp = art.MapSprite(mapId);
            if (battlefieldImage != null && mapSp != null) battlefieldImage.sprite = mapSp;
            if (backgroundImage != null && mapSp != null) backgroundImage.sprite = mapSp;

            // Dat 6..10 O dat thap TRUC TIEP len dung vi tri cua Map hien tai (Map 1=6, Map 2=7, Map 3=8, Map 4=9, Map 5=10)!
            if (slots != null && def != null && def.SlotAnchors != null)
            {
                int mapSlots = def.SlotAnchors.Length;
                for (int i = 0; i < slots.Length; i++)
                {
                    bool active = i < mapSlots;
                    slots[i].gameObject.SetActive(active);
                    if (!active) continue;

                    RectTransform rt = slots[i].Rect;
                    Vector2 a = new Vector2(def.SlotAnchors[i][0], def.SlotAnchors[i][1]);
                    rt.anchorMin = a;
                    rt.anchorMax = a;
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.anchoredPosition = Vector2.zero;
                    rt.sizeDelta = new Vector2(124f, 112f);
                }
            }

            // Dat Nhan vat chinh (Hero) dung gac ngay tai diem thu thanh cua Map hien tai!
            if (heroImage != null && def != null && def.HeroStand != null)
            {
                RectTransform hrt = heroImage.rectTransform;
                Vector2 ha = new Vector2(def.HeroStand[0], def.HeroStand[1]);
                hrt.anchorMin = ha;
                hrt.anchorMax = ha;
                hrt.anchoredPosition = Vector2.zero;
                _heroBasePos = Vector2.zero;
                _hasHeroBasePos = true;
            }
            _lastFortressText = null;
        }

        void OnDestroy()
        {
            for (int i = 0; i < _subscriptions.Count; i++) _subscriptions[i].Dispose();
            _subscriptions.Clear();
        }

        // =====================================================================
        // Tick moi frame (do StageController goi)
        // =====================================================================
        /// <summary>Nhap nhay 2 thap cung cap THAP NHAT co the ghep khi nguoi choi quen 2 giay (MergeGame.MergeHintA/B).</summary>
        float _nextPreviewRing;
        void UpdateMergeHint()
        {
            if (slots == null || _game == null) return;
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] == null) continue;
                slots[i].SetMergeHint(!SlotView.Frozen && (i == _game.MergeHintA || i == _game.MergeHintB));
                slots[i].SetSpawnPreview(!SlotView.Frozen && i == _game.NextSpawnSlot);
            }
            // Vong tron xanh thu nho dan vao o sap sinh thap (de nguoi choi thay ro "thap se roi o day")
            int ns = SlotView.Frozen ? -1 : _game.NextSpawnSlot;
            if (ns >= 0 && Time.unscaledTime >= _nextPreviewRing)
            {
                _nextPreviewRing = Time.unscaledTime + 0.6f;
                SpawnRing(SlotLocal(ns), new Color(0.4f, 1f, 0.5f, 1f), 230f, 60f, 0.55f);
            }
        }

        public void Tick(float dt)
        {
            if (!_bound) return;
            if (monsterRoot != null && monsterRoot.rect.width > 100f && monsterRoot.rect.height > 100f)
                _game.ArenaAspect = monsterRoot.rect.height / monsterRoot.rect.width;
            if (_dirty)
            {
                _dirty = false;
                Refresh();
            }
            UpdateMergeHint();
            UpdatePhaseProgressBar();
            if (_game.HasPowerTileMechanic || _game.HasIceFreezeMechanic || _game.HasOverheatMechanic)
                UpdateSlotChapterStates();
            if (_game.Mode == GameMode.Boss)
            {
                UpdateBossHud();
                UpdateWarnLabels();
                UpdateBoss(dt);
            }
            else
            {
                UpdateMonsters();
            }
            if (_game.Allies.Count > 0 || _allyViews.Count > 0) UpdateAllies();
            UpdateHeroVisual(dt);
            UpdateMapGems(dt);
            UpdateArenaShake(dt);
            SlotView.Frozen = _game.TutorialFreeze && _game.IsTutorialActive;
            float fdt = (_game.TutorialFreeze && _game.IsTutorialActive) ? 0f : dt;   // huong dan dang dong bang: dan / tia / hieu ung dung hinh (quai van chay anim)
            UpdateProjectiles(fdt);
            UpdateBeams(fdt);
            UpdateSkillZones(fdt);
            UpdateRings(dt);
            UpdateCoins(fdt);
            UpdateParticles(dt);
            UpdateFloaters(fdt);
        }

        void ShakeArena(float duration, float magnitude)
        {
            _arenaShake = Mathf.Max(_arenaShake, duration);
            _arenaShakeMag = Mathf.Max(_arenaShakeMag, magnitude);
        }

        void BuildHeroOverheadHpBar()
        {
            if (heroImage == null || _heroHpFill != null) return;
            var barGo = new GameObject("HeroHpBar", typeof(RectTransform), typeof(Image));
            barGo.transform.SetParent(heroImage.transform, false);
            var barRt = (RectTransform)barGo.transform;
            barRt.anchorMin = new Vector2(0.5f, 1f);
            barRt.anchorMax = new Vector2(0.5f, 1f);
            barRt.pivot = new Vector2(0.5f, 0f);
            barRt.anchoredPosition = new Vector2(0f, 4f);
            barRt.sizeDelta = new Vector2(74f, 11f);
            var bgImg = barGo.GetComponent<Image>();
            bgImg.color = new Color(0.14f, 0.12f, 0.08f, 0.92f);
            bgImg.raycastTarget = false;

            var rimGo = new GameObject("Rim", typeof(RectTransform), typeof(Image));
            rimGo.transform.SetParent(barGo.transform, false);
            var rimRt = (RectTransform)rimGo.transform;
            rimRt.anchorMin = Vector2.zero; rimRt.anchorMax = Vector2.one;
            rimRt.offsetMin = new Vector2(1.5f, 1.5f); rimRt.offsetMax = new Vector2(-1.5f, -1.5f);
            var rimImg = rimGo.GetComponent<Image>();
            rimImg.color = new Color(0.86f, 0.88f, 0.62f, 0.95f);
            rimImg.raycastTarget = false;

            var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(rimGo.transform, false);
            _heroHpFill = (RectTransform)fillGo.transform;
            _heroHpFill.anchorMin = Vector2.zero;
            _heroHpFill.anchorMax = Vector2.one;
            _heroHpFill.offsetMin = new Vector2(1.5f, 1.5f);
            _heroHpFill.offsetMax = new Vector2(-1.5f, -1.5f);
            var fillImg = fillGo.GetComponent<Image>();
            fillImg.color = new Color(0.12f, 0.88f, 0.24f, 1f);
            fillImg.raycastTarget = false;
            _heroHpFillImg = fillImg;

            // Countdown text shown when Hero collapses in place
            var revGo = new GameObject("HeroReviveTxt", typeof(RectTransform), typeof(Text));
            revGo.transform.SetParent(barGo.transform, false);
            var revRt = (RectTransform)revGo.transform;
            revRt.anchorMin = new Vector2(0.5f, 1f);
            revRt.anchorMax = new Vector2(0.5f, 1f);
            revRt.pivot = new Vector2(0.5f, 0f);
            revRt.anchoredPosition = new Vector2(0f, 3f);
            revRt.sizeDelta = new Vector2(150f, 26f);
            _heroReviveText = revGo.GetComponent<Text>();
            _heroReviveText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _heroReviveText.fontSize = 18;
            _heroReviveText.fontStyle = FontStyle.Bold;
            _heroReviveText.alignment = TextAnchor.MiddleCenter;
            _heroReviveText.color = new Color(1f, 0.82f, 0.32f, 1f);
            _heroReviveText.raycastTarget = false;
            var outl = revGo.AddComponent<Outline>();
            outl.effectColor = new Color(0.08f, 0.05f, 0.04f, 0.95f);
            outl.effectDistance = new Vector2(1.5f, -1.5f);
            revGo.SetActive(false);
        }

        void UpdateHeroVisual(float dt)
        {
            if (heroImage == null || _game == null) return;
            // Man 1 chua co Tuong tren ban do: an han (Tuong xuat hien tu Man 2)
            bool heroShown = _game.HeroUnlocked;
            if (heroImage.gameObject.activeSelf != heroShown) heroImage.gameObject.SetActive(heroShown);
            if (!heroShown) return;
            RectTransform rt = heroImage.rectTransform;

            // Position Hero live at (_game.HeroPosX, _game.HeroPosY) on the Map!
            Vector2 anc = new Vector2(_game.HeroPosX, _game.HeroPosY);
            rt.anchorMin = anc;
            rt.anchorMax = anc;
            rt.pivot = new Vector2(0.5f, 0.24f);

            if (_heroHitFlash > 0f) _heroHitFlash = Mathf.Max(0f, _heroHitFlash - dt);
            TickDelayedFx(dt);

            // Hero downed/collapsed in place while waiting to revive!
            if (_game.HeroIsDead)
            {
                _heroAnimState = HeroAnimState.Down;
                _heroAttackAnimLeft = 0f;
                _heroSkillAnimLeft = 0f;
                _heroLastFrameKey = -1;
                if (art != null)
                {
                    Sprite downSp = art.HeroClipFrame((int)_game.SelectedHero, 0, 0);
                    if (downSp != null && heroImage.sprite != downSp) heroImage.sprite = downSp;
                }
                rt.anchoredPosition = new Vector2(0f, -12f);
                rt.localRotation = Quaternion.Euler(0f, 0f, -80f);
                rt.localScale = new Vector3(0.95f, 0.95f, 1f);
                heroImage.color = new Color(0.56f, 0.56f, 0.64f, 0.78f);

                if (_heroHpFill != null && _heroHpFill.parent != null && _heroHpFill.parent.parent != null)
                {
                    Transform barTf = _heroHpFill.parent.parent;
                    barTf.localRotation = Quaternion.Euler(0f, 0f, 80f); // keep HP & timer upright!
                    barTf.localScale = Vector3.one;
                    _heroHpFill.anchorMax = new Vector2(0.001f, 1f);
                }
                if (_heroReviveText != null)
                {
                    if (!_heroReviveText.gameObject.activeSelf) _heroReviveText.gameObject.SetActive(true);
                    _heroReviveText.text = "HỒI SINH " + Mathf.CeilToInt(_game.HeroRespawnLeft) + "s";
                }
                return;
            }

            if (_heroReviveText != null && _heroReviveText.gameObject.activeSelf)
                _heroReviveText.gameObject.SetActive(false);
            rt.localRotation = Quaternion.identity;

            if (_heroAttackAnimLeft > 0f) _heroAttackAnimLeft = Mathf.Max(0f, _heroAttackAnimLeft - dt);
            if (_heroSkillAnimLeft > 0f) _heroSkillAnimLeft = Mathf.Max(0f, _heroSkillAnimLeft - dt);
            if (_heroSkillJump > 0f) _heroSkillJump = Mathf.Max(0f, _heroSkillJump - dt * 2.2f);

            // STRICT ANIMATION STATE MACHINE:
            //   1. Moving -> WALK ONLY (cancels any attack/skill anim, NEVER slashes while running!)
            //   2. Casting Active Skill -> SKILL (plays 4 frames 12..15 ONCE over 0.56s, not stuck during buff!)
            //   3. Basic Attack -> ATTACK (plays 4 frames 8..11 ONCE over 0.42s)
            //   4. Standing -> IDLE (calm breathing 0..3)
            HeroAnimState desired;
            if (_game.HeroIsLeaping)
            {
                desired = HeroAnimState.Skill;
                _heroAttackAnimLeft = 0f;
            }
            else if (_game.HeroIsMoving)
            {
                desired = HeroAnimState.Walk;
                _heroAttackAnimLeft = 0f;
                _heroSkillAnimLeft = 0f;
            }
            else if (_heroSkillAnimLeft > 0f)
            {
                desired = HeroAnimState.Skill;
            }
            else if (_heroAttackAnimLeft > 0f)
            {
                desired = HeroAnimState.Attack;
            }
            else
            {
                desired = HeroAnimState.Idle;
            }

            if (desired != _heroAnimState)
            {
                _heroAnimState = desired;
                _heroAnimTime = 0f; // Start every new clip cleanly from step 0!
            }

            int clipIdx = (int)_heroAnimState;
            int step;
            if (_heroAnimState == HeroAnimState.Skill)
            {
                float prog = 1f - (_heroSkillAnimLeft / 0.56f);
                step = Mathf.Clamp(Mathf.FloorToInt(prog * 8f), 0, 7);
            }
            else if (_heroAnimState == HeroAnimState.Attack)
            {
                float prog = 1f - (_heroAttackAnimLeft / 0.42f);
                step = Mathf.Clamp(Mathf.FloorToInt(prog * 8f), 0, 7);
            }
            else
            {
                float fps = _heroAnimState == HeroAnimState.Walk ? 20.0f : 8.4f;
                _heroAnimTime += dt * fps;
                step = Mathf.FloorToInt(_heroAnimTime) % 8;
            }

            if (art != null)
            {
                int key = ((int)_game.SelectedHero) * 32 + clipIdx * 8 + step;
                if (key != _heroLastFrameKey)
                {
                    _heroLastFrameKey = key;
                    Sprite hs = art.HeroClipFrame((int)_game.SelectedHero, clipIdx, step);
                    if (hs != null) heroImage.sprite = hs;
                }
            }

            float bob = _heroAnimState == HeroAnimState.Walk
                ? Mathf.Abs(Mathf.Sin(_heroAnimTime * Mathf.PI * 0.25f)) * 7f
                : 0f;
            float leapArc = _game.HeroIsLeaping ? Mathf.Sin(_game.HeroLeapProgress * Mathf.PI) * 145f : 0f;
            float jump = _game.HeroIsLeaping ? leapArc : (_heroAnimState == HeroAnimState.Skill ? Mathf.Sin(_heroSkillJump * Mathf.PI) * 30f : 0f);
            rt.anchoredPosition = new Vector2(0f, bob + jump);

            bool raging = _game.HeroIsRaging;
            bool buffed = _game.HeroSkillBuffLeft > 0f;
            float s = 1f + (_game.HeroIsLeaping ? 0.14f : (_heroAnimState == HeroAnimState.Skill ? 0.16f * _heroSkillJump : (raging ? 0.10f : 0f)));
            float flipX = _game.HeroFacingX >= 0f ? 1f : -1f;
            rt.localScale = new Vector3(s * flipX, s, 1f);

            // Keep overhead HP bar upright & color-coded even when Hero flips Left!
            if (_heroHpFill != null && _heroHpFill.parent != null && _heroHpFill.parent.parent != null)
            {
                Transform barTf = _heroHpFill.parent.parent;
                barTf.localRotation = Quaternion.identity;
                barTf.localScale = new Vector3(flipX, 1f, 1f);
                float ratio = Mathf.Clamp01(_game.HeroHpRatio);
                _heroHpFill.anchorMax = new Vector2(Mathf.Max(0.001f, ratio), 1f);
                if (_heroHpFillImg != null)
                {
                    _heroHpFillImg.color = ratio > 0.50f
                        ? new Color(0.12f, 0.88f, 0.24f, 1f)
                        : (ratio > 0.25f ? new Color(0.96f, 0.76f, 0.14f, 1f) : new Color(0.94f, 0.22f, 0.20f, 1f));
                }
            }

            HeroSkinDef skin = GameBalance.GetHeroSkinDef(_game.SelectedHero, _game.GetHeroSkin(_game.SelectedHero));
            Color skinCol = new Color(skin.TintR, skin.TintG, skin.TintB, 1f);
            if (_heroHitFlash > 0f)
                heroImage.color = Color.Lerp(skinCol, new Color(1f, 0.30f, 0.26f, 1f), _heroHitFlash / 0.20f);
            else if (raging)
                heroImage.color = Color.Lerp(skinCol, new Color(0.96f, 0.52f, 1f, 1f), 0.45f + 0.20f * Mathf.Sin(Time.unscaledTime * 10f));
            else
                heroImage.color = buffed ? Color.Lerp(skinCol, new Color(1f, 0.94f, 0.65f, 1f), 0.35f) : skinCol;

            if (_heroSkillTargetMode && rangeCircle != null && rangeCircle.gameObject.activeSelf)
                UpdateSkillTargetReticle();
            else if (_heroCommandMode && rangeCircle != null && rangeCircle.gameObject.activeSelf)
                UpdateHeroRangeCircle();
        }

        void OnMonsterAttackedHero(MonsterAttackedHeroMessage m)
        {
            if (m.Damage > 0.01f) _heroHitFlash = 0.20f;
            if (heroImage == null || fxRoot == null) return;
            Vector3 heroPos = fxRoot.InverseTransformPoint(heroImage.rectTransform.position) + new Vector3(0f, 22f, 0f);
            if (m.Damage <= 0.01f)
            {
                SpawnFloater(heroPos + new Vector3(0f, 28f, 0f), "MIỄN NHIỄM!", 24, new Color(0.95f, 0.55f, 1f, 1f), new Vector3(0f, 55f, 0f), 0.55f);
            }
            MonsterView mv = null;
            if (m.Attacker != null) _monsterViews.TryGetValue(m.Attacker, out mv);
            if (mv != null)
            {
                Vector3 fromPos = fxRoot.InverseTransformPoint(mv.Rect.position);
                Vector2 dirToHero = new Vector2(heroPos.x - fromPos.x, heroPos.y - fromPos.y);
                mv.TriggerAttackStrike(dirToHero, m.IsRanged);
            }

            if (m.IsRanged && mv != null)
            {
                Vector3 from = fxRoot.InverseTransformPoint(mv.Rect.position);
                Color boltCol = new Color(0.96f, 0.28f, 0.42f, 1f);
                Image img = RentImage(art.ProjectileSprite, boltCol, 20f, 20f);
                img.rectTransform.localPosition = from;
                _projectiles.Add(new Projectile
                {
                    Img = img,
                    Target = null,
                    Start = from,
                    Last = heroPos,
                    Offset = heroPos - fxRoot.InverseTransformPoint(bossRect.position),
                    T = 0f,
                    Duration = 0.24f,
                    ArcHeight = 14f,
                    LeadAim = false,
                    Tier = 5,
                    Damage = BigInteger.Zero,
                    Color = boltCol,
                });
            }
            else
            {
                Burst(heroPos, new Color(1f, 0.30f, 0.24f, 1f), 5);
            }
        }

        void OnHeroDowned(HeroDownedMessage m)
        {
            _heroCommandMode = false;
            if (rangeCircle != null) rangeCircle.gameObject.SetActive(false);
            if (heroImage == null || fxRoot == null) return;
            Vector3 p = fxRoot.InverseTransformPoint(heroImage.rectTransform.position) + new Vector3(0f, 20f, 0f);
            SpawnRing(p, new Color(0.95f, 0.22f, 0.20f, 1f), 20f, 110f, 0.42f);
            Burst(p, new Color(0.95f, 0.30f, 0.26f, 1f), 14);
            SpawnFloater(p + new Vector3(0f, 34f, 0f), "TƯỚNG GỤC!", 34, new Color(1f, 0.38f, 0.34f, 1f), new Vector3(0f, 75f, 0f), 1.15f);
        }

        void OnHeroRevived(HeroRevivedMessage m)
        {
            if (heroImage == null || fxRoot == null) return;
            Vector3 p = fxRoot.InverseTransformPoint(heroImage.rectTransform.position) + new Vector3(0f, 20f, 0f);
            SpawnRing(p, new Color(0.32f, 0.98f, 0.54f, 1f), 24f, 140f, 0.48f);
            Burst(p, GoldColor, 18);
            SpawnFloater(p + new Vector3(0f, 36f, 0f), "TƯỚNG HỒI SINH!", 34, new Color(0.45f, 1f, 0.58f, 1f), new Vector3(0f, 82f, 0f), 1.1f);
        }

        void OnHeroMoveCommand(HeroMoveCommandMessage m)
        {
            if (monsterRoot == null || fxRoot == null) return;
            Rect r = monsterRoot.rect;
            float x = Mathf.Lerp(r.xMin, r.xMax, m.NormX);
            float y = Mathf.Lerp(r.yMin, r.yMax, m.NormY);
            Vector3 p = fxRoot.InverseTransformPoint(monsterRoot.TransformPoint(new Vector3(x, y, 0f)));
            SpawnRing(p, new Color(0.32f, 0.96f, 0.52f, 1f), 16f, 78f, 0.34f);
            Burst(p, new Color(0.85f, 1f, 0.62f, 1f), 7);
        }

        private struct DelayedFx
        {
            public float T;
            public System.Action A;
        }

        private readonly List<DelayedFx> _delayedFx = new List<DelayedFx>();

        private void TickDelayedFx(float dt)
        {
            for (int i = _delayedFx.Count - 1; i >= 0; i--)
            {
                DelayedFx d = _delayedFx[i];
                d.T -= dt;
                if (d.T <= 0f)
                {
                    _delayedFx.RemoveAt(i);
                    if (d.A != null) d.A();
                }
                else _delayedFx[i] = d;
            }
        }

        void OnMonsterTeleported(MonsterTeleportedMessage m)
        {
            Color portalCol = new Color(0.72f, 0.45f, 1f, 1f);
            Vector3 a = NormToFxPos(m.FromX, m.FromY);
            Vector3 b = NormToFxPos(m.ToX, m.ToY);
            SpawnRing(a, portalCol, 14f, 70f, 0.30f);
            Burst(a, portalCol, 6);
            SpawnRing(b, portalCol, 70f, 14f, 0.30f);   // vong thu nho vao o cong ra
            Burst(b, portalCol, 8);
        }

        void OnHeroAttacked(HeroAttackedMessage m)
        {
            _heroAttackAnimLeft = 0.42f;
            if (heroImage == null || m.Target == null) return;
            Vector3 heroPos = fxRoot.InverseTransformPoint(heroImage.rectTransform.position) + new Vector3(0f, 22f, 0f);
            Vector3 tgtPos = heroPos;
            MonsterView mv;
            if (_monsterViews.TryGetValue(m.Target, out mv))
                tgtPos = fxRoot.InverseTransformPoint(mv.Rect.position);
            if (m.GoldBonus.Sign > 0)
                SpawnFloater(tgtPos + new Vector3(0f, 34f, 0f), "+" + NumberFormat.Format(m.GoldBonus), 22, GoldColor, new Vector3(0f, 60f, 0f), 0.5f);

            Color col = m.Hero == HeroId.Aldric ? GoldColor
                : (m.Hero == HeroId.Lyra ? IceColor
                : (m.Hero == HeroId.Garrick ? new Color(0.22f, 0.92f, 0.84f, 1f) : new Color(0.76f, 0.40f, 1f, 1f)));

            if (m.IsRanged)
            {
                bool isSylva = m.Hero == HeroId.Lyra;
                float flipX = _game.HeroFacingX >= 0f ? 1f : -1f;
                // Xuat phat chuan tu DAU CUNG CAO (Sylva) hoac DAU TRUONG (Aelin) theo huong Hero dang quay!
                Vector3 launchPos = isSylva
                    ? heroPos + new Vector3(flipX * 36f, 28f, 0f)
                    : heroPos + new Vector3(flipX * 30f, 26f, 0f);
                Sprite sp = isSylva ? (art.ArrowSprite ?? art.IceBoltSprite) : (art.ProjectileSprite ?? art.IceBoltSprite);
                Color projCol = isSylva ? new Color(0.86f, 0.96f, 1f, 1f) : col;
                // ArrowSprite la sprite dung (20w x 38h) -> KHONG bi det ngang, xoay chuan theo huong bay ngay frame 0!
                float pw = isSylva ? 20f : 26f;
                float ph = isSylva ? 38f : 26f;
                float dur = isSylva ? 0.20f : 0.26f;
                float arc = isSylva ? 3f : 12f;   // Sylva ban NGANG: mui ten bay gan nhu thang, khong vong len cao
                // Mui ten / dan chi roi cung dung luc THA DAY (khung 3/8 cua clip danh), khong bay ngay luc moi nhom tay
                float launchDelay = isSylva ? 0.16f : 0.12f;
                bool crit = m.IsCrit;
                Monster target = m.Target;
                System.Action launch = () =>
                {
                    Image img = RentImage(sp, projCol, pw, ph);
                    img.rectTransform.localPosition = launchPos;
                    if (isSylva)
                    {
                        Vector3 v0 = (tgtPos - launchPos) / dur + new Vector3(0f, 4f * arc / dur, 0f);
                        float ang = Mathf.Atan2(v0.y, v0.x) * Mathf.Rad2Deg - 90f;
                        img.rectTransform.localRotation = Quaternion.Euler(0f, 0f, ang);
                    }
                    else
                    {
                        img.rectTransform.localRotation = Quaternion.identity;
                    }
                    _projectiles.Add(new Projectile
                    {
                        Img = img,
                        Target = target,
                        Start = launchPos,
                        Last = tgtPos,
                        T = 0f,
                        Duration = dur,
                        ArcHeight = arc,
                        LeadAim = false,
                        Tier = isSylva ? 1 : 5,
                        Damage = BigInteger.Zero, // Damage already applied directly by MergeGame.TickHeroUnit!
                        IsCrit = crit,
                        Color = col,
                        RotateToVelocity = isSylva,
                    });
                    // loe sang dau cung / dau gay luc ban
                    SpawnRing(launchPos, col, 10f, 54f, 0.20f);
                    Burst(launchPos, col, 3);
                    // va cham: vong + tia o diem trung dich
                    _delayedFx.Add(new DelayedFx
                    {
                        T = dur,
                        A = () =>
                        {
                            SpawnRing(tgtPos, col, 12f, crit ? 92f : 62f, 0.24f);
                            Burst(tgtPos, col, crit ? 12 : 6);
                        },
                    });
                };
                _delayedFx.Add(new DelayedFx { T = launchDelay, A = launch });
            }
            else
            {
                SpawnRing(tgtPos, col, 14f, 64f, 0.22f);
                Burst(tgtPos, col, m.IsCrit ? 10 : 6);
            }
            if (m.IsCrit)
                SpawnFloater(tgtPos + new Vector3(0f, 34f, 0f), "CHÍ MẠNG!", 26, GoldColor, new Vector3(0f, 70f, 0f), 0.55f);
        }

        void UpdateMapGems(float dt)
        {
            if (_game == null || art == null || fxRoot == null) return;
            IReadOnlyList<MapGemDrop> drops = _game.MapGems;

            // Remove views for collected/expired gems
            _gemRemoveBuf.Clear();
            foreach (var kv in _mapGemViews)
            {
                bool exists = false;
                for (int i = 0; i < drops.Count; i++)
                    if (drops[i].Id == kv.Key) { exists = true; break; }
                if (!exists) _gemRemoveBuf.Add(kv.Key);
            }
            for (int i = 0; i < _gemRemoveBuf.Count; i++)
            {
                int id = _gemRemoveBuf[i];
                if (_mapGemViews[id].Go != null) Destroy(_mapGemViews[id].Go);
                _mapGemViews.Remove(id);
            }

            // Create / animate active subtle map gems
            for (int i = 0; i < drops.Count; i++)
            {
                MapGemDrop d = drops[i];
                MapGemView view;
                if (!_mapGemViews.TryGetValue(d.Id, out view))
                {
                    // KHONG gan Button / raycastTarget = false -> KHONG nhat bang chuot, HERO PHAI CHAY DEN NHAT!
                    // Khi dang chon Hero va bam ngay len vien da quy -> click xuyen xuong map de Hero chay thang toi nhat!
                    var go = new GameObject("MapGem_" + d.Id, typeof(RectTransform), typeof(Image));
                    go.transform.SetParent(slots != null && slots.Length > 0 ? slots[0].transform.parent : fxRoot, false);
                    var rt = (RectTransform)go.transform;
                    Vector2 anc = new Vector2(d.NormX, d.NormY);
                    rt.anchorMin = anc;
                    rt.anchorMax = anc;
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.anchoredPosition = Vector2.zero;
                    rt.sizeDelta = new Vector2(36f, 36f);

                    var img = go.GetComponent<Image>();
                    img.sprite = d.IsPurpleGem ? art.IconPurpleGemSprite : art.GemSprite;
                    img.preserveAspect = true;
                    img.raycastTarget = false;

                    view = new MapGemView { DropId = d.Id, Go = go, Rect = rt, Img = img, Phase = d.Id * 1.7f };
                    _mapGemViews[d.Id] = view;
                }

                view.Phase += dt * 3.2f;
                float bob = Mathf.Sin(view.Phase) * 3.5f;
                view.Rect.anchoredPosition = new Vector2(0f, bob);
                float fade = d.LifeLeft < 3f ? Mathf.Clamp01(d.LifeLeft / 3f) : 1f;
                float glint = 0.72f + 0.24f * (0.5f + 0.5f * Mathf.Sin(view.Phase * 1.6f));
                view.Img.color = new Color(1f, 1f, 1f, glint * fade);
            }
        }

        void OnMapGemCollected(MapGemCollectedMessage m)
        {
            if (monsterRoot == null || fxRoot == null) return;
            Rect r = monsterRoot.rect;
            Vector3 p = fxRoot.InverseTransformPoint(monsterRoot.TransformPoint(new Vector3(Mathf.Lerp(r.xMin, r.xMax, m.NormX), Mathf.Lerp(r.yMin, r.yMax, m.NormY), 0f)));
            Color col = m.IsPurpleGem ? new Color(0.84f, 0.42f, 1f, 1f) : new Color(0.35f, 0.90f, 1f, 1f);
            SpawnRing(p, col, 12f, 70f, 0.35f);
            Burst(p, col, 12);
            string label = m.IsPurpleGem ? ("+" + m.Amount + " GEM TÍM!") : ("+" + m.Amount + " KIM CƯƠNG!");
            SpawnFloater(p + new Vector3(0f, 18f, 0f), label, 30, col, new Vector3(0f, 80f, 0f), 0.95f);
        }

        Vector3 NormToFxPos(float nx, float ny)
        {
            if (monsterRoot == null || fxRoot == null) return Vector3.zero;
            Rect r = monsterRoot.rect;
            return fxRoot.InverseTransformPoint(monsterRoot.TransformPoint(new Vector3(Mathf.Lerp(r.xMin, r.xMax, nx), Mathf.Lerp(r.yMin, r.yMax, ny), 0f)));
        }

        void OnHeroSkillButtonForTarget(HeroSkillButtonPressedMessage msg)
        {
            if (_game == null || !_game.HeroSkillReady || _game.HeroIsDead) return;
            _heroSkillTargetMode = !_heroSkillTargetMode;
            if (_heroSkillTargetMode)
            {
                _heroCommandMode = false;
                _selectedSlot = -1;
                UpdateSkillTargetReticle();
                HeroDef def = _game.ActiveHeroDef;
                MergeBoss.UI.ToastActivity.Show("Chạm bản đồ để dùng " + def.ActiveName + "!");
            }
            else if (rangeCircle != null)
            {
                rangeCircle.gameObject.SetActive(false);
                if (art != null && art.RangeCircleSprite != null) rangeCircle.sprite = art.RangeCircleSprite;
            }
        }

        void UpdateSkillTargetReticle()
        {
            if (rangeCircle == null || _game == null) return;
            rangeCircle.gameObject.SetActive(true);
            if (art != null && art.SkillTargetReticleSprite != null) rangeCircle.sprite = art.SkillTargetReticleSprite;
            Color col = _game.SelectedHero == HeroId.Aldric ? GoldColor
                : (_game.SelectedHero == HeroId.Lyra ? IceColor
                : (_game.SelectedHero == HeroId.Garrick ? new Color(0.25f, 0.98f, 0.78f, 1f) : new Color(0.86f, 0.45f, 1f, 1f)));
            float pulse = 0.42f + 0.16f * Mathf.Sin(Time.unscaledTime * 7f);
            rangeCircle.color = new Color(col.r, col.g, col.b, pulse);

            RectTransform rt = rangeCircle.rectTransform;
            Vector2 anc = new Vector2(_game.HeroPosX, _game.HeroPosY);
            rt.anchorMin = anc;
            rt.anchorMax = anc;
            rt.anchoredPosition = Vector2.zero;
            float arenaW = monsterRoot != null && monsterRoot.rect.width > 100f ? monsterRoot.rect.width : 1920f;
            float diam = GameBalance.HeroSkillRadius(_game.SelectedHero) * arenaW * 2f;
            rt.sizeDelta = new Vector2(diam, diam);
        }

        void OnHeroSkillCast(HeroSkillCastMessage m)
        {
            _heroSkillTargetMode = false;
            if (rangeCircle != null && !_heroCommandMode && _selectedSlot < 0)
            {
                rangeCircle.gameObject.SetActive(false);
                if (art != null && art.RangeCircleSprite != null) rangeCircle.sprite = art.RangeCircleSprite;
            }

            float arenaW = monsterRoot != null && monsterRoot.rect.width > 100f ? monsterRoot.rect.width : 1920f;
            float diam = m.Radius * arenaW * 2f;
            Vector3 tp = NormToFxPos(m.TargetX, m.TargetY);
            Vector3 hp = heroImage != null ? fxRoot.InverseTransformPoint(heroImage.rectTransform.position) : tp;

            // STAGE 0: Launch / Jump start!
            if (m.Stage == 0)
            {
                _heroSkillAnimLeft = 0.56f;
                _heroAnimTime = 0f;
                if (m.Hero == HeroId.Aldric)
                {
                    // Aldric leaps into air toward target!
                    SpawnRing(hp, GoldColor, 20f, 110f, 0.30f);
                    SpawnRing(tp, GoldColor, diam * 0.35f, diam, 0.44f);
                }
                else if (m.Hero == HeroId.Lyra)
                {
                    // Sylva fires giant gleaming Frostbound Arrow from bow tip to target!
                    float flipX = _game.HeroFacingX >= 0f ? 1f : -1f;
                    Vector3 launch = hp + new Vector3(flipX * 36f, 28f, 0f);
                    Sprite sp = art.ArrowSprite ?? art.IceBoltSprite;
                    Image img = RentImage(sp, new Color(0.75f, 0.96f, 1f, 1f), 30f, 56f);
                    img.rectTransform.localPosition = launch;
                    float dur = Mathf.Max(0.25f, m.Duration);
                    float arc = 72f;
                    Vector3 v0 = (tp - launch) / dur + new Vector3(0f, 4f * arc / dur, 0f);
                    img.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(v0.y, v0.x) * Mathf.Rad2Deg - 90f);
                    _projectiles.Add(new Projectile
                    {
                        Img = img,
                        Target = null,
                        Start = launch,
                        Last = tp,
                        T = 0f,
                        Duration = dur,
                        ArcHeight = arc,
                        LeadAim = false,
                        Tier = 7,
                        Damage = BigInteger.Zero,
                        IsCrit = true,
                        Color = IceColor,
                        RotateToVelocity = true,
                    });
                    SpawnRing(launch, IceColor, 18f, 80f, 0.25f);
                }
                return;
            }

            // STAGE 1: Impact / AoE Skill Art / Orbital Sky Beam / Immortal Rage!
            _heroSkillJump = 1f;
            _heroSkillAnimLeft = 0.56f;
            _heroAnimTime = 0f;

            if (m.Hero == HeroId.Aldric)
            {
                // HOLY LEAP SLAM: Golden Crater & Cracks + Heavy Shake + Stun!
                ShakeArena(0.38f, 18f);
                SpawnRing(tp, GoldColor, 34f, diam * 1.15f, 0.40f);
                Burst(tp, GoldColor, 22);
                SpawnFloater(tp + new Vector3(0f, 42f, 0f), "ĐẬP THÁNH! CHOÁNG!", 34, GoldColor, new Vector3(0f, 85f, 0f), 1.0f);
                if (art != null && art.SkillZoneKnightSprite != null)
                {
                    Image z = RentImage(art.SkillZoneKnightSprite, Color.white, diam, diam);
                    z.rectTransform.localPosition = tp;
                    z.rectTransform.localRotation = Quaternion.identity;
                    z.transform.SetAsFirstSibling();
                    _skillZones.Add(new SkillZoneFx { Img = z, Life = Mathf.Max(1.6f, m.Duration), MaxLife = Mathf.Max(1.6f, m.Duration), SpinSpeed = 0f, WorldPos = tp, SparkColor = GoldColor });
                }
            }
            else if (m.Hero == HeroId.Lyra)
            {
                // FROSTBOUND ARROW IMPACT: Crystalline Snowflake Freeze Zone!
                ShakeArena(0.22f, 9f);
                SpawnRing(tp, IceColor, 28f, diam * 1.1f, 0.36f);
                Burst(tp, IceColor, 20);
                SpawnFloater(tp + new Vector3(0f, 38f, 0f), "ĐÓNG BĂNG!", 34, IceColor, new Vector3(0f, 80f, 0f), 1.0f);
                if (art != null && art.SkillZoneFrostSprite != null)
                {
                    Image z = RentImage(art.SkillZoneFrostSprite, Color.white, diam, diam);
                    z.rectTransform.localPosition = tp;
                    z.rectTransform.localRotation = Quaternion.identity;
                    z.transform.SetAsFirstSibling();
                    _skillZones.Add(new SkillZoneFx { Img = z, Life = m.Duration, MaxLife = m.Duration, SpinSpeed = 12f, WorldPos = tp, SparkColor = IceColor });
                }
            }
            else if (m.Hero == HeroId.Garrick)
            {
                // CELESTIAL ENERGY BEAM: Spinning Arcane Ground Circle + Sky-to-Ground Energy Pillar!
                ShakeArena(0.28f, 11f);
                Color beamCol = new Color(0.25f, 0.98f, 0.78f, 1f);
                SpawnRing(tp, beamCol, 30f, diam * 1.15f, 0.42f);
                Burst(tp, beamCol, 18);
                SpawnFloater(tp + new Vector3(0f, 52f, 0f), "TRỤ SÁNG!", 34, beamCol, new Vector3(0f, 85f, 0f), 1.05f);
                if (art != null && art.SkillZoneBeamGroundSprite != null)
                {
                    Image ground = RentImage(art.SkillZoneBeamGroundSprite, Color.white, diam, diam);
                    ground.rectTransform.localPosition = tp;
                    ground.rectTransform.localRotation = Quaternion.identity;
                    ground.transform.SetAsFirstSibling();

                    Image colImg = null;
                    if (art.SkillBeamColumnSprite != null)
                    {
                        float beamH = 980f;
                        colImg = RentImage(art.SkillBeamColumnSprite, new Color(1f, 1f, 1f, 0.46f), diam * 0.46f, beamH);
                        colImg.rectTransform.localPosition = tp + new Vector3(0f, beamH * 0.46f, 0f);
                        colImg.rectTransform.localRotation = Quaternion.identity;
                    }
                    _skillZones.Add(new SkillZoneFx
                    {
                        Img = ground,
                        BeamImg = colImg,
                        Life = m.Duration,
                        MaxLife = m.Duration,
                        SpinSpeed = 34f,
                        WorldPos = tp,
                        SparkCd = 0.15f,
                        SparkColor = beamCol,
                    });
                }
            }
            else if (m.Hero == HeroId.Ignis)
            {
                // SHADOW RAGE: Swirling Immortal Violet Aura locked onto Vexia!
                ShakeArena(0.24f, 10f);
                Color rageCol = new Color(0.88f, 0.40f, 1f, 1f);
                SpawnRing(hp, rageCol, 28f, diam * 1.1f, 0.38f);
                Burst(hp, rageCol, 20);
                SpawnFloater(hp + new Vector3(0f, 44f, 0f), "CUỒNG NỘ BẤT TỬ!", 34, rageCol, new Vector3(0f, 85f, 0f), 1.1f);
                if (art != null && art.SkillZoneShadowRageSprite != null)
                {
                    Image z = RentImage(art.SkillZoneShadowRageSprite, Color.white, diam * 0.78f, diam * 0.78f);
                    z.rectTransform.localPosition = hp;
                    z.rectTransform.localRotation = Quaternion.identity;
                    z.transform.SetAsFirstSibling();
                    _skillZones.Add(new SkillZoneFx
                    {
                        Img = z,
                        Life = m.Duration,
                        MaxLife = m.Duration,
                        SpinSpeed = 95f,
                        FollowHero = true,
                        WorldPos = hp,
                        SparkCd = 0.18f,
                        SparkColor = rageCol,
                    });
                }
            }
        }

        void UpdateSkillZones(float dt)
        {
            for (int i = _skillZones.Count - 1; i >= 0; i--)
            {
                SkillZoneFx z = _skillZones[i];
                z.Life -= dt;
                if (z.Life <= 0f)
                {
                    _skillZones.RemoveAt(i);
                    if (z.Img != null) { z.Img.rectTransform.localRotation = Quaternion.identity; ReturnFx(z.Img); }
                    if (z.BeamImg != null) { z.BeamImg.rectTransform.localRotation = Quaternion.identity; ReturnFx(z.BeamImg); }
                    continue;
                }

                float fade = z.Life < 0.45f ? Mathf.Clamp01(z.Life / 0.45f) : 1f;
                if (z.FollowHero && heroImage != null)
                    z.WorldPos = fxRoot.InverseTransformPoint(heroImage.rectTransform.position);

                if (z.Img != null)
                {
                    z.Img.rectTransform.localPosition = z.WorldPos;
                    if (Mathf.Abs(z.SpinSpeed) > 0.01f) z.Img.rectTransform.Rotate(0f, 0f, z.SpinSpeed * dt);
                    // Hoa mem vao nen map (0.50 alpha) de khong bi choi mat ma van ro pham vi!
                    z.Img.color = new Color(1f, 1f, 1f, fade * 0.50f);
                }

                if (z.BeamImg != null)
                {
                    float pulse = 0.90f + 0.12f * Mathf.Sin(Time.unscaledTime * 14f);
                    z.BeamImg.rectTransform.localScale = new Vector3(pulse, 1f, 1f);
                    z.BeamImg.color = new Color(1f, 1f, 1f, fade * 0.44f);
                }

                if (z.BeamImg != null || z.FollowHero)
                {
                    z.SparkCd -= dt;
                    if (z.SparkCd <= 0f)
                    {
                        z.SparkCd = 0.22f;
                        Burst(z.WorldPos + new Vector3(Random.Range(-24f, 24f), Random.Range(-10f, 14f), 0f), z.SparkColor, 3);
                    }
                }
            }
        }

        void UpdateArenaShake(float dt)
        {
            if (battlefieldImage == null) return;
            RectTransform rt = battlefieldImage.rectTransform;
            if (!_hasFieldBasePos)
            {
                _fieldBasePos = rt.anchoredPosition;
                _hasFieldBasePos = true;
            }
            if (_arenaShake > 0f)
            {
                _arenaShake = Mathf.Max(0f, _arenaShake - dt);
                float s = _arenaShakeMag * (_arenaShake > 0f ? 1f : 0f);
                rt.anchoredPosition = _fieldBasePos + new Vector2(Random.Range(-s, s), Random.Range(-s, s));
                if (_arenaShake <= 0f)
                {
                    _arenaShakeMag = 0f;
                    rt.anchoredPosition = _fieldBasePos;
                }
            }
        }

        void Refresh()
        {
            PlayerData d = _game.Data;
            bool boss = _game.Mode == GameMode.Boss;

            bossGroup.SetActive(boss);
            monsterRoot.gameObject.SetActive(!boss);
            if (boss)
            {
                Sprite s = art.Boss(_game.BossStage);
                if (bossImage.sprite != s) bossImage.sprite = s;
                hpFill.anchorMax = new Vector2(Mathf.Max(0.001f, NumberFormat.Ratio(_game.BossHp, _game.BossMaxHp)), 1f);
                _bossHudKey = -1;
            }

            int mapSlots = _game.MapTotalSlots;
            int unlockedCount = _game.EffectiveUnlockedSlots;
            for (int i = 0; i < slots.Length; i++)
            {
                if (i >= mapSlots) continue;
                bool unlocked = _game.IsUnlocked(i);
                int tier = unlocked ? _game.TierAt(i) : 0;

                string cost = null;
                bool afford = false;
                if (!unlocked && i == unlockedCount)
                {
                    BigInteger c = GameBalance.SlotUnlockCost(i);
                    cost = "MỞ " + NumberFormat.Format(c);
                    afford = d.Gold >= c;
                }

                bool highlight = !boss && _dragFrom >= 0 && i != _dragFrom && unlocked && tier > 0
                    && tier == _dragTier && tier < GameBalance.MaxTier;
                slots[i].SetState(unlocked, tier, cost, afford, highlight, i == _dragFrom, _game.CurrentMap);
                slots[i].SetWarning(boss && _game.IsWarned(i), _game.BossWarnTimeLeft);
            }
            UpdateSlotChapterStates();
            if (_selectedSlot >= 0) UpdateRangeCircleVisual();
        }

        void UpdateSlotChapterStates()
        {
            int mapSlots = _game.MapTotalSlots;
            int powerSlot = _game.PowerSlot;
            float powerMul = _game.CurrentPowerTileSpeedMul;
            for (int i = 0; i < slots.Length && i < mapSlots; i++)
            {
                bool unlocked = _game.IsUnlocked(i);
                slots[i].SetChapterState(
                    unlocked,
                    i == powerSlot,
                    powerMul,
                    _game.FreezeHitsAt(i),
                    _game.HeatAt(i),
                    _game.IsOverheatedAt(i));
            }
        }

        void UpdatePhaseProgressBar()
        {
            if (fortressBarGroup != null && fortressBarGroup.activeSelf)
                fortressBarGroup.SetActive(false); // Da chuyen sang hien thi ♥ 10 Mau & WAVE 1/10 goc tren-trai kieu Empire Warriors!
        }

        void UpdateBossHud()
        {
            int key = Mathf.CeilToInt(_game.BossTimeLeft * 10f);
            if (key == _bossHudKey) return;
            _bossHudKey = key;
            hpText.text = (key / 10f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "s    "
                + NumberFormat.Format(_game.BossHp) + " / " + NumberFormat.Format(_game.BossMaxHp);
        }

        /// <summary>Dem nguoc tren cac o sap bi Boss dap.</summary>
        void UpdateWarnLabels()
        {
            if (!_game.IsBossWarning) return;
            for (int i = 0; i < slots.Length; i++)
            {
                if (_game.IsWarned(i)) slots[i].SetWarning(true, _game.BossWarnTimeLeft);
            }
        }

        void UpdateBoss(float dt)
        {
            _bossTime += dt;
            float bob = Mathf.Sin(_bossTime * 2.2f) * 14f;
            float shakeX = 0f;
            if (_bossShake > 0f)
            {
                _bossShake -= dt;
                shakeX = Mathf.Sin(_bossTime * 90f) * 14f * Mathf.Clamp01(_bossShake / 0.12f);
            }

            float spawnScale = 1f;
            if (_bossSpawnT < 1f)
            {
                _bossSpawnT = Mathf.Min(1f, _bossSpawnT + dt * 2.2f);
                spawnScale = EaseOutBack(_bossSpawnT);
            }

            // Boss "gong" suc khi sap dap (charge) roi lao xuong (lunge)
            float charge = _game.BossWarnProgress;
            float lunge = 0f;
            if (_bossLunge > 0f)
            {
                _bossLunge = Mathf.Max(0f, _bossLunge - dt);
                lunge = Mathf.Sin((1f - _bossLunge / 0.35f) * Mathf.PI);
            }
            shakeX += Mathf.Sin(_bossTime * 60f) * 7f * charge;

            float breathe = 1f + 0.025f * Mathf.Sin(_bossTime * 4.4f) + 0.08f * charge + 0.2f * lunge;
            bossRect.anchoredPosition = new Vector2(shakeX, bob - 70f * lunge);
            bossRect.localScale = Vector3.one * (spawnScale * breathe);

            Color tint = Color.Lerp(Color.white, new Color(1f, 0.6f, 0.5f, 1f), charge);
            if (_bossFlash > 0f)
            {
                _bossFlash -= dt;
                tint = Color.Lerp(tint, new Color(1f, 0.45f, 0.45f, 1f), Mathf.Clamp01(_bossFlash / 0.12f));
            }
            bossImage.color = tint;

            if (_flashT > 0f && strikeFlash != null)
            {
                _flashT = Mathf.Max(0f, _flashT - dt * 2.5f);
                strikeFlash.color = new Color(1f, 0.15f, 0.1f, _flashT * 0.45f);
            }
        }

        static float EaseOutBack(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float x = t - 1f;
            return 1f + c3 * x * x * x + c1 * x * x;
        }

        // ---------------- Quai ----------------
        static readonly string[] MapBossSkillLabels =
        {
            "ĐẬP CHÙY!",
            "ĐẬP NÁT GIÁP!",
            "ĐỘNG ĐẤT BĂNG!",
            "BÙNG NỔ PHÉP XANH!",
            "ĐẠI HỌA DUNG NHAM!",
        };

        void UpdateMonsters()
        {
            IReadOnlyList<Monster> list = _game.Monsters;
            for (int i = 0; i < list.Count; i++)
            {
                Monster m = list[i];
                MonsterView v;
                if (!_monsterViews.TryGetValue(m, out v)) v = CreateMonsterView(m);
                PositionMonster(m, v);
                v.SetHp(NumberFormat.Ratio(m.Hp, m.MaxHp));
                v.SetStatusTint(m.SlowTimer > 0f, m.BurnTimer > 0f);

                if (m.IsFinalBoss)
                {
                    float cd;
                    if (!_bossSkillTimers.TryGetValue(m, out cd)) cd = 3.2f;
                    cd -= Time.deltaTime;
                    if (cd <= 0f)
                    {
                        cd = 5.5f;
                        v.TriggerSkillAnim(0.82f);
                        Vector3 bp = fxRoot.InverseTransformPoint(v.Rect.position);
                        int bi = Mathf.Clamp(GameBalance.ThemeOf(_game.CurrentMap) - 1, 0, MapBossSkillLabels.Length - 1);
                        Color ringCol = bi == 1 ? IceColor : (bi == 2 ? new Color(0.28f, 0.90f, 0.98f, 1f) : new Color(1f, 0.36f, 0.16f, 1f));
                        SpawnRing(bp, ringCol, 36f, 260f, 0.45f);
                        SpawnRing(bp, GoldColor, 22f, 175f, 0.34f);
                        SpawnFloater(bp + new Vector3(0f, 58f, 0f), MapBossSkillLabels[bi], 40, ringCol, new Vector3(0f, 95f, 0f), 1.05f);
                    }
                    _bossSkillTimers[m] = cd;
                }
            }
        }

        static Vector2 EvaluateMapPath(float[][] pts, float t)
        {
            if (pts == null || pts.Length == 0) return new Vector2(0.5f, 0.5f);
            if (pts.Length == 1) return new Vector2(pts[0][0], pts[0][1]);
            t = Mathf.Clamp01(t);

            float[] sx, sy;
            GameBalance.SampleSmoothPath(pts, 12, out sx, out sy);
            int n = sx != null ? sx.Length : 0;
            if (n <= 1) return new Vector2(pts[0][0], pts[0][1]);

            float totalLen = 0f;
            for (int i = 0; i < n - 1; i++)
            {
                float dx = sx[i + 1] - sx[i];
                float dy = sy[i + 1] - sy[i];
                totalLen += Mathf.Sqrt(dx * dx + dy * dy);
            }
            if (totalLen <= 0.0001f) return new Vector2(sx[0], sy[0]);

            float target = t * totalLen;
            float acc = 0f;
            for (int i = 0; i < n - 1; i++)
            {
                float dx = sx[i + 1] - sx[i];
                float dy = sy[i + 1] - sy[i];
                float seg = Mathf.Sqrt(dx * dx + dy * dy);
                if (acc + seg >= target || i == n - 2)
                {
                    float localT = seg > 0.0001f ? Mathf.Clamp01((target - acc) / seg) : 0f;
                    return new Vector2(sx[i] + dx * localT, sy[i] + dy * localT);
                }
                acc += seg;
            }
            return new Vector2(sx[n - 1], sy[n - 1]);
        }

        MonsterView CreateMonsterView(Monster m)
        {
            MonsterView v = RentFx(monsterPrefab, monsterRoot);
            // Tang gap doi kich thuoc quai (2x) de nhin ro net tren ban do 16:9!
            float bossScale = m.IsFinalBoss ? 1.58f : (m.IsMiniBoss ? 1.24f : 1.0f);
            // Cung 1 bo art thi cung 1 kich thuoc: khong con to/nho theo loai hay theo cap (truoc day Type.Scale x cap lam quai lech nhau)
            const float UniformMonsterScale = 0.72f;
            float scale = UniformMonsterScale * bossScale;
            if (m.IsFinalBoss)
            {
                v.SetupDirectionalAnimated(
                    art.MapBossFrontAnim(_game.CurrentMap),
                    art.MapBossBackAnim(_game.CurrentMap),
                    scale,
                    new Color(1f, 0.24f, 0.22f, 1f),
                    6.5f);
                _bossSkillTimers[m] = 3.2f;
            }
            else
            {
                Color? hpCol = m.IsMiniBoss ? new Color(1f, 0.62f, 0.16f, 1f) : (Color?)null;
                v.SetupDirectional(art.MonsterFront(m.Species), art.MonsterBack(m.Species), scale, hpCol);
                v.SetupStates(art.MonsterFrontWalkB(m.Species), art.MonsterBackWalkB(m.Species),
                    art.MonsterWindup(m.Species), art.MonsterPunch(m.Species));
            }
            _monsterViews[m] = v;
            return v;
        }

        void PositionMonster(Monster m, MonsterView v)
        {
            Rect r = monsterRoot.rect;
            MapDef def = _game.CurrentMapDef;
            int pi = (def.Paths != null && def.Paths.Length > 0) ? (m.PathIndex % def.Paths.Length) : 0;
            float[][] path = def.Paths[pi];
            float aspect = _game.ArenaAspect > 0.2f ? _game.ArenaAspect : (9f / 16f);
            float nx, ny, ax, ay;
            GameBalance.EvaluateMapPathLane(path, m.Progress, m.Lane, aspect, out nx, out ny);
            GameBalance.EvaluateMapPathLane(path, Mathf.Min(1f, m.Progress + 0.018f), m.Lane, aspect, out ax, out ay);
            Vector2 norm = new Vector2(nx, ny);
            Vector2 moveDir = new Vector2(ax - nx, ay - ny);
            if (moveDir.sqrMagnitude > 0.000001f) v.SetDirection(moveDir);

            float x = Mathf.Lerp(r.xMin, r.xMax, norm.x);
            float y = Mathf.Lerp(r.yMin, r.yMax, norm.y);
            if (m.StunTimer > 0f)
            {
                // Dang bi DONG BANG (Sylva) hoac CHOANG (Aldric) -> DUNG IM, khong nhun di bo!
                float shake = m.IsFrozen ? 0f : Mathf.Sin(Time.time * 28f + m.Id) * 2.5f;
                v.Rect.anchoredPosition = new Vector2(x + shake, y);
                v.SetCombatStance(false, Vector2.zero);
            }
            else if (m.EngagingHero)
            {
                // Dang dung giao tranh voi Hero -> DUNG nhun di bo, xoay mat thang ve phia Hero!
                Vector2 dirToHero = new Vector2(_game.HeroPosX - norm.x, _game.HeroPosY - norm.y);
                v.Rect.anchoredPosition = new Vector2(x, y);
                v.SetCombatStance(true, dirToHero);
            }
            else
            {
                float phase = Time.time * (5.5f + 2.5f * m.Speed) + m.Id * 1.9f;
                float hop = Mathf.Abs(Mathf.Sin(phase)) * 4f;
                v.Rect.anchoredPosition = new Vector2(x, y + hop);
                v.SetCombatStance(false, Vector2.zero);
                v.SetWaddle(phase, 5.5f);
            }
            v.SetStatusTint(m.SlowTimer > 0f, m.BurnTimer > 0f, m.StunTimer > 0f, m.StunTimer > 0f && m.IsFrozen);
        }

        void RemoveMonsterView(Monster m)
        {
            _bossSkillTimers.Remove(m);
            MonsterView v;
            if (!_monsterViews.TryGetValue(m, out v)) return;
            _monsterViews.Remove(m);
            ReturnFx(v);
        }

        // ---------------- Linh quan ta (Map 2 - Cong thanh) ----------------
        void UpdateAllies()
        {
            IReadOnlyList<AllyUnit> list = _game.Allies;
            for (int i = 0; i < list.Count; i++)
            {
                AllyUnit u = list[i];
                MonsterView v;
                if (!_allyViews.TryGetValue(u, out v)) v = CreateAllyView(u);
                PositionAlly(u, v);
                v.SetHp(NumberFormat.Ratio(u.Hp, u.MaxHp));
            }
        }

        MonsterView CreateAllyView(AllyUnit u)
        {
            RectTransform parent = allyRoot != null ? allyRoot : monsterRoot;
            MonsterView v = RentFx(monsterPrefab, parent);
            // Kich thuoc linh tang nhe theo cap Doanh trai (Tier 1 nho gon -> Tier 12 Chien than oai ve)
            v.Setup(art.Soldier(u.Tier), 0.62f + 0.03f * u.Tier, AllyBarColor);
            _allyViews[u] = v;
            return v;
        }

        void PositionAlly(AllyUnit u, MonsterView v)
        {
            RectTransform root = allyRoot != null ? allyRoot : monsterRoot;
            Rect r = root.rect;
            MapDef def = _game.CurrentMapDef;
            Vector2 norm = EvaluateMapPath(def.Paths[0], u.Progress);
            float x = Mathf.Lerp(r.xMin, r.xMax, norm.x);
            float y = Mathf.Lerp(r.yMin, r.yMax, norm.y);
            float phase = Time.time * (7.5f + 2.5f * u.Speed) + u.Id * 1.7f;
            float hop = Mathf.Abs(Mathf.Sin(phase)) * 10f;
            v.Rect.anchoredPosition = new Vector2(x, y + hop);
            v.SetWaddle(phase, 7.5f);
        }

        void RemoveAllyView(AllyUnit u)
        {
            MonsterView v;
            if (!_allyViews.TryGetValue(u, out v)) return;
            _allyViews.Remove(u);
            ReturnFx(v);
        }

        void OnAllySpawned(AllySpawnedMessage m)
        {
            if (m.Unit.SourceSlot >= 0 && m.Unit.SourceSlot < slots.Length)
                slots[m.Unit.SourceSlot].Kick();
            if (!_allyViews.ContainsKey(m.Unit)) PositionAlly(m.Unit, CreateAllyView(m.Unit));
        }

        void OnAllyDamaged(AllyDamagedMessage m)
        {
            MonsterView v;
            if (_allyViews.TryGetValue(m.Unit, out v))
            {
                v.Flash();
                v.Punch(1f); // lao len giao tranh
                Vector3 p = fxRoot.InverseTransformPoint(v.Rect.position);
                SpawnSlash(p + new Vector3(0f, 34f, 0f), art.TowerColor(m.Unit.Tier));
            }
        }

        void OnAllyRangedShot(AllyRangedShotMessage m)
        {
            MonsterView av;
            Color col = art.TowerColor(m.Unit.Tier);
            if (_allyViews.TryGetValue(m.Unit, out av))
            {
                av.Punch(0.6f);
                Vector3 from = fxRoot.InverseTransformPoint(av.Rect.position);
                SpawnRing(from + new Vector3(0f, 24f, 0f), col, 16f, 64f, 0.16f);
            }
            MonsterView mv;
            if (m.Target != null && _monsterViews.TryGetValue(m.Target, out mv))
            {
                Vector3 to = fxRoot.InverseTransformPoint(mv.Rect.position);
                SpawnRing(to, col, 22f, 105f, 0.22f);
                Burst(to, col, 5);
            }
        }

        void OnTowerEffect(TowerEffectMessage m)
        {
            if (m.Target == null) return;
            MonsterView mv;
            if (!_monsterViews.TryGetValue(m.Target, out mv)) return;
            Vector3 p = fxRoot.InverseTransformPoint(mv.Rect.position);
            if (m.Tag == "AOE")
            {
                SpawnRing(p, new Color(1f, 0.42f, 0.12f, 1f), 40f, 250f, 0.32f);
                SpawnRing(p, GoldColor, 20f, 165f, 0.22f);
                Burst(p, new Color(1f, 0.55f, 0.16f, 1f), 10);
            }
            else if (m.Tag == "SLOW")
            {
                SpawnRing(p, IceColor, 24f, 135f, 0.26f);
                Burst(p, IceColor, 5);
            }
            else if (m.Tag == "KNOCK")
            {
                Burst(p, new Color(0.82f, 0.78f, 0.72f, 1f), 6);
                SpawnRing(p, Color.white, 20f, 95f, 0.18f);
            }
            else if (m.Tag == "CRIT")
            {
                SpawnRing(p, GoldColor, 30f, 175f, 0.28f);
                SpawnFloater(p + new Vector3(0f, 34f, 0f), "CHÍ MẠNG!", 28, GoldColor, new Vector3(0f, 95f, 0f), 0.55f);
            }
            else if (m.Tag == "ZAP")
            {
                SpawnRing(p, new Color(0.55f, 0.92f, 1f, 1f), 22f, 140f, 0.22f);
                Burst(p, GoldColor, 5);
            }
        }

        void OnAllyRemoved(AllyRemovedMessage m)
        {
            MonsterView v;
            if (_allyViews.TryGetValue(m.Unit, out v))
            {
                Vector3 p = fxRoot.InverseTransformPoint(v.Rect.position);
                Color col = art.TowerColor(m.Unit.Tier);
                Burst(p, col, m.HitTarget ? 12 : 6);
                if (m.HitTarget)
                {
                    SpawnRing(p, GoldColor, 32f, 150f, 0.28f);
                    if (m.RaidGold.Sign > 0)
                    {
                        SpawnFloater(p, "+" + NumberFormat.Format(m.RaidGold), 40, GoldColor, new Vector3(0f, 160f, 0f), 0.78f);
                        SpawnFlyingCoins(p, 2);
                    }
                }
            }
            RemoveAllyView(m.Unit);
        }

        void OnAlliesCleared(AlliesClearedMessage m)
        {
            foreach (KeyValuePair<AllyUnit, MonsterView> kv in _allyViews) ReturnFx(kv.Value);
            _allyViews.Clear();
        }

        // ---------------- Hieu ung ----------------
        /// <summary>Ban Don Dau (Lead Target): du doan vi tri cua quai tren duong cong sau leadSeconds giay!</summary>
        Vector3 PredictMonsterFxPos(Monster m, float leadSeconds)
        {
            Rect r = monsterRoot.rect;
            MapDef def = _game.CurrentMapDef;
            int pi = (def.Paths != null && def.Paths.Length > 0) ? (m.PathIndex % def.Paths.Length) : 0;
            float slowMul = m.SlowTimer > 0f ? 0.50f : 1f;
            float futureProg = Mathf.Clamp01(m.Progress + leadSeconds * m.Speed * slowMul / GameBalance.TravelSeconds(_game.CurrentMap));
            float aspect = _game.ArenaAspect > 0.2f ? _game.ArenaAspect : (9f / 16f);
            float nx, ny;
            GameBalance.EvaluateMapPathLane(def.Paths[pi], futureProg, m.Lane, aspect, out nx, out ny);
            float x = Mathf.Lerp(r.xMin, r.xMax, nx);
            float y = Mathf.Lerp(r.yMin, r.yMax, ny);
            return fxRoot.InverseTransformPoint(monsterRoot.TransformPoint(new Vector3(x, y, 0f)));
        }

        void UpdateProjectiles(float dt)
        {
            Vector3 bossLocal = fxRoot.InverseTransformPoint(bossRect.position);
            for (int i = _projectiles.Count - 1; i >= 0; i--)
            {
                Projectile p = _projectiles[i];
                p.T += dt / Mathf.Max(0.08f, p.Duration);
                float u = Mathf.Clamp01(p.T);

                if (p.Target != null)
                {
                    MonsterView v;
                    if (p.Target.Alive && _monsterViews.TryGetValue(p.Target, out v))
                    {
                        Vector3 livePos = fxRoot.InverseTransformPoint(v.Rect.position);
                        if (!p.LeadAim)
                        {
                            // Ten / Phep: bam theo muc tieu nhung bay dung thoi gian T giay theo vong cung Parabol!
                            p.Last = livePos;
                        }
                        else if (u > 0.65f)
                        {
                            // Da / Cau lua ban don dau: giu dung diem don dau, chi tinh chinh nhe 25% o cuoi neu quai bi lam cham/day lui!
                            p.Last = Vector3.Lerp(p.Last, livePos, dt * 6f);
                        }
                    }
                }
                else
                {
                    p.Last = bossLocal + p.Offset;
                }

                RectTransform rt = p.Img.rectTransform;
                Vector3 prev = rt.localPosition;

                // Cong thuc bay vong cung Parabol theo thoi gian co dinh: pos = Lerp(Start, End, u) + 4*H*u*(1-u)
                Vector3 pos = Vector3.Lerp(p.Start, p.Last, u);
                pos.y += 4f * p.ArcHeight * u * (1f - u);
                rt.localPosition = pos;

                if (p.RotateToVelocity)
                {
                    // Xoay mui ten / cau lua theo dung tiep tuyen vong cung (ban chech len -> uon dinh -> chui mui xuong!)
                    Vector3 dir = pos - prev;
                    if (dir.sqrMagnitude > 0.01f)
                        rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f);
                }
                else if (p.SpinSpeed != 0f)
                {
                    rt.Rotate(0f, 0f, p.SpinSpeed * dt);
                }

                // Duoi dan nang luong nhe (Lua/Bang/Phep co duoi ruc hon)
                p.TrailTimer -= dt;
                if (p.TrailTimer <= 0f && _particles.Count < 120)
                {
                    p.TrailTimer = p.Tier >= 5 ? 0.022f : 0.036f;
                    float dotSize = p.Tier >= 5 ? 16f : 10f;
                    Image dot = RentImage(art.ProjectileSprite, new Color(p.Color.r, p.Color.g, p.Color.b, 0.50f), dotSize, dotSize);
                    dot.rectTransform.localPosition = pos;
                    _particles.Add(new Particle { Img = dot, Vel = Vector3.zero, Gravity = 0f, Life = 0.16f, MaxLife = 0.16f });
                }

                if (p.T < 1f) continue;

                _projectiles.RemoveAt(i);
                rt.localRotation = Quaternion.identity;
                ReturnFx(p.Img);
                SpawnRing(p.Last, p.Color, 18f, 75f, 0.18f);
                if (p.Damage.Sign > 0) _game.ResolveHit(p.Target, p.Damage, p.Tier, p.IsCrit);
            }
        }

        void UpdateBeams(float dt)
        {
            for (int i = _beams.Count - 1; i >= 0; i--)
            {
                BeamFx b = _beams[i];
                b.Life -= dt;
                if (b.Life <= 0f)
                {
                    _beams.RemoveAt(i);
                    b.Img.rectTransform.localRotation = Quaternion.identity;
                    ReturnFx(b.Img);
                    continue;
                }
                Color c = b.Img.color;
                c.a = Mathf.Clamp01(b.Life / b.MaxLife);
                b.Img.color = c;
            }
        }

        void SpawnBeamSegment(Vector3 a, Vector3 b, float thickness, Color color, float life)
        {
            if (_beams.Count >= 64) return;
            Vector3 diff = b - a;
            float len = diff.magnitude;
            if (len < 2f) return;
            Image img = RentImage(null, color, len, thickness);
            RectTransform rt = img.rectTransform;
            rt.localPosition = (a + b) * 0.5f;
            rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg);
            _beams.Add(new BeamFx { Img = img, Life = life, MaxLife = life });
        }

        void SpawnLightningBolt(Vector3 a, Vector3 b, float thickness, float life)
        {
            const int segs = 5;
            Vector3 dir = b - a;
            Vector3 perp = dir.sqrMagnitude > 1f ? new Vector3(-dir.y, dir.x, 0f).normalized : Vector3.right;
            Vector3 prev = a;
            for (int s = 1; s <= segs; s++)
            {
                float t = s / (float)segs;
                Vector3 next = Vector3.Lerp(a, b, t);
                if (s < segs) next += perp * Random.Range(-34f, 34f);
                SpawnBeamSegment(prev, next, thickness * 1.9f, new Color(0.30f, 0.85f, 1f, 0.72f), life);
                SpawnBeamSegment(prev, next, thickness * 0.85f, Color.white, life);
                prev = next;
            }
        }

        void SpawnLaserBeam(Vector3 a, Vector3 b, Color outerColor, float life)
        {
            SpawnBeamSegment(a, b, 34f, new Color(outerColor.r, outerColor.g, outerColor.b, 0.55f), life);
            SpawnBeamSegment(a, b, 14f, Color.white, life);
        }

        void UpdateRings(float dt)
        {
            for (int i = _rings.Count - 1; i >= 0; i--)
            {
                RingFx r = _rings[i];
                r.Life -= dt;
                if (r.Life <= 0f)
                {
                    _rings.RemoveAt(i);
                    r.Img.rectTransform.localRotation = Quaternion.identity;
                    ReturnFx(r.Img);
                    continue;
                }
                float t = 1f - r.Life / r.MaxLife;
                float size = Mathf.Lerp(r.StartSize, r.EndSize, 1f - (1f - t) * (1f - t));
                r.Img.rectTransform.sizeDelta = new Vector2(size, size);
                if (r.Spin != 0f) r.Img.rectTransform.Rotate(0f, 0f, r.Spin * dt);
                Color c = r.Img.color;
                c.a = Mathf.Clamp01(1f - t);
                r.Img.color = c;
            }
        }

        void UpdateCoins(float dt)
        {
            for (int i = _coins.Count - 1; i >= 0; i--)
            {
                CoinFx c = _coins[i];
                c.T += dt / c.Duration;
                if (c.T >= 1f)
                {
                    _coins.RemoveAt(i);
                    ReturnFx(c.Img);
                    continue;
                }
                float u = 1f - c.T;
                Vector3 pos = u * u * c.P0 + 2f * u * c.T * c.P1 + c.T * c.T * c.P2;
                c.Img.rectTransform.localPosition = pos;
                float s = c.T < 0.7f ? (0.90f + 0.16f * Mathf.Sin(c.T * Mathf.PI)) : Mathf.Lerp(0.95f, 0.55f, (c.T - 0.7f) / 0.3f);
                c.Img.rectTransform.localScale = new Vector3(s, s, 1f);
                Color col = c.Img.color;
                col.a = c.T > 0.82f ? Mathf.Clamp01((1f - c.T) / 0.18f) : 1f;
                c.Img.color = col;
            }
        }

        void UpdateParticles(float dt)
        {
            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                Particle p = _particles[i];
                p.Life -= dt;
                if (p.Life <= 0f)
                {
                    _particles.RemoveAt(i);
                    ReturnFx(p.Img);
                    continue;
                }
                p.Vel.y -= p.Gravity * dt;
                p.Img.rectTransform.localPosition += p.Vel * dt;
                Color c = p.Img.color;
                c.a = Mathf.Clamp01(p.Life / p.MaxLife);
                p.Img.color = c;
            }
        }

        void UpdateFloaters(float dt)
        {
            for (int i = _floaters.Count - 1; i >= 0; i--)
            {
                Floater f = _floaters[i];
                f.Life -= dt;
                if (f.Life <= 0f)
                {
                    _floaters.RemoveAt(i);
                    ReturnFx(f.Txt);
                    continue;
                }
                f.Txt.rectTransform.localPosition += f.Vel * dt;
                Color c = f.Txt.color;
                c.a = Mathf.Clamp01(f.Life / f.MaxLife * 1.5f);
                f.Txt.color = c;
            }
        }

        // =====================================================================
        // Tin nhan tu MergeGame
        // =====================================================================
        void OnChanged(GameChangedMessage m)
        {
            _dirty = true;
        }

        void OnGameReset(GameResetMessage m)
        {
            ClearFx();
            EndDrag();
            if (rangeCircle != null && art != null && art.RangeCircleSprite != null)
                rangeCircle.sprite = art.RangeCircleSprite;
            ClearSlotSelection(true);
            ApplyMapVisuals();
            _dirty = true;
        }

        void OnMapChanged(MapChangedMessage m)
        {
            ClearFx();
            EndDrag();
            if (rangeCircle != null && art != null && art.RangeCircleSprite != null)
                rangeCircle.sprite = art.RangeCircleSprite;
            ClearSlotSelection(true);
            ApplyMapVisuals();
            _dirty = true;
        }

        void OnTowerSpawned(TowerSpawnedMessage m)
        {
            slots[m.Slot].Pop();
        }

        void OnTowerMerged(TowerMergedMessage m)
        {
            slots[m.Slot].Pop();
            Vector3 p = SlotLocal(m.Slot);
            Color col = art.TowerColor(m.Tier);
            Burst(p, col, 16);
            SpawnRing(p, col, 40f, 220f, 0.34f);
            SpawnRing(p, GoldColor, 20f, 150f, 0.24f);
            SpawnFloater(p + new Vector3(0f, 30f, 0f), "CẤP " + m.Tier + "!", 44, GoldColor, new Vector3(0f, 150f, 0f), 0.72f);
        }

        void OnTowerDestroyed(TowerDestroyedMessage m)
        {
            if (_dragFrom == m.Slot) EndDrag();
            Vector3 p = SlotLocal(m.Slot);
            Burst(p, RedColor, 18);
            SpawnRing(p, RedColor, 40f, 230f, 0.35f);
            SpawnFloater(p, "BỊ ĐẬP NÁT!", 46, RedColor, new Vector3(0f, 160f, 0f), 0.9f);
        }

        void OnSlotUnlocked(SlotUnlockedMessage m)
        {
            slots[m.Slot].Pop();
            Vector3 p = SlotLocal(m.Slot);
            Burst(p, GoldColor, 18);
            SpawnRing(p, GoldColor, 36f, 220f, 0.35f);
        }

        /// <summary>Do cao diem ban that (Muzzle Y) tinh tu tam o dat thap de dan xuat phat dung cho nong/tay/tinh the!</summary>
        static float TowerMuzzleHeight(int tier)
        {
            if (tier <= 2) return 50f;  // No Go / No Thep tren noc thap (chuan dau cung!)
            if (tier == 3) return 48f;  // Can ban da tren dinh phao dai
            if (tier == 4) return 46f;  // Tay Golem Da nem tang da
            if (tier == 5) return 48f;  // Dau gay phep tim cua Phu Thuy Da Tim!
            if (tier == 6) return 42f;  // Qua cau nham thach tren tay Ancient of Fire
            if (tier == 7) return 46f;  // Ban tay phep cua Tien Bang (Ice Priestess)
            if (tier == 8) return 50f;  // 2 cung nguyet quang Hunters of the Moon (chuan dau cung!)
            if (tier == 9) return 52f;  // Qua cau dien dinh thap Tesla
            return 48f;                 // Loi Pha Le tren dinh Arcane Citadel
        }

        void OnProjectileFired(ProjectileFiredMessage m)
        {
            Vector3 slotPos = SlotLocal(m.Slot);
            Vector3 muzzleBase = slotPos + new Vector3(0f, TowerMuzzleHeight(m.Tier), 0f);
            Vector3 targetPos;
            Vector3 bossOff = Vector3.zero;
            if (m.Target == null)
            {
                bossOff = new Vector3(Random.Range(-110f, 110f), Random.Range(-90f, 90f), 0f);
                targetPos = fxRoot.InverseTransformPoint(bossRect.position) + bossOff;
            }
            else
            {
                MonsterView v;
                targetPos = _monsterViews.TryGetValue(m.Target, out v)
                    ? fxRoot.InverseTransformPoint(v.Rect.position)
                    : muzzleBase + new Vector3(0f, 260f, 0f);
            }

            // Tinh thoi gian bay co dinh & do cong Parabol theo tung loai vu khi!
            bool useLead = (m.Target != null) && (m.Tier == 3 || m.Tier == 4 || m.Tier == 6); // Da / Cau lua: BAN DON DAU!
            float approxDist = Vector3.Distance(muzzleBase, targetPos);
            float duration;
            float arcHeight;
            if (m.Tier <= 2 || m.Tier == 8)
            {
                // Mui ten no & Song tien Anh Trang: bay nhanh, cong parabol thanh thoat!
                duration = Mathf.Clamp(0.28f + approxDist / 2600f, 0.30f, 0.50f);
                arcHeight = Mathf.Clamp(approxDist * 0.17f, 24f, 92f);
            }
            else if (m.Tier <= 4 || m.Tier == 6)
            {
                // Tang da Golem / May ban da / Cau lua Ancient of Fire: nem vong cung cao + BAN DON DAU!
                duration = Mathf.Clamp(0.42f + approxDist / 2200f, 0.44f, 0.68f);
                arcHeight = Mathf.Clamp(approxDist * 0.27f, 52f, 145f);
            }
            else
            {
                // Phep Phu Thuy Tim (T5) & Thuong Bang Tien Bang (T7): vong cung phep muot ma!
                duration = Mathf.Clamp(0.28f + approxDist / 2800f, 0.30f, 0.46f);
                arcHeight = Mathf.Clamp(approxDist * 0.12f, 18f, 56f);
            }

            // Neu la dan Ban Don Dau (Da / Cau lua), du doan vi tri tuong lai cua quai sau dung `duration` giay!
            if (useLead)
                targetPos = PredictMonsterFxPos(m.Target, duration);

            Vector3 aimDir = targetPos - muzzleBase;
            Vector3 aimNorm = aimDir.sqrMagnitude > 1f ? aimDir.normalized : Vector3.up;
            Vector3 aimPerp = new Vector3(-aimNorm.y, aimNorm.x, 0f);

            // Quay 4 huong (Truoc/Lung + Trai/Phai) ve phia muc tieu / diem don dau + giat dan hoi!
            slots[m.Slot].AimAt(new Vector2(aimDir.x, aimDir.y), m.Tier);
            slots[m.Slot].Kick();

            // No (tier 1-2): mui ten bay ra DUNG tu dau no vua xoay ve muc tieu
            bool fromBow = false;
            Vector3 bowHeadLocal = Vector3.zero;
            if (m.Tier <= 3)
            {
                slots[m.Slot].SnapAim();
                Vector3 bowWorld;
                if (slots[m.Slot].TryGetBowHeadWorld(m.Tier, out bowWorld))
                {
                    bowHeadLocal = fxRoot.InverseTransformPoint(bowWorld);
                    fromBow = true;
                }
            }

            Sprite spr = art.ProjectileForTier(m.Tier);
            Color trailCol = art.TowerColor(m.Tier);
            Color imgCol = Color.white;
            float w, h;
            bool rotVel = false;
            float spin = 0f;

            if (m.Tier <= 2) { w = 22f; h = 40f; rotVel = true; }                                     // Mui ten no
            else if (m.Tier <= 4) { w = 34f; h = 34f; spin = 540f; }                                  // Tang da Golem / Catapult
            else if (m.Tier == 5) { w = 34f; h = 34f; trailCol = new Color(0.76f, 0.32f, 0.96f, 1f); imgCol = new Color(0.92f, 0.68f, 1f, 1f); } // Cau phep tim Phu Thuy Da Tim
            else if (m.Tier == 6) { w = 40f; h = 46f; rotVel = true; trailCol = new Color(1f, 0.45f, 0.12f, 1f); } // Cau lua Ancient of Fire
            else if (m.Tier == 7) { w = 28f; h = 44f; rotVel = true; trailCol = IceColor; }           // Thuong bang Ice Priestess
            else { w = 24f; h = 42f; rotVel = true; trailCol = new Color(0.55f, 0.88f, 1f, 1f); imgCol = new Color(0.80f, 0.92f, 1f, 1f); } // Song tien Hunters of the Moon

            Image img = RentImage(spr, imgCol, w, h);
            // Xuat phat chuan tu dau cung / nong ban theo huong trai-phai & xoay dung goc bay ngay frame 0!
            float tipReach = (m.Tier <= 2 || m.Tier == 8) ? 28f : 22f;
            Vector3 from = fromBow
                ? bowHeadLocal + aimPerp * (m.LateralOffset * 0.25f)
                : muzzleBase + aimNorm * tipReach + aimPerp * (m.LateralOffset * 0.55f);
            img.rectTransform.localPosition = from;
            if (rotVel)
            {
                Vector3 v0 = (targetPos - from) / Mathf.Max(0.08f, duration) + new Vector3(0f, 4f * arcHeight / Mathf.Max(0.08f, duration), 0f);
                float ang0 = Mathf.Atan2(v0.y, v0.x) * Mathf.Rad2Deg - 90f;
                img.rectTransform.localRotation = Quaternion.Euler(0f, 0f, ang0);
            }
            else
            {
                img.rectTransform.localRotation = Quaternion.identity;
            }
            SpawnRing(from, trailCol, 14f, 62f, 0.14f); // loe sang dau cung/nong

            var p = new Projectile
            {
                Img = img,
                Target = m.Target,
                Start = from,
                Last = targetPos,
                Offset = bossOff,
                T = 0f,
                Duration = duration,
                ArcHeight = arcHeight,
                LeadAim = useLead,
                Damage = m.Damage,
                Tier = m.Tier,
                IsCrit = m.IsCrit,
                RotateToVelocity = rotVel,
                SpinSpeed = spin,
                Color = trailCol,
                TrailTimer = 0.02f,
            };
            if (rotVel)
            {
                // Goc nghieng ban dau tinh ca thanh phan nhac vong cung (+4*ArcHeight) de mui ten chech len ngay luc roi cung!
                Vector3 initVel = (targetPos - from) + new Vector3(0f, 4f * arcHeight, 0f);
                if (initVel.sqrMagnitude > 0.01f)
                    img.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(initVel.y, initVel.x) * Mathf.Rad2Deg - 90f);
            }
            _projectiles.Add(p);
        }

        void OnBeamFired(BeamFiredMessage m)
        {
            Vector3 slotPos = SlotLocal(m.Slot);
            Vector3 primaryPos;
            if (m.Primary == null)
            {
                primaryPos = fxRoot.InverseTransformPoint(bossRect.position) + new Vector3(Random.Range(-90f, 90f), Random.Range(-60f, 60f), 0f);
            }
            else
            {
                MonsterView mv;
                if (!_monsterViews.TryGetValue(m.Primary, out mv)) return;
                primaryPos = fxRoot.InverseTransformPoint(mv.Rect.position);
            }

            Vector3 muzzleBase = slotPos + new Vector3(0f, TowerMuzzleHeight(m.Tier), 0f);
            Vector3 aimDir = primaryPos - muzzleBase;
            slots[m.Slot].AimAt(new Vector2(aimDir.x, aimDir.y), m.Tier);
            slots[m.Slot].Kick();
            Vector3 origin = muzzleBase + (aimDir.sqrMagnitude > 1f ? aimDir.normalized * 14f : Vector3.zero);

            if (m.Tier == 9)
            {
                // Thap Set Tesla: tia set zigzag sang choi noi tu Thap -> Quai 1 -> Quai 2 -> Quai 3!
                SpawnRing(origin, IceColor, 20f, 90f, 0.18f);
                SpawnLightningBolt(origin, primaryPos, 11f, 0.22f);
                SpawnRing(primaryPos, IceColor, 26f, 145f, 0.22f);
                Burst(primaryPos, GoldColor, 6);

                Vector3 prev = primaryPos;
                if (m.ChainTargets != null)
                {
                    for (int k = 0; k < m.ChainTargets.Length; k++)
                    {
                        MonsterView cv;
                        if (m.ChainTargets[k] == null || !_monsterViews.TryGetValue(m.ChainTargets[k], out cv)) continue;
                        Vector3 next = fxRoot.InverseTransformPoint(cv.Rect.position);
                        SpawnLightningBolt(prev, next, 8f, 0.22f);
                        SpawnRing(next, IceColor, 20f, 115f, 0.20f);
                        Burst(next, IceColor, 4);
                        prev = next;
                    }
                }
            }
            else
            {
                // Thap Pha Le Tier 10: chum tia Laser xuyen thang ruc sang!
                Color beamCol = art.TowerColor(10);
                SpawnRing(origin, beamCol, 24f, 115f, 0.22f);
                Vector3 endPos = primaryPos;
                if (m.ChainTargets != null && m.ChainTargets.Length > 0 && m.ChainTargets[0] != null)
                {
                    MonsterView cv;
                    if (_monsterViews.TryGetValue(m.ChainTargets[0], out cv))
                    {
                        endPos = fxRoot.InverseTransformPoint(cv.Rect.position);
                        SpawnRing(endPos, beamCol, 28f, 160f, 0.26f);
                        Burst(endPos, GoldColor, 6);
                    }
                }
                SpawnLaserBeam(origin, endPos, beamCol, 0.24f);
                SpawnRing(primaryPos, GoldColor, 32f, 190f, 0.28f);
                Burst(primaryPos, beamCol, 8);
            }
        }

        void OnMonsterSpawned(MonsterSpawnedMessage m)
        {
            MonsterView v;
            if (!_monsterViews.TryGetValue(m.Monster, out v))
            {
                v = CreateMonsterView(m.Monster);
                PositionMonster(m.Monster, v);
            }
            if (m.Monster.IsFinalBoss)
            {
                Vector3 p = fxRoot.InverseTransformPoint(v.Rect.position);
                SpawnRing(p, new Color(1f, 0.25f, 0.2f, 1f), 40f, 280f, 0.5f);
                SpawnRing(p, GoldColor, 24f, 180f, 0.38f);
                SpawnFloater(p + new Vector3(0f, 54f, 0f), "TRÙM MÀN!", 46, new Color(1f, 0.30f, 0.24f, 1f), new Vector3(0f, 95f, 0f), 1.35f);
            }
        }

        void OnMonsterDamaged(MonsterDamagedMessage m)
        {
            MonsterView v;
            if (_monsterViews.TryGetValue(m.Monster, out v))
            {
                v.Flash();
                v.Punch(0.75f); // giat nhe nguoc len khi trung don
                if (_game.IsSiegeMode)
                {
                    Vector3 p = fxRoot.InverseTransformPoint(v.Rect.position);
                    SpawnSlash(p, Color.white);
                    SpawnFloater(p + new Vector3(Random.Range(-30f, 30f), 20f, 0f),
                        NumberFormat.Format(m.Damage), 32, Color.white, new Vector3(0f, 140f, 0f), 0.5f);
                }
            }
        }

        void OnMonsterKilled(MonsterKilledMessage m)
        {
            MonsterView v;
            if (_monsterViews.TryGetValue(m.Monster, out v))
            {
                Vector3 p = fxRoot.InverseTransformPoint(v.Rect.position);
                Color col = art.BossColor(m.Monster.Level);
                Burst(p, col, 9);
                SpawnRing(p, col, 22f, 115f, 0.24f);
                SpawnFloater(p, "+" + NumberFormat.Format(m.Gold), 28, GoldColor, new Vector3(0f, 78f, 0f), 0.62f);
                SpawnFlyingCoins(p, m.Monster.Type.HpMul >= 2f ? 2 : 1);
            }
            RemoveMonsterView(m.Monster);
        }

        void OnMonsterLeaked(MonsterLeakedMessage m)
        {
            Vector3 p;
            MonsterView v;
            if (_monsterViews.TryGetValue(m.Monster, out v))
                p = fxRoot.InverseTransformPoint(v.Rect.position);
            else
                p = new Vector3(0f, fxRoot.rect.yMin + fxRoot.rect.height * 0.34f, 0f);
            RemoveMonsterView(m.Monster);
            ShakeArena(0.12f, 6f);
            SpawnRing(p, RedColor, 20f, 100f, 0.22f);
            SpawnFloater(p, "-" + NumberFormat.Format(m.GoldLost), 42, RedColor, new Vector3(0f, 130f, 0f), 0.75f);
        }

        void OnMonstersCleared(MonstersClearedMessage m)
        {
            foreach (KeyValuePair<Monster, MonsterView> kv in _monsterViews) ReturnFx(kv.Value);
            _monsterViews.Clear();
            // dan dang bay toi quai da bien mat: bo qua, khong ra sat thuong
            for (int i = 0; i < _projectiles.Count; i++) ReturnFx(_projectiles[i].Img);
            _projectiles.Clear();
        }

        void OnEnemyFortressDamaged(EnemyFortressDamagedMessage m)
        {
            ShakeArena(0.08f, 4f);
            _dirty = true;
        }

        void OnFortressMilestone(FortressMilestoneMessage m)
        {
            ShakeArena(0.28f, 14f);
            Vector3 topPos = new Vector3(0f, fxRoot.rect.yMax - 240f, 0f);
            Burst(topPos, GoldColor, 22);
            SpawnRing(topPos, GoldColor, 50f, 340f, 0.4f);
            SpawnFlyingCoins(topPos, 5);
            string tag = _game.IsSiegeMode ? "PHÁ TƯỜNG! +" : "THƯỞNG ĐỢT! +";
            SpawnFloater(topPos, tag + NumberFormat.Format(m.BonusGold), 44, GoldColor, new Vector3(0f, 140f, 0f), 1.0f);
            _dirty = true;
        }

        void OnPhaseGoalCompleted(PhaseGoalCompletedMessage m)
        {
            ShakeArena(0.42f, 20f);
            Vector3 topPos = new Vector3(0f, fxRoot.rect.yMax - 240f, 0f);
            Burst(topPos, GoldColor, 36);
            SpawnRing(topPos, GoldColor, 80f, 560f, 0.5f);
            SpawnRing(topPos, m.MapId == 1 ? WaveBarColor : RedColor, 50f, 400f, 0.36f);
            SpawnFlyingCoins(topPos, 8);
            SpawnFloater(topPos, m.MapId == 1 ? "THỦ THÀNH XONG!" : "CHIẾM THÀNH!", 48, GoldColor, new Vector3(0f, 130f, 0f), 1.1f);
            _dirty = true;
        }

        void OnPowerTileChanged(PowerTileChangedMessage m)
        {
            if (m.Slot < 0 || m.Slot >= slots.Length) return;
            Vector3 p = SlotLocal(m.Slot);
            Burst(p, GoldColor, 10);
            SpawnRing(p, GoldColor, 34f, 190f, 0.32f);
            string tag = "x" + _game.CurrentPowerTileSpeedMul.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + " SPD!";
            SpawnFloater(p + new Vector3(0f, 24f, 0f), tag, 38, GoldColor, new Vector3(0f, 130f, 0f), 0.7f);
            _dirty = true;
        }

        void OnSlotIceHit(SlotIceHitMessage m)
        {
            if (m.Slot < 0 || m.Slot >= slots.Length) return;
            Vector3 p = SlotLocal(m.Slot);
            Burst(p, IceColor, m.HitsLeft == 0 ? 16 : 8);
            if (m.HitsLeft == 0)
            {
                slots[m.Slot].Pop();
                SpawnRing(p, IceColor, 32f, 210f, 0.3f);
                SpawnFloater(p + new Vector3(0f, 24f, 0f), "TAN BĂNG!", 40, IceColor, new Vector3(0f, 140f, 0f), 0.7f);
            }
            else if (m.HitsLeft >= _game.CurrentFreezeHitsRequired)
            {
                SpawnRing(p, IceColor, 36f, 180f, 0.28f);
                SpawnFloater(p + new Vector3(0f, 24f, 0f), "ĐÓNG BĂNG!", 38, IceColor, new Vector3(0f, 120f, 0f), 0.65f);
            }
            else
            {
                slots[m.Slot].Kick();
                SpawnFloater(p + new Vector3(0f, 20f, 0f), "NỨT!", 34, IceColor, new Vector3(0f, 110f, 0f), 0.45f);
            }
            _dirty = true;
        }

        void OnSlotWaterSplash(SlotWaterSplashMessage m)
        {
            if (m.Slot < 0 || m.Slot >= slots.Length) return;
            Vector3 p = SlotLocal(m.Slot);
            slots[m.Slot].Pop();
            Burst(p, WaterColor, 14);
            SpawnRing(p, WaterColor, 30f, 190f, 0.28f);
            SpawnFloater(p + new Vector3(0f, 24f, 0f), "MÁT!", 38, WaterColor, new Vector3(0f, 140f, 0f), 0.65f);
            _dirty = true;
        }

        void OnBossStarted(BossStartedMessage m)
        {
            _bossSpawnT = 0f;
            _bossHudKey = -1;
            _dirty = true;
        }

        void OnBossDamaged(BossDamagedMessage m)
        {
            _bossFlash = 0.12f;
            _bossShake = 0.12f;
            Vector3 p = fxRoot.InverseTransformPoint(bossRect.position);
            SpawnFloater(p + new Vector3(Random.Range(-120f, 120f), Random.Range(0f, 80f), 0f),
                NumberFormat.Format(m.Damage), 46, Color.white, new Vector3(0f, 220f, 0f), 0.7f);
        }

        void OnBossWarning(BossWarningMessage m)
        {
            _dirty = true;
        }

        void OnBossStruck(BossStruckMessage m)
        {
            _dirty = true;
            _bossShake = 0.3f;
            _bossLunge = 0.35f;
            _flashT = 1f;
            ShakeArena(0.28f, 16f);
            for (int i = 0; i < m.Slots.Length; i++)
            {
                Vector3 sp = SlotLocal(m.Slots[i]);
                Burst(sp, new Color(0.85f, 0.72f, 0.58f, 1f), 12);
                SpawnRing(sp, RedColor, 32f, 200f, 0.32f);
            }
        }

        void OnBossFinished(BossFinishedMessage m)
        {
            // dan dang bay toi Boss khong con y nghia; man ket qua do StageController mo
            for (int i = 0; i < _projectiles.Count; i++) ReturnFx(_projectiles[i].Img);
            _projectiles.Clear();
            if (strikeFlash != null) strikeFlash.color = new Color(1f, 0.15f, 0.1f, 0f);
            _dirty = true;
            if (m.Win)
            {
                ShakeArena(0.38f, 18f);
                Vector3 bp = fxRoot.InverseTransformPoint(bossRect.position);
                Burst(bp, art.BossColor(m.Stage), 38);
                SpawnRing(bp, GoldColor, 80f, 520f, 0.48f);
                SpawnRing(bp, art.BossColor(m.Stage), 50f, 380f, 0.36f);
                SpawnFlyingCoins(bp, 7);
            }
        }

        // =====================================================================
        // Input tu SlotView
        // =====================================================================
        /// <summary>Khung cua Tuong tren man hinh (de dat bong bong thoai len dau Tuong).</summary>
        public RectTransform HeroRect { get { return heroImage != null ? heroImage.rectTransform : null; } }

        /// <summary>Tuong dang o che do "cham xuong duong de ra lenh" (dung cho chi dan huong dan).</summary>
        public bool HeroCommandMode { get { return _heroCommandMode; } }

        /// <summary>Khung cua o dat thap `slot` tren man hinh (cho ngon tay huong dan chi dung cho).</summary>
        public RectTransform SlotRect(int slot)
        {
            return slots != null && slot >= 0 && slot < slots.Length && slots[slot] != null ? slots[slot].Rect : null;
        }

        public bool CanDrag(int slot)
        {
            return _game != null && _game.IsUnlocked(slot) && _game.TierAt(slot) > 0;
        }

        public void BeginDrag(int slot, Vector2 screenPos)
        {
            _dragFrom = slot;
            _dragTier = _game.TierAt(slot);
            _game.DraggingSlot = slot;
            ClearSlotSelection(true);

            ghostImage.sprite = art.Tower(_dragTier);
            ghostImage.rectTransform.localScale = Vector3.one * (0.72f + 0.03f * _dragTier);
            ghostText.text = _dragTier.ToString();
            ghostImage.gameObject.SetActive(true);
            ghostImage.transform.SetAsLastSibling();
            DragMove(screenPos);
            _dirty = true;
        }

        public void DragMove(Vector2 screenPos)
        {
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(fxRoot, screenPos, null, out local);
            ghostImage.rectTransform.localPosition = local;
        }

        public void EndDrag()
        {
            _dragFrom = -1;
            if (_game != null) _game.DraggingSlot = -1;
            if (ghostImage != null) ghostImage.gameObject.SetActive(false);
            _dirty = true;
        }

        public void Drop(int from, int to)
        {
            _game.TryMove(from, to);
        }

        public void SlotClicked(int slot)
        {
            if (slot < 0 || slot >= _game.MapTotalSlots) return;
            if (_game.IsUnlocked(slot))
            {
                _game.TryInteractSlot(slot);
                int tier = _game.TierAt(slot);
                if (tier > 0)
                    SelectSlot(slot == _selectedSlot ? -1 : slot);
                else
                    SelectSlot(-1);
                return;
            }
            SelectSlot(-1);
            if (slot != _game.EffectiveUnlockedSlots) return; // phai mo theo thu tu
            if (_game.TryUnlockNextSlot()) return;
            ToastActivity.Show("Không đủ vàng!");
        }

        void SelectSlot(int slot)
        {
            _heroCommandMode = false;
            _selectedSlot = slot;
            int tier = (slot >= 0 && _game != null) ? _game.TierAt(slot) : 0;
            if (tier <= 0) _selectedSlot = -1;
            UpdateRangeCircleVisual();
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new TowerSelectedMessage(_selectedSlot, tier), logger: WorldMessenger.QuietLogger);
        }

        void OnMapBackgroundPointerClick(PointerEventData ev)
        {
            // Neu dang chon Avatar Hero -> cham bat ky vi tri nao tren Map de ra lenh HERO DI CHUYEN TOI DO!
            if (_heroSkillTargetMode && _game != null && monsterRoot != null)
            {
                Vector2 localPt;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(monsterRoot, ev.position, ev.pressEventCamera, out localPt))
                {
                    Rect r = monsterRoot.rect;
                    float nx = Mathf.InverseLerp(r.xMin, r.xMax, localPt.x);
                    float ny = Mathf.InverseLerp(r.yMin, r.yMax, localPt.y);
                    if (_game.CastHeroSkillAt(nx, ny)) _game.NoteManualSkillCast();
                }
                _heroSkillTargetMode = false;
                if (rangeCircle != null)
                {
                    rangeCircle.gameObject.SetActive(false);
                    if (art != null && art.RangeCircleSprite != null) rangeCircle.sprite = art.RangeCircleSprite;
                }
                return;
            }

            if (_heroCommandMode && _game != null && monsterRoot != null)
            {
                Vector2 localPt;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(monsterRoot, ev.position, ev.pressEventCamera, out localPt))
                {
                    Rect r = monsterRoot.rect;
                    float nx = Mathf.InverseLerp(r.xMin, r.xMax, localPt.x);
                    float ny = Mathf.InverseLerp(r.yMin, r.yMax, localPt.y);
                    _game.CommandHeroMove(nx, ny);
                }
                _heroCommandMode = false;
                if (rangeCircle != null) rangeCircle.gameObject.SetActive(false);
                WorldMessenger.Publisher.Scope<GameplayScope>()
                    .Publish(new TowerSelectedMessage(-1, 0), logger: WorldMessenger.QuietLogger);
                return;
            }

            _selectedSlot = -1;
            if (rangeCircle != null) rangeCircle.gameObject.SetActive(false);
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new TowerSelectedMessage(-1, 0), logger: WorldMessenger.QuietLogger);
        }

        void UpdateHeroRangeCircle()
        {
            if (rangeCircle == null || _game == null) return;
            rangeCircle.gameObject.SetActive(true);
            if (art != null && art.RangeCircleSprite != null) rangeCircle.sprite = art.RangeCircleSprite;
            rangeCircle.color = new Color(0.45f, 1f, 0.65f, 1f);
            RectTransform rt = rangeCircle.rectTransform;
            Vector2 anc = new Vector2(_game.HeroPosX, _game.HeroPosY);
            rt.anchorMin = anc;
            rt.anchorMax = anc;
            rt.anchoredPosition = Vector2.zero;
            float arenaW = monsterRoot != null && monsterRoot.rect.width > 100f ? monsterRoot.rect.width : 1920f;
            float diam = GameBalance.HeroAttackRange(_game.SelectedHero) * arenaW * 2f;
            rt.sizeDelta = new Vector2(diam, diam);
        }

        void ClearSlotSelection(bool publish)
        {
            bool had = _selectedSlot >= 0;
            _selectedSlot = -1;
            if (rangeCircle != null) rangeCircle.gameObject.SetActive(false);
            if (publish && had)
            {
                WorldMessenger.Publisher.Scope<GameplayScope>()
                    .Publish(new TowerSelectedMessage(-1, 0), logger: WorldMessenger.QuietLogger);
            }
        }

        void UpdateRangeCircleVisual()
        {
            if (rangeCircle == null || _game == null) return;
            if (_selectedSlot < 0 || _selectedSlot >= slots.Length)
            {
                rangeCircle.gameObject.SetActive(false);
                return;
            }
            int tier = _game.TierAt(_selectedSlot);
            if (tier <= 0)
            {
                rangeCircle.gameObject.SetActive(false);
                return;
            }
            rangeCircle.gameObject.SetActive(true);
            if (art != null && art.RangeCircleSprite != null) rangeCircle.sprite = art.RangeCircleSprite;
            rangeCircle.color = Color.white;
            RectTransform rt = rangeCircle.rectTransform;
            RectTransform parentRt = (RectTransform)rt.parent;
            MapDef def = _game.CurrentMapDef;
            if (def != null && def.SlotAnchors != null && _selectedSlot < def.SlotAnchors.Length)
            {
                Vector2 anc = new Vector2(def.SlotAnchors[_selectedSlot][0], def.SlotAnchors[_selectedSlot][1]);
                rt.anchorMin = anc;
                rt.anchorMax = anc;
                rt.anchoredPosition = Vector2.zero;
            }
            float arenaW = monsterRoot != null && monsterRoot.rect.width > 100f
                ? monsterRoot.rect.width
                : (parentRt != null && parentRt.rect.width > 100f ? parentRt.rect.width : 1920f);
            float diam = GameBalance.TowerRange(tier) * arenaW * 2f;
            rt.sizeDelta = new Vector2(diam, diam);
        }

        void OnExternalTowerSelected(TowerSelectedMessage msg)
        {
            if (msg.Slot < 0)
            {
                _selectedSlot = -1;
                _heroCommandMode = false;
                if (rangeCircle != null) rangeCircle.gameObject.SetActive(false);
            }
        }

        void OnHeroInspectSelected(HeroInspectSelectedMessage msg)
        {
            _selectedSlot = -1;
            if (_game != null && _game.HeroIsDead)
            {
                _heroCommandMode = false;
                if (rangeCircle != null) rangeCircle.gameObject.SetActive(false);
                ToastActivity.Show("Tướng đã gục! Hồi sinh sau " + Mathf.CeilToInt(_game.HeroRespawnLeft) + "s");
                return;
            }
            _heroCommandMode = !_heroCommandMode;
            if (_heroCommandMode)
            {
                UpdateHeroRangeCircle();
                ToastActivity.Show("Chạm lên bản đồ để di chuyển Tướng!");
            }
            else
            {
                if (rangeCircle != null) rangeCircle.gameObject.SetActive(false);
            }
        }

        // =====================================================================
        // FX (qua PoolManager)
        // =====================================================================
        static T RentFx<T>(T prefab, Transform parent) where T : Component
        {
            return PoolManager.Instance.Rent(prefab, Vector3.zero, Quaternion.identity, parent);
        }

        static void ReturnFx(Component c)
        {
            if (c != null) PoolManager.Instance.Return(c.gameObject);
        }

        Vector3 SlotLocal(int slot)
        {
            return fxRoot.InverseTransformPoint(slots[slot].Rect.position);
        }

        Image RentImage(Sprite sprite, Color color, float w, float h)
        {
            Image img = RentFx(fxImagePrefab, fxRoot);
            img.sprite = sprite;
            img.color = color;
            RectTransform rt = img.rectTransform;
            rt.sizeDelta = new Vector2(w, h);
            rt.localScale = Vector3.one;
            return img;
        }

        void SpawnFloater(Vector3 pos, string text, int size, Color color, Vector3 vel, float life)
        {
            if (_floaters.Count > 40) return;
            Text t = RentFx(fxTextPrefab, fxRoot);
            t.text = text;
            // Giu chu combat/event nho gon, sac net (14..24px) khong choan man hinh
            t.fontSize = Mathf.Clamp(Mathf.RoundToInt(size * 0.56f), 14, 24);
            t.color = color;
            t.rectTransform.localPosition = pos;
            _floaters.Add(new Floater { Txt = t, Vel = vel * 0.72f, Life = life, MaxLife = life });
        }

        void SpawnRing(Vector3 pos, Color color, float startSize, float endSize, float life)
        {
            if (art == null || art.RingSprite == null || _rings.Count >= 24) return;
            Image img = RentImage(art.RingSprite, color, startSize, startSize);
            img.rectTransform.localPosition = pos;
            img.rectTransform.localRotation = Quaternion.identity;
            _rings.Add(new RingFx { Img = img, StartSize = startSize, EndSize = endSize, Life = life, MaxLife = life, Spin = 0f });
        }

        void SpawnSlash(Vector3 pos, Color color)
        {
            if (art == null || art.SlashSprite == null || _rings.Count >= 24) return;
            Image img = RentImage(art.SlashSprite, color, 58f, 58f);
            img.rectTransform.localPosition = pos;
            img.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            _rings.Add(new RingFx { Img = img, StartSize = 54f, EndSize = 110f, Life = 0.17f, MaxLife = 0.17f, Spin = 420f });
        }

        void SpawnFlyingCoins(Vector3 pos, int count)
        {
            if (art == null || art.CoinSprite == null) return;
            Rect r = fxRoot.rect;
            // Bay gon vao dung icon Dong Vang o thanh HUD goc Tren-Trai (khong bao gio bay ra ngoai map!)
            Vector3 target = new Vector3(Mathf.Lerp(r.xMin, r.xMax, 0.11f), Mathf.Lerp(r.yMin, r.yMax, 0.94f), 0f);
            float pad = 24f;
            for (int i = 0; i < count; i++)
            {
                if (_coins.Count >= 24) break;
                Image img = RentImage(art.CoinSprite, Color.white, 18f, 18f);
                Vector3 p0 = new Vector3(
                    Mathf.Clamp(pos.x + Random.Range(-14f, 14f), r.xMin + pad, r.xMax - pad),
                    Mathf.Clamp(pos.y + Random.Range(-10f, 10f), r.yMin + pad, r.yMax - pad),
                    0f);
                Vector3 rawMid = Vector3.Lerp(p0, target, 0.45f) + new Vector3(Random.Range(-42f, 42f), Random.Range(14f, 44f), 0f);
                Vector3 mid = new Vector3(
                    Mathf.Clamp(rawMid.x, r.xMin + pad, r.xMax - pad),
                    Mathf.Clamp(rawMid.y, r.yMin + pad, r.yMax - pad),
                    0f);
                img.rectTransform.localPosition = p0;
                _coins.Add(new CoinFx { Img = img, P0 = p0, P1 = mid, P2 = target, T = 0f, Duration = Random.Range(0.42f, 0.56f) });
            }
        }

        void Burst(Vector3 pos, Color color, int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (_particles.Count >= 130) break;
                float size = Random.Range(14f, 26f);
                Image img = RentImage(null, color, size, size);
                img.rectTransform.localPosition = pos;
                float ang = Random.Range(0f, Mathf.PI * 2f);
                float speed = Random.Range(350f, 900f);
                _particles.Add(new Particle
                {
                    Img = img,
                    Vel = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f) * speed,
                    Gravity = 1400f,
                    Life = 0.55f,
                    MaxLife = 0.55f,
                });
            }
        }

        void ClearFx()
        {
            for (int i = 0; i < _projectiles.Count; i++)
            {
                _projectiles[i].Img.rectTransform.localRotation = Quaternion.identity;
                ReturnFx(_projectiles[i].Img);
            }
            _projectiles.Clear();
            for (int i = 0; i < _beams.Count; i++)
            {
                _beams[i].Img.rectTransform.localRotation = Quaternion.identity;
                ReturnFx(_beams[i].Img);
            }
            _beams.Clear();
            for (int i = 0; i < _rings.Count; i++)
            {
                _rings[i].Img.rectTransform.localRotation = Quaternion.identity;
                ReturnFx(_rings[i].Img);
            }
            _rings.Clear();
            for (int i = 0; i < _coins.Count; i++) ReturnFx(_coins[i].Img);
            _coins.Clear();
            for (int i = 0; i < _particles.Count; i++) ReturnFx(_particles[i].Img);
            _particles.Clear();
            for (int i = 0; i < _floaters.Count; i++) ReturnFx(_floaters[i].Txt);
            _floaters.Clear();
        }
    }
}
