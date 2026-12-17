using System;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Core.UI
{
    public static class UIExtensions
    {
        /// <summary>Phat moi khi bat ky nut nao (gan qua SetClickListener) duoc bam - dung cho tieng "click" chung.</summary>
        public static event Action OnAnyClick;

        /// <summary>Luon dung ham nay thay cho onClick.AddListener (xoa listener cu truoc).</summary>
        public static void SetClickListener(this Button button, UnityAction action)
        {
            button.onClick.RemoveAllListeners();
            if (action != null)
            {
                button.onClick.AddListener(() =>
                {
                    OnAnyClick?.Invoke();
                    action();
                });
            }
        }
    }
}
