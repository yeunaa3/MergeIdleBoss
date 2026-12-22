using Core.PubSub;
using Core.UI;
using MergeBoss.Core;
using MergeBoss.Data;
using UnityEngine;
using UnityEngine.UI;
using ZBase.Foundation.PubSub;
using BigInteger = System.Numerics.BigInteger;

namespace MergeBoss.UI
{
    /// <summary>
    /// 4-Tab Pixel-Art Shop (Resources/UI/ShopModal) with Animated Chest Opening & Loot Reveal:
    ///   - Tab 0: CHESTS (Pity 0/10, Free Ad Wooden Chest, Silver Chest x1/x5, Royal Chest Dia/P.Gem)
    ///   - Tab 1: RELICS (6 permanent Tower Relics upgraded with Diamonds / Purple Gems)
    ///   - Tab 2: SUPPLIES (Gold Pouch 30m, Purple Gem Box, x2 Speed Potion 5m, Castle Heart +5)
    ///   - Tab 3: DEALS (Daily Free Gift, Starter Pack, 3 Diamond Packs).
    /// </summary>
    public sealed class ShopModal : BaseModal
    {
        public const string ResourceKey = "UI/ShopModal";

        [SerializeField] private ArtConfig art;
        [SerializeField] private Text goldText;
        [SerializeField] private Text diaText;
        [SerializeField] private Text gemText;
        [SerializeField] private Text resultBannerText;
        [SerializeField] private Image resultBannerBg;
        [SerializeField] private Text footerTipText;

        [SerializeField] private Button[] tabButtons;
        [SerializeField] private Image[] tabBgs;
        [SerializeField] private GameObject[] tabPanels; // 0=Chests, 1=Relics, 2=Supplies, 3=Deals

        // Tab 0: Chests
        [SerializeField] private Text pityText;
        [SerializeField] private Image pityFill;
        [SerializeField] private Button adChestButton;
        [SerializeField] private Button stdChest1Button;
        [SerializeField] private Button stdChest5Button;
        [SerializeField] private Button goldChestButton;
        [SerializeField] private Button royalDiaButton;
        [SerializeField] private Button royalGemButton;

        // Tab 1: 6 Tower Relics
        [SerializeField] private Text[] relicLvTexts;
        [SerializeField] private Text[] relicBonusTexts;
        [SerializeField] private Button[] relicBuyButtons;
        [SerializeField] private Text[] relicBuyLabels;

        // Tab 2: 4 Supplies
        [SerializeField] private Button goldPouchButton;
        [SerializeField] private Text goldPouchDescText;
        [SerializeField] private Button shardBundleButton;
        [SerializeField] private Button megaBoostButton;
        [SerializeField] private Button healLivesButton;
        [SerializeField] private Text healLivesDescText;

        // Tab 3: Deals
        [SerializeField] private Button dailyDealButton;
        [SerializeField] private Text dailyDealLabel;
        [SerializeField] private Button starterPackButton;
        [SerializeField] private Text starterPackLabel;
        [SerializeField] private Button[] diaPackButtons;

        // Animated Chest Opening & Loot Reveal Overlay
        [SerializeField] private GameObject chestRevealOverlay;
        [SerializeField] private Image revealGlowImage;
        [SerializeField] private Image revealChestImage;
        [SerializeField] private Text revealHeaderText;
        [SerializeField] private GameObject revealCardsRow;
        [SerializeField] private GameObject[] revealCards;
        [SerializeField] private Image[] revealCardBgs;
        [SerializeField] private Image[] revealCardIcons;
        [SerializeField] private Text[] revealCardTitles;
        [SerializeField] private Text[] revealCardSubs;
        [SerializeField] private Button revealCollectButton;
        // Hieu ung mo ruong: tia sang xoay, nhay sang, sao lap lanh
        [SerializeField] private Image revealRaysA;
        [SerializeField] private Image revealRaysB;
        [SerializeField] private Image revealFlash;
        [SerializeField] private Image[] revealSparkles;

        [SerializeField] private Button openHeroButton;
        [SerializeField] private Button closeButton;

        [Header("Huong dan lan dau mo SHOP (v69)")]
        [SerializeField] private AldricGuideOverlay guideOverlay;

        private static bool _seenShopGuide
        {
            get { return GuideMemory.Seen("shop"); }
            set { if (value) GuideMemory.Mark("shop"); else GuideMemory.Unmark("shop"); }
        }
        public static void ResetGuideSeen() { _seenShopGuide = false; }

        private MergeGame _game;
        private int _activeTab;

        // Chest Reveal Animation state
        private bool _revealActive;
        /// <summary>Hieu ung mo ruong dang chay (GuideDirector tam dung de khong che).</summary>
        public static bool RevealBusy;
        private bool _revealOpened;
        private float _revealTime;
        private Color _revealRarityColor = BannerGold;
        private string _revealDoneTitle = "ĐÃ MỞ RƯƠNG!";
        private Vector2 _chestBasePos;
        private bool _hasChestBasePos;

        const float ShakeDuration = 0.55f;

        static readonly Color TabActiveCol = new Color(0.16f, 0.77f, 0.33f, 1f);
        static readonly Color TabIdleCol = new Color(0.30f, 0.32f, 0.36f, 1f);
        static readonly Color BannerIdle = new Color(0.26f, 0.28f, 0.32f, 1f);
        static readonly Color BannerCommon = new Color(0.32f, 0.38f, 0.46f, 1f);
        static readonly Color BannerRare = new Color(0.20f, 0.22f, 0.26f, 1f);
        static readonly Color BannerEpic = new Color(0.50f, 0.22f, 0.74f, 1f);
        static readonly Color BannerGold = new Color(0.84f, 0.58f, 0.12f, 1f);
        static readonly Color BannerSuccess = new Color(0.15f, 0.54f, 0.25f, 1f);
        static readonly Color BannerError = new Color(0.64f, 0.18f, 0.18f, 1f);

        static readonly Color[] RuneCardColors =
        {
            new Color(0.13f, 0.55f, 0.27f, 1f), // HP Green
            new Color(0.68f, 0.20f, 0.20f, 1f), // ATK Red
            new Color(0.68f, 0.44f, 0.08f, 1f), // DEF Gold
            new Color(0.08f, 0.48f, 0.58f, 1f), // SPD Cyan
            new Color(0.72f, 0.34f, 0.08f, 1f), // CRIT Orange
            new Color(0.46f, 0.22f, 0.68f, 1f), // CDR Purple
        };

        static readonly string[] TabTips =
        {
            "",
            "",
            "",
            ""
        };

        public static void Show(MergeGame game)
        {
            WorldMessenger.Publisher.Scope<UIScope>().Publish(
                new ShowModalMessage(ResourceKey, game),
                logger: WorldMessenger.QuietLogger);
        }

        public override void OnInitialize(object data)
        {
            _game = data as MergeGame;
            if (_game == null)
            {
                Debug.LogError("[ShopModal] Missing MergeGame");
                return;
            }

            if (tabButtons != null)
            {
                for (int i = 0; i < tabButtons.Length; i++)
                {
                    int idx = i;
                    tabButtons[i].SetClickListener(() => SwitchTab(idx));
                }
            }

            if (adChestButton != null) adChestButton.SetClickListener(() => OnOpenChest(false, true, 1, false));
            GuideDirector.Register("shop.close", () => closeButton != null ? closeButton.transform as RectTransform : null);
            GuideDirector.Register("shop.adChest", () => adChestButton != null ? adChestButton.transform as RectTransform : null);
            GuideDirector.Register("shop.openHero", () => openHeroButton != null ? openHeroButton.transform as RectTransform : null);
            if (stdChest1Button != null) stdChest1Button.SetClickListener(() => OnOpenChest(false, false, 1, false));
            if (stdChest5Button != null) stdChest5Button.SetClickListener(() => OnOpenChest(false, false, 5, false));
            if (goldChestButton != null) goldChestButton.SetClickListener(OnOpenGoldChest);
            if (royalDiaButton != null) royalDiaButton.SetClickListener(() => OnOpenChest(true, false, 1, false));
            if (royalGemButton != null) royalGemButton.SetClickListener(() => OnOpenChest(true, false, 1, true));

            if (relicBuyButtons != null)
            {
                for (int i = 0; i < relicBuyButtons.Length; i++)
                {
                    int idx = i;
                    relicBuyButtons[i].SetClickListener(() => OnUpgradeRelic((TowerRelicId)idx));
                }
            }

            if (goldPouchButton != null) goldPouchButton.SetClickListener(OnBuyGoldPouch);
            if (shardBundleButton != null) shardBundleButton.SetClickListener(OnBuyShardBundle);
            if (megaBoostButton != null) megaBoostButton.SetClickListener(OnBuyMegaBoost);
            if (healLivesButton != null) healLivesButton.SetClickListener(OnBuyHealLives);

            if (dailyDealButton != null) dailyDealButton.SetClickListener(OnClaimDaily);
            if (starterPackButton != null) starterPackButton.SetClickListener(OnClaimStarter);
            if (diaPackButtons != null)
            {
                int[] amounts = { 300, 900, 2500 };
                for (int i = 0; i < diaPackButtons.Length && i < amounts.Length; i++)
                {
                    int amt = amounts[i];
                    diaPackButtons[i].SetClickListener(() => OnBuyDiaPack(amt));
                }
            }

            if (revealCollectButton != null) revealCollectButton.SetClickListener(HideChestReveal);
            if (chestRevealOverlay != null) chestRevealOverlay.SetActive(false);

            if (openHeroButton != null) openHeroButton.SetClickListener(OnOpenHeroClicked);
            if (closeButton != null) closeButton.SetClickListener(() => CloseSelf());

            SetBanner("", BannerIdle);
            SwitchTab(0);
            if (guideOverlay != null)
            {
                if (!_seenShopGuide)
                {
                    _seenShopGuide = true;
                    guideOverlay.Show(StoryScript.GetShopPopupGuideDialogue());
                }
                else
                {
                    guideOverlay.gameObject.SetActive(false);
                }
            }
        }

        private void Update()
        {
            if (!_revealActive || chestRevealOverlay == null || !chestRevealOverlay.activeSelf) return;

            _revealTime += Time.unscaledDeltaTime;
            UpdateRevealFx(Time.unscaledDeltaTime);

            if (!_revealOpened)
            {
                float p = Mathf.Clamp01(_revealTime / ShakeDuration);
                if (revealChestImage != null)
                {
                    RectTransform crt = revealChestImage.rectTransform;
                    if (!_hasChestBasePos) { _chestBasePos = crt.anchoredPosition; _hasChestBasePos = true; }
                    float freq = 34f + p * 32f;
                    float amp = 10f + p * 12f;
                    crt.anchoredPosition = _chestBasePos + new Vector2(Mathf.Sin(_revealTime * freq) * amp, Mathf.Abs(Mathf.Sin(_revealTime * 18f)) * (8f + p * 14f));
                    float sx = 1f + Mathf.Sin(_revealTime * 28f) * (0.08f + p * 0.08f);
                    float sy = 1f - Mathf.Sin(_revealTime * 28f) * (0.06f + p * 0.08f);
                    crt.localScale = new Vector3(sx, sy, 1f);
                }
                if (revealGlowImage != null)
                {
                    float gScale = 0.7f + p * 0.9f;
                    revealGlowImage.rectTransform.localScale = new Vector3(gScale, gScale, 1f);
                    revealGlowImage.color = new Color(1f, 0.92f, 0.55f, 0.22f + p * 0.55f);
                }

                if (_revealTime >= ShakeDuration)
                {
                    _revealOpened = true;
                    if (revealHeaderText != null)
                    {
                        revealHeaderText.text = _revealDoneTitle;
                        revealHeaderText.color = Color.Lerp(_revealRarityColor, Color.white, 0.35f);
                    }
                    if (revealChestImage != null)
                    {
                        revealChestImage.rectTransform.anchoredPosition = _chestBasePos + new Vector2(0f, 215f);
                        revealChestImage.rectTransform.localScale = new Vector3(0.62f, 0.62f, 1f);
                    }
                    if (revealCardsRow != null)
                    {
                        revealCardsRow.SetActive(true);
                        revealCardsRow.transform.localScale = Vector3.one;
                    }
                    BeginOpenBurst();
                    AnimateRevealCards(0f);
                    if (revealCollectButton != null) revealCollectButton.gameObject.SetActive(true);
                }
            }
            else
            {
                float post = _revealTime - ShakeDuration;
                if (revealCardsRow != null) revealCardsRow.transform.localScale = Vector3.one;
                AnimateRevealCards(post);
                if (revealChestImage != null)
                {
                    // Ruong da mo: nhip nho nhang nhu dang "tho"
                    float breathe = 0.62f + Mathf.Sin(post * 3.2f) * 0.015f;
                    revealChestImage.rectTransform.localScale = new Vector3(breathe, breathe, 1f);
                }

                if (revealGlowImage != null)
                {
                    float pulse = 1.15f + Mathf.Sin(post * 4.5f) * 0.08f;
                    revealGlowImage.rectTransform.localScale = new Vector3(pulse, pulse, 1f);
                    revealGlowImage.color = new Color(_revealRarityColor.r, _revealRarityColor.g, _revealRarityColor.b, 0.36f);
                }
            }
        }

        // =====================================================================
        // HIEU UNG MO RUONG: tia sang xoay + nhay sang + sao lap lanh + the bat ra lan luot
        // =====================================================================
        private Vector2[] _spPos;
        private Vector2[] _spVel;
        private float[] _spLife;
        private float[] _spMax;
        private float[] _spSize;
        private Color[] _spCol;
        private float _spEmitAcc;
        private float _flashLeft;

        private void InitSparkles()
        {
            int n = revealSparkles != null ? revealSparkles.Length : 0;
            if (_spLife != null && _spLife.Length == n) return;
            _spPos = new Vector2[n];
            _spVel = new Vector2[n];
            _spLife = new float[n];
            _spMax = new float[n];
            _spSize = new float[n];
            _spCol = new Color[n];
        }

        private void ResetRevealFx()
        {
            InitSparkles();
            _spEmitAcc = 0f;
            _flashLeft = 0f;
            for (int i = 0; i < _spLife.Length; i++)
            {
                _spLife[i] = 0f;
                if (revealSparkles[i] != null) revealSparkles[i].gameObject.SetActive(false);
            }
            if (revealFlash != null) revealFlash.color = new Color(1f, 1f, 1f, 0f);
            if (revealRaysA != null) revealRaysA.color = new Color(1f, 0.9f, 0.5f, 0f);
            if (revealRaysB != null) revealRaysB.color = new Color(1f, 0.9f, 0.5f, 0f);
        }

        private void EmitSparkle(Vector2 origin, float angleDeg, float speed, float life, float size, Color col)
        {
            if (_spLife == null) return;
            for (int i = 0; i < _spLife.Length; i++)
            {
                if (_spLife[i] > 0f) continue;
                float rad = angleDeg * Mathf.Deg2Rad;
                _spPos[i] = origin;
                _spVel[i] = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * speed;
                _spLife[i] = _spMax[i] = life;
                _spSize[i] = size;
                _spCol[i] = col;
                if (revealSparkles[i] != null) revealSparkles[i].gameObject.SetActive(true);
                return;
            }
        }

        private void BeginOpenBurst()
        {
            SoundManager.Play("chest", 0.9f, 0.3f);
            _flashLeft = 0.55f;
            if (_revealTier >= 0 && art != null && revealChestImage != null)
                revealChestImage.sprite = art.ChestOpened(_revealTier);   // nap bat len, nui xu loe sang
            Vector2 origin = _chestBasePos;
            Color rare = Color.Lerp(_revealRarityColor, Color.white, 0.45f);
            for (int i = 0; i < 26; i++)
            {
                float ang = Random.Range(0f, 360f);
                Color col = i % 3 == 0 ? Color.white : (i % 3 == 1 ? rare : new Color(1f, 0.88f, 0.4f, 1f));
                EmitSparkle(origin + new Vector2(0f, 20f), ang, Random.Range(320f, 760f), Random.Range(0.9f, 1.5f), Random.Range(30f, 58f), col);
            }
        }

        private void UpdateRevealFx(float dt)
        {
            if (_spLife == null) InitSparkles();

            // Tia sang xoay nguoc chieu nhau; sang dan khi ruong rung, rat sang khi da mo
            float p = _revealOpened ? 1f : Mathf.Clamp01(_revealTime / ShakeDuration);
            float rayAlpha = _revealOpened ? 0.62f + Mathf.Sin(_revealTime * 3f) * 0.06f : 0.08f + 0.40f * p;
            Color rc = Color.Lerp(new Color(1f, 0.92f, 0.55f, 1f), _revealRarityColor, _revealOpened ? 0.55f : 0.25f);
            if (revealRaysA != null)
            {
                revealRaysA.rectTransform.localRotation = Quaternion.Euler(0f, 0f, _revealTime * 22f);
                revealRaysA.color = new Color(rc.r, rc.g, rc.b, rayAlpha);
            }
            if (revealRaysB != null)
            {
                revealRaysB.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -_revealTime * 15f);
                revealRaysB.color = new Color(1f, 1f, 1f, rayAlpha * 0.55f);
            }

            // Sao lap lanh bay quanh ruong (nhieu hon khi sap mo)
            float rate = _revealOpened ? 9f : 6f + 26f * p * p;
            _spEmitAcc += rate * dt;
            while (_spEmitAcc >= 1f)
            {
                _spEmitAcc -= 1f;
                float ang = Random.Range(0f, 360f);
                float rad = Random.Range(110f, _revealOpened ? 420f : 230f);
                Vector2 origin = _chestBasePos + new Vector2(Mathf.Cos(ang * Mathf.Deg2Rad), Mathf.Sin(ang * Mathf.Deg2Rad)) * rad;
                Color col = Random.value < 0.5f ? Color.white : Color.Lerp(_revealRarityColor, Color.white, 0.5f);
                EmitSparkle(origin, Random.Range(60f, 120f), Random.Range(25f, 70f), Random.Range(0.7f, 1.2f), Random.Range(16f, 34f), col);
            }

            for (int i = 0; i < _spLife.Length; i++)
            {
                if (_spLife[i] <= 0f) continue;
                _spLife[i] -= dt;
                Image img = revealSparkles[i];
                if (img == null) continue;
                if (_spLife[i] <= 0f)
                {
                    img.gameObject.SetActive(false);
                    continue;
                }
                _spPos[i] += _spVel[i] * dt;
                _spVel[i] *= (1f - Mathf.Min(1f, 1.6f * dt));
                float k = _spLife[i] / _spMax[i];
                float twinkle = 0.65f + 0.35f * Mathf.Sin((_revealTime + i) * 18f);
                float sz = _spSize[i] * (0.4f + 0.9f * k);
                RectTransform r = img.rectTransform;
                r.anchoredPosition = _spPos[i];
                r.sizeDelta = new Vector2(sz, sz);
                r.localRotation = Quaternion.Euler(0f, 0f, _revealTime * 140f + i * 37f);
                Color c = _spCol[i];
                c.a = Mathf.Clamp01(k * 1.6f) * twinkle;
                img.color = c;
            }

            // Nhay sang trang luc ruong bung mo
            if (revealFlash != null)
            {
                if (_flashLeft > 0f)
                {
                    _flashLeft = Mathf.Max(0f, _flashLeft - dt);
                    float a = Mathf.Pow(_flashLeft / 0.55f, 1.6f);
                    revealFlash.color = new Color(1f, 0.97f, 0.88f, a * 0.95f);
                }
                else if (revealFlash.color.a > 0f)
                {
                    revealFlash.color = new Color(1f, 1f, 1f, 0f);
                }
            }
        }

        /// <summary>The vat pham bat ra LAN LUOT (moi the tre 0.14s): phong to qua roi chinh lai, xoay nhe.</summary>
        private void AnimateRevealCards(float post)
        {
            if (revealCards == null) return;
            for (int i = 0; i < revealCards.Length; i++)
            {
                GameObject go = revealCards[i];
                if (go == null || !go.activeSelf) continue;
                float t = Mathf.Clamp01((post - 0.18f - 0.14f * i) / 0.34f);
                float s;
                if (t <= 0f) s = 0f;
                else if (t < 0.6f) s = Mathf.Lerp(0f, 1.16f, t / 0.6f);
                else s = Mathf.Lerp(1.16f, 1f, (t - 0.6f) / 0.4f);
                float tilt = (1f - t) * (i % 2 == 0 ? -10f : 10f);
                go.transform.localScale = new Vector3(s, s, 1f);
                go.transform.localRotation = Quaternion.Euler(0f, 0f, tilt);
            }
        }

        private int _revealTier = -1;

        private void StartChestReveal(Sprite chestSprite, string title, Color rarityColor,
            GachaRollResult bestGear, int totalShards, RuneItem bonusRune, int bonusDia, int tier = -1)
        {
            if (chestRevealOverlay == null) return;
            _revealTier = tier;
            if (tier >= 0 && art != null) chestSprite = art.ChestClosed(tier);
            _revealActive = true;
            RevealBusy = true;
            _revealOpened = false;
            _revealTime = 0f;
            _revealRarityColor = rarityColor;
            _revealDoneTitle = title;

            chestRevealOverlay.SetActive(true);
            ResetRevealFx();
            if (revealHeaderText != null)
            {
                revealHeaderText.text = "ĐANG MỞ RƯƠNG...";
                revealHeaderText.color = new Color(1f, 0.92f, 0.45f, 1f);
            }
            if (revealChestImage != null)
            {
                if (chestSprite != null) revealChestImage.sprite = chestSprite;
                if (!_hasChestBasePos) { _chestBasePos = revealChestImage.rectTransform.anchoredPosition; _hasChestBasePos = true; }
                revealChestImage.rectTransform.anchoredPosition = _chestBasePos;
                revealChestImage.rectTransform.localScale = Vector3.one;
            }
            if (revealCardsRow != null) revealCardsRow.SetActive(false);
            if (revealCollectButton != null) revealCollectButton.gameObject.SetActive(false);

            // Populate up to 3 Loot Cards: Rune + Diamonds + Purple Gems (exact drops by chest type!)
            int cardIdx = 0;
            if (bonusRune != null)
            {
                RuneDef rdef = GameBalance.GetRuneDef((RuneType)bonusRune.type);
                Sprite rIco = art != null ? art.Rune(bonusRune.type) : null;
                Color rCol = RuneCardColors[Mathf.Clamp(bonusRune.type, 0, RuneCardColors.Length - 1)];
                string rTitle = rdef.Name + "\n" + bonusRune.stars + " SAO" + (bonusRune.level > 1 ? "  +" + bonusRune.level : string.Empty);
                string rSub = rdef.StatLabel + " +" + GameBalance.RuneStatValue(bonusRune.type, bonusRune.level, bonusRune.stars) + rdef.Unit;
                SetRevealCard(cardIdx++, rIco, rCol, rTitle, rSub);
            }

            if (bonusDia > 0 && cardIdx < 3)
            {
                SetRevealCard(cardIdx++, art != null ? art.GemSprite : null, BannerRare, "+" + bonusDia + "\nKIM CƯƠNG", "Diamonds");
            }

            if (totalShards > 0 && cardIdx < 3)
            {
                SetRevealCard(cardIdx++, art != null ? art.IconPurpleGemSprite : null, BannerEpic, "+" + totalShards + "\nGEM TÍM", "Purple Gems");
            }

            if (revealCards != null)
            {
                for (int i = cardIdx; i < revealCards.Length; i++)
                    if (revealCards[i] != null) revealCards[i].SetActive(false);
            }
        }

        private void SetRevealCard(int idx, Sprite icon, Color bgCol, string title, string sub)
        {
            if (revealCards == null || idx >= revealCards.Length || revealCards[idx] == null) return;
            revealCards[idx].SetActive(true);
            if (revealCardBgs != null && idx < revealCardBgs.Length && revealCardBgs[idx] != null)
                revealCardBgs[idx].color = bgCol;
            if (revealCardIcons != null && idx < revealCardIcons.Length && revealCardIcons[idx] != null && icon != null)
                revealCardIcons[idx].sprite = icon;
            if (revealCardTitles != null && idx < revealCardTitles.Length && revealCardTitles[idx] != null)
                revealCardTitles[idx].text = title;
            if (revealCardSubs != null && idx < revealCardSubs.Length && revealCardSubs[idx] != null)
                revealCardSubs[idx].text = sub;
        }

        private Sprite GearIconForSlot(GearSlot slot)
        {
            if (art == null) return null;
            switch (slot)
            {
                case GearSlot.Weapon: return art.IconStatSword;
                case GearSlot.Armor: return art.IconStatShield;
                case GearSlot.Banner: return art.IconCrownSprite;
                default: return art.IconStatTarget;
            }
        }

        private void HideChestReveal()
        {
            _revealActive = false;
            RevealBusy = false;
            _revealOpened = false;
            if (chestRevealOverlay != null) chestRevealOverlay.SetActive(false);
        }

        private void SwitchTab(int tab)
        {
            _activeTab = Mathf.Clamp(tab, 0, 3);
            if (tabPanels != null)
            {
                for (int i = 0; i < tabPanels.Length; i++)
                    if (tabPanels[i] != null) tabPanels[i].SetActive(i == _activeTab);
            }
            if (tabBgs != null)
            {
                for (int i = 0; i < tabBgs.Length; i++)
                    if (tabBgs[i] != null) tabBgs[i].color = i == _activeTab ? TabActiveCol : TabIdleCol;
            }
            if (footerTipText != null && _activeTab < TabTips.Length)
                footerTipText.text = TabTips[_activeTab];
            Refresh();
        }

        private void OnOpenChest(bool royal, bool freeAd, int count, bool usePurpleGem)
        {
            if (_game == null) return;
            GachaRollResult best;
            int totalShards;
            RuneItem bonusRune;
            if (freeAd && !_game.TryConsumeAdChest())
            {
                SetBanner("Hôm nay bạn đã nhận rương miễn phí rồi. Mai quay lại nhé!", BannerError);
                ToastActivity.Show("Rương miễn phí chỉ nhận 1 lần mỗi ngày!");
                Refresh();
                return;
            }
            if (!_game.OpenGachaChestBatch(royal, freeAd, count, usePurpleGem, out best, out totalShards, out bonusRune))
            {
                string need = usePurpleGem ? "Thiếu Gem Tím!" : "Thiếu Kim Cương! Hãy hạ Trùm hoặc nhận quà hàng ngày.";
                SetBanner(need, BannerError);
                ToastActivity.Show(need);
                return;
            }

            string msg = "";
            if (bonusRune != null)
                msg += "[" + GameBalance.GetRuneDef((RuneType)bonusRune.type).Name + " " + bonusRune.stars + "*]  ";
            if (best.BonusGems > 0) msg += "+" + best.BonusGems + " KC  ";
            if (totalShards > 0) msg += "+" + totalShards + " GEM";
            int guideExtraDia = 0;
            if (freeAd && _game.GuideStep == 4)
            {
                guideExtraDia = 100;
                _game.GrantGuideChestBonus();   // rương miễn phí ĐẦU TIÊN: tặng thêm 100 Kim Cương
                msg += "  +100 KC (RƯƠNG ĐẦU TIÊN!)";
                GuideDirector.Notify("adChest");
            }

            Color col = RarityBannerColor(best.Rarity);
            SetBanner(msg.Trim(), col);

            int tier = royal ? 3 : (freeAd ? 0 : 1);
            string revealTitle = bonusRune != null && bonusRune.stars >= 5 ? "RUNE 5 SAO!" : (royal ? "CHIẾN LỢI PHẨM HOÀNG KIM!" : (count > 1 ? "ĐÃ MỞ " + count + " RƯƠNG!" : "ĐÃ MỞ RƯƠNG!"));
            StartChestReveal(null, revealTitle, col, best, totalShards, bonusRune, best.BonusGems + guideExtraDia, tier);
            Refresh();
        }

        // ---------------- Ruong Ham Nguc (nut tao luc chay, hien khi co ruong) ----------------
        private Button _dungeonChestBtn;
        private Text _dungeonChestLabel;

        private void RefreshDungeonChestButton()
        {
            int n = DungeonSystem.Chests;
            if (_dungeonChestBtn == null)
            {
                if (tabPanels == null || tabPanels.Length == 0 || tabPanels[0] == null || n <= 0) return;
                var go = new GameObject("DungeonChestButton", typeof(RectTransform), typeof(Image), typeof(Button));
                go.layer = tabPanels[0].layer;
                var rt = (RectTransform)go.transform;
                rt.SetParent(tabPanels[0].transform, false);
                rt.anchorMin = new Vector2(0.22f, 0.012f);
                rt.anchorMax = new Vector2(0.78f, 0.085f);
                rt.offsetMin = rt.offsetMax = Vector2.zero;
                var img = go.GetComponent<Image>();
                img.color = new Color(0.55f, 0.22f, 0.70f, 1f);
                var outline = go.AddComponent<Outline>();
                outline.effectColor = new Color(1f, 0.85f, 0.3f, 1f);
                outline.effectDistance = new Vector2(2f, -2f);
                _dungeonChestBtn = go.GetComponent<Button>();
                _dungeonChestBtn.targetGraphic = img;
                var tgo = new GameObject("Label", typeof(RectTransform), typeof(Text));
                tgo.layer = go.layer;
                var trt = (RectTransform)tgo.transform;
                trt.SetParent(rt, false);
                trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.offsetMin = trt.offsetMax = Vector2.zero;
                _dungeonChestLabel = tgo.GetComponent<Text>();
                _dungeonChestLabel.font = goldText != null ? goldText.font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                _dungeonChestLabel.fontSize = 28;
                _dungeonChestLabel.fontStyle = FontStyle.Bold;
                _dungeonChestLabel.alignment = TextAnchor.MiddleCenter;
                _dungeonChestLabel.color = Color.white;
                _dungeonChestLabel.raycastTarget = false;
                _dungeonChestBtn.SetClickListener(OnOpenDungeonChest);
            }
            _dungeonChestBtn.gameObject.SetActive(n > 0);
            if (_dungeonChestLabel != null) _dungeonChestLabel.text = "MỞ RƯƠNG HẦM NGỤC  x" + n;
        }

        private void OnOpenDungeonChest()
        {
            if (_game == null) return;
            GachaRollResult best;
            int totalShards;
            RuneItem bonusRune;
            if (!_game.OpenDungeonChest(out best, out totalShards, out bonusRune))
            {
                Refresh();
                return;
            }
            string msg = "";
            if (bonusRune != null)
                msg += "[" + GameBalance.GetRuneDef((RuneType)bonusRune.type).Name + " " + bonusRune.stars + "*]  ";
            if (best.BonusGems > 0) msg += "+" + best.BonusGems + " KC  ";
            if (totalShards > 0) msg += "+" + totalShards + " GEM";
            Color col = RarityBannerColor(best.Rarity);
            SetBanner(msg.Trim(), col);
            StartChestReveal(null, bonusRune != null && bonusRune.stars >= 5 ? "RUNE 5 SAO!" : "RƯƠNG HẦM NGỤC!", col, best, totalShards, bonusRune, best.BonusGems, 3);
            Refresh();
        }

        private void OnOpenGoldChest()
        {
            if (_game == null) return;
            GachaRollResult best;
            int totalShards;
            RuneItem bonusRune;
            if (!_game.OpenGoldChest(out best, out totalShards, out bonusRune))
            {
                SetBanner("Thiếu Kim Cương!", BannerError);
                ToastActivity.Show("Thiếu Kim Cương! Hãy hạ Trùm hoặc nhận quà hàng ngày.");
                return;
            }
            string msg = "";
            if (bonusRune != null)
                msg += "[" + GameBalance.GetRuneDef((RuneType)bonusRune.type).Name + " " + bonusRune.stars + "*]  ";
            if (best.BonusGems > 0) msg += "+" + best.BonusGems + " KC  ";
            if (totalShards > 0) msg += "+" + totalShards + " GEM";
            Color col = RarityBannerColor(best.Rarity);
            SetBanner(msg.Trim(), col);
            StartChestReveal(null, bonusRune != null && bonusRune.stars >= 5 ? "RUNE 5 SAO!" : "RƯƠNG VÀNG ĐÃ MỞ!", col, best, totalShards, bonusRune, best.BonusGems, 2);
            Refresh();
        }

        private void OnUpgradeRelic(TowerRelicId id)
        {
            if (_game == null) return;
            TowerRelicDef def = GameBalance.GetTowerRelic(id);
            if (_game.TryUpgradeTowerRelic(id))
            {
                int lv = _game.GetTowerRelicLevel(id);
                SetBanner("ĐÃ NÂNG " + def.Name + " LÊN Lv." + lv + " (" + def.BonusDesc(lv) + ")", BannerSuccess);
                Refresh();
            }
            else
            {
                string msg = _game.GetTowerRelicLevel(id) >= GameBalance.TowerRelicMaxLevel
                    ? def.Name + " đã đạt cấp tối đa!"
                    : (def.UsePurpleGem ? "Thiếu Gem Tím!" : "Thiếu Kim Cương!");
                SetBanner(msg, BannerError);
                ToastActivity.Show(msg);
            }
        }

        private void OnBuyGoldPouch()
        {
            if (_game == null) return;
            BigInteger gold;
            if (_game.TryBuyGoldPouch(out gold))
            {
                SetBanner("ĐÃ ĐỔI! Nhận +" + NumberFormat.Format(gold) + " VÀNG!", BannerRare);
                Refresh();
            }
            else ToastActivity.Show("Cần " + GameBalance.GoldPouchGemCost + " Kim Cương!");
        }

        private void OnBuyShardBundle()
        {
            if (_game == null) return;
            if (_game.TryBuyShardBundle())
            {
                SetBanner("ĐÃ ĐỔI! Nhận +" + GameBalance.ShardBundleAmount + " GEM TÍM!", BannerEpic);
                Refresh();
            }
            else ToastActivity.Show("Cần " + GameBalance.ShardBundleGemCost + " Kim Cương!");
        }

        private void OnBuyMegaBoost()
        {
            if (_game == null) return;
            if (_game.TryBuyMegaBoost())
            {
                SetBanner("THUỐC TỐC ĐỘ BẬT! x2 tốc bắn & x2 Vàng trong 5 PHÚT!", BannerGold);
                Refresh();
            }
            else ToastActivity.Show("Cần " + GameBalance.MegaBoostGemCost + " Kim Cương!");
        }

        private void OnBuyHealLives()
        {
            if (_game == null) return;
            if (_game.Lives >= GameBalance.MaxLives)
            {
                ToastActivity.Show("Mạng của thành đã đầy (" + GameBalance.MaxLives + "/" + GameBalance.MaxLives + ")!");
                return;
            }
            if (_game.TryBuyHealLives())
            {
                SetBanner("ĐÃ HỒI THÀNH! Mạng: " + _game.Lives + "/" + GameBalance.MaxLives, BannerSuccess);
                Refresh();
            }
            else ToastActivity.Show("Cần " + GameBalance.HealLivesGemCost + " Kim Cương!");
        }

        private void OnClaimDaily()
        {
            if (_game == null) return;
            if (_game.TryClaimDailyDeal())
            {
                SetBanner("QUÀ HÀNG NGÀY! Nhận +" + GameBalance.DailyFreeDia + " Kim Cương & +" + GameBalance.DailyFreePurpleGems + " Gem Tím!", BannerSuccess);
                Refresh();
            }
        }

        private void OnClaimStarter()
        {
            if (_game == null) return;
            GachaRollResult gear;
            RuneItem rune;
            if (_game.TryClaimStarterPack(out gear, out rune))
            {
                SetBanner("ĐÃ NHẬN GÓI KHỞ ĐẦU! +500 Kim Cương, +50 Gem Tím, trang bị hiếm & Rune 5*!", BannerGold);
                StartChestReveal(null, "GÓI KHỞ ĐẦU!", BannerGold, gear, GameBalance.StarterPackPurpleGems, rune, GameBalance.StarterPackDia, 3);
                Refresh();
            }
        }

        private void OnBuyDiaPack(int amount)
        {
            if (_game == null) return;
            _game.ClaimTestDiamondPack(amount);
            SetBanner("(NẠP THỬ) Nhận +" + amount + " Kim Cương!", BannerRare);
            Refresh();
        }

        private void OnOpenHeroClicked()
        {
            MergeGame g = _game;
            CloseSelf(false);
            if (g != null) HeroModal.Show(g);
        }

        private void SetBanner(string text, Color bg)
        {
            if (resultBannerText != null) resultBannerText.text = text;
            if (resultBannerBg != null)
            {
                resultBannerBg.color = bg;
                bool has = !string.IsNullOrEmpty(text);
                resultBannerBg.gameObject.SetActive(has);   // thanh den chi hien khi co ket qua
                if (has)
                {
                    Transform content = resultBannerBg.transform.parent != null ? resultBannerBg.transform.parent.Find("ShopContent") : null;
                    if (content != null) resultBannerBg.transform.SetSiblingIndex(content.GetSiblingIndex() + 1);   // ve de len tren khung noi dung
                }
            }
        }

        static Color RarityBannerColor(int rarity)
        {
            switch (rarity)
            {
                case 1: return BannerCommon;
                case 2: return BannerRare;
                case 3: return BannerEpic;
                case 4: return BannerGold;
                default: return BannerIdle;
            }
        }

        private void Refresh()
        {
            if (_game == null) return;
            int dia = _game.Gems;
            int pgem = _game.Shards;

            if (goldText != null) goldText.text = NumberFormat.Format(_game.Data.Gold);
            if (diaText != null) diaText.text = dia.ToString();
            if (gemText != null) gemText.text = pgem.ToString();

            RefreshDungeonChestButton();
            // Tab 0: Pity & Chest buttons
            int pity = _game.Data.GachaPity;
            if (pityText != null) pityText.text = "ĐẢM BẢO (SỬ THI+): " + pity + "/" + GameBalance.GachaPityThreshold;
            if (pityFill != null) pityFill.fillAmount = Mathf.Clamp01(pity / (float)GameBalance.GachaPityThreshold);

            if (adChestButton != null) adChestButton.interactable = !_game.IsAdChestClaimedToday();   // rương miễn phí: 1 lần / ngày
            if (stdChest1Button != null) stdChest1Button.interactable = dia >= GameBalance.StandardChestGemCost;
            if (stdChest5Button != null) stdChest5Button.interactable = dia >= GameBalance.StandardChest5GemCost;
            if (goldChestButton != null) goldChestButton.interactable = dia >= GameBalance.GoldChestGemCost;
            if (royalDiaButton != null) royalDiaButton.interactable = dia >= GameBalance.RoyalChestGemCost;
            if (royalGemButton != null) royalGemButton.interactable = pgem >= GameBalance.RoyalChestPurpleGemCost;

            // Tab 1: 6 Tower Relics
            if (relicBuyButtons != null)
            {
                for (int i = 0; i < relicBuyButtons.Length && i < GameBalance.TowerRelicCount; i++)
                {
                    TowerRelicId rid = (TowerRelicId)i;
                    TowerRelicDef def = GameBalance.GetTowerRelic(rid);
                    int lv = _game.GetTowerRelicLevel(rid);
                    bool maxed = lv >= GameBalance.TowerRelicMaxLevel;
                    int cost = GameBalance.TowerRelicCost(rid, lv);

                    if (relicLvTexts != null && i < relicLvTexts.Length && relicLvTexts[i] != null)
                        relicLvTexts[i].text = "LV." + lv + "/" + GameBalance.TowerRelicMaxLevel;
                    if (relicBonusTexts != null && i < relicBonusTexts.Length && relicBonusTexts[i] != null)
                        relicBonusTexts[i].text = lv > 0 ? def.BonusDesc(lv) : "Chưa mở (" + def.BonusDesc(1) + ")";
                    if (relicBuyLabels != null && i < relicBuyLabels.Length && relicBuyLabels[i] != null)
                        relicBuyLabels[i].text = maxed ? "TỐI ĐA" : cost.ToString();
                    if (relicBuyButtons[i] != null)
                        relicBuyButtons[i].interactable = !maxed && (def.UsePurpleGem ? pgem >= cost : dia >= cost);
                }
            }

            // Tab 2: Supplies
            if (goldPouchButton != null) goldPouchButton.interactable = dia >= GameBalance.GoldPouchGemCost;
            if (goldPouchDescText != null)
                goldPouchDescText.text = "Nhận ngay vàng treo 30 phút (+" + NumberFormat.Format(_game.GetGoldPouchAmount()) + " Vàng)";
            if (shardBundleButton != null) shardBundleButton.interactable = dia >= GameBalance.ShardBundleGemCost;
            if (megaBoostButton != null) megaBoostButton.interactable = dia >= GameBalance.MegaBoostGemCost;
            if (healLivesButton != null) healLivesButton.interactable = dia >= GameBalance.HealLivesGemCost && _game.Lives < GameBalance.MaxLives;
            if (healLivesDescText != null)
                healLivesDescText.text = "Hồi đầy mạng cho thành (Hiện tại: " + _game.Lives + "/" + GameBalance.MaxLives + ")";

            // Tab 3: Deals
            bool dailyDone = _game.IsDailyDealClaimedToday();
            if (dailyDealButton != null) dailyDealButton.interactable = !dailyDone;
            if (dailyDealLabel != null) dailyDealLabel.text = dailyDone ? "ĐÃ NHẬN" : "NHẬN MIỄN PHÍ";

            bool starterDone = _game.Data.StarterPackClaimed;
            if (starterPackButton != null) starterPackButton.interactable = !starterDone;
            if (starterPackLabel != null) starterPackLabel.text = starterDone ? "ĐÃ NHẬN" : "NHẬN MIỄN PHÍ";
        }
    }
}
