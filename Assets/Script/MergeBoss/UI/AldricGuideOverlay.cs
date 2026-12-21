using Core.UI;
using MergeBoss.Core;
using MergeBoss.Data;
using UnityEngine;
using UnityEngine.UI;

namespace MergeBoss.UI
{
    /// <summary>
    /// Huong dan TUNG BUOC (1 -> N) cua Sir Aldric cho lan dau mo TUONG / CUA HANG: moi buoc khoet sang DUNG 1 muc tieu
    /// (targets[i]) + ngon tay chi + hop chu ngan nam sat muc tieu. Cham bat ky dau de sang buoc ke.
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

        [Header("Khoet sang + chi tay (theo targets)")]
        [SerializeField] private RectTransform[] targets;
        [SerializeField] private RectTransform dimTop;
        [SerializeField] private RectTransform dimBottom;
        [SerializeField] private RectTransform dimLeft;
        [SerializeField] private RectTransform dimRight;
        [SerializeField] private RectTransform highlight;
        [SerializeField] private Image highlightImage;
        [SerializeField] private RectTransform hand;
        [SerializeField] private RectTransform boxRect;

        private static int _activeCount;
        /// <summary>True khi bat ky huong dan tung buoc (Tuong / Cua hang) dang hien.</summary>
        public static bool AnyActive { get { return _activeCount > 0; } }
        private void OnEnable() { _activeCount++; }
        private void OnDisable() { _activeCount = Mathf.Max(0, _activeCount - 1); }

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
            if (!gameObject.activeSelf) return;
            _animT += Time.unscaledDeltaTime;
            if (tapHintText != null)
            {
                float a = 0.55f + 0.45f * Mathf.Abs(Mathf.Sin(_animT * 3.2f));
                tapHintText.color = new Color(1f, 0.92f, 0.48f, a);
            }
            if (highlightImage != null && highlight != null && highlight.gameObject.activeSelf)
                highlightImage.color = new Color(1f, 0.88f, 0.22f, 0.65f + 0.35f * Mathf.Sin(_animT * 7f));
            if (hand != null && hand.gameObject.activeSelf)
            {
                float tap = Mathf.Abs(Mathf.Sin(_animT * 5.2f));
                float s = 1.05f - 0.14f * tap;
                hand.localScale = new Vector3(s, s, 1f);
            }
        }

        private static void Anchors(RectTransform rt, float x0, float y0, float x1, float y1)
        {
            if (rt == null) return;
            rt.anchorMin = new Vector2(x0, y0);
            rt.anchorMax = new Vector2(x1, y1);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        /// <summary>Hinh chu nhat cua target theo toa do 0..1 cua lop phu nay.</summary>
        private bool TargetNorm(RectTransform t, out Vector4 r)
        {
            r = Vector4.zero;
            var space = (RectTransform)transform;
            if (t == null || !t.gameObject.activeInHierarchy) return false;
            var c = new Vector3[4];
            t.GetWorldCorners(c);
            Rect sr = space.rect;
            if (sr.width < 1f || sr.height < 1f) return false;
            Vector3 a = space.InverseTransformPoint(c[0]);
            Vector3 b = space.InverseTransformPoint(c[2]);
            r = new Vector4((a.x - sr.xMin) / sr.width, (a.y - sr.yMin) / sr.height, (b.x - sr.xMin) / sr.width, (b.y - sr.yMin) / sr.height);
            return true;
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
            if (tapHintText != null) tapHintText.text = _index + 1 >= _lines.Length ? "CHẠM ĐỂ XONG" : "CHẠM ĐỂ TIẾP TỤC";
            ApplySpotlight();
        }

        private void ApplySpotlight()
        {
            RectTransform tgt = targets != null && _index < targets.Length ? targets[_index] : null;
            Vector4 r;
            bool has = TargetNorm(tgt, out r);
            if (!has)
            {
                Anchors(dimTop, 0f, 0f, 1f, 1f);
                Anchors(dimBottom, 0f, 0f, 0f, 0f);
                Anchors(dimLeft, 0f, 0f, 0f, 0f);
                Anchors(dimRight, 0f, 0f, 0f, 0f);
                if (highlight != null) highlight.gameObject.SetActive(false);
                if (hand != null) hand.gameObject.SetActive(false);
                Anchors(boxRect, 0.06f, 0.10f, 0.94f, 0.28f);
                return;
            }
            float px = 0.006f, py = 0.004f;
            float x0 = Mathf.Clamp01(r.x - px), y0 = Mathf.Clamp01(r.y - py), x1 = Mathf.Clamp01(r.z + px), y1 = Mathf.Clamp01(r.w + py);
            Anchors(dimTop, 0f, y1, 1f, 1f);
            Anchors(dimBottom, 0f, 0f, 1f, y0);
            Anchors(dimLeft, 0f, y0, x0, y1);
            Anchors(dimRight, x1, y0, 1f, y1);
            if (highlight != null)
            {
                highlight.gameObject.SetActive(true);
                Anchors(highlight, x0, y0, x1, y1);
            }
            if (hand != null)
            {
                hand.gameObject.SetActive(false);   // cham BAT KY DAU de sang buoc: chi khoet sang, khong chi tay
                Vector2 c = new Vector2((x0 + x1) * 0.5f, (y0 + y1) * 0.5f);
                hand.anchorMin = c;
                hand.anchorMax = c;
                hand.anchoredPosition = new Vector2(48f, -52f);   // dau ngon tay (goc tren-trai cua anh) nam ngay tren tam muc tieu
            }
            // Hop chu nam SAT muc tieu: duoi neu muc tieu o nua tren man hinh, tren neu o nua duoi
            const float bh = 0.16f;
            float cy = (y0 + y1) * 0.5f;
            float by0 = cy >= 0.5f ? y0 - 0.075f - bh : y1 + 0.014f;
            by0 = Mathf.Clamp(by0, 0.015f, 0.985f - bh);
            Anchors(boxRect, 0.06f, by0, 0.94f, by0 + bh);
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
