using UnityEngine.Events;
using UnityEngine.UI;

namespace Core.UI
{
    public static class UIExtensions
    {
        /// <summary>Luon dung ham nay thay cho onClick.AddListener (xoa listener cu truoc).</summary>
        public static void SetClickListener(this Button button, UnityAction action)
        {
            button.onClick.RemoveAllListeners();
            if (action != null) button.onClick.AddListener(action);
        }
    }
}
