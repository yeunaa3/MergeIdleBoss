using System;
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

        [SerializeField] private ArtConfig art;
        [SerializeField] private ResultFx resultFx;     // hieu ung mo ruong thang / thua
        [SerializeField] private Text titleText;
        [SerializeField] private Text bodyText;
        [SerializeField] private RewardRow rewardRow;   // hang tai nguyen co icon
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
                if (contTxt != null) contTxt.text = "Ở LẠI";

                MapDef curDef = GameBalance.GetMapDef(_data.ClearedMapId);
                MapDef nextDef = GameBalance.GetMapDef(_data.NextMapId);
                string rewardLine = string.Empty;   // thuong hien bang hang icon (rewardRow)
                if (rewardRow != null) rewardRow.Set(BigInteger.Zero, _data.DiamondsReward, _data.PurpleGemsReward);

                if (_data.ClearedMapId >= GameBalance.TotalMaps)
                {
                    titleText.text = "XONG CẢ " + GameBalance.TotalMaps + " MÀN!";
                    bodyText.text = "Bạn đã chinh phục " + curDef.Name + "!" + rewardLine
                        + "\nBắt đầu vòng " + _data.NextChapter + " (quái mạnh hơn) hay ở lại cày?";
                    retryLabel.text = "MÀN TIẾP";
                }
                else
                {
                    titleText.text = curDef.Name + " HOÀN THÀNH!";
                    bodyText.text = "Đã hạ " + GameBalance.WavesPerMap + " đợt quái!" + rewardLine
                        + "\nSang " + nextDef.Name + " (Màn " + _data.NextMapId + "/" + GameBalance.TotalMaps + ") hay ở lại?";
                    retryLabel.text = "MÀN TIẾP";
                }
            }
            else if (_data.Win)
            {
                if (contTxt != null) contTxt.text = "OK";
                titleText.text = "CHIẾN THẮNG!";
                titleText.color = new Color(0.2f, 0.65f, 0.3f, 1f);
                string nextLine = _data.Stage < _data.MaxBossStage ? "\nĐã mở Trùm tiếp theo!" : "\nĐã hạ hết Trùm!";
                bodyText.text = "Trùm " + _data.Stage + "/" + _data.MaxBossStage + " đã bại" + nextLine;
                if (rewardRow != null) rewardRow.Set(_data.Reward, 0, 0);
                retryButton.gameObject.SetActive(false);
            }
            else
            {
                if (contTxt != null) contTxt.text = "OK";
                titleText.text = "THẤT BẠI";
                titleText.color = new Color(0.85f, 0.25f, 0.3f, 1f);
                if (rewardRow != null) rewardRow.Set(BigInteger.Zero, 0, 0);
                bodyText.text = "Trùm " + _data.Stage + "/" + _data.MaxBossStage + " đã trốn mất.\nHãy nâng cấp và né đòn đập!";
                retryButton.gameObject.SetActive(true);
                retryLabel.text = "THỬ LẠI";
            }
            continueButton.SetClickListener(OnContinueClicked);
            retryButton.SetClickListener(OnSecondaryClicked);

            if (resultFx != null)
            {
                int tier = !_data.Win ? 0 : (_data.UnlockedNextPhase ? 3 : 2);
                resultFx.Play(_data.Win, tier, art, _data.Win ? new Color(1f, 0.85f, 0.35f, 1f) : new Color(0.6f, 0.6f, 0.7f, 1f));
            }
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
