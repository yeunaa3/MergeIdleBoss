using MergeBoss.Core;
using UnityEngine;

namespace MergeBoss.Data
{
    /// <summary>
    /// Sprite dong (theo tier / theo man / theo loai quai) + mau. Khi co art that chi can thay sprite trong asset nay.
    /// </summary>
    [CreateAssetMenu(menuName = "MergeBoss/Art Config", fileName = "ArtConfig")]
    public sealed class ArtConfig : ScriptableObject
    {
        public Sprite[] Towers = new Sprite[10];           // Anh ghep hoan chinh (De+Dau) cho Ghost / Preview
        public Sprite[] TowerBases = new Sprite[10];       // De co dinh cho thap tach 2 phan (T1,2,3,5,7,8)
        public Sprite[] TowerFrames = new Sprite[80];      // 10 cap Thap x 8 Frame MAT TRUOC (Top-only neu tach 2 phan)
        public Sprite[] TowerBackFrames = new Sprite[80];  // 10 cap Thap x 8 Frame MAT LUNG (4 huong!)
        public bool[] TowerSplitFlags = new bool[10];      // true = De co dinh + Phan tren quay 4 huong doc lap!
        public Sprite[] MonstersFront = new Sprite[32];    // 32 loai quai Empire Warriors MAT TRUOC
        public Sprite[] MonstersBack = new Sprite[32];     // 32 loai quai Empire Warriors MAT LUNG
        // Canh chuyen man "hanh trinh" (5 chu de) + canh mo ruong
        public Sprite[] SkillIcons = new Sprite[4];   // Icon ky nang chu dong cua 4 tuong (Aldric, Sylva, Aelin, Vexia)
        public Sprite IconGearSprite;                 // Banh rang CAI DAT (khong nen, khong chu)
        public Sprite IconAdSprite;                   // Icon quang cao (tivi + play + nhan AD)
        public Sprite IconArenaSprite;                // Icon nut DAU TRUONG (hai kiem bat cheo + cup)
        public Sprite ArenaBgSprite;                  // Nen san dau Dau Truong (do hoa pixel)
        public Sprite[] TransSky = new Sprite[5];
        public Sprite[] TransHills = new Sprite[5];
        public Sprite[] TransTrees = new Sprite[5];
        public Sprite[] TransRoad = new Sprite[5];
        public Sprite[] TransClouds = new Sprite[5];
        public Sprite[] TransProps = new Sprite[5];
        public Sprite[] TransFar = new Sprite[5];
        public Sprite TransSign;
        public Sprite TransParticle;
        public Sprite RevealRays;
        public Sprite RevealSparkle;
        public Sprite[] MonstersFrontWalkB = new Sprite[32]; // Quai: buoc chan thu 2 (mat truoc)
        public Sprite[] MonstersBackWalkB = new Sprite[32];  // Quai: buoc chan thu 2 (mat lung)
        public Sprite[] MonstersWindup = new Sprite[32];     // Quai: tu the GONG DON (chuan bi danh / tu phep)
        public Sprite[] MonstersPunch = new Sprite[32];      // Quai: tu the VUNG DON (chem / phong phep)
        public Sprite[] MapBossesFront = new Sprite[5];    // 5 Boss Ban Do Ultra-HD 96x96 frame 0 MAT TRUOC
        public Sprite[] MapBossesBack = new Sprite[5];     // 5 Boss Ban Do Ultra-HD 96x96 frame 0 MAT LUNG
        public Sprite[] MapBossFramesFront = new Sprite[40]; // 5 Boss x 8 frame (0..3 Walk, 4..7 Skill) MAT TRUOC
        public Sprite[] MapBossFramesBack = new Sprite[40];  // 5 Boss x 8 frame (0..3 Walk, 4..7 Skill) MAT LUNG
        public Sprite[] Barracks = new Sprite[10];    // Map 2: Doanh trai linh (index = tier - 1)
        public Sprite[] Soldiers = new Sprite[10];  // Map 2: 10 loai linh tuong ung 10 cap Doanh trai
        public Sprite[] Bosses = new Sprite[45];    // index = (stage - 1) % Length (5 dang x 9 mau)
        public Color[] TowerColors = new Color[10];
        public Color[] BossColors = new Color[9];   // index = (stage - 1) % Length
        public Sprite ProjectileSprite;
        public Sprite ArrowSprite;
        public Sprite BoulderSprite;
        public Sprite FireballSprite;
        public Sprite IceBoltSprite;
        public Sprite RingSprite;
        public Sprite SlashSprite;
        public Sprite CoinSprite;
        public Sprite HeroSprite;
        public Sprite[] Heroes = new Sprite[4];
        public Sprite[] HeroFrames = new Sprite[64];       // 4 Tuong x 16 frame (0..3 Idle, 4..7 Walk, 8..11 Attack, 12..15 Skill)
        public Sprite[] HeroAvatars = new Sprite[4];       // 4 Avatar can mat Hero (hinh vuong bo goc cho Roster & Info)
        public Sprite[] HeroCircleAvatars = new Sprite[4]; // 4 Avatar can mat Hero (hinh tron cho HUD goc duoi-trai)
        public Sprite[] PlayerAvatars = new Sprite[4];     // 4 Avatar tai khoan nguoi choi hinh tron
        public Sprite GemSprite;
        public Sprite ShardSprite;
        public Sprite ChestSprite;
        public Sprite HandSprite;
        public Sprite HighlightFrameSprite;
        public Sprite SlotPadOpenSprite;
        public Sprite SlotPadLockedSprite;

        [Header("5 Ban Do Full-Screen (Co Xanh, Co Vang, Tuyet, Rung Dem, Lava) & Pads")]
        public Sprite[] MapSprites = new Sprite[5];
        public Sprite[] MapPadsOpen = new Sprite[5];
        public Sprite[] MapPadsLocked = new Sprite[5];

        [Header("Bo Icon Giao Dien Nen Den (Empire Warriors Style)")]
        public Sprite IconUpdateSprite;
        public Sprite IconHeroSprite;
        public Sprite IconShopSprite;
        public Sprite IconSettingsSprite;
        public Sprite IconHeartSprite;
        public Sprite IconSkullSprite;
        public Sprite IconPurpleGemSprite;
        public Sprite IconCrownSprite;
        public Sprite IconStatSword;
        public Sprite IconStatSpeed;
        public Sprite IconStatTarget;
        public Sprite IconStatShield;
        public Sprite RangeCircleSprite;

        [Header("Pixel-Art Shop v2 (3 Ruong, 6 Co Vat, Thuoc, Qua) & Hero v2 (6 An Thach, 4 Tab, Khoa)")]
        public Sprite ChestWoodSprite;
        public Sprite ChestSilverSprite;
        public Sprite ChestRoyalSprite;
        public Sprite ChestGoldSprite;
        public Sprite[] ChestOpenSprites = new Sprite[4];   // 0 Go, 1 Bac, 2 Vang, 3 Hoang Kim (da mo)

        /// <summary>Ruong dong theo hang: 0 Go, 1 Bac, 2 Vang, 3 Hoang Kim.</summary>
        public Sprite ChestClosed(int tier)
        {
            switch (tier)
            {
                case 0: return ChestWoodSprite;
                case 1: return ChestSilverSprite;
                case 2: return ChestGoldSprite != null ? ChestGoldSprite : ChestSilverSprite;
                default: return ChestRoyalSprite;
            }
        }

        public Sprite ChestOpened(int tier)
        {
            int t = Mathf.Clamp(tier, 0, 3);
            return ChestOpenSprites != null && t < ChestOpenSprites.Length && ChestOpenSprites[t] != null ? ChestOpenSprites[t] : ChestClosed(t);
        }
        public Sprite[] RelicSprites = new Sprite[6];
        public Sprite PotionGreenSprite;
        public Sprite GiftBoxSprite;
        public Sprite LockPadSprite;
        public Sprite[] RuneSprites = new Sprite[6];
        public Sprite[] HeroTabSprites = new Sprite[4];

        [Header("Hero Active Skill AoE FX & Start Screen Art (v67)")]
        public Sprite SkillZoneKnightSprite;
        public Sprite SkillZoneFrostSprite;
        public Sprite SkillZoneBeamGroundSprite;
        public Sprite SkillBeamColumnSprite;
        public Sprite SkillZoneShadowRageSprite;
        public Sprite SkillTargetReticleSprite;
        public Sprite StartScreenBgSprite;
        public Sprite StartTitleCrestSprite;

        [Header("Background, San Ban Co & Toa Thanh theo Chuong (4 Chuong x 2 Pha)")]
        public Sprite[] DefenseBattlefields = new Sprite[4];
        public Sprite[] DefenseBackgrounds = new Sprite[4];
        public Sprite[] DefenseBoardFloors = new Sprite[4];

        public Sprite[] SiegeBattlefields = new Sprite[4];
        public Sprite[] SiegeBackgrounds = new Sprite[4];
        public Sprite[] SiegeBoardFloors = new Sprite[4];

        public Sprite Tower(int tier)
        {
            return Towers[Mathf.Clamp(tier, 1, Towers.Length) - 1];
        }

        public bool HasSeparateTurret(int tier)
        {
            int idx = Mathf.Clamp(tier, 1, 10) - 1;
            return TowerSplitFlags != null && idx < TowerSplitFlags.Length && TowerSplitFlags[idx]
                && TowerBases != null && idx < TowerBases.Length && TowerBases[idx] != null;
        }

        public Sprite TowerBase(int tier)
        {
            int idx = Mathf.Clamp(tier, 1, 10) - 1;
            if (TowerBases != null && idx < TowerBases.Length && TowerBases[idx] != null)
                return TowerBases[idx];
            return Tower(tier);
        }

        /// <summary>Lay frame animation (0..7) cua Thap cap 1..10 (ho tro 2 mat Truoc / Lung -> 4 huong!).</summary>
        public Sprite TowerFrame(int tier, int frame, bool backView = false)
        {
            const int framesPerTower = 8;
            int t = Mathf.Clamp(tier, 1, Towers.Length) - 1;
            int f = ((frame % framesPerTower) + framesPerTower) % framesPerTower;
            int idx = t * framesPerTower + f;
            Sprite[] arr = (backView && TowerBackFrames != null && TowerBackFrames.Length > idx && TowerBackFrames[idx] != null)
                ? TowerBackFrames
                : TowerFrames;
            if (arr != null && idx >= 0 && idx < arr.Length && arr[idx] != null)
                return arr[idx];
            return Tower(tier);
        }

        public Sprite MonsterFront(int species)
        {
            if (MonstersFront != null && MonstersFront.Length > 0)
            {
                int idx = ((species % MonstersFront.Length) + MonstersFront.Length) % MonstersFront.Length;
                if (MonstersFront[idx] != null) return MonstersFront[idx];
            }
            return Monster(species % 5, species + 1);
        }

        public Sprite SkillIcon(int hero) { return PickSpecies(SkillIcons, hero); }

        public Sprite TransSkySprite(int mapId) { return PickSpecies(TransSky, mapId - 1); }
        public Sprite TransHillsSprite(int mapId) { return PickSpecies(TransHills, mapId - 1); }
        public Sprite TransTreesSprite(int mapId) { return PickSpecies(TransTrees, mapId - 1); }
        public Sprite TransRoadSprite(int mapId) { return PickSpecies(TransRoad, mapId - 1); }
        public Sprite TransCloudsSprite(int mapId) { return PickSpecies(TransClouds, mapId - 1); }
        public Sprite TransPropsSprite(int mapId) { return PickSpecies(TransProps, mapId - 1); }
        public Sprite TransFarSprite(int mapId) { return PickSpecies(TransFar, mapId - 1); }

        static Sprite PickSpecies(Sprite[] arr, int species)
        {
            if (arr == null || arr.Length == 0) return null;
            int idx = ((species % arr.Length) + arr.Length) % arr.Length;
            return arr[idx];
        }

        /// <summary>4 trang thai cua quai thuong: di (2 khung), gong don, vung don. Tra ve null neu chua co art.</summary>
        public Sprite MonsterFrontWalkB(int species) { return PickSpecies(MonstersFrontWalkB, species); }
        public Sprite MonsterBackWalkB(int species) { return PickSpecies(MonstersBackWalkB, species); }
        public Sprite MonsterWindup(int species) { return PickSpecies(MonstersWindup, species); }
        public Sprite MonsterPunch(int species) { return PickSpecies(MonstersPunch, species); }

        public Sprite MonsterBack(int species)
        {
            if (MonstersBack != null && MonstersBack.Length > 0)
            {
                int idx = ((species % MonstersBack.Length) + MonstersBack.Length) % MonstersBack.Length;
                if (MonstersBack[idx] != null) return MonstersBack[idx];
            }
            return MonsterFront(species);
        }

        public Sprite MapBossFront(int mapId)
        {
            if (MapBossesFront != null && MapBossesFront.Length > 0)
            {
                int idx = Mathf.Clamp(GameBalance.ThemeOf(mapId) - 1, 0, MapBossesFront.Length - 1);
                if (MapBossesFront[idx] != null) return MapBossesFront[idx];
            }
            return Boss(mapId);
        }

        public Sprite MapBossBack(int mapId)
        {
            if (MapBossesBack != null && MapBossesBack.Length > 0)
            {
                int idx = Mathf.Clamp(GameBalance.ThemeOf(mapId) - 1, 0, MapBossesBack.Length - 1);
                if (MapBossesBack[idx] != null) return MapBossesBack[idx];
            }
            return MapBossFront(mapId);
        }

        /// <summary>Bo 8 frame (0..3 Di bo, 4..7 Tung chieu) MAT TRUOC cua Boss Ban Do 96x96.</summary>
        public Sprite[] MapBossFrontAnim(int mapId)
        {
            return SliceFrames(MapBossFramesFront, Mathf.Clamp(GameBalance.ThemeOf(mapId) - 1, 0, 4), 8, MapBossFront(mapId));
        }

        /// <summary>Bo 8 frame (0..3 Di bo, 4..7 Tung chieu) MAT LUNG cua Boss Ban Do 96x96.</summary>
        public Sprite[] MapBossBackAnim(int mapId)
        {
            return SliceFrames(MapBossFramesBack, Mathf.Clamp(GameBalance.ThemeOf(mapId) - 1, 0, 4), 8, MapBossBack(mapId));
        }

        /// <summary>Lay frame 0..15 Ultra-HD 64x64 cua 4 vi Tuong (0..3 Idle, 4..7 Walk, 8..11 Attack, 12..15 Skill).</summary>
        public Sprite HeroFrame(int index, int frame)
        {
            int framesPerHero = (HeroFrames != null && HeroFrames.Length >= 128) ? 32 : ((HeroFrames != null && HeroFrames.Length >= 64) ? 16 : 8);
            int h = Mathf.Clamp(index, 0, 3);
            int f = ((frame % framesPerHero) + framesPerHero) % framesPerHero;
            int idx = h * framesPerHero + f;
            if (HeroFrames != null && idx >= 0 && idx < HeroFrames.Length && HeroFrames[idx] != null)
                return HeroFrames[idx];
            return Hero(index);
        }

        /// <summary>Lay frame theo tung Clip rieng biet: clip 0=Idle, 1=Walk, 2=Attack, 3=Skill (step 0..3).</summary>
        public Sprite HeroClipFrame(int index, int clip, int step)
        {
            int c = Mathf.Clamp(clip, 0, 3);
            if (HeroFrames != null && HeroFrames.Length >= 128)
            {
                int s8 = ((step % HeroStepsPerClip) + HeroStepsPerClip) % HeroStepsPerClip;
                return HeroFrame(index, c * HeroStepsPerClip + s8);
            }
            int s = (((step / 2) % 4) + 4) % 4; // goi y theo 8 buoc/clip, art cu chi co 4
            return HeroFrame(index, c * 4 + s);
        }

        /// <summary>So khung moi clip cua Tuong (idle/walk/attack/skill deu 8 khung).</summary>
        public const int HeroStepsPerClip = 8;

        /// <summary>Avatar can mat 64x64 (hinh vuong bo goc) cua 4 Hero.</summary>
        public Sprite HeroAvatar(int index)
        {
            int h = Mathf.Clamp(index, 0, 3);
            if (HeroAvatars != null && h < HeroAvatars.Length && HeroAvatars[h] != null)
                return HeroAvatars[h];
            return Hero(index);
        }

        /// <summary>Avatar can mat 64x64 (cat tron) cua 4 Hero cho nut goc duoi-trai HUD.</summary>
        public Sprite HeroCircleAvatar(int index)
        {
            int h = Mathf.Clamp(index, 0, 3);
            if (HeroCircleAvatars != null && h < HeroCircleAvatars.Length && HeroCircleAvatars[h] != null)
                return HeroCircleAvatars[h];
            return HeroAvatar(index);
        }

        static Sprite[] SliceFrames(Sprite[] pool, int groupIdx, int count, Sprite fallback)
        {
            var arr = new Sprite[count];
            int start = groupIdx * count;
            for (int i = 0; i < count; i++)
            {
                Sprite sp = (pool != null && start + i < pool.Length) ? pool[start + i] : null;
                arr[i] = sp != null ? sp : fallback;
            }
            return arr;
        }

        public Sprite Barrack(int tier)
        {
            if (Barracks == null || Barracks.Length == 0) return Tower(tier);
            return Barracks[Mathf.Clamp(tier, 1, Barracks.Length) - 1];
        }

        public Sprite Soldier(int tier)
        {
            if (Soldiers == null || Soldiers.Length == 0) return Barrack(tier);
            return Soldiers[Mathf.Clamp(tier, 1, Soldiers.Length) - 1];
        }

        /// <summary>Lay sprite thap (da bo Doanh Trai cu -> luon dung Thap 3/4 moi tren ca 5 Map!).</summary>
        public Sprite SlotUnit(int mapId, int tier)
        {
            return Tower(tier);
        }

        public Sprite Battlefield(int mapId, int chapter = 1)
        {
            Sprite[] arr = mapId >= 2 ? SiegeBattlefields : DefenseBattlefields;
            if (arr == null || arr.Length == 0) return null;
            int idx = (Mathf.Max(1, chapter) - 1) % arr.Length;
            return arr[idx] != null ? arr[idx] : arr[0];
        }

        public Sprite Background(int mapId, int chapter = 1)
        {
            Sprite[] arr = mapId >= 2 ? SiegeBackgrounds : DefenseBackgrounds;
            if (arr == null || arr.Length == 0) return null;
            int idx = (Mathf.Max(1, chapter) - 1) % arr.Length;
            return arr[idx] != null ? arr[idx] : arr[0];
        }

        public Sprite BoardFloor(int mapId, int chapter = 1)
        {
            Sprite[] arr = mapId >= 2 ? SiegeBoardFloors : DefenseBoardFloors;
            if (arr == null || arr.Length == 0) return null;
            int idx = (Mathf.Max(1, chapter) - 1) % arr.Length;
            return arr[idx] != null ? arr[idx] : arr[0];
        }

        public Color TowerColor(int tier)
        {
            return TowerColors[Mathf.Clamp(tier, 1, TowerColors.Length) - 1];
        }

        /// <summary>Hinh dan rieng biet theo cap thap: 1-2 Mui ten, 3-4 Tang da, 5 Ngoc Rong, 6 Cau lua, 7 Bang, 8 Song tien Trang.</summary>
        public Sprite ProjectileForTier(int tier)
        {
            if ((tier <= 2 || tier == 8) && ArrowSprite != null) return ArrowSprite;
            if (tier <= 4 && BoulderSprite != null) return BoulderSprite;
            if (tier == 5 && ProjectileSprite != null) return ProjectileSprite;
            if (tier == 6 && FireballSprite != null) return FireballSprite;
            if (tier == 7 && IceBoltSprite != null) return IceBoltSprite;
            return ProjectileSprite;
        }

        /// <summary>Sprite quai: the loai quyet dinh hinh dang (0-4), cap quyet dinh mau.</summary>
        public Sprite Monster(int variant, int level)
        {
            int color = (Mathf.Max(1, level) - 1) % BossColors.Length;
            int shape = Mathf.Clamp(variant, 0, 4);
            for (int x = 0; x < Bosses.Length; x++)
            {
                if (x % 5 == shape && x % BossColors.Length == color) return Bosses[x];
            }
            return Bosses[0];
        }

        public Sprite Boss(int stage)
        {
            if (MapBossesFront != null && MapBossesFront.Length > 0)
            {
                int bi = (Mathf.Max(1, stage) - 1) % MapBossesFront.Length;
                if (MapBossesFront[bi] != null) return MapBossesFront[bi];
            }
            return Bosses[(Mathf.Max(1, stage) - 1) % Bosses.Length];
        }

        public Sprite MapSprite(int mapId)
        {
            if (MapSprites != null && MapSprites.Length > 0)
            {
                int idx = Mathf.Clamp(mapId - 1, 0, MapSprites.Length - 1);
                if (MapSprites[idx] != null) return MapSprites[idx];
            }
            return Battlefield(1, mapId);
        }

        public Sprite SlotPad(int mapId, bool unlocked)
        {
            Sprite[] arr = unlocked ? MapPadsOpen : MapPadsLocked;
            if (arr != null && arr.Length > 0)
            {
                int idx = Mathf.Clamp(mapId - 1, 0, arr.Length - 1);
                if (arr[idx] != null) return arr[idx];
            }
            return unlocked ? SlotPadOpenSprite : SlotPadLockedSprite;
        }

        public Sprite Hero(int index)
        {
            if (Heroes != null && Heroes.Length > 0)
            {
                int i = Mathf.Clamp(index, 0, Heroes.Length - 1);
                if (Heroes[i] != null) return Heroes[i];
            }
            return HeroSprite;
        }

        /// <summary>Tong so avatar chon duoc: 4 huy hieu + 4 Tuong + 5 Trum + 8 Quai.</summary>
        public const int PlayerAvatarCount = GameBalance.PlayerAvatarCount;
        static readonly int[] AvatarMonsterPick = { 0, 3, 6, 9, 13, 18, 23, 28 };

        public Sprite PlayerAvatar(int index)
        {
            int idx = ((index % PlayerAvatarCount) + PlayerAvatarCount) % PlayerAvatarCount;
            Sprite sp = null;
            if (idx < 4) { if (PlayerAvatars != null && idx < PlayerAvatars.Length) sp = PlayerAvatars[idx]; }
            else if (idx < 8) sp = HeroAvatar(idx - 4);
            else if (idx < 13) { int b = idx - 8; if (MapBossesFront != null && b < MapBossesFront.Length) sp = MapBossesFront[b]; }
            else { int m = AvatarMonsterPick[idx - 13]; if (MonstersFront != null && m < MonstersFront.Length) sp = MonstersFront[m]; }
            return sp != null ? sp : Hero(0);
        }

        public Color BossColor(int stage)
        {
            return BossColors[(Mathf.Max(1, stage) - 1) % BossColors.Length];
        }

        public Sprite Relic(int index)
        {
            if (RelicSprites != null && RelicSprites.Length > 0)
            {
                int i = ((index % RelicSprites.Length) + RelicSprites.Length) % RelicSprites.Length;
                if (RelicSprites[i] != null) return RelicSprites[i];
            }
            return ChestSprite;
        }

        public Sprite Rune(int index)
        {
            if (RuneSprites != null && RuneSprites.Length > 0)
            {
                int i = ((index % RuneSprites.Length) + RuneSprites.Length) % RuneSprites.Length;
                if (RuneSprites[i] != null) return RuneSprites[i];
            }
            return IconPurpleGemSprite;
        }

        public Sprite HeroTab(int index)
        {
            if (HeroTabSprites != null && HeroTabSprites.Length > 0)
            {
                int i = ((index % HeroTabSprites.Length) + HeroTabSprites.Length) % HeroTabSprites.Length;
                if (HeroTabSprites[i] != null) return HeroTabSprites[i];
            }
            return IconHeroSprite;
        }
    }
}
