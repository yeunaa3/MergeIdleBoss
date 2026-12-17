using System;
using Core.PubSub;
using Core.UI;
using MergeBoss.Core;
using UnityEngine;
using UnityEngine.UI;
using ZBase.Foundation.PubSub;
using BigInteger = System.Numerics.BigInteger;

namespace MergeBoss.UI
{
    public sealed class BossResultData
    {
        public bool Win;
        public int Stage;
        public int MaxBossStage = GameBalance.Map1MaxBoss;
        public BigInteger Reward;
        public bool UnlockedNextPhase;
        public int ClearedMapId = 1;
        public int NextMapId = 2;
        public int NextChapter = 1;
        public int DiamondsReward;
        public int PurpleGemsReward;
        public Action OnRetry;         // dung khi thua: danh lai ngay
        public Action OnAdvancePhase;  // dung khi thang tron 10 Wave: sang Map tiep theo
    }

    /// <summary>Popup ket qua danh Boss (Resources/UI/BossResultModal). Phai bam nut, khong dong khi bam nen / Esc.</summary>
    public sealed class BossResultModal : BaseModal
    {
        public const string ResourceKey = "UI/BossResultModal";

        [SerializeField] private Text titleText;
        [SerializeField] private Text bodyText;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button retryButton;
        [SerializeField] private Text retryLabel;

        private BossResultData _data;

        public static void Show(BossResultData data)
        {
            WorldMessenger.Publisher.Scope<UIScope>().Publish(
                new ShowModalMessage(ResourceKey, data, closeOnBackdropClick: false),
                logger: WorldMessenger.QuietLogger);
        }

        public override void OnInitialize(object data)
        {
            _data = data as BossResultData;
            if (_data == null)
            {
                Debug.LogError("[BossResultModal] Thieu BossResultData");
                return;
            }

            Text contTxt = continueButton != null ? continueButton.GetComponentInChildren<Text>() : null;
            if (_data.Win && _data.UnlockedNextPhase)
            {
                titleText.color = new Color(0.95f, 0.65f, 0.14f, 1f);
                retryButton.gameObject.SetActive(true);
                if (contTxt != null) contTxt.text = "STAY";

                MapDef curDef = GameBalance.GetMapDef(_data.ClearedMapId);
                MapDef nextDef = GameBalance.GetMapDef(_data.NextMapId);
                string rewardLine = (_data.DiamondsReward > 0 || _data.PurpleGemsReward > 0)
                    ? "\n+" + _data.DiamondsReward + " Diamonds   +" + _data.PurpleGemsReward + " Purple Gems"
                    : string.Empty;

                if (_data.ClearedMapId >= GameBalance.TotalMaps)
                {
                    titleText.text = "ALL 5 MAPS CLEARED!";
                    bodyText.text = "You conquered " + curDef.Name + "!" + rewardLine
                        + "\nStart Cycle " + _data.NextChapter + " (stronger waves & Medals) or STAY to farm?";
                    retryLabel.text = "NEXT MAP";
                }
                else
                {
                    titleText.text = curDef.Name + " CLEARED!";
                    bodyText.text = "All " + GameBalance.WavesPerMap + " waves defeated!" + rewardLine
                        + "\nAdvance to " + nextDef.Name + " (Map " + _data.NextMapId + "/5) or STAY?";
                    retryLabel.text = "NEXT MAP";
                }
            }
            else if (_data.Win)
            {
                if (contTxt != null) contTxt.text = "OK";
                titleText.text = "VICTORY!";
                titleText.color = new Color(0.2f, 0.65f, 0.3f, 1f);
                string nextLine = _data.Stage < _data.MaxBossStage ? "\nNext boss unlocked!" : "\nAll bosses defeated!";
                bodyText.text = "Boss " + _data.Stage + "/" + _data.MaxBossStage + " defeated\n+"
                    + NumberFormat.Format(_data.Reward) + " gold" + nextLine;
                retryButton.gameObject.SetActive(false);
            }
            else
            {
                if (contTxt != null) contTxt.text = "OK";
                titleText.text = "TIME'S UP";
                titleText.color = new Color(0.85f, 0.25f, 0.3f, 1f);
                bodyText.text = "Boss " + _data.Stage + "/" + _data.MaxBossStage + " escaped.\nUpgrade and dodge its smash!";
                retryButton.gameObject.SetActive(true);
                retryLabel.text = "RETRY";
            }
            continueButton.SetClickListener(OnContinueClicked);
            retryButton.SetClickListener(OnSecondaryClicked);
        }

        private void OnContinueClicked()
        {
            CloseSelf();
        }

        private void OnSecondaryClicked()
        {
            CloseSelf();
            if (_data == null) return;
            if (_data.Win && _data.UnlockedNextPhase)
            {
                if (_data.OnAdvancePhase != null) _data.OnAdvancePhase();
            }
            else
            {
                if (_data.OnRetry != null) _data.OnRetry();
            }
        }
    }
}
