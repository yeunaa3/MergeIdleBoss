using System;
using MergeBoss.Core;
using UnityEngine;
using UnityEngine.UI;

namespace MergeBoss.UI
{
    /// <summary>Mot dong nhiem vu trong QuestModal (mau nam trong prefab QuestModal, nhan ban luc chay).</summary>
    public sealed class QuestRowView : MonoBehaviour
    {
        public enum RowState { Doing = 0, Claimable = 1, Claimed = 2 }

        [SerializeField] private Image background;
        [SerializeField] private Image badge;
        [SerializeField] private Text numberText;
        [SerializeField] private Text titleText;
        [SerializeField] private Text hintText;
        [SerializeField] private RectTransform barFill;
        [SerializeField] private Text barText;
        [SerializeField] private Image barFillImage;
        [SerializeField] private Button claimButton;
        [SerializeField] private Image claimImage;
        [SerializeField] private Text claimLabel;

        private static readonly Color CardNormal = Color.white;
        private static readonly Color CardDone = new Color(0.82f, 0.88f, 0.78f, 1f);   // nhan len the kem: kem xanh nhat (da nhan)
        private static readonly Color BadgeNormal = new Color(0.20f, 0.22f, 0.26f, 1f);
        private static readonly Color BadgeDone = new Color(0.16f, 0.77f, 0.33f, 1f);
        private static readonly Color BtnGreen = new Color(0.16f, 0.77f, 0.33f, 1f);
        private static readonly Color BtnGrey = new Color(0.45f, 0.47f, 0.50f, 1f);
        private static readonly Color BtnClaimed = new Color(0.30f, 0.34f, 0.32f, 1f);
        private static readonly Color FillDoing = new Color(0.96f, 0.65f, 0.16f, 1f);
        private static readonly Color FillDone = new Color(0.16f, 0.77f, 0.33f, 1f);

        private QuestDef _quest;
        private Action<QuestDef> _onClaim;

        public void Init(Action<QuestDef> onClaim)
        {
            _onClaim = onClaim;
            claimButton.onClick.RemoveAllListeners();
            claimButton.onClick.AddListener(OnClaimClicked);
        }

        private void OnClaimClicked()
        {
            if (_quest != null && _onClaim != null) _onClaim(_quest);
        }

        public void Bind(int number, QuestDef q, int progress, RowState state)
        {
            _quest = q;
            numberText.text = number.ToString();
            titleText.text = q.Title;
            hintText.text = q.Hint;

            bool full = progress >= q.Target;
            float ratio = q.Target > 0 ? Mathf.Clamp01(progress / (float)q.Target) : 1f;
            barFill.gameObject.SetActive(ratio > 0.03f);
            barFill.anchorMax = new Vector2(ratio, 1f);
            barFillImage.color = full ? FillDone : FillDoing;
            barText.text = progress + "/" + q.Target;

            background.color = state == RowState.Claimed ? CardDone : CardNormal;
            badge.color = state == RowState.Doing ? BadgeNormal : BadgeDone;

            switch (state)
            {
                case RowState.Claimable:
                    claimImage.color = BtnGreen;
                    claimLabel.text = "NHẬN\n" + q.RewardText;
                    claimButton.interactable = true;
                    break;
                case RowState.Claimed:
                    claimImage.color = BtnClaimed;
                    claimLabel.text = "ĐÃ NHẬN";
                    claimButton.interactable = false;
                    break;
                default:
                    claimImage.color = BtnGrey;
                    claimLabel.text = "ĐANG LÀM\n" + q.RewardText;
                    claimButton.interactable = false;
                    break;
            }
        }
    }
}
