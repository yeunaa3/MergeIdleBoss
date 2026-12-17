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
        [SerializeField] private Button vibrationButton;
        [SerializeField] private Text vibrationLabel;
        [SerializeField] private Button testMapButton;
        [SerializeField] private Text testMapLabel;
        [SerializeField] private Button testChapterButton;
        [SerializeField] private Text testChapterLabel;
        [SerializeField] private Button testResourcesButton;
        [SerializeField] private Button replayTutorialButton;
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
            if (testMapButton != null) testMapButton.SetClickListener(OnTestMapClicked);
            if (testChapterButton != null) testChapterButton.SetClickListener(OnTestChapterClicked);
            if (testResourcesButton != null) testResourcesButton.SetClickListener(OnTestResourcesClicked);
            if (replayTutorialButton != null) replayTutorialButton.SetClickListener(OnReplayTutorialClicked);
            resetButton.SetClickListener(OnResetClicked);
            closeButton.SetClickListener(OnCloseClicked);
            Refresh();
        }

        private void OnSoundClicked()
        {
            GameSettings.SoundOn = !GameSettings.SoundOn;
            Refresh();
        }

        private void OnVibrationClicked()
        {
            GameSettings.VibrationOn = !GameSettings.VibrationOn;
            Refresh();
        }

        private void OnTestMapClicked()
        {
            MergeGame g = _game;
            CloseSelf(false);
            if (g != null) g.DebugToggleMap();
        }

        private void OnTestChapterClicked()
        {
            MergeGame g = _game;
            CloseSelf(false);
            if (g != null)
            {
                g.DebugNextStage();
                MapDef md = g.CurrentMapDef;
                ToastActivity.Show("MAP " + md.MapId + "/5: " + md.Name);
            }
        }

        private void OnTestResourcesClicked()
        {
            if (_game == null) return;
            _game.DebugGrantTestResources();
            ToastActivity.Show("+999 DIA, +999 P.GEM & +999K GOLD!");
        }

        private void OnReplayTutorialClicked()
        {
            MergeGame g = _game;
            CloseSelf(false);
            if (g != null)
            {
                g.ReplayTutorial();
                ToastActivity.Show("Tutorial restarted!");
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
            soundLabel.text = "SOUND: " + (GameSettings.SoundOn ? "ON" : "OFF");
            vibrationLabel.text = "VIBRATION: " + (GameSettings.VibrationOn ? "ON" : "OFF");
            if (testMapLabel != null)
            {
                MapDef cur = _game != null ? _game.CurrentMapDef : GameBalance.GetMapDef(1);
                int nextId = (cur.MapId % GameBalance.TotalMaps) + 1;
                testMapLabel.text = "TEST: MAP " + nextId + "/5 (" + GameBalance.GetMapDef(nextId).Name + ")";
            }
            if (testChapterLabel != null)
            {
                MapDef cur = _game != null ? _game.CurrentMapDef : GameBalance.GetMapDef(1);
                int nextId = (cur.MapId % GameBalance.TotalMaps) + 1;
                testChapterLabel.text = "SWITCH MAP -> " + GameBalance.GetMapDef(nextId).Name;
            }
            resetLabel.text = _confirmReset ? "TAP AGAIN TO ERASE ALL" : "RESET PROGRESS";
        }
    }
}
