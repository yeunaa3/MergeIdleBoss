using UnityEngine;

namespace MergeBoss.Core
{
    /// <summary>
    /// Cai dat nguoi choi (luu PlayerPrefs, tach khoi PlayerData de Reset tien do khong xoa cai dat).
    /// SoundOn = hieu ung am thanh, MusicOn = nhac nen (SoundManager doc 2 co nay). Rung chua noi vao.
    /// </summary>
    public static class GameSettings
    {
        const string SoundKey = "MIB_SETTING_SOUND";
        const string VibrationKey = "MIB_SETTING_VIBRATION";
        const string MusicKey = "MIB_SETTING_MUSIC";

        /// <summary>Nhac nen (rieng voi am thanh hieu ung SoundOn).</summary>
        public static bool MusicOn
        {
            get { return PlayerPrefs.GetInt(MusicKey, 1) == 1; }
            set { PlayerPrefs.SetInt(MusicKey, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static bool SoundOn
        {
            get { return PlayerPrefs.GetInt(SoundKey, 1) == 1; }
            set { PlayerPrefs.SetInt(SoundKey, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static bool VibrationOn
        {
            get { return PlayerPrefs.GetInt(VibrationKey, 1) == 1; }
            set { PlayerPrefs.SetInt(VibrationKey, value ? 1 : 0); PlayerPrefs.Save(); }
        }
    }
}
