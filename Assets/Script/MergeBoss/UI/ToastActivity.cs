using Core.PubSub;
using Core.UI;
using UnityEngine;
using UnityEngine.UI;
using ZBase.Foundation.PubSub;

namespace MergeBoss.UI
{
    /// <summary>
    /// Thong bao ngan tu bien mat (Resources/UI/ToastActivity, ngan Activities - tren cung). Data = chuoi can hien.
    /// ActivityContainer bo qua yeu cau mo neu toast dang hien, nen khong bi spam chong len nhau.
    /// </summary>
    public sealed class ToastActivity : BaseActivity
    {
        public const string ResourceKey = "UI/ToastActivity";
        private const float Lifetime = 1.4f;

        [SerializeField] private Text label;
        [SerializeField] private RectTransform toastBox;
        [SerializeField] private CanvasGroup toastGroup;

        private float _life;
        private bool _closing;

        public static void Show(string message)
        {
            WorldMessenger.Publisher.Scope<UIScope>().Publish(
                new ShowActivityMessage(ResourceKey, message, playAnimation: false),
                logger: WorldMessenger.QuietLogger);
        }

        public override void OnInitialize(object data)
        {
            label.text = data as string ?? string.Empty;
            label.color = new Color(1f, 0.94f, 0.72f, 1f);
            if (toastBox != null) toastBox.anchoredPosition = Vector2.zero;
            else label.rectTransform.anchoredPosition = Vector2.zero;
            if (toastGroup != null) toastGroup.alpha = 1f;
            _life = Lifetime;
            _closing = false;
        }

        private void Update()
        {
            if (!IsShowing || _closing) return;

            _life -= Time.unscaledDeltaTime;
            if (_life <= 0f)
            {
                _closing = true;
                WorldMessenger.Publisher.Scope<UIScope>().Publish(
                    new HideActivityMessage(ResourceKey, playAnimation: false),
                    logger: WorldMessenger.QuietLogger);
                return;
            }

            float a = Mathf.Clamp01(_life / 0.5f);
            if (toastGroup != null) toastGroup.alpha = a;
            else
            {
                Color c = label.color;
                c.a = a;
                label.color = c;
            }
            RectTransform mover = toastBox != null ? toastBox : label.rectTransform;
            mover.anchoredPosition += new Vector2(0f, 55f * Time.unscaledDeltaTime);
        }
    }
}
