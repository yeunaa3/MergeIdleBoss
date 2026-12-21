using Core.PubSub;
using Core.UI;
using MergeBoss.Core;
using UnityEngine;
using UnityEngine.UI;
using ZBase.Foundation.PubSub;

namespace MergeBoss.UI
{
    /// <summary>Popup cai dat (Resources/UI/SettingsModal): am thanh, rung, xoa tien do (bam 2 lan de xac nhan).</summary>
    public sealed class SettingsModal : BaseModal
    {
        public const string ResourceKey = "UI/SettingsModal";

        [SerializeField] private Button soundButton;
        [SerializeField] private Text soundLabel;
        [SerializeField] private Button musicButton;
        [SerializeField] private Text musicLabel;
        [SerializeField] private Button vibrationButton;
        [SerializeField] private Text vibrationLabel;
        [SerializeField] private Button testChapterButton;
        [SerializeField] private Text testChapterLabel;
        [SerializeField] private Button testResourcesButton;
        [SerializeField] private Button replayTutorialButton;
        [SerializeField] private Button unlockAllButton;
        [SerializeField] private Button relockButton;
        [SerializeField] private Button nextStepButton;
        [SerializeField] private Button resetButton;
        [SerializeField] private Text resetLabel;
        [SerializeField] private Button closeButton;

        private MergeGame _game;
        private bool _confirmReset;

        public static void Show(MergeGame game)
        {
            WorldMessenger.Publisher.Scope<UIScope>().Publish(
                new ShowModalMessage(ResourceKey, game),
                logger: WorldMessenger.QuietLogger);
        }

        public override void OnInitialize(object data)
        {
            _game = data as MergeGame;
            _confirmReset = false;

            soundButton.SetClickListener(OnSoundClicked);
            vibrationButton.SetClickListener(OnVibrationClicked);
            if (musicButton != null) musicButton.SetClickListener(OnMusicClicked);
            if (testChapterButton != null) testChapterButton.SetClickListener(OnTestChapterClicked);
            if (testResourcesButton != null) testResourcesButton.SetClickListener(OnTestResourcesClicked);
            if (replayTutorialButton != null) replayTutorialButton.SetClickListener(OnReplayTutorialClicked);
            if (unlockAllButton != null) unlockAllButton.SetClickListener(OnUnlockAllClicked);
            if (relockButton != null) relockButton.SetClickListener(OnRelockClicked);
            if (nextStepButton != null) nextStepButton.SetClickListener(OnNextStepClicked);
            resetButton.SetClickListener(OnResetClicked);
            closeButton.SetClickListener(OnCloseClicked);
            Refresh();
        }

        private void OnSoundClicked()
        {
            GameSettings.SoundOn = !GameSettings.SoundOn;
            Refresh();
        }

        private void OnMusicClicked()
        {
            GameSettings.MusicOn = !GameSettings.MusicOn;
            SoundManager.ApplySettings();
            Refresh();
        }

        private void OnVibrationClicked()
        {
            GameSettings.VibrationOn = !GameSettings.VibrationOn;
            Refresh();
        }

        private void OnTestChapterClicked()
        {
            MergeGame g = _game;
            CloseSelf(false);
            if (g != null)
            {
                g.DebugNextStage();
                MapDef md = g.CurrentMapDef;
                ToastActivity.Show("MÀN " + md.MapId + "/" + GameBalance.TotalMaps + ": " + md.Name);
            }
        }

        private void OnTestResourcesClicked()
        {
            if (_game == null) return;
            _game.DebugGrantTestResources();
            ToastActivity.Show("+999 Kim Cương, +999 Gem Tím & +999K Vàng!");
        }

        private void OnReplayTutorialClicked()
        {
            MergeGame g = _game;
            CloseSelf(false);
            if (g != null)
            {
                g.ReplayTutorial();
                ToastActivity.Show("Đã bắt đầu lại hướng dẫn!");
            }
        }

        private void OnUnlockAllClicked()
        {
            MergeGame g = _game;
            CloseSelf(false);
            if (g != null)
            {
                g.DebugUnlockAll();
                ToastActivity.Show("TEST: đã mở khóa hết tính năng!");
            }
        }

        private void OnNextStepClicked()
        {
            if (_game == null) return;
            _game.DebugNextTutorialStep();
            ToastActivity.Show("TEST: hướng dẫn bước " + _game.TutorialStep);
        }

        private void OnRelockClicked()
        {
            MergeGame g = _game;
            CloseSelf(false);
            if (g != null)
            {
                g.DebugRelockAll();
                ToastActivity.Show("TEST: khóa lại, chơi lại luồng mở khóa dần!");
            }
        }

        private void OnResetClicked()
        {
            if (!_confirmReset)
            {
                _confirmReset = true;
                Refresh();
                return;
            }

            MergeGame g = _game;
            CloseSelf(false);
            if (g != null) g.ResetAll();
        }

        private void OnCloseClicked()
        {
            CloseSelf();
        }

        private void Refresh()
        {
            soundLabel.text = "ÂM THANH: " + (GameSettings.SoundOn ? "BẬT" : "TẮT");
            if (musicLabel != null) musicLabel.text = "NHẠC: " + (GameSettings.MusicOn ? "BẬT" : "TẮT");
            vibrationLabel.text = "RUNG: " + (GameSettings.VibrationOn ? "BẬT" : "TẮT");
            if (testChapterLabel != null)
            {
                MapDef cur = _game != null ? _game.CurrentMapDef : GameBalance.GetMapDef(1);
                int nextId = (cur.MapId % GameBalance.TotalMaps) + 1;
                testChapterLabel.text = "SANG MÀN: " + GameBalance.GetMapDef(nextId).Name;
            }
            resetLabel.text = _confirmReset ? "BẤM LẦN NỮ ĐỂ XÓA HẾT" : "XÓA TIẾN TRÌNH";
        }
    }
}
