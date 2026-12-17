using System;
using Core.UI;
using MergeBoss.Core;
using UnityEngine;
using UnityEngine.UI;
using BigInteger = System.Numerics.BigInteger;

namespace MergeBoss.UI
{
    /// <summary>1 the nang cap (prefab) trong cot nang cap cua HudScreen (ho tro Buy x1 / x10 / MAX + goi y moc thuong).</summary>
    public sealed class UpgradeRowView : MonoBehaviour
    {
        [SerializeField] Text titleText;
        [SerializeField] Text effectText;
        [SerializeField] Text costText;
        [SerializeField] Button buyButton;

        UpgradeId _id;
        Action<UpgradeId> _onBuy;

        public void Init(UpgradeId id, Action<UpgradeId> onBuy)
        {
            _id = id;
            _onBuy = onBuy;
            buyButton.SetClickListener(OnClicked);
        }

        void OnClicked()
        {
            if (_onBuy != null) _onBuy(_id);
        }

        static readonly Color NormalTitleColor = new Color(0.16f, 0.13f, 0.22f, 1f);
        static readonly Color SpecialTitleColor = new Color(0.76f, 0.32f, 0.06f, 1f);

        public void Refresh(MergeGame game)
        {
            int lv = game.GetLevel(_id);
            bool max = lv >= GameBalance.UpgradeMaxLevel(_id);
            titleText.text = GameBalance.UpgradeName(_id, game.Chapter) + "  Lv." + lv;
            titleText.color = _id == UpgradeId.ChapterSpecial ? SpecialTitleColor : NormalTitleColor;
            effectText.text = GameBalance.UpgradeEffectShort(_id, lv, game.Chapter);
            if (max)
            {
                costText.text = "TỐI ĐA";
                buyButton.interactable = false;
                return;
            }

            int buyCount;
            BigInteger totalCost;
            game.GetUpgradeBuyPlan(_id, out buyCount, out totalCost);
            string prefix = buyCount > 1 ? "+" + buyCount + "  " : string.Empty;
            costText.text = prefix + NumberFormat.Format(totalCost);
            buyButton.interactable = buyCount > 0 && game.Data.Gold >= totalCost;
        }
    }
}
