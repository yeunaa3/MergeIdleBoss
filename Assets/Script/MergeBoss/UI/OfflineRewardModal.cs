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
    public sealed class OfflineRewardData
    {
        public long RawSeconds;
        public long EffectiveSeconds;
        public BigInteger Gold;
        public Action OnClaim;
    }

    /// <summary>Popup thuong treo may (Resources/UI/OfflineRewardModal). Khong dong khi bam nen / Esc: phai bam CLAIM.</summary>
    public sealed class OfflineRewardModal : BaseModal
    {
        public const string ResourceKey = "UI/OfflineRewardModal";

        [SerializeField] private Text bodyText;
        [SerializeField] private RewardRow rewardRow;   // icon vang + so
        [SerializeField] private Button claimButton;

        private OfflineRewardData _data;

        public static void Show(OfflineRewardData data)
        {
            WorldMessenger.Publisher.Scope<UIScope>().Publish(
                new ShowModalMessage(ResourceKey, data, closeOnBackdropClick: false),
                logger: WorldMessenger.QuietLogger);
        }

        public override void OnInitialize(object data)
        {
            _data = data as OfflineRewardData;
            if (_data == null)
            {
                Debug.LogError("[OfflineRewardModal] Thieu OfflineRewardData");
                return;
            }

            string body = "Bạn đã vắng mặt " + NumberFormat.FormatDuration(_data.RawSeconds);
            if (_data.RawSeconds > _data.EffectiveSeconds)
                body += "\nChỉ tính " + NumberFormat.FormatDuration(_data.EffectiveSeconds) + " (giới hạn treo máy)";
            bodyText.text = body;
            if (rewardRow != null) rewardRow.Set(_data.Gold, 0, 0);
            claimButton.SetClickListener(OnClaimClicked);
        }

        private void OnClaimClicked()
        {
            if (_data != null && _data.OnClaim != null) _data.OnClaim();
            CloseSelf();
        }
    }
}
