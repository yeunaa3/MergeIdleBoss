using UnityEngine;

namespace Core.UI
{
    /// <summary>Co RectTransform vao Screen.safeArea (tai tho / Dynamic Island).</summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        Rect _lastSafe;
        int _lastW;
        int _lastH;

        void OnEnable()
        {
            Apply();
        }

        void Update()
        {
            Apply();
        }

        void Apply()
        {
            Rect sa = Screen.safeArea;
            if (sa == _lastSafe && Screen.width == _lastW && Screen.height == _lastH) return;
            _lastSafe = sa;
            _lastW = Screen.width;
            _lastH = Screen.height;
            if (_lastW <= 0 || _lastH <= 0) return;

            var rt = (RectTransform)transform;
            rt.anchorMin = new Vector2(sa.xMin / _lastW, sa.yMin / _lastH);
            rt.anchorMax = new Vector2(sa.xMax / _lastW, sa.yMax / _lastH);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
