using Core.PubSub;
using Core.UI;
using MergeBoss.Core;
using UnityEngine;
using UnityEngine.UI;
using ZBase.Foundation.PubSub;

namespace MergeBoss.UI
{
    /// <summary>
    /// Popup Cot truyen (Resources/UI/StoryModal):
    /// Hien thi hoi thoai cua Chi huy Aldric moi khi buoc vao Chuong/Pha moi (Stage 1..8)
    /// va man ket chien dich mo Endless Mode (Stage 9), kem thuong Gems + Shards.
    /// </summary>
    public sealed class StoryModalData
    {
        public MergeGame Game;
        public int StoryStage;
    }

    public sealed class StoryModal : BaseModal
    {
        public const string ResourceKey = "UI/StoryModal";

        [SerializeField] private Text headerText;
        [SerializeField] private Text speakerText;
        [SerializeField] private Text bodyText;
        [SerializeField] private Text rewardText;
        [SerializeField] private Button continueButton;
        [SerializeField] private Text continueLabel;

        private StoryModalData _data;

        public static void Show(MergeGame game, int storyStage)
        {
            WorldMessenger.Publisher.Scope<UIScope>().Publish(
                new ShowModalMessage(ResourceKey, new StoryModalData { Game = game, StoryStage = storyStage }),
                logger: WorldMessenger.QuietLogger);
        }

        public override void OnInitialize(object data)
        {
            _data = data as StoryModalData;
            continueButton.SetClickListener(OnContinueClicked);

            StoryBeat beat = _data != null ? GameBalance.GetStoryBeat(_data.StoryStage) : null;
            if (beat == null)
            {
                CloseSelf();
                return;
            }

            headerText.text = beat.Header;
            speakerText.text = beat.Speaker;
            bodyText.text = beat.Body;
            rewardText.text = "THƯỞNG CỐT TRUYỆN:   +" + beat.RewardGems + " Kim Cương    +" + beat.RewardShards + " Gem Tím";
            continueLabel.text = beat.StageId == 9 ? "VÀO CHẾ ĐỘ VÔ TẬN!" : "NHẬN & XUẤT TRẬN!";
        }

        private void OnContinueClicked()
        {
            if (_data != null && _data.Game != null)
            {
                _data.Game.ClaimStoryBeat(_data.StoryStage);
            }
            CloseSelf();
        }
    }
}
