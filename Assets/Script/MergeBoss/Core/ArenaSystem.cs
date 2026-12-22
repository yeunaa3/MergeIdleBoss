using System;
using System.Collections.Generic;
using UnityEngine;

namespace MergeBoss.Core
{
    /// <summary>Mot chien binh trong Dau Truong: Tuong cua minh hoac Tuong cua nguoi choi khac (offline, sinh theo ngay).</summary>
    public sealed class ArenaFighter
    {
        public string Name;
        public int AvatarIndex;        // avatar tai khoan (0..3)
        public int Hero;               // 0..3
        public int Level;              // 1..9
        public int[] GearRarity = new int[GameBalance.GearSlotCount];
        public int[] GearLevel = new int[GameBalance.GearSlotCount];
        public int[] SkillLv = new int[GameBalance.HeroSkillsPerHero];
        public int RunePower;          // so diem Rune quy doi (chi de hien thi)
        public bool IsPlayer;
        public bool IsMonster;          // quai Ham Nguc (khong phai Tuong)
        public int Species = -1;        // loai quai (0..31), -1 = Trum
        public int BossIndex;
        public MonsterTrait Trait;

        // Chi so chien dau da tinh san
        public float MaxHp, Atk, Def, Crit, CritDmg, AtkInterval, SkillCooldown, SkillMul;
        public int Power;

        public HeroId HeroId { get { return (HeroId)Hero; } }
        public string HeroName { get { return GameBalance.GetHero(HeroId).Name; } }
        public bool HasActiveSkill { get { return SkillLv[0] > 0; } }

        static double GearScale(int rarity)
        {
            switch (rarity)
            {
                case 1: return 1.0;
                case 2: return 2.2;
                case 3: return 4.5;
                case 4: return 9.0;
                default: return 0.0;
            }
        }

        static double GearPower(int rarity, int lv)
        {
            return GearScale(rarity) * (1.0 + 0.10 * Math.Max(0, lv));
        }

        /// <summary>Tinh lai chi so tu cap, trang bi, ky nang. bonusHp/bonusAtk/bonusDef: cong them tu Rune.</summary>
        public void Compute(float bonusHp, float bonusAtk, float bonusDef, float bonusCrit, float bonusCdr)
        {
            HeroBaseStats b = GameBalance.GetHeroBaseStats(HeroId, Level);
            double wp = GearPower(GearRarity[(int)GearSlot.Weapon], GearLevel[(int)GearSlot.Weapon]);
            double ap = GearPower(GearRarity[(int)GearSlot.Armor], GearLevel[(int)GearSlot.Armor]);
            double bp = GearPower(GearRarity[(int)GearSlot.Banner], GearLevel[(int)GearSlot.Banner]);
            double rp = GearPower(GearRarity[(int)GearSlot.Ring], GearLevel[(int)GearSlot.Ring]);

            // Ky nang noi tai: moi cap +4% cong, +3% mau
            int passives = SkillLv[1] + SkillLv[2];
            double atkMul = (1.0 + Math.Min(0.8, 0.03 * wp)) * (1.0 + 0.04 * passives);
            double hpMul = (1.0 + Math.Min(1.0, 0.04 * ap + 0.02 * bp)) * (1.0 + 0.03 * passives);

            MaxHp = (float)((b.Hp + bonusHp) * hpMul);
            Atk = (float)((b.Atk + bonusAtk) * atkMul);
            Def = b.Def + bonusDef + (float)(ap * 2.0);
            Crit = Mathf.Clamp01((b.Crit + bonusCrit) * 0.01f + (float)Math.Min(0.25, 0.01 * rp));
            CritDmg = b.CritDmg * 0.01f + (float)Math.Min(0.6, 0.02 * rp);
            AtkInterval = GameBalance.HeroAttackInterval(HeroId);
            float cdr = Mathf.Clamp((b.Cdr + bonusCdr) * 0.01f, 0f, 0.4f);
            SkillCooldown = 7.5f * (1f - cdr);
            SkillMul = 2.4f + 0.6f * Mathf.Max(0, SkillLv[0] - 1);

            double dps = Atk * (1.0 + Crit * (CritDmg - 1.0)) / Math.Max(0.3, AtkInterval);
            double bulk = MaxHp * (1.0 + Def / 100.0);
            Power = (int)Math.Round(Math.Sqrt(dps * bulk) * 6.0);
        }
    }

    /// <summary>Phan thuong 1 tran Dau Truong.</summary>
    public struct ArenaReward
    {
        public bool Win;
        public int Points;     // co the am (thua)
        public int Diamonds;
        public int Shards;
    }

    /// <summary>Du lieu Dau Truong (luu PlayerPrefs rieng): diem xep hang, luot khieu chien moi ngay, doi thu da thang.</summary>
    public static class ArenaSystem
    {
        public const int DailyAttempts = 5;
        public const int OpponentCount = 6;
        public const int UnlockMap = 2;   // qua Man 1 (da mo Man 2) moi mo Dau Truong

        const string PtsKey = "MIB_ARENA_POINTS";
        const string DateKey = "MIB_ARENA_DATE";
        const string UsedKey = "MIB_ARENA_USED";
        const string DoneKey = "MIB_ARENA_DONE";
        const string BestKey = "MIB_ARENA_WINS";

        public static readonly string[] RankNames = { "ĐỒNG", "BẠC", "VÀNG", "BẠCH KIM", "KIM CƯƠNG", "HUYỀN THOẠI" };
        public static readonly int[] RankThresholds = { 0, 100, 250, 500, 900, 1500 };

        static readonly string[] Names =
        {
            "Kiếm Thánh Lười", "Pháp Sư Mất Mũ", "Cung Thủ Hụt", "Sát Thủ Ngủ Gật", "Hiệp Sĩ Ăn Mì", "Đại Ca Slime",
            "Chị Hai Bão Táp", "Thánh Nạp Thẻ", "Tướng Quân Cà Phê", "Dũng Sĩ Lạc Đường", "Nữ Hoàng Bánh Tráng", "Lão Làng Eldoria",
            "Bé Rồng Xanh", "Thần Hô Biến", "Ma Vương Part-time", "Cậu Chủ Gacha", "Anh Hùng Mạng 2", "Bà Chúa Pixel",
        };

        public static bool IsUnlocked(MergeGame g)
        {
            return g != null && g.Data.HighestMapUnlocked >= UnlockMap;
        }

        // ---------------- Diem & luot ----------------
        public static int Points { get { return PlayerPrefs.GetInt(PtsKey, 0); } }
        public static int Wins { get { return PlayerPrefs.GetInt(BestKey, 0); } }

        static string Today { get { return DateTime.Now.ToString("yyyyMMdd"); } }

        static void RollDay()
        {
            if (PlayerPrefs.GetString(DateKey, "") == Today) return;
            PlayerPrefs.SetString(DateKey, Today);
            PlayerPrefs.SetInt(UsedKey, 0);
            PlayerPrefs.SetInt(DoneKey, 0);
        }

        public static int AttemptsLeft
        {
            get
            {
                RollDay();
                return Mathf.Max(0, DailyAttempts - PlayerPrefs.GetInt(UsedKey, 0));
            }
        }

        public static bool IsDefeated(int idx)
        {
            RollDay();
            return (PlayerPrefs.GetInt(DoneKey, 0) & (1 << idx)) != 0;
        }

        public static int RankIndex(int points)
        {
            int r = 0;
            for (int i = 0; i < RankThresholds.Length; i++) if (points >= RankThresholds[i]) r = i;
            return r;
        }

        public static string RankName(int points) { return RankNames[RankIndex(points)]; }

        /// <summary>Diem con thieu de len hang ke (0 = hang cao nhat).</summary>
        public static int PointsToNextRank(int points)
        {
            int r = RankIndex(points);
            return r >= RankThresholds.Length - 1 ? 0 : RankThresholds[r + 1] - points;
        }

        public static void ResetAll()
        {
            PlayerPrefs.DeleteKey(PtsKey);
            PlayerPrefs.DeleteKey(DateKey);
            PlayerPrefs.DeleteKey(UsedKey);
            PlayerPrefs.DeleteKey(DoneKey);
            PlayerPrefs.DeleteKey(BestKey);
        }

        // ---------------- Tuong cua minh ----------------
        public static ArenaFighter BuildPlayer(MergeGame g)
        {
            PlayerData d = g.Data;
            HeroId hid = g.SelectedHero;
            var f = new ArenaFighter
            {
                Name = g.PlayerName,
                AvatarIndex = g.PlayerAvatarIndex,
                Hero = (int)hid,
                Level = Mathf.Max(1, g.HeroLevelOf(hid)),
                IsPlayer = true,
            };
            for (int i = 0; i < GameBalance.GearSlotCount; i++)
            {
                f.GearRarity[i] = d.GearRarity[i];
                f.GearLevel[i] = d.GearLevel[i];
            }
            for (int s = 0; s < GameBalance.HeroSkillsPerHero; s++) f.SkillLv[s] = g.GetHeroSkillLevel(hid, s);
            HeroComputedStats st = g.ComputeHeroStats(hid);
            f.Compute(st.BonusHp, st.BonusAtk, st.BonusDef, st.BonusCrit, st.BonusCdr);
            return f;
        }

        // ---------------- Doi thu (offline, sinh theo ngay) ----------------
        public static List<ArenaFighter> BuildOpponents(MergeGame g)
        {
            RollDay();
            ArenaFighter me = BuildPlayer(g);
            int seed = Today.GetHashCode() ^ (g.PlayerId ?? "").GetHashCode();
            var rng = new System.Random(seed);
            var list = new List<ArenaFighter>();
            // Do manh tang dan: doi dau yeu hon chut, doi cuoi manh hon minh
            float[] strength = { 0.55f, 0.72f, 0.88f, 1.0f, 1.14f, 1.32f };
            var usedNames = new HashSet<int>();
            for (int i = 0; i < OpponentCount; i++)
            {
                int ni;
                do { ni = rng.Next(Names.Length); } while (!usedNames.Add(ni));
                float jitter = 0.94f + (float)rng.NextDouble() * 0.12f;
                list.Add(MakeOpponent(rng, Names[ni], me, strength[i] * jitter));
            }
            return list;
        }

        // ---------------- Bang xep hang (offline, sinh theo ngay) ----------------
        public const int LeaderboardSize = 40;

        static readonly string[] NamePrefix = { "Tiểu", "Đại", "Lão", "Bé", "Cậu", "Chị", "Anh", "Thánh", "Ma Vương", "Chúa" };
        static readonly string[] NameSuffix = { "Hô Biến", "Bánh Bao", "Mất Ví", "Kiếm Gỗ", "Rồng Con", "Hết Pin", "Ngủ Nướng", "Chạy Deadline", "Trà Đá", "Bão Táp", "Cú Đêm", "Lạc Trôi" };

        /// <summary>1 dong bang xep hang.</summary>
        public sealed class RankEntry
        {
            public int Rank;       // 1..
            public string Name;
            public int Avatar;     // 0..3
            public int Points;
            public bool IsPlayer;
        }

        static string LeaderName(System.Random rng, HashSet<string> used)
        {
            for (int tries = 0; tries < 30; tries++)
            {
                string n = rng.Next(3) == 0
                    ? Names[rng.Next(Names.Length)]
                    : NamePrefix[rng.Next(NamePrefix.Length)] + " " + NameSuffix[rng.Next(NameSuffix.Length)];
                if (used.Add(n)) return n;
            }
            string fallback = "Chiến Binh " + (used.Count + 1);
            used.Add(fallback);
            return fallback;
        }

        /// <summary>Bang xep hang LeaderboardSize nguoi, diem giam dan, nguoi choi nam o giua/duoi theo diem hien tai.</summary>
        public static List<RankEntry> BuildLeaderboard(MergeGame g)
        {
            RollDay();
            int p = Points;
            var rng = new System.Random(Today.GetHashCode() ^ 0x5F3759DF ^ (g.PlayerId ?? "").GetHashCode());
            int playerPos = 16 + rng.Next(12);   // vi tri 0-based => hang 17..28
            var used = new HashSet<string> { g.PlayerName ?? "" };
            var list = new RankEntry[LeaderboardSize];
            float scale = 1f + p / 200f;

            int cur = p;
            for (int i = playerPos - 1; i >= 0; i--)
            {
                cur += 2 + Mathf.RoundToInt(rng.Next(4, 38) * scale);
                list[i] = new RankEntry { Name = LeaderName(rng, used), Avatar = rng.Next(4), Points = cur };
            }
            list[playerPos] = new RankEntry { Name = g.PlayerName, Avatar = g.PlayerAvatarIndex, Points = p, IsPlayer = true };
            cur = p;
            for (int i = playerPos + 1; i < LeaderboardSize; i++)
            {
                cur = Mathf.Max(0, cur - Mathf.RoundToInt(rng.Next(3, 30) * scale));
                list[i] = new RankEntry { Name = LeaderName(rng, used), Avatar = rng.Next(4), Points = cur };
            }
            for (int i = 0; i < LeaderboardSize; i++) list[i].Rank = i + 1;
            return new List<RankEntry>(list);
        }

        static ArenaFighter MakeOpponent(System.Random rng, string name, ArenaFighter me, float strength)
        {
            var f = new ArenaFighter
            {
                Name = name,
                AvatarIndex = rng.Next(4),
                Hero = rng.Next(GameBalance.HeroCount),
                IsPlayer = false,
            };
            // Cap & trang bi gan nhu cua minh roi nhan voi do manh
            f.Level = Mathf.Clamp(Mathf.RoundToInt(me.Level * (0.6f + 0.6f * strength) + rng.Next(-1, 2)), 1, GameBalance.HeroMaxLevel);
            int skillPts = Mathf.Min(f.Level, 9);
            f.SkillLv[0] = f.Level >= 2 ? Mathf.Clamp(1 + skillPts / 4, 1, 3) : 0;
            f.SkillLv[1] = Mathf.Clamp(skillPts / 4, 0, 3);
            f.SkillLv[2] = Mathf.Clamp((skillPts - 1) / 4, 0, 3);

            int baseRar = Mathf.Clamp(Mathf.RoundToInt(Average(me.GearRarity) * strength + (float)(rng.NextDouble() - 0.5)), 0, 4);
            for (int s = 0; s < GameBalance.GearSlotCount; s++)
            {
                int r = Mathf.Clamp(baseRar + rng.Next(-1, 2), 0, 4);
                f.GearRarity[s] = r;
                f.GearLevel[s] = r > 0 ? Mathf.Clamp(Mathf.RoundToInt(Average(me.GearLevel) * strength) + rng.Next(-1, 2), 0, GameBalance.GearMaxLevel) : 0;
            }
            HeroBaseStats b = GameBalance.GetHeroBaseStats(f.HeroId, f.Level);
            float rune = Mathf.Clamp(0.04f * f.Level * strength, 0f, 0.5f);
            f.RunePower = Mathf.RoundToInt(rune * 100f);
            f.Compute(b.Hp * rune, b.Atk * rune * 0.6f, b.Def * rune * 0.5f, rune * 10f, rune * 6f);

            // Can chinh de luc chien cua doi thu bam sat muc `strength` so voi minh
            float target = me.Power * strength;
            if (f.Power > 0 && target > 0f)
            {
                float k = Mathf.Clamp(target / f.Power, 0.6f, 1.6f);
                float kk = Mathf.Sqrt(k);
                f.MaxHp *= kk;
                f.Atk *= kk;
                f.Power = Mathf.RoundToInt(f.Power * k);
            }
            return f;
        }

        static float Average(int[] a)
        {
            float s = 0f;
            for (int i = 0; i < a.Length; i++) s += a[i];
            return a.Length > 0 ? s / a.Length : 0f;
        }

        // ---------------- Phan thuong ----------------
        public static ArenaReward PreviewReward(ArenaFighter me, ArenaFighter foe, bool win)
        {
            float ratio = me.Power > 0 ? (float)foe.Power / me.Power : 1f;
            int bonus = Mathf.Clamp(Mathf.RoundToInt((ratio - 1f) * 30f), -8, 14);
            var r = new ArenaReward { Win = win };
            if (win)
            {
                r.Points = 20 + bonus;
                r.Diamonds = 6 + Mathf.RoundToInt(Mathf.Clamp(ratio, 0.5f, 1.6f) * 6f);
                r.Shards = ratio >= 1.1f ? 2 : (ratio >= 0.85f ? 1 : 0);
            }
            else
            {
                r.Points = -(10 + Mathf.Max(0, -bonus / 2));
                r.Diamonds = 1;
                r.Shards = 0;
            }
            return r;
        }

        /// <summary>Tru 1 luot khi bat dau tran. Tra ve false neu het luot / da thang doi thu nay.</summary>
        public static bool TryConsumeAttempt(int idx)
        {
            RollDay();
            if (AttemptsLeft <= 0 || IsDefeated(idx)) return false;
            PlayerPrefs.SetInt(UsedKey, PlayerPrefs.GetInt(UsedKey, 0) + 1);
            PlayerPrefs.Save();
            return true;
        }

        /// <summary>Ghi ket qua, cong thuong (Kim Cuong / Gem Tim) vao tai khoan.</summary>
        public static void ApplyResult(MergeGame g, int idx, ArenaReward r)
        {
            int pts = Mathf.Max(0, Points + r.Points);
            PlayerPrefs.SetInt(PtsKey, pts);
            if (r.Win)
            {
                PlayerPrefs.SetInt(DoneKey, PlayerPrefs.GetInt(DoneKey, 0) | (1 << idx));
                PlayerPrefs.SetInt(BestKey, Wins + 1);
            }
            PlayerPrefs.Save();
            g.Data.Gems += r.Diamonds;
            g.Data.Shards += r.Shards;
            g.Save();
        }
    }

    public enum DuelEventKind { Attack, Hit, Skill, Dead, Special }

    public struct DuelEvent
    {
        public DuelEventKind Kind;
        public int Side;      // Attack/Skill: nguoi ra don. Hit/Dead: nguoi bi trung.
        public float Amount;
        public bool Crit;
        public bool FromSkill;
    }

    /// <summary>Mo phong tran dau 1v1 tu dong (C# thuan): ai trang bi tot hon thi thang, co dung ky nang chu dong.</summary>
    public sealed class ArenaDuel
    {
        public const float DamageScale = 2.6f;
        const float TimeLimit = 90f;

        public readonly ArenaFighter[] F = new ArenaFighter[2];
        public readonly float[] X = { 0.11f, 0.89f };      // vi tri 0..1 theo chieu ngang san dau (san rong de 2 Tuong chay vao nhau)
        public readonly float[] Hp = new float[2];
        public readonly List<DuelEvent> Events = new List<DuelEvent>();
        public bool Finished;
        public int Winner = -1;
        public float Time;

        readonly float[] _atkTimer = new float[2];
        readonly float[] _skillTimer = new float[2];
        readonly float[] _stun = new float[2];
        readonly float[] _slow = new float[2];
        readonly float[] _rage = new float[2];
        readonly float[] _swing = new float[2];   // thoi gian con lai cua dong tac vung don
        readonly bool[] _leap = new bool[2];      // dang lao toi ke dich de ra chieu (Can chien)
        readonly float[] _poison = new float[2];
        readonly float[] _poisonTick = new float[2];
        readonly float[] _slamTimer = { 4.5f, 4.5f };
        readonly bool[] _enraged = new bool[2];
        readonly System.Random _rng;

        public ArenaDuel(ArenaFighter a, ArenaFighter b, int seed)
        {
            F[0] = a; F[1] = b;
            Hp[0] = a.MaxHp; Hp[1] = b.MaxHp;
            _rng = new System.Random(seed);
            for (int i = 0; i < 2; i++)
            {
                _atkTimer[i] = 0.3f + 0.2f * i;
                _skillTimer[i] = Mathf.Max(3f, F[i].SkillCooldown * (0.55f + 0.1f * i));
            }
        }

        public float HpRatio(int side) { return Mathf.Clamp01(Hp[side] / Mathf.Max(1f, F[side].MaxHp)); }
        public bool IsStunned(int side) { return _stun[side] > 0f; }
        public bool IsEnraged(int side) { return _rage[side] > 0f; }
        public bool IsSwinging(int side) { return _swing[side] > 0f; }
        public bool IsLeaping(int side) { return _leap[side]; }

        /// <summary>0..1: do day cua thanh hoi chieu (1 = san sang tung chieu).</summary>
        public float SkillRatio(int side)
        {
            if (!F[side].HasActiveSkill) return 0f;
            return Mathf.Clamp01(1f - _skillTimer[side] / Mathf.Max(1f, F[side].SkillCooldown));
        }

        float Range(int side)
        {
            // chuyen tam danh ngoai chien truong sang san dau hep hon
            float r = GameBalance.HeroAttackRange(F[side].HeroId);
            return Mathf.Clamp(r * 1.6f, 0.10f, 0.34f);
        }

        public void Tick(float dt)
        {
            Events.Clear();
            if (Finished) return;
            Time += dt;

            for (int s = 0; s < 2; s++)
            {
                if (_stun[s] > 0f) _stun[s] -= dt;
                if (_slow[s] > 0f) _slow[s] -= dt;
                if (_rage[s] > 0f) _rage[s] -= dt;
                if (_swing[s] > 0f) _swing[s] -= dt;
                if (_slamTimer[s] > 0f) _slamTimer[s] -= dt;
            }

            for (int s = 0; s < 2 && !Finished; s++)
            {
                int o = 1 - s;
                if (Hp[s] <= 0f) continue;
                if (_poison[s] > 0f)
                {
                    _poison[s] -= dt;
                    _poisonTick[s] += dt;
                    if (_poisonTick[s] >= 0.5f)
                    {
                        _poisonTick[s] -= 0.5f;
                        Dot(s, F[s].MaxHp * 0.012f);
                        if (Finished) break;
                    }
                }
                if (F[s].Trait == MonsterTrait.Enrage && !_enraged[s] && HpRatio(s) < 0.4f)
                {
                    _enraged[s] = true;
                    _rage[s] = 9999f;
                    Events.Add(new DuelEvent { Kind = DuelEventKind.Special, Side = s });
                }
                if (_stun[s] > 0f) continue;

                if (_skillTimer[s] > 0f) _skillTimer[s] -= dt;   // hoi chieu chay lien tuc, ke ca luc dang chay toi

                float dir = o == 1 ? 1f : -1f;
                float dist = Mathf.Abs(X[o] - X[s]);
                float range = Range(s);
                float speed = GameBalance.HeroMoveSpeed(F[s].HeroId) * 1.5f * (_rage[s] > 0f ? 1.4f : 1f);
                bool melee = F[s].Hero == 0 || F[s].Hero == 3;

                if (_leap[s])
                {
                    // Lao toi ke dich de gian chieu
                    if (dist > range * 0.9f)
                    {
                        X[s] += dir * Mathf.Min(1.4f * dt, dist - range * 0.88f);
                        continue;
                    }
                    _leap[s] = false;
                    DoSkillHit(s, o);
                    continue;
                }

                bool skillReady = F[s].HasActiveSkill && _skillTimer[s] <= 0f;
                if (skillReady && dist <= (melee ? 0.36f : 0.52f))
                {
                    _skillTimer[s] = F[s].SkillCooldown;
                    Events.Add(new DuelEvent { Kind = DuelEventKind.Skill, Side = s });
                    _swing[s] = 0.5f;
                    if (melee && dist > range * 0.92f) { _leap[s] = true; continue; }
                    DoSkillHit(s, o);
                    continue;
                }

                if (dist > range * 0.92f)
                {
                    X[s] += dir * Mathf.Min(speed * dt, dist - range * 0.9f);
                    continue;
                }

                _atkTimer[s] -= dt;
                if (_atkTimer[s] <= 0f)
                {
                    float interval = F[s].AtkInterval;
                    if (_rage[s] > 0f) interval /= 1.5f;
                    if (_slow[s] > 0f) interval *= 1.35f;
                    _atkTimer[s] = interval;
                    _swing[s] = 0.22f;
                    if (F[s].Trait == MonsterTrait.Slam && _slamTimer[s] <= 0f)
                    {
                        _slamTimer[s] = 6f;
                        Events.Add(new DuelEvent { Kind = DuelEventKind.Special, Side = s });
                        _stun[o] = Mathf.Max(_stun[o], 1.0f);
                        Strike(s, o, 1.9f, true);
                        continue;
                    }
                    Events.Add(new DuelEvent { Kind = DuelEventKind.Attack, Side = s });
                    Strike(s, o, 1f, false);
                }
            }

            if (!Finished && Time >= TimeLimit)
            {
                // het gio: ai con nhieu mau (ti le) hon thang
                Finish(HpRatio(0) >= HpRatio(1) ? 0 : 1);
            }
        }

        void DoSkillHit(int s, int o)
        {
            switch (F[s].Hero)
            {
                case 0: // Aldric: dap giao + choang
                    Strike(s, o, F[s].SkillMul, true);
                    _stun[o] = 1.2f + 0.3f * F[s].SkillLv[0];
                    break;
                case 1: // Sylva: ten bang, lam cham
                    Strike(s, o, F[s].SkillMul * 0.9f, true);
                    _slow[o] = 3.5f + 0.7f * F[s].SkillLv[0];
                    break;
                case 2: // Aelin: tru sang, sat thuong lon + lam cham nhe
                    Strike(s, o, F[s].SkillMul * 1.05f, true);
                    _slow[o] = 2.0f;
                    break;
                default: // Vexia: cuong no
                    _rage[s] = 4.0f + 0.8f * F[s].SkillLv[0];
                    Strike(s, o, F[s].SkillMul * 0.7f, true);
                    break;
            }
        }

        void Strike(int s, int o, float mul, bool fromSkill)
        {
            ArenaFighter a = F[s], d = F[o];
            float crit = a.Crit + (_rage[s] > 0f ? 0.35f : 0f);
            bool isCrit = fromSkill ? false : _rng.NextDouble() < crit;
            float dmg = a.Atk * mul * DamageScale * (100f / (100f + Mathf.Max(0f, d.Def)));
            if (_rage[s] > 0f) dmg *= 1.6f;
            if (isCrit) dmg *= Mathf.Max(1.2f, a.CritDmg);
            dmg *= 0.95f + (float)_rng.NextDouble() * 0.1f;
            if (d.Trait == MonsterTrait.Armor) dmg *= fromSkill ? 0.85f : 0.55f;
            Hp[o] = Mathf.Max(0f, Hp[o] - dmg);
            Events.Add(new DuelEvent { Kind = DuelEventKind.Hit, Side = o, Amount = dmg, Crit = isCrit || fromSkill, FromSkill = fromSkill });
            if (Hp[o] <= 0f)
            {
                Events.Add(new DuelEvent { Kind = DuelEventKind.Dead, Side = o });
                Finish(s);
            }
            else
            {
                if (a.Trait == MonsterTrait.Vampire) Hp[s] = Mathf.Min(a.MaxHp, Hp[s] + dmg * 0.3f);
                if (a.Trait == MonsterTrait.Poison) _poison[o] = 4f;
                if (d.Trait == MonsterTrait.Reflect) Dot(s, dmg * 0.18f);
            }
        }

        /// <summary>Sat thuong theo thoi gian / phan don len ben `side`.</summary>
        void Dot(int side, float amount)
        {
            if (Hp[side] <= 0f || Finished) return;
            Hp[side] = Mathf.Max(0f, Hp[side] - amount);
            Events.Add(new DuelEvent { Kind = DuelEventKind.Hit, Side = side, Amount = amount });
            if (Hp[side] <= 0f)
            {
                Events.Add(new DuelEvent { Kind = DuelEventKind.Dead, Side = side });
                Finish(1 - side);
            }
        }

        void Finish(int winner)
        {
            Finished = true;
            Winner = winner;
        }
    }
}
