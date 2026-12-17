using UnityEngine;

namespace MergeBoss.Core
{
    /// <summary>
    /// Cai dat nguoi choi (luu PlayerPrefs, tach khoi PlayerData de Reset tien do khong xoa cai dat).
    /// Hien moi luu co bat/tat; chua co am thanh/rung de noi vao (xem docs/GAME_DESIGN_TBD.md).
    /// </summary>
    public static class GameSettings
    {
        const string SoundKey = "MIB_SETTING_SOUND";
        const string VibrationKey = "MIB_SETTING_VIBRATION";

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
