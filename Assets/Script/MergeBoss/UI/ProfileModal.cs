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

            if (_picker != null) _picker.SetActive(false);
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

        // ---------------- Bang CHON AVATAR (tao luc chay): luoi anh pixel co san, bam 1 anh la doi ----------------
        private GameObject _picker;
        private readonly System.Collections.Generic.List<Image> _pickerFrames = new System.Collections.Generic.List<Image>();

        private void BuildPicker()
        {
            if (_picker != null || art == null) return;
            Font font = nameInput != null && nameInput.textComponent != null ? nameInput.textComponent.font : null;
            _picker = new GameObject("AvatarPicker", typeof(RectTransform), typeof(Image));
            _picker.transform.SetParent(transform, false);
            var rt = (RectTransform)_picker.transform;
            rt.anchorMin = new Vector2(0.5f, 0.5f); rt.anchorMax = new Vector2(0.5f, 0.5f); rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(900f, 640f);
            var bg = _picker.GetComponent<Image>();
            bg.color = new Color(0.07f, 0.08f, 0.12f, 0.97f);

            var titleGo = new GameObject("Title", typeof(RectTransform), typeof(Text));
            titleGo.transform.SetParent(_picker.transform, false);
            var tt = titleGo.GetComponent<Text>();
            tt.font = font; tt.text = "CHỌN ẢNH ĐẠI DIỆN"; tt.fontSize = 34; tt.fontStyle = FontStyle.Bold;
            tt.alignment = TextAnchor.MiddleCenter; tt.color = new Color(1f, 0.88f, 0.4f, 1f); tt.raycastTarget = false;
            var trt = (RectTransform)titleGo.transform;
            trt.anchorMin = new Vector2(0f, 0.88f); trt.anchorMax = new Vector2(1f, 1f); trt.offsetMin = trt.offsetMax = Vector2.zero;

            var grid = new GameObject("Grid", typeof(RectTransform), typeof(GridLayoutGroup));
            grid.transform.SetParent(_picker.transform, false);
            var grt = (RectTransform)grid.transform;
            grt.anchorMin = new Vector2(0.03f, 0.14f); grt.anchorMax = new Vector2(0.97f, 0.87f); grt.offsetMin = grt.offsetMax = Vector2.zero;
            var gl = grid.GetComponent<GridLayoutGroup>();
            gl.cellSize = new Vector2(100f, 100f); gl.spacing = new Vector2(16f, 16f);
            gl.childAlignment = TextAnchor.UpperCenter;
            gl.constraint = GridLayoutGroup.Constraint.FixedColumnCount; gl.constraintCount = 7;

            _pickerFrames.Clear();
            for (int i = 0; i < GameBalance.PlayerAvatarCount; i++)
            {
                int idx = i;
                var cell = new GameObject("Av" + i, typeof(RectTransform), typeof(Image), typeof(Button));
                cell.transform.SetParent(grid.transform, false);
                var frame = cell.GetComponent<Image>();
                frame.color = new Color(0.20f, 0.22f, 0.30f, 1f);
                var btn = cell.GetComponent<Button>(); btn.targetGraphic = frame;
                btn.SetClickListener(() => OnAvatarPicked(idx));
                var pic = new GameObject("Pic", typeof(RectTransform), typeof(Image));
                pic.transform.SetParent(cell.transform, false);
                var pimg = pic.GetComponent<Image>();
                pimg.sprite = art.PlayerAvatar(i); pimg.preserveAspect = true; pimg.raycastTarget = false;
                var prt = (RectTransform)pic.transform;
                prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one; prt.offsetMin = new Vector2(8f, 8f); prt.offsetMax = new Vector2(-8f, -8f);
                _pickerFrames.Add(frame);
            }

            var closeGo = new GameObject("Close", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(_picker.transform, false);
            var cimg = closeGo.GetComponent<Image>(); cimg.color = new Color(0.86f, 0.30f, 0.26f, 1f);
            closeGo.GetComponent<Button>().targetGraphic = cimg;
            closeGo.GetComponent<Button>().SetClickListener(() => _picker.SetActive(false));
            var crt = (RectTransform)closeGo.transform;
            crt.anchorMin = new Vector2(0.35f, 0.02f); crt.anchorMax = new Vector2(0.65f, 0.11f); crt.offsetMin = crt.offsetMax = Vector2.zero;
            var ctGo = new GameObject("T", typeof(RectTransform), typeof(Text));
            ctGo.transform.SetParent(closeGo.transform, false);
            var ct = ctGo.GetComponent<Text>();
            ct.font = font; ct.text = "ĐÓNG"; ct.fontSize = 26; ct.fontStyle = FontStyle.Bold; ct.alignment = TextAnchor.MiddleCenter; ct.color = Color.white; ct.raycastTarget = false;
            var ctr = (RectTransform)ctGo.transform; ctr.anchorMin = Vector2.zero; ctr.anchorMax = Vector2.one; ctr.offsetMin = ctr.offsetMax = Vector2.zero;
            _picker.SetActive(false);
        }

        private void OnAvatarPicked(int idx)
        {
            if (_game == null) return;
            _game.SetPlayerAvatar(idx);
            if (_picker != null) _picker.SetActive(false);
            Refresh();
        }

        private void RefreshPickerHighlight()
        {
            for (int i = 0; i < _pickerFrames.Count; i++)
                _pickerFrames[i].color = i == _game.PlayerAvatarIndex ? new Color(1f, 0.82f, 0.25f, 1f) : new Color(0.20f, 0.22f, 0.30f, 1f);
        }

        private void OnAvatarClicked()
        {
            if (_game == null) return;
            BuildPicker();
            if (_picker != null) { RefreshPickerHighlight(); _picker.SetActive(true); _picker.transform.SetAsLastSibling(); }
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
            if (!CloudSaveService.Available) return;
            if (CloudSaveService.SignedIn) UploadCloud();
            if (CloudSaveService.IsGoogleLinked || _askedGoogle) return;
            _askedGoogle = true;
            ToastActivity.Show("Liên kết Google để giữ dữ liệu khi đổi máy...");
            CloudSaveService.SignInGoogle((ok, msg) =>
            {
                if (_game == null) return;
                ToastActivity.Show(ok ? "ĐÃ LIÊN KẾT GOOGLE: " + msg : msg);
                if (!ok) return;
                CloudSaveService.SyncOnStart(_game, ToastActivity.Show);
                Refresh();
            });
        }

        private void OnLoadClicked()
        {
            if (_game == null) return;
            if (CloudSaveService.SignedIn)
            {
                CloudSaveService.RestoreNow(_game, (ok, msg) => { ToastActivity.Show(msg); if (ok) Refresh(); });
                return;
            }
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

        private static bool _askedGoogle;   // chi hoi lien ket Google 1 lan moi phien choi

        private void UploadCloud()
        {
            CloudSaveService.UploadNow(_game, true, ok => ToastActivity.Show(ok ? "ĐÃ LƯU LÊN ĐÁM MÂY!" : "Lưu đám mây thất bại, thử lại sau"));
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
                if (CloudSaveService.SignedIn) lastSaveText.text += "\nĐÁM MÂY: " + CloudSaveService.UserLabel + (CloudSaveService.IsGoogleLinked ? "" : " (chưa liên kết Google)");
            }
            if (loadButton != null)
                loadButton.interactable = SaveService.HasCloudBackup() || CloudSaveService.SignedIn;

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
