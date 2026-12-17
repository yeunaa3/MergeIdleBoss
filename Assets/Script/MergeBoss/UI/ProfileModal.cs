using Core.PubSub;
using Core.UI;
using MergeBoss.Core;
using MergeBoss.Data;
using UnityEngine;
using UnityEngine.UI;
using ZBase.Foundation.PubSub;

namespace MergeBoss.UI
{
    /// <summary>
    /// Popup Thong Tin Tai Khoan & Save/Load (Resources/UI/ProfileModal) — phong cach phang Nau Ca Cao + Ruy-bang Xanh:
    /// - Bam Avatar de doi 4 bieu tuong tai khoan
    /// - Sua truc tiep Ten Nguoi Choi (InputField)
    /// - Bam SAVE / LOAD luu & phuc hoi tien do Cloud/Backup + hien thi thoi gian luu gan nhat
    /// - Xem hang (Bronze..Legend), so Tuong so huu, Kim Cuong, Gem Tim, Vang, tien do Map/Wave, Boss da ha, ID & Phien ban!
    /// </summary>
    public sealed class ProfileModal : BaseModal
    {
        public const string ResourceKey = "UI/ProfileModal";

        [SerializeField] private ArtConfig art;
        [SerializeField] private Button avatarButton;
        [SerializeField] private Image avatarImage;
        [SerializeField] private InputField nameInput;
        [SerializeField] private Text rankValueText;
        [SerializeField] private Text heroesValueText;
        [SerializeField] private Button saveButton;
        [SerializeField] private Button loadButton;
        [SerializeField] private Text lastSaveText;
        [SerializeField] private Text diamondsText;
        [SerializeField] private Text purpleGemsText;
        [SerializeField] private Text goldText;
        [SerializeField] private Text mapsText;
        [SerializeField] private Text progressText;
        [SerializeField] private Text bossesText;
        [SerializeField] private Text idVersionText;
        [SerializeField] private Button closeButton;

        private MergeGame _game;

        public static void Show(MergeGame game)
        {
            WorldMessenger.Publisher.Scope<UIScope>().Publish(
                new ShowModalMessage(ResourceKey, game),
                logger: WorldMessenger.QuietLogger);
        }

        public override void OnInitialize(object data)
        {
            _game = data as MergeGame;
            if (_game == null)
            {
                Debug.LogError("[ProfileModal] Thieu MergeGame");
                return;
            }

            if (avatarButton != null) avatarButton.SetClickListener(OnAvatarClicked);
            if (saveButton != null) saveButton.SetClickListener(OnSaveClicked);
            if (loadButton != null) loadButton.SetClickListener(OnLoadClicked);
            if (closeButton != null) closeButton.SetClickListener(OnCloseClicked);
            if (nameInput != null)
            {
                nameInput.onEndEdit.RemoveAllListeners();
                nameInput.onEndEdit.AddListener(OnNameEdited);
            }
            Refresh();
        }

        private void OnAvatarClicked()
        {
            if (_game == null) return;
            _game.CyclePlayerAvatar();
            Refresh();
        }

        private void OnNameEdited(string val)
        {
            if (_game == null) return;
            _game.SetPlayerName(val);
            Refresh();
        }

        private void OnSaveClicked()
        {
            if (_game == null) return;
            if (nameInput != null && !string.IsNullOrWhiteSpace(nameInput.text))
                _game.SetPlayerName(nameInput.text);
            string ts = _game.SaveToCloudBackup();
            ToastActivity.Show("ĐÃ LƯU! (" + ts + ")");
            Refresh();
        }

        private void OnLoadClicked()
        {
            if (_game == null) return;
            if (_game.LoadFromCloudBackup())
            {
                ToastActivity.Show("ĐÃ TẢI BẢN LƯU!");
                Refresh();
            }
            else
            {
                ToastActivity.Show("Chưa có bản lưu - hãy bấm LƯU trước!");
            }
        }

        private void OnCloseClicked()
        {
            if (_game != null && nameInput != null && !string.IsNullOrWhiteSpace(nameInput.text))
                _game.SetPlayerName(nameInput.text);
            WorldMessenger.Publisher.Scope<UIScope>().Publish(
                new HideModalMessage(playAnimation: false),
                logger: WorldMessenger.QuietLogger);
        }

        private void Refresh()
        {
            if (_game == null) return;
            if (avatarImage != null && art != null)
                avatarImage.sprite = art.PlayerAvatar(_game.PlayerAvatarIndex);
            if (nameInput != null)
                nameInput.text = _game.PlayerName;
            if (rankValueText != null)
                rankValueText.text = _game.PlayerRankTitle;
            if (heroesValueText != null)
                heroesValueText.text = _game.OwnedHeroesCount + "/" + GameBalance.HeroCount;
            if (lastSaveText != null)
            {
                string ts = _game.LastSaveTime;
                lastSaveText.text = string.IsNullOrEmpty(ts) ? "LẦN LƯU CUỐI: Chưa có" : "LẦN LƯU CUỐI: " + ts;
            }
            if (loadButton != null)
                loadButton.interactable = SaveService.HasCloudBackup();

            if (diamondsText != null) diamondsText.text = _game.Gems.ToString();
            if (purpleGemsText != null) purpleGemsText.text = _game.Shards.ToString();
            if (goldText != null) goldText.text = NumberFormat.Format(_game.Data.Gold);
            if (mapsText != null) mapsText.text = _game.Data.HighestMapUnlocked + "/" + GameBalance.TotalMaps;
            if (progressText != null) progressText.text = "MÀN " + _game.CurrentMap + " • Đ." + _game.CurrentWave + "/" + GameBalance.WavesPerMap;
            if (bossesText != null) bossesText.text = _game.Data.HighestBossCleared + "/" + GameBalance.TotalMaps;
            if (idVersionText != null)
                idVersionText.text = "ID: " + _game.PlayerId + "\nv1.0.52  (GHÉP THÁP PHÒNG THỦ)";
        }
    }
}
