using UnityEngine;

namespace MergeBoss.Core
{
    /// <summary>
    /// Nho nhung loi huong dan / goi y DA HIEN (luu PlayerPrefs, qua nhieu lan mo game) de moi cai chi nhac DUNG 1 LAN.
    /// Bam XOA TIEN TRINH trong Cai dat se xoa het de choi lai tu dau.
    /// </summary>
    public static class GuideMemory
    {
        const string Prefix = "MIB_GUIDE_";

        public static bool Seen(string key)
        {
            return PlayerPrefs.GetInt(Prefix + key, 0) == 1;
        }

        public static void Mark(string key)
        {
            if (Seen(key)) return;
            PlayerPrefs.SetInt(Prefix + key, 1);
            PlayerPrefs.Save();
        }

        public static void Unmark(string key)
        {
            PlayerPrefs.DeleteKey(Prefix + key);
        }

        /// <summary>Tap cac so nguyen (vd so man) da xem, luu theo tien to.</summary>
        public sealed class SeenSet
        {
            readonly string _prefix;
            public SeenSet(string prefix) { _prefix = prefix; }
            public bool Contains(int id) { return Seen(_prefix + id); }
            public void Add(int id) { Mark(_prefix + id); }
            public void Clear()
            {
                for (int i = 0; i <= 12; i++) Unmark(_prefix + i);
            }
        }
    }
}
