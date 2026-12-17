using System.Globalization;
using Core.PubSub;
using Core.UI;
using MergeBoss.Core;
using UnityEngine;
using UnityEngine.UI;
using ZBase.Foundation.PubSub;
using BigInteger = System.Numerics.BigInteger;

namespace MergeBoss.UI
{
    /// <summary>
    /// Popup Prestige / Meta (Resources/UI/PrestigeModal):
    /// - Xem Huan Chuong dang co & he so suc manh vinh vien
    /// - Bam PRESTIGE RESET de doi thanh tich vong hien tai lay Huan Chuong
    /// - Mua 4 nang cap vinh vien (War Banner, Start Slots, Keep Auto-Merge, Start Tier).
    /// </summary>
    public sealed class PrestigeModal : BaseModal
    {
        public const string ResourceKey = "UI/PrestigeModal";

        [SerializeField] private Text summaryText;
        [SerializeField] private Button prestigeButton;
        [SerializeField] private Text prestigeLabel;
        [SerializeField] private Text[] metaTitles;
        [SerializeField] private Text[] metaDescs;
        [SerializeField] private Button[] metaButtons;
        [SerializeField] private Text[] metaCostLabels;
        [SerializeField] private Button closeButton;

        private MergeGame _game;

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
                Debug.LogError("[PrestigeModal] Thieu MergeGame");
                return;
            }

            prestigeButton.SetClickListener(OnPrestigeClicked);
            closeButton.SetClickListener(OnCloseClicked);
            for (int i = 0; i < metaButtons.Length; i++)
            {
                int idx = i;
                metaButtons[i].SetClickListener(() => OnMetaBuyClicked((MetaUpgradeId)idx));
            }
            Refresh();
        }

        private void OnPrestigeClicked()
        {
            if (_game == null) return;
            BigInteger gained = _game.TryPrestigeReset();
            if (gained.Sign > 0)
            {
                ToastActivity.Show("PRESTIGE!  +" + NumberFormat.Format(gained) + " Medals!");
                Refresh();
            }
        }

        private void OnMetaBuyClicked(MetaUpgradeId id)
        {
            if (_game == null) return;
            if (_game.TryBuyMetaUpgrade(id)) Refresh();
        }

        private void OnCloseClicked()
        {
            CloseSelf();
        }

        private void Refresh()
        {
            if (_game == null) return;

            BigInteger held = _game.Medals;
            BigInteger pending = _game.PendingMedals;
            double dmgMult = _game.MetaDamageMult;
            double goldMult = _game.MetaGoldMult;

            summaryText.text = "MEDALS: " + NumberFormat.Format(held)
                + "   (x" + dmgMult.ToString("0.0", CultureInfo.InvariantCulture) + " DMG  |  x"
                + goldMult.ToString("0.0", CultureInfo.InvariantCulture) + " Gold)"
                + "\nEach held Medal gives +15% permanent DMG & Gold!";

            if (pending.Sign > 0)
            {
                prestigeButton.interactable = true;
                prestigeLabel.text = "PRESTIGE RESET  (+" + NumberFormat.Format(pending) + " MEDALS)";
            }
            else
            {
                prestigeButton.interactable = false;
                prestigeLabel.text = "EARN MORE GOLD / BOSSES TO PRESTIGE";
            }

            int count = Mathf.Min(GameBalance.MetaUpgradeCount, metaButtons.Length);
            for (int i = 0; i < count; i++)
            {
                MetaUpgradeDef def = GameBalance.MetaUpgrades[i];
                int lv = _game.GetMetaLevel(def.Id);
                bool max = lv >= def.MaxLevel;
                BigInteger cost = GameBalance.MetaUpgradeCost(def.Id, lv);

                metaTitles[i].text = def.Name + "  Lv." + lv + "/" + def.MaxLevel;
                metaDescs[i].text = def.Desc(lv);
                if (max)
                {
                    metaCostLabels[i].text = "MAX";
                    metaButtons[i].interactable = false;
                }
                else
                {
                    metaCostLabels[i].text = NumberFormat.Format(cost) + " M";
                    metaButtons[i].interactable = held >= cost;
                }
            }
        }
    }
}
