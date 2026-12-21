using MergeBoss.Core;
using UnityEngine;
using UnityEngine.UI;
using BigInteger = System.Numerics.BigInteger;

namespace MergeBoss.UI
{
    /// <summary>
    /// Hang tai nguyen co ICON (Vang / Kim Cuong / Gem Tim) dung chung cho cac thong bao: moi muc = icon + so, muc nao = 0 thi an.
    /// Prefab do MergeBossBuilder.MakeRewardRow dung san (HorizontalLayoutGroup tu can giua).
    /// </summary>
    public sealed class RewardRow : MonoBehaviour
    {
        [SerializeField] private GameObject goldItem;
        [SerializeField] private Text goldText;
        [SerializeField] private GameObject gemItem;
        [SerializeField] private Text gemText;
        [SerializeField] private GameObject shardItem;
        [SerializeField] private Text shardText;

        /// <summary>Thuong Dau Truong: o dau la DIEM XEP HANG (co dau +/-, luon hien), roi Kim Cuong, Gem Tim.</summary>
        public void SetArena(int points, int gems, int shards)
        {
            if (goldItem != null) goldItem.SetActive(true);
            if (goldText != null) goldText.text = (points >= 0 ? "+" : "") + points;
            if (gemItem != null) gemItem.SetActive(gems > 0);
            if (gemText != null) gemText.text = "+" + gems;
            if (shardItem != null) shardItem.SetActive(shards > 0);
            if (shardText != null) shardText.text = "+" + shards;
            gameObject.SetActive(true);
            var rt = transform as RectTransform;
            if (rt != null) LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
        }

        public void Set(BigInteger gold, int gems, int shards)
        {
            bool g = gold.Sign > 0, d = gems > 0, p = shards > 0;
            if (goldItem != null) goldItem.SetActive(g);
            if (gemItem != null) gemItem.SetActive(d);
            if (shardItem != null) shardItem.SetActive(p);
            if (g && goldText != null) goldText.text = "+" + NumberFormat.Format(gold);
            if (d && gemText != null) gemText.text = "+" + gems;
            if (p && shardText != null) shardText.text = "+" + shards;
            gameObject.SetActive(g || d || p);
            var rt = transform as RectTransform;
            if (rt != null) LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
        }
    }
}
