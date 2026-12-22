using System;
using UnityEngine;

namespace MergeBoss.Core
{
    /// <summary>Ky nang rieng cua quai Ham Nguc (mo phong trong ArenaDuel).</summary>
    public enum MonsterTrait { None = 0, Armor, Vampire, Poison, Slam, Reflect, Enrage }

    public sealed class DungeonMonsterDef
    {
        public string Name;
        public string TraitName;
        public string TraitDesc;
        public string Counter;     // goi y cach khac che
        public MonsterTrait Trait;
        public int Species;        // 0..31 (quai thuong) hoac -1 neu la Trum
        public int BossIndex;      // chi dung khi Species < 0
        public float HpPerAtk;     // ti le mau/cong (cang lon cang trau)
        public float Def;
        public float Interval;
        public float PowerMul;
    }

    /// <summary>
    /// HAM NGUC: danh sach quai Ham Nguc, moi quai co 1 ky nang rieng. Thang 1 quai thi quai do len 1 cap do kho va mo quai ke tiep.
    /// Thang duoc nhan RUONG HAM NGUC (mo o tab RUONG trong Cua Hang). Du lieu luu PlayerPrefs MIB_DUNGEON_*.
    /// </summary>
    public static class DungeonSystem
    {
        public const int DailyAttempts = 5;
        public const int UnlockMap = 6;     // qua Man 5 (vao Vung Bang) moi mo Ham Nguc
        public const int MaxTier = 30;

        const string TierKey = "MIB_DUNGEON_TIER_";
        const string DateKey = "MIB_DUNGEON_DATE";
        const string UsedKey = "MIB_DUNGEON_USED";
        const string ChestKey = "MIB_DUNGEON_CHESTS";
        const string WinsKey = "MIB_DUNGEON_WINS";

        public static readonly DungeonMonsterDef[] Monsters =
        {
            new DungeonMonsterDef { Name = "GIÁP ĐÁ", TraitName = "GIÁP DÀY", TraitDesc = "Giáp rất dày, đòn thường chỉ gây rất ít sát thương.",
                Counter = "Dùng chiêu Tướng và Rune xuyên giáp.", Trait = MonsterTrait.Armor, Species = 3, HpPerAtk = 70f, Def = 40f, Interval = 1.3f, PowerMul = 1.00f },
            new DungeonMonsterDef { Name = "HÚT MÁU", TraitName = "HÚT MÁU", TraitDesc = "Mỗi đòn đánh hồi lại một phần máu cho quái.",
                Counter = "Dồn sát thương nhanh, đừng kéo dài trận.", Trait = MonsterTrait.Vampire, Species = 0, HpPerAtk = 40f, Def = 15f, Interval = 0.9f, PowerMul = 1.10f },
            new DungeonMonsterDef { Name = "ĐỘC TỐ", TraitName = "GÂY ĐỘC", TraitDesc = "Đòn đánh làm Tướng mất máu dần theo thời gian.",
                Counter = "Nhiều máu, hồi máu và hạ quái thật nhanh.", Trait = MonsterTrait.Poison, Species = 18, HpPerAtk = 35f, Def = 20f, Interval = 1.2f, PowerMul = 1.20f },
            new DungeonMonsterDef { Name = "ĐẬP CHOÁNG", TraitName = "ĐẬP CHOÁNG", TraitDesc = "Cứ vài giây lại đập mạnh, làm Tướng choáng.",
                Counter = "Máu trâu để chịu đòn, chiêu hồi nhanh.", Trait = MonsterTrait.Slam, Species = 9, HpPerAtk = 55f, Def = 30f, Interval = 1.5f, PowerMul = 1.30f },
            new DungeonMonsterDef { Name = "PHẢN ĐÒN", TraitName = "PHẢN ĐÒN", TraitDesc = "Phản lại một phần sát thương mà Tướng gây ra.",
                Counter = "Có hồi máu, đừng dồn mọi thứ vào một chiêu.", Trait = MonsterTrait.Reflect, Species = 13, HpPerAtk = 45f, Def = 25f, Interval = 1.1f, PowerMul = 1.40f },
            new DungeonMonsterDef { Name = "CHÚA HẦM", TraitName = "NỔI ĐIÊN", TraitDesc = "Khi còn dưới 40% máu sẽ nổi điên, đánh nhanh và đau hơn.",
                Counter = "Giữ chiêu cuối để kết liễu trước khi hắn điên.", Trait = MonsterTrait.Enrage, Species = -1, BossIndex = 3, HpPerAtk = 50f, Def = 35f, Interval = 1.2f, PowerMul = 1.55f },
        };

        public static int Count { get { return Monsters.Length; } }

        public static bool IsUnlocked(MergeGame g)
        {
            return g != null && g.Data.HighestMapUnlocked >= UnlockMap;
        }

        // ---------------- Cap do kho ----------------
        /// <summary>Cap do kho hien tai cua quai (0 = chua thang lan nao, tran dau tien).</summary>
        public static int Tier(int idx) { return Mathf.Clamp(PlayerPrefs.GetInt(TierKey + idx, 0), 0, MaxTier); }

        public static bool IsOpen(int idx) { return idx <= 0 || Tier(idx - 1) > 0; }

        public static int TotalWins { get { return PlayerPrefs.GetInt(WinsKey, 0); } }

        public static int BestTier
        {
            get
            {
                int b = 0;
                for (int i = 0; i < Monsters.Length; i++) b = Mathf.Max(b, Tier(i));
                return b;
            }
        }

        // ---------------- Luot moi ngay ----------------
        static string Today { get { return DateTime.Now.ToString("yyyyMMdd"); } }

        static void RollDay()
        {
            if (PlayerPrefs.GetString(DateKey, "") == Today) return;
            PlayerPrefs.SetString(DateKey, Today);
            PlayerPrefs.SetInt(UsedKey, 0);
        }

        public static int AttemptsLeft
        {
            get
            {
                RollDay();
                return Mathf.Max(0, DailyAttempts - PlayerPrefs.GetInt(UsedKey, 0));
            }
        }

        public static bool TryConsumeAttempt()
        {
            RollDay();
            if (AttemptsLeft <= 0) return false;
            PlayerPrefs.SetInt(UsedKey, PlayerPrefs.GetInt(UsedKey, 0) + 1);
            PlayerPrefs.Save();
            return true;
        }

        // ---------------- Ruong Ham Nguc ----------------
        public static int Chests { get { return Mathf.Max(0, PlayerPrefs.GetInt(ChestKey, 0)); } }

        public static bool TakeChest()
        {
            int c = Chests;
            if (c <= 0) return false;
            PlayerPrefs.SetInt(ChestKey, c - 1);
            PlayerPrefs.Save();
            return true;
        }

        public static void ResetAll()
        {
            for (int i = 0; i < Monsters.Length; i++) PlayerPrefs.DeleteKey(TierKey + i);
            PlayerPrefs.DeleteKey(DateKey);
            PlayerPrefs.DeleteKey(UsedKey);
            PlayerPrefs.DeleteKey(ChestKey);
            PlayerPrefs.DeleteKey(WinsKey);
        }

        // ---------------- Quai ----------------
        /// <summary>Luc chien muc tieu cua quai (tuyet doi, tang dan theo cap do kho: ~ +22% moi cap).</summary>
        public static float TargetPower(int idx, int tier)
        {
            return 700f * Mathf.Pow(1.22f, tier) * Monsters[idx].PowerMul;
        }

        public static ArenaFighter BuildMonster(int idx, int tier)
        {
            DungeonMonsterDef d = Monsters[idx];
            float power = TargetPower(idx, tier);
            // Power = sqrt(dps * bulk) * 6, dps = atk*1.025/interval, bulk = hp*(1+def/100), hp = HpPerAtk*atk
            float x = Mathf.Sqrt(power * power / 36f * d.Interval / (1.025f * d.HpPerAtk * (1f + d.Def / 100f)));
            bool ranged = d.Species >= 0 && GameBalance.MonsterIsRanged(d.Species);
            var f = new ArenaFighter
            {
                Name = d.Name,
                AvatarIndex = 0,
                Hero = ranged ? 1 : 0,
                Level = tier + 1,
                IsPlayer = false,
                IsMonster = true,
                Species = d.Species,
                BossIndex = d.BossIndex,
                Trait = d.Trait,
                MaxHp = d.HpPerAtk * x,
                Atk = x,
                Def = d.Def,
                Crit = 0.05f,
                CritDmg = 1.5f,
                AtkInterval = d.Interval,
                SkillCooldown = 99f,
                SkillMul = 1f,
                Power = Mathf.RoundToInt(power),
            };
            return f;
        }

        // ---------------- Thuong & ket qua ----------------
        public struct Reward
        {
            public bool Win;
            public int Chests;
            public int Diamonds;
            public int NewTier;
        }

        public static Reward PreviewReward(int idx, bool win)
        {
            int tier = Tier(idx);
            return new Reward
            {
                Win = win,
                Chests = win ? 1 : 0,
                Diamonds = win ? 5 + tier * 2 : 0,
                NewTier = win ? Mathf.Min(MaxTier, tier + 1) : tier,
            };
        }

        public static void ApplyResult(MergeGame g, int idx, Reward r)
        {
            if (r.Win)
            {
                PlayerPrefs.SetInt(TierKey + idx, r.NewTier);
                PlayerPrefs.SetInt(ChestKey, Chests + r.Chests);
                PlayerPrefs.SetInt(WinsKey, TotalWins + 1);
                g.Data.Gems += r.Diamonds;
            }
            PlayerPrefs.Save();
            g.Save();
        }
    }
}
