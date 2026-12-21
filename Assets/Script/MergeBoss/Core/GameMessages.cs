using ZBase.Foundation.PubSub;
using BigInteger = System.Numerics.BigInteger;

namespace MergeBoss.Core
{
    /// <summary>Scope cua moi tin nhan gameplay (logic MergeGame phat ra, View/StageController nghe).</summary>
    public readonly struct GameplayScope { }

    /// <summary>Du lieu thay doi (vang, thap, boss...) -> view ve lai.</summary>
    public readonly struct GameChangedMessage : IMessage { }

    /// <summary>Nguoi choi bam RESET: xoa save, dat lai tu dau.</summary>
    public readonly struct GameResetMessage : IMessage { }

    public readonly struct TowerSpawnedMessage : IMessage
    {
        public readonly int Slot;
        public readonly int Tier;
        public TowerSpawnedMessage(int slot, int tier) { Slot = slot; Tier = tier; }
    }

    public readonly struct TowerMergedMessage : IMessage
    {
        public readonly int Slot;
        public readonly int Tier;
        public TowerMergedMessage(int slot, int tier) { Slot = slot; Tier = tier; }
    }

    /// <summary>Thap bi Boss dap vo.</summary>
    public readonly struct TowerDestroyedMessage : IMessage
    {
        public readonly int Slot;
        public TowerDestroyedMessage(int slot) { Slot = slot; }
    }

    public readonly struct SlotUnlockedMessage : IMessage
    {
        public readonly int Slot;
        public SlotUnlockedMessage(int slot) { Slot = slot; }
    }

    /// <summary>Thap ban 1 vien dan; Target = null nghia la ban Boss.</summary>
    public readonly struct ProjectileFiredMessage : IMessage
    {
        public readonly int Slot;
        public readonly BigInteger Damage;
        public readonly int Tier;
        public readonly Monster Target;
        public readonly float LateralOffset; // lech trai/phai cho Phao doi 2 nong (Tier 8)
        public readonly bool IsCrit;
        public ProjectileFiredMessage(int slot, BigInteger damage, int tier, Monster target, float lateralOffset = 0f, bool isCrit = false)
        {
            Slot = slot;
            Damage = damage;
            Tier = tier;
            Target = target;
            LateralOffset = lateralOffset;
            IsCrit = isCrit;
        }
    }

    /// <summary>Tia ban tuc thi: Tier 9 = Set Zigzag Tesla nhay chuoi, Tier 10 = Tia Laser Pha Le xuyen thang!</summary>
    public readonly struct BeamFiredMessage : IMessage
    {
        public readonly int Slot;
        public readonly int Tier;
        public readonly Monster Primary;        // null = Boss
        public readonly Monster[] ChainTargets; // cac quai bi giat lan / xuyen qua
        public readonly BigInteger Damage;
        public readonly bool IsCrit;
        public BeamFiredMessage(int slot, int tier, Monster primary, Monster[] chainTargets, BigInteger damage, bool isCrit)
        {
            Slot = slot;
            Tier = tier;
            Primary = primary;
            ChainTargets = chainTargets;
            Damage = damage;
            IsCrit = isCrit;
        }
    }

    public readonly struct MonsterSpawnedMessage : IMessage
    {
        public readonly Monster Monster;
        public MonsterSpawnedMessage(Monster monster) { Monster = monster; }
    }

    public readonly struct MonsterDamagedMessage : IMessage
    {
        public readonly Monster Monster;
        public readonly BigInteger Damage;
        public MonsterDamagedMessage(Monster monster, BigInteger damage) { Monster = monster; Damage = damage; }
    }

    public readonly struct MonsterKilledMessage : IMessage
    {
        public readonly Monster Monster;
        public readonly BigInteger Gold;
        public MonsterKilledMessage(Monster monster, BigInteger gold) { Monster = monster; Gold = gold; }
    }

    /// <summary>Quai cham day man hinh -> tru it vang (khong con thanh mau ben minh).</summary>
    public readonly struct MonsterLeakedMessage : IMessage
    {
        public readonly Monster Monster;
        public readonly BigInteger GoldLost;
        public MonsterLeakedMessage(Monster monster, BigInteger goldLost) { Monster = monster; GoldLost = goldLost; }
    }

    public readonly struct MonstersClearedMessage : IMessage { }

    /// <summary>Map 2: Linh ta huc vao Thanh Dich, tru thanh mau lon o dinh man hinh.</summary>
    public readonly struct EnemyFortressDamagedMessage : IMessage
    {
        public readonly BigInteger Damage;
        public EnemyFortressDamagedMessage(BigInteger damage) { Damage = damage; }
    }

    /// <summary>Map 2: Pha vo 1 moc 25% mau Thanh Dich (75%, 50%, 25%) -> thuong vang ngan han.</summary>
    public readonly struct FortressMilestoneMessage : IMessage
    {
        public readonly int PercentLeft;
        public readonly BigInteger BonusGold;
        public FortressMilestoneMessage(int percentLeft, BigInteger bonusGold)
        {
            PercentLeft = percentLeft;
            BonusGold = bonusGold;
        }
    }

    /// <summary>Map 1 / Map 2: Hoan thanh thanh tien do cua pha -> san sang chuyen pha / Chuong moi!</summary>
    public readonly struct PhaseGoalCompletedMessage : IMessage
    {
        public readonly int MapId;
        public readonly int Chapter;
        public readonly int NextMapId;
        public readonly int NextChapter;
        public PhaseGoalCompletedMessage(int mapId, int chapter, int nextMapId, int nextChapter)
        {
            MapId = mapId;
            Chapter = chapter;
            NextMapId = nextMapId;
            NextChapter = nextChapter;
        }
    }

    /// <summary>Chuong 2: O nang luong x2 toc do ban doi sang o khac.</summary>
    public readonly struct PowerTileChangedMessage : IMessage
    {
        public readonly int Slot;
        public PowerTileChangedMessage(int slot) { Slot = slot; }
    }

    /// <summary>Chuong 3: Cham pha bang tren 1 o (HitsLeft == 0 nghia la da vo bang).</summary>
    public readonly struct SlotIceHitMessage : IMessage
    {
        public readonly int Slot;
        public readonly int HitsLeft;
        public SlotIceHitMessage(int slot, int hitsLeft) { Slot = slot; HitsLeft = hitsLeft; }
    }

    /// <summary>Chuong 4: Cham tuoi nuoc ha nhiet 1 o dang nong / qua nhiet.</summary>
    public readonly struct SlotWaterSplashMessage : IMessage
    {
        public readonly int Slot;
        public readonly float NewHeat;
        public SlotWaterSplashMessage(int slot, float newHeat) { Slot = slot; NewHeat = newHeat; }
    }

    /// <summary>Nguoi choi vua bam BAT DAU o man Start (sau do moi hien popup nhan vang treo may).</summary>
    public readonly struct StartScreenDismissedMessage : IMessage { }

    /// <summary>Nguoi choi bam nut META / PRESTIGE tren HUD.</summary>
    public readonly struct PrestigeButtonPressedMessage : IMessage { }

    /// <summary>Nguoi choi bam nut AD x2 boost o canh man hinh.</summary>
    public readonly struct AdBoostButtonPressedMessage : IMessage { }

    /// <summary>Nguoi choi bam nut NEXT PHASE / NEXT CH. khi da hoan thanh thanh tien do.</summary>
    public readonly struct NextPhaseButtonPressedMessage : IMessage { }

    public readonly struct BossStartedMessage : IMessage
    {
        public readonly int Stage;
        public BossStartedMessage(int stage) { Stage = stage; }
    }

    public readonly struct BossDamagedMessage : IMessage
    {
        public readonly BigInteger Damage;
        public BossDamagedMessage(BigInteger damage) { Damage = damage; }
    }

    /// <summary>Boss bao hieu sap dap cac o nay.</summary>
    public readonly struct BossWarningMessage : IMessage
    {
        public readonly int[] Slots;
        public BossWarningMessage(int[] slots) { Slots = slots; }
    }

    /// <summary>Boss vua dap cac o nay.</summary>
    public readonly struct BossStruckMessage : IMessage
    {
        public readonly int[] Slots;
        public BossStruckMessage(int[] slots) { Slots = slots; }
    }

    public readonly struct BossFinishedMessage : IMessage
    {
        public readonly bool Win;
        public readonly bool Fled;
        public readonly int Stage;
        public readonly BigInteger Reward;
        public readonly bool UnlockedNextPhase; // true khi ha Boss 10 (Map 1 -> Map 2, hoac Map 2 -> Chuong moi Map 1)
        public readonly int NextMapId;
        public readonly int NextChapter;
        public BossFinishedMessage(bool win, bool fled, int stage, BigInteger reward,
            bool unlockedNextPhase = false, int nextMapId = 1, int nextChapter = 1)
        {
            Win = win;
            Fled = fled;
            Stage = stage;
            Reward = reward;
            UnlockedNextPhase = unlockedNextPhase;
            NextMapId = nextMapId;
            NextChapter = nextChapter;
        }
    }

    /// <summary>Nguoi choi chuyen pha / chuyen Chuong (Map 1 Thu <-> Map 2 Cong).</summary>
    public readonly struct MapChangedMessage : IMessage
    {
        public readonly int MapId;
        public readonly int Chapter;
        public MapChangedMessage(int mapId, int chapter) { MapId = mapId; Chapter = chapter; }
    }

    /// <summary>Linh quan ta duoc xuat kich tu Doanh Trai (Map 2).</summary>
    public readonly struct AllySpawnedMessage : IMessage
    {
        public readonly AllyUnit Unit;
        public AllySpawnedMessage(AllyUnit unit) { Unit = unit; }
    }

    public readonly struct AllyDamagedMessage : IMessage
    {
        public readonly AllyUnit Unit;
        public AllyDamagedMessage(AllyUnit unit) { Unit = unit; }
    }

    /// <summary>Map 2: Linh tam xa (Cung thu Tier 4 / Phap su Tier 9) ban dan vao quai tu xa.</summary>
    public readonly struct AllyRangedShotMessage : IMessage
    {
        public readonly AllyUnit Unit;
        public readonly Monster Target;
        public readonly BigInteger Damage;
        public AllyRangedShotMessage(AllyUnit unit, Monster target, BigInteger damage)
        {
            Unit = unit;
            Target = target;
            Damage = damage;
        }
    }

    /// <summary>Hieu ung dac trung cua cac cap thap (AOE, SLOW, ZAP, CRIT).</summary>
    public readonly struct TowerEffectMessage : IMessage
    {
        public readonly Monster Target;
        public readonly int Tier;
        public readonly string Tag;
        public TowerEffectMessage(Monster target, int tier, string tag)
        {
            Target = target;
            Tier = tier;
            Tag = tag;
        }
    }

    public readonly struct AllyRemovedMessage : IMessage
    {
        public readonly AllyUnit Unit;
        public readonly bool HitTarget; // true = da huc vao Can Cu Dich / Boss
        public readonly BigInteger RaidGold;
        public AllyRemovedMessage(AllyUnit unit, bool hitTarget, BigInteger raidGold)
        {
            Unit = unit;
            HitTarget = hitTarget;
            RaidGold = raidGold;
        }
    }

    public readonly struct AlliesClearedMessage : IMessage { }

    public readonly struct OfflineRewardReadyMessage : IMessage
    {
        public readonly OfflineResult Result;
        public OfflineRewardReadyMessage(OfflineResult result) { Result = result; }
    }

    /// <summary>Y dinh tu UI: nguoi choi bam nut BOSS / FLEE (StageController xu ly).</summary>
    public readonly struct BossButtonPressedMessage : IMessage { }

    /// <summary>Nguoi choi bam nut HERO (mo popup nang cap Nhan vat chinh & Trang bi).</summary>
    public readonly struct HeroButtonPressedMessage : IMessage { }

    /// <summary>Nguoi choi bam nut SHOP (mo gian hang Ruong Gacha & quy doi Kim cuong).</summary>
    public readonly struct ShopButtonPressedMessage : IMessage { }

    /// <summary>Nguoi choi bam Avatar tai khoan goc Tren-Trai (mo popup Thong Tin & Save/Load).</summary>
    public readonly struct ProfileButtonPressedMessage : IMessage { }

    /// <summary>Nguoi choi cham 1 lan vao o Thap (slot = -1 la bo chon) -> hien thanh Thong So Thap & Vong Tam Danh!</summary>
    public readonly struct TowerSelectedMessage : IMessage
    {
        public readonly int Slot;
        public readonly int Tier;
        public TowerSelectedMessage(int slot, int tier) { Slot = slot; Tier = tier; }
    }

    /// <summary>Nguoi choi cham vao Avatar Hero goc Duoi-Trai -> hien thanh Thong So Hero ngay tai o thong so duoi man hinh!</summary>
    public readonly struct HeroInspectSelectedMessage : IMessage { }

    /// <summary>Nguoi choi bam nut SKILL (kich hoat chieu cuoi cua Nhan vat chinh).</summary>
    public readonly struct HeroSkillButtonPressedMessage : IMessage { }

    /// <summary>Nguoi choi bat/tat nut AUTO SKILL tren HUD.</summary>
    public readonly struct AutoSkillToggledMessage : IMessage { }

    /// <summary>Tuong dang chon vua tung chieu Active Skill (View ve VFX rieng theo HeroId).</summary>
    public readonly struct HeroSkillCastMessage : IMessage
    {
        public readonly HeroId Hero;
        public readonly BigInteger Damage;
        public readonly int HitCount;
        public readonly float TargetX;
        public readonly float TargetY;
        public readonly float Radius;
        public readonly float Duration;
        public readonly int Stage; // 0 = Launch/Jump start, 1 = Impact / AoE Zone / Rage activate
        public HeroSkillCastMessage(HeroId hero, BigInteger damage, int hitCount,
            float targetX = 0.5f, float targetY = 0.5f, float radius = 0.145f, float duration = 3.0f, int stage = 1)
        {
            Hero = hero;
            Damage = damage;
            HitCount = hitCount;
            TargetX = targetX;
            TargetY = targetY;
            Radius = radius;
            Duration = duration;
            Stage = stage;
        }
    }

    /// <summary>Co 1 doan cot truyen moi san sang hien thi (StageController mo StoryModal).</summary>
    public readonly struct StoryBeatReadyMessage : IMessage
    {
        public readonly int StoryStage;
        public StoryBeatReadyMessage(int storyStage) { StoryStage = storyStage; }
    }

    /// <summary>Het 10 mau -> he thong TU DONG quay ve Wave 1/10 de nguoi choi cay vang tiep (khong bat bam Choi Lai!).</summary>
    /// <summary>Quai vua di qua CONG DICH CHUYEN: (fromX, fromY) la cong vao, (toX, toY) la cong ra (toa do chuan hoa).</summary>
    public readonly struct MonsterTeleportedMessage : IMessage
    {
        public readonly float FromX, FromY, ToX, ToY;
        public MonsterTeleportedMessage(float fromX, float fromY, float toX, float toY) { FromX = fromX; FromY = fromY; ToX = toX; ToY = toY; }
    }

    public readonly struct WaveAutoRestartMessage : IMessage
    {
        public readonly int FailedWave;
        public WaveAutoRestartMessage(int failedWave) { FailedWave = failedWave; }
    }

    /// <summary>Thang tron Wave 10/10 cua Map hien tai -> thuong Kim cuong + Gem tim & mo khoa Map ke tiep!</summary>
    public readonly struct MapWavesClearedMessage : IMessage
    {
        public readonly int MapId;
        public readonly int Diamonds;
        public readonly int PurpleGems;
        public MapWavesClearedMessage(int mapId, int diamonds, int purpleGems)
        {
            MapId = mapId;
            Diamonds = diamonds;
            PurpleGems = purpleGems;
        }
    }

    /// <summary>Player commands Hero to move to (NormX, NormY) on the map.</summary>
    public readonly struct HeroMoveCommandMessage : IMessage
    {
        public readonly float NormX;
        public readonly float NormY;
        public HeroMoveCommandMessage(float normX, float normY) { NormX = normX; NormY = normY; }
    }

    /// <summary>Hero auto-attacks an enemy within Hero range on the map.</summary>
    public readonly struct HeroAttackedMessage : IMessage
    {
        public readonly HeroId Hero;
        public readonly Monster Target;
        public readonly BigInteger Damage;
        public readonly bool IsCrit;
        public readonly bool IsRanged;
        public readonly BigInteger GoldBonus;   // vang Tuong kiem duoc tu don danh nay
        public HeroAttackedMessage(HeroId hero, Monster target, BigInteger damage, bool isCrit, bool isRanged, BigInteger goldBonus = default)
        {
            Hero = hero; Target = target; Damage = damage; IsCrit = isCrit; IsRanged = isRanged; GoldBonus = goldBonus;
        }
    }

    /// <summary>A subtle collectible gem spawned somewhere inside the map.</summary>
    public readonly struct MapGemSpawnedMessage : IMessage
    {
        public readonly int DropId;
        public MapGemSpawnedMessage(int dropId) { DropId = dropId; }
    }

    /// <summary>Player tapped and collected a Map Gem drop.</summary>
    public readonly struct MapGemCollectedMessage : IMessage
    {
        public readonly int DropId;
        public readonly bool IsPurpleGem;
        public readonly int Amount;
        public readonly float NormX;
        public readonly float NormY;
        public MapGemCollectedMessage(int dropId, bool isPurpleGem, int amount, float normX, float normY)
        {
            DropId = dropId; IsPurpleGem = isPurpleGem; Amount = amount; NormX = normX; NormY = normY;
        }
    }

    /// <summary>Monster attacks Hero when Hero enters the Monster's melee or ranged attack radius.</summary>
    public readonly struct MonsterAttackedHeroMessage : IMessage
    {
        public readonly Monster Attacker;
        public readonly float Damage;
        public readonly bool IsRanged;
        public MonsterAttackedHeroMessage(Monster attacker, float damage, bool isRanged)
        {
            Attacker = attacker; Damage = damage; IsRanged = isRanged;
        }
    }

    /// <summary>Hero ran out of HP and collapsed in place; waits for respawn timer to revive.</summary>
    public readonly struct HeroDownedMessage : IMessage
    {
        public readonly HeroId Hero;
        public readonly float RespawnSeconds;
        public HeroDownedMessage(HeroId hero, float respawnSeconds) { Hero = hero; RespawnSeconds = respawnSeconds; }
    }

    /// <summary>Hero revived in place at full HP.</summary>
    public readonly struct HeroRevivedMessage : IMessage
    {
        public readonly HeroId Hero;
        public HeroRevivedMessage(HeroId hero) { Hero = hero; }
    }
}
