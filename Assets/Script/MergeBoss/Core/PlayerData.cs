using System;
using System.Collections.Generic;
using UnityEngine;
using BigInteger = System.Numerics.BigInteger;

namespace MergeBoss.Core
{
    /// <summary>Single source of truth cua nguoi choi. Gold CO THE AM (thanh bi pha).</summary>
    public sealed class PlayerData
    {
        public BigInteger Gold;
        public BigInteger RunGoldEarned;     // Tong vang kiem duoc trong vong hien tai (de tinh Huan Chuong Prestige)
        public BigInteger Medals;            // Tien te Prestige vinh vien (KHONG mat khi Reset)
        public int Gems = GameBalance.InitialGems;       // Kim cuong (Premium currency - vinh vien)
        public int Shards = GameBalance.InitialShards;   // Da cuong hoa (Hero & Gear currency - vinh vien)
        public int HeroLevel = 1;                        // Cap do tuong Aldric (tuong thich save cu)
        public int SelectedHero;                         // 0..3 (HeroId dang ra tran)
        public int[] HeroLevels = new int[] { 1, 0, 0, 0 }; // 0 = chua mo khoa, 1..50 = da mo khoa
        public bool AutoSkillEnabled;                    // Tu dong tung chieu Hero khi day 100% (cho nguoi choi luoi)
        public int[] GearRarity = new int[GameBalance.GearSlotCount]; // 0=trong, 1=Common..4=Legendary
        public int[] GearLevel = new int[GameBalance.GearSlotCount];  // 0..20
        public int HighestStorySeen;                     // 0..9 (cac doan cot truyen da xem & nhan thuong)
        public int TutorialStep;                         // 0 = chua bat dau, 1..7 = dang huong dan tung buoc, 8 = hoan thanh (MergeGame.TutorialDone)
        public int UnlockStage;                          // MO KHOA DAN: 0 = moi vao, 1 = thua lan 1 (NANG CAP), 2 = thua lan 2 (TUONG), 3 = qua Man 1 (nhiem vu, ruong, quang cao...)
        public bool AllUnlocked;                         // true sau khi qua huong dan (hoac save cu): mo het tinh nang
        public int Chapter = 1;              // Vong lap chien dich (1 = thuong, 2+ = Endless)
        public int CurrentMap = 1;           // 1..5 (Green Meadow, Golden Steppe, Frozen Valley, Shadow Forest, Volcano Lava)
        public int HighestMapUnlocked = 1;   // 1..5 (mo Map ke tiep sau khi thang Wave 10/10!)
        public int CurrentWave = 1;          // 1..10 Wave co dinh cua Map hien tai
        public int Lives = GameBalance.MaxLives; // 10 mau thanh (het mau tu dong nhay ve Wave 1 cay tien!)
        public bool MapCleared;              // true khi da thang Wave 10/10 cua Map hien tai -> hien nut NEXT MAP!
        public int UnlockedSlots = GameBalance.InitialUnlockedSlots;
        public int[] SlotTiers = new int[GameBalance.TotalSlots]; // 0 = trong
        public int HighestBossCleared;       // so Boss da ha o Map hien tai (0..MapMaxBoss)
        public int HighestTierReached = 1;   // "Era": quyet dinh the loai/cap quai duoc mo
        public int[] UpgradeLevels = new int[GameBalance.UpgradeCount];
        public int[] MetaUpgradeLevels = new int[GameBalance.MetaUpgradeCount];
        public float SpawnTimer;
        public BigInteger DefenseRemainingHp = GameBalance.DefenseTargetHp(1);  // Map 1: Thanh tien do day lui dot xam luoc
        public BigInteger EnemyFortressHp = GameBalance.EnemyFortressMaxHp(1);  // Map 2: Thanh mau lon Thanh Dich
        public int PhaseMilestonesClaimed; // 0..3 (moc 75%, 50%, 25% cua pha hien tai)
        public long LastOnlineUnix;
        public string PlayerName = "CHỈ HUY";
        public string PlayerId = "";
        public int PlayerAvatarIndex;
        public string LastSaveTime = "";

        // Shop v2 (Pity, 6 Co Vat Thap, Goi Qua) & Hero v2 (Skills, Skins, Color-Coded Runes)
        public int GachaPity;
        public int[] TowerRelicLevels = new int[GameBalance.TowerRelicCount];
        public bool StarterPackClaimed;
        public string LastDailyDealDate = "";
        public string LastAdChestDate = "";
        public int GuideStep;      // huong dan TIEP SAU qua tan thu: 0 = chua bat dau, 1..N = dang lam, 100 = xong (xem GuideDirector)
        public int GuideRuneA;     // 2 Rune giong nhau tang cho buoc huong dan ghep / cuong hoa
        public int GuideRuneB;
        public int[] HeroSkillLevels = new int[GameBalance.HeroCount * GameBalance.HeroSkillsPerHero];
        public int[] HeroSelectedSkins = new int[GameBalance.HeroCount];
        public int[] HeroOwnedSkinMasks = new int[] { 1, 1, 1, 1 };
        public int[] HeroRuneSlots = new int[GameBalance.HeroCount * GameBalance.HeroRuneSlotCount];
        public List<RuneItem> RuneBag = new List<RuneItem>();
        public int NextRuneId = 1;

        public void EnsureDefaults()
        {
            if (SlotTiers == null || SlotTiers.Length != GameBalance.TotalSlots)
            {
                var arr = new int[GameBalance.TotalSlots];
                if (SlotTiers != null)
                {
                    for (int i = 0; i < SlotTiers.Length && i < arr.Length; i++) arr[i] = SlotTiers[i];
                }
                SlotTiers = arr;
            }
            UnlockedSlots = Mathf.Clamp(UnlockedSlots, GameBalance.InitialUnlockedSlots, GameBalance.MapSlotCount(CurrentMap));

            if (TowerRelicLevels == null || TowerRelicLevels.Length != GameBalance.TowerRelicCount)
                TowerRelicLevels = new int[GameBalance.TowerRelicCount];
            if (HeroSkillLevels == null || HeroSkillLevels.Length != GameBalance.HeroCount * GameBalance.HeroSkillsPerHero)
                HeroSkillLevels = new int[GameBalance.HeroCount * GameBalance.HeroSkillsPerHero];
            for (int h = 0; h < GameBalance.HeroCount; h++)
            {
                int hlv = (HeroLevels != null && h < HeroLevels.Length) ? Mathf.Clamp(HeroLevels[h], h == 0 ? 1 : 0, GameBalance.HeroMaxLevel) : (h == 0 ? 1 : 0);
                if (HeroLevels != null && h < HeroLevels.Length) HeroLevels[h] = hlv;
                int spent = 0;
                int bIdx = h * GameBalance.HeroSkillsPerHero;
                for (int s = 0; s < GameBalance.HeroSkillsPerHero; s++)
                {
                    HeroSkillLevels[bIdx + s] = Mathf.Clamp(HeroSkillLevels[bIdx + s], 0, GameBalance.HeroSkillMaxLevel);
                    spent += HeroSkillLevels[bIdx + s];
                }
                // Neu tu save cu da vuot qua so diem cua Cap 1..9 -> tra lai toan bo diem de nguoi choi tu chon mo 3 skill!
                if (spent > hlv)
                {
                    for (int s = 0; s < GameBalance.HeroSkillsPerHero; s++) HeroSkillLevels[bIdx + s] = 0;
                }
            }
            HeroLevel = HeroLevels != null && HeroLevels.Length > 0 ? HeroLevels[0] : 1;

            if (HeroSelectedSkins == null || HeroSelectedSkins.Length != GameBalance.HeroCount)
                HeroSelectedSkins = new int[GameBalance.HeroCount];
            if (HeroOwnedSkinMasks == null || HeroOwnedSkinMasks.Length != GameBalance.HeroCount)
                HeroOwnedSkinMasks = new int[] { 1, 1, 1, 1 };
            for (int i = 0; i < HeroOwnedSkinMasks.Length; i++)
                HeroOwnedSkinMasks[i] |= 1;

            if (HeroRuneSlots == null || HeroRuneSlots.Length != GameBalance.HeroCount * GameBalance.HeroRuneSlotCount)
                HeroRuneSlots = new int[GameBalance.HeroCount * GameBalance.HeroRuneSlotCount];

            if (RuneBag == null) RuneBag = new List<RuneItem>();
            if (RuneBag.Count == 0)
            {
                // Nguoi choi moi KHONG co san Rune nao: Rune dau tien den tu huong dan (ruong mien phi dau tien + 2 Rune dac cach)
                if (NextRuneId < 1) NextRuneId = 1;
            }
            else
            {
                int maxId = 0;
                for (int i = 0; i < RuneBag.Count; i++)
                    if (RuneBag[i] != null && RuneBag[i].id > maxId) maxId = RuneBag[i].id;
                if (NextRuneId <= maxId) NextRuneId = maxId + 1;
            }
        }

        public static PlayerData CreateNew()
        {
            var d = new PlayerData();
            d.EnsureDefaults();
            return d;
        }

        [Serializable]
        public sealed class Dto
        {
            public string gold = "0";
            public string runGoldEarned = "0";
            public string medals = "0";
            public int gems = -1;
            public int shards = -1;
            public int heroLevel = 1;
            public int selectedHero;
            public int[] heroLevels;
            public bool autoSkillEnabled;
            public int[] gearRarity;
            public int[] gearLevel;
            public int highestStorySeen;
            public int tutorialStep;
            public int unlockStage;
            public bool allUnlocked;
        public int tutorialVersion;   // 2 = bai huong dan 7 buoc moi (save cu: buoc >= 5 nghia la da xong)
            public int chapter = 1;
            public int currentMap = 1;
            public int highestMapUnlocked = 1;
            public int currentWave = 1;
            public int lives = GameBalance.MaxLives;
            public bool mapCleared;
            public int unlockedSlots = GameBalance.InitialUnlockedSlots;
            public int[] slotTiers;
            public int highestBossCleared;
            public int highestTierReached = 1;
            public int[] upgradeLevels;
            public int[] metaUpgradeLevels;
            public float spawnTimer;
            public string defenseRemainingHp;
            public string enemyFortressHp;
            public int phaseMilestonesClaimed;
            public long lastOnlineUnix;
            public string playerName = "CHỈ HUY";
            public string playerId = "";
            public int playerAvatarIndex;
            public string lastSaveTime = "";
            public int gachaPity;
            public int[] towerRelicLevels;
            public bool starterPackClaimed;
            public string lastDailyDealDate = "";
            public string lastAdChestDate = "";
            public int guideStep;
            public int guideRuneA;
            public int guideRuneB;
            public int[] heroSkillLevels;
            public int[] heroSelectedSkins;
            public int[] heroOwnedSkinMasks;
            public int[] heroRuneSlots;
            public RuneItem[] runeBag;
            public int nextRuneId = 1;
        }

        public string ToJson()
        {
            var dto = new Dto
            {
                gold = Gold.ToString(),
                runGoldEarned = RunGoldEarned.ToString(),
                medals = Medals.ToString(),
                gems = Gems,
                shards = Shards,
                heroLevel = HeroLevels != null && HeroLevels.Length > 0 ? HeroLevels[0] : HeroLevel,
                selectedHero = SelectedHero,
                heroLevels = HeroLevels,
                autoSkillEnabled = AutoSkillEnabled,
                gearRarity = GearRarity,
                gearLevel = GearLevel,
                highestStorySeen = HighestStorySeen,
                tutorialStep = TutorialStep,
                tutorialVersion = 4,
                unlockStage = UnlockStage,
                allUnlocked = AllUnlocked,
                chapter = Chapter,
                currentMap = CurrentMap,
                highestMapUnlocked = HighestMapUnlocked,
                currentWave = CurrentWave,
                lives = Lives,
                mapCleared = MapCleared,
                unlockedSlots = UnlockedSlots,
                slotTiers = SlotTiers,
                highestBossCleared = HighestBossCleared,
                highestTierReached = HighestTierReached,
                upgradeLevels = UpgradeLevels,
                metaUpgradeLevels = MetaUpgradeLevels,
                spawnTimer = SpawnTimer,
                defenseRemainingHp = DefenseRemainingHp.ToString(),
                enemyFortressHp = EnemyFortressHp.ToString(),
                phaseMilestonesClaimed = PhaseMilestonesClaimed,
                lastOnlineUnix = LastOnlineUnix,
                playerName = PlayerName,
                playerId = PlayerId,
                playerAvatarIndex = PlayerAvatarIndex,
                lastSaveTime = LastSaveTime,
                gachaPity = GachaPity,
                towerRelicLevels = TowerRelicLevels,
                starterPackClaimed = StarterPackClaimed,
                lastDailyDealDate = LastDailyDealDate,
                lastAdChestDate = LastAdChestDate,
                guideStep = GuideStep,
                guideRuneA = GuideRuneA,
                guideRuneB = GuideRuneB,
                heroSkillLevels = HeroSkillLevels,
                heroSelectedSkins = HeroSelectedSkins,
                heroOwnedSkinMasks = HeroOwnedSkinMasks,
                heroRuneSlots = HeroRuneSlots,
                runeBag = RuneBag != null ? RuneBag.ToArray() : new RuneItem[0],
                nextRuneId = NextRuneId,
            };
            return JsonUtility.ToJson(dto);
        }

        public static PlayerData FromJson(string json)
        {
            var dto = JsonUtility.FromJson<Dto>(json);
            if (dto == null) return null;

            var d = new PlayerData();
            d.Gold = NumberFormat.Parse(dto.gold, BigInteger.Zero);
            d.RunGoldEarned = NumberFormat.Parse(dto.runGoldEarned, BigInteger.Zero);
            if (d.RunGoldEarned.Sign < 0) d.RunGoldEarned = BigInteger.Zero;
            d.Medals = NumberFormat.Parse(dto.medals, BigInteger.Zero);
            if (d.Medals.Sign < 0) d.Medals = BigInteger.Zero;
            d.Gems = dto.gems < 0 ? GameBalance.InitialGems : dto.gems;
            d.Shards = dto.shards < 0 ? GameBalance.InitialShards : dto.shards;
            d.HeroLevel = Mathf.Clamp(dto.heroLevel <= 0 ? 1 : dto.heroLevel, 1, GameBalance.HeroMaxLevel);
            d.HeroLevels = new int[GameBalance.HeroCount];
            for (int i = 0; i < GameBalance.HeroCount; i++)
            {
                int lv = (dto.heroLevels != null && i < dto.heroLevels.Length) ? dto.heroLevels[i] : (i == 0 ? d.HeroLevel : 0);
                d.HeroLevels[i] = i == 0 ? Mathf.Clamp(lv <= 0 ? 1 : lv, 1, GameBalance.HeroMaxLevel) : Mathf.Clamp(lv, 0, GameBalance.HeroMaxLevel);
            }
            d.HeroLevel = d.HeroLevels[0];
            d.SelectedHero = Mathf.Clamp(dto.selectedHero, 0, GameBalance.HeroCount - 1);
            if (d.HeroLevels[d.SelectedHero] <= 0) d.SelectedHero = 0;
            d.AutoSkillEnabled = dto.autoSkillEnabled;
            d.HighestStorySeen = Mathf.Clamp(dto.highestStorySeen, 0, GameBalance.StoryBeats.Length);
            int savedTut = dto.tutorialStep;
            if (dto.tutorialVersion < 2 && savedTut >= 5) savedTut = MergeGame.TutorialDone;
            else if (dto.tutorialVersion < 3 && savedTut >= 8) savedTut = MergeGame.TutorialDone;   // v3: them buoc CUA HANG (buoc 7), qua tan thu thanh buoc 8, xong = 9
            d.TutorialStep = Mathf.Clamp(savedTut, 0, MergeGame.TutorialDone);
            d.UnlockStage = dto.tutorialVersion < 4 ? 3 : Mathf.Clamp(dto.unlockStage, 0, 3);
            d.AllUnlocked = dto.allUnlocked || dto.tutorialVersion < 4;   // v4: mo khoa dan. Save cu mo het
            for (int i = 0; i < d.GearRarity.Length; i++)
            {
                int r = (dto.gearRarity != null && i < dto.gearRarity.Length) ? dto.gearRarity[i] : 0;
                d.GearRarity[i] = Mathf.Clamp(r, 0, 4);
                int glv = (dto.gearLevel != null && i < dto.gearLevel.Length) ? dto.gearLevel[i] : 0;
                d.GearLevel[i] = d.GearRarity[i] > 0 ? Mathf.Clamp(glv, 0, GameBalance.GearMaxLevel) : 0;
            }
            d.Chapter = Mathf.Max(1, dto.chapter <= 0 ? 1 : dto.chapter);
            d.HighestMapUnlocked = Mathf.Clamp(dto.highestMapUnlocked <= 0 ? 1 : dto.highestMapUnlocked, 1, GameBalance.TotalMaps);
            d.CurrentMap = Mathf.Clamp(dto.currentMap <= 0 ? 1 : dto.currentMap, 1, d.HighestMapUnlocked);
            d.CurrentWave = Mathf.Clamp(dto.currentWave <= 0 ? 1 : dto.currentWave, 1, GameBalance.WavesPerMap);
            d.Lives = Mathf.Clamp(dto.lives <= 0 ? GameBalance.MaxLives : dto.lives, 1, GameBalance.MaxLives);
            d.MapCleared = dto.mapCleared;
            d.UnlockedSlots = Mathf.Clamp(dto.unlockedSlots, GameBalance.InitialUnlockedSlots, GameBalance.MapSlotCount(d.CurrentMap));
            d.HighestBossCleared = Mathf.Clamp(dto.highestBossCleared, 0, GameBalance.MapMaxBoss(d.CurrentMap));
            d.HighestTierReached = Mathf.Clamp(dto.highestTierReached, 1, GameBalance.MaxTier);
            d.SpawnTimer = Mathf.Max(0f, dto.spawnTimer);
            d.PhaseMilestonesClaimed = Mathf.Clamp(dto.phaseMilestonesClaimed, 0, 3);
            d.LastOnlineUnix = dto.lastOnlineUnix;
            d.PlayerName = (string.IsNullOrWhiteSpace(dto.playerName) || dto.playerName == "COMMANDER") ? "CHỈ HUY" : dto.playerName.Trim();
            d.PlayerId = dto.playerId ?? "";
            d.PlayerAvatarIndex = Mathf.Clamp(dto.playerAvatarIndex, 0, GameBalance.PlayerAvatarCount - 1);
            d.LastSaveTime = dto.lastSaveTime ?? "";

            BigInteger maxDef = GameBalance.DefenseTargetHp(d.Chapter);
            if (string.IsNullOrEmpty(dto.defenseRemainingHp))
            {
                d.DefenseRemainingHp = maxDef;
            }
            else
            {
                BigInteger parsed = NumberFormat.Parse(dto.defenseRemainingHp, maxDef);
                if (parsed.Sign < 0) parsed = BigInteger.Zero;
                if (parsed > maxDef) parsed = maxDef;
                d.DefenseRemainingHp = parsed;
            }
            if (d.CurrentMap == 1 && d.DefenseRemainingHp.Sign <= 0)
                d.HighestMapUnlocked = Mathf.Max(d.HighestMapUnlocked, 2);

            BigInteger maxFort = GameBalance.EnemyFortressMaxHp(d.Chapter);
            if (string.IsNullOrEmpty(dto.enemyFortressHp))
            {
                d.EnemyFortressHp = maxFort;
            }
            else
            {
                BigInteger parsed = NumberFormat.Parse(dto.enemyFortressHp, maxFort);
                if (parsed.Sign < 0) parsed = BigInteger.Zero;
                if (parsed > maxFort) parsed = maxFort;
                d.EnemyFortressHp = parsed;
            }

            for (int i = 0; i < d.SlotTiers.Length; i++)
            {
                int t = (dto.slotTiers != null && i < dto.slotTiers.Length) ? dto.slotTiers[i] : 0;
                d.SlotTiers[i] = (i < d.UnlockedSlots) ? Mathf.Clamp(t, 0, GameBalance.MaxTier) : 0;
                d.HighestTierReached = Mathf.Max(d.HighestTierReached, d.SlotTiers[i]);
            }
            for (int i = 0; i < d.UpgradeLevels.Length; i++)
            {
                int lv = (dto.upgradeLevels != null && i < dto.upgradeLevels.Length) ? dto.upgradeLevels[i] : 0;
                d.UpgradeLevels[i] = Mathf.Clamp(lv, 0, GameBalance.UpgradeMaxLevel((UpgradeId)i));
            }
            for (int i = 0; i < d.MetaUpgradeLevels.Length; i++)
            {
                int lv = (dto.metaUpgradeLevels != null && i < dto.metaUpgradeLevels.Length) ? dto.metaUpgradeLevels[i] : 0;
                d.MetaUpgradeLevels[i] = Mathf.Clamp(lv, 0, GameBalance.MetaUpgrades[i].MaxLevel);
            }

            d.GachaPity = Mathf.Clamp(dto.gachaPity, 0, GameBalance.GachaPityThreshold);
            d.StarterPackClaimed = dto.starterPackClaimed;
            d.LastDailyDealDate = dto.lastDailyDealDate ?? "";
            d.LastAdChestDate = dto.lastAdChestDate ?? "";
            d.GuideStep = (dto.tutorialVersion < 4 && dto.guideStep == 0) ? 100 : dto.guideStep;   // save cu: coi nhu da xong chuoi huong dan (khong khoa chi tieu)
            d.GuideRuneA = dto.guideRuneA;
            d.GuideRuneB = dto.guideRuneB;
            if (dto.towerRelicLevels != null)
            {
                for (int i = 0; i < d.TowerRelicLevels.Length && i < dto.towerRelicLevels.Length; i++)
                    d.TowerRelicLevels[i] = Mathf.Clamp(dto.towerRelicLevels[i], 0, GameBalance.TowerRelicMaxLevel);
            }
            if (dto.heroSkillLevels != null)
            {
                for (int i = 0; i < d.HeroSkillLevels.Length && i < dto.heroSkillLevels.Length; i++)
                    d.HeroSkillLevels[i] = Mathf.Clamp(dto.heroSkillLevels[i], 0, GameBalance.HeroSkillMaxLevel);
            }
            if (dto.heroOwnedSkinMasks != null)
            {
                for (int i = 0; i < d.HeroOwnedSkinMasks.Length && i < dto.heroOwnedSkinMasks.Length; i++)
                    d.HeroOwnedSkinMasks[i] = dto.heroOwnedSkinMasks[i] | 1;
            }
            if (dto.heroSelectedSkins != null)
            {
                for (int i = 0; i < d.HeroSelectedSkins.Length && i < dto.heroSelectedSkins.Length; i++)
                {
                    int sk = Mathf.Clamp(dto.heroSelectedSkins[i], 0, GameBalance.HeroSkinsPerHero - 1);
                    if ((d.HeroOwnedSkinMasks[i] & (1 << sk)) == 0) sk = 0;
                    d.HeroSelectedSkins[i] = sk;
                }
            }
            if (dto.runeBag != null && dto.runeBag.Length > 0)
            {
                d.RuneBag = new List<RuneItem>(dto.runeBag.Length);
                for (int i = 0; i < dto.runeBag.Length; i++)
                {
                    RuneItem item = dto.runeBag[i];
                    if (item == null || item.id <= 0) continue;
                    item.type = Mathf.Clamp(item.type, 0, GameBalance.RuneTypeCount - 1);
                    item.level = Mathf.Clamp(item.level, 1, GameBalance.RuneMaxLevel);
                    item.stars = Mathf.Clamp(item.stars, 3, GameBalance.RuneMaxStars);
                    d.RuneBag.Add(item);
                }
                d.NextRuneId = Mathf.Max(1, dto.nextRuneId);
                if (dto.heroRuneSlots != null)
                {
                    for (int i = 0; i < d.HeroRuneSlots.Length && i < dto.heroRuneSlots.Length; i++)
                        d.HeroRuneSlots[i] = Mathf.Max(0, dto.heroRuneSlots[i]);
                }
            }
            d.EnsureDefaults();
            return d;
        }
    }

    /// <summary>Luu/tai PlayerData bang PlayerPrefs (JSON).</summary>
    public static class SaveService
    {
        const string Key = "MIB_PROTO_SAVE_V2"; // giu key cu de khong mat tien do choi thu
        const string CloudKey = "MIB_CLOUD_BACKUP_V1";

        public static PlayerData Load()
        {
            if (!PlayerPrefs.HasKey(Key)) return null;
            try
            {
                return PlayerData.FromJson(PlayerPrefs.GetString(Key));
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Save] Save hong, tao moi: " + e.Message);
                return null;
            }
        }

        public static void Save(PlayerData data)
        {
            PlayerPrefs.SetString(Key, data.ToJson());
            PlayerPrefs.Save();
        }

        public static bool HasCloudBackup()
        {
            return PlayerPrefs.HasKey(CloudKey);
        }

        public static void SaveCloudBackup(PlayerData data)
        {
            data.LastSaveTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            string json = data.ToJson();
            PlayerPrefs.SetString(CloudKey, json);
            PlayerPrefs.SetString(Key, json);
            PlayerPrefs.Save();
        }

        public static PlayerData LoadCloudBackup()
        {
            if (!PlayerPrefs.HasKey(CloudKey)) return null;
            try
            {
                return PlayerData.FromJson(PlayerPrefs.GetString(CloudKey));
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Save] Cloud backup hong: " + e.Message);
                return null;
            }
        }

        public static void Delete()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }
    }
}
