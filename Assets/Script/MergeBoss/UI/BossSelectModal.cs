using System;
using System.Globalization;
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
    public sealed class BossSelectData
    {
        public int Chapter = 1;
        public int CurrentMap = 1;
        public int MaxStage;          // Boss cao nhat dang duoc mo (1..MapMaxBoss)
        public int HighestCleared;    // So Boss da ha (0..MapMaxBoss)
        public int MapMaxBoss = GameBalance.Map1MaxBoss;
        public bool CanAdvancePhase;  // Da ha Boss 10 -> cho phep chuyen sang pha tiep (Cong thanh / Chuong moi)
        public Action<int> OnFight;
        public Action OnAdvancePhase;
    }

    /// <summary>Popup chon Boss de danh (Resources/UI/BossSelectModal). Bam nen / Esc / BACK de dong.</summary>
    public sealed class BossSelectModal : BaseModal
    {
        public const string ResourceKey = "UI/BossSelectModal";

        [SerializeField] private ArtConfig art;
        [SerializeField] private Image bossImage;
        [SerializeField] private Text stageText;
        [SerializeField] private Text infoText;
        [SerializeField] private Button prevButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button fightButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button map2Button;
        [SerializeField] private Text map2Label;

        private BossSelectData _data;
        private int _stage;

        public static void Show(BossSelectData data)
        {
            WorldMessenger.Publisher.Scope<UIScope>().Publish(
                new ShowModalMessage(ResourceKey, data),
                logger: WorldMessenger.QuietLogger);
        }

        public override void OnInitialize(object data)
        {
            _data = data as BossSelectData;
            if (_data == null)
            {
                Debug.LogError("[BossSelectModal] Thieu BossSelectData");
                return;
            }

            _stage = Mathf.Clamp(_data.MaxStage, 1, Mathf.Max(1, _data.MapMaxBoss));
            prevButton.SetClickListener(OnPrev);
            nextButton.SetClickListener(OnNext);
            fightButton.SetClickListener(OnFight);
            closeButton.SetClickListener(OnCloseClicked);
            if (map2Button != null)
            {
                map2Button.gameObject.SetActive(_data.CanAdvancePhase);
                map2Button.SetClickListener(OnAdvancePhaseClicked);
                if (map2Label != null)
                {
                    map2Label.text = _data.CurrentMap < GameBalance.TotalMaps
                        ? "NEXT MAP (MAP " + (_data.CurrentMap + 1) + "/5)"
                        : "NEXT CYCLE (MAP 1)";
                }
            }
            Refresh();
        }

        private void OnPrev()
        {
            _stage = Mathf.Max(1, _stage - 1);
            Refresh();
        }

        private void OnNext()
        {
            _stage = Mathf.Min(_data.MaxStage, _stage + 1);
            Refresh();
        }

        private void OnFight()
        {
            int stage = _stage;
            CloseSelf();
            if (_data.OnFight != null) _data.OnFight(stage);
        }

        private void OnAdvancePhaseClicked()
        {
            CloseSelf();
            if (_data != null && _data.OnAdvancePhase != null) _data.OnAdvancePhase();
        }

        private void OnCloseClicked()
        {
            CloseSelf();
        }

        private void Refresh()
        {
            bossImage.sprite = art.Boss(_stage);
            bool cleared = _stage <= _data.HighestCleared;
            bool isFinal = _stage >= _data.MapMaxBoss;
            string tag = isFinal ? (cleared ? " (FINAL - CLEARED)" : " (FINAL BOSS)") : (cleared ? " (cleared)" : string.Empty);
            stageText.text = "BOSS " + _stage + "/" + _data.MapMaxBoss + tag;

            bool firstClear = !cleared;
            BigInteger reward = GameBalance.BossReward(_stage, firstClear, _data.CurrentMap, _data.Chapter);
            BigInteger medals = firstClear ? GameBalance.BossMedalReward(_stage, _data.Chapter) : BigInteger.Zero;
            string rewardLine = firstClear
                ? "\nReward  +" + NumberFormat.Format(reward) + " gold  +" + NumberFormat.Format(medals) + " Medals"
                : "\nReward  +" + NumberFormat.Format(reward) + " gold (repeat)";
            infoText.text = "Optional Bounty Boss (Side Quest)"
                + "\nHP  " + NumberFormat.Format(GameBalance.BossHp(_stage, _data.CurrentMap, _data.Chapter))
                + "   |   Time  " + GameBalance.BossTimeLimit.ToString("0", CultureInfo.InvariantCulture) + "s"
                + rewardLine
                + "\nTowers restore after fight - drag to dodge!";
            prevButton.interactable = _stage > 1;
            nextButton.interactable = _stage < _data.MaxStage;
        }
    }
}
