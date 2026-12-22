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
        public const int PlayerAvatarCount = 21;          // 4 huy hieu + 4 Tuong + 5 Trum + 8 Quai (chon trong Ho so)
        public const int TotalSlots = 10;                 // Toi da 10 o (Map 1..5 = 6..10 o dat thap!)
        public const int InitialUnlockedSlots = 5;        // map nao cung 8 o: chi khoa 3 o luc dau (mo dan 1..3 o con lai)

        /// <summary>So o dat thap cua tung Ban Do = so bai dat ve tren ban do do (theo 5 anh mau: 8, 5, 8, 8, 8).</summary>
        public static int MapSlotCount(int mapId)
        {
            return Math.Max(1, Math.Min(TotalSlots, GetMapDef(mapId).SlotAnchors.Length));
        }
        public const int MaxTier = 10;                  // chot 10 cap thap (1..10)
        public const int Map1MaxBoss = 5;               // giu tuong thich Boss phu
        public const int TotalMaps = 20;                // 20 Ban Do: 5 map THAO NGUYEN (1..5) + 5 map BANG (6..10) + 5 map SA MAC (11..15) + 5 map NUI LUA (16..20)
        public const int ThemeCount = 5;                // 5 chu de quai / trum / cot truyen, lap lai cho 5 map bang

        /// <summary>Chu de quai - trum - cot truyen (1..5) cua mot map: map 6..10 dung lai 5 chu de cua map 1..5.</summary>
        public static int ThemeOf(int mapId)
        {
            return ((Math.Max(1, mapId) - 1) % ThemeCount) + 1;
        }
        public const int WavesPerMap = 3;               // 3 Wave co dinh moi Map (Wave 2 = Mini-Boss, Wave 3 = Boss man); 25 map theo thiet ke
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
        /// <summary>Be rong 1 o dat thap theo chieu rong khu chien dau (o 124px / 1080px).</summary>
        public const float SlotWidthFrac = 124f / 1080f;

        /// <summary>Tam ban TINH TU MEP O DAT RA NGOAI: cap 1 vuon ra 1 o, cap 10 vuon ra 2.5 o (chinh 2 hang so nay de can bang).</summary>
        public const float TowerReachMinSlots = 1.0f;
        public const float TowerReachMaxSlots = 2.5f;

        /// <summary>Ban kinh tam danh (theo chieu rong khu chien dau) = nua o dat + doan vuon ra tu mep o (1 .. 2.5 o), tang deu theo cap.</summary>
        public static float TowerRange(int tier)
        {
            int t = Math.Max(1, Math.Min(MaxTier, tier));
            float reach = TowerReachMinSlots + (TowerReachMaxSlots - TowerReachMinSlots) * (t - 1) / (MaxTier - 1);
            return (0.5f + reach) * SlotWidthFrac;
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
            int lv = Math.Max(0, Math.Min(30, level));
            // Tu 5.0s giam deu ve 2.60s o Max Lv.30 (cham hon ban cu: nguoi choi thay ra thap qua nhanh)
            float val = BaseSpawnInterval - 0.08f * lv;
            return Math.Max(2.60f, val);
        }

        public static float MaxOfflineSeconds(int level)
        {
            return BaseMaxOfflineSeconds + 300f * Math.Max(0, Math.Min(30, level));
        }

        public static double OfflineBonusMultiplier(int level)
        {
            return 1.0 + 0.03 * Math.Max(0, Math.Min(30, level));
        }

        public static float AutoMergeInterval(int level)
        {
            int lv = Math.Max(1, Math.Min(30, level));
            // Lv.1 = 6.5s -> giam deu ve 1.95s o Max Lv.30
            return Math.Max(1.95f, 6.5f - 0.1569f * (lv - 1));
        }

        // ---------- Bang nang cap Idle duoi nhau song song voi tien kiem tu Quai (Max vua du qua Map 5!) ----------
        public static readonly UpgradeDef[] Upgrades =
        {
            new UpgradeDef(UpgradeId.SpawnInterval, "Sinh tháp", 30, 50.0, 1.20,
                lv => SpawnInterval(lv).ToString("0.00", CultureInfo.InvariantCulture) + "s"),
            new UpgradeDef(UpgradeId.TowerDamage, "Sát thương", 30, 40.0, 1.24,
                lv => "+" + (3 * Math.Min(30, lv)) + "% sát thương"),
            new UpgradeDef(UpgradeId.MaxOfflineDuration, "Treo máy", 30, 80.0, 1.20,
                lv => "tối đa " + NumberFormat.FormatDuration((long)MaxOfflineSeconds(lv))),
            new UpgradeDef(UpgradeId.AutoMerge, "Tự ghép", 30, 250.0, 1.22,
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
                case HeroId.Ignis: return 0.117f;   // Nimble shadow assassin
                case HeroId.Lyra: return 0.105f;    // Agile archer
                case HeroId.Garrick: return 0.0975f; // Archmage glide
                default: return 0.093f;             // Armored knight
            }
        }

        public static HeroDef GetHero(HeroId id)
        {
            int idx = Math.Max(0, Math.Min(Heroes.Length - 1, (int)id));
            return Heroes[idx];
        }

        // ---------- TIEN TE PREMIUM (GEMS & SHARDS) + SHOP ----------
        public const int InitialGems = 0;
        public const int InitialShards = 0;
        public const int StandardChestGemCost = 100;
        public const int StandardChest5GemCost = 450;
        public const int GoldChestGemCost = 180;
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
                new HeroSkillDef("NHẢY GIÁNG THÁNH", "KỸ NĂNG CHỦ ĐỘNG", 1, 3, lv => lv <= 0 ? "Mở: nhảy đập lan + choáng." : ("Nhảy đập " + (320 + 75 * (lv - 1)) + "% ATK lan, choáng " + (2.2 + 0.6 * (lv - 1)).ToString("0.0", CultureInfo.InvariantCulture) + "s.")),
                new HeroSkillDef("QUÂN LỆNH NHÀ VUA", "KỸ NĂNG NỘI TẠI", 1, 3, lv => lv <= 0 ? "Mở: +5/10/15% sát thương mọi tháp." : ("+" + (lv * 5) + "% sát thương mọi tháp.")),
                new HeroSkillDef("KHIÊN VÀNG", "KỸ NĂNG NỘI TẠI", 1, 3, lv => lv <= 0 ? "Mở: tăng sát thương đánh & vàng Trùm." : ("+" + (lv * 18) + "% sát thương đánh, +" + (lv * 8) + "% vàng Trùm.")),
            },
            // 1: SYLVA (Elven Archer)
            new[]
            {
                new HeroSkillDef("TÊN BĂNG GIÁ", "KỸ NĂNG CHỦ ĐỘNG", 1, 3, lv => lv <= 0 ? "Mở: tên băng đóng băng diện rộng." : ("Tên băng " + (260 + 65 * (lv - 1)) + "% ATK lan, đóng băng " + (2.4 + 0.7 * (lv - 1)).ToString("0.0", CultureInfo.InvariantCulture) + "s.")),
                new HeroSkillDef("MẮT ĐẠI BÀNG", "KỸ NĂNG NỘI TẠI", 1, 3, lv => lv <= 0 ? "Mở: +5/10/15% chí mạng." : ("+" + (lv * 5) + "% chí mạng, +" + (lv * 10) + "% sát thương quái chậm.")),
                new HeroSkillDef("LOẠT TÊN ĐÔI", "KỸ NĂNG NỘI TẠI", 1, 3, lv => lv <= 0 ? "Mở: bắn nhanh hơn, hồi chiêu ngắn hơn." : ("+" + (lv * 15) + "% tốc bắn, -" + (lv * 5) + "% hồi chiêu.")),
            },
            // 2: AELIN (High Archmage)
            new[]
            {
                new HeroSkillDef("TRỤ SÁNG THIÊN GIỚI", "KỸ NĂNG CHỦ ĐỘNG", 1, 3, lv => lv <= 0 ? "Mở: trụ sáng làm chậm + sát thương." : ("Trụ sáng " + (4.5 + 1.0 * (lv - 1)).ToString("0.0", CultureInfo.InvariantCulture) + "s: chậm 55%, " + (80 + 20 * (lv - 1)) + "% ATK/nhịp.")),
                new HeroSkillDef("TRÍ TUỆ VÀNG", "KỸ NĂNG NỘI TẠI", 1, 3, lv => lv <= 0 ? "Mở: +8/16/24% vàng quái & Trùm." : ("+" + (lv * 8) + "% vàng từ quái & Trùm.")),
                new HeroSkillDef("SÓNG RUNE", "KỸ NĂNG NỘI TẠI", 1, 3, lv => lv <= 0 ? "Mở: tăng sát thương phép & tháp." : ("+" + (lv * 18) + "% sát thương phép, +" + (lv * 4) + "% sát thương tháp.")),
            },
            // 3: VEXIA (Shadow Assassin)
            new[]
            {
                new HeroSkillDef("CUỒNG NỘ BÓNG ĐÊM", "KỸ NĂNG CHỦ ĐỘNG", 1, 3, lv => lv <= 0 ? "Mở: lao tới, cuồng nộ tăng mọi chỉ số." : ("Cuồng nộ " + (5.0 + 1.2 * (lv - 1)).ToString("0.0", CultureInfo.InvariantCulture) + "s: bất tử, +60% công, +50% tốc, +35% chí mạng.")),
                new HeroSkillDef("DẤU ẤN SÁT THỦ", "KỸ NĂNG NỘI TẠI", 1, 3, lv => lv <= 0 ? "Mở: tăng sát thương tháp & Trùm." : ("+" + (lv * 5) + "% sát thương tháp, +" + (lv * 10) + "% sát thương Trùm.")),
                new HeroSkillDef("LƯỠI ĐAO CHẾT NGƯỜI", "KỸ NĂNG NỘI TẠI", 1, 3, lv => lv <= 0 ? "Mở: tăng sát thương chém & chí mạng." : ("+" + (lv * 20) + "% sát thương chém, +" + (lv * 12) + "% sát thương chí mạng.")),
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
            // KHU CHIEN DAU (man doc: ~62% chieu cao phia tren) la anh 360x396 px; toa do chuan hoa x 0=trai..1=phai, y 0=DAY..1=DINH.
            // 5 map = 5 anh mau (453x342): duong, bai dat thap, co, cong deu TRICH TU CHINH ANH (mat na duong -> xuong -> duong di).
            // R(x, y) doi toa do pixel anh mau (goc tren-trai, y xuong) sang toa do chuan hoa.
            // MAP 1 (anh 1): 8 o dat. Cong vom tren song (trai) + tru da ben trai; 1 co o cuoi duong ben phai.
            new MapDef(1, "ĐỒNG XANH",
                new[]
                {
                    new[] { R(71, 38), R(71, 71), R(74, 97), R(83, 106), R(145, 106), R(155, 100), R(160, 75), R(171, 63), R(328, 63), R(336, 74), R(334, 140), R(324, 150), R(263, 151), R(252, 157), R(248, 170), R(252, 239), R(300, 239), R(405, 238) },
                    new[] { R(55, 193), R(75, 194), R(154, 198), R(159, 211), R(161, 270), R(173, 283), R(239, 281), R(254, 240), R(300, 239), R(405, 238) },
                },
                new[] { R(405, 285) },
                R(372, 238),
                new[]
                {
                    R(214, 103), R(285, 102), R(134, 151), R(203, 151), R(302, 192), R(366, 190), R(203, 237), R(334, 281),
                }),

            // MAP 2 (anh 2): 5 o dat. 2 cong vom tren song; 2 co o cuoi duong ben phai.
            new MapDef(2, "THẢO NGUYÊN VÀNG",
                new[]
                {
                    new[] { R(117, 35), R(117, 57), R(113, 98), R(102, 106), R(80, 109), R(71, 120), R(70, 195), R(75, 230), R(82, 241), R(153, 239), R(169, 284), R(286, 282), R(292, 273), R(294, 206), R(304, 197), R(405, 197) },
                    new[] { R(294, 35), R(294, 56), R(292, 93), R(282, 106), R(211, 110), R(204, 119), R(199, 144), R(164, 159), R(154, 241), R(165, 281), R(193, 286), R(286, 282), R(292, 273), R(294, 206), R(304, 197), R(405, 197) },
                },
                new[] { R(405, 160), R(405, 247) },
                R(372, 197),
                new[]
                {
                    R(251, 150), R(114, 197), R(342, 240), R(226, 242), R(111, 285), R(118, 152), R(305, 148), R(235, 192),
                }),

            // MAP 3 (anh 3): 8 o dat. 2 tru da ben phai; 1 co o cuoi duong ben trai.
            new MapDef(3, "ĐỒNG LÚA",
                new[]
                {
                    new[] { R(402, 60), R(380, 59), R(303, 63), R(295, 70), R(289, 99), R(277, 106), R(213, 104), R(206, 99), R(203, 75), R(195, 63), R(95, 62), R(83, 63), R(72, 72), R(71, 134), R(76, 145), R(82, 150), R(152, 154), R(162, 188), R(171, 194), R(331, 194), R(336, 213), R(336, 258), R(332, 277), R(324, 283), R(128, 283), R(120, 278), R(115, 255), R(104, 241), R(69, 239), R(50, 238) },
                    new[] { R(402, 136), R(389, 138), R(375, 150), R(348, 152), R(337, 164), R(331, 194), R(336, 213), R(336, 258), R(332, 277), R(324, 283), R(128, 283), R(120, 278), R(115, 255), R(104, 241), R(69, 239), R(50, 238) },
                },
                new[] { R(50, 207) },
                R(88, 239),
                new[]
                {
                    R(248, 63), R(134, 105), R(207, 151), R(269, 151), R(93, 193), R(181, 239), R(283, 240), R(383, 263),
                }),

            // MAP 4 (anh 4): 8 o dat. Tru da ben trai + cong vom goc tren-phai; 1 co o cuoi duong ben trai.
            new MapDef(4, "THẠI HỒ XANH",
                new[]
                {
                    new[] { R(50, 99), R(60, 100), R(82, 107), R(151, 108), R(159, 119), R(163, 144), R(181, 151), R(279, 150), R(289, 140), R(293, 116), R(303, 108), R(370, 108), R(380, 124), R(376, 233), R(367, 239), R(299, 242), R(285, 280), R(250, 284), R(171, 283), R(162, 274), R(159, 252), R(151, 241), R(69, 240), R(50, 238) },
                    new[] { R(380, 70), R(379, 92), R(370, 108), R(380, 124), R(376, 233), R(367, 239), R(299, 242), R(285, 280), R(250, 284), R(171, 283), R(162, 274), R(159, 252), R(151, 241), R(69, 240), R(50, 238) },
                },
                new[] { R(50, 207) },
                R(88, 240),
                new[]
                {
                    R(225, 107), R(337, 152), R(115, 197), R(205, 198), R(335, 197), R(248, 241), R(113, 282), R(338, 281),
                }),

            // MAP 5 (anh 5): 8 o dat. Cong vom tren song + tru da ben phai; 2 co o cuoi duong ben trai.
            new MapDef(5, "ĐỒI CỎ HOA",
                new[]
                {
                    new[] { R(114, 30), R(114, 63), R(116, 95), R(122, 103), R(164, 107), R(235, 106), R(243, 100), R(252, 67), R(259, 63), R(329, 65), R(336, 76), R(341, 105), R(335, 220), R(330, 235), R(324, 239), R(215, 239), R(207, 232), R(195, 196), R(137, 195), R(118, 202), R(110, 233), R(102, 239), R(68, 236), R(50, 229) },
                    new[] { R(404, 93), R(392, 93), R(375, 106), R(340, 110), R(335, 220), R(330, 235), R(324, 239), R(215, 239), R(207, 232), R(195, 196), R(137, 195), R(118, 202), R(110, 233), R(102, 239), R(68, 236), R(50, 229) },
                },
                new[] { R(48, 205), R(48, 282) },
                R(88, 236),
                new[]
                {
                    R(200, 59), R(293, 104), R(205, 149), R(151, 150), R(290, 193), R(384, 195), R(160, 238), R(243, 281),
                }),

            // ===== 5 MAP BANG (map 6..10, 5 anh mau bang 453x342; duong lay tu mat na xam + xanh ngoc cua anh, o dat = bang chi dan go) =====
            // MAP 6 (bang 1): 7 o dat. Cong vom tren song (phai) + thap da ben trai; 1 co o cuoi duong ben phai.
            new MapDef(6, "ĐỒNG TUYẾT",
                new[]
                {
                    new[] { R(381, 50), R(381, 90), R(371, 100), R(303, 100), R(293, 90), R(293, 71), R(283, 61), R(214, 61), R(204, 71), R(204, 94), R(194, 104), R(127, 104), R(117, 114), R(117, 181), R(127, 191), R(150, 191), R(160, 201), R(160, 269), R(170, 279), R(238, 279), R(248, 269), R(248, 247), R(258, 237), R(326, 237), R(336, 227), R(336, 204), R(346, 194), R(405, 194) },
                    new[] { R(60, 189), R(150, 189), R(160, 199), R(160, 269), R(170, 279), R(238, 279), R(248, 269), R(248, 247), R(258, 237), R(326, 237), R(336, 227), R(336, 204), R(346, 194), R(405, 194) },
                },
                new[] { R(404, 168) },
                R(372, 192),
                new[]
                {
                    R(152, 60), R(248, 105), R(166, 145), R(287, 197), R(204, 239), R(298, 275), R(386, 234), R(232, 175),
                }),

            // MAP 7 (bang 2): 8 o dat. 2 thap da tren song; 2 co o cuoi duong ben phai.
            new MapDef(7, "HỒ BĂNG",
                new[]
                {
                    new[] { R(56, 60), R(103, 60), R(113, 70), R(113, 139), R(103, 149), R(82, 149), R(72, 159), R(72, 269), R(82, 279), R(282, 279), R(292, 269), R(292, 202), R(302, 192), R(405, 192) },
                    new[] { R(307, 60), R(214, 60), R(204, 70), R(204, 269), R(214, 279), R(282, 279), R(292, 269), R(292, 202), R(302, 192), R(405, 192) },
                },
                new[] { R(405, 168), R(405, 236) },
                R(372, 193),
                new[]
                {
                    R(160, 110), R(250, 110), R(250, 152), R(358, 152), R(118, 199), R(118, 244), R(244, 244), R(337, 244),
                }),

            // MAP 8 (bang 3): 8 o dat. Thap da ben trai + cong vom tren song; 1 co o cuoi duong ben phai (phia duoi).
            new MapDef(8, "NÚI TUYẾT",
                new[]
                {
                    new[] { R(60, 60), R(103, 60), R(113, 70), R(113, 137), R(103, 147), R(81, 147), R(71, 157), R(71, 225), R(81, 235), R(103, 235), R(113, 245), R(113, 269), R(123, 279), R(191, 279), R(201, 269), R(201, 247), R(211, 237), R(405, 237) },
                    new[] { R(208, 55), R(208, 92), R(218, 102), R(280, 102), R(290, 92), R(290, 71), R(300, 61), R(370, 61), R(380, 71), R(380, 141), R(370, 151), R(347, 151), R(337, 161), R(337, 227), R(347, 237), R(405, 237) },
                },
                new[] { R(403, 282) },
                R(372, 236),
                new[]
                {
                    R(160, 105), R(336, 105), R(250, 149), R(120, 194), R(287, 194), R(386, 194), R(160, 238), R(252, 278),
                }),

            // MAP 9 (bang 4): 8 o dat. 2 thap da duoi day; 1 co o cuoi duong ben trai.
            new MapDef(9, "RỪNG THÔNG BĂNG",
                new[]
                {
                    new[] { R(56, 238), R(105, 238), R(115, 248), R(115, 269), R(125, 279), R(190, 279), R(200, 269), R(200, 204), R(210, 194), R(237, 194), R(247, 184), R(247, 71), R(237, 61), R(168, 61), R(158, 71), R(158, 98), R(148, 108), R(124, 108), R(114, 118), R(114, 138), R(104, 148), R(48, 148) },
                    new[] { R(395, 234), R(350, 234), R(340, 224), R(340, 162), R(350, 152), R(368, 152), R(378, 142), R(378, 70), R(368, 60), R(168, 60), R(158, 70), R(158, 98), R(148, 108), R(124, 108), R(114, 118), R(114, 138), R(104, 148), R(48, 148) },
                },
                new[] { R(50, 190) },
                R(88, 148),
                new[]
                {
                    R(115, 62), R(70, 110), R(203, 98), R(335, 98), R(295, 143), R(292, 197), R(160, 242), R(255, 269),
                }),

            // MAP 10 (bang 5): 8 o dat. 2 cong vom ben trai; 2 co o cuoi duong ben phai.
            new MapDef(10, "ĐỈNH BĂNG GIÁ",
                new[]
                {
                    new[] { R(80, 95), R(80, 72), R(90, 62), R(148, 62), R(158, 72), R(158, 92), R(168, 102), R(237, 102), R(247, 92), R(247, 73), R(257, 63), R(328, 63), R(338, 73), R(338, 182), R(348, 192), R(405, 192) },
                    new[] { R(87, 271), R(87, 245), R(97, 235), R(107, 235), R(117, 225), R(117, 205), R(127, 195), R(193, 195), R(203, 205), R(203, 224), R(213, 234), R(238, 234), R(248, 244), R(248, 268), R(258, 278), R(326, 278), R(336, 268), R(336, 203), R(346, 193), R(405, 193) },
                },
                new[] { R(405, 170), R(405, 216) },
                R(372, 192),
                new[]
                {
                    R(205, 60), R(293, 107), R(183, 149), R(384, 152), R(293, 241), R(384, 242), R(160, 242), R(200, 287),
                }),

            // ===== 5 MAP SA MAC (map 11..15, 5 anh mau 460x360; toa do RS = anh sa mac) =====
            // MAP 11 (sa mac 1): 8 o dat. Cong vom + thap da tren song; 1 co o cuoi duong ben phai.
            new MapDef(11, "HOANG MẠC",
                new[]
                {
                    new[] { RS(79, 57), RS(75, 67), RS(75, 192), RS(85, 202), RS(110, 202), RS(120, 212), RS(120, 279), RS(130, 289), RS(197, 289), RS(207, 279), RS(207, 211), RS(217, 201), RS(408, 201) },
                    // DUONG XANH co 2 CAP CONG DICH CHUYEN: (1) phai -> xuong -> phai toi da dau (cong A) -> nhay ra cong B ngay phia duoi -> di sang trai toi cong C -> nhay ra hang dong D (goc tren-trai) -> di xuong nhap lan hong
                    new[] { RS(154, 69), RS(330, 69), RS(340, 79), RS(340, 100), RS(350, 110), RS(363, 110), RS(396, 112), RSJ(402, 285), RS(382, 285), RS(296, 285), RSJ(210, 132), RS(210, 190), RS(217, 201), RS(408, 201) },
                },
                new[] { RS(408, 178) },
                RS(375, 201),
                new[]
                {
                    RS(122, 160), RS(296, 112), RS(259, 163), RS(351, 162), RS(75, 246), RS(166, 254), RS(296, 252), RS(378, 250),
                }),

            // MAP 12 (sa mac 2): 8 o dat. 1 thap da ben trai; duong dai quanh co, 1 co o cuoi duong ben trai.
            new MapDef(12, "BÃI XƯƠNG KHÔ",
                new[]
                {
                    new[] { RS(68, 113), RS(153, 113), RS(163, 123), RS(163, 147), RS(173, 157), RS(242, 157), RS(252, 147), RS(252, 125), RS(262, 115), RS(286, 115), RS(296, 105), RS(296, 80), RS(306, 70), RS(373, 70), RS(383, 80), RS(383, 148), RS(373, 158), RS(351, 158), RS(341, 168), RS(341, 192), RS(331, 202), RS(307, 202), RS(297, 212), RS(297, 237), RS(287, 247), RS(218, 247), RS(208, 257), RS(208, 279), RS(198, 289), RS(130, 289), RS(120, 279), RS(120, 212), RS(110, 202), RS(52, 202) },
                    // DUONG 2 (chia quan): di len thuy nho -> chui vao da nut tren -> nhay ra hang dong ben phai -> di qua khuc duoi roi HOP LAI duong 1
                    new[] { RS(68, 113), RS(153, 113), RS(163, 103), RS(163, 80), RS(173, 70), RS(222, 70), RSJ(383, 240), RS(383, 279), RS(373, 289), RS(306, 289), RS(296, 279), RS(296, 259), RS(298, 249), RS(287, 247), RS(218, 247), RS(208, 257), RS(208, 279), RS(198, 289), RS(130, 289), RS(120, 279), RS(120, 212), RS(110, 202), RS(52, 202) },
                },
                new[] { RS(52, 172) },
                RS(100, 202),
                new[]
                {
                    RS(210, 117), RS(342, 112), RS(298, 160), RS(230, 202), RS(75, 250), RS(163, 247), RS(342, 247), RS(252, 289),
                }),

            // MAP 13 (sa mac 3): 8 o dat. Thap da ben trai + cong vom ben phai; 1 co o goc tren-phai.
            new MapDef(13, "THÀNH CỔ",
                new[]
                {
                    new[] { RS(66, 116), RS(109, 116), RS(119, 126), RS(119, 148), RS(129, 158), RS(154, 158), RS(164, 168), RS(164, 235), RS(174, 245), RS(197, 245), RS(207, 255), RS(207, 280), RS(217, 290), RS(284, 290), RS(294, 280), RS(294, 212), RS(284, 202), RS(262, 202), RS(252, 192), RS(252, 78), RS(262, 68), RS(405, 68) },
                    // CONG VOM (phai): di xuong cot phai -> chui da nut duoi-phai -> ra da nut duoi-trai -> len cot trai -> chui hang dong -> ra da nut tren-trai -> di dai tren toi co (theo chieu kim dong ho)
                    new[] { RS(385, 150), RS(385, 272), RS(379, 282), RS(370, 282), RSJ(133, 289), RS(87, 289), RS(77, 279), RS(77, 193), RSJ(160, 68), RS(262, 68), RS(405, 68) },
                },
                new[] { RS(405, 48) },
                RS(380, 68),
                new[]
                {
                    RS(206, 112), RS(338, 114), RS(303, 165), RS(209, 177), RS(121, 200), RS(122, 249), RS(339, 224), RS(252, 252),
                }),

            // MAP 14 (sa mac 4): 8 o dat. Thap da tren-phai + cong vom giua; 1 co o cuoi duong ben phai.
            new MapDef(14, "ĐỒI CÁT VÀNG",
                new[]
                {
                    new[] { RS(398, 68), RS(129, 68), RS(119, 78), RS(119, 103), RS(109, 113), RS(85, 113), RS(75, 123), RS(75, 236), RS(85, 246), RS(109, 246), RS(119, 256), RS(119, 279), RS(129, 289), RS(331, 289), RS(341, 279), RS(341, 255), RS(351, 245), RS(408, 240) },
                    // DUONG TU CONG VOM: di sang phai het dai trong -> chui vao da nut ben phai -> nhay ra da nut ben trai -> di xuong theo cot trai -> day -> phai -> ve dich (nhap lan cua duong thap da)
                    new[] { RS(205, 157), RS(362, 157), RS(394, 158), RSJ(66, 228), RS(75, 238), RS(85, 246), RS(109, 246), RS(119, 256), RS(119, 279), RS(129, 289), RS(331, 289), RS(341, 279), RS(341, 255), RS(351, 245), RS(408, 240) },
                },
                new[] { RS(408, 220) },
                RS(380, 242),
                new[]
                {
                    RS(73, 72), RS(250, 112), RS(121, 159), RS(244, 199), RS(358, 205), RS(296, 252), RS(166, 255), RS(388, 297),
                }),

            // MAP 15 (sa mac 5): 8 o dat. 1 thap da ben trai; duong dai, 1 co o cuoi duong ben phai.
            new MapDef(15, "ỐC ĐẢO",
                new[]
                {
                    new[] { RS(63, 69), RS(108, 69), RS(118, 79), RS(118, 147), RS(108, 157), RS(87, 157), RS(77, 167), RS(77, 236), RS(87, 246), RS(109, 246), RS(119, 256), RS(119, 279), RS(129, 289), RS(197, 289), RS(207, 279), RS(207, 213), RS(217, 203), RS(242, 203), RS(252, 193), RS(252, 80), RS(262, 70), RS(331, 70), RS(341, 80), RS(341, 103), RS(351, 113), RS(408, 113) },
                    // DUONG 2 (chia quan): chui da nut tren -> nhay ra hang dong -> di duoi day roi len cot phai -> HOP LAI dai tren cung
                    new[] { RS(63, 69), RS(68, 69), RS(81, 69), RS(132, 71), RSJ(294, 275), RS(294, 283), RS(304, 289), RS(357, 289), RS(367, 284), RS(373, 276), RS(383, 266), RS(383, 212), RS(373, 202), RS(353, 202), RS(343, 192), RS(343, 123), RS(353, 113), RS(408, 113) },
                },
                new[] { RS(408, 95) },
                RS(380, 113),
                new[]
                {
                    RS(385, 72), RS(297, 115), RS(205, 137), RS(387, 160), RS(297, 188), RS(122, 202), RS(163, 247), RS(342, 247),
                }),

            // ===== 5 MAP NUI LUA (map 16..20, 5 anh mau 453x343; duong da xam, dung nham o tren, o dat = bang chi dan go) =====
            // MAP 16 (lua 1): 8 o dat. Thap da ben trai + cong vom tren-phai (nhap lai o cot phai); 2 co o cuoi duong ben trai.
            new MapDef(16, "ĐẤT CHÁY",
                new[]
                {
                    new[] { R(59, 194), R(103, 194), R(113, 204), R(113, 228), R(123, 238), R(147, 238), R(157, 248), R(157, 272), R(167, 282), R(238, 282), R(248, 272), R(248, 249), R(258, 239), R(368, 239), R(378, 229), R(378, 161), R(368, 151), R(304, 151), R(294, 141), R(294, 73), R(284, 63), R(220, 63), R(210, 73), R(210, 95), R(200, 105), R(125, 105), R(115, 95), R(115, 75), R(105, 65), R(62, 65) },
                    new[] { R(380, 48), R(378, 141), R(368, 151), R(304, 151), R(294, 141), R(294, 73), R(284, 63), R(220, 63), R(210, 73), R(210, 95), R(200, 105), R(125, 105), R(115, 95), R(115, 75), R(105, 65), R(62, 65) },
                },
                new[] { R(52, 31), R(50, 100) },
                R(100, 65),
                new[]
                {
                    R(160, 60), R(75, 104), R(247, 102), R(200, 145), R(315, 194), R(205, 239), R(117, 279), R(340, 279),
                }),

            // MAP 17 (lua 2): 8 o dat. Cong vom tren-trai + thap da ben trai (nhap lai o cot phai); 1 co o cuoi duong tren-phai.
            new MapDef(17, "ĐỒNG TRO TÀN",
                new[]
                {
                    new[] { R(75, 46), R(75, 95), R(85, 105), R(156, 105), R(166, 95), R(166, 72), R(176, 62), R(239, 62), R(249, 72), R(249, 138), R(259, 148), R(327, 148), R(337, 138), R(337, 74), R(347, 64), R(387, 64), R(397, 54), R(397, 50), R(399, 40), R(401, 40) },
                    new[] { R(58, 219), R(68, 219), R(75, 226), R(75, 229), R(85, 236), R(112, 236), R(122, 226), R(122, 205), R(132, 195), R(194, 195), R(204, 205), R(204, 271), R(214, 281), R(332, 281), R(342, 271), R(342, 250), R(352, 240), R(368, 240), R(378, 230), R(378, 159), R(368, 149), R(348, 149), R(338, 139), R(338, 74), R(348, 64), R(387, 64), R(397, 54), R(397, 50), R(399, 40), R(401, 40) },
                },
                new[] { R(402, 30) },
                R(365, 64),
                new[]
                {
                    R(202, 106), R(292, 104), R(380, 104), R(117, 146), R(337, 191), R(160, 240), R(249, 240), R(382, 281),
                }),

            // MAP 18 (lua 3): 8 o dat. 1 thap da tren-trai; duong chia 2 nhanh o giua: nhanh phai ve 2 co tren-phai, nhanh trai ve 2 co ben trai.
            new MapDef(18, "HẺM THAN HỒNG",
                new[]
                {
                    new[] { R(60, 63), R(147, 63), R(157, 73), R(157, 96), R(167, 106), R(195, 106), R(205, 116), R(205, 229), R(215, 239), R(278, 239), R(288, 249), R(288, 272), R(298, 282), R(368, 282), R(378, 272), R(378, 160), R(368, 150), R(306, 150), R(296, 140), R(296, 72), R(306, 62), R(405, 62) },
                    new[] { R(60, 63), R(147, 63), R(157, 73), R(157, 96), R(167, 106), R(196, 106), R(206, 116), R(206, 271), R(196, 281), R(124, 281), R(114, 271), R(114, 246), R(104, 236), R(20, 236) },
                },
                new[] { R(405, 35), R(405, 88), R(52, 205), R(52, 272) },
                R(365, 62),
                new[]
                {
                    R(248, 61), R(339, 104), R(156, 148), R(248, 150), R(91, 197), R(161, 237), R(339, 235), R(248, 279),
                }),

            // MAP 19 (lua 4): 8 o dat. 2 cong vom ben phai; 2 co o cuoi duong ben trai.
            new MapDef(19, "VỰC DUNG NHAM",
                new[]
                {
                    new[] { R(380, 50), R(380, 139), R(370, 149), R(300, 149), R(290, 139), R(290, 117), R(280, 107), R(256, 107), R(246, 97), R(246, 73), R(236, 63), R(87, 63), R(77, 73), R(77, 140), R(87, 150), R(193, 150), R(203, 160), R(203, 186), R(213, 196), R(237, 196), R(247, 206), R(247, 270), R(237, 280), R(167, 280), R(157, 270), R(157, 248), R(147, 238), R(30, 238), R(20, 235), R(20, 230) },
                    new[] { R(380, 220), R(380, 271), R(370, 281), R(167, 281), R(157, 271), R(157, 248), R(147, 238), R(30, 238), R(20, 235), R(20, 230) },
                },
                new[] { R(52, 205), R(52, 272) },
                R(60, 236),
                new[]
                {
                    R(298, 61), R(125, 103), R(201, 103), R(248, 147), R(91, 189), R(202, 233), R(300, 233), R(115, 274),
                }),

            // MAP 20 (lua 5): 8 o dat. 2 cong vom tren: cong trai ve 2 co ben trai, cong phai di vong xuong ve 2 co ben phai (4 co).
            new MapDef(20, "NGỤC LỬA",
                new[]
                {
                    new[] { R(74, 45), R(74, 141), R(84, 151), R(149, 151), R(159, 141), R(159, 73), R(169, 63), R(280, 63), R(290, 73), R(290, 139), R(280, 149), R(262, 149), R(252, 159), R(252, 228), R(242, 238), R(221, 238), R(211, 248), R(211, 272), R(201, 282), R(123, 282), R(113, 272), R(113, 248), R(103, 238), R(30, 238), R(20, 235), R(20, 230) },
                    new[] { R(381, 45), R(381, 140), R(371, 150), R(262, 150), R(252, 160), R(252, 229), R(262, 239), R(280, 239), R(290, 249), R(290, 272), R(300, 282), R(415, 282) },
                },
                new[] { R(52, 205), R(52, 272), R(402, 250), R(402, 320) },
                R(60, 236),
                new[]
                {
                    R(115, 106), R(243, 102), R(204, 151), R(95, 190), R(295, 189), R(161, 239), R(359, 239), R(249, 274),
                }),
        };

        /// <summary>Nhu RS nhung danh dau day la DIEM RA cua cong dich chuyen (diem dau cua mot doan duong moi, quai nhay thang toi do).</summary>
        static float[] RSJ(float x, float yDown)
        {
            return new[] { x / 460f, 1f - yDown / 360f, 1f };
        }

        /// <summary>Doi toa do pixel anh mau SA MAC (460x360, goc tren-trai, y xuong) sang toa do chuan hoa khu chien dau.</summary>
        static float[] RS(float x, float yDown)
        {
            return new[] { x / 460f, 1f - yDown / 360f };
        }

        /// <summary>Doi toa do pixel anh mau (453x342, goc tren-trai, y xuong) sang toa do chuan hoa khu chien dau 360x396.</summary>
        static float[] R(float x, float yDown)
        {
            return new[] { x * 0.7947f / 360f, 1f - yDown * 1.1579f / 396f };
        }

        /// <summary>Noi suy duong cong muot Catmull-Rom HUONG TAM (centripetal, alpha 0.5) giua cac waypoint: khong tao nut that/vong lap/diem gap o khuc cua gat (dung chung cho Ve Map & Quai di).</summary>
        public static void SampleSmoothPath(float[][] pts, int samplesPerSegment, out float[] outX, out float[] outY)
        {
            System.Collections.Generic.List<int> jumps;
            SampleSmoothPathEx(pts, samplesPerSegment, out outX, out outY, out jumps);
        }

        /// <summary>
        /// Nhu SampleSmoothPath nhung ho tro CONG DICH CHUYEN: diem co thanh phan thu 3 = 1 (RSJ) la diem DAU cua mot doan moi -
        /// quai KHONG di tu diem truoc sang diem do ma NHAY thang (tele). jumps = chi so mau ma tai do co cu nhay (giua i-1 va i).
        /// </summary>
        public static void SampleSmoothPathEx(float[][] pts, int samplesPerSegment, out float[] outX, out float[] outY, out System.Collections.Generic.List<int> jumps)
        {
            jumps = new System.Collections.Generic.List<int>();
            bool hasJump = false;
            if (pts != null)
                for (int i = 1; i < pts.Length; i++) if (pts[i].Length >= 3 && pts[i][2] > 0.5f) { hasJump = true; break; }
            if (hasJump)
            {
                var xs = new System.Collections.Generic.List<float>();
                var ys = new System.Collections.Generic.List<float>();
                int start = 0;
                for (int i = 1; i <= pts.Length; i++)
                {
                    bool boundary = i == pts.Length || (pts[i].Length >= 3 && pts[i][2] > 0.5f);
                    if (!boundary) continue;
                    var run = new float[i - start][];
                    System.Array.Copy(pts, start, run, 0, i - start);
                    float[] rx, ry;
                    SampleSmoothPathEx(run, samplesPerSegment, out rx, out ry, out _);   // moi doan khong con co diem nhay
                    if (start > 0) jumps.Add(xs.Count);
                    xs.AddRange(rx); ys.AddRange(ry);
                    start = i;
                }
                outX = xs.ToArray(); outY = ys.ToArray();
                return;
            }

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
                float[] p1 = pts[i], p2 = pts[i + 1];
                // diem dieu khien dau/cuoi: phan chieu de khong bi trung (khong chia 0)
                float p0x = i > 0 ? pts[i - 1][0] : 2f * p1[0] - p2[0], p0y = i > 0 ? pts[i - 1][1] : 2f * p1[1] - p2[1];
                float p3x = i + 2 < pts.Length ? pts[i + 2][0] : 2f * p2[0] - p1[0], p3y = i + 2 < pts.Length ? pts[i + 2][1] : 2f * p2[1] - p1[1];
                float t0 = 0f;
                float t1 = t0 + CentriPow(p0x, p0y, p1[0], p1[1]);
                float t2 = t1 + CentriPow(p1[0], p1[1], p2[0], p2[1]);
                float t3 = t2 + CentriPow(p2[0], p2[1], p3x, p3y);
                int steps = (i == segs - 1) ? samplesPerSegment : samplesPerSegment - 1;
                for (int s = 0; s <= steps; s++)
                {
                    float t = t1 + (t2 - t1) * (s / (float)samplesPerSegment);
                    outX[idx] = BarryGoldman(p0x, p1[0], p2[0], p3x, t0, t1, t2, t3, t);
                    outY[idx] = BarryGoldman(p0y, p1[1], p2[1], p3y, t0, t1, t2, t3, t);
                    idx++;
                }
            }
        }

        private static float CentriPow(float ax, float ay, float bx, float by)
        {
            float dx = bx - ax, dy = by - ay;
            return Math.Max(0.0001f, (float)Math.Pow(dx * dx + dy * dy, 0.25));   // |d|^0.5
        }

        private static float BarryGoldman(float p0, float p1, float p2, float p3, float t0, float t1, float t2, float t3, float t)
        {
            float a1 = (t1 - t) / (t1 - t0) * p0 + (t - t0) / (t1 - t0) * p1;
            float a2 = (t2 - t) / (t2 - t1) * p1 + (t - t1) / (t2 - t1) * p2;
            float a3 = (t3 - t) / (t3 - t2) * p2 + (t - t2) / (t3 - t2) * p3;
            float b1 = (t2 - t) / (t2 - t0) * a1 + (t - t0) / (t2 - t0) * a2;
            float b2 = (t3 - t) / (t3 - t1) * a2 + (t - t1) / (t3 - t1) * a3;
            return (t2 - t) / (t2 - t1) * b1 + (t - t1) / (t2 - t1) * b2;
        }

        public static MapDef GetMapDef(int mapId)
        {
            int idx = Math.Max(0, Math.Min(Maps.Length - 1, mapId - 1));
            return Maps[idx];
        }

        // Cache mau duong cong (Catmull-Rom 12 mau/doan) + do dai tich luy: tranh tinh lai moi lan goi (moi quai goi nhieu lan moi khung hinh)
        private sealed class PathSamples { public float[] X, Y, Cum; public float Total; public float TotalPx; public float[] JumpT; }
        private static readonly System.Collections.Generic.Dictionary<float[][], PathSamples> PathCache = new System.Collections.Generic.Dictionary<float[][], PathSamples>();

        private static PathSamples GetPathSamples(float[][] pts)
        {
            PathSamples ps;
            if (PathCache.TryGetValue(pts, out ps)) return ps;
            ps = new PathSamples();
            System.Collections.Generic.List<int> jumpIdx;
            SampleSmoothPathEx(pts, 16, out ps.X, out ps.Y, out jumpIdx);
            int n = ps.X.Length;
            ps.Cum = new float[n];
            float px = 0f;
            for (int i = 1; i < n; i++)
            {
                if (jumpIdx.Contains(i)) { ps.Cum[i] = ps.Cum[i - 1]; continue; }   // CONG DICH CHUYEN: nhay tuc thi, khong ton quang duong
                float dx = ps.X[i] - ps.X[i - 1], dy = ps.Y[i] - ps.Y[i - 1];
                float dyPx = dy * BattleAspect;   // doi y sang cung don vi voi x (1 = chieu rong khu chien dau): toc do deu theo px, khong nhanh hon o doan doc
                float stepPx = (float)Math.Sqrt(dx * dx + dyPx * dyPx);
                ps.Cum[i] = ps.Cum[i - 1] + stepPx;
                px += stepPx;
            }
            ps.Total = ps.Cum[n - 1];
            ps.TotalPx = px;
            ps.JumpT = new float[jumpIdx.Count];
            for (int j = 0; j < jumpIdx.Count; j++) ps.JumpT[j] = ps.Total > 0.0001f ? ps.Cum[jumpIdx[j]] / ps.Total : 0f;
            PathCache[pts] = ps;
            return ps;
        }

        /// <summary>Tien do t (0..1) tai moi CONG DICH CHUYEN tren duong (rong neu duong khong co cong).</summary>
        public static float[] PathJumpTs(float[][] pts)
        {
            if (pts == null || pts.Length < 2) return new float[0];
            return GetPathSamples(pts).JumpT;
        }

        /// <summary>Ti le cao/rong khu chien dau (360x396 px) - doi chieu y sang don vi chieu rong de do do dai duong that.</summary>
        public const float BattleAspect = 396f / 360f;

        /// <summary>Do dai duong (don vi = chieu rong khu chien dau).</summary>
        public static float PathLengthPx(float[][] pts)
        {
            if (pts == null || pts.Length < 2) return 1f;
            return Math.Max(0.01f, GetPathSamples(pts).TotalPx);
        }

        /// <summary>
        /// He so toc do de MOI duong cua 1 map co CUNG toc do tren man hinh (px/giay): duong dai khong chay nhanh hon duong ngan.
        /// = do dai TB cac duong / do dai duong nay. Thoi gian di het duong trung binh van la ~23s.
        /// </summary>
        public static float PathSpeedScale(MapDef def, int pathIndex)
        {
            if (def == null || def.Paths == null || def.Paths.Length <= 1) return 1f;
            float sum = 0f;
            for (int i = 0; i < def.Paths.Length; i++) sum += PathLengthPx(def.Paths[i]);
            float mean = sum / def.Paths.Length;
            return mean / PathLengthPx(def.Paths[Math.Max(0, Math.Min(def.Paths.Length - 1, pathIndex))]);
        }

        /// <summary>Tinh toa do chuan hoa (0..1, 0..1) cua 1 diem tren duong cong Catmull-Rom theo tien do t (0..1).</summary>
        public static void EvaluateMapPath(float[][] pts, float t, out float outX, out float outY)
        {
            if (pts == null || pts.Length == 0) { outX = 0.5f; outY = 0.5f; return; }
            if (pts.Length == 1) { outX = pts[0][0]; outY = pts[0][1]; return; }
            if (t < 0f) t = 0f; else if (t > 1f) t = 1f;

            PathSamples ps = GetPathSamples(pts);
            int n = ps.X.Length;
            if (n <= 1 || ps.Total <= 0.0001f) { outX = pts[0][0]; outY = pts[0][1]; return; }

            float target = t * ps.Total;
            int lo = 0, hi = n - 1;
            while (hi - lo > 1)
            {
                int mid = (lo + hi) >> 1;
                if (ps.Cum[mid] <= target) lo = mid; else hi = mid;
            }
            float seg = ps.Cum[hi] - ps.Cum[lo];
            float localT = seg > 0.0001f ? Math.Max(0f, Math.Min(1f, (target - ps.Cum[lo]) / seg)) : 0f;
            outX = ps.X[lo] + (ps.X[hi] - ps.X[lo]) * localT;
            outY = ps.Y[lo] + (ps.Y[hi] - ps.Y[lo]) * localT;
        }

        /// <summary>
        /// Ty so quang duong tren man hinh cua LAN (lech ngang) so voi duong giua tai tien do t: o khuc cua lan ngoai di xa hon (>1), lan trong gan hon (<1).
        /// Chia toc do tien do cho ty so nay de quai o moi lan deu di cung toc do tren man hinh (khong 'tang toc' o khuc cua).
        /// </summary>
        public static float LaneSpeedRatio(float[][] pts, float t, float lane, float aspect)
        {
            if (Math.Abs(lane) < 0.0001f || pts == null || pts.Length < 2) return 1f;
            float asp = aspect > 0.2f ? aspect : (9f / 16f);
            float t0 = Math.Max(0f, t - 0.01f), t1 = Math.Min(1f, t + 0.01f);
            float cx0, cy0, cx1, cy1, lx0, ly0, lx1, ly1;
            EvaluateMapPath(pts, t0, out cx0, out cy0);
            EvaluateMapPath(pts, t1, out cx1, out cy1);
            EvaluateMapPathLane(pts, t0, lane, aspect, out lx0, out ly0);
            EvaluateMapPathLane(pts, t1, lane, aspect, out lx1, out ly1);
            double dc = Math.Sqrt((cx1 - cx0) * (cx1 - cx0) + (cy1 - cy0) * asp * ((cy1 - cy0) * asp));
            double dl = Math.Sqrt((lx1 - lx0) * (lx1 - lx0) + (ly1 - ly0) * asp * ((ly1 - ly0) * asp));
            if (dc < 1e-6) return 1f;
            return (float)Math.Max(0.6, Math.Min(2.5, dl / dc));
        }

        /// <summary>Do lech ngang moi lan duong (-1: lan trai, 0: giua, +1: lan phai) theo phap tuyen duong cong.</summary>
        public const float RoadLaneOffset = 0.027f;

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

        // ---------- 25 MAP x 3 WAVE CO DINH (so lieu tu mo phong kinh te .claudetools/BalanceSim, xem docs/GAME_DESIGN_TBD.md) ----------
        /// <summary>Thoi gian (giay) quai di het 1 duong cua map: map co 23s; map BANG (6..10) duong ngan hon nen cham hon 1.45 lan (~33s) de quai khong toi thanh qua nhanh.</summary>
        public static float TravelSeconds(int mapId)
        {
            return 23f;   // moi map nhu nhau (duong map bang duoc ve DAI va bam sat ngach nen khong can ha toc do)
        }

        /// <summary>Tong so map theo thiet ke (hien moi co 5 Ban Do that, TotalMaps tang dan khi them map).</summary>
        public const int DesignMapCount = 25;

        /// <summary>
        /// Mau 1 quai thuong (HpMul = 1) o Wave 1 cua tung map 1..25. Duoc dieu chinh de nguoi choi (chia deu vang cho 4 chi so nang cap)
        /// mat ~2.5 chu ky wave o map 1 va ~10 chu ky o map 25 (nguoi choi THUA nhieu roi cay vang) truoc khi du suc qua map (THAP BI XOA MOI MAP nen ghep lai tu dau).
        /// </summary>
        private static readonly double[] MapHpTable =
        {
            101, 132, 147, 181, 205, 242, 267, 301, 338, 377,
            405, 443, 487, 511, 566, 582, 615, 636, 669, 683,
            726, 781, 819, 872, 894,
        };

        private const double WaveHpStep = 0.15;      // Wave w: x(1 + 0.15 * (w-1))
        private const double GoldPerHp = 0.03;       // vang roi = 3% mau quai, TINH THEO TUNG CON QUAI BI GIET (boss x1.6 vang/mau): tong ~200k vang / 25 map, cuoi game moi gan day cap nang cap

        private static double MapHp(int mapId)
        {
            return MapHpTable[Math.Max(1, Math.Min(MapHpTable.Length, mapId)) - 1];
        }

        /// <summary>Wave co dinh (1..3) cua map: so quai tang dan theo map, khoang cach spawn ngan dan. Wave 2 co Mini-Boss, Wave 3 co Boss man.</summary>
        public static WaveDef GetWaveDef(int mapId, int wave)
        {
            int k = Math.Max(1, Math.Min(DesignMapCount, mapId));
            int w = Math.Max(1, Math.Min(WavesPerMap, wave));
            double[] baseCount = { 7, 9, 10 };
            int count = (int)Math.Round(baseCount[w - 1] * (1.0 + 0.045 * (k - 1)));
            float gap = (float)Math.Max(0.55, 1.45 - 0.035 * (k - 1) - 0.10 * (w - 1));
            switch (w)
            {
                case 1: return new WaveDef(1, count, gap, 0, 1);
                case 2: return new WaveDef(2, count, gap, 0, 3, hasMiniBoss: true);
                default: return new WaveDef(3, count, gap, 0, 3, hasFinalBoss: true);
            }
        }

        /// <summary>Mau quai co dinh theo (Map 1..25, Wave 1..3). Quai thuong: HpMul cua loai chi dao dong ~35% quanh 1.0 de khop mo phong.</summary>
        public static BigInteger FixedMonsterHp(int mapId, int wave, int loopCount, float typeHpMul, bool isMiniBoss, bool isFinalBoss)
        {
            double loopFactor = 1.0 + 0.35 * Math.Max(0, loopCount - 1);
            double waveFactor = 1.0 + WaveHpStep * Math.Max(0, wave - 1);
            double mul = isFinalBoss ? 4.5 : (isMiniBoss ? 3.2 : 1.0 + 0.35 * (Math.Max(0.5, typeHpMul) - 1.0));
            BigInteger hp = NumberFormat.FromDouble(Math.Round(MapHp(mapId) * loopFactor * waveFactor * mul));
            return hp < 30 ? new BigInteger(30) : hp;
        }

        /// <summary>
        /// Vang roi THUAN THEO SO QUAI GIET (Map, Wave, loai quai) * he so vang nang cap/Relic/Ad.
        /// = 3% mau quai thuong cua map (Mini-Boss x5.12, Boss man x7.2), khong phu thuoc DPS thap.
        /// </summary>
        public static BigInteger FixedMonsterGold(int mapId, int wave, int loopCount, bool isMiniBoss, bool isFinalBoss, double goldMult)
        {
            double loopFactor = 1.0 + 0.25 * Math.Max(0, loopCount - 1);
            double waveFactor = 1.0 + WaveHpStep * Math.Max(0, wave - 1);
            double bossMul = isFinalBoss ? 7.2 : (isMiniBoss ? 5.12 : 1.0);
            BigInteger g = NumberFormat.FromDouble(Math.Round(MapHp(mapId) * GoldPerHp * loopFactor * waveFactor * bossMul * Math.Max(1.0, goldMult)));
            return g < 3 ? new BigInteger(3) : g;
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
