using Core.UI;
using MergeBoss.Core;
using MergeBoss.Data;
using UnityEngine;
using UnityEngine.UI;

namespace MergeBoss.UI
{
    /// <summary>
    /// Hop hoi thoai Sir Aldric toi xung quanh & an bat ky dau de tiep tuc (dung cho lan dau mo HERO / SHOP).
    /// </summary>
    public sealed class AldricGuideOverlay : MonoBehaviour
    {
        [SerializeField] private ArtConfig art;
        [SerializeField] private Image avatarImage;
        [SerializeField] private Text speakerText;
        [SerializeField] private Text stepText;
        [SerializeField] private Text bodyText;
        [SerializeField] private Text tapHintText;
        [SerializeField] private Button tapAnywhereButton;

        private DialogueLine[] _lines;
        private int _index;
        private float _animT;
        private bool _wired;

        public void Show(DialogueLine[] lines)
        {
            if (lines == null || lines.Length == 0)
            {
                gameObject.SetActive(false);
                return;
            }
            if (!_wired)
            {
                _wired = true;
                if (tapAnywhereButton != null) tapAnywhereButton.SetClickListener(OnTapAnywhere);
            }
            _lines = lines;
            _index = 0;
            _animT = 0f;
            gameObject.SetActive(true);
            RefreshView();
        }

        private void Update()
        {
            if (!gameObject.activeSelf || tapHintText == null) return;
            _animT += Time.unscaledDeltaTime;
            float a = 0.55f + 0.45f * Mathf.Abs(Mathf.Sin(_animT * 3.2f));
            tapHintText.color = new Color(1f, 0.92f, 0.48f, a);
        }

        private void RefreshView()
        {
            if (_lines == null || _index < 0 || _index >= _lines.Length)
            {
                gameObject.SetActive(false);
                return;
            }
            DialogueLine line = _lines[_index];
            if (avatarImage != null && art != null)
                avatarImage.sprite = art.HeroAvatar((int)HeroId.Aldric);
            if (speakerText != null) speakerText.text = StoryScript.CommanderTitle;
            if (stepText != null) stepText.text = (_index + 1) + "/" + _lines.Length;
            if (bodyText != null) bodyText.text = line.Text;
            if (tapHintText != null) tapHintText.text = "CHẠM BẤT KỲ ĐÂU ĐỂ TIẾP TỤC";
        }

        private void OnTapAnywhere()
        {
            if (_lines == null)
            {
                gameObject.SetActive(false);
                return;
            }
            _index++;
            if (_index >= _lines.Length)
                gameObject.SetActive(false);
            else
                RefreshView();
        }
    }
}
