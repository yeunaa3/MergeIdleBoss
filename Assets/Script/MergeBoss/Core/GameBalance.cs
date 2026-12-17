using System;
using System.Globalization;
using BigInteger = System.Numerics.BigInteger;

namespace MergeBoss.Core
{
    /// <summary>
    /// Id chi so nang cap. Thu tu = chi so trong PlayerData.UpgradeLevels va trong bang GameBalance.Upgrades.
    /// Them chi so moi: (1) them gia tri o cuoi enum, (2) them 1 dong cung thu tu vao GameBalance.Upgrades,
    /// (3) doc GetLevel(id) o noi chi so co tac dung. UI tu sinh them hang (cot cuon duoc).
    /// </summary>
    public enum UpgradeId
    {
        SpawnInterval = 0,       // giam thoi gian spawn thap / doanh trai
        TowerDamage = 1,         // tang sat thuong thap / linh (+8%/lv, moc x1.75 tai 10/25/50/75/100...)
        MaxOfflineDuration = 2,  // tang thoi gian toi da treo may
        AutoMerge = 3,           // tu dong merge + chong ket ban day
        ChapterSpecial = 4,      // nang cap RIENG cua tung Chuong/Map (tu reset & doi chi so khi sang Chuong moi!)
    }

    /// <summary>Che do mua nang cap (ap dung cong thuc tong cap so nhan & logarit).</summary>
    public enum BuyMode
    {
        X1 = 0,
        X10 = 1,
        Max = 2,
    }

    /// <summary>4 vi Tuong (Heroes) co the mo khoa & chon ra tran; moi con co 1 Passive + 1 Active Skill rieng.</summary>
    public enum HeroId
    {
        Aldric = 0,   // Royal Knight (Free): Passive +DMG | Active: Royal Volley (AOE + x1.5 Speed 6s)
        Lyra = 1,     // Frost Archmage (200 Gems): Passive +Crit & Wave/Fort DMG | Active: Blizzard Nova (AOE + Slow 5s)
        Garrick = 2,  // Golden Warlord (350 Gems): Passive +Gold | Active: War Greed (AOE + x2.0 Gold Rush 8s)
        Ignis = 3,    // Dragon Sovereign (500 Gems): Passive +DMG & Boss DMG | Active: Dragon Breath (Mega AOE + Burn 5s)
    }

    public sealed class HeroDef
    {
        public readonly HeroId Id;
        public readonly string Name;
        public readonly string Role;
        public readonly int UnlockGems;
        public readonly string PassiveName;
        public readonly Func<int, string> PassiveDesc;
        public readonly string ActiveName;
        public readonly string ActiveShort;
        public readonly string ActiveDesc;
        public readonly float BaseCooldown;
        public readonly float BuffDuration;
        public readonly double SkillDmgMul;

        public HeroDef(HeroId id, string name, string role, int unlockGems, string passiveName,
            Func<int, string> passiveDesc, string activeName, string activeShort, string activeDesc,
            float baseCooldown, float buffDuration, double skillDmgMul)
        {
            Id = id;
            Name = name;
            Role = role;
            UnlockGems = unlockGems;
            PassiveName = passiveName;
            PassiveDesc = passiveDesc;
            ActiveName = activeName;
            ActiveShort = activeShort;
            ActiveDesc = activeDesc;
            BaseCooldown = baseCooldown;
            BuffDuration = buffDuration;
            SkillDmgMul = skillDmgMul;
        }
    }

    /// <summary>4 o trang bi cua Nhan vat chinh (Chi huy / Commander).</summary>
    public enum GearSlot
    {
        Weapon = 0,  // +Sat thuong toan quan (Army DMG)
        Armor = 1,   // +Sat thuong Skill & giam thoi gian hoi chieu
        Banner = 2,  // +% Vang kiem duoc (Gold Income)
        Ring = 3,    // +% Ti le chi mang & sat thuong thanh tien do pha
    }

    /// <summary>Do hiem trang bi Gacha.</summary>
    public enum GearRarity
    {
        None = 0,
        Common = 1,
        Rare = 2,
        Epic = 3,
        Legendary = 4,
    }

    /// <summary>Mot doan cot truyen hien thi khi mo Chuong / Pha moi (1..8 = 4 Chuong Thu+Cong, 9 = End Campaign -> Endless).</summary>
    public sealed class StoryBeat
    {
        public readonly int StageId;
        public readonly string Header;
        public readonly string Speaker;
        public readonly string Body;
        public readonly int RewardGems;
        public readonly int RewardShards;

        public StoryBeat(int stageId, string header, string speaker, string body, int rewardGems, int rewardShards)
        {
            StageId = stageId;
            Header = header;
            Speaker = speaker;
            Body = body;
            RewardGems = rewardGems;
            RewardShards = rewardShards;
        }
    }

    /// <summary>Ket qua 1 lan mo Ruong Gacha trong Shop.</summary>
    public sealed class GachaRollResult
    {
        public GearSlot Slot;
        public int Rarity;
        public bool EquippedNew;
        public int ShardsGained;
        public int BonusGems;
    }

    /// <summary>6 Co Vat Thap vinh vien trong Shop Tab 2 (khong mat khi doi Map).</summary>
    public enum TowerRelicId
    {
        Archer = 0, // Thap Cung / No (T1, T2, T8): +DMG & +Toc ban
        Earth = 1,  // Thap Da / Golem (T3, T4): +DMG Da
        Fire = 2,   // Phu Thuy / Nguoi Lua (T5, T6): +AOE & Burn DMG
        Frost = 3,  // Tien Bang (T7): +DMG & +Thoi gian lam cham
        Storm = 4,  // Tesla / Phap Tran (T9, T10): +DMG & +Crit
        Crown = 5,  // Toan bo 5 Map: +% Vang roi tu Quai & Boss
    }

    public sealed class TowerRelicDef
    {
        public readonly TowerRelicId Id;
        public readonly string Name;
        public readonly string GroupText;
        public readonly int BaseCost;
        public readonly bool UsePurpleGem;
        public readonly Func<int, string> BonusDesc;

        public TowerRelicDef(TowerRelicId id, string name, string groupText, int baseCost, bool usePurpleGem, Func<int, string> bonusDesc)
        {
            Id = id;
            Name = name;
            GroupText = groupText;
            BaseCost = baseCost;
            UsePurpleGem = usePurpleGem;
            BonusDesc = bonusDesc;
        }
    }

    /// <summary>6 Loai An Thach (Rune) phan mau rieng theo chi so (Xanh la=HP, Do=ATK, Vang=DEF, Lam=SPD, Cam=CRIT, Tim=CDR).</summary>
    public enum RuneType
    {
        Hp = 0,
        Atk = 1,
        Def = 2,
        Spd = 3,
        Crit = 4,
        Cdr = 5,
    }

    public sealed class RuneDef
    {
        public readonly RuneType Type;
        public readonly string Name;
        public readonly string StatLabel;
        public readonly string Unit;
        public readonly float BaseVal;
        public readonly float PerLv;
        public readonly string Set2Desc;

        public RuneDef(RuneType type, string name, string statLabel, string unit, float baseVal, float perLv, string set2Desc)
        {
            Type = type;
            Name = name;
            StatLabel = statLabel;
            Unit = unit;
            BaseVal = baseVal;
            PerLv = perLv;
            Set2Desc = set2Desc;
        }
    }

    [Serializable]
    public sealed class RuneItem
    {
        public int id;
        public int type;  // 0..5 (RuneType)
        public int level; // 0..15
        public int stars; // 3..5
    }

    public sealed class HeroSkillDef
    {
        public readonly string Name;
        public readonly string Tag;
        public readonly int UnlockHeroLv;
        public readonly int MaxLevel;
        public readonly Func<int, string> Desc;

        public HeroSkillDef(string name, string tag, int unlockHeroLv, int maxLevel, Func<int, string> desc)
        {
            Name = name;
            Tag = tag;
            UnlockHeroLv = unlockHeroLv;
            MaxLevel = maxLevel;
            Desc = desc;
        }
    }

    public sealed class HeroSkinDef
    {
        public readonly string Name;
        public readonly string BonusText;
        public readonly int PriceDia;
        public readonly float DmgPct;
        public readonly float GoldPct;
        public readonly float CritPct;
        public readonly float CdrPct;
        public readonly float BossPct;
        public readonly float TintR;
        public readonly float TintG;
        public readonly float TintB;

        public HeroSkinDef(string name, string bonusText, int priceDia,
            float dmgPct, float goldPct, float critPct, float cdrPct, float bossPct,
            float r, float g, float b)
        {
            Name = name;
            BonusText = bonusText;
            PriceDia = priceDia;
            DmgPct = dmgPct;
            GoldPct = goldPct;
            CritPct = critPct;
            CdrPct = cdrPct;
            BossPct = bossPct;
            TintR = r;
            TintG = g;
            TintB = b;
        }
    }

    public struct HeroBaseStats
    {
        public float Hp;
        public float Atk;
        public float Def;
        public float Res;
        public float Spd;
        public float Rng;
        public float Crit;
        public float CritDmg;
        public float Regen;
        public float Cdr;
    }

    public struct HeroComputedStats
    {
        public float BaseHp, BonusHp;
        public float BaseAtk, BonusAtk;
        public float BaseDef, BonusDef;
        public float BaseRes, BonusRes;
        public float BaseSpd, BonusSpdPct;
        public float BaseRng;
        public float BaseCrit, BonusCrit;
        public float BaseCritDmg, BonusCritDmg;
        public float BaseRegen;
        public float BaseCdr, BonusCdr;
        public string ActiveSetsSummary;
    }

    /// <summary>10 Nang cap vinh vien bang Huan Chuong (Meta Currency - KHONG mat khi Prestige Reset, gia cao & kho mo).</summary>
    public enum MetaUpgradeId
    {
        WarBanner = 0,     // x1.35 Damage vinh vien moi cap
        GoldenVault = 1,   // x1.35 Gold kiem duoc vinh vien moi cap
        RapidFoundry = 2,  // -5% thoi gian Auto-Spawn vinh vien moi cap
        HeadStart = 3,     // mo san them o khoi dau (3 -> 7 o)
        AutoCommand = 4,   // giu san Auto-Merge ngay tu dau vong moi (Lv.1..10)
        BossSlayer = 5,    // +25% sat thuong Boss & +20% thuong Boss moi cap
        CritMastery = 6,   // +4% ti le chi mang x2.5 sat thuong (toi da 60%)
        SiegeBreaker = 7,  // +30% sat thuong len thanh tien do pha (WAVE / FORTRESS)
        MedalMagnet = 8,   // +20% Huan Chuong Prestige nhan duoc moi lan Reset & ha Boss
        VeteranForge = 9,  // tang cap thap/doanh trai khoi diem khi spawn (Tier 1 -> 6)
    }

    public sealed class MetaUpgradeDef
    {
        public readonly MetaUpgradeId Id;
        public readonly string Name;
        public readonly int MaxLevel;
        public readonly int BaseCost;
        public readonly double CostGrowth;
        public readonly Func<int, string> Desc;

        public MetaUpgradeDef(MetaUpgradeId id, string name, int maxLevel, int baseCost, double costGrowth, Func<int, string> desc)
        {
            Id = id;
            Name = name;
            MaxLevel = maxLevel;
            BaseCost = baseCost;
            CostGrowth = costGrowth;
            Desc = desc;
        }
    }

    /// <summary>Mot dong trong bang nang cap.</summary>
    public sealed class UpgradeDef
    {
        public readonly UpgradeId Id;
        public readonly string Name;
        public readonly int MaxLevel;
        public readonly double BaseCost;
        public readonly double CostGrowth;
        public readonly Func<int, string> Effect; // mo ta gia tri o 1 level

        public UpgradeDef(UpgradeId id, string name, int maxLevel, double baseCost, double costGrowth, Func<int, string> effect)
        {
            Id = id;
            Name = name;
            MaxLevel = maxLevel;
            BaseCost = baseCost;
            CostGrowth = costGrowth;
            Effect = effect;
        }
    }

    /// <summary>Mot dong trong bang the loai quai.</summary>
    public sealed class MonsterType
    {
        public readonly string Name;
        public readonly int UnlockTier;
        public readonly int Weight;
        public readonly float SpeedMul;
        public readonly float HpMul;
        public readonly float LeakMul;
        public readonly float Scale;
        public readonly int GroupMin;
        public readonly int GroupMax;
        public readonly int Variant;

        public MonsterType(string name, int unlockTier, int weight, float speedMul, float hpMul, float leakMul,
            float scale, int groupMin, int groupMax, int variant)
        {
            Name = name;
            UnlockTier = unlockTier;
            Weight = weight;
            SpeedMul = speedMul;
            HpMul = hpMul;
            LeakMul = leakMul;
            Scale = scale;
            GroupMin = groupMin;
            GroupMax = groupMax;
            Variant = variant;
        }
    }

    /// <summary>Cau truc dinh nghia 1 Ban Do (5 Map: Duong di, Diem thu thanh, 8 vi tri o dat thap truc tiep tren Map).</summary>
    public sealed class MapDef
    {
        public readonly int MapId; // 1..5
        public readonly string Name;
        public readonly float[][][] Paths;       // [pathIdx][waypointIdx] = {x, y} normalized 0..1
        public readonly float[][] DefensePoints; // 1..2 diem thu thanh {x, y}
        public readonly float[] HeroStand;       // vi tri dung gac cua Hero {x, y}
        public readonly float[][] SlotAnchors;   // 8 vi tri o dat dat thap {x, y} ngay tren ban do!

        public MapDef(int mapId, string name, float[][][] paths, float[][] defensePoints, float[] heroStand, float[][] slotAnchors)
        {
            MapId = mapId;
            Name = name;
            Paths = paths;
            DefensePoints = defensePoints;
            HeroStand = heroStand;
            SlotAnchors = slotAnchors;
        }
    }

    /// <summary>Cau hinh 1 Wave co dinh (1..10) voi so luong quai, toc do sinh, loai quai & co Mini-Boss/Boss.</summary>
    public sealed class WaveDef
    {
        public readonly int WaveNumber;
        public readonly int Count;
        public readonly float SpawnGap;
        public readonly int PrimaryVariant;
        public readonly int SecondaryVariant;
        public readonly bool HasMiniBoss;
        public readonly bool HasFinalBoss;

        public WaveDef(int waveNumber, int count, float spawnGap, int primaryVariant, int secondaryVariant, bool hasMiniBoss = false, bool hasFinalBoss = false)
        {
            WaveNumber = waveNumber;
            Count = count;
            SpawnGap = spawnGap;
            PrimaryVariant = primaryVariant;
            SecondaryVariant = secondaryVariant;
            HasMiniBoss = hasMiniBoss;
            HasFinalBoss = hasFinalBoss;
        }
    }

    /// <summary>
    /// Toan bo con so can bang (Config read-only). Tat ca la gia tri TAM de choi thu,
    /// CHUA phai quyet dinh thiet ke - xem docs/GAME_DESIGN_TBD.md.
    /// </summary>
    public static class GameBalance
    {
        public const int TotalSlots = 10;                 // Toi da 10 o (Map 1..5 = 6..10 o dat thap!)
        public const int InitialUnlockedSlots = 3;

        /// <summary>So o dat thap toi da cua tung Ban Do: Map 1 = 6, Map 2 = 7, Map 3 = 8, Map 4 = 9, Map 5 = 10!</summary>
        public static int MapSlotCount(int mapId)
        {
            return Math.Max(6, Math.Min(TotalSlots, 5 + Math.Max(1, mapId)));
        }
        public const int MaxTier = 10;                  // chot 10 cap thap (1..10)
        public const int Map1MaxBoss = 5;               // giu tuong thich Boss phu
        public const int TotalMaps = 5;                 // 5 Ban Do: Co Xanh, Co Vang, Tuyet, Rung Bong Dem, Nui Lava
        public const int ThemeCount = 5;
        public const int WavesPerMap = 10;              // 10 Wave co dinh moi Map
        public const int MaxLives = 3;                  // 3 mau thanh moi map (quai thuong -1, MiniBoss -2, Final Boss -3 -> het mau reset ve Wave 1 cay tien!)

        public const float AttackInterval = 1f;
        public const float SiegeDeployInterval = 2.6f;  // gian nhip xuat linh Map 2 de linh it hon nhung khoe hon
        public const float AllyWalkSeconds = 6.2f;
        public const int MaxAllyUnits = 16;
        public const float BaseSpawnInterval = 5.0f;    // dau vong cham (5s) de khong spawn/merge qua de
        public const float MinSpawnInterval = 1.1f;     // san 1.1s (phai dau tu sau moi cham toi)
        public const float BaseMaxOfflineSeconds = 1800f;
        public const double OfflineEfficiency = 0.5;
        public const int MinOfflineSecondsToShow = 10;

        // ---------- Co che thao tac rieng tung Chuong + Nang cap rieng theo Chuong + Ad Boost ----------
        public const float TapSpawnBoostSeconds = 0.40f; // Cham thanh Auto-Spawn de tua nhanh 0.4s/lan (chu dong tu Ch.1!)
        public const float PowerTileShiftSeconds = 18f;  // Chuong 2: O nang luong x2 toc do ban doi vi tri moi 18s
        public const float PowerTileSpeedMul = 2.0f;
        public const float FreezeIntervalSeconds = 14f;  // Chuong 3: Dong bang 1 o moi 14s
        public const float IceAutoMeltSeconds = 8.0f;    // Bang tu tan sau ~8s (cham tay pha bang ngay lap tuc + buff toc!)
        public const float ThawBoostSeconds = 4.0f;      // Pha bang bang tay -> tang +30% toc ban trong 4s
        public const float ThawBoostSpeedMul = 1.30f;
        public const int FreezeHitsRequired = 3;         // Cham 3 lan de pha bang (nang cap giam xuong 2 -> 1)
        public const float FrozenSpeedMul = 0.35f;       // Dang bi dong bang -> cham 65% toc do ban & kiem tien
        public const float HeatPerShot = 0.09f;          // Chuong 4: Ban lien tuc tang nhiet +9%/phat
        public const float HotBarrelThreshold = 0.60f;   // Nhiet 60%..99% -> nong nong ban manh hon +20% sat thuong!
        public const double HotBarrelDamageMul = 1.20;
        public const float CoolPerTap = 0.45f;           // Cham lam mat -> giam ngay 45% nhiet
        public const float PassiveCoolPerSec = 0.10f;    // Tu nguoi cham neu khong lam mat
        public const float OverheatSpeedMul = 0.30f;     // Qua nhiet 100% -> giam 70% toc do ban
        public const float AdBoostDuration = 60f;        // Xem quang cao tang x2 toc do & vang 60s
        public const float AdBoostMultiplier = 2.0f;

        /// <summary>Ch.3 & Ch.5+: Thoi gian bang tu tan neu khong cham tay (8.0s giam dan xuong toi thieu 3.5s).</summary>
        public static float IceAutoMeltTime(int chapter, int level)
        {
            if (chapter == 3 || chapter >= 5) return Math.Max(3.5f, IceAutoMeltSeconds - 0.18f * Math.Max(0, level));
            return IceAutoMeltSeconds;
        }

        /// <summary>Vai tro linh Map 2: Cung thu (Tier 4) & Phap su (Tier 9) danh tam xa; Khien/Paladin/Rong (3,8,10) la Tanker.</summary>
        public static bool IsRangedSoldier(int tier) { return tier == 4 || tier == 9; }
        public static bool IsTankSoldier(int tier) { return tier == 3 || tier == 8 || tier == 10; }

        /// <summary>Ten muc nang cap rieng cua tung Chuong/Map (reset & doi moi khi sang Chuong moi).</summary>
        public static string ChapterSpecialName(int chapter)
        {
            if (chapter <= 1) return "Thưởng Vàng";
            if (chapter == 2) return "Ô Năng Lượng";
            if (chapter == 3) return "Phá Băng";
            if (chapter == 4) return "Làm Mát";
            return "Lõi Nguyên Tố";
        }

        /// <summary>Ch.1: Tang vang roi tu quai (+6%/lv, toi da +90% o Lv.15).</summary>
        public static double ChapterSpecialGoldMultiplier(int chapter, int level)
        {
            if (chapter > 1) return 1.0;
            return 1.0 + 0.06 * Math.Max(0, Math.Min(15, level));
        }

        /// <summary>Ch.2 & Ch.5+: He so toc do ban cua O Nang Luong (x1.50 -> x2.25).</summary>
        public static float PowerTileSpeedMultiplier(int chapter, int level)
        {
            int lv = Math.Max(0, Math.Min(15, level));
            if (chapter == 2) return 1.50f + 0.05f * lv;
            if (chapter >= 5) return 1.50f + 0.04f * lv;
            return 1.50f;
        }

        /// <summary>Ch.2 & Ch.5+: Thoi gian O Nang Luong giu nguyen vi tri truoc khi dich chuyen.</summary>
        public static float PowerTileDuration(int chapter, int level)
        {
            if (chapter == 2 || chapter >= 5) return PowerTileShiftSeconds + 0.8f * Math.Max(0, Math.Min(15, level));
            return PowerTileShiftSeconds;
        }

        /// <summary>Ch.3 & Ch.5+: So lan cham de pha bang (3 -> 2 o Lv.5 -> 1 o Lv.12).</summary>
        public static int FreezeHitsNeeded(int chapter, int level)
        {
            if (chapter != 3 && chapter < 5) return FreezeHitsRequired;
            if (level >= 12) return 1;
            if (level >= 5) return 2;
            return FreezeHitsRequired;
        }

        /// <summary>Ch.3 & Ch.5+: Toc do con lai khi o bi dong bang (35% -> toi da 85%).</summary>
        public static float FrozenSpeedMultiplier(int chapter, int level)
        {
            if (chapter == 3 || chapter >= 5) return Math.Min(0.85f, FrozenSpeedMul + 0.02f * Math.Max(0, level));
            return FrozenSpeedMul;
        }

        /// <summary>Ch.3 & Ch.5+: Chu ky dong bang (14s + 0.6s/lv -> lau bi dong bang lai hon).</summary>
        public static float FreezeInterval(int chapter, int level)
        {
            if (chapter == 3 || chapter >= 5) return FreezeIntervalSeconds + 0.6f * Math.Max(0, level);
            return FreezeIntervalSeconds;
        }

        /// <summary>Ch.4 & Ch.5+: Nhiet tang moi phat ban (9% giam dan xuong toi thieu 3%).</summary>
        public static float HeatGainPerShot(int chapter, int level)
        {
            if (chapter == 4 || chapter >= 5) return Math.Max(0.03f, HeatPerShot * (float)Math.Pow(0.955, Math.Max(0, level)));
            return HeatPerShot;
        }

        /// <summary>Ch.4 & Ch.5+: Luong nhiet giam moi lan cham tuoi nuoc (45% -> 100%).</summary>
        public static float WaterCoolAmount(int chapter, int level)
        {
            if (chapter == 4 || chapter >= 5) return Math.Min(1.0f, CoolPerTap + 0.03f * Math.Max(0, level));
            return CoolPerTap;
        }

        /// <summary>Ch.4 & Ch.5+: Toc do tu nguoi moi giay (+6%/lv).</summary>
        public static float PassiveCoolRate(int chapter, int level)
        {
            if (chapter == 4 || chapter >= 5) return PassiveCoolPerSec * (1f + 0.06f * Math.Max(0, level));
            return PassiveCoolPerSec;
        }

        public static string ChapterSpecialEffect(int chapter, int level)
        {
            if (chapter <= 1)
                return "Vàng +" + (6 * Math.Max(0, level)) + "% (Màn 1)";
            if (chapter == 2)
                return "x" + PowerTileSpeedMultiplier(chapter, level).ToString("0.0", CultureInfo.InvariantCulture)
                    + " tốc độ, giữ " + Math.Round(PowerTileDuration(chapter, level)) + "s";
            if (chapter == 3)
            {
                int hits = FreezeHitsNeeded(chapter, level);
                int spdPct = (int)Math.Round(FrozenSpeedMultiplier(chapter, level) * 100f);
                return hits + " chạm tan, tốc độ " + spdPct + "%";
            }
            if (chapter == 4)
            {
                int coolPct = (int)Math.Round(WaterCoolAmount(chapter, level) * 100f);
                int heatPct = (int)Math.Round(HeatGainPerShot(chapter, level) * 100f);
                return "Tưới -" + coolPct + "%, nóng +" + heatPct + "%";
            }
            return "x" + PowerTileSpeedMultiplier(chapter, level).ToString("0.0", CultureInfo.InvariantCulture)
                + " | " + FreezeHitsNeeded(chapter, level) + " chạm băng | -"
                + (int)Math.Round(WaterCoolAmount(chapter, level) * 100f) + "%";
        }

        // ---------- Quai lot (khong con thanh mau ben minh -> chi tru it vang) ----------
        /// <summary>Quai cham day man hinh chi tru nhe mot phan vang cua chinh con quai do (co the am).</summary>
        public static BigInteger LeakGoldPenalty(BigInteger monsterGold)
        {
            BigInteger p = monsterGold / 2;
            return p < 5 ? new BigInteger(5) : p;
        }

        // ---------- Quai (idle) ----------
        public const float MonsterWalkSeconds = 9f;     // thoi gian quai di tu tren xuong
        public const int MaxMonsters = 18;              // tran so quai gon gang, khong bi dong nghet cuoi map 1
        public const float MonsterLoadMin = 0.30f;
        public const float MonsterLoadMax = 0.68f;
        public const float FreeTowerChance = 0.035f;    // xac suat quai chet roi 1 thap/doanh trai tier 1

        // Bang the loai quai: cang ve sau (Era cao) cang nhieu the loai.
        // Era = cap thap cao nhat tung dat duoc. Loai quai chi xuat hien khi Era >= UnlockTier.
        // Cot: ten, UnlockTier, Weight (ti le), SpeedMul, HpMul, LeakMul, Scale, GroupMin, GroupMax, Variant (hinh)
        public static readonly MonsterType[] MonsterTypes =
        {
            new MonsterType("Lính",  1, 50, 1.00f, 1.00f, 1.0f, 1.00f, 1, 1, 0),
            new MonsterType("Chạy Nhanh", 2, 25, 1.45f, 0.72f, 1.0f, 0.85f, 1, 1, 1),
            new MonsterType("Bầy Đàn",  3, 18, 1.08f, 0.68f, 0.5f, 0.72f, 2, 3, 4),
            new MonsterType("Trâu Bò",  4, 22, 0.68f, 1.55f, 1.5f, 1.25f, 1, 1, 2),
            new MonsterType("Tinh Anh",  6, 10, 0.82f, 1.85f, 2.0f, 1.40f, 1, 1, 3),
        };

        /// <summary>
        /// Do chenh cap cua quai so voi Era: 0 = ngang cap thap cao nhat (HIEM), cang chenh cang pho bien.
        /// </summary>
        public static readonly int[] LevelOffsetWeights = { 8, 14, 22, 28, 28 };
        const float LevelHpDecay = 0.6f;
        static readonly float LevelHpMean = ComputeLevelHpMean();

        static float ComputeLevelHpMean()
        {
            float sum = 0f;
            float weights = 0f;
            for (int k = 0; k < LevelOffsetWeights.Length; k++)
            {
                sum += LevelOffsetWeights[k] * (float)Math.Pow(LevelHpDecay, k);
                weights += LevelOffsetWeights[k];
            }
            return sum / weights;
        }

        public static float LevelHpFactor(int offset)
        {
            return (float)Math.Pow(LevelHpDecay, offset) / LevelHpMean;
        }

        /// <summary>
        /// Chu ky sinh quai can bang:
        /// - Map 1 (Thu thanh): giu nhip deu (3.4s -> 2.0s) de cuoi map khong dong nghet quai.
        /// - Map 2 (Cong thanh): nhanh hon (2.4s -> 1.25s) de quan dich ngang ngua quan ta giua chien truong.
        /// </summary>
        public static float MonsterSpawnInterval(int towerCount, bool isSiege = false)
        {
            if (isSiege) return Math.Max(1.25f, 2.45f - 0.15f * towerCount);
            return Math.Max(1.95f, 3.4f - 0.18f * towerCount);
        }

        /// <summary>Nhieu/manh thap -> DPS cao -> quai nhieu mau hon.</summary>
        public static BigInteger MonsterHp(BigInteger dps, float interval, float load)
        {
            BigInteger hp = NumberFormat.Mul(dps, interval * load);
            return hp < 20 ? new BigInteger(20) : hp;
        }

        /// <summary>
        /// He so vang theo DPS (siết chặt 0.12 de tranh du tien & merge qua de).
        /// </summary>
        public const double GoldPerDpsSecond = 0.12;

        public static BigInteger WaveGold(BigInteger dps, float waveSeconds, int bossesCleared = 0, double metaGoldMult = 1.0)
        {
            double momentum = (1.0 + 0.08 * Math.Max(0, bossesCleared)) * Math.Max(1.0, metaGoldMult);
            BigInteger g = NumberFormat.Mul(dps, waveSeconds * GoldPerDpsSecond * momentum);
            return g < 1 ? BigInteger.One : g;
        }

        // ---------- 5 Boss phu & Thanh tien do Map 1 / Thanh mau Thanh Dich Map 2 ----------
        public const float BossTimeLimit = 40f;
        public const float BossFirstAttackDelay = 7f;
        public const float BossTelegraphSeconds = 2.2f;

        public static int MapMaxBoss(int mapId)
        {
            return Map1MaxBoss;
        }

        public static string MapName(int mapId, int chapter = 1)
        {
            return mapId >= 2
                ? "Ch." + chapter + " - CÔNG THÀNH"
                : "Ch." + chapter + " - THỦ THÀNH";
        }

        /// <summary>He so tang do kho theo Chuong.</summary>
        public static double ChapterEnemyScale(int chapter)
        {
            return Math.Pow(2.8, Math.Max(0, chapter - 1));
        }

        /// <summary>Map 1 (Thu thanh): Muc tieu thanh tien do day lui quan xam luoc (khong can danh Boss moi qua map).</summary>
        public static BigInteger DefenseTargetHp(int chapter = 1)
        {
            return NumberFormat.FromDouble(8000000.0 * ChapterEnemyScale(chapter)); // 8M o Chuong 1
        }

        /// <summary>Map 2 (Cong thanh): Muc tieu thanh mau lon cua Thanh Dich.</summary>
        public static BigInteger EnemyFortressMaxHp(int chapter = 1)
        {
            return NumberFormat.FromDouble(18000000.0 * ChapterEnemyScale(chapter)); // 18M o Chuong 1
        }

        /// <summary>Thuong vang moi lan pha vo 1 moc 25% cua thanh tien do (75%, 50%, 25%).</summary>
        public static BigInteger FortressMilestoneGold(int chapter, BigInteger dps)
        {
            BigInteger fromDps = NumberFormat.Mul(dps, 22.0 * GoldPerDpsSecond);
            BigInteger floor = NumberFormat.FromDouble(800.0 * ChapterEnemyScale(chapter));
            return fromDps > floor ? fromDps : floor;
        }

        /// <summary>
        /// 5 con Boss nhiem vu phu chia deu tu full Tier 1 -> full Tier 10:
        /// Boss 1: 5K | Boss 2: 45K | Boss 3: 405K | Boss 4: 3.64M | Boss 5: 32.8M (x ChapterScale).
        /// </summary>
        public static BigInteger BossHp(int stage, int mapId = 1, int chapter = 1)
        {
            return NumberFormat.FromDouble(5000.0 * ChapterEnemyScale(chapter) * Math.Pow(9.0, Math.Max(0, stage - 1)));
        }

        /// <summary>Thuong Boss phu (them tien lon + thuong Huan Chuong o lan dau ha).</summary>
        public static BigInteger BossReward(int stage, bool firstClear = true, int mapId = 1, int chapter = 1)
        {
            BigInteger hp = BossHp(stage, mapId, chapter);
            BigInteger r = NumberFormat.Mul(hp, firstClear ? 0.28 : 0.06);
            return r < 50 ? new BigInteger(50) : r;
        }

        public static int BossMedalReward(int stage, int chapter = 1)
        {
            return Math.Max(1, stage * 2 * Math.Max(1, chapter));
        }

        /// <summary>Thoi gian nghi giua 2 dot dap (Boss 1: 8.5s -> Boss 5: 5.7s).</summary>
        public static float BossAttackInterval(int stage)
        {
            return Math.Max(5.5f, 8.5f - 0.7f * Math.Max(0, stage - 1));
        }

        /// <summary>So o bi dap tang dan trong tran (Boss 1-2 tran 2 o, Boss 3-4 tran 3 o, Boss 5 tran 4 o).</summary>
        public static int BossStrikeCount(int stage, int attackIndex)
        {
            int cap = stage <= 2 ? 2 : (stage <= 4 ? 3 : 4);
            return Math.Min(1 + attackIndex, cap);
        }

        // ---------- Moc thuong nhe (KHONG nhan mu hang trieu/ti) ----------
        static readonly int[] MilestoneSteps = { 10, 20, 30 };

        public static int NextMilestone(int level, int maxLevel)
        {
            for (int i = 0; i < MilestoneSteps.Length; i++)
            {
                if (MilestoneSteps[i] > level && MilestoneSteps[i] <= maxLevel)
                    return MilestoneSteps[i];
            }
            return -1;
        }

        public static int MilestonesReached(int level)
        {
            int count = 0;
            for (int i = 0; i < MilestoneSteps.Length; i++)
            {
                if (level >= MilestoneSteps[i]) count++;
            }
            return count;
        }

        /// <summary>Bo nhan mu moc de sat thuong nam gon tu hang CHUC den hang TRAM (luon = 1.0).</summary>
        public static double MilestoneMultiplier(int level)
        {
            return 1.0;
        }

        // ---------- Thap / Doanh trai (Tier 1..10) ----------
        /// <summary>
        /// Nhip ban khac nhau ro ret theo tung nhom cap Thap:
        /// 1-2 Mui ten nhanh (0.68s) | 3-4 Da nang day lui (1.15s) | 5-6 Cau lua AOE+Burn (1.30s)
        /// 7 Bang lam cham 50% (0.95s) | 8 Phao doi 2 nong (0.90s) | 9 Set Tesla (0.85s) | 10 Laser Pha le (1.05s).
        /// </summary>
        public static float TowerAttackInterval(int tier)
        {
            if (tier <= 2) return 0.68f;
            if (tier <= 4) return 1.15f;
            if (tier <= 6) return 1.30f;
            if (tier == 7) return 0.95f;
            if (tier == 8) return 0.90f;
            if (tier == 9) return 0.85f;
            return 1.05f;
        }

        /// <summary>Tower attack range scaling with Tier (exact match to visual RangeCircle across any screen aspect).</summary>
        public static float TowerRange(int tier)
        {
            switch (Math.Max(1, Math.Min(MaxTier, tier)))
            {
                case 1: return 0.105f;
                case 2: return 0.115f;
                case 3: return 0.125f;
                case 4: return 0.135f;
                case 5: return 0.148f;
                case 6: return 0.160f;
                case 7: return 0.172f;
                case 8: return 0.185f;
                case 9: return 0.198f;
                default: return 0.212f;
            }
        }

        public static string TowerName(int tier)
        {
            switch (Math.Max(1, Math.Min(MaxTier, tier)))
            {
                case 1: return "NỎ THẦN";
                case 2: return "NỎ THÉP";
                case 3: return "MÁY BẮN ĐÁ";
                case 4: return "GOLEM ĐÁ";
                case 5: return "PHÁP SƯ HUYỀN BÍ";
                case 6: return "CỔ NHÂN LỬA";
                case 7: return "NỮ TU BĂNG";
                case 8: return "THỢ SĂN TRĂNG";
                case 9: return "CUỘN TESLA";
                default: return "THÁP HUYỀN BÍ";
            }
        }

        public static string TowerDamageTypeLabel(int tier)
        {
            if (tier <= 2) return "<Vật lý>";
            if (tier <= 4) return "<Đá nặng>";
            if (tier <= 6) return "<Lửa lan>";
            if (tier == 7) return "<Băng chậm>";
            if (tier == 8) return "<Bắn đôi>";
            if (tier == 9) return "<Sét lan>";
            return "<Laser huyền bí>";
        }

        public static string TowerSpeedLabel(int tier)
        {
            float iv = TowerAttackInterval(tier);
            if (iv <= 0.72f) return "Nhanh";
            if (iv <= 0.96f) return "Vừa";
            return "Chậm";
        }

        public static string TowerRangeLabel(int tier)
        {
            if (tier <= 2) return "Ngắn";
            if (tier <= 5) return "Vừa";
            if (tier <= 7) return "Xa";
            if (tier <= 9) return "Rất xa";
            return "Tối đa";
        }

        // Bang DPS goc 10 cap Thap (gon trong hang CHUC -> TRAM, max tat ca van chi ~500-550/phat, khong bao gio len Nghin/Trieu!)
        private static readonly int[] TowerBaseDpsTable = { 14, 21, 30, 42, 57, 74, 93, 115, 138, 165 };

        public static BigInteger TowerBaseDamage(int tier)
        {
            int idx = Math.Max(0, Math.Min(TowerBaseDpsTable.Length - 1, tier - 1));
            return new BigInteger(TowerBaseDpsTable[idx]);
        }

        /// <summary>
        /// DPS Thap can bang chat (hang chuc -> tram):
        /// - Nang cap Damage (Max Lv.30): +3%/lv -> toi da x1.90
        /// - Hero & Relic (da gioi han trong MergeGame): toi da ~x1.75
        /// -> Max moi thu o Tier 10 = 165 * ~3.3 = ~545 DPS (~570 DMG/phat), vua khit de danh Map 5!
        /// </summary>
        public static BigInteger TowerDamage(int tier, int damageLevel, int bossesCleared = 0, double metaDamageMult = 1.0)
        {
            int clampedLv = Math.Max(0, Math.Min(30, damageLevel));
            double cappedBonus = Math.Max(1.0, Math.Min(2.05, metaDamageMult));
            double mult = (1.0 + 0.03 * clampedLv) * cappedBonus;
            BigInteger dmg = NumberFormat.Mul(TowerBaseDamage(tier), mult);
            return dmg < 1 ? BigInteger.One : dmg;
        }

        /// <summary>Sat thuong 1 con linh Map 2.</summary>
        public static BigInteger AllyDamage(int tier, int damageLevel, int bossesCleared = 0, double metaDamageMult = 1.0)
        {
            BigInteger baseDmg = TowerDamage(tier, damageLevel, bossesCleared, metaDamageMult);
            BigInteger d = NumberFormat.Mul(baseDmg, SiegeDeployInterval);
            return d < 1 ? BigInteger.One : d;
        }

        /// <summary>Toc do di chuyen cua linh theo cap Doanh trai (1..10).</summary>
        public static float AllySpeedMul(int tier)
        {
            switch (Math.Max(1, Math.Min(MaxTier, tier)))
            {
                case 1: return 1.15f;
                case 4: return 1.10f;
                case 7: return 1.25f;
                case 10: return 1.15f;
                default: return 1.0f;
            }
        }

        /// <summary>Mau cua 1 con linh Map 2 (Tanker Tier 3/8/10 co +45% mau, Tam xa Tier 4/9 mong hon nhe).</summary>
        public static BigInteger AllyMaxHp(int tier, int damageLevel, int bossesCleared = 0, double metaDamageMult = 1.0)
        {
            double roleMul = IsTankSoldier(tier) ? 2.9 : (IsRangedSoldier(tier) ? 1.5 : 2.0);
            BigInteger hp = NumberFormat.Mul(AllyDamage(tier, damageLevel, bossesCleared, metaDamageMult), roleMul);
            return hp < 30 ? new BigInteger(30) : hp;
        }

        // ---------- Slot (mo dan song song voi luong vang kiem duoc tu Map 1 -> Map 5) ----------
        private static readonly int[] SlotUnlockCostTable = { 120, 300, 700, 1500, 3200, 6800, 14000 };

        public static BigInteger SlotUnlockCost(int slotIndex)
        {
            int idx = Math.Max(0, Math.Min(SlotUnlockCostTable.Length - 1, slotIndex - InitialUnlockedSlots));
            return new BigInteger(SlotUnlockCostTable[idx]);
        }

        // ---------- Stat tu level (gioi han Max Level vua du vuot Map 5) ----------
        public static float SpawnInterval(int level, int bossesCleared = 0, int rapidFoundryLevel = 0)
        {
            int lv = Math.Max(0, Math.Min(20, level));
            // Tu 5.0s giam deu ve 1.60s o Max Lv.20
            float val = BaseSpawnInterval - 0.17f * lv;
            return Math.Max(1.60f, val);
        }

        public static float MaxOfflineSeconds(int level)
        {
            return BaseMaxOfflineSeconds + 600f * Math.Max(0, Math.Min(15, level));
        }

        public static double OfflineBonusMultiplier(int level)
        {
            return 1.0 + 0.06 * Math.Max(0, Math.Min(15, level));
        }

        public static float AutoMergeInterval(int level)
        {
            int lv = Math.Max(1, Math.Min(15, level));
            // Lv.1 = 6.5s -> giam deu ve 1.95s o Max Lv.15
            return Math.Max(1.95f, 6.5f - 0.325f * (lv - 1));
        }

        // ---------- Bang nang cap Idle duoi nhau song song voi tien kiem tu Quai (Max vua du qua Map 5!) ----------
        public static readonly UpgradeDef[] Upgrades =
        {
            new UpgradeDef(UpgradeId.SpawnInterval, "Sinh tháp", 20, 50.0, 1.28,
                lv => SpawnInterval(lv).ToString("0.00", CultureInfo.InvariantCulture) + "s"),
            new UpgradeDef(UpgradeId.TowerDamage, "Sát thương", 30, 40.0, 1.24,
                lv => "+" + (3 * Math.Min(30, lv)) + "% sát thương"),
            new UpgradeDef(UpgradeId.MaxOfflineDuration, "Treo máy", 15, 80.0, 1.28,
                lv => "tối đa " + NumberFormat.FormatDuration((long)MaxOfflineSeconds(lv))),
            new UpgradeDef(UpgradeId.AutoMerge, "Tự ghép", 15, 250.0, 1.32,
                lv => lv <= 0 ? "Tắt" : AutoMergeInterval(lv).ToString("0.00", CultureInfo.InvariantCulture) + "s"),
            new UpgradeDef(UpgradeId.ChapterSpecial, "Riêng màn", 15, 75.0, 1.30,
                lv => ChapterSpecialEffect(1, lv)),
        };

        public static int UpgradeCount
        {
            get { return Upgrades.Length; }
        }

        public static int UpgradeMaxLevel(UpgradeId id)
        {
            return Upgrades[(int)id].MaxLevel;
        }

        /// <summary>Cong thuc A: Cost_next = b * r^k.</summary>
        public static BigInteger UpgradeCost(UpgradeId id, int level)
        {
            UpgradeDef def = Upgrades[(int)id];
            return NumberFormat.FromDouble(def.BaseCost * Math.Pow(def.CostGrowth, level));
        }

        /// <summary>Cong thuc C (Mua si Buy N): S = b * r^k * (r^n - 1) / (r - 1).</summary>
        public static BigInteger UpgradeBulkCost(UpgradeId id, int owned, int count)
        {
            UpgradeDef def = Upgrades[(int)id];
            int remain = Math.Max(0, def.MaxLevel - owned);
            int n = Math.Min(count, remain);
            if (n <= 0) return BigInteger.Zero;
            if (n == 1) return UpgradeCost(id, owned);

            double r = def.CostGrowth;
            double first = def.BaseCost * Math.Pow(r, owned);
            double sum = first * (Math.Pow(r, n) - 1.0) / (r - 1.0);
            BigInteger res = NumberFormat.FromDouble(Math.Ceiling(sum));
            return res < 1 ? BigInteger.One : res;
        }

        /// <summary>Cong thuc D (Buy Max bang Logarit): n = floor(log_r(C * (r - 1) / (b * r^k) + 1)).</summary>
        public static int UpgradeMaxAffordable(UpgradeId id, int owned, BigInteger gold)
        {
            UpgradeDef def = Upgrades[(int)id];
            int remain = Math.Max(0, def.MaxLevel - owned);
            if (remain <= 0 || gold.Sign <= 0) return 0;

            double r = def.CostGrowth;
            double first = def.BaseCost * Math.Pow(r, owned);
            if (double.IsInfinity(first) || first <= 0.0) return 0;

            double c = (double)gold;
            if (double.IsInfinity(c)) return remain;

            double ratio = (c * (r - 1.0)) / first + 1.0;
            if (ratio <= 1.0) return 0;

            int n = (int)Math.Floor(Math.Log(ratio) / Math.Log(r) + 1e-9);
            n = Math.Max(0, Math.Min(remain, n));

            // Kiem tra lai bien sai so dau phay dong de khong thieu hay mua lo 1 cap
            while (n < remain && UpgradeBulkCost(id, owned, n + 1) <= gold) n++;
            while (n > 0 && UpgradeBulkCost(id, owned, n) > gold) n--;
            return n;
        }

        public static string UpgradeName(UpgradeId id, int chapter = 1)
        {
            if (id == UpgradeId.ChapterSpecial) return "[Ch." + Math.Max(1, chapter) + "] " + ChapterSpecialName(chapter);
            return Upgrades[(int)id].Name;
        }

        /// <summary>Mo ta gia tri hien tai + goi y moc thuong gan nhat (10/25/50/75/100...).</summary>
        public static string UpgradeEffectShort(UpgradeId id, int level, int chapter = 1)
        {
            UpgradeDef def = Upgrades[(int)id];
            if (id == UpgradeId.ChapterSpecial)
            {
                string txt = ChapterSpecialEffect(chapter, level);
                return level >= def.MaxLevel ? txt + " (MAX)" : txt;
            }
            if (level >= def.MaxLevel) return def.Effect(level) + " (MAX)";
            return def.Effect(level);
        }

        // ---------- PRESTIGE / META LAYER (10 chi muc vinh vien, gia dat & kho mo) ----------
        public static readonly MetaUpgradeDef[] MetaUpgrades =
        {
            new MetaUpgradeDef(MetaUpgradeId.WarBanner, "Chiến Kỳ", 30, 20, 1.75,
                lv => "x" + Math.Pow(1.35, lv).ToString("0.00", CultureInfo.InvariantCulture) + " sát thương vĩnh viễn"),
            new MetaUpgradeDef(MetaUpgradeId.GoldenVault, "Kho Vàng", 30, 25, 1.75,
                lv => "x" + Math.Pow(1.35, lv).ToString("0.00", CultureInfo.InvariantCulture) + " vàng vĩnh viễn"),
            new MetaUpgradeDef(MetaUpgradeId.RapidFoundry, "Lò Rèn Nhanh", 15, 40, 1.90,
                lv => "-" + Math.Round((1.0 - Math.Pow(0.95, lv)) * 100.0) + "% thời gian sinh tháp"),
            new MetaUpgradeDef(MetaUpgradeId.HeadStart, "Ô Khởi Đầu", 4, 60, 3.20,
                lv => (InitialUnlockedSlots + lv) + " ô mở sẵn lúc đầu"),
            new MetaUpgradeDef(MetaUpgradeId.AutoCommand, "Giữ Tự Ghép", 10, 80, 2.10,
                lv => lv <= 0 ? "Tắt" : "Giữ Tự Ghép Lv." + lv),
            new MetaUpgradeDef(MetaUpgradeId.BossSlayer, "Diệt Trùm", 20, 120, 1.95,
                lv => "+" + (25 * lv) + "% sát thương Trùm, +" + (20 * lv) + "% thưởng"),
            new MetaUpgradeDef(MetaUpgradeId.CritMastery, "Đòn Chí Mạng", 15, 180, 2.15,
                lv => (4 * lv) + "% cơ hội gây x2.5 sát thương"),
            new MetaUpgradeDef(MetaUpgradeId.SiegeBreaker, "Phá Thành", 20, 260, 2.10,
                lv => "+" + (30 * lv) + "% sát thương lên Đợt & Thành"),
            new MetaUpgradeDef(MetaUpgradeId.MedalMagnet, "Nam Châm Huy Chương", 15, 450, 2.40,
                lv => "+" + (20 * lv) + "% Huy Chương nhận được"),
            new MetaUpgradeDef(MetaUpgradeId.VeteranForge, "Cấp Khởi Đầu", 5, 800, 3.80,
                lv => "Tự sinh tháp từ Cấp " + (1 + lv)),
        };

        public static int MetaUpgradeCount { get { return MetaUpgrades.Length; } }

        public static BigInteger MetaUpgradeCost(MetaUpgradeId id, int level)
        {
            MetaUpgradeDef def = MetaUpgrades[(int)id];
            BigInteger cost = NumberFormat.FromDouble(Math.Ceiling(def.BaseCost * Math.Pow(def.CostGrowth, level)));
            return cost < 1 ? BigInteger.One : cost;
        }

        public static double BossSlayerDamageMult(int level) { return 1.0; }
        public static double BossSlayerLootMult(int level) { return 1.0; }
        public static float CritChance(int level) { return 0f; }
        public const double CritDamageMult = 1.75;
        public static double SiegeBreakerMult(int level) { return 1.0; }
        public static double MedalMagnetMult(int level) { return 1.0; }

        /// <summary>
        /// Tinh Huan Chuong (Prestige Currency) nhan duoc khi Reset theo ham can (chong lam phat so):
        /// dua tren tong vang kiem duoc trong vong + so Boss da ha + % thanh tien do da pha.
        /// </summary>
        public static BigInteger CalculatePrestigeMedals(BigInteger runGoldEarned, int bossesCleared, float phaseRatio, int chapter, int medalMagnetLevel = 0)
        {
            double goldTerm = 0.0;
            if (runGoldEarned > 200)
            {
                double g = (double)runGoldEarned;
                if (double.IsInfinity(g)) g = 1e300;
                goldTerm = Math.Floor(Math.Pow(g / 200.0, 0.32));
            }
            int bossTerm = bossesCleared * 2;
            int fortTerm = (int)Math.Floor(Math.Max(0f, Math.Min(1f, phaseRatio)) * 20f);
            double chapterBonus = 1.0 + 0.5 * Math.Max(0, chapter - 1);
            double total = Math.Floor((goldTerm + bossTerm + fortTerm) * chapterBonus * MedalMagnetMult(medalMagnetLevel));
            return NumberFormat.FromDouble(Math.Max(0.0, total));
        }

        /// <summary>Da bo Prestige/META -> giu 1.0 de khong lam phat dame/vang tu save cu.</summary>
        public static double MetaDamageMultiplier(BigInteger medalsHeld, int warBannerLevel)
        {
            return 1.0;
        }

        /// <summary>Da bo Prestige/META -> giu 1.0 de vang chi tinh theo so quai giet.</summary>
        public static double MetaGoldMultiplier(BigInteger medalsHeld, int goldenVaultLevel)
        {
            return 1.0;
        }

        /// <summary>Tuong thich nguoc: tra ve he so Damage vinh vien.</summary>
        public static double MetaPowerMultiplier(BigInteger medalsHeld, int warBannerLevel)
        {
            return MetaDamageMultiplier(medalsHeld, warBannerLevel);
        }

        // ---------- HE THONG 4 TUONG (HEROES: PASSIVE + ACTIVE SKILL) & 4 O TRANG BI ----------
        public const int HeroCount = 4;
        public const int GearSlotCount = 4;
        public const int HeroMaxLevel = 9;         // Max Lv.9 -> 1 Skill Point per level (9 pts total across 3 skills x 3 pts!)
        public const int HeroSkillMaxLevel = 3;    // 0 = Locked, 1..3 = Unlocked & Upgraded
        public const int GearMaxLevel = 20;
        public const float HeroSkillBaseCooldown = 18f;
        public const float HeroSkillBuffSeconds = 6f;
        public const float HeroSkillSpeedMul = 1.5f;
        public const double HeroGreedGoldMul = 2.0;

        public static readonly HeroDef[] Heroes =
        {
            new HeroDef(HeroId.Aldric, "ALDRIC", "Hiệp Sĩ Hoàng Gia", 0,
                "Quân Lệnh Nhà Vua", lv => "+" + (12 + 6 * Math.Max(0, lv - 1)) + "% sát thương mọi tháp",
                "NHẢY GIÁNG THÁNH", "NHẢY", "Nhảy đập giáo: sát thương lan + choáng",
                18f, 3.0f, 1.35),
            new HeroDef(HeroId.Lyra, "SYLVA", "Xạ Thủ Tinh Linh", 200,
                "Mũi Tên Băng", lv => "+" + (8 + 2 * Math.Max(0, lv - 1)) + "% Chí mạng & Tên Băng tầm xa",
                "TÊN BĂNG GIÁ", "BĂNG", "Bắn tên băng khắp bản đồ: đóng băng diện rộng",
                16f, 3.2f, 1.25),
            new HeroDef(HeroId.Garrick, "AELIN", "Đại Pháp Sư", 350,
                "Vận May Huyền Bí", lv => "+" + (25 + 10 * Math.Max(0, lv - 1)) + "% Vàng & Trụ Sáng",
                "TRỤ SÁNG THIÊN GIỚI", "TRỤ", "Triệu hồi trụ năng lượng: làm chậm + sát thương lan theo thời gian",
                18f, 5.5f, 1.40),
            new HeroDef(HeroId.Ignis, "VEXIA", "Sát Thủ Bóng Đêm", 500,
                "Cơn Giận Bóng Tối", lv => "+" + (18 + 8 * Math.Max(0, lv - 1)) + "% Chí mạng & Cuồng Nộ Bất Tử",
                "CUỒNG NỘ BÓNG ĐÊM", "NỘ", "Lao tới & bùng nổ Cuồng Nộ bất tử (tăng mọi chỉ số)",
                18f, 6.0f, 1.50),
        };

        public static float HeroSkillRadius(HeroId id)
        {
            switch (id)
            {
                case HeroId.Aldric: return 0.140f;
                case HeroId.Lyra: return 0.150f;
                case HeroId.Garrick: return 0.118f; // Vung Cot Nang Luong Phap Su gon dep hon
                default: return 0.110f;
            }
        }

        public static float HeroAttackRange(HeroId id)
        {
            switch (id)
            {
                case HeroId.Lyra: return 0.195f;    // Elven Archer: Long bow range
                case HeroId.Garrick: return 0.175f; // High Archmage: Long magic range
                case HeroId.Ignis: return 0.056f;   // Shadow Assassin: Tight melee blade range
                default: return 0.060f;             // Royal Knight: Spear-length melee range
            }
        }

        public const float HeroBaseRespawnSeconds = 12f;

        /// <summary>
        /// Quai DANH XA = nhung con cam gay/cung/phep trong anh (da doi chieu tung sprite):
        /// 01 Phap su Grando, 02 Cung thu Grando, 06 Orc Shaman, 10 Rong xuong (phun lua), 17 Orc Warlock,
        /// 18 Nhen doc (phun doc), 23 Nhan ma lua, 25 Linh hon rung, 27 Giao phai hac hoa. Con lai la CAN CHIEN.
        /// </summary>
        public static bool MonsterIsRanged(int species)
        {
            int s = ((species % 32) + 32) % 32;
            return s == 1 || s == 2 || s == 6 || s == 10 || s == 17 || s == 18 || s == 23 || s == 25 || s == 27;
        }

        /// <summary>Tam danh rieng cua tung loai quai (Can chien: 0.054 | Danh xa: 0.142 | Boss: 0.108).</summary>
        public static float MonsterAttackRange(int species, bool isFinalBoss)
        {
            if (isFinalBoss) return 0.108f;
            return MonsterIsRanged(species) ? 0.142f : 0.054f;
        }

        public static float MonsterAttackInterval(int species, bool isFinalBoss)
        {
            if (isFinalBoss) return 1.45f;
            return MonsterIsRanged(species) ? 1.55f : 1.15f;
        }

        /// <summary>Sat thuong quai gay len Hero (can bang de Hero chiu duoc ~6-12 don quai thuong, ~3-5 don Boss).</summary>
        public static float MonsterAttackDamage(int mapId, int wave, int loopCount, bool isMiniBoss, bool isFinalBoss)
        {
            float baseDmg = 34f * (1f + 0.35f * Math.Max(0, mapId - 1) + 0.08f * Math.Max(0, wave - 1) + 0.6f * Math.Max(0, loopCount - 1));
            if (isFinalBoss) return baseDmg * 3.1f;
            if (isMiniBoss) return baseDmg * 1.8f;
            return baseDmg;
        }

        public static float HeroAttackInterval(HeroId id)
        {
            switch (id)
            {
                case HeroId.Lyra: return 0.72f;     // Fast arrows
                case HeroId.Garrick: return 1.05f;  // Heavy arcane bolt
                case HeroId.Ignis: return 0.56f;    // Rapid twin blades
                default: return 0.92f;              // Heavy greatsword
            }
        }

        public static bool HeroIsRanged(HeroId id)
        {
            return id == HeroId.Lyra || id == HeroId.Garrick;
        }

        public static float HeroMoveSpeed(HeroId id)
        {
            // Toc do chay cua Hero ngang tam toc do quai de di chuyen tu nhien & chien thuat!
            switch (id)
            {
                case HeroId.Ignis: return 0.078f;   // Nimble shadow assassin
                case HeroId.Lyra: return 0.070f;    // Agile archer
                case HeroId.Garrick: return 0.065f; // Archmage glide
                default: return 0.062f;             // Armored knight
            }
        }

        public static HeroDef GetHero(HeroId id)
        {
            int idx = Math.Max(0, Math.Min(Heroes.Length - 1, (int)id));
            return Heroes[idx];
        }

        // ---------- TIEN TE PREMIUM (GEMS & SHARDS) + SHOP ----------
        public const int InitialGems = 50;
        public const int InitialShards = 10;
        public const int StandardChestGemCost = 100;
        public const int StandardChest5GemCost = 450;
        public const int RoyalChestGemCost = 280;
        public const int RoyalChestPurpleGemCost = 40;
        public const int GachaPityThreshold = 10;
        public const int GoldPouchGemCost = 60;
        public const int ShardBundleGemCost = 80;
        public const int ShardBundleAmount = 25;
        public const int MegaBoostGemCost = 120;
        public const float MegaBoostDuration = 300f;
        public const int HealLivesGemCost = 50;
        public const int HealLivesAmount = 3;
        public const int AdChestBonusGems = 20;
        public const int DailyFreeDia = 50;
        public const int DailyFreePurpleGems = 10;
        public const int StarterPackDia = 500;
        public const int StarterPackPurpleGems = 50;
        public const int TutorialRewardGems = 150;
        public const int TutorialRewardShards = 15;

        // ---------- 6 CO VAT THAP VINH VIEN (SHOP TAB 2 - Max Lv.10 vua du khong out-scale Map 5) ----------
        public const int TowerRelicCount = 6;
        public const int TowerRelicMaxLevel = 10;

        public static readonly TowerRelicDef[] TowerRelics =
        {
            new TowerRelicDef(TowerRelicId.Archer, "CỔ VẬT CUNG THỦ", "Cung & Nỏ (T1, T2, T8)", 80, false,
                lv => "+" + (lv * 3) + "% sát thương & +" + (lv * 2) + "% tốc bắn"),
            new TowerRelicDef(TowerRelicId.Earth, "CỔ VẬT ĐẤT", "Máy Bắn Đá & Golem (T3, T4)", 90, false,
                lv => "+" + (lv * 3) + "% sát thương đá"),
            new TowerRelicDef(TowerRelicId.Fire, "CỔ VẬT LỬA", "Pháp Sư & Cổ Nhân Lửa (T5, T6)", 110, false,
                lv => "+" + (lv * 3) + "% sát thương lan & thiêu đốt"),
            new TowerRelicDef(TowerRelicId.Frost, "CỔ VẬT BĂNG", "Nữ Tu Băng (T7)", 110, false,
                lv => "+" + (lv * 3) + "% sát thương & +" + (lv * 0.12f).ToString("0.00", CultureInfo.InvariantCulture) + "s làm chậm"),
            new TowerRelicDef(TowerRelicId.Storm, "CỔ VẬT BÃO", "Tesla & Tháp Huyền Bí (T9, T10)", 25, true,
                lv => "+" + (lv * 3) + "% sát thương & +" + (lv * 1.0f).ToString("0.0", CultureInfo.InvariantCulture) + "% chí mạng"),
            new TowerRelicDef(TowerRelicId.Crown, "VƯƠNG MIỆN VẬN MAY", "Cả 5 Màn", 100, false,
                lv => "+" + (lv * 5) + "% vàng quái & Trùm"),
        };

        public static TowerRelicDef GetTowerRelic(TowerRelicId id)
        {
            int idx = Math.Max(0, Math.Min(TowerRelics.Length - 1, (int)id));
            return TowerRelics[idx];
        }

        public static int TowerRelicCost(TowerRelicId id, int currentLv)
        {
            TowerRelicDef def = GetTowerRelic(id);
            return (int)Math.Round(def.BaseCost * Math.Pow(1.25, Math.Max(0, currentLv)));
        }

        public static double RelicTowerDamageMult(int tier, int[] relicLevels)
        {
            if (relicLevels == null || relicLevels.Length < TowerRelicCount) return 1.0;
            int lv;
            if (tier == 1 || tier == 2 || tier == 8) lv = relicLevels[(int)TowerRelicId.Archer];
            else if (tier == 3 || tier == 4) lv = relicLevels[(int)TowerRelicId.Earth];
            else if (tier == 5 || tier == 6) lv = relicLevels[(int)TowerRelicId.Fire];
            else if (tier == 7) lv = relicLevels[(int)TowerRelicId.Frost];
            else lv = relicLevels[(int)TowerRelicId.Storm];
            return 1.0 + 0.03 * Math.Max(0, Math.Min(TowerRelicMaxLevel, lv));
        }

        public static float RelicTowerSpeedMult(int tier, int[] relicLevels)
        {
            if (relicLevels == null || relicLevels.Length < TowerRelicCount) return 1f;
            if (tier == 1 || tier == 2 || tier == 8)
                return 1f + 0.02f * Math.Max(0, Math.Min(TowerRelicMaxLevel, relicLevels[(int)TowerRelicId.Archer]));
            return 1f;
        }

        public static float RelicFrostSlowBonus(int[] relicLevels)
        {
            if (relicLevels == null || relicLevels.Length < TowerRelicCount) return 0f;
            return 0.12f * Math.Max(0, Math.Min(TowerRelicMaxLevel, relicLevels[(int)TowerRelicId.Frost]));
        }

        public static float RelicStormCritBonus(int[] relicLevels)
        {
            if (relicLevels == null || relicLevels.Length < TowerRelicCount) return 0f;
            return 0.010f * Math.Max(0, Math.Min(TowerRelicMaxLevel, relicLevels[(int)TowerRelicId.Storm]));
        }

        public static double RelicGoldMult(int[] relicLevels)
        {
            if (relicLevels == null || relicLevels.Length < TowerRelicCount) return 1.0;
            return 1.0 + 0.05 * Math.Max(0, Math.Min(TowerRelicMaxLevel, relicLevels[(int)TowerRelicId.Crown]));
        }

        // ---------- 6 LOAI AN THACH (RUNE) + CUONG HOA (MAX LV.10) + BO 2 (HERO TAB 2) ----------
        public const int RuneTypeCount = 6;
        public const int RuneMaxLevel = 10;
        public const int RuneMaxStars = 6; // Merge 2 cung loai & cung sao: 3* -> 4* -> 5* -> 6* MYTHIC!
        public const int HeroRuneSlotCount = 4; // 4 o gan Rune + 2 o tren khoa (tong 6 o quanh the tuong)
        public const int HeroSkillsPerHero = 3;
        public const int HeroSkinsPerHero = 3;

        public static readonly RuneDef[] RuneDefs =
        {
            new RuneDef(RuneType.Hp,   "RUNE SINH LỰC",  "Máu tối đa",     "",   55f, 22f, "BỘ 2: +15% máu tối đa"),
            new RuneDef(RuneType.Atk,  "RUNE CUỒNG NỘ",      "Tấn công",     "",    5f,  2.8f,"BỘ 2: +12% tấn công"),
            new RuneDef(RuneType.Def,  "RUNE PHÒNG THỦ",     "Phòng thủ",    "",   12f,  6f,  "BỘ 2: +18% phòng thủ"),
            new RuneDef(RuneType.Spd,  "RUNE TỐC ĐỘ",     "Tốc bắn",  "%",   4f,  2.0f,"BỘ 2: +8% tốc bắn tháp"),
            new RuneDef(RuneType.Crit, "RUNE CHÍNH XÁC", "Chí mạng",  "%",   3f,  1.5f,"BỘ 2: +15% sát thương chí mạng"),
            new RuneDef(RuneType.Cdr,  "RUNE TRÍ TUỆ",    "Hồi chiêu",   "%",   3f,  1.5f,"BỘ 2: -8% hồi chiêu kỹ năng"),
        };

        public static RuneDef GetRuneDef(RuneType t)
        {
            int idx = Math.Max(0, Math.Min(RuneDefs.Length - 1, (int)t));
            return RuneDefs[idx];
        }

        public static float RuneStatValue(int type, int level, int stars)
        {
            RuneDef def = GetRuneDef((RuneType)type);
            int lv = Math.Max(1, Math.Min(RuneMaxLevel, level));
            float starMul = 0.66f + 0.10f * Math.Max(1, Math.Min(RuneMaxStars, stars)); // 3*=0.96, 4*=1.06, 5*=1.16, 6*=1.26
            return (float)Math.Round((def.BaseVal + (lv - 1) * def.PerLv) * starMul, 1);
        }

        public static int RuneEnhanceDiaCost(int level) { return 25 + Math.Max(1, level) * 8; }
        public static int RuneEnhanceGemCost(int level) { return 3 + Math.Max(1, level); }
        public static int RuneEnhanceSuccessRate(int level) { return Math.Max(30, 96 - Math.Max(1, level) * 6); }
        public static int RuneMergeDiaCost(int currentStars) { return currentStars <= 3 ? 80 : (currentStars == 4 ? 160 : 300); }
        public static int RuneMergeGemCost(int currentStars) { return currentStars <= 3 ? 12 : (currentStars == 4 ? 24 : 45); }
        public static int HeroSkillUpgradeCost(int skillLv) { return 10 + Math.Max(1, skillLv) * 6; }

        // ---------- 3 SKILLS / HERO (0 = LOCKED, 1..3 = UPGRADED; 9 PTS TOTAL AT HERO LV.9!) ----------
        public static readonly HeroSkillDef[][] HeroSkills =
        {
            // 0: ALDRIC (Royal Knight)
            new[]
            {
                new HeroSkillDef("NHẢY GIÁNG THÁNH", "KỸ NĂNG CHỦ ĐỘNG", 1, 3, lv => lv <= 0 ? "KHÓA: Dùng 1 điểm để mở Nhảy Giáng Thánh (sát thương lan + choáng)." : ("Chạy tới tầm nhảy rồi đập giáo: " + (320 + 75 * (lv - 1)) + "% ATK lan + CHOÁNG " + (2.2 + 0.6 * (lv - 1)).ToString("0.0", CultureInfo.InvariantCulture) + "s.")),
                new HeroSkillDef("QUÂN LỆNH NHÀ VUA", "KỸ NĂNG NỘI TẠI", 1, 3, lv => lv <= 0 ? "KHÓA: Dùng 1 điểm để tăng sát thương mọi tháp (+5%/10%/15%)." : ("Tăng vĩnh viễn sát thương mọi tháp +" + (lv * 5) + "%.")),
                new HeroSkillDef("KHIÊN VÀNG", "KỸ NĂNG NỘI TẠI", 1, 3, lv => lv <= 0 ? "KHÓA: Dùng 1 điểm để tăng sát thương đòn đánh & vàng Trùm." : ("+" + (lv * 18) + "% sát thương đòn đánh & +" + (lv * 8) + "% vàng Trùm.")),
            },
            // 1: SYLVA (Elven Archer)
            new[]
            {
                new HeroSkillDef("TÊN BĂNG GIÁ", "KỸ NĂNG CHỦ ĐỘNG", 1, 3, lv => lv <= 0 ? "KHÓA: Dùng 1 điểm để mở Tên Băng Giá (đóng băng diện rộng)." : ("Bắn tên băng tới bất kỳ đâu: " + (260 + 65 * (lv - 1)) + "% ATK lan + ĐÓNG BĂNG " + (2.4 + 0.7 * (lv - 1)).ToString("0.0", CultureInfo.InvariantCulture) + "s.")),
                new HeroSkillDef("MẪT ĐẠI BÀNG", "KỸ NĂNG NỘI TẠI", 1, 3, lv => lv <= 0 ? "KHÓA: Dùng 1 điểm để tăng chí mạng (+5%/10%/15%) & sát thương lên quái bị chậm." : ("+" + (lv * 5) + "% chí mạng & +" + (lv * 10) + "% sát thương lên quái bị chậm.")),
                new HeroSkillDef("LOẠT TÊN ĐÔI", "KỸ NĂNG NỘI TẠI", 1, 3, lv => lv <= 0 ? "KHÓA: Dùng 1 điểm để tăng tốc bắn & giảm hồi chiêu." : ("+" + (lv * 15) + "% tốc độ bắn tên & -" + (lv * 5) + "% hồi chiêu kỹ năng.")),
            },
            // 2: AELIN (High Archmage)
            new[]
            {
                new HeroSkillDef("TRỤ SÁNG THIÊN GIỚI", "KỸ NĂNG CHỦ ĐỘNG", 1, 3, lv => lv <= 0 ? "KHÓA: Dùng 1 điểm để mở Trụ Sáng (làm chậm + sát thương theo thời gian)." : ("Triệu hồi trụ sáng " + (4.5 + 1.0 * (lv - 1)).ToString("0.0", CultureInfo.InvariantCulture) + "s: làm chậm 55% + " + (80 + 20 * (lv - 1)) + "% ATK mỗi nhịp.")),
                new HeroSkillDef("TRÍ TUỆ VÀNG", "KỸ NĂNG NỘI TẠI", 1, 3, lv => lv <= 0 ? "KHÓA: Dùng 1 điểm để tăng vàng quái & Trùm (+8%/16%/24%)." : ("Tăng vàng rơi từ quái & Trùm +" + (lv * 8) + "%.")),
                new HeroSkillDef("SÓNG RUNE", "KỸ NĂNG NỘI TẠI", 1, 3, lv => lv <= 0 ? "KHÓA: Dùng 1 điểm để tăng sát thương phép & tháp." : ("+" + (lv * 18) + "% sát thương phép & +" + (lv * 4) + "% sát thương tháp.")),
            },
            // 3: VEXIA (Shadow Assassin)
            new[]
            {
                new HeroSkillDef("CUỒNG NỘ BÓNG ĐÊM", "KỸ NĂNG CHỦ ĐỘNG", 1, 3, lv => lv <= 0 ? "KHÓA: Dùng 1 điểm để mở Cuồng Nộ Bóng Đêm (tăng mọi chỉ số)." : ("Lao tới mục tiêu, bùng nổ CUỒNG NỘ " + (5.0 + 1.2 * (lv - 1)).ToString("0.0", CultureInfo.InvariantCulture) + "s: bất tử, +60% tấn công, +50% tốc độ, +35% chí mạng!")),
                new HeroSkillDef("DẤU ẤN SÁT THỦ", "KỸ NĂNG NỘI TẠI", 1, 3, lv => lv <= 0 ? "KHÓA: Dùng 1 điểm để tăng sát thương tháp & Trùm Đợt 10." : ("+" + (lv * 5) + "% sát thương tháp & +" + (lv * 10) + "% sát thương Trùm.")),
                new HeroSkillDef("LƯỠI ĐAO CHẾT NGƯỜI", "KỸ NĂNG NỘI TẠI", 1, 3, lv => lv <= 0 ? "KHÓA: Dùng 1 điểm để tăng sát thương đòn chém & chí mạng." : ("+" + (lv * 20) + "% sát thương đòn chém & +" + (lv * 12) + "% sát thương chí mạng.")),
            },
        };

        // ---------- 3 HERO SKINS / HERO (HERO TAB 3) ----------
        public static readonly HeroSkinDef[][] HeroSkins =
        {
            // 0: Aldric (Royal Knight)
            new[]
            {
                new HeroSkinDef("Hiệp Sĩ Hoàng Gia", "Mặc định", 0, 0f, 0f, 0f, 0f, 0f, 1.00f, 1.00f, 1.00f),
                new HeroSkinDef("Thánh Kỵ Sĩ Mặt Trời", "+8% sát thương & +5% vàng", 350, 0.08f, 0.05f, 0f, 0f, 0f, 1.00f, 0.92f, 0.58f),
                new HeroSkinDef("Hiệp Sĩ Hắc Diện", "+10% chí mạng & +12% Trùm", 480, 0.05f, 0f, 0.10f, 0f, 0.12f, 0.72f, 0.64f, 0.96f),
            },
            // 1: Sylva (Elven Archer)
            new[]
            {
                new HeroSkinDef("Xạ Thủ Băng", "Mặc định", 0, 0f, 0f, 0f, 0f, 0f, 1.00f, 1.00f, 1.00f),
                new HeroSkinDef("Nữ Thợ Săn Đỏ", "+10% sát thương đòn đánh", 350, 0.10f, 0f, 0.04f, 0f, 0f, 1.00f, 0.70f, 0.80f),
                new HeroSkinDef("Xạ Thủ Ngọc Lục", "-10% hồi chiêu", 480, 0.06f, 0f, 0f, 0.10f, 0f, 0.64f, 1.00f, 0.78f),
            },
            // 2: Aelin (High Archmage)
            new[]
            {
                new HeroSkinDef("Đại Pháp Sư Ngọc Lục", "Mặc định", 0, 0f, 0f, 0f, 0f, 0f, 1.00f, 1.00f, 1.00f),
                new HeroSkinDef("Tiên Tri Mặt Trời", "+12% vàng & +6% sát thương", 350, 0.06f, 0.12f, 0f, 0f, 0f, 1.00f, 0.86f, 0.56f),
                new HeroSkinDef("Hiền Giả Tinh Tú", "+10% sát thương & -8% hồi chiêu", 480, 0.10f, 0.05f, 0f, 0.08f, 0f, 0.66f, 0.86f, 1.00f),
            },
            // 3: Vexia (Shadow Assassin)
            new[]
            {
                new HeroSkinDef("Kiếm Đêm", "Mặc định", 0, 0f, 0f, 0f, 0f, 0f, 1.00f, 1.00f, 1.00f),
                new HeroSkinDef("Thợ Săn Băng", "+12% sát thương đòn đánh", 420, 0.12f, 0f, 0.05f, 0f, 0f, 0.64f, 0.90f, 1.00f),
                new HeroSkinDef("Tử Thần Máu", "+18% sát thương Trùm & +6% chí mạng", 550, 0.08f, 0f, 0.06f, 0f, 0.18f, 1.00f, 0.58f, 0.68f),
            },
        };

        public static HeroSkinDef GetHeroSkinDef(HeroId h, int skinIdx)
        {
            int hi = Math.Max(0, Math.Min(HeroSkins.Length - 1, (int)h));
            int si = Math.Max(0, Math.Min(HeroSkins[hi].Length - 1, skinIdx));
            return HeroSkins[hi][si];
        }

        public static HeroBaseStats GetHeroBaseStats(HeroId h, int heroLevel)
        {
            int lv = Math.Max(1, Math.Min(HeroMaxLevel, heroLevel)) - 1;
            switch (h)
            {
                case HeroId.Lyra: // Sylva (Elven Archer): danh nhanh 0.72s, 20 -> 60 ATK goc
                    return new HeroBaseStats { Hp = 460 + lv * 30, Atk = 20 + lv * 5.0f, Def = 28 + lv * 3, Res = 60 + lv * 5, Spd = 1.15f, Rng = 4.5f, Crit = 14 + lv * 0.8f, CritDmg = 165, Regen = 14 + lv, Cdr = 5 };
                case HeroId.Garrick: // Aelin (High Archmage): phep manh 1.05s, 26 -> 78 ATK goc
                    return new HeroBaseStats { Hp = 520 + lv * 34, Atk = 26 + lv * 6.5f, Def = 36 + lv * 3, Res = 75 + lv * 6, Spd = 0.92f, Rng = 3.8f, Crit = 10 + lv * 0.5f, CritDmg = 155, Regen = 18 + lv * 1.5f, Cdr = 4 };
                case HeroId.Ignis: // Vexia (Shadow Assassin): song dao cuc nhanh 0.56s, 22 -> 66 ATK goc
                    return new HeroBaseStats { Hp = 580 + lv * 38, Atk = 22 + lv * 5.5f, Def = 42 + lv * 4, Res = 54 + lv * 4, Spd = 1.08f, Rng = 2.2f, Crit = 18 + lv * 0.9f, CritDmg = 175, Regen = 16 + lv, Cdr = 4 };
                default: // Aldric (Royal Knight): trau bo 0.92s, 24 -> 72 ATK goc
                    return new HeroBaseStats { Hp = 760 + lv * 55, Atk = 24 + lv * 6.0f, Def = 65 + lv * 5, Res = 44 + lv * 3, Spd = 1.00f, Rng = 2.4f, Crit = 12 + lv * 0.6f, CritDmg = 155, Regen = 24 + lv * 2.0f, Cdr = 0 };
            }
        }

        public static int HeroLevelUpShardCost(int heroLevel)
        {
            int[] costs = { 10, 20, 35, 55, 80, 110, 150, 200 };
            int idx = Math.Max(0, Math.Min(costs.Length - 1, heroLevel - 1));
            return costs[idx];
        }

        public static int GearUpgradeShardCost(int rarity, int gearLevel)
        {
            int r = Math.Max(1, rarity);
            return (3 + r * 2) + 3 * Math.Max(0, gearLevel);
        }

        public static int GearDismantleShards(int rarity)
        {
            switch (rarity)
            {
                case 1: return 6;
                case 2: return 15;
                case 3: return 35;
                case 4: return 80;
                default: return 4;
            }
        }

        static double RarityScale(int rarity)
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

        public static string GearRarityName(int rarity)
        {
            switch (rarity)
            {
                case 1: return "THƯỜNG";
                case 2: return "HIẾM";
                case 3: return "SỬ THI";
                case 4: return "HUYỀN THOẠI";
                default: return "TRỐNG";
            }
        }

        public static string GearSlotName(GearSlot slot)
        {
            switch (slot)
            {
                case GearSlot.Weapon: return "VŨ KHÍ";
                case GearSlot.Armor: return "GIÁP";
                case GearSlot.Banner: return "CỜ";
                case GearSlot.Ring: return "NHẪN";
                default: return "TRANG BỊ";
            }
        }

        public static string GearItemTitle(GearSlot slot, int rarity)
        {
            if (rarity <= 0) return "Chưa có " + GearSlotName(slot);
            switch (slot)
            {
                case GearSlot.Weapon:
                    return rarity == 1 ? "Kiếm Sắt" : (rarity == 2 ? "Giáo Hiệp Sĩ" : (rarity == 3 ? "Đại Kiếm Lửa Mặt Trời" : "Excalibur Diệt Rồng"));
                case GearSlot.Armor:
                    return rarity == 1 ? "Áo Da" : (rarity == 2 ? "Giáp Thép" : (rarity == 3 ? "Giáp Hộ Thuẫn" : "Giáp Titan Vương Miện"));
                case GearSlot.Banner:
                    return rarity == 1 ? "Cờ Vải" : (rarity == 2 ? "Cờ Hội" : (rarity == 3 ? "Chiến Kỳ Hoàng Gia" : "Huy Hiệu Quân Vương"));
                case GearSlot.Ring:
                    return rarity == 1 ? "Nhẫn Đồng" : (rarity == 2 ? "Nhẫn Ruby" : (rarity == 3 ? "Ấn Huyền Bí" : "Vầng Hào Quang Hoàng Đế"));
                default:
                    return "Cổ vật";
            }
        }

        public static double HeroArmyDamageMult(HeroId hero, int heroLevel, int weaponRarity, int weaponLv)
        {
            int lv = Math.Max(1, Math.Min(HeroMaxLevel, heroLevel));
            double passive = 1.0 + 0.015 * (lv - 1);
            if (hero == HeroId.Aldric) passive = 1.04 + 0.02 * (lv - 1);
            else if (hero == HeroId.Ignis) passive = 1.05 + 0.02 * (lv - 1);
            double gearBonus = weaponRarity > 0 ? Math.Min(0.15, 0.03 * weaponRarity) : 0.0;
            return Math.Min(1.30, passive + gearBonus);
        }

        public static double HeroGoldMult(HeroId hero, int heroLevel, int bannerRarity, int bannerLv)
        {
            int lv = Math.Max(1, Math.Min(HeroMaxLevel, heroLevel));
            double passive = hero == HeroId.Garrick ? (1.10 + 0.04 * (lv - 1)) : 1.0;
            double gearBonus = bannerRarity > 0 ? Math.Min(0.15, 0.03 * bannerRarity) : 0.0;
            return Math.Min(1.55, passive + gearBonus);
        }

        public static float HeroCritBonus(HeroId hero, int heroLevel, int ringRarity, int ringLv)
        {
            int lv = Math.Max(1, Math.Min(HeroMaxLevel, heroLevel));
            double passive = hero == HeroId.Lyra ? Math.Min(0.18, 0.05 + 0.015 * (lv - 1)) : 0.0;
            double gear = ringRarity > 0 ? Math.Min(0.08, 0.02 * ringRarity) : 0.0;
            return (float)Math.Min(0.28, passive + gear);
        }

        public static double HeroPhaseDamageMult(HeroId hero, int heroLevel, int ringRarity, int ringLv)
        {
            return 1.0;
        }

        public static double HeroBossDamageMult(HeroId hero, int heroLevel)
        {
            int lv = Math.Max(1, Math.Min(HeroMaxLevel, heroLevel));
            return hero == HeroId.Ignis ? (1.06 + 0.02 * (lv - 1)) : 1.0;
        }

        public static float HeroSkillCooldown(HeroId hero, int armorRarity, int armorLv)
        {
            float baseCd = GetHero(hero).BaseCooldown;
            double cut = armorRarity > 0 ? Math.Min(2.5, 0.6 * armorRarity) : 0.0;
            return (float)Math.Max(9.0, baseCd - cut);
        }

        /// <summary>Sat thuong Skill chu dong tinh truc tiep tu ATK cua Hero (nam gon hang CHUC -> TRAM, khong phu thuoc TotalDps!).</summary>
        public static BigInteger HeroSkillDamage(HeroId hero, BigInteger heroAtk, int heroLevel, int armorRarity, int armorLv)
        {
            double atk = Math.Max(18.0, (double)heroAtk);
            double mul = hero == HeroId.Aldric ? 3.2 : (hero == HeroId.Lyra ? 2.6 : 2.8);
            BigInteger dmg = NumberFormat.FromDouble(Math.Round(atk * mul));
            return dmg < 40 ? new BigInteger(40) : dmg;
        }

        public static string GearStatSummary(GearSlot slot, int rarity, int gearLv, HeroId hero = HeroId.Aldric)
        {
            if (rarity <= 0) return "Mở Rương ở CỬA HÀNG để trang bị!";
            switch (slot)
            {
                case GearSlot.Weapon:
                    int pctW = (int)Math.Round(RarityScale(rarity) * (0.12 + 0.04 * Math.Max(0, gearLv)) * 100.0);
                    return "+" + pctW + "% sát thương Tháp & Lính";
                case GearSlot.Armor:
                    int pctA = (int)Math.Round(RarityScale(rarity) * (0.18 + 0.05 * Math.Max(0, gearLv)) * 100.0);
                    float cd = HeroSkillCooldown(hero, rarity, gearLv);
                    return "+" + pctA + "% sát thương Kỹ năng  |  Hồi " + cd.ToString("0.0", CultureInfo.InvariantCulture) + "s";
                case GearSlot.Banner:
                    int pctB = (int)Math.Round(RarityScale(rarity) * (0.10 + 0.035 * Math.Max(0, gearLv)) * 100.0);
                    return "+" + pctB + "% vàng từ quái & công thành";
                case GearSlot.Ring:
                    int crit = (int)Math.Round(RarityScale(rarity) * (0.015 + 0.004 * Math.Max(0, gearLv)) * 100.0);
                    int phase = (int)Math.Round(RarityScale(rarity) * (0.08 + 0.03 * Math.Max(0, gearLv)) * 100.0);
                    return "+" + crit + "% chí mạng  |  +" + phase + "% sát thương Đợt/Thành";
                default:
                    return "";
            }
        }

        public static int BossFirstClearGems(int stage, int chapter)
        {
            return 15 + Math.Max(1, stage) * 10 + Math.Max(0, chapter - 1) * 10;
        }

        public static int BossFirstClearShards(int stage, int chapter)
        {
            return 3 + Math.Max(1, stage) * 2 + Math.Max(0, chapter - 1) * 2;
        }

        /// <summary>Cot truyen hoan chinh 4 Chuong (8 man Thu + Cong) va ket chien dich mo Endless Mode (Stage 9).</summary>
        public static readonly StoryBeat[] StoryBeats =
        {
            new StoryBeat(1, "CHƯƠNG 1 - BIÊN GIỚI ĐỒNG XANH", "CHỈ HUY ALDRIC",
                "Bầy quái đã phá cổng đồng cỏ! Ghép hai tháp giống nhau để mạnh hơn, giữ vững tường thành và để ta xả Kỹ năng!",
                30, 5),
            new StoryBeat(2, "CHƯƠNG 1 - TIẾN QUÂN", "CHỈ HUY ALDRIC",
                "Đợt đầu của chúng đã bị phá vỡ! Tháp giờ thành Doanh trại. Hãy dẫn quân lên phía bắc và đập tan đồn Goblin!",
                40, 8),
            new StoryBeat(3, "CHƯƠNG 2 - THAO NGUYÊN NẮNG LỬA", "CHỈ HUY ALDRIC",
                "Ta đã vào vùng đất nắng cháy. Ô Năng Lượng cổ đại đang sáng dưới chân - kéo tháp mạnh nhất vào ô sáng để bắn nhanh x2!",
                50, 10),
            new StoryBeat(4, "CHƯƠNG 2 - CÔNG THÀNH CÁT", "CHỈ HUY ALDRIC",
                "Quân cướp sa mạc lùi về thành đá cát. Đặt doanh trại mạnh nhất lên Ô Năng Lượng và ồ ạt đánh cổng!",
                60, 12),
            new StoryBeat(5, "CHƯƠNG 3 - ĐÈO BĂNG GIÁ", "CHỈ HUY ALDRIC",
                "Bão tuyết phương Bắc đang đóng băng tháp của ta! Chạm vào ô băng để phá ngay và nhận +30% tốc độ tức thì!",
                70, 15),
            new StoryBeat(6, "CHƯƠNG 3 - CÔNG THÀNH BĂNG", "CHỈ HUY ALDRIC",
                "Chỉ còn Thành Băng chặn đường tới miệng núi lửa. Phá băng thật nhanh và cho kỵ sĩ xung phong qua tuyết!",
                80, 18),
            new StoryBeat(7, "CHƯƠNG 4 - MIỆNG NÚI LỬA", "CHỈ HUY ALDRIC",
                "Thành Dung Nham! Bắn nhanh làm nòng nóng lên: 60-99% nhiệt tăng +20% sát thương, nhưng quá nhiệt sẽ bắn chậm. Chạm tháp nóng để tưới nước!",
                100, 22),
            new StoryBeat(8, "CHƯƠNG 4 - TRẬN CUỐI TRO TÀN", "CHỈ HUY ALDRIC",
                "Đây là thành trì cuối cùng của Chúa Tể Bóng Tối! Triển khai Kỵ sĩ Rồng mạnh nhất, xả Kỹ năng và giành lại vương quốc!",
                120, 25),
            new StoryBeat(9, "CHIẾN THẮNG - VÔ TẬN!", "CHỈ HUY ALDRIC",
                "Thành Bóng Tối đã sụp đổ! Bình yên trở lại, nhưng các khe nứt sâu hơn đang mở ra. Vào CHẾ ĐỘ VÔ TẬN (Ch.5+) nơi Nắng, Băng và Lửa cùng đổ bộ!",
                250, 50),
        };

        public static StoryBeat GetStoryBeat(int stageId)
        {
            for (int i = 0; i < StoryBeats.Length; i++)
            {
                if (StoryBeats[i].StageId == stageId) return StoryBeats[i];
            }
            return null;
        }

        // ---------- 5 BAN DO FULL-SCREEN BAM SAT 10 ANH MAU (DUONG DAI RA NGOAI MAP + 8 O SACH DEP KHONG DE DUONG!) ----------
        public static readonly MapDef[] Maps =
        {
            // MAP 1: DONG CO XANH (Anh 1+2):
            // - Ca 2 cua quai keo DAI RA HAN NGOAI MEP MAP (y=1.06 va x=1.06) de duong di dai & quai buoc tu ngoai vao!
            new MapDef(1, "ĐỒNG XANH",
                new[]
                {
                    new[] { new[] { 0.72f, 1.06f }, new[] { 0.71f, 0.82f }, new[] { 0.50f, 0.74f }, new[] { 0.33f, 0.66f }, new[] { 0.36f, 0.50f }, new[] { 0.24f, 0.38f }, new[] { 0.06f, 0.36f } },
                    new[] { new[] { 1.06f, 0.22f }, new[] { 0.80f, 0.26f }, new[] { 0.60f, 0.26f }, new[] { 0.52f, 0.42f }, new[] { 0.36f, 0.50f }, new[] { 0.24f, 0.38f }, new[] { 0.06f, 0.36f } },
                },
                new[] { new[] { 0.06f, 0.36f } },
                new[] { 0.16f, 0.37f },
                new[]
                {
                    // Map 1: 6 o dat thap chia deu 2 ben khuc cua
                    new[] { 0.23f, 0.64f }, new[] { 0.45f, 0.61f }, new[] { 0.62f, 0.63f },
                    new[] { 0.44f, 0.36f }, new[] { 0.27f, 0.24f }, new[] { 0.54f, 0.17f },
                }),

            // MAP 2: DONG CO VANG (Anh 3+4):
            // - 3 nhanh keo dai ra han ngoai map (-0.06 / 1.06) -> hoi tu muot ve Vong Vuong Mien ben PHAI!
            new MapDef(2, "THẢO NGUYÊN VÀNG",
                new[]
                {
                    new[] { new[] { 0.31f, 1.06f }, new[] { 0.36f, 0.82f }, new[] { 0.54f, 0.76f }, new[] { 0.63f, 0.62f }, new[] { 0.78f, 0.58f }, new[] { 0.94f, 0.56f } },
                    new[] { new[] { -0.06f, 0.70f }, new[] { 0.24f, 0.62f }, new[] { 0.42f, 0.54f }, new[] { 0.63f, 0.62f }, new[] { 0.78f, 0.58f }, new[] { 0.94f, 0.56f } },
                    new[] { new[] { 0.45f, -0.06f }, new[] { 0.48f, 0.28f }, new[] { 0.42f, 0.54f }, new[] { 0.63f, 0.62f }, new[] { 0.78f, 0.58f }, new[] { 0.94f, 0.56f } },
                },
                new[] { new[] { 0.94f, 0.56f } },
                new[] { 0.83f, 0.57f },
                new[]
                {
                    // Map 2: 7 o dat thap
                    new[] { 0.25f, 0.77f }, new[] { 0.35f, 0.68f }, new[] { 0.20f, 0.47f }, new[] { 0.34f, 0.40f },
                    new[] { 0.59f, 0.43f }, new[] { 0.74f, 0.44f }, new[] { 0.70f, 0.72f },
                }),

            // MAP 3: THUNG LUNG TUYET (Anh 5+6):
            // - CHI 2 DUONG DI CHUAN ANH MAU:
            //   + Duong 1: tu ben Trai (-0.06, 0.34) vong len gan chan day vach nui bang -> uon ve Vong Vuong Mien ben Phai (0.94, 0.62)
            //   + Duong 2: tu ben Duoi (0.36, -0.06) uon chu S mem -> nhap ve Vong Vuong Mien ben Phai!
            new MapDef(3, "THUNG LŨNG BĂNG",
                new[]
                {
                    new[] { new[] { -0.06f, 0.34f }, new[] { 0.14f, 0.52f }, new[] { 0.34f, 0.61f }, new[] { 0.54f, 0.53f }, new[] { 0.74f, 0.62f }, new[] { 0.94f, 0.62f } },
                    new[] { new[] { 0.36f, -0.06f }, new[] { 0.44f, 0.22f }, new[] { 0.62f, 0.28f }, new[] { 0.72f, 0.44f }, new[] { 0.84f, 0.56f }, new[] { 0.94f, 0.62f } },
                },
                new[] { new[] { 0.94f, 0.62f } },
                new[] { 0.84f, 0.62f },
                new[]
                {
                    // Map 3: 8 o dat thap
                    new[] { 0.18f, 0.38f }, new[] { 0.33f, 0.46f }, new[] { 0.54f, 0.67f }, new[] { 0.74f, 0.75f },
                    new[] { 0.30f, 0.22f }, new[] { 0.56f, 0.41f }, new[] { 0.79f, 0.34f }, new[] { 0.62f, 0.16f },
                }),

            // MAP 4: RUNG BONG DEM (Anh 7+8):
            // - 3 nhanh keo dai ra han ngoai map (-0.06) -> hoi tu len Vong Vuong Mien TREN-GIUA!
            new MapDef(4, "RỪNG BÓNG TỐI",
                new[]
                {
                    new[] { new[] { -0.06f, 0.34f }, new[] { 0.24f, 0.58f }, new[] { 0.44f, 0.66f }, new[] { 0.50f, 0.78f }, new[] { 0.50f, 0.91f } },
                    new[] { new[] { 0.50f, -0.06f }, new[] { 0.55f, 0.28f }, new[] { 0.47f, 0.52f }, new[] { 0.50f, 0.78f }, new[] { 0.50f, 0.91f } },
                    new[] { new[] { 0.76f, -0.06f }, new[] { 0.80f, 0.34f }, new[] { 0.74f, 0.56f }, new[] { 0.54f, 0.62f }, new[] { 0.50f, 0.78f }, new[] { 0.50f, 0.91f } },
                },
                new[] { new[] { 0.50f, 0.91f } },
                new[] { 0.50f, 0.80f },
                new[]
                {
                    // Map 4: 9 o dat thap
                    new[] { 0.24f, 0.72f }, new[] { 0.36f, 0.49f }, new[] { 0.62f, 0.73f }, new[] { 0.64f, 0.46f },
                    new[] { 0.35f, 0.31f }, new[] { 0.66f, 0.27f }, new[] { 0.88f, 0.47f }, new[] { 0.38f, 0.78f },
                    new[] { 0.86f, 0.22f },
                }),

            // MAP 5: PHAO DAI NUI DUNG NHAM (Anh 9+10):
            // - Ca 2 con duong chay THANG DUNG ra dung chinh giua 2 Cong Phao Dai (x=0.23 & x=0.67, y=0.96->0.80) roi uon chu S dai!
            new MapDef(5, "NÚI LỬA",
                new[]
                {
                    new[] { new[] { 0.23f, 0.96f }, new[] { 0.23f, 0.80f }, new[] { 0.21f, 0.70f }, new[] { 0.14f, 0.62f }, new[] { 0.34f, 0.54f }, new[] { 0.35f, 0.40f }, new[] { 0.16f, 0.30f }, new[] { 0.22f, 0.16f }, new[] { 0.35f, 0.10f } },
                    new[] { new[] { 0.67f, 0.96f }, new[] { 0.67f, 0.80f }, new[] { 0.69f, 0.70f }, new[] { 0.82f, 0.64f }, new[] { 0.64f, 0.56f }, new[] { 0.62f, 0.42f }, new[] { 0.73f, 0.26f }, new[] { 0.85f, 0.36f }, new[] { 0.94f, 0.44f } },
                },
                new[] { new[] { 0.35f, 0.10f }, new[] { 0.94f, 0.44f } },
                new[] { 0.49f, 0.54f },
                new[]
                {
                    // Map 5: 10 o dat thap
                    new[] { 0.32f, 0.68f }, new[] { 0.49f, 0.62f }, new[] { 0.83f, 0.52f }, new[] { 0.21f, 0.45f },
                    new[] { 0.33f, 0.23f }, new[] { 0.74f, 0.42f }, new[] { 0.49f, 0.48f }, new[] { 0.85f, 0.22f },
                    new[] { 0.11f, 0.72f }, new[] { 0.80f, 0.76f },
                }),
        };

        /// <summary>Noi suy duong cong muot Catmull-Rom Spline giua cac waypoint (dung chung cho ca Ve Map & Quai di!).</summary>
        public static void SampleSmoothPath(float[][] pts, int samplesPerSegment, out float[] outX, out float[] outY)
        {
            if (pts == null || pts.Length == 0)
            {
                outX = new[] { 0.5f }; outY = new[] { 0.5f }; return;
            }
            if (pts.Length == 1)
            {
                outX = new[] { pts[0][0] }; outY = new[] { pts[0][1] }; return;
            }
            int segs = pts.Length - 1;
            int total = segs * samplesPerSegment + 1;
            outX = new float[total];
            outY = new float[total];
            int idx = 0;
            for (int i = 0; i < segs; i++)
            {
                float[] p0 = pts[Math.Max(0, i - 1)];
                float[] p1 = pts[i];
                float[] p2 = pts[i + 1];
                float[] p3 = pts[Math.Min(pts.Length - 1, i + 2)];
                int steps = (i == segs - 1) ? samplesPerSegment : samplesPerSegment - 1;
                for (int s = 0; s <= steps; s++)
                {
                    float t = s / (float)samplesPerSegment;
                    float t2 = t * t;
                    float t3 = t2 * t;
                    outX[idx] = 0.5f * ((2f * p1[0]) + (-p0[0] + p2[0]) * t + (2f * p0[0] - 5f * p1[0] + 4f * p2[0] - p3[0]) * t2 + (-p0[0] + 3f * p1[0] - 3f * p2[0] + p3[0]) * t3);
                    outY[idx] = 0.5f * ((2f * p1[1]) + (-p0[1] + p2[1]) * t + (2f * p0[1] - 5f * p1[1] + 4f * p2[1] - p3[1]) * t2 + (-p0[1] + 3f * p1[1] - 3f * p2[1] + p3[1]) * t3);
                    idx++;
                }
            }
        }

        public static MapDef GetMapDef(int mapId)
        {
            int idx = Math.Max(0, Math.Min(Maps.Length - 1, mapId - 1));
            return Maps[idx];
        }

        /// <summary>Tinh toa do chuan hoa (0..1, 0..1) cua 1 diem tren duong cong Catmull-Rom theo tien do t (0..1).</summary>
        public static void EvaluateMapPath(float[][] pts, float t, out float outX, out float outY)
        {
            if (pts == null || pts.Length == 0) { outX = 0.5f; outY = 0.5f; return; }
            if (pts.Length == 1) { outX = pts[0][0]; outY = pts[0][1]; return; }
            if (t < 0f) t = 0f; else if (t > 1f) t = 1f;

            float[] sx, sy;
            SampleSmoothPath(pts, 12, out sx, out sy);
            int n = sx != null ? sx.Length : 0;
            if (n <= 1) { outX = pts[0][0]; outY = pts[0][1]; return; }

            float totalLen = 0f;
            for (int i = 0; i < n - 1; i++)
            {
                float dx = sx[i + 1] - sx[i];
                float dy = sy[i + 1] - sy[i];
                totalLen += (float)Math.Sqrt(dx * dx + dy * dy);
            }
            if (totalLen <= 0.0001f) { outX = sx[0]; outY = sy[0]; return; }

            float target = t * totalLen;
            float acc = 0f;
            for (int i = 0; i < n - 1; i++)
            {
                float dx = sx[i + 1] - sx[i];
                float dy = sy[i + 1] - sy[i];
                float seg = (float)Math.Sqrt(dx * dx + dy * dy);
                if (acc + seg >= target || i == n - 2)
                {
                    float localT = seg > 0.0001f ? Math.Max(0f, Math.Min(1f, (target - acc) / seg)) : 0f;
                    outX = sx[i] + dx * localT;
                    outY = sy[i] + dy * localT;
                    return;
                }
                acc += seg;
            }
            outX = sx[n - 1];
            outY = sy[n - 1];
        }

        /// <summary>Do lech ngang moi lan duong (-1: lan trai, 0: giua, +1: lan phai) theo phap tuyen duong cong.</summary>
        public const float RoadLaneOffset = 0.0155f;

        /// <summary>Tinh toa do chuan hoa (0..1, 0..1) cua quai tren 1 trong 3 lan duong (-1, 0, +1) vuong goc voi tiep tuyen duong cong.</summary>
        public static void EvaluateMapPathLane(float[][] pts, float t, float lane, float aspect, out float outX, out float outY)
        {
            EvaluateMapPath(pts, t, out outX, out outY);
            if (Math.Abs(lane) < 0.0001f || pts == null || pts.Length < 2) return;

            float asp = aspect > 0.2f ? aspect : (9f / 16f);
            float t0 = t - 0.012f; if (t0 < 0f) t0 = 0f;
            float t1 = t + 0.012f; if (t1 > 1f) t1 = 1f;
            float ax, ay, bx, by;
            EvaluateMapPath(pts, t0, out ax, out ay);
            EvaluateMapPath(pts, t1, out bx, out by);

            float dx = bx - ax;
            float dy = (by - ay) * asp;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (len <= 0.00001f) return;

            // Vector phap tuyen vuong goc duong di trong khong gian ty le chuan 16:9
            float nx = -dy / len;
            float ny = dx / len;
            float off = lane * RoadLaneOffset;
            outX += nx * off;
            outY += (ny / asp) * off;
        }

        // ---------- 10 WAVE CO DINH MOI MAP (DO KHO & SO QUAI DAT TRUOC!) ----------
        public static readonly WaveDef[] FixedWaves =
        {
            new WaveDef(1,  6,  1.45f, 0, 0),
            new WaveDef(2,  8,  1.30f, 0, 1),
            new WaveDef(3,  10, 1.15f, 1, 2),
            new WaveDef(4,  11, 1.10f, 0, 3),
            new WaveDef(5,  10, 1.05f, 2, 3, hasMiniBoss: true),
            new WaveDef(6,  13, 0.95f, 1, 2),
            new WaveDef(7,  14, 0.92f, 3, 4),
            new WaveDef(8,  16, 0.85f, 1, 4),
            new WaveDef(9,  18, 0.80f, 3, 4),
            new WaveDef(10, 14, 0.85f, 4, 3, hasFinalBoss: true),
        };

        public static WaveDef GetWaveDef(int wave)
        {
            int idx = Math.Max(0, Math.Min(FixedWaves.Length - 1, wave - 1));
            return FixedWaves[idx];
        }

        // Mau quai co dinh theo 5 Map (tu HANG TRAM o Map 1 -> HANG NGHIN o Map 5; Boss Map 5 ~9,650 HP -> Max upgrade vua du qua!)
        private static readonly double[] MapHpScaleTable = { 1.00, 1.85, 3.10, 4.90, 7.20 };
        private static readonly double[] MapGoldBaseTable = { 10.0, 22.0, 46.0, 95.0, 190.0 };

        /// <summary>Mau quai co dinh theo (Map 1..5, Wave 1..10) - nam gon trong hang TRAM -> NGHIN (100 .. ~9,650 HP).</summary>
        public static BigInteger FixedMonsterHp(int mapId, int wave, int loopCount, float typeHpMul, bool isMiniBoss, bool isFinalBoss)
        {
            int mIdx = Math.Max(0, Math.Min(MapHpScaleTable.Length - 1, mapId - 1));
            double mapFactor = MapHpScaleTable[mIdx] * (1.0 + 0.35 * Math.Max(0, loopCount - 1));
            double waveFactor = 1.0 + 0.22 * Math.Max(0, wave - 1); // Wave 1 = 1.0x -> Wave 10 = 2.98x
            double bossMul = isFinalBoss ? 4.5 : (isMiniBoss ? 3.2 : Math.Max(0.5, typeHpMul));
            BigInteger hp = NumberFormat.FromDouble(Math.Round(100.0 * mapFactor * waveFactor * bossMul));
            return hp < 60 ? new BigInteger(60) : hp;
        }

        /// <summary>
        /// Vang roi THUAN THEO SO QUAI GIET (Map, Wave, loai quai) * he so vang nang cap/Relic/Ad.
        /// HOAN TOAN KHONG phu thuoc vao Dame thap hay Mau quai!
        /// </summary>
        public static BigInteger FixedMonsterGold(int mapId, int wave, int loopCount, bool isMiniBoss, bool isFinalBoss, double goldMult)
        {
            int mIdx = Math.Max(0, Math.Min(MapGoldBaseTable.Length - 1, mapId - 1));
            double baseGold = MapGoldBaseTable[mIdx] * (1.0 + 0.25 * Math.Max(0, loopCount - 1));
            double waveFactor = 1.0 + 0.12 * Math.Max(0, wave - 1); // Wave 1 = 1.0x -> Wave 10 = 2.08x
            double bossMul = isFinalBoss ? 8.0 : (isMiniBoss ? 4.0 : 1.0);
            BigInteger g = NumberFormat.FromDouble(Math.Round(baseGold * waveFactor * bossMul * Math.Max(1.0, goldMult)));
            return g < 5 ? new BigInteger(5) : g;
        }

        /// <summary>Toc do kiem vang moi giay uoc tinh tu luong quai giet trung binh (dung cho Offline & Gold Pouch — KHONG lien quan DPS!).</summary>
        public static BigInteger EstimatedKillGoldPerSec(int mapId, int wave, int loopCount, double goldMult)
        {
            BigInteger perKill = FixedMonsterGold(mapId, wave, loopCount, false, false, goldMult);
            // Trung binh ~0.45 quai bi ha moi giay tren map
            BigInteger gps = NumberFormat.Mul(perKill, 0.45);
            return gps < 2 ? new BigInteger(2) : gps;
        }

        public static int MapClearDiamonds(int mapId) { return 40 + Math.Max(1, mapId) * 20; }
        public static int MapClearPurpleGems(int mapId) { return 12 + Math.Max(1, mapId) * 6; }
    }
}
