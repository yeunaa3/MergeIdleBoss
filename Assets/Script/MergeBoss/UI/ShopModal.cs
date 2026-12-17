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

        [SerializeField] private Button openHeroButton;
        [SerializeField] private Button closeButton;

        [Header("Huong dan lan dau mo SHOP (v69)")]
        [SerializeField] private AldricGuideOverlay guideOverlay;

        private static bool _seenShopGuide;
        public static void ResetGuideSeen() { _seenShopGuide = false; }

        private MergeGame _game;
        private int _activeTab;

        // Chest Reveal Animation state
        private bool _revealActive;
        private bool _revealOpened;
        private float _revealTime;
        private Color _revealRarityColor = BannerGold;
        private string _revealDoneTitle = "CHEST OPENED!";
        private Vector2 _chestBasePos;
        private bool _hasChestBasePos;

        const float ShakeDuration = 0.55f;

        static readonly Color TabActiveCol = new Color(0.16f, 0.77f, 0.33f, 1f);
        static readonly Color TabIdleCol = new Color(0.28f, 0.19f, 0.19f, 1f);
        static readonly Color BannerIdle = new Color(0.22f, 0.14f, 0.14f, 1f);
        static readonly Color BannerCommon = new Color(0.32f, 0.38f, 0.46f, 1f);
        static readonly Color BannerRare = new Color(0.16f, 0.44f, 0.72f, 1f);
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
            if (stdChest1Button != null) stdChest1Button.SetClickListener(() => OnOpenChest(false, false, 1, false));
            if (stdChest5Button != null) stdChest5Button.SetClickListener(() => OnOpenChest(false, false, 5, false));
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
                        revealChestImage.rectTransform.anchoredPosition = _chestBasePos + new Vector2(0f, 128f);
                        revealChestImage.rectTransform.localScale = new Vector3(0.68f, 0.68f, 1f);
                    }
                    if (revealCardsRow != null)
                    {
                        revealCardsRow.SetActive(true);
                        revealCardsRow.transform.localScale = Vector3.one * 0.55f;
                    }
                    if (revealCollectButton != null) revealCollectButton.gameObject.SetActive(true);
                }
            }
            else
            {
                float post = _revealTime - ShakeDuration;
                if (revealCardsRow != null && post < 0.32f)
                {
                    float t = Mathf.Clamp01(post / 0.26f);
                    // Spring pop: 0.55 -> 1.07 -> 1.00
                    float s = t < 0.7f ? Mathf.Lerp(0.55f, 1.07f, t / 0.7f) : Mathf.Lerp(1.07f, 1.0f, (t - 0.7f) / 0.3f);
                    revealCardsRow.transform.localScale = new Vector3(s, s, 1f);
                }
                else if (revealCardsRow != null)
                {
                    revealCardsRow.transform.localScale = Vector3.one;
                }

                if (revealGlowImage != null)
                {
                    float pulse = 1.15f + Mathf.Sin(post * 4.5f) * 0.08f;
                    revealGlowImage.rectTransform.localScale = new Vector3(pulse, pulse, 1f);
                    revealGlowImage.color = new Color(_revealRarityColor.r, _revealRarityColor.g, _revealRarityColor.b, 0.36f);
                }
            }
        }

        private void StartChestReveal(Sprite chestSprite, string title, Color rarityColor,
            GachaRollResult bestGear, int totalShards, RuneItem bonusRune, int bonusDia)
        {
            if (chestRevealOverlay == null) return;
            _revealActive = true;
            _revealOpened = false;
            _revealTime = 0f;
            _revealRarityColor = rarityColor;
            _revealDoneTitle = title;

            chestRevealOverlay.SetActive(true);
            if (revealHeaderText != null)
            {
                revealHeaderText.text = "OPENING CHEST...";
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
                string rTitle = rdef.Name + "\n" + bonusRune.stars + "*  LV." + bonusRune.level;
                string rSub = rdef.StatLabel + " +" + GameBalance.RuneStatValue(bonusRune.type, bonusRune.level, bonusRune.stars) + rdef.Unit;
                SetRevealCard(cardIdx++, rIco, rCol, rTitle, rSub);
            }

            if (bonusDia > 0 && cardIdx < 3)
            {
                SetRevealCard(cardIdx++, art != null ? art.GemSprite : null, BannerRare, "+" + bonusDia + "\nDIAMONDS", "Diamonds");
            }

            if (totalShards > 0 && cardIdx < 3)
            {
                SetRevealCard(cardIdx++, art != null ? art.IconPurpleGemSprite : null, BannerEpic, "+" + totalShards + "\nPURPLE GEMS", "Purple Gems");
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
            if (!_game.OpenGachaChestBatch(royal, freeAd, count, usePurpleGem, out best, out totalShards, out bonusRune))
            {
                string need = usePurpleGem ? "Not enough Purple Gems!" : "Not enough Diamonds! Defeat Bosses or claim Daily Gift.";
                SetBanner(need, BannerError);
                ToastActivity.Show(need);
                return;
            }

            string msg = "";
            if (bonusRune != null)
                msg += "[" + GameBalance.GetRuneDef((RuneType)bonusRune.type).Name + " " + bonusRune.stars + "*]  ";
            if (best.BonusGems > 0) msg += "+" + best.BonusGems + " DIA  ";
            if (totalShards > 0) msg += "+" + totalShards + " P.GEM";

            Color col = RarityBannerColor(best.Rarity);
            SetBanner(msg.Trim(), col);

            Sprite chestSp = art == null ? null : (royal ? art.ChestRoyalSprite : (freeAd ? art.ChestWoodSprite : art.ChestSilverSprite));
            string revealTitle = bonusRune != null && bonusRune.stars >= 5 ? "5-STAR RUNE!" : (royal ? "ROYAL LOOT!" : (count > 1 ? "x" + count + " CHESTS OPENED!" : "CHEST OPENED!"));
            StartChestReveal(chestSp, revealTitle, col, best, totalShards, bonusRune, best.BonusGems);
            Refresh();
        }

        private void OnUpgradeRelic(TowerRelicId id)
        {
            if (_game == null) return;
            TowerRelicDef def = GameBalance.GetTowerRelic(id);
            if (_game.TryUpgradeTowerRelic(id))
            {
                int lv = _game.GetTowerRelicLevel(id);
                SetBanner("UPGRADED " + def.Name + " TO LV." + lv + " (" + def.BonusDesc(lv) + ")", BannerSuccess);
                Refresh();
            }
            else
            {
                string msg = _game.GetTowerRelicLevel(id) >= GameBalance.TowerRelicMaxLevel
                    ? def.Name + " is at MAX LEVEL!"
                    : (def.UsePurpleGem ? "Not enough Purple Gems!" : "Not enough Diamonds!");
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
                SetBanner("EXCHANGED! Received +" + NumberFormat.Format(gold) + " GOLD!", BannerRare);
                Refresh();
            }
            else ToastActivity.Show("Need " + GameBalance.GoldPouchGemCost + " Diamonds!");
        }

        private void OnBuyShardBundle()
        {
            if (_game == null) return;
            if (_game.TryBuyShardBundle())
            {
                SetBanner("EXCHANGED! Received +" + GameBalance.ShardBundleAmount + " PURPLE GEMS!", BannerEpic);
                Refresh();
            }
            else ToastActivity.Show("Need " + GameBalance.ShardBundleGemCost + " Diamonds!");
        }

        private void OnBuyMegaBoost()
        {
            if (_game == null) return;
            if (_game.TryBuyMegaBoost())
            {
                SetBanner("SPEED POTION ACTIVE! x2 Fire Rate & x2 Gold for 5 MINUTES!", BannerGold);
                Refresh();
            }
            else ToastActivity.Show("Need " + GameBalance.MegaBoostGemCost + " Diamonds!");
        }

        private void OnBuyHealLives()
        {
            if (_game == null) return;
            if (_game.Lives >= GameBalance.MaxLives)
            {
                ToastActivity.Show("Castle Lives are already full (" + GameBalance.MaxLives + "/" + GameBalance.MaxLives + ")!");
                return;
            }
            if (_game.TryBuyHealLives())
            {
                SetBanner("CASTLE HEALED! Lives: " + _game.Lives + "/" + GameBalance.MaxLives, BannerSuccess);
                Refresh();
            }
            else ToastActivity.Show("Need " + GameBalance.HealLivesGemCost + " Diamonds!");
        }

        private void OnClaimDaily()
        {
            if (_game == null) return;
            if (_game.TryClaimDailyDeal())
            {
                SetBanner("DAILY GIFT! Received +" + GameBalance.DailyFreeDia + " Diamonds & +" + GameBalance.DailyFreePurpleGems + " Purple Gems!", BannerSuccess);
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
                SetBanner("STARTER PACK CLAIMED! +500 Diamonds, +50 Purple Gems, Rare+ Gear & 5* Rune!", BannerGold);
                StartChestReveal(art != null ? art.ChestRoyalSprite : null, "STARTER PACK!", BannerGold, gear, GameBalance.StarterPackPurpleGems, rune, GameBalance.StarterPackDia);
                Refresh();
            }
        }

        private void OnBuyDiaPack(int amount)
        {
            if (_game == null) return;
            _game.ClaimTestDiamondPack(amount);
            SetBanner("(DEMO IAP) Received +" + amount + " Diamonds!", BannerRare);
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
            if (resultBannerBg != null) resultBannerBg.color = bg;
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

            // Tab 0: Pity & Chest buttons
            int pity = _game.Data.GachaPity;
            if (pityText != null) pityText.text = "PITY GUARANTEE (EPIC+): " + pity + "/" + GameBalance.GachaPityThreshold;
            if (pityFill != null) pityFill.fillAmount = Mathf.Clamp01(pity / (float)GameBalance.GachaPityThreshold);

            if (adChestButton != null) adChestButton.interactable = true;
            if (stdChest1Button != null) stdChest1Button.interactable = dia >= GameBalance.StandardChestGemCost;
            if (stdChest5Button != null) stdChest5Button.interactable = dia >= GameBalance.StandardChest5GemCost;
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
                        relicBonusTexts[i].text = lv > 0 ? def.BonusDesc(lv) : "Locked (" + def.BonusDesc(1) + ")";
                    if (relicBuyLabels != null && i < relicBuyLabels.Length && relicBuyLabels[i] != null)
                        relicBuyLabels[i].text = maxed ? "MAX" : (cost + (def.UsePurpleGem ? " GEM" : " DIA"));
                    if (relicBuyButtons[i] != null)
                        relicBuyButtons[i].interactable = !maxed && (def.UsePurpleGem ? pgem >= cost : dia >= cost);
                }
            }

            // Tab 2: Supplies
            if (goldPouchButton != null) goldPouchButton.interactable = dia >= GameBalance.GoldPouchGemCost;
            if (goldPouchDescText != null)
                goldPouchDescText.text = "Instant 30m Idle Gold (+" + NumberFormat.Format(_game.GetGoldPouchAmount()) + " Gold)";
            if (shardBundleButton != null) shardBundleButton.interactable = dia >= GameBalance.ShardBundleGemCost;
            if (megaBoostButton != null) megaBoostButton.interactable = dia >= GameBalance.MegaBoostGemCost;
            if (healLivesButton != null) healLivesButton.interactable = dia >= GameBalance.HealLivesGemCost && _game.Lives < GameBalance.MaxLives;
            if (healLivesDescText != null)
                healLivesDescText.text = "Restore Full Castle Lives (Current: " + _game.Lives + "/" + GameBalance.MaxLives + ")";

            // Tab 3: Deals
            bool dailyDone = _game.IsDailyDealClaimedToday();
            if (dailyDealButton != null) dailyDealButton.interactable = !dailyDone;
            if (dailyDealLabel != null) dailyDealLabel.text = dailyDone ? "CLAIMED" : "CLAIM FREE";

            bool starterDone = _game.Data.StarterPackClaimed;
            if (starterPackButton != null) starterPackButton.interactable = !starterDone;
            if (starterPackLabel != null) starterPackLabel.text = starterDone ? "OWNED" : "CLAIM (DEMO)";
        }
    }
}
