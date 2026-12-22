using System;
using System.Collections.Generic;
using Core.PubSub;
using ZBase.Foundation.PubSub;
using BigInteger = System.Numerics.BigInteger;

namespace MergeBoss.Core
{
    public enum GameMode
    {
        Idle = 0,  // core loop: xay thanh, quai sinh theo thuc luc
        Boss = 1,  // che do chu dong danh Boss
    }

    public sealed class OfflineResult
    {
        public long RawSeconds;
        public long EffectiveSeconds;
        public BigInteger Gold;
    }

    /// <summary>Quai tren duong di ve thanh. Progress 0 (vua sinh) -> 1 (cham thanh).</summary>
    public sealed class Monster
    {
        public int Id;
        public int Level;
        public int Species;          // 0..14 (15 chung loai Empire Warriors 4 huong!)
        public BigInteger Gold;      // vang roi ra khi chet (chia tu vang cua ca dot quai, tinh theo thuc luc)
        public BigInteger MaxHp;
        public BigInteger Hp;
        public BigInteger Incoming;  // sat thuong cua dan dang bay toi (de thap khong ban lang phi)
        public float Progress;
        public float Lane;           // -1..1 (vi tri ngang hien tai)
        public float TargetLane;     // dich ngang de quai luon lach tu nhien, khong di 1 duong thang cung
        public float WanderTimer;
        public MonsterType Type;
        public float Speed = 1f;     // he so toc do (Runner nhanh, Tank cham)
        public float SpeedFactor = 1f;   // he so toc do hien tai (muot 0.45 <-> 1.0 khi bi lam cham / het lam cham, de quai khong 'giat' tang toc)
        public float SlowTimer;      // thoi gian bi lam cham 50% (Thap Bang Tier 7 / Cot Nang Luong)
        public float StunTimer;      // thoi gian bi CHOANG (Hiep si dam thuong) hoac DONG BANG (Cung thu ten bang)!
        public bool IsFrozen;        // true = bi dong bang xanh (Sylva), false = choang vang (Aldric)
        public float BurnTimer;      // thoi gian bi thieu dot (Thap Lua/Phao Tier 5-6)
        public float BurnTickTimer;
        public BigInteger BurnDps;
        public int PathIndex;        // nhanh duong di tren ban do (0..Paths.Length-1)
        public bool IsMiniBoss;
        public bool IsFinalBoss;
        public int LifeDamage = 1;   // tru 1 mau thanh (MiniBoss = 2, FinalBoss = 3)
        public bool EngagingHero;    // dang dung lai dam nhau / ban nhau voi Hero!
        public float HeroAttackCd;   // hoi chieu don danh cua quai len Hero

        public bool Alive
        {
            get { return Hp.Sign > 0; }
        }
    }

    /// <summary>Linh quan ta (Map 2 - Cong thanh). Progress 1 (vua ra khoi Doanh trai) -> 0 (cham Can Cu Dich / Boss).</summary>
    public sealed class AllyUnit
    {
        public int Id;
        public int Tier;             // 1..12 tuong ung dung cap Doanh trai sinh ra
        public int SourceSlot;
        public BigInteger MaxHp;
        public BigInteger Hp;
        public BigInteger Damage;
        public float Progress;
        public float Lane;           // -1..1 (vi tri ngang hien tai)
        public float TargetLane;     // diem ngang dang huong toi (phan tan tren duong / lao vao quai)
        public float WanderTimer;
        public float Speed = 1f;
        public float ClashCooldown;

        public bool Alive
        {
            get { return Hp.Sign > 0; }
        }
    }

    /// <summary>
    /// Logic thuan C#: Board + Spawn + Quai + Thanh + Boss + Upgrade + Offline. Khong biet gi ve UI;
    /// moi thay doi phat ra qua WorldMessenger (GameplayScope) - xem GameMessages.
    /// </summary>
    /// <summary>Vien da quy roi ngau nhien tren ban do de nguoi choi tinh mat cham nhat.</summary>
    public sealed class MapGemDrop
    {
        public int Id;
        public float NormX;
        public float NormY;
        public bool IsPurpleGem;
        public int Amount;
        public float LifeLeft;
    }

    public sealed class MergeGame
    {
        const float AutoSaveInterval = 5f;

        readonly Random _rng = new Random();
        readonly float[] _cooldown = new float[GameBalance.TotalSlots];
        readonly int[] _slotBuffer = new int[GameBalance.TotalSlots];
        readonly int[] _freezeHits = new int[GameBalance.TotalSlots];
        readonly float[] _freezeAutoTimer = new float[GameBalance.TotalSlots];
        readonly float[] _thawBoostTimer = new float[GameBalance.TotalSlots];
        readonly float[] _slotHeat = new float[GameBalance.TotalSlots];
        readonly bool[] _slotOverheated = new bool[GameBalance.TotalSlots];
        readonly List<Monster> _monsters = new List<Monster>();
        readonly List<AllyUnit> _allies = new List<AllyUnit>();
        readonly List<int> _warnSlots = new List<int>();
        int[] _bossBoardBackup;

        float _saveTimer;
        float _monsterTimer = 1.2f;
        int _waveSpawned;
        float _waveIntermission;
        int _nextMonsterId;
        int _nextAllyId;
        float _bossAttackTimer;
        float _bossWarnLeft;
        float _autoMergeTimer;
        float _lastLane;
        int _bossAttackIndex;
        int _powerSlot = -1;
        float _powerTileTimer;
        float _freezeTimer = 8f;
        float _adBoostLeft;
        float _heroSkillCharge = 0.5f;
        float _heroSkillBuffLeft;
        HeroId _heroBuffSource = HeroId.Aldric;

        // ---- 4 TARGETED ACTIVE SKILLS + START PAUSE (v67) ----
        public bool IsPausedForStart { get; set; }

        int _pendingSkillType;       // 0=none, 1=Aldric Leap-Slam, 2=Vexia Dash-Rage
        float _pendingSkillX;
        float _pendingSkillY;

        bool _heroLeapActive;
        float _heroLeapStartX, _heroLeapStartY;
        float _heroLeapEndX, _heroLeapEndY;
        float _heroLeapTime;
        const float HeroLeapDuration = 0.44f;

        bool _frostArrowInFlight;
        float _frostArrowTimer;
        float _frostArrowX, _frostArrowY;
        BigInteger _frostArrowDmg;
        float _frostArrowFreezeDur;

        bool _beamZoneActive;
        float _beamZoneLeft;
        float _beamZoneTickCd;
        float _beamZoneX, _beamZoneY;
        float _beamZoneRadius;
        BigInteger _beamZoneTickDmg;

        float _heroInvincibleLeft;

        public bool HeroIsLeaping { get { return _heroLeapActive; } }
        public float HeroLeapProgress { get { return _heroLeapActive ? Math.Min(1f, _heroLeapTime / HeroLeapDuration) : -1f; } }
        public float HeroInvincibleLeft { get { return Math.Max(0f, _heroInvincibleLeft); } }
        public bool HeroIsRaging { get { return _heroInvincibleLeft > 0f && SelectedHero == HeroId.Ignis; } }

        // Hero live position, tap-to-move, HP/downed/respawn & auto-combat on Map
        float _heroPosX = 0.16f;
        float _heroPosY = 0.37f;
        float _heroTargetX = 0.16f;
        float _heroTargetY = 0.37f;
        bool _heroIsMoving;
        bool _heroManualMove;       // Nguoi choi vua bam di chuyen tay -> AUTO tam nhuong cho toi khi toi noi
        float _heroAutoGrace;       // Nghi ngan sau khi toi noi de Hero kip danh truoc khi AUTO lai chay
        float _heroFacingX = 1f;
        float _heroAttackCd;
        float _heroCurrentHp = 740f;
        float _heroMaxHpCached = 740f;
        float _heroOutOfCombatTimer;
        bool _heroIsDead;
        float _heroRespawnLeft;

        // Subtle Collectible Gems spawning inside Map
        readonly List<MapGemDrop> _mapGems = new List<MapGemDrop>();
        int _nextMapGemId = 1;
        float _mapGemSpawnTimer = 9f;

        public float ArenaAspect = 9f / 16f; // ArenaView cap nhat tu dong theo dung ti le man hinh that de vong tam danh khop 100%!
        public PlayerData Data { get; private set; }
        public OfflineResult PendingOffline { get; private set; }
        public int DraggingSlot { get; set; } = -1;
        public BuyMode CurrentBuyMode { get; private set; } = BuyMode.X1;

        // 5 Ban Do Full-Screen + 10 Wave co dinh + 10 Mau Thanh
        public int Chapter { get { return Data.Chapter; } }
        public int CurrentMap { get { return Data.CurrentMap; } }
        public MapDef CurrentMapDef { get { return GameBalance.GetMapDef(Data.CurrentMap); } }
        public int CurrentWave { get { return Data.CurrentWave; } }
        public int Lives { get { return Data.Lives; } }
        public int MaxLives { get { return GameBalance.MaxLives; } }
        public bool IsSiegeMode { get { return false; } }
        public int MaxBossStage { get { return GameBalance.Map1MaxBoss; } }
        public int NextBossStage { get { return Math.Min(MaxBossStage, Data.HighestBossCleared + 1); } }
        public bool IsMap2Unlocked { get { return Data.HighestMapUnlocked >= 2; } }
        public BigInteger PhaseRemainingHp { get { return new BigInteger(Math.Max(0, GameBalance.WavesPerMap - Data.CurrentWave + (Data.MapCleared ? 0 : 1))); } }
        public BigInteger PhaseMaxHp { get { return new BigInteger(GameBalance.WavesPerMap); } }
        public bool IsPhaseGoalCompleted { get { return Data.MapCleared; } }
        public BigInteger EnemyFortressHp { get { return Data.EnemyFortressHp; } }
        public BigInteger EnemyFortressMaxHp { get { return GameBalance.EnemyFortressMaxHp(Data.Chapter); } }
        public bool IsEnemyFortressDestroyed { get { return Data.EnemyFortressHp.Sign <= 0; } }
        public BigInteger Medals { get { return Data.Medals; } }
        public int Gems { get { return Data.Gems; } }
        public int Shards { get { return Data.Shards; } }
        public HeroId SelectedHero { get { return (HeroId)Math.Max(0, Math.Min(GameBalance.HeroCount - 1, Data.SelectedHero)); } }
        public HeroDef ActiveHeroDef { get { return GameBalance.GetHero(SelectedHero); } }
        public int HeroLevelOf(HeroId id) { int i = (int)id; return i >= 0 && i < Data.HeroLevels.Length ? Data.HeroLevels[i] : 0; }
        public bool IsHeroUnlocked(HeroId id) { return HeroLevelOf(id) > 0; }
        public int HeroLevel { get { return Math.Max(1, HeroLevelOf(SelectedHero)); } }
        public bool AutoSkillEnabled { get { return Data.AutoSkillEnabled; } }
        public int GearRarityAt(GearSlot slot) { return Data.GearRarity[(int)slot]; }
        public int GearLevelAt(GearSlot slot) { return Data.GearLevel[(int)slot]; }

        public int GetTowerRelicLevel(TowerRelicId id)
        {
            int idx = (int)id;
            return Data.TowerRelicLevels != null && idx >= 0 && idx < Data.TowerRelicLevels.Length ? Data.TowerRelicLevels[idx] : 0;
        }

        public int GetHeroSkillLevel(HeroId h, int skillIndex)
        {
            int idx = (int)h * GameBalance.HeroSkillsPerHero + Math.Max(0, Math.Min(GameBalance.HeroSkillsPerHero - 1, skillIndex));
            if (Data.HeroSkillLevels == null || idx < 0 || idx >= Data.HeroSkillLevels.Length) return 0;
            return Math.Max(0, Math.Min(GameBalance.HeroSkillMaxLevel, Data.HeroSkillLevels[idx]));
        }

        public int GetSpentSkillPoints(HeroId h)
        {
            return GetHeroSkillLevel(h, 0) + GetHeroSkillLevel(h, 1) + GetHeroSkillLevel(h, 2);
        }

        public int GetAvailableSkillPoints(HeroId h)
        {
            int lv = HeroLevelOf(h);
            return lv <= 0 ? 0 : Math.Max(0, lv - GetSpentSkillPoints(h));
        }

        public bool IsActiveSkillUnlocked(HeroId h)
        {
            return GetHeroSkillLevel(h, 0) > 0;
        }

        public float HeroPosX { get { return _heroPosX; } }
        public float HeroPosY { get { return _heroPosY; } }
        public float HeroTargetX { get { return _heroTargetX; } }
        public float HeroTargetY { get { return _heroTargetY; } }
        public bool HeroIsMoving { get { return _heroIsMoving; } }
        public float HeroFacingX { get { return _heroFacingX; } }
        public float HeroMaxHp { get { HeroComputedStats st = ComputeHeroStats(SelectedHero); return Math.Max(100f, st.BaseHp + st.BonusHp); } }
        public float HeroCurrentHp { get { return _heroIsDead ? 0f : Math.Min(_heroCurrentHp, HeroMaxHp); } }
        public float HeroHpRatio { get { return _heroIsDead ? 0f : Math.Max(0f, Math.Min(1f, HeroCurrentHp / Math.Max(1f, HeroMaxHp))); } }
        public bool HeroIsDead { get { return _heroIsDead; } }
        public float HeroRespawnLeft { get { return _heroIsDead ? Math.Max(0f, _heroRespawnLeft) : 0f; } }
        public float HeroRespawnDuration
        {
            get
            {
                HeroComputedStats st = ComputeHeroStats(SelectedHero);
                float cut = Math.Min(0.40f, (st.BaseCdr + st.BonusCdr) * 0.006f);
                return Math.Max(6f, GameBalance.HeroBaseRespawnSeconds * (1f - cut));
            }
        }
        public IReadOnlyList<MapGemDrop> MapGems { get { return _mapGems; } }

        public int GetHeroSkin(HeroId h)
        {
            int idx = (int)h;
            return Data.HeroSelectedSkins != null && idx >= 0 && idx < Data.HeroSelectedSkins.Length ? Data.HeroSelectedSkins[idx] : 0;
        }

        public bool IsHeroSkinOwned(HeroId h, int skinIdx)
        {
            int idx = (int)h;
            if (skinIdx <= 0) return true;
            if (Data.HeroOwnedSkinMasks == null || idx < 0 || idx >= Data.HeroOwnedSkinMasks.Length) return false;
            return (Data.HeroOwnedSkinMasks[idx] & (1 << skinIdx)) != 0;
        }

        public RuneItem GetRuneById(int runeId)
        {
            if (runeId <= 0 || Data.RuneBag == null) return null;
            for (int i = 0; i < Data.RuneBag.Count; i++)
            {
                if (Data.RuneBag[i] != null && Data.RuneBag[i].id == runeId) return Data.RuneBag[i];
            }
            return null;
        }

        public int GetHeroRuneSlot(HeroId h, int slotIdx)
        {
            int idx = (int)h * GameBalance.HeroRuneSlotCount + slotIdx;
            if (Data.HeroRuneSlots == null || idx < 0 || idx >= Data.HeroRuneSlots.Length) return 0;
            return Data.HeroRuneSlots[idx];
        }

        public int FindRuneOwnerHeroIndex(int runeId)
        {
            if (runeId <= 0 || Data.HeroRuneSlots == null) return -1;
            for (int h = 0; h < GameBalance.HeroCount; h++)
            {
                for (int s = 0; s < GameBalance.HeroRuneSlotCount; s++)
                {
                    if (Data.HeroRuneSlots[h * GameBalance.HeroRuneSlotCount + s] == runeId) return h;
                }
            }
            return -1;
        }

        public HeroComputedStats ComputeHeroStats(HeroId h)
        {
            int lv = Math.Max(1, HeroLevelOf(h));
            HeroBaseStats b = GameBalance.GetHeroBaseStats(h, lv);
            var st = new HeroComputedStats
            {
                BaseHp = b.Hp,
                BaseAtk = b.Atk,
                BaseDef = b.Def,
                BaseRes = b.Res,
                BaseSpd = b.Spd,
                BaseRng = b.Rng,
                BaseCrit = b.Crit,
                BaseCritDmg = b.CritDmg,
                BaseRegen = b.Regen,
                BaseCdr = b.Cdr,
                ActiveSetsSummary = "",
            };

            int[] counts = new int[GameBalance.RuneTypeCount];
            for (int s = 0; s < GameBalance.HeroRuneSlotCount; s++)
            {
                RuneItem r = GetRuneById(GetHeroRuneSlot(h, s));
                if (r == null) continue;
                int rt = Math.Max(0, Math.Min(GameBalance.RuneTypeCount - 1, r.type));
                counts[rt]++;
                float v = GameBalance.RuneStatValue(rt, r.level, r.stars);
                switch ((RuneType)rt)
                {
                    case RuneType.Hp: st.BonusHp += v; break;
                    case RuneType.Atk: st.BonusAtk += v; break;
                    case RuneType.Def: st.BonusDef += v; break;
                    case RuneType.Spd: st.BonusSpdPct += v; break;
                    case RuneType.Crit: st.BonusCrit += v; break;
                    case RuneType.Cdr: st.BonusCdr += v; break;
                }
            }

            var activeSets = new List<string>();
            if (counts[(int)RuneType.Hp] >= 2) { st.BonusHp += (float)Math.Round(b.Hp * 0.15f); activeSets.Add("+15% Máu"); }
            if (counts[(int)RuneType.Atk] >= 2) { st.BonusAtk += (float)Math.Round(b.Atk * 0.12f); activeSets.Add("+12% Công"); }
            if (counts[(int)RuneType.Def] >= 2) { st.BonusDef += (float)Math.Round(b.Def * 0.18f); activeSets.Add("+18% Thủ"); }
            if (counts[(int)RuneType.Spd] >= 2) { st.BonusSpdPct += 10f; activeSets.Add("+10% Tốc"); }
            if (counts[(int)RuneType.Crit] >= 2) { st.BonusCritDmg += 20f; activeSets.Add("+20% ST chí mạng"); }
            if (counts[(int)RuneType.Cdr] >= 2) { st.BonusCdr += 8f; activeSets.Add("-8% hồi chiêu"); }

            HeroSkinDef skin = GameBalance.GetHeroSkinDef(h, GetHeroSkin(h));
            if (skin.DmgPct > 0f) st.BonusAtk += (float)Math.Round(b.Atk * skin.DmgPct);
            if (skin.CritPct > 0f) st.BonusCrit += skin.CritPct * 100f;
            if (skin.CdrPct > 0f) st.BonusCdr += skin.CdrPct * 100f;
            if (GetHeroSkin(h) > 0) st.BonusRes += 12f;

            st.ActiveSetsSummary = activeSets.Count > 0 ? string.Join(" | ", activeSets.ToArray()) : "Chưa có bộ 2 nào";
            return st;
        }

        public double HeroDamageMult
        {
            get
            {
                double baseMul = GameBalance.HeroArmyDamageMult(SelectedHero, HeroLevel, Data.GearRarity[(int)GearSlot.Weapon], Data.GearLevel[(int)GearSlot.Weapon]);
                int pass1 = GetHeroSkillLevel(SelectedHero, 1);
                int pass2 = GetHeroSkillLevel(SelectedHero, 2);
                double skillBonus = 1.0;
                if (SelectedHero == HeroId.Aldric) skillBonus += 0.05 * pass1;
                else if (SelectedHero == HeroId.Garrick) skillBonus += 0.04 * pass2;
                else if (SelectedHero == HeroId.Ignis) skillBonus += 0.05 * pass1;
                HeroComputedStats st = ComputeHeroStats(SelectedHero);
                double runeAtkMul = st.BaseAtk > 1f ? Math.Min(1.22, 1.0 + (st.BonusAtk / st.BaseAtk) * 0.25) : 1.0;
                HeroSkinDef skin = GameBalance.GetHeroSkinDef(SelectedHero, GetHeroSkin(SelectedHero));
                return Math.Min(1.50, baseMul * skillBonus * runeAtkMul * (1.0 + skin.DmgPct));
            }
        }
        public double HeroGoldMult
        {
            get
            {
                double baseGold = GameBalance.HeroGoldMult(SelectedHero, HeroLevel, Data.GearRarity[(int)GearSlot.Banner], Data.GearLevel[(int)GearSlot.Banner]);
                HeroSkinDef skin = GameBalance.GetHeroSkinDef(SelectedHero, GetHeroSkin(SelectedHero));
                double relicGold = GameBalance.RelicGoldMult(Data.TowerRelicLevels);
                int pass1 = SelectedHero == HeroId.Garrick ? GetHeroSkillLevel(SelectedHero, 1) : 0;
                double skillGold = 1.0 + 0.08 * pass1;
                return Math.Min(2.40, baseGold * relicGold * skillGold * (1.0 + skin.GoldPct));
            }
        }
        public float HeroCritBonus
        {
            get
            {
                float baseCrit = GameBalance.HeroCritBonus(SelectedHero, HeroLevel, Data.GearRarity[(int)GearSlot.Ring], Data.GearLevel[(int)GearSlot.Ring]);
                HeroComputedStats st = ComputeHeroStats(SelectedHero);
                float stormRelic = GameBalance.RelicStormCritBonus(Data.TowerRelicLevels);
                float skillCrit = SelectedHero == HeroId.Lyra ? (0.05f * GetHeroSkillLevel(SelectedHero, 1)) : 0f;
                return Math.Min(0.55f, baseCrit + st.BonusCrit * 0.01f + stormRelic + skillCrit);
            }
        }
        public double HeroPhaseMult { get { return GameBalance.HeroPhaseDamageMult(SelectedHero, HeroLevel, Data.GearRarity[(int)GearSlot.Ring], Data.GearLevel[(int)GearSlot.Ring]); } }
        public double HeroBossDamageMult
        {
            get
            {
                HeroSkinDef skin = GameBalance.GetHeroSkinDef(SelectedHero, GetHeroSkin(SelectedHero));
                double skillBoss = SelectedHero == HeroId.Ignis ? (1.0 + 0.10 * GetHeroSkillLevel(SelectedHero, 1)) : 1.0;
                return Math.Min(1.45, GameBalance.HeroBossDamageMult(SelectedHero, HeroLevel) * skillBoss * (1.0 + skin.BossPct));
            }
        }
        public float HeroSkillCooldown
        {
            get
            {
                float baseCd = GameBalance.HeroSkillCooldown(SelectedHero, Data.GearRarity[(int)GearSlot.Armor], Data.GearLevel[(int)GearSlot.Armor]);
                HeroComputedStats st = ComputeHeroStats(SelectedHero);
                float skillCdr = SelectedHero == HeroId.Lyra ? (0.06f * GetHeroSkillLevel(SelectedHero, 2)) : 0f;
                float cdrPct = Math.Min(0.55f, (st.BaseCdr + st.BonusCdr) * 0.01f + skillCdr);
                return Math.Max(6.0f, baseCd * (1f - cdrPct));
            }
        }
        public float HeroSkillCharge { get { return IsActiveSkillUnlocked(SelectedHero) ? _heroSkillCharge : 0f; } }
        public int ManualSkillCasts { get; private set; }
        public void NoteManualSkillCast() { ManualSkillCasts++; }
        public void GuideChargeSkill() { if (IsActiveSkillUnlocked(SelectedHero) && _heroSkillCharge < 1f) { _heroSkillCharge = 1f; RaiseChanged(); } }
        public bool HeroSkillReady { get { return !_heroIsDead && IsActiveSkillUnlocked(SelectedHero) && _heroSkillCharge >= 1f; } }
        public float HeroSkillBuffLeft { get { return Math.Max(0f, _heroSkillBuffLeft); } }
        public HeroId HeroBuffSource { get { return _heroBuffSource; } }
        public int TutorialStep { get { return Data.TutorialStep; } }
        /// <summary>Bai huong dan tan tay 7 buoc: 1 Sinh thap, 2 Ghep, 3 Nang cap, 4 Ra lenh Tuong, 5 Tu dong, 6 Mo Tuong, 7 Cua hang + qua.</summary>
        public const int TutorialLastStep = 8;   // 1 Sinh thap, 2 Ghep, 3 Nang cap, 4 Ra lenh Tuong, 5 Tu dong, 6 Tuong, 7 Cua hang, 8 Nhan qua
        public const int TutorialDone = 9;
        /// <summary>HudScreen bat khi buoc huong dan can nguoi choi bam: Tick bo qua toan bo (dung hinh).</summary>
        public bool TutorialFreeze;
        public bool GuideFreeze;      // buoc huong dan DUNG KY NANG: dung hinh cho nguoi choi bam nut
        public bool GuideSkillHold;   // giu AUTO khong tu tung chieu trong buoc do (de nguoi choi tu bam)
        float _tutStep1Time;
        bool _tutStep1Ack;
        public void AckTutorialStep1() { if (Data.TutorialStep == 1) { _tutStep1Ack = true; RaiseChanged(); } }
        public bool IsTutorialActive { get { return Data.TutorialStep >= 1 && Data.TutorialStep <= TutorialLastStep && TutorialGateOpen(Data.TutorialStep); } }

        // ---------------- MO KHOA DAN: choi toi dau mo ra toi do ----------------
        // Man 1: chi co thap tu sinh + ghep; thua lan 1 (mat 3 mang, reset man) -> mo NANG CAP (+ Tu ghep). KHONG day Tuong / Cua hang o Man 1.
        // Qua Man 1 (Man 2): mo TUONG + cac nut con lai, bai huong dan Tuong (buoc 4-6) -> CUA HANG (buoc 7) -> qua tan thu (buoc 8).
        public bool UpgradeUnlocked { get { return Data.AllUnlocked || Data.UnlockStage >= 1; } }
        public bool HeroUnlocked { get { return Data.AllUnlocked || Data.UnlockStage >= 3; } }
        public bool ShopUnlocked { get { return Data.AllUnlocked || (Data.UnlockStage >= 3 && Data.TutorialStep >= 7); } }
        public bool MiscUnlocked { get { return Data.UnlockStage >= 3; } }   // nhiem vu, ruong, quang cao, dau truong...: mo sau khi QUA MAN 1
        /// <summary>Gia tri tang dan moi lan mo them tinh nang (HUD dung de bao "MO KHOA").</summary>
        public int UnlockLevel { get { return (UpgradeUnlocked ? 1 : 0) + (HeroUnlocked ? 1 : 0) + (ShopUnlocked ? 1 : 0) + (MiscUnlocked ? 1 : 0); } }

        /// <summary>Buoc huong dan chi hien khi tinh nang cua buoc do da duoc mo (buoc 3 sau thua lan 1, buoc 4-8 khi sang Man 2).</summary>
        bool TutorialGateOpen(int step)
        {
            if (step == 3) return UpgradeUnlocked;
            if (step >= 4 && step <= 6) return HeroUnlocked;   // Man 2
            return true;
        }

        /// <summary>Thua (het 3 mang, reset man): mo dan tinh nang. Lan 2 chi tinh khi da lam xong buoc NANG CAP.</summary>
        void RegisterDefeatUnlock()
        {
            if (Data.AllUnlocked) return;
            if (Data.UnlockStage == 0) Data.UnlockStage = 1;
        }

        public int GetMetaLevel(MetaUpgradeId id) { return Data.MetaUpgradeLevels[(int)id]; }
        public double MetaDamageMult { get { return GameBalance.MetaDamageMultiplier(Data.Medals, GetMetaLevel(MetaUpgradeId.WarBanner)); } }
        public double MetaGoldMult { get { return GameBalance.MetaGoldMultiplier(Data.Medals, GetMetaLevel(MetaUpgradeId.GoldenVault)); } }
        public double TotalDamageMult { get { return MetaDamageMult * HeroDamageMult; } }
        public double TotalGoldMult { get { return MetaGoldMult * HeroGoldMult; } }
        public double MetaPowerMult { get { return TotalDamageMult; } }
        public double AdGoldMult { get { return _adBoostLeft > 0f ? GameBalance.AdBoostMultiplier : 1.0; } }
        public float AdBoostTimeLeft { get { return Math.Max(0f, _adBoostLeft); } }
        // Tat ca thap spawn ra LUON la Thap Cap 1 (auto-merge & keo tha ghep tu cap thap nhat len!)
        public int StartSpawnTier { get { return 1; } }

        public int ChapterSpecialLevel { get { return GetLevel(UpgradeId.ChapterSpecial); } }
        public float CurrentPowerTileSpeedMul { get { return GameBalance.PowerTileSpeedMultiplier(Data.Chapter, ChapterSpecialLevel); } }
        public int CurrentFreezeHitsRequired { get { return GameBalance.FreezeHitsNeeded(Data.Chapter, ChapterSpecialLevel); } }
        public double ChapterGoldMult { get { return GameBalance.ChapterSpecialGoldMultiplier(Data.Chapter, ChapterSpecialLevel); } }

        // Giu lai co che dac trung theo 5 Ban Do: Map 2 = Solar Power Tile | Map 3 = Ice Freeze | Map 5 = Volcano Overheat (Map 1 & 4 cho user chot them!)
        public bool HasPowerTileMechanic { get { int m = Data.CurrentMap; return m >= 11 && m <= 15; } }   // Thao Nguyen Vang + 5 map SA MAC: o nang luong x1.5 toc do ban
        public bool HasIceFreezeMechanic { get { int m = Data.CurrentMap; return m >= 6 && m <= 10; } }   // Thung Lung Bang + 5 map BANG: dong bang thap
        public bool HasOverheatMechanic { get { int m = Data.CurrentMap; return m >= 16 && m <= 20; } }   // Nui Lua + 5 map NUI LUA: qua nhiet
        public int PowerSlot { get { return HasPowerTileMechanic ? _powerSlot : -1; } }
        public int FreezeHitsAt(int slot) { return slot >= 0 && slot < _freezeHits.Length ? _freezeHits[slot] : 0; }
        public float HeatAt(int slot) { return slot >= 0 && slot < _slotHeat.Length ? _slotHeat[slot] : 0f; }
        public bool IsOverheatedAt(int slot) { return slot >= 0 && slot < _slotOverheated.Length && _slotOverheated[slot]; }

        public BigInteger PendingMedals
        {
            get
            {
                float phaseRatio = 1f - NumberFormat.Ratio(PhaseRemainingHp, PhaseMaxHp);
                return GameBalance.CalculatePrestigeMedals(
                    Data.RunGoldEarned,
                    Data.HighestBossCleared,
                    phaseRatio,
                    Data.Chapter,
                    GetMetaLevel(MetaUpgradeId.MedalMagnet));
            }
        }
        public bool CanAdvancePhase { get { return IsPhaseGoalCompleted; } }

        // Idle
        public IReadOnlyList<Monster> Monsters { get { return _monsters; } }
        public IReadOnlyList<AllyUnit> Allies { get { return _allies; } }

        // Boss
        public GameMode Mode { get; private set; }
        public int BossStage { get; private set; }
        public BigInteger BossHp { get; private set; }
        public BigInteger BossMaxHp { get; private set; }
        public float BossTimeLeft { get; private set; }

        public MergeGame()
        {
            Data = SaveService.Load() ?? PlayerData.CreateNew();
            Data.EnsureDefaults();
            ClampRebalancedSave();
            Data.UnlockedSlots = Math.Min(Data.UnlockedSlots, Math.Max(1, GameBalance.MapSlotCount(Data.CurrentMap) - 1));   // luon con it nhat 1 o khoa
            ResetCooldowns();
            ResetChapterMechanics();
            ResetHeroPositionToMapStand();
            CheckOffline();
        }

        void ClampRebalancedSave()
        {
            for (int i = 0; i < Data.UpgradeLevels.Length && i < GameBalance.UpgradeCount; i++)
            {
                int maxLv = GameBalance.UpgradeMaxLevel((UpgradeId)i);
                if (Data.UpgradeLevels[i] > maxLv) Data.UpgradeLevels[i] = maxLv;
            }
            if (Data.TowerRelicLevels != null)
            {
                for (int i = 0; i < Data.TowerRelicLevels.Length; i++)
                {
                    if (Data.TowerRelicLevels[i] > GameBalance.TowerRelicMaxLevel)
                        Data.TowerRelicLevels[i] = GameBalance.TowerRelicMaxLevel;
                }
            }
        }

        static void Publish<TMessage>(TMessage message) where TMessage : IMessage
        {
            WorldMessenger.Publisher.Scope<GameplayScope>().Publish(message, logger: WorldMessenger.QuietLogger);
        }

        // ---------------- Truy van ----------------
        public int MapTotalSlots { get { return GameBalance.MapSlotCount(Data.CurrentMap); } }
        public int EffectiveUnlockedSlots { get { return Math.Min(Data.UnlockedSlots, MapTotalSlots); } }
        public bool IsUnlocked(int slot) { return slot >= 0 && slot < EffectiveUnlockedSlots; }
        public int TierAt(int slot) { return slot >= 0 && slot < Data.SlotTiers.Length ? Data.SlotTiers[slot] : 0; }
        public int GetLevel(UpgradeId id) { return Data.UpgradeLevels[(int)id]; }
        public float SpawnInterval { get { return GameBalance.SpawnInterval(GetLevel(UpgradeId.SpawnInterval), Data.HighestBossCleared, GetMetaLevel(MetaUpgradeId.RapidFoundry)); } }
        public float SpawnProgress { get { return Math.Min(1f, Data.SpawnTimer / SpawnInterval); } }
        public bool BoardFull { get { return CollectEmptySlots() == 0; } }

        public bool IsWarned(int slot)
        {
            return _warnSlots.Contains(slot);
        }

        public bool IsBossWarning { get { return Mode == GameMode.Boss && _warnSlots.Count > 0; } }
        public float BossWarnTimeLeft { get { return Math.Max(0f, _bossWarnLeft); } }

        /// <summary>0..1 tien do bao hieu (Boss "gong" suc truoc khi dap).</summary>
        public float BossWarnProgress
        {
            get
            {
                if (!IsBossWarning) return 0f;
                return 1f - Math.Max(0f, _bossWarnLeft) / GameBalance.BossTelegraphSeconds;
            }
        }

        public int CountTowers()
        {
            int n = 0;
            for (int i = 0; i < Data.UnlockedSlots; i++)
            {
                if (Data.SlotTiers[i] > 0) n++;
            }
            return n;
        }

        /// <summary>Cap thap cao nhat tung dat duoc; quyet dinh the loai va cap quai duoc mo.</summary>
        public int Era
        {
            get { return Math.Max(1, Data.HighestTierReached); }
        }

        void NoteTier(int tier)
        {
            if (tier > Data.HighestTierReached) Data.HighestTierReached = tier;
        }

        /// <summary>He so toc do ban/xuat quan thuc te cua 1 o (PowerTile, Dong bang, Buff pha bang, Qua nhiet, Ad Boost, Hero Skill).</summary>
        public float GetSlotSpeedMultiplier(int slot)
        {
            float mul = _adBoostLeft > 0f ? GameBalance.AdBoostMultiplier : 1f;
            if (_heroSkillBuffLeft > 0f && _heroBuffSource == HeroId.Aldric) mul *= GameBalance.HeroSkillSpeedMul;
            int tier = (slot >= 0 && slot < Data.SlotTiers.Length) ? Data.SlotTiers[slot] : 0;
            if (tier > 0) mul *= GameBalance.RelicTowerSpeedMult(tier, Data.TowerRelicLevels);
            HeroComputedStats hst = ComputeHeroStats(SelectedHero);
            if (hst.BonusSpdPct > 0f) mul *= (1f + hst.BonusSpdPct * 0.006f);
            if (HasPowerTileMechanic && slot == _powerSlot) mul *= CurrentPowerTileSpeedMul;
            if (HasIceFreezeMechanic && _freezeHits[slot] > 0) mul *= GameBalance.FrozenSpeedMultiplier(Data.Chapter, ChapterSpecialLevel);
            if (_thawBoostTimer[slot] > 0f) mul *= GameBalance.ThawBoostSpeedMul;
            if (HasOverheatMechanic && _slotOverheated[slot]) mul *= GameBalance.OverheatSpeedMul;
            return mul;
        }

        /// <summary>Cham vao thanh Auto-Spawn de tua nhanh thoi gian sinh thap (thao tac chu dong ngay tu Ch.1!).</summary>
        public bool TapSpawnBar()
        {
            // Da bo co che bam tua nhanh Tap Spawn — thap chi tu dong spawn theo dong ho!
            return false;
        }

        /// <summary>Tong sat thuong moi giay cua ca ban (co tinh ca o PowerTile x2, dong bang, qua nhiet).</summary>
        public BigInteger TotalDps()
        {
            int dmgLevel = GetLevel(UpgradeId.TowerDamage);
            int bossesCleared = Data.HighestBossCleared;
            double metaMult = MetaPowerMult;
            BigInteger sum = BigInteger.Zero;
            for (int i = 0; i < Data.UnlockedSlots; i++)
            {
                int tier = Data.SlotTiers[i];
                if (tier <= 0) continue;
                BigInteger baseDmg = GameBalance.TowerDamage(tier, dmgLevel, bossesCleared, metaMult);
                sum += NumberFormat.Mul(baseDmg, GetSlotSpeedMultiplier(i));
            }
            return NumberFormat.Mul(sum, 1.0 / GameBalance.AttackInterval);
        }

        /// <summary>Kich hoat boost tam thoi x2 toc do & vang (hook cho Rewarded Ads).</summary>
        public void ActivateAdBoost()
        {
            _adBoostLeft = GameBalance.AdBoostDuration;
            RaiseChanged();
        }

        /// <summary>Cham truc tiep vao o da mo: pha bang (Chuong 3) hoac tuoi nuoc ha nhiet (Chuong 4).</summary>
        public bool TryInteractSlot(int slot)
        {
            if (!IsUnlocked(slot) || Data.SlotTiers[slot] <= 0) return false;

            if (HasIceFreezeMechanic && _freezeHits[slot] > 0)
            {
                _freezeHits[slot]--;
                if (_freezeHits[slot] <= 0)
                {
                    _freezeAutoTimer[slot] = 0f;
                    _thawBoostTimer[slot] = GameBalance.ThawBoostSeconds; // pha bang bang tay -> tang +30% toc ban 4s!
                }
                Publish(new SlotIceHitMessage(slot, _freezeHits[slot]));
                RaiseChanged();
                return true;
            }

            if (HasOverheatMechanic && _slotHeat[slot] > 0.05f)
            {
                float cool = GameBalance.WaterCoolAmount(Data.Chapter, ChapterSpecialLevel);
                _slotHeat[slot] = Math.Max(0f, _slotHeat[slot] - cool);
                if (_slotHeat[slot] < 0.7f) _slotOverheated[slot] = false;
                Publish(new SlotWaterSplashMessage(slot, _slotHeat[slot]));
                RaiseChanged();
                return true;
            }
            return false;
        }

        void ResetChapterMechanics()
        {
            for (int i = 0; i < GameBalance.TotalSlots; i++)
            {
                _freezeHits[i] = 0;
                _freezeAutoTimer[i] = 0f;
                _thawBoostTimer[i] = 0f;
                _slotHeat[i] = 0f;
                _slotOverheated[i] = false;
            }
            _freezeTimer = 8f;
            _powerTileTimer = GameBalance.PowerTileDuration(Data.Chapter, ChapterSpecialLevel);
            _powerSlot = HasPowerTileMechanic ? _rng.Next(Math.Max(1, Data.UnlockedSlots)) : -1;
            ResetHeroPositionToMapStand();
            _mapGems.Clear();
            _mapGemSpawnTimer = 10f;
        }

        public void ResetHeroPositionToMapStand()
        {
            MapDef def = CurrentMapDef;
            if (def != null && def.HeroStand != null && def.HeroStand.Length >= 2)
            {
                _heroPosX = _heroTargetX = def.HeroStand[0];
                _heroPosY = _heroTargetY = def.HeroStand[1];
            }
            else
            {
                _heroPosX = _heroTargetX = 0.5f;
                _heroPosY = _heroTargetY = 0.5f;
            }
            _heroIsMoving = false;
            _heroManualMove = false;      // sang man: bo lenh tay / chieu dang cho cu, de AUTO tim quai tiep
            _heroAutoGrace = 0f;
            _pendingSkillType = 0;
            _heroLeapActive = false;
            _heroInvincibleLeft = 0f;
            _heroAttackCd = 0.35f;
            _heroIsDead = false;
            _heroRespawnLeft = 0f;
            _heroMaxHpCached = HeroMaxHp;
            _heroCurrentHp = _heroMaxHpCached;
            _heroOutOfCombatTimer = 0f;
        }

        public void CommandHeroMove(float normX, float normY)
        {
            if (_heroIsDead) return;
            // Di chuyen tay HUY chieu dang chay toi: hoan lai nang luong skill, khong tu nhay chieu o cho cu!
            if (_pendingSkillType != 0)
            {
                _pendingSkillType = 0;
                _heroSkillCharge = 1f;
            }
            _heroManualMove = true;
            if (Data.TutorialStep == 4) { Data.TutorialStep = 5; RaiseChanged(); }   // Buoc 4: da ra lenh cho Tuong
            _heroTargetX = Math.Max(0.06f, Math.Min(0.94f, normX));
            _heroTargetY = Math.Max(0.11f, Math.Min(0.89f, normY));
            float dx = _heroTargetX - _heroPosX;
            if (Math.Abs(dx) > 0.005f) _heroFacingX = dx >= 0f ? 1f : -1f;
            _heroIsMoving = true;
            Publish(new HeroMoveCommandMessage(_heroTargetX, _heroTargetY));
        }

        void TickHeroUnit(float dt)
        {
            float aspect = ArenaAspect > 0.2f ? ArenaAspect : (9f / 16f);
            HeroId hero = SelectedHero;
            HeroComputedStats hst = ComputeHeroStats(hero);
            float maxHp = Math.Max(100f, hst.BaseHp + hst.BonusHp);
            if (Math.Abs(maxHp - _heroMaxHpCached) > 0.5f)
            {
                float ratio = _heroMaxHpCached > 1f ? (_heroCurrentHp / _heroMaxHpCached) : 1f;
                _heroMaxHpCached = maxHp;
                if (!_heroIsDead) _heroCurrentHp = Math.Max(1f, Math.Min(maxHp, ratio * maxHp));
            }

            // 1. Neu Hero dang guc xuong -> cho het thoi gian hoi sinh ngay tai cho!
            if (_heroIsDead)
            {
                _pendingSkillType = 0;
                _heroLeapActive = false;
                _heroInvincibleLeft = 0f;
                for (int i = 0; i < _monsters.Count; i++) _monsters[i].EngagingHero = false;
                _heroRespawnLeft -= dt;
                if (_heroRespawnLeft <= 0f)
                {
                    _heroIsDead = false;
                    _heroRespawnLeft = 0f;
                    _heroCurrentHp = maxHp;
                    _heroOutOfCombatTimer = 0f;
                    Publish(new HeroRevivedMessage(hero));
                    RaiseChanged();
                }
                return;
            }

            if (_heroInvincibleLeft > 0f)
            {
                _heroInvincibleLeft = Math.Max(0f, _heroInvincibleLeft - dt);
                if (_heroInvincibleLeft <= 0f) RaiseChanged();
            }

            // 1b. Aldric dang NHAY TREN KHONG (Holy Leap Slam)!
            if (_heroLeapActive)
            {
                _heroLeapTime += dt;
                float u = Math.Min(1f, _heroLeapTime / HeroLeapDuration);
                _heroPosX = _heroLeapStartX + (_heroLeapEndX - _heroLeapStartX) * u;
                _heroPosY = _heroLeapStartY + (_heroLeapEndY - _heroLeapStartY) * u;
                _heroIsMoving = false;
                if (u >= 1f)
                {
                    _heroLeapActive = false;
                    ExecuteKnightSlamImpact(_heroLeapEndX, _heroLeapEndY);
                }
                return;
            }

            // 1c. AUTO: tu tim quai gan nhat -> co skill thi tung chieu, khong thi chay bam duoi va danh thuong
            TickHeroAutoPilot(dt, aspect, hero);

            // 2. Di chuyen Hero toi diem nguoi choi bam (hoac chay vao tam tung skill!)
            if (_heroIsMoving)
            {
                float dx = _heroTargetX - _heroPosX;
                float dy = (_heroTargetY - _heroPosY) * aspect;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                float moveSpeed = GameBalance.HeroMoveSpeed(hero);
                if (HeroIsRaging) moveSpeed *= 1.55f;
                else if (_pendingSkillType == 2) moveSpeed *= 1.45f; // Vexia lao nhanh den diem van no!
                else if (_pendingSkillType == 1) moveSpeed *= 1.25f; // Aldric chay vao tam nhay!

                // Aldric: vua vao tam nhay (0.19f) -> NHAY CAM THUONG NGAY!
                if (_pendingSkillType == 1 && hero == HeroId.Aldric && dist <= 0.19f)
                {
                    _pendingSkillType = 0;
                    _heroIsMoving = false;
                    StartKnightLeap(_pendingSkillX, _pendingSkillY);
                    return;
                }

                float step = moveSpeed * dt;
                if (dist <= step || dist < 0.004f)
                {
                    _heroPosX = _heroTargetX;
                    _heroPosY = _heroTargetY;
                    _heroIsMoving = false;
                    if (_heroManualMove)
                    {
                        _heroManualMove = false;
                        _heroAutoGrace = 0.8f;
                    }
                    if (_pendingSkillType == 1 && hero == HeroId.Aldric)
                    {
                        _pendingSkillType = 0;
                        StartKnightLeap(_pendingSkillX, _pendingSkillY);
                        return;
                    }
                    if (_pendingSkillType == 2 && hero == HeroId.Ignis)
                    {
                        _pendingSkillType = 0;
                        ExecuteAssassinRageActivate(_heroPosX, _heroPosY);
                    }
                }
                else
                {
                    float frac = step / dist;
                    _heroPosX += dx * frac;
                    _heroPosY += (_heroTargetY - _heroPosY) * frac;
                    if (Math.Abs(dx) > 0.003f) _heroFacingX = dx >= 0f ? 1f : -1f;
                }
            }

            // 2b. Hero chay den nhat Da Quy / Gem roi tren duong (KHONG nhat bang chuot!)
            CheckHeroPickupMapGems(aspect);

            // 3. Hoi mau tu nhien khi thoat giao tranh 3 giay
            if (_heroOutOfCombatTimer > 0f)
            {
                _heroOutOfCombatTimer = Math.Max(0f, _heroOutOfCombatTimer - dt);
            }
            else if (_heroCurrentHp < maxHp)
            {
                _heroCurrentHp = Math.Min(maxHp, _heroCurrentHp + hst.BaseRegen * dt);
            }

            MapDef def = CurrentMapDef;
            if (def == null || def.Paths == null || def.Paths.Length == 0 || Mode == GameMode.Boss) return;

            // 4. Quai va Hero giao tranh (Quai can chien/danh xa co tam danh rieng -> dung lai dam/ban Hero!)
            int meleeEngaged = 0;
            int rangedEngaged = 0;
            bool heroIsMelee = !GameBalance.HeroIsRanged(hero);
            float heroDef = Math.Max(0f, hst.BaseDef + hst.BonusDef);
            float defFactor = 100f / (100f + heroDef);

            for (int i = 0; i < _monsters.Count; i++)
            {
                Monster m = _monsters[i];
                if (!m.Alive || m.StunTimer > 0f) { m.EngagingHero = false; continue; }

                float mx, my;
                GetMonsterNormPos(m, out mx, out my);
                if (mx < 0.02f || mx > 0.98f || my < 0.02f || my > 0.98f)
                {
                    m.EngagingHero = false;
                    continue;
                }

                float mRange = GameBalance.MonsterAttackRange(m.Species, m.IsFinalBoss);
                float mdx = mx - _heroPosX;
                float mdy = (my - _heroPosY) * aspect;
                bool inMonsterRange = (mdx * mdx + mdy * mdy) <= (mRange * mRange);
                bool mRanged = !m.IsFinalBoss && GameBalance.MonsterIsRanged(m.Species);

                // Neu Hero dang chay ra xa khoi tam quai -> quai thoat giao tranh & di tiep!
                if (!inMonsterRange)
                {
                    m.EngagingHero = false;
                    continue;
                }

                // Toi da 2 quai can chien (+ 2 quai danh xa) giao tranh cung luc de Hero khong chet tuc thi
                bool canEngage = mRanged ? (rangedEngaged < 2) : (meleeEngaged < (heroIsMelee ? 2 : 1));
                if (!canEngage)
                {
                    m.EngagingHero = false;
                    continue;
                }

                m.EngagingHero = true;
                if (mRanged) rangedEngaged++; else meleeEngaged++;

                m.HeroAttackCd -= dt;
                if (m.HeroAttackCd <= 0f)
                {
                    m.HeroAttackCd = GameBalance.MonsterAttackInterval(m.Species, m.IsFinalBoss);
                    // Vexia trong trang thai SHADOW RAGE -> BAT TU 100%, khong mat mau!
                    if (_heroInvincibleLeft > 0f)
                    {
                        Publish(new MonsterAttackedHeroMessage(m, 0f, mRanged));
                        continue;
                    }
                    float raw = GameBalance.MonsterAttackDamage(Data.CurrentMap, Data.CurrentWave, Data.Chapter, m.IsMiniBoss, m.IsFinalBoss);
                    float actual = Math.Max(4f, raw * defFactor);
                    _heroCurrentHp -= actual;
                    _heroOutOfCombatTimer = 3.2f;
                    Publish(new MonsterAttackedHeroMessage(m, actual, mRanged));

                    if (_heroCurrentHp <= 0f)
                    {
                        _heroCurrentHp = 0f;
                        _heroIsDead = true;
                        _heroIsMoving = false;
                        _pendingSkillType = 0;
                        _heroLeapActive = false;
                        _heroRespawnLeft = HeroRespawnDuration;
                        for (int k = 0; k < _monsters.Count; k++) _monsters[k].EngagingHero = false;
                        Publish(new HeroDownedMessage(hero, _heroRespawnLeft));
                        RaiseChanged();
                        return;
                    }
                }
            }

            // 5. Hero tu dong tan cong quai trong TAM DANH RIENG — CHI DANH KHI DUNG YEN (KHONG VUA DI VUA CHEM!)
            float spdMul = 1f + (hero == HeroId.Lyra ? 0.15f * GetHeroSkillLevel(hero, 2) : 0f);
            if (HeroIsRaging) spdMul *= 1.50f;
            _heroAttackCd -= dt * spdMul;
            if (_heroIsMoving || _heroAttackCd > 0f || _monsters.Count == 0) return;

            float range = GameBalance.HeroAttackRange(hero);
            float r2 = range * range;
            Monster best = null;
            float bestMx = _heroPosX;
            for (int i = 0; i < _monsters.Count; i++)
            {
                Monster m = _monsters[i];
                if (!m.Alive) continue;
                float mx, my;
                GetMonsterNormPos(m, out mx, out my);
                if (mx < 0.02f || mx > 0.98f || my < 0.02f || my > 0.98f) continue;
                float mdx = mx - _heroPosX;
                float mdy = (my - _heroPosY) * aspect;
                if (mdx * mdx + mdy * mdy > r2) continue;
                if (best == null || (m.EngagingHero && !best.EngagingHero) || (m.EngagingHero == best.EngagingHero && m.Progress > best.Progress))
                {
                    best = m;
                    bestMx = mx;
                }
            }
            if (best == null) return;

            _heroAttackCd = GameBalance.HeroAttackInterval(hero);
            if (!_heroIsMoving && Math.Abs(bestMx - _heroPosX) > 0.0005f)
                _heroFacingX = bestMx >= _heroPosX ? 1f : -1f;

            // Sat thuong danh thuong cua Hero tinh TRUC TIEP tu chi so Hero ATK + Rune + Skill noi tai (KHONG an theo TotalDps -> khong bao gio 1-shot!)
            BigInteger baseDmg = ComputeHeroNormalAttackDamage(hero);

            bool isCrit;
            float extraCrit = hero == HeroId.Ignis ? 0.14f : (hero == HeroId.Lyra ? 0.08f : 0.04f);
            if (HeroIsRaging) extraCrit += 0.35f;
            BigInteger dmg = ApplyCrit(baseDmg, out isCrit, extraCrit);

            // Tuong cung KIEM VANG: moi don danh tra 1/4 vang theo ti le sat thuong gay ra (kill van thuong day du nhu thap)
            BigInteger dealt = dmg < best.Hp ? dmg : best.Hp;
            BigInteger heroGold = best.MaxHp.Sign > 0 ? best.Gold * dealt / best.MaxHp / 4 : BigInteger.Zero;
            if (heroGold.Sign > 0) AddEarnedGold(heroGold);

            best.Hp -= dmg;
            Publish(new HeroAttackedMessage(hero, best, dmg, isCrit, GameBalance.HeroIsRanged(hero), heroGold));
            Publish(new MonsterDamagedMessage(best, dmg));
            if (hero == HeroId.Lyra && best.Alive) best.SlowTimer = Math.Max(best.SlowTimer, 1.5f);
            if (!best.Alive) KillMonster(best);
        }

        /// <summary>
        /// AUTO cua Hero. Chi chay khi bat AUTO, khong dang di chuyen tay, khong dang chay/nhay skill:
        ///  1) Tim quai GAN HERO NHAT tren san.
        ///  2) Skill da day -> tung chieu vao con do.
        ///  3) Chua co skill -> chay bam duoi, toi tam danh thi dung lai danh thuong.
        /// </summary>
        void TickHeroAutoPilot(float dt, float aspect, HeroId hero)
        {
            if (!Data.AutoSkillEnabled || _heroIsDead || GuideSkillHold) return;
            if (_heroManualMove || _pendingSkillType != 0 || _heroLeapActive) return;
            if (Mode == GameMode.Boss) return;
            if (_heroAutoGrace > 0f)
            {
                _heroAutoGrace -= dt;
                return;
            }

            Monster near = null;
            float nearD2 = float.MaxValue;
            float nmx = 0f, nmy = 0f;
            for (int i = 0; i < _monsters.Count; i++)
            {
                Monster m = _monsters[i];
                if (!m.Alive) continue;
                float mx, my;
                GetMonsterNormPos(m, out mx, out my);
                if (mx < 0.04f || mx > 0.96f || my < 0.04f || my > 0.96f) continue;
                float dx = mx - _heroPosX;
                float dy = (my - _heroPosY) * aspect;
                float d2 = dx * dx + dy * dy;
                if (d2 < nearD2)
                {
                    nearD2 = d2;
                    near = m;
                    nmx = mx;
                    nmy = my;
                }
            }

            if (near == null)
            {
                _heroIsMoving = false;   // Het quai: dung tai cho
                return;
            }

            if (HeroSkillReady)
            {
                float aimX, aimY;
                if (PickSkillAim(hero, out aimX, out aimY)) CastHeroSkillAt(aimX, aimY); else CastHeroSkillAt(nmx, nmy);
                return;
            }

            float stopDist = GameBalance.HeroAttackRange(hero) * 0.8f;
            float dist = (float)Math.Sqrt(nearD2);
            if (dist > stopDist)
            {
                _heroTargetX = Math.Max(0.06f, Math.Min(0.94f, nmx));
                _heroTargetY = Math.Max(0.11f, Math.Min(0.89f, nmy));
                _heroIsMoving = true;
            }
            else
            {
                _heroIsMoving = false;   // Da trong tam: dung lai de danh thuong
            }
            float fdx = nmx - _heroPosX;
            if (Math.Abs(fdx) > 0.003f) _heroFacingX = fdx >= 0f ? 1f : -1f;
        }

        /// <summary>Sát thương mỗi đòn đánh thường của Tướng đang chọn (hiển thị trong bảng thông tin).</summary>
        public BigInteger HeroNormalDamage { get { return ComputeHeroNormalAttackDamage(SelectedHero); } }

        /// <summary>Số đòn đánh thường mỗi giây (tính cả hiệu ứng tăng tốc của Kỹ năng/Cuồng nộ).</summary>
        public float HeroAttacksPerSecond
        {
            get
            {
                HeroId hero = SelectedHero;
                float spdMul = 1f + (hero == HeroId.Lyra ? 0.15f * GetHeroSkillLevel(hero, 2) : 0f);
                if (HeroIsRaging) spdMul *= 1.50f;
                return spdMul / Math.Max(0.1f, GameBalance.HeroAttackInterval(hero));
            }
        }

        BigInteger ComputeHeroNormalAttackDamage(HeroId hero)
        {
            HeroComputedStats st = ComputeHeroStats(hero);
            double atk = Math.Max(16.0, st.BaseAtk + st.BonusAtk);
            int sk2 = GetHeroSkillLevel(hero, 2);
            double skMul = hero == HeroId.Ignis ? (1.0 + 0.20 * sk2) : (hero == HeroId.Lyra ? 1.0 : (1.0 + 0.18 * sk2));
            double dmgVal = atk * skMul;
            if (HeroIsRaging) dmgVal *= 1.60;
            // Gioi han cung de Hero danh trong hang chuc -> tram (~20 .. ~280 DMG/don)
            dmgVal = Math.Min(300.0, dmgVal);
            BigInteger res = NumberFormat.FromDouble(Math.Round(dmgVal));
            return res < 12 ? new BigInteger(12) : res;
        }

        void CheckHeroPickupMapGems(float aspect)
        {
            if (_heroIsDead || _mapGems.Count == 0) return;
            const float pickupR2 = 0.062f * 0.062f;
            for (int i = _mapGems.Count - 1; i >= 0; i--)
            {
                MapGemDrop g = _mapGems[i];
                float dx = g.NormX - _heroPosX;
                float dy = (g.NormY - _heroPosY) * aspect;
                if (dx * dx + dy * dy <= pickupR2)
                {
                    bool isP; int amt;
                    TryCollectMapGem(g.Id, out isP, out amt);
                }
            }
        }

        void TickMapGems(float dt)
        {
            for (int i = _mapGems.Count - 1; i >= 0; i--)
            {
                _mapGems[i].LifeLeft -= dt;
                if (_mapGems[i].LifeLeft <= 0f)
                {
                    _mapGems.RemoveAt(i);
                    RaiseChanged();
                }
            }

            if (_mapGems.Count >= 2) return;
            _mapGemSpawnTimer -= dt;
            if (_mapGemSpawnTimer > 0f) return;
            _mapGemSpawnTimer = 18f + (float)_rng.NextDouble() * 14f;

            // Roi ngau nhien TREN DUONG DI ben trong ban do (khong sat ria, khong de len o thap -> Hero phai chay den nhat!)
            MapDef def = CurrentMapDef;
            if (def == null || def.Paths == null || def.Paths.Length == 0) return;
            float gx = 0.5f, gy = 0.5f;
            bool found = false;
            for (int tries = 0; tries < 24; tries++)
            {
                int pi = _rng.Next(def.Paths.Length);
                float t = 0.16f + (float)_rng.NextDouble() * 0.68f;
                float px, py;
                GameBalance.EvaluateMapPath(def.Paths[pi], t, out px, out py);
                float cx = px + ((float)_rng.NextDouble() * 2f - 1f) * 0.022f;
                float cy = py + ((float)_rng.NextDouble() * 2f - 1f) * 0.022f;
                if (cx < 0.14f || cx > 0.86f || cy < 0.16f || cy > 0.84f) continue;

                bool clash = false;
                if (def.SlotAnchors != null)
                {
                    for (int s = 0; s < def.SlotAnchors.Length; s++)
                    {
                        float dx = cx - def.SlotAnchors[s][0];
                        float dy = (cy - def.SlotAnchors[s][1]) * 0.5625f;
                        if (dx * dx + dy * dy < 0.075f * 0.075f) { clash = true; break; }
                    }
                }
                // Khong roi ngay duoi chan Hero luc dang dung
                float hdx = cx - _heroPosX;
                float hdy = (cy - _heroPosY) * 0.5625f;
                if (hdx * hdx + hdy * hdy < 0.09f * 0.09f) clash = true;

                if (!clash) { gx = cx; gy = cy; found = true; break; }
            }
            if (!found) return;

            bool isPurple = _rng.NextDouble() < 0.38;
            var drop = new MapGemDrop
            {
                Id = _nextMapGemId++,
                NormX = gx,
                NormY = gy,
                IsPurpleGem = isPurple,
                Amount = isPurple ? _rng.Next(2, 4) : _rng.Next(4, 9),
                LifeLeft = 38f,
            };
            _mapGems.Add(drop);
            Publish(new MapGemSpawnedMessage(drop.Id));
            RaiseChanged();
        }

        public bool TryCollectMapGem(int dropId, out bool isPurpleGem, out int amount)
        {
            isPurpleGem = false;
            amount = 0;
            for (int i = 0; i < _mapGems.Count; i++)
            {
                if (_mapGems[i].Id != dropId) continue;
                MapGemDrop g = _mapGems[i];
                _mapGems.RemoveAt(i);
                isPurpleGem = g.IsPurpleGem;
                amount = g.Amount;
                if (isPurpleGem) Data.Shards += amount;
                else Data.Gems += amount;
                Save();
                Publish(new MapGemCollectedMessage(g.Id, isPurpleGem, amount, g.NormX, g.NormY));
                RaiseChanged();
                return true;
            }
            return false;
        }

        void TickChapterMechanics(float dt)
        {
            if (_adBoostLeft > 0f)
            {
                _adBoostLeft = Math.Max(0f, _adBoostLeft - dt);
                if (_adBoostLeft <= 0f) RaiseChanged();
            }

            if (_heroSkillBuffLeft > 0f)
            {
                _heroSkillBuffLeft = Math.Max(0f, _heroSkillBuffLeft - dt);
                if (_heroSkillBuffLeft <= 0f) RaiseChanged();
            }

            if (IsActiveSkillUnlocked(SelectedHero) && _heroSkillCharge < 1f)
            {
                float prev = _heroSkillCharge;
                _heroSkillCharge = Math.Min(1f, _heroSkillCharge + dt / Math.Max(1f, HeroSkillCooldown));
                if (prev < 1f && _heroSkillCharge >= 1f) RaiseChanged();
            }

            // Nut AUTO SKILL cho nguoi choi luoi: tu dong tung chieu khi da mo khoa, day 100% va co muc tieu
            // (Quai thuong da duoc TickHeroAutoPilot lo: chay toi con gan nhat roi moi tung chieu.)
            if (Data.AutoSkillEnabled && !GuideSkillHold && HeroSkillReady && !_heroManualMove && _pendingSkillType == 0 && !_heroLeapActive)
            {
                bool hasTarget = (Mode == GameMode.Boss && BossHp.Sign > 0)
                    || (IsSiegeMode && Data.EnemyFortressHp.Sign > 0);
                if (hasTarget && HeroUnlocked) TryCastHeroSkill();
            }

            if (HeroUnlocked) TickHeroUnit(dt);   // Man 1: chua co Tuong tren ban do
            TickActiveSkillZones(dt);
            TickMapGems(dt);

            // Chuong 2: O nang luong x2 toc do ban doi vi tri dinh ky
            if (HasPowerTileMechanic)
            {
                if (_powerSlot < 0 || _powerSlot >= Data.UnlockedSlots)
                {
                    _powerSlot = _rng.Next(Math.Max(1, Data.UnlockedSlots));
                    Publish(new PowerTileChangedMessage(_powerSlot));
                    RaiseChanged();
                }
                _powerTileTimer -= dt;
                if (_powerTileTimer <= 0f)
                {
                    _powerTileTimer = GameBalance.PowerTileDuration(Data.Chapter, ChapterSpecialLevel);
                    int next = _powerSlot;
                    if (Data.UnlockedSlots > 1)
                    {
                        for (int attempt = 0; attempt < 5 && next == _powerSlot; attempt++)
                            next = _rng.Next(Data.UnlockedSlots);
                    }
                    _powerSlot = next;
                    Publish(new PowerTileChangedMessage(_powerSlot));
                    RaiseChanged();
                }
            }
            else if (_powerSlot >= 0)
            {
                _powerSlot = -1;
            }

            // Giam timer buff nong may sau khi pha bang bang tay
            for (int i = 0; i < GameBalance.TotalSlots; i++)
            {
                if (_thawBoostTimer[i] > 0f)
                {
                    _thawBoostTimer[i] = Math.Max(0f, _thawBoostTimer[i] - dt);
                    if (_thawBoostTimer[i] <= 0f) RaiseChanged();
                }
            }

            // Chuong 3: Dong bang ngau nhien 1 o -> tu tan sau 1 luc (treo Idle khong ket), cham tay tan ngay + buff toc!
            if (HasIceFreezeMechanic && Mode == GameMode.Idle)
            {
                bool thawed = false;
                for (int i = 0; i < Data.UnlockedSlots; i++)
                {
                    if (_freezeHits[i] <= 0) continue;
                    _freezeAutoTimer[i] -= dt;
                    if (_freezeAutoTimer[i] <= 0f)
                    {
                        _freezeHits[i] = 0;
                        _freezeAutoTimer[i] = 0f;
                        Publish(new SlotIceHitMessage(i, 0));
                        thawed = true;
                    }
                }
                if (thawed) RaiseChanged();

                _freezeTimer -= dt;
                if (_freezeTimer <= 0f)
                {
                    _freezeTimer = GameBalance.FreezeInterval(Data.Chapter, ChapterSpecialLevel);
                    int count = 0;
                    for (int i = 0; i < Data.UnlockedSlots; i++)
                    {
                        if (Data.SlotTiers[i] > 0 && _freezeHits[i] <= 0 && i != DraggingSlot)
                            _slotBuffer[count++] = i;
                    }
                    if (count > 0)
                    {
                        int pick = _slotBuffer[_rng.Next(count)];
                        _freezeHits[pick] = CurrentFreezeHitsRequired;
                        _freezeAutoTimer[pick] = GameBalance.IceAutoMeltTime(Data.Chapter, ChapterSpecialLevel);
                        Publish(new SlotIceHitMessage(pick, _freezeHits[pick]));
                        RaiseChanged();
                    }
                }
            }

            // Chuong 4: Tu nguoi cham neu nguoi choi khong cham tuoi nuoc
            if (HasOverheatMechanic)
            {
                float baseCool = GameBalance.PassiveCoolRate(Data.Chapter, ChapterSpecialLevel);
                bool changed = false;
                for (int i = 0; i < Data.UnlockedSlots; i++)
                {
                    if (_slotHeat[i] <= 0f) continue;
                    float coolRate = _slotOverheated[i] ? baseCool * 1.15f : baseCool * 0.45f;
                    _slotHeat[i] = Math.Max(0f, _slotHeat[i] - coolRate * dt);
                    if (_slotOverheated[i] && _slotHeat[i] <= 0.25f)
                    {
                        _slotOverheated[i] = false;
                        changed = true;
                    }
                }
                if (changed) RaiseChanged();
            }
        }

        // ---------------- Tick ----------------
        /// <summary>Buoc 1 cua huong dan: dat san 2 thap cap thap nhat vao 2 o dau tien de nguoi choi ghep lien (PlaceTower tu chuyen sang buoc 2).</summary>
        void EnsureTutorialTowers()
        {
            for (int i = 0; i < Data.UnlockedSlots && CountTowers() < 2; i++)
                if (Data.SlotTiers[i] == 0) PlaceTower(i, StartSpawnTier);
            if (Data.TutorialStep == 1 && CountTowers() >= 2) Data.TutorialStep = 2;
            RaiseChanged();
        }

        /// <summary>Buoc 3 cua huong dan (mua nang cap): luon dam bao du vang mua mon re nhat, khong de nguoi choi ket.</summary>
        void EnsureTutorialGold()
        {
            // Buoc 3 ep nguoi choi nang cap TU DONG GHEP truoc: luon du vang cho no
            if (GetLevel(UpgradeId.AutoMerge) < GameBalance.UpgradeMaxLevel(UpgradeId.AutoMerge))
            {
                int pc; BigInteger pcost;
                GetUpgradeBuyPlan(UpgradeId.AutoMerge, out pc, out pcost);
                BigInteger need = pc > 0 ? pcost : GameBalance.UpgradeCost(UpgradeId.AutoMerge, GetLevel(UpgradeId.AutoMerge));
                if (Data.Gold < need) { Data.Gold = need; RaiseChanged(); }   // phai bao HUD ve lai: dang dong hinh nen khong co thay doi nao khac lam nut MUA sang len
                return;
            }
            BigInteger cheapest = BigInteger.Zero;
            bool first = true;
            for (int i = 0; i < GameBalance.UpgradeCount; i++)
            {
                if (i == (int)UpgradeId.ChapterSpecial) continue;   // hang nay khong con tren giao dien
                var id = (UpgradeId)i;
                if (GetLevel(id) >= GameBalance.UpgradeMaxLevel(id)) continue;
                BigInteger c = GameBalance.UpgradeCost(id, GetLevel(id));
                if (first || c < cheapest) { cheapest = c; first = false; }
            }
            if (!first && Data.Gold < cheapest) { Data.Gold = cheapest; RaiseChanged(); }
        }

        public void Tick(float dt)
        {
            if (Data.TutorialStep == 3 && UpgradeUnlocked) EnsureTutorialGold();
            if (Data.TutorialStep == 1 && !IsPausedForStart)
            {
                // Buoc 1: thap TU SINH o o trong ngau nhien (khong dat san). Sinh nhanh hon de khong cho lau.
                // Phai DUNG IT NHAT 5 giay o buoc nay de nguoi choi kip nhin thanh dem nguoc (thanh sinh thap) roi moi sang buoc ghep.
                _tutStep1Time += dt;
                if (CountTowers() >= 2 && _tutStep1Ack) { Data.TutorialStep = 2; _tutStep1Ack = false; RaiseChanged(); }
                else if (CountTowers() < 2) Data.SpawnTimer += dt * 1.5f;
            }
            else if (Data.TutorialStep != 1) { _tutStep1Time = 0f; _tutStep1Ack = false; }
            if (Data.TutorialStep == 2)
            {
                int ta, tb;
                if (FindMergeablePair(out ta, out tb)) { MergeHintA = ta; MergeHintB = tb; }   // nhap nhay ngay, khong doi 2 giay
            }
            if (IsPausedForStart) return;
            if ((TutorialFreeze && IsTutorialActive) || GuideFreeze) return;   // huong dan dang cho nguoi choi bam: dung hinh quai / thap / Tuong
            TickChapterMechanics(dt);

            if (Mode == GameMode.Boss)
            {
                // Danh Boss: tat hoan toan auto-spawn va auto-merge (chi keo doi vi tri ne chieu)
                TickBoss(dt);
            }
            else
            {
                TickTowerSpawn(dt);
                TickIdle(dt);
                TickAutoMerge(dt);
                TickMergeHint(dt);
            }
            TickCombat(dt);
            if (_allies.Count > 0) TickAllies(dt);

            _saveTimer += dt;
            if (_saveTimer >= AutoSaveInterval)
            {
                _saveTimer = 0f;
                Save();
            }
        }

        // ---------------- Sinh thap thong minh + goi y o se sinh ----------------
        int _nextSpawnSlot = -1;
        float _spawnClock;
        readonly float[] _slotSpawnBlock = new float[GameBalance.TotalSlots];   // o vua ghep xong: tranh sinh de len hieu ung

        /// <summary>O trong se nhan thap moi (de ArenaView bao truoc ~1 giay); -1 neu chua chon / ban day.</summary>
        public int NextSpawnSlot { get { return Mode == GameMode.Idle && _nextSpawnSlot >= 0 && Data.SlotTiers[_nextSpawnSlot] == 0 ? _nextSpawnSlot : -1; } }

        /// <summary>Chon o trong ngau nhien CO TRONG SO: o gan thap cung cap thap nhat (de ghep) duoc uu tien, o vua ghep xong bi han che.</summary>
        int PickSpawnSlot()
        {
            int n = CollectEmptySlots();
            if (n == 0) return -1;
            float[][] anchors = GameBalance.GetMapDef(Data.CurrentMap).SlotAnchors;
            float total = 0f;
            float[] w = new float[n];
            for (int k = 0; k < n; k++)
            {
                int s = _slotBuffer[k];
                float nearest = 99f;
                if (anchors != null && s < anchors.Length)
                {
                    for (int j = 0; j < Data.UnlockedSlots && j < anchors.Length; j++)
                    {
                        if (Data.SlotTiers[j] != StartSpawnTier) continue;
                        float dx = anchors[s][0] - anchors[j][0], dy = anchors[s][1] - anchors[j][1];
                        float d = (float)Math.Sqrt(dx * dx + dy * dy);
                        if (d < nearest) nearest = d;
                    }
                }
                float wt = 1f + (nearest < 90f ? 4f / (1f + nearest * 8f) : 0f);
                if (_spawnClock < _slotSpawnBlock[s]) wt *= 0.05f;
                w[k] = wt;
                total += wt;
            }
            float r = (float)_rng.NextDouble() * total;
            for (int k = 0; k < n; k++)
            {
                r -= w[k];
                if (r <= 0f) return _slotBuffer[k];
            }
            return _slotBuffer[n - 1];
        }

        void TickTowerSpawn(float dt)
        {
            float interval = SpawnInterval;
            _spawnClock += dt;
            Data.SpawnTimer += dt;

            // bao truoc o se sinh khi thanh dat ~70%
            if (Data.SpawnTimer >= interval * 0.7f && (_nextSpawnSlot < 0 || Data.SlotTiers[_nextSpawnSlot] != 0))
                _nextSpawnSlot = PickSpawnSlot();

            if (Data.SpawnTimer < interval) return;

            int slot = (_nextSpawnSlot >= 0 && Data.SlotTiers[_nextSpawnSlot] == 0) ? _nextSpawnSlot : PickSpawnSlot();
            _nextSpawnSlot = -1;
            if (slot < 0)
            {
                Data.SpawnTimer = interval; // ban day: giu thanh o 100%, cho nguoi choi merge
                return;
            }

            Data.SpawnTimer = 0f;
            PlaceTower(slot, StartSpawnTier);
            RaiseChanged();
        }

        void PlaceTower(int slot, int tier)
        {
            Data.SlotTiers[slot] = tier;
            NoteTier(tier);
            _cooldown[slot] = 0.3f;
            Publish(new TowerSpawnedMessage(slot, tier));
        }

        // ---------------- 10 Wave co dinh moi Map + 10 Mau Thanh + Tu dong lap Wave 1 cay tien ----------------
        void TickIdle(float dt)
        {
            int towers = CountTowers();
            if (towers > 0)
            {
                if (_waveIntermission > 0f)
                {
                    _waveIntermission -= dt;
                }
                else
                {
                    WaveDef wdef = GameBalance.GetWaveDef(Data.CurrentMap, Data.CurrentWave);
                    bool hasBoss = wdef.HasMiniBoss || wdef.HasFinalBoss;
                    int totalInWave = wdef.Count + (hasBoss ? 1 : 0);
                    // Wave 10 Boss (va Mini-Boss Wave 5) ra giua dot (o vi tri thu 3) de tien cong CUNG DAN QUAI di truoc va sau!
                    int bossIndex = hasBoss ? Math.Min(3, totalInWave - 1) : -1;
                    if (_waveSpawned < totalInWave)
                    {
                        _monsterTimer -= dt;
                        if (_monsterTimer <= 0f)
                        {
                            bool spawnBoss = hasBoss && (_waveSpawned == bossIndex);
                            SpawnFixedWaveMonster(wdef, _waveSpawned, spawnBoss);
                            _waveSpawned++;
                            _monsterTimer = wdef.SpawnGap;
                        }
                    }
                    else if (_monsters.Count == 0)
                    {
                        OnCurrentWaveCleared();
                    }
                }
            }
            for (int i = _monsters.Count - 1; i >= 0; i--)
            {
                if (i >= _monsters.Count) continue;   // danh sach quai co the bi xoa/ngan di giua vong lap (vd het mang -> ClearMonsters)
                Monster m = _monsters[i];
                if (m.BurnTimer > 0f)
                {
                    m.BurnTimer = Math.Max(0f, m.BurnTimer - dt);
                    m.BurnTickTimer -= dt;
                    if (m.BurnTickTimer <= 0f)
                    {
                        m.BurnTickTimer = 0.5f;
                        BigInteger tickDmg = m.BurnDps / 2;
                        if (tickDmg < 1) tickDmg = BigInteger.One;
                        m.Hp -= tickDmg;
                        Publish(new MonsterDamagedMessage(m, tickDmg));
                        if (!m.Alive)
                        {
                            KillMonster(m);
                            RaiseChanged();
                            continue;
                        }
                    }
                }

                if (m.StunTimer > 0f)
                {
                    m.StunTimer = Math.Max(0f, m.StunTimer - dt);
                    if (m.StunTimer <= 0f) m.IsFrozen = false;
                    continue; // Dang bi CHOANG hoac DONG BANG -> dung im tai cho!
                }

                float slowTarget = 1f;
                if (m.SlowTimer > 0f)
                {
                    m.SlowTimer = Math.Max(0f, m.SlowTimer - dt);
                    slowTarget = 0.45f;
                }
                // chuyen muot: cham lai nhanh (~0.25s), het cham tang toc dan (~0.8s) thay vi nhay vot x2.2 toc do
                float rate = slowTarget < m.SpeedFactor ? 2.2f : 0.7f;
                m.SpeedFactor = m.SpeedFactor < slowTarget ? Math.Min(slowTarget, m.SpeedFactor + rate * dt) : Math.Max(slowTarget, m.SpeedFactor - rate * dt);
                float slowMul = m.SpeedFactor;
                if (!m.EngagingHero)
                {
                    // Toc do tren man hinh deu o ca 3 lan: lan ngoai o khuc cua di xa hon nen chia cho ty so quang duong cua lan
                    float laneK = 1f;
                    MapDef curMap = CurrentMapDef;
                    if (m.Lane != 0f && curMap.Paths != null && curMap.Paths.Length > 0)
                        laneK = GameBalance.LaneSpeedRatio(curMap.Paths[m.PathIndex % curMap.Paths.Length], m.Progress, m.Lane, ArenaAspect);
                    float prevProgress = m.Progress;
                    m.Progress += dt * m.Speed * slowMul / GameBalance.TravelSeconds(curMap.MapId) / laneK * GameBalance.PathSpeedScale(curMap, m.PathIndex % Math.Max(1, curMap.Paths.Length));

                    // CONG DICH CHUYEN: quai vua di qua diem nhay -> hieu ung o cong vao + cong ra
                    if (curMap.Paths != null && curMap.Paths.Length > 0)
                    {
                        float[][] mp = curMap.Paths[m.PathIndex % curMap.Paths.Length];
                        float[] jts = GameBalance.PathJumpTs(mp);
                        for (int j = 0; j < jts.Length; j++)
                        {
                            if (prevProgress < jts[j] && m.Progress >= jts[j])
                            {
                                float ax, ay, bx, by;
                                GameBalance.EvaluateMapPath(mp, Math.Max(0f, jts[j] - 0.0005f), out ax, out ay);
                                GameBalance.EvaluateMapPath(mp, Math.Min(1f, jts[j] + 0.0005f), out bx, out by);
                                Publish(new MonsterTeleportedMessage(ax, ay, bx, by));
                            }
                        }
                    }
                }

                if (m.Progress >= 1f) LeakMonster(m);
            }
        }

        void SpawnFixedWaveMonster(WaveDef wdef, int indexInWave, bool isBossUnit)
        {
            MapDef map = CurrentMapDef;
            int pathIdx = map.Paths.Length > 0 ? (indexInWave % map.Paths.Length) : 0;

            bool isMini = isBossUnit && wdef.HasMiniBoss;
            bool isFinal = isBossUnit && wdef.HasFinalBoss;
            int variant = isFinal ? 4 : (isMini ? 3 : ((indexInWave % 3 == 0) ? wdef.SecondaryVariant : wdef.PrimaryVariant));
            MonsterType t = GameBalance.MonsterTypes[Math.Max(0, Math.Min(GameBalance.MonsterTypes.Length - 1, variant))];

            BigInteger hp = GameBalance.FixedMonsterHp(Data.CurrentMap, Data.CurrentWave, Data.Chapter, t.HpMul, isMini, isFinal);
            BigInteger gold = GameBalance.FixedMonsterGold(Data.CurrentMap, Data.CurrentWave, Data.Chapter, isMini, isFinal, TotalGoldMult * AdGoldMult * ChapterGoldMult);
            float spd = isFinal ? 0.58f : (isMini ? 0.72f : t.SpeedMul * (0.92f + 0.16f * (float)_rng.NextDouble()));

            int species = PickMonsterSpecies(Data.CurrentMap, Data.CurrentWave, variant, isMini, isFinal, indexInWave);

            // Chia duong thanh 3 lan tu nhien: random -1 (trai), 0 (giua), +1 (phai). Final Boss di giua (0)!
            int laneSlot = isFinal ? 0 : _rng.Next(-1, 2);

            var m = new Monster
            {
                Id = ++_nextMonsterId,
                Species = species,
                Type = t,
                Level = Math.Min(GameBalance.MaxTier, (Data.CurrentMap - 1) * 2 + (Data.CurrentWave + 1) / 2),
                Speed = spd,
                Gold = gold,
                MaxHp = hp,
                Hp = hp,
                Incoming = BigInteger.Zero,
                Progress = 0f,
                Lane = laneSlot,
                TargetLane = laneSlot,
                PathIndex = pathIdx,
                IsMiniBoss = isMini,
                IsFinalBoss = isFinal,
                LifeDamage = isFinal ? 3 : (isMini ? 2 : 1),
            };
            _monsters.Add(m);
            Publish(new MonsterSpawnedMessage(m));
        }

        void OnCurrentWaveCleared()
        {
            if (Data.CurrentWave < GameBalance.WavesPerMap)
            {
                if (Data.CurrentWave == 2)
                {
                    Data.Gems += 10; // qua Mini-Boss (Wave 2) thuong 10 Kim cuong xanh!
                }
                Data.CurrentWave++;
                _waveSpawned = 0;
                _waveIntermission = 1.8f;
                _monsterTimer = 0.4f;
                Save();
                RaiseChanged();
                return;
            }

            // Thang tron Wave 10/10 cua Map -> Thuong Kim cuong + Gem tim & mo khoa Map tiep theo!
            int diamonds = GameBalance.MapClearDiamonds(Data.CurrentMap);
            int purple = GameBalance.MapClearPurpleGems(Data.CurrentMap);
            Data.Gems += diamonds;
            Data.Shards += purple;
            Data.MapCleared = true;
            Data.HighestMapUnlocked = Math.Min(GameBalance.TotalMaps, Math.Max(Data.HighestMapUnlocked, Data.CurrentMap + 1));

            // Tu dong lap lai Wave 1/10 de nguoi choi co the farm them hoac bam NEXT MAP bat cu luc nao!
            Data.CurrentWave = 1;
            Data.Lives = GameBalance.MaxLives;
            _waveSpawned = 0;
            _waveIntermission = 2.4f;
            _monsterTimer = 0.6f;

            Save();
            Publish(new MapWavesClearedMessage(Data.CurrentMap, diamonds, purple));
            RaiseChanged();
        }

        /// <summary>
        /// Sinh dot quai pha tron ngau nhien nhieu loai/cap/vi tri de doi hinh quai sinh dong, khong bi lap 1 hang 1 loai.
        /// Tra ve thoi gian cho toi dot sinh ke tiep: dot nao tong mau lon thi cho lau hon.
        /// </summary>
        float SpawnWave(int towers)
        {
            float interval = GameBalance.MonsterSpawnInterval(towers, IsSiegeMode);
            if (_monsters.Count >= GameBalance.MaxMonsters) return interval;

            int era = Era;
            MonsterType leadType = PickType(era);
            // Map 1: giu so luong vua phai (1-2 con, Swarm 2-3 con) de khong dong nghet ve sau.
            // Map 2: quan dich dong ngang ngua quan ta (1-2 con moi nhip nhanh hon).
            int count;
            if (leadType.GroupMax > 1)
            {
                count = leadType.GroupMin + _rng.Next(leadType.GroupMax - leadType.GroupMin + 1);
            }
            else if (IsSiegeMode)
            {
                count = towers >= 3 && _rng.NextDouble() < 0.55 ? 2 : 1;
            }
            else
            {
                count = towers >= 4 && _rng.NextDouble() < 0.35 ? 2 : 1;
            }

            float load = GameBalance.MonsterLoadMin
                + (float)_rng.NextDouble() * (GameBalance.MonsterLoadMax - GameBalance.MonsterLoadMin);

            // Chuan bi tung con trong dot: pha tron loai + cap ngau nhien
            var waveTypes = new MonsterType[count];
            var waveLevels = new int[count];
            var waveWeights = new float[count];
            float totalWeight = 0f;
            float avgMul = 0f;

            for (int i = 0; i < count; i++)
            {
                // Con dau tien theo leadType, cac con sau 65% co hoi doi sang the loai khac de tao dot quai da dang
                MonsterType t = (i == 0 || leadType.GroupMax > 1 && _rng.NextDouble() < 0.65)
                    ? leadType
                    : PickType(era);
                int lv = Math.Max(1, era - PickLevelOffset());
                int off = era - lv;
                float mul = t.HpMul * GameBalance.LevelHpFactor(off);

                waveTypes[i] = t;
                waveLevels[i] = lv;
                waveWeights[i] = Math.Max(0.25f, mul);
                totalWeight += waveWeights[i];
                avgMul += mul;
            }
            avgMul /= count;

            BigInteger totalHp = GameBalance.MonsterHp(TotalDps(), interval, load * avgMul);
            float waveWait = interval * Math.Min(3.6f, Math.Max(0.4f, avgMul)) * (0.82f + 0.36f * (float)_rng.NextDouble());
            BigInteger totalGold = GameBalance.WaveGold(TotalDps(), waveWait, Data.HighestBossCleared, TotalGoldMult * AdGoldMult * ChapterGoldMult);

            for (int i = 0; i < count; i++)
            {
                if (_monsters.Count >= GameBalance.MaxMonsters) break;
                double share = waveWeights[i] / Math.Max(0.01f, totalWeight);
                BigInteger eachHp = NumberFormat.Mul(totalHp, share);
                if (eachHp < 20) eachHp = 20;
                BigInteger eachGold = NumberFormat.Mul(totalGold, share);
                if (eachGold < 1) eachGold = BigInteger.One;

                float lane = PickLane();
                float targetLane = (float)(_rng.NextDouble() * 1.6 - 0.8);
                MonsterType t = waveTypes[i];
                var m = new Monster
                {
                    Id = ++_nextMonsterId,
                    Type = t,
                    Level = waveLevels[i],
                    Speed = t.SpeedMul * (0.85f + 0.3f * (float)_rng.NextDouble()),
                    Gold = eachGold,
                    MaxHp = eachHp,
                    Hp = eachHp,
                    Incoming = BigInteger.Zero,
                    Progress = -0.02f - (float)_rng.NextDouble() * 0.16f, // lech thoi diem xuat hien ngau nhien
                    Lane = lane,
                    TargetLane = targetLane,
                    WanderTimer = 0.6f + (float)_rng.NextDouble() * 1.4f,
                };
                _monsters.Add(m);
                Publish(new MonsterSpawnedMessage(m));
            }

            return waveWait;
        }

        /// <summary>Vi tri ngang ngau nhien tren ca duong, tranh sat dot truoc de quai khong thanh cum.</summary>
        float PickLane()
        {
            float lane = 0f;
            for (int attempt = 0; attempt < 6; attempt++)
            {
                lane = (float)(_rng.NextDouble() * 2.0 - 1.0);
                if (Math.Abs(lane - _lastLane) > 0.45f) break;
            }
            _lastLane = lane;
            return lane;
        }

        MonsterType PickType(int era)
        {
            MonsterType[] types = GameBalance.MonsterTypes;
            int sum = 0;
            for (int i = 0; i < types.Length; i++)
            {
                if (types[i].UnlockTier <= era) sum += types[i].Weight;
            }

            int roll = _rng.Next(Math.Max(1, sum));
            for (int i = 0; i < types.Length; i++)
            {
                if (types[i].UnlockTier > era) continue;
                if (roll < types[i].Weight) return types[i];
                roll -= types[i].Weight;
            }
            return types[0];
        }

        int PickLevelOffset()
        {
            int[] w = GameBalance.LevelOffsetWeights;
            int sum = 0;
            for (int i = 0; i < w.Length; i++) sum += w[i];

            int roll = _rng.Next(sum);
            for (int i = 0; i < w.Length; i++)
            {
                if (roll < w[i]) return i;
                roll -= w[i];
            }
            return w.Length - 1;
        }

        void LeakMonster(Monster m)
        {
            _monsters.Remove(m);
            m.Hp = BigInteger.Zero;
            Data.Lives = Math.Max(0, Data.Lives - Math.Max(1, m.LifeDamage));
            Publish(new MonsterLeakedMessage(m, BigInteger.Zero));

            // Het 10 mau -> TU DONG nhay ve Wave 1/10 (giu nguyen Thap, Vang, Nang cap) de cay tien tiep, KHONG bat bam choi lai!
            if (Data.Lives <= 0)
            {
                int failedWave = Data.CurrentWave;
                RegisterDefeatUnlock();
                Data.Lives = GameBalance.MaxLives;
                Data.CurrentWave = 1;
                _waveSpawned = 0;
                _waveIntermission = 1.6f;
                _monsterTimer = 0.6f;
                ClearMonsters();
                Save();
                Publish(new WaveAutoRestartMessage(failedWave));
            }
            RaiseChanged();
        }

        void AddEarnedGold(BigInteger amount)
        {
            if (amount.Sign <= 0) return;
            Data.Gold += amount;
            Data.RunGoldEarned += amount;
        }

        void ApplyPhaseProgressDamage(BigInteger amount)
        {
            if (amount.Sign <= 0) return;
            int breakerLv = GetMetaLevel(MetaUpgradeId.SiegeBreaker);
            double phaseMul = (breakerLv > 0 ? GameBalance.SiegeBreakerMult(breakerLv) : 1.0) * HeroPhaseMult;
            if (phaseMul > 1.0) amount = NumberFormat.Mul(amount, phaseMul);
            BigInteger maxHp = PhaseMaxHp;
            BigInteger cur = IsSiegeMode ? Data.EnemyFortressHp : Data.DefenseRemainingHp;
            if (cur.Sign <= 0) return;

            cur -= amount;
            if (cur.Sign <= 0)
            {
                cur = BigInteger.Zero;
                if (IsSiegeMode) Data.EnemyFortressHp = cur;
                else
                {
                    Data.DefenseRemainingHp = cur;
                    Data.HighestMapUnlocked = Math.Max(Data.HighestMapUnlocked, 2);
                }

                int nextMap = IsSiegeMode ? 1 : 2;
                int nextCh = IsSiegeMode ? Data.Chapter + 1 : Data.Chapter;
                Save();
                Publish(new PhaseGoalCompletedMessage(Data.CurrentMap, Data.Chapter, nextMap, nextCh));
                return;
            }

            if (IsSiegeMode) Data.EnemyFortressHp = cur;
            else Data.DefenseRemainingHp = cur;

            // 3 moc thuong 25% doc duong (75%, 50%, 25% con lai)
            float pct = NumberFormat.Ratio(cur, maxHp);
            int reached = pct <= 0.25f ? 3 : (pct <= 0.50f ? 2 : (pct <= 0.75f ? 1 : 0));
            while (Data.PhaseMilestonesClaimed < reached)
            {
                Data.PhaseMilestonesClaimed++;
                int pctLeft = 100 - Data.PhaseMilestonesClaimed * 25;
                BigInteger bonus = GameBalance.FortressMilestoneGold(Data.Chapter, TotalDps());
                AddEarnedGold(bonus);
                Publish(new FortressMilestoneMessage(pctLeft, bonus));
            }
        }

        void KillMonster(Monster m)
        {
            _monsters.Remove(m);
            BigInteger gold = m.Gold;
            if (m.IsFinalBoss)
            {
                Data.HighestBossCleared = Math.Max(Data.HighestBossCleared, Data.CurrentMap);
            }
            AddEarnedGold(gold);
            Publish(new MonsterKilledMessage(m, gold));

            // (Da bo thanh DefenseRemainingHp / Launch Siege cu — tien do tinh tron theo 10 Wave moi Map!)

            // thuong them: doi khi roi 1 thap/doanh trai o cap khoi diem vao o trong
            if (_rng.NextDouble() < GameBalance.FreeTowerChance)
            {
                int count = CollectEmptySlots();
                if (count > 0) PlaceTower(_slotBuffer[_rng.Next(count)], StartSpawnTier);
            }
        }

        void ClearMonsters()
        {
            _monsters.Clear();
            Publish(new MonstersClearedMessage());
        }

        void ClearAllies()
        {
            _allies.Clear();
            Publish(new AlliesClearedMessage());
        }

        // ---------------- Auto-merge (nang cap) ----------------
        /// <summary>0..1 tien do toi lan auto-merge ke tiep; -1 neu chua mo (level 0) hoac dang danh Boss.</summary>
        public float AutoMergeProgress
        {
            get
            {
                int lv = GetLevel(UpgradeId.AutoMerge);
                if (lv <= 0 || Mode != GameMode.Idle) return -1f;
                return Math.Min(1f, _autoMergeTimer / GameBalance.AutoMergeInterval(lv));
            }
        }

        void TickAutoMerge(float dt)
        {
            int lv = GetLevel(UpgradeId.AutoMerge);
            if (lv <= 0) return;

            float interval = GameBalance.AutoMergeInterval(lv);
            _autoMergeTimer += dt;
            if (_autoMergeTimer < interval) return;

            // Con nhieu cho trong: ghep cap CAO NHAT (lam thap manh len). Gan day ban: ghep cap THAP NHAT de don cho (chong ket).
            bool preferHighest = CollectEmptySlots() > 1;
            int a = -1;
            int b = -1;
            for (int t = 1; t < GameBalance.MaxTier && a < 0; t++)
            {
                int tier = preferHighest ? GameBalance.MaxTier - t : t;
                int first = -1;
                for (int i = 0; i < Data.UnlockedSlots; i++)
                {
                    if (i == DraggingSlot) continue; // khong cuop o nguoi choi dang keo
                    if (Data.SlotTiers[i] != tier) continue;
                    if (first < 0)
                    {
                        first = i;
                    }
                    else
                    {
                        a = first;
                        b = i;
                        break;
                    }
                }
            }

            if (a < 0)
            {
                // Chuc nang an (chong ket): ban DAY ma khong con cap nao trung -> nang thap THAP NHAT len 1 bac
                if (CollectEmptySlots() == 0 && PromoteLowestTower()) _autoMergeTimer = 0f;
                else _autoMergeTimer = interval; // chua co gi de lam: giu o 100%
                return;
            }

            _autoMergeTimer = 0f;
            TryMove(a, b);
        }

        // ---------------- Goi y ghep: 2 thap cung cap THAP NHAT co the ghep ma nguoi choi quen -> nhap nhay sau 2 giay ----------------
        public int MergeHintA { get; private set; } = -1;
        public int MergeHintB { get; private set; } = -1;
        float _mergeHintTimer;
        const float MergeHintDelay = 2f;

        void ResetMergeHint()
        {
            _mergeHintTimer = 0f;
            MergeHintA = -1;
            MergeHintB = -1;
        }

        void TickMergeHint(float dt)
        {
            if (Mode != GameMode.Idle || DraggingSlot >= 0) { ResetMergeHint(); return; }
            int a = -1, b = -1;
            for (int tier = 1; tier < GameBalance.MaxTier && a < 0; tier++)
            {
                int first = -1;
                for (int i = 0; i < EffectiveUnlockedSlots; i++)
                {
                    if (Data.SlotTiers[i] != tier) continue;
                    if (first < 0) first = i;
                    else { a = first; b = i; break; }
                }
            }
            if (a < 0) { ResetMergeHint(); return; }
            _mergeHintTimer += dt;
            if (_mergeHintTimer >= (Data.CurrentMap == 1 ? 0.8f : MergeHintDelay)) {   // Man 1: goi ghep som hon de nguoi choi nho "ghep thap de manh len"
                MergeHintA = a; MergeHintB = b; }
            else { MergeHintA = -1; MergeHintB = -1; }
        }

        bool PromoteLowestTower()
        {
            int slot = -1;
            int lowest = GameBalance.MaxTier;
            for (int i = 0; i < Data.UnlockedSlots; i++)
            {
                if (i == DraggingSlot) continue;
                int tier = Data.SlotTiers[i];
                if (tier > 0 && tier < lowest)
                {
                    lowest = tier;
                    slot = i;
                }
            }
            if (slot < 0) return false; // toan thap max cap

            Data.SlotTiers[slot] = lowest + 1;
            NoteTier(lowest + 1);
            Publish(new TowerMergedMessage(slot, lowest + 1));
            RaiseChanged();
            return true;
        }

        // ---------------- Boss ----------------
        public bool StartBoss(int stage)
        {
            if (Mode == GameMode.Boss) return false;
            if (stage < 1 || stage > NextBossStage) return false;

            // Luu trang thai ban co truoc tran Boss phu: thap bi dap chi mat trong 40s tran Boss, het tran tra lai nguyen ven!
            _bossBoardBackup = new int[GameBalance.TotalSlots];
            Array.Copy(Data.SlotTiers, _bossBoardBackup, GameBalance.TotalSlots);

            ClearMonsters();
            ClearAllies();
            Mode = GameMode.Boss;
            BossStage = stage;
            BossMaxHp = GameBalance.BossHp(stage, Data.CurrentMap, Data.Chapter);
            BossHp = BossMaxHp;
            BossTimeLeft = GameBalance.BossTimeLimit;
            _warnSlots.Clear();
            _bossAttackTimer = GameBalance.BossFirstAttackDelay;
            _bossAttackIndex = 0;
            Publish(new BossStartedMessage(stage));
            RaiseChanged();
            return true;
        }

        /// <summary>Nguoi choi bam FLEE.</summary>
        public void AbortBoss()
        {
            if (Mode == GameMode.Boss) FinishBoss(false, true);
        }

        void TickBoss(float dt)
        {
            BossTimeLeft -= dt;
            if (BossTimeLeft <= 0f)
            {
                BossTimeLeft = 0f;
                FinishBoss(false, false);
                return;
            }

            if (_warnSlots.Count > 0)
            {
                _bossWarnLeft -= dt;
                if (_bossWarnLeft <= 0f) BossStrike();
            }
            else
            {
                _bossAttackTimer -= dt;
                if (_bossAttackTimer <= 0f) BossBeginWarning();
            }
        }

        void BossBeginWarning()
        {
            int want = GameBalance.BossStrikeCount(BossStage, _bossAttackIndex++);
            var occupied = new List<int>();
            var empty = new List<int>();
            for (int i = 0; i < Data.UnlockedSlots; i++)
            {
                if (Data.SlotTiers[i] > 0) occupied.Add(i);
                else empty.Add(i);
            }
            Shuffle(occupied);
            Shuffle(empty);

            _warnSlots.Clear();
            // uu tien o co thap de Boss that su nguy hiem
            for (int i = 0; i < occupied.Count && _warnSlots.Count < want; i++) _warnSlots.Add(occupied[i]);
            for (int i = 0; i < empty.Count && _warnSlots.Count < want; i++) _warnSlots.Add(empty[i]);

            _bossWarnLeft = GameBalance.BossTelegraphSeconds;
            Publish(new BossWarningMessage(_warnSlots.ToArray()));
            RaiseChanged();
        }

        void BossStrike()
        {
            int[] slots = _warnSlots.ToArray();
            _warnSlots.Clear();
            _bossAttackTimer = GameBalance.BossAttackInterval(BossStage);

            for (int i = 0; i < slots.Length; i++)
            {
                int slot = slots[i];
                if (Data.SlotTiers[slot] <= 0) continue;
                Data.SlotTiers[slot] = 0;
                _cooldown[slot] = 0f;
                Publish(new TowerDestroyedMessage(slot));
            }
            Publish(new BossStruckMessage(slots));
            RaiseChanged();
        }

        void FinishBoss(bool win, bool fled)
        {
            int stage = BossStage;
            BigInteger reward = BigInteger.Zero;
            if (win)
            {
                bool firstClear = stage > Data.HighestBossCleared;
                double bossLoot = GameBalance.BossSlayerLootMult(GetMetaLevel(MetaUpgradeId.BossSlayer));
                reward = NumberFormat.Mul(GameBalance.BossReward(stage, firstClear, Data.CurrentMap, Data.Chapter), bossLoot * TotalGoldMult);
                AddEarnedGold(reward);
                if (firstClear)
                {
                    double medalMul = bossLoot * GameBalance.MedalMagnetMult(GetMetaLevel(MetaUpgradeId.MedalMagnet));
                    BigInteger medals = NumberFormat.Mul(new BigInteger(GameBalance.BossMedalReward(stage, Data.Chapter)), medalMul);
                    if (medals < 1) medals = BigInteger.One;
                    Data.Medals += medals;
                    Data.Gems += GameBalance.BossFirstClearGems(stage, Data.Chapter);
                    Data.Shards += GameBalance.BossFirstClearShards(stage, Data.Chapter);
                }
                Data.HighestBossCleared = Math.Min(MaxBossStage, Math.Max(Data.HighestBossCleared, stage));
            }

            Mode = GameMode.Idle;
            _warnSlots.Clear();
            ClearAllies();
            if (_bossBoardBackup != null)
            {
                Array.Copy(_bossBoardBackup, Data.SlotTiers, GameBalance.TotalSlots);
                _bossBoardBackup = null;
            }
            _monsterTimer = 1.5f;
            // Boss gio la nhiem vu phu san vang + Huan Chuong, khong khoa/ep chuyen Map
            Publish(new BossFinishedMessage(win, fled, stage, reward, false, Data.CurrentMap, Data.Chapter));
            Save();
            RaiseChanged();
        }

        /// <summary>Chuyen sang Ban Do ke tiep (Map 1 -> 2 -> 3 -> 4 -> 5 -> Endless Loop).</summary>
        public bool AdvanceToNextPhase()
        {
            if (!CanAdvancePhase) return false;
            int nextMap = Data.CurrentMap < GameBalance.TotalMaps ? Data.CurrentMap + 1 : 1;
            int nextChapter = Data.CurrentMap < GameBalance.TotalMaps ? Data.Chapter : Data.Chapter + 1;
            return SwitchMap(nextMap, nextChapter, true);
        }

        /// <summary>Nut test nhanh trong Settings: chuyen tuan tu qua du 5 Ban Do (Co Xanh -> Co Vang -> Tuyet -> Rung Dem -> Lava).</summary>
        public void DebugToggleMap()
        {
            DebugNextStage();
        }

        /// <summary>Nut test trong Settings: tang ngay +999 Diamonds, +999 Purple Gems & +999K Gold de test!</summary>
        public void DebugGrantTestResources()
        {
            Data.Gems += 999;
            Data.Shards += 999;
            AddEarnedGold(new BigInteger(999999));
            Save();
            RaiseChanged();
        }

        /// <summary>TEST: mo het tinh nang + bo qua huong dan.</summary>
        public void DebugUnlockAll()
        {
            Data.AllUnlocked = true;
            Data.UnlockStage = 3;
            Data.TutorialStep = TutorialDone;
            Data.GuideStep = 100;   // GuideDirector.DoneStep
            Save();
            RaiseChanged();
        }

        /// <summary>TEST: lam lai tu dau luong MO KHOA DAN (khoa het, huong dan buoc 1, xoa thap, ve Dot 1). Nen dung o Man 1.</summary>
        public void DebugRelockAll()
        {
            if (Mode == GameMode.Boss) AbortBoss();
            Data.AllUnlocked = false;
            GuideMemory.Unmark("relic_tab"); GuideMemory.Unmark("relic_done"); GuideMemory.Unmark("relic_seen");
            Data.UnlockStage = 0;
            Data.TutorialStep = 1;
            Data.GuideStep = 0;
            for (int i = 0; i < Data.SlotTiers.Length; i++) Data.SlotTiers[i] = 0;
            Data.Lives = GameBalance.MaxLives;
            Data.CurrentWave = 1;
            _waveSpawned = 0;
            ClearMonsters();
            Save();
            RaiseChanged();
        }

        /// <summary>TEST: nhay toi buoc huong dan ke tiep (tu mo khoa tinh nang can cho buoc do). Buoc cuoi -> nhan qua, xong.</summary>
        public void DebugNextTutorialStep()
        {
            int s = Data.TutorialStep;
            if (s >= TutorialDone) return;
            int next = s + 1;
            if (next >= TutorialDone) { ClaimTutorialGift(); Data.TutorialStep = TutorialDone; Data.AllUnlocked = true; }
            else
            {
                Data.TutorialStep = Math.Max(1, next);
                if (Data.TutorialStep >= 3 && Data.UnlockStage < 1) Data.UnlockStage = 1;
                if (Data.TutorialStep >= 4 && Data.UnlockStage < 3) Data.UnlockStage = 3;
            }
            Save();
            RaiseChanged();
        }

        public void DebugNextStage()
        {
            if (Mode == GameMode.Boss) AbortBoss();
            int nextMap = (Data.CurrentMap % GameBalance.TotalMaps) + 1;

            ClearMonsters();
            ClearAllies();
            _warnSlots.Clear();
            Data.CurrentMap = nextMap;
            Data.UnlockStage = 3;   // TEST: sang man la mo luon nhom tinh nang sau Man 1
            ResetMergeHint(); _mergeHintTimer = -3f;
            Data.HighestMapUnlocked = Math.Max(Data.HighestMapUnlocked, nextMap);
            Data.UnlockedSlots = Math.Max(GameBalance.InitialUnlockedSlots, Math.Min(Data.UnlockedSlots, GameBalance.MapSlotCount(nextMap)));
            Data.UnlockedSlots = Math.Min(GameBalance.InitialUnlockedSlots, Math.Max(1, GameBalance.MapSlotCount(nextMap) - 2));   // map moi: luon con o KHOA (mo dan bang vang)
            // Xoa het thap khi sang Map moi (giu nguyen toan bo nang cap, vang, Hero, Rune, Co Vat!)
            for (int i = 0; i < Data.SlotTiers.Length; i++) Data.SlotTiers[i] = 0;
            Data.SpawnTimer = SpawnInterval * 0.85f;
            Data.CurrentWave = 1;
            Data.Lives = GameBalance.MaxLives;
            Data.MapCleared = false;
            _waveSpawned = 0;
            _waveIntermission = 0.6f;
            _monsterTimer = 0.5f;
            ResetCooldowns();
            ResetChapterMechanics();
            if (nextMap > 1 && Data.TutorialStep >= 1 && Data.TutorialStep <= 3) Data.TutorialStep = 4;   // qua Man 1 ma chua thua: bo qua buoc Nang cap, sang Tuong
            if (nextMap > 1) Data.UnlockStage = 3;
            ResetMergeHint(); _mergeHintTimer = -3f;   // vua sang man: dung nhap nhay goi y ngay (cho 3 giay + 2 giay)
            Save();
            Publish(new MapChangedMessage(nextMap, Data.Chapter));
            RaiseChanged();
        }

        /// <summary>Giu tuong thich neu noi khac goi DebugNextChapter.</summary>
        public void DebugNextChapter()
        {
            DebugNextStage();
        }

        /// <summary>Prestige Reset chu dong: doi thanh tich vong hien tai lay Huan Chuong vinh vien roi lam lai manh hon.</summary>
        public BigInteger TryPrestigeReset()
        {
            BigInteger gained = PendingMedals;
            if (gained.Sign <= 0) return BigInteger.Zero;

            if (Mode == GameMode.Boss) AbortBoss();
            Data.Medals += gained;
            ResetCurrentPhaseRun(Data.CurrentMap, Data.Chapter);
            Save();
            Publish(new MapChangedMessage(Data.CurrentMap, Data.Chapter));
            RaiseChanged();
            return gained;
        }

        /// <summary>Mua nang cap vinh vien bang Huan Chuong (Meta Upgrade).</summary>
        public bool TryBuyMetaUpgrade(MetaUpgradeId id)
        {
            int idx = (int)id;
            int lv = Data.MetaUpgradeLevels[idx];
            if (lv >= GameBalance.MetaUpgrades[idx].MaxLevel) return false;
            BigInteger cost = GameBalance.MetaUpgradeCost(id, lv);
            if (Data.Medals < cost) return false;

            Data.Medals -= cost;
            Data.MetaUpgradeLevels[idx] = lv + 1;

            // Ap dung ngay cho ban co hien tai neu la HeadStart hoac AutoCommand
            if (id == MetaUpgradeId.HeadStart)
            {
                int targetSlots = Math.Min(GameBalance.TotalSlots, GameBalance.InitialUnlockedSlots + Data.MetaUpgradeLevels[idx]);
                if (Data.UnlockedSlots < targetSlots) Data.UnlockedSlots = targetSlots;
            }
            else if (id == MetaUpgradeId.AutoCommand)
            {
                int autoIdx = (int)UpgradeId.AutoMerge;
                if (Data.UpgradeLevels[autoIdx] < Data.MetaUpgradeLevels[idx])
                    Data.UpgradeLevels[autoIdx] = Data.MetaUpgradeLevels[idx];
            }

            Save();
            RaiseChanged();
            return true;
        }

        void ResetCurrentPhaseRun(int targetMap, int chapter)
        {
            ClearMonsters();
            ClearAllies();
            _warnSlots.Clear();

            int savedOfflineLv = Data.UpgradeLevels[(int)UpgradeId.MaxOfflineDuration];
            int startSlots = Math.Min(GameBalance.TotalSlots, GameBalance.InitialUnlockedSlots + GetMetaLevel(MetaUpgradeId.HeadStart));
            int startAutoLv = Math.Min(GameBalance.UpgradeMaxLevel(UpgradeId.AutoMerge), GetMetaLevel(MetaUpgradeId.AutoCommand));

            Data.Gold = BigInteger.Zero;
            Data.RunGoldEarned = BigInteger.Zero;
            Data.UnlockedSlots = startSlots;
            for (int i = 0; i < Data.SlotTiers.Length; i++) Data.SlotTiers[i] = 0;
            Data.HighestBossCleared = 0;
            Data.HighestTierReached = StartSpawnTier;
            for (int i = 0; i < Data.UpgradeLevels.Length; i++) Data.UpgradeLevels[i] = 0;
            Data.UpgradeLevels[(int)UpgradeId.MaxOfflineDuration] = savedOfflineLv;
            Data.UpgradeLevels[(int)UpgradeId.AutoMerge] = startAutoLv;
            Data.SpawnTimer = 0f;
            Data.CurrentWave = 1;
            Data.Lives = GameBalance.MaxLives;
            Data.MapCleared = false;
            _waveSpawned = 0;
            _waveIntermission = 0.8f;
            Data.DefenseRemainingHp = GameBalance.DefenseTargetHp(chapter);
            Data.EnemyFortressHp = GameBalance.EnemyFortressMaxHp(chapter);
            Data.PhaseMilestonesClaimed = 0;
            _autoMergeTimer = 0f;
            ResetCooldowns();
            ResetChapterMechanics();
            _monsterTimer = 1.5f;
        }

        /// <summary>Chuyen sang Map / Chuong ke tiep: xoa het thap tren ban, GIU NGUYEN tat ca nang cap truoc do!</summary>
        public bool SwitchMap(int targetMap, int targetChapter = -1, bool resetRun = true)
        {
            int chapter = targetChapter > 0 ? targetChapter : Data.Chapter;
            if (targetMap < 1 || targetMap > GameBalance.TotalMaps) return false;
            if (chapter == Data.Chapter && targetMap > Data.HighestMapUnlocked) return false;
            if (Mode == GameMode.Boss) AbortBoss();

            ClearMonsters();
            ClearAllies();
            _warnSlots.Clear();
            Data.Chapter = chapter;
            Data.CurrentMap = targetMap;
            Data.HighestMapUnlocked = Math.Max(Data.HighestMapUnlocked, targetMap);
            Data.UnlockedSlots = Math.Max(GameBalance.InitialUnlockedSlots, Math.Min(Data.UnlockedSlots, GameBalance.MapSlotCount(targetMap)));

            if (resetRun)
            {
                // Thang 1 Map -> XOA HET THAP, GIU NGUYEN tat ca nang cap (UpgradeLevels, Co Vat, Hero, Rune, Skin, Vang, Gem)!
                Data.UnlockedSlots = Math.Min(GameBalance.InitialUnlockedSlots, Math.Max(1, GameBalance.MapSlotCount(targetMap) - 2));   // map moi: luon con o KHOA (mo dan bang vang)
                for (int i = 0; i < Data.SlotTiers.Length; i++) Data.SlotTiers[i] = 0;
                Data.HighestBossCleared = 0;
                Data.SpawnTimer = SpawnInterval * 0.85f;
                Data.CurrentWave = 1;
                Data.Lives = GameBalance.MaxLives;
                Data.MapCleared = false;
                _waveSpawned = 0;
                _waveIntermission = 0.8f;
                _autoMergeTimer = 0f;
                ResetCooldowns();
                ResetChapterMechanics();
            }
            else
            {
                // Neu quay ve Map it o hon -> xoa thap o cac o vuot qua gioi han Map do
                int maxSlots = GameBalance.MapSlotCount(targetMap);
                for (int i = maxSlots; i < Data.SlotTiers.Length; i++) Data.SlotTiers[i] = 0;
                ResetChapterMechanics();
            }

            _monsterTimer = 1.2f;
            // Bai huong dan thap / nang cap / ra lenh / Auto (buoc 1..5) chi chay o Man 1: sang man khac thi bo qua, tranh dong bang game + nhap nhay o dat
            if (targetMap > 1 && Data.TutorialStep >= 1 && Data.TutorialStep <= 3) Data.TutorialStep = 4;
            if (targetMap > 1) Data.UnlockStage = 3;
            ResetMergeHint(); _mergeHintTimer = -3f;
            Save();
            Publish(new MapChangedMessage(targetMap, chapter));
            RaiseChanged();
            return true;
        }

        // ---------------- Combat ----------------
        void TickCombat(float dt)
        {
            int dmgLevel = GetLevel(UpgradeId.TowerDamage);
            if (IsSiegeMode)
            {
                TickSiegeDeploy(dt, dmgLevel);
                return;
            }

            for (int i = 0; i < Data.UnlockedSlots; i++)
            {
                int tier = Data.SlotTiers[i];
                if (tier <= 0) continue;

                // O PowerTile x2 -> cooldown tut nhanh gap DOI that su; dong bang/qua nhiet -> cham lai
                _cooldown[i] -= dt * GetSlotSpeedMultiplier(i);
                if (_cooldown[i] > 0f) continue;

                float interval = GameBalance.TowerAttackInterval(tier);
                double relicDmg = GameBalance.RelicTowerDamageMult(tier, Data.TowerRelicLevels);
                BigInteger baseShot = NumberFormat.Mul(GameBalance.TowerDamage(tier, dmgLevel, Data.HighestBossCleared, TotalDamageMult * relicDmg), interval);
                if (baseShot < 1) baseShot = BigInteger.One;
                // Ch.4 Hot Barrel: nhiet 60%..99% (chua qua nhiet) tang them +20% sat thuong!
                if (HasOverheatMechanic && !_slotOverheated[i] && _slotHeat[i] >= GameBalance.HotBarrelThreshold)
                    baseShot = NumberFormat.Mul(baseShot, GameBalance.HotBarrelDamageMul);
                bool isCrit;
                BigInteger dmg = ApplyCrit(baseShot, out isCrit, tier >= 10 ? 0.30f : 0f);
                Monster target = null;
                if (Mode == GameMode.Boss)
                {
                    if (BossHp.Sign <= 0)
                    {
                        _cooldown[i] = 0f;
                        continue;
                    }
                    int slayerLv = GetMetaLevel(MetaUpgradeId.BossSlayer);
                    double bossMul = (slayerLv > 0 ? GameBalance.BossSlayerDamageMult(slayerLv) : 1.0) * HeroBossDamageMult;
                    if (bossMul > 1.0) dmg = NumberFormat.Mul(dmg, bossMul);
                }
                else
                {
                    target = FindTargetInRange(i, tier);
                    if (target == null)
                    {
                        _cooldown[i] = 0f; // chua co quai trong tam -> giu lua, ban ngay khi quai buoc vao tam!
                        continue;
                    }
                }

                _cooldown[i] = interval;
                AddShotHeat(i);

                // Tier 9 (Thap Set Tesla) & Tier 10 (Thap Laser Pha Le): phong tia nang luong tuc thi!
                if (tier >= 9)
                {
                    FireInstantBeam(i, tier, target, dmg, isCrit);
                    continue;
                }

                // Tier 8 (Hunters of the Moon): xa 2 mui ten song song vao quai trong tam danh!
                if (tier == 8)
                {
                    BigInteger halfDmg = NumberFormat.Mul(dmg, 0.60);
                    if (halfDmg < 1) halfDmg = BigInteger.One;
                    Monster secondTarget = Mode == GameMode.Boss ? null : FindSecondaryTargetInRange(i, tier, target);
                    if (target != null) target.Incoming += halfDmg;
                    Publish(new ProjectileFiredMessage(i, halfDmg, tier, target, -26f, isCrit));
                    if (Mode == GameMode.Boss || secondTarget != null)
                    {
                        if (secondTarget != null) secondTarget.Incoming += halfDmg;
                        Publish(new ProjectileFiredMessage(i, halfDmg, tier, secondTarget, 26f, false));
                    }
                    continue;
                }

                if (target != null) target.Incoming += dmg;
                Publish(new ProjectileFiredMessage(i, dmg, tier, target, 0f, isCrit));
            }
        }

        /// <summary>Tier 9 (Set Zigzag nhay 3 muc tieu) & Tier 10 (Tia Laser xuyen + no CRIT!).</summary>
        void FireInstantBeam(int slot, int tier, Monster primary, BigInteger dmg, bool isCrit)
        {
            if (primary == null)
            {
                // Ban Boss bang tia Set / Laser
                Publish(new BeamFiredMessage(slot, tier, null, null, dmg, isCrit));
                if (Mode == GameMode.Boss && BossHp.Sign > 0)
                {
                    BossHp -= dmg;
                    Publish(new BossDamagedMessage(dmg));
                    if (BossHp.Sign <= 0)
                    {
                        BossHp = BigInteger.Zero;
                        FinishBoss(true, false);
                    }
                    RaiseChanged();
                }
                return;
            }

            // Chon them cac muc tieu bi giat lan (Tier 9: 2 con gan primary) hoac bi xuyen qua (Tier 10: 1 con gan primary)
            var extras = new List<Monster>();
            int maxExtra = tier == 9 ? 2 : 1;
            float px, py;
            GetMonsterNormPos(primary, out px, out py);
            float maxChainDist = tier == 9 ? 0.14f : 0.12f;
            float aspect = ArenaAspect > 0.2f ? ArenaAspect : (9f / 16f);
            for (int k = _monsters.Count - 1; k >= 0 && extras.Count < maxExtra; k--)
            {
                Monster other = _monsters[k];
                if (!other.Alive || other == primary) continue;
                float ox, oy;
                GetMonsterNormPos(other, out ox, out oy);
                if (ox < 0.02f || ox > 0.98f || oy < 0.02f || oy > 0.98f) continue;
                float cdx = ox - px;
                float cdy = (oy - py) * aspect;
                if (cdx * cdx + cdy * cdy > maxChainDist * maxChainDist) continue;
                extras.Add(other);
            }

            // Phat tin nhan ve tia TRUOC khi giet quai de View con lay duoc vi tri quai!
            Publish(new BeamFiredMessage(slot, tier, primary, extras.ToArray(), dmg, isCrit));

            primary.Hp -= dmg;
            Publish(new MonsterDamagedMessage(primary, dmg));
            if (isCrit) Publish(new TowerEffectMessage(primary, tier, "CRIT"));
            if (!primary.Alive) KillMonster(primary);

            BigInteger subDmg = NumberFormat.Mul(dmg, tier == 9 ? 0.55 : 0.65);
            if (subDmg < 1) subDmg = BigInteger.One;
            for (int k = 0; k < extras.Count; k++)
            {
                Monster other = extras[k];
                if (!other.Alive) continue;
                other.Hp -= subDmg;
                Publish(new MonsterDamagedMessage(other, subDmg));
                if (!other.Alive) KillMonster(other);
            }
            RaiseChanged();
        }

        void AddShotHeat(int slot)
        {
            if (!HasOverheatMechanic) return;
            _slotHeat[slot] = Math.Min(1f, _slotHeat[slot] + GameBalance.HeatGainPerShot(Data.Chapter, ChapterSpecialLevel));
            if (_slotHeat[slot] >= 1f && !_slotOverheated[slot])
            {
                _slotOverheated[slot] = true;
                RaiseChanged();
            }
        }

        /// <summary>Map 2 (Cong thanh): moi o Doanh trai dinh ky xuat kich 1 linh dung cap (Tier 1..10).</summary>
        void TickSiegeDeploy(float dt, int dmgLevel)
        {
            for (int i = 0; i < Data.UnlockedSlots; i++)
            {
                int tier = Data.SlotTiers[i];
                if (tier <= 0) continue;

                _cooldown[i] -= dt * GetSlotSpeedMultiplier(i);
                if (_cooldown[i] > 0f) continue;

                if (Mode == GameMode.Boss && BossHp.Sign <= 0)
                {
                    _cooldown[i] = 0f;
                    continue;
                }
                if (_allies.Count >= GameBalance.MaxAllyUnits)
                {
                    _cooldown[i] = 0.25f;
                    continue;
                }

                BigInteger dmg = GameBalance.AllyDamage(tier, dmgLevel, Data.HighestBossCleared, MetaPowerMult);
                BigInteger maxHp = GameBalance.AllyMaxHp(tier, dmgLevel, Data.HighestBossCleared, MetaPowerMult);
                int col = i % 4;
                float slotLane = -0.66f + col * 0.44f;
                float startLane = Math.Max(-0.88f, Math.Min(0.88f, slotLane + ((float)_rng.NextDouble() - 0.5f) * 0.55f));
                float targetLane = (float)(_rng.NextDouble() * 1.56 - 0.78);

                var unit = new AllyUnit
                {
                    Id = ++_nextAllyId,
                    Tier = tier,
                    SourceSlot = i,
                    MaxHp = maxHp,
                    Hp = maxHp,
                    Damage = dmg,
                    Progress = 0.98f + (float)_rng.NextDouble() * 0.06f,
                    Lane = startLane,
                    TargetLane = targetLane,
                    WanderTimer = 0.6f + (float)_rng.NextDouble() * 1.2f,
                    Speed = GameBalance.AllySpeedMul(tier) * (0.86f + 0.28f * (float)_rng.NextDouble()),
                    ClashCooldown = 0f,
                };
                _allies.Add(unit);
                _cooldown[i] = GameBalance.SiegeDeployInterval * (0.8f + 0.4f * (float)_rng.NextDouble());
                AddShotHeat(i);
                Publish(new AllySpawnedMessage(unit));
            }
        }

        /// <summary>Linh quan ta hanh quan nguoc tu duoi len tren: tu dan doi hinh, re huong chan quai dich, va cong Can Cu Dich / Boss.</summary>
        void TickAllies(float dt)
        {
            for (int i = _allies.Count - 1; i >= 0; i--)
            {
                AllyUnit u = _allies[i];
                if (!u.Alive)
                {
                    _allies.RemoveAt(i);
                    continue;
                }

                if (Mode == GameMode.Boss)
                {
                    u.Progress -= dt * u.Speed / GameBalance.AllyWalkSeconds;
                    // Hoi gom ve phia Boss o giua san khi ap sat
                    float bossTarget = u.TargetLane * 0.45f;
                    float stepB = 0.75f * dt;
                    if (u.Lane < bossTarget) u.Lane = Math.Min(bossTarget, u.Lane + stepB);
                    else if (u.Lane > bossTarget) u.Lane = Math.Max(bossTarget, u.Lane - stepB);

                    if (u.Progress <= 0.42f)
                    {
                        _allies.RemoveAt(i);
                        u.Hp = BigInteger.Zero;
                        BigInteger hitDmg = ApplyCrit(u.Damage);
                        int slayerLv = GetMetaLevel(MetaUpgradeId.BossSlayer);
                        double bossMul = (slayerLv > 0 ? GameBalance.BossSlayerDamageMult(slayerLv) : 1.0) * HeroBossDamageMult;
                        if (bossMul > 1.0) hitDmg = NumberFormat.Mul(hitDmg, bossMul);
                        Publish(new AllyRemovedMessage(u, true, BigInteger.Zero));
                        ResolveHit(null, hitDmg);
                    }
                    continue;
                }

                // Idle Siege: Linh tam xa (Cung thu Tier 4 / Phap su Tier 9) dung tu xa ban quai truoc khi ap sat!
                if (GameBalance.IsRangedSoldier(u.Tier))
                {
                    Monster rangedTarget = FindNearestMonsterAhead(u);
                    if (rangedTarget != null)
                    {
                        u.ClashCooldown -= dt;
                        if (u.ClashCooldown <= 0f)
                        {
                            u.ClashCooldown = 0.72f;
                            BigInteger shotDmg = ApplyCrit(u.Damage);
                            rangedTarget.Hp -= shotDmg;
                            Publish(new AllyRangedShotMessage(u, rangedTarget, shotDmg));
                            Publish(new MonsterDamagedMessage(rangedTarget, shotDmg));
                            if (!rangedTarget.Alive) KillMonster(rangedTarget);
                            RaiseChanged();
                        }
                        continue;
                    }
                }

                // Idle Siege: tim quai dich dang chan duong phia truoc
                Monster blocker = FindBlockerForAlly(u);
                if (blocker != null)
                {
                    u.ClashCooldown -= dt;
                    if (u.ClashCooldown <= 0f)
                    {
                        u.ClashCooldown = 0.42f;
                        // Giao tranh truc dien: linh ta chem quai dich & chiu phan don
                        BigInteger clashDmg = ApplyCrit(u.Damage);
                        blocker.Hp -= clashDmg;
                        if (GameBalance.IsTankSoldier(u.Tier) && blocker.Alive)
                            blocker.Progress = Math.Max(0f, blocker.Progress - 0.04f); // Tanker day lui quai!
                        Publish(new MonsterDamagedMessage(blocker, clashDmg));
                        if (!blocker.Alive) KillMonster(blocker);

                        BigInteger counter = blocker.MaxHp / 3;
                        if (counter < 1) counter = BigInteger.One;
                        u.Hp -= counter;
                        if (u.Alive)
                        {
                            Publish(new AllyDamagedMessage(u));
                        }
                        else
                        {
                            _allies.RemoveAt(i);
                            Publish(new AllyRemovedMessage(u, false, BigInteger.Zero));
                        }
                        RaiseChanged();
                    }
                    continue;
                }

                // Khong bi chan -> tien len phia Can Cu Dich + chu dong re ngang tim quai gan nhat hoac luon lach
                u.Progress -= dt * u.Speed / GameBalance.AllyWalkSeconds;
                Monster seek = FindNearestMonsterAhead(u);
                float desiredLane;
                if (seek != null)
                {
                    desiredLane = seek.Lane;
                }
                else
                {
                    u.WanderTimer -= dt;
                    if (u.WanderTimer <= 0f)
                    {
                        u.WanderTimer = 0.8f + (float)_rng.NextDouble() * 1.3f;
                        u.TargetLane = (float)(_rng.NextDouble() * 1.56 - 0.78);
                    }
                    desiredLane = u.TargetLane;
                }

                // Hoi gom qua cau o giua ban do va ve phia cong Can Cu Dich o dinh
                float distBridge = Math.Abs(u.Progress - 0.5f);
                if (distBridge < 0.14f)
                {
                    float bridgeClamp = 0.34f + (distBridge / 0.14f) * 0.5f;
                    desiredLane = Math.Max(-bridgeClamp, Math.Min(bridgeClamp, desiredLane));
                }
                else if (u.Progress < 0.22f)
                {
                    desiredLane = Math.Max(-0.35f, Math.Min(0.35f, desiredLane));
                }

                float laneStep = (0.75f + 0.35f * u.Speed) * dt;
                if (u.Lane < desiredLane) u.Lane = Math.Min(desiredLane, u.Lane + laneStep);
                else if (u.Lane > desiredLane) u.Lane = Math.Max(desiredLane, u.Lane - laneStep);

                if (u.Progress <= 0.06f)
                {
                    _allies.RemoveAt(i);
                    u.Hp = BigInteger.Zero;
                    BigInteger hitDmg = ApplyCrit(u.Damage);
                    BigInteger raidGold = NumberFormat.Mul(hitDmg, 0.10 * TotalGoldMult * AdGoldMult);
                    if (raidGold < 1) raidGold = BigInteger.One;
                    AddEarnedGold(raidGold);

                    if (Data.EnemyFortressHp.Sign > 0)
                    {
                        ApplyPhaseProgressDamage(hitDmg);
                        Publish(new EnemyFortressDamagedMessage(hitDmg));
                    }

                    Publish(new AllyRemovedMessage(u, true, raidGold));
                    RaiseChanged();
                }
            }
        }

        /// <summary>Tim quai dich o phia truoc trong tam truy duoi de linh tu re ngang vao chan danh.</summary>
        Monster FindNearestMonsterAhead(AllyUnit u)
        {
            Monster best = null;
            float bestScore = float.MaxValue;
            for (int i = 0; i < _monsters.Count; i++)
            {
                Monster m = _monsters[i];
                if (!m.Alive) continue;
                float dy = u.Progress - m.Progress;
                if (dy < -0.04f || dy > 0.24f) continue; // chi duoi quai phia truoc mat
                float dx = Math.Abs(m.Lane - u.Lane);
                if (dx > 0.75f) continue;
                float score = Math.Abs(dy) + dx * 0.5f;
                if (score < bestScore)
                {
                    bestScore = score;
                    best = m;
                }
            }
            return best;
        }

        Monster FindBlockerForAlly(AllyUnit u)
        {
            Monster best = null;
            float bestDist = float.MaxValue;
            for (int i = 0; i < _monsters.Count; i++)
            {
                Monster m = _monsters[i];
                if (!m.Alive) continue;
                float dy = Math.Abs(m.Progress - u.Progress);
                float dx = Math.Abs(m.Lane - u.Lane);
                if (dy > 0.09f || dx > 0.32f) continue;
                float dist = dy + dx * 0.25f;
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = m;
                }
            }
            return best;
        }

        /// <summary>Chon chung loai quai (0..31) da dang theo tung Ban Do & Wave (32 quai Empire Warriors Bestiary).</summary>
        static int PickMonsterSpecies(int mapId, int wave, int variant, bool isMini, bool isFinal, int indexInWave)
        {
            mapId = GameBalance.ThemeOf(mapId);   // map bang (6..10) dung lai quai / trum cua 5 chu de dau
            // Boss cuoi moi Map (Wave 10) dung sprite 48x48 rieng trong ArtConfig.MapBossFront/Back(CurrentMap)!
            if (isFinal) return Math.Max(0, Math.Min(4, mapId - 1));
            if (isMini)
            {
                if (mapId == 1) return 14;      // Grey Ogre Brute
                if (mapId == 2) return 5;       // Armored Siege Brute
                if (mapId == 3) return 9;       // Armored Yeti Titan
                if (mapId == 4) return 21;      // Brood Queen Spider
                return 26;                      // Obsidian Shield Guard
            }

            // Phan bo tam thoi toan bo 32 quai ra 5 Ban Do (se tinh chinh lai dung theo mo ta cua user o buoc tiep theo!)
            int[] pool;
            if (mapId == 1) pool = new[] { 0, 1, 2, 3, 4, 15, 16 };                  // Dong Co Xanh
            else if (mapId == 2) pool = new[] { 3, 5, 6, 11, 14, 17, 24 };           // Dong Co Vang
            else if (mapId == 3) pool = new[] { 7, 8, 9, 10, 12, 16 };               // Thung Lung Tuyet
            else if (mapId == 4) pool = new[] { 18, 19, 20, 21, 23, 25, 30 };        // Rung Bong Dem
            else pool = new[] { 13, 22, 26, 27, 28, 29, 31 };                        // Nui Lava

            int idx = (variant + indexInWave + wave) % pool.Length;
            return pool[idx];
        }

        /// <summary>Sat thuong 1 phat ban cua thap cap tier (de hien thi chinh xac tren thanh thong so Thap).</summary>
        public BigInteger GetTowerShotDamage(int tier)
        {
            if (tier <= 0) return BigInteger.Zero;
            int dmgLevel = GetLevel(UpgradeId.TowerDamage);
            float interval = GameBalance.TowerAttackInterval(tier);
            double relicDmg = GameBalance.RelicTowerDamageMult(tier, Data.TowerRelicLevels);
            BigInteger shot = NumberFormat.Mul(GameBalance.TowerDamage(tier, dmgLevel, Data.HighestBossCleared, TotalDamageMult * relicDmg), interval);
            return shot < 1 ? BigInteger.One : shot;
        }

        /// <summary>Toa do chuan hoa (0..1, 0..1) cua quai tren dung lan (-1, 0, +1) cua no.</summary>
        public void GetMonsterNormPos(Monster m, out float mx, out float my)
        {
            MapDef def = CurrentMapDef;
            if (def == null || def.Paths == null || def.Paths.Length == 0 || m == null)
            {
                mx = 0.5f; my = 0.5f; return;
            }
            int pi = m.PathIndex % def.Paths.Length;
            GameBalance.EvaluateMapPathLane(def.Paths[pi], m.Progress, m.Lane, ArenaAspect, out mx, out my);
        }

        /// <summary>Kiem tra quai co nam trong VONG TAM DANH hinh tron (khop 100% voi vong hien thi theo dung ArenaAspect!).</summary>
        bool IsMonsterInSlotRange(int slot, int tier, Monster m)
        {
            MapDef def = CurrentMapDef;
            if (def.SlotAnchors == null || slot < 0 || slot >= def.SlotAnchors.Length) return false;
            if (def.Paths == null || def.Paths.Length == 0) return false;

            float mx, my;
            GetMonsterNormPos(m, out mx, out my);
            // Khong ban quai khi quai con dang o ngoai mep ban do!
            if (mx < 0.02f || mx > 0.98f || my < 0.02f || my > 0.98f) return false;

            float sx = def.SlotAnchors[slot][0];
            float sy = def.SlotAnchors[slot][1];

            float aspect = ArenaAspect > 0.2f ? ArenaAspect : (9f / 16f);
            float dx = mx - sx;
            float dy = (my - sy) * aspect;
            float r = GameBalance.TowerRange(tier);
            return (dx * dx + dy * dy) <= (r * r);
        }

        /// <summary>Tim quai gan thanh nhat NAM TRONG TAM DANH cua o thap (chong overkill nhung luon fallback ve quai song trong tam!).</summary>
        Monster FindTargetInRange(int slot, int tier)
        {
            Monster bestUnclaimed = null;
            Monster bestAny = null;
            for (int i = 0; i < _monsters.Count; i++)
            {
                Monster m = _monsters[i];
                if (!m.Alive || !IsMonsterInSlotRange(slot, tier, m)) continue;
                if (bestAny == null || m.Progress > bestAny.Progress) bestAny = m;
                if ((m.Hp - m.Incoming).Sign <= 0) continue;
                if (bestUnclaimed == null || m.Progress > bestUnclaimed.Progress) bestUnclaimed = m;
            }
            return bestUnclaimed ?? bestAny;
        }

        /// <summary>Tim muc tieu thu 2 trong tam danh cho Hunters of the Moon (Tier 8).</summary>
        Monster FindSecondaryTargetInRange(int slot, int tier, Monster exclude)
        {
            Monster bestUnclaimed = null;
            Monster bestAny = null;
            for (int i = 0; i < _monsters.Count; i++)
            {
                Monster m = _monsters[i];
                if (!m.Alive || m == exclude || !IsMonsterInSlotRange(slot, tier, m)) continue;
                if (bestAny == null || m.Progress > bestAny.Progress) bestAny = m;
                if ((m.Hp - m.Incoming).Sign <= 0) continue;
                if (bestUnclaimed == null || m.Progress > bestUnclaimed.Progress) bestUnclaimed = m;
            }
            return bestUnclaimed ?? bestAny ?? exclude;
        }

        /// <summary>Quai gan thanh nhat: uu tien con chua du dan ket lieu, nhung KHONG BAO GIO bo sot neu tren map van con quai song!</summary>
        Monster FindTarget()
        {
            Monster bestUnclaimed = null;
            Monster bestAny = null;
            for (int i = 0; i < _monsters.Count; i++)
            {
                Monster m = _monsters[i];
                if (!m.Alive) continue;
                if (bestAny == null || m.Progress > bestAny.Progress) bestAny = m;
                if ((m.Hp - m.Incoming).Sign <= 0) continue;
                if (bestUnclaimed == null || m.Progress > bestUnclaimed.Progress) bestUnclaimed = m;
            }
            return bestUnclaimed ?? bestAny;
        }

        /// <summary>Tim muc tieu thu 2 cho Hunters of the Moon (Tier 8).</summary>
        Monster FindSecondaryTarget(Monster exclude)
        {
            Monster bestUnclaimed = null;
            Monster bestAny = null;
            for (int i = 0; i < _monsters.Count; i++)
            {
                Monster m = _monsters[i];
                if (!m.Alive || m == exclude) continue;
                if (bestAny == null || m.Progress > bestAny.Progress) bestAny = m;
                if ((m.Hp - m.Incoming).Sign <= 0) continue;
                if (bestUnclaimed == null || m.Progress > bestUnclaimed.Progress) bestUnclaimed = m;
            }
            return bestUnclaimed ?? bestAny ?? exclude;
        }

        /// <summary>View goi khi vien dan toi noi. target = null nghia la Boss.</summary>
        public void ResolveHit(Monster target, BigInteger damage, int tier = 1, bool isCrit = false)
        {
            if (target == null)
            {
                if (Mode != GameMode.Boss || BossHp.Sign <= 0) return;
                BossHp -= damage;
                Publish(new BossDamagedMessage(damage));
                if (BossHp.Sign <= 0)
                {
                    BossHp = BigInteger.Zero;
                    FinishBoss(true, false);
                }
                RaiseChanged();
                return;
            }

            target.Incoming -= damage;
            if (target.Incoming.Sign < 0) target.Incoming = BigInteger.Zero;
            if (!target.Alive) return;

            float impactProgress = target.Progress;
            float impactLane = target.Lane;
            BigInteger finalDmg = damage;
            if (target.IsFinalBoss || target.IsMiniBoss)
            {
                double bossMul = GameBalance.BossSlayerDamageMult(GetMetaLevel(MetaUpgradeId.BossSlayer))
                    * HeroBossDamageMult;
                if (bossMul > 1.001)
                {
                    finalDmg = NumberFormat.Mul(damage, bossMul);
                    if (finalDmg < damage) finalDmg = damage;
                }
            }
            target.Hp -= finalDmg;
            Publish(new MonsterDamagedMessage(target, finalDmg));
            if (isCrit) Publish(new TowerEffectMessage(target, tier, "CRIT"));

            // (Da xoa bo hieu ung day lui KNOCK cu cua thap Tier 3-4!)
            if (tier == 5 || tier == 6)
            {
                // Thap Phu Thuy / Lua: no quang lua AOE (55% toi da 3 quai) + thieu dot Burn 3.0s!
                BigInteger burnDps = NumberFormat.Mul(damage, 0.25);
                if (burnDps < 1) burnDps = BigInteger.One;
                if (target.Alive)
                {
                    target.BurnTimer = 3.0f;
                    target.BurnTickTimer = 0.5f;
                    target.BurnDps = burnDps;
                }
                BigInteger splash = NumberFormat.Mul(damage, 0.55);
                if (splash < 1) splash = BigInteger.One;
                Publish(new TowerEffectMessage(target, tier, "AOE"));
                ApplyAreaDamage(target, impactProgress, impactLane, 0.18f, 0.72f, 3, splash, tier, null, burnDps);
            }
            else if (tier == 7)
            {
                // Thap Tien Bang: nhuom xanh + lam cham 50% trong 3.0s!
                if (target.Alive)
                {
                    target.SlowTimer = Math.Max(target.SlowTimer, 3.0f);
                    Publish(new TowerEffectMessage(target, tier, "SLOW"));
                }
            }

            if (!target.Alive) KillMonster(target);
            RaiseChanged();
        }

        void ApplyAreaDamage(Monster exclude, float refProg, float refLane, float maxDp, float maxDl, int maxTargets, BigInteger dmg, int tier, string fxTag, BigInteger burnDps = default(BigInteger))
        {
            int hit = 0;
            for (int i = _monsters.Count - 1; i >= 0 && hit < maxTargets; i--)
            {
                Monster other = _monsters[i];
                if (!other.Alive || other == exclude) continue;
                if (Math.Abs(other.Progress - refProg) > maxDp) continue;
                if (Math.Abs(other.Lane - refLane) > maxDl) continue;
                other.Hp -= dmg;
                if (burnDps.Sign > 0 && other.Alive)
                {
                    other.BurnTimer = 2.5f;
                    other.BurnTickTimer = 0.5f;
                    other.BurnDps = burnDps;
                }
                Publish(new MonsterDamagedMessage(other, dmg));
                if (!string.IsNullOrEmpty(fxTag)) Publish(new TowerEffectMessage(other, tier, fxTag));
                if (!other.Alive) KillMonster(other);
                hit++;
            }
        }

        // ---------------- Board ----------------
        public bool TryMove(int from, int to)
        {
            if (from == to || !IsUnlocked(from) || !IsUnlocked(to)) return false;
            ResetMergeHint();   // co thao tac ghep/keo -> dem lai 2 giay
            int a = Data.SlotTiers[from];
            if (a <= 0) return false;
            int b = Data.SlotTiers[to];

            if (b == 0)
            {
                Data.SlotTiers[to] = a;
                Data.SlotTiers[from] = 0;
                SwapSlotStates(from, to);
            }
            else if (Mode != GameMode.Boss && a == b && a < GameBalance.MaxTier)
            {
                Data.SlotTiers[to] = a + 1;
                NoteTier(a + 1);
                Data.SlotTiers[from] = 0;
                _cooldown[from] = 0f;
                _slotSpawnBlock[from] = _spawnClock + 1.2f;
                _freezeHits[from] = 0;
                _freezeHits[to] = 0;
                _freezeAutoTimer[from] = 0f;
                _freezeAutoTimer[to] = 0f;
                _thawBoostTimer[from] = 0f;
                _thawBoostTimer[to] = 0f;
                _slotHeat[from] = 0f;
                _slotHeat[to] = 0f;
                _slotOverheated[from] = false;
                _slotOverheated[to] = false;
                if (Data.TutorialStep == 2) Data.TutorialStep = 3;
                Publish(new TowerMergedMessage(to, a + 1));
            }
            else
            {
                Data.SlotTiers[to] = a;
                Data.SlotTiers[from] = b;
                SwapSlotStates(from, to);
            }

            RaiseChanged();
            return true;
        }

        public bool TryUnlockNextSlot()
        {
            int slot = EffectiveUnlockedSlots;
            if (slot >= MapTotalSlots) return false;
            BigInteger cost = GameBalance.SlotUnlockCost(slot);
            if (Data.Gold < cost) return false;

            Data.Gold -= cost;
            Data.UnlockedSlots = slot + 1;
            _cooldown[slot] = 0f;
            Publish(new SlotUnlockedMessage(slot));
            Save();
            RaiseChanged();
            return true;
        }

        // ---------------- Upgrade (ho tro Buy x1 / x10 / MAX theo cong thuc bai viet) ----------------
        public void CycleBuyMode()
        {
            CurrentBuyMode = (BuyMode)(((int)CurrentBuyMode + 1) % 3);
            RaiseChanged();
        }

        public void GetUpgradeBuyPlan(UpgradeId id, out int buyCount, out BigInteger totalCost)
        {
            int lv = GetLevel(id);
            int remain = Math.Max(0, GameBalance.UpgradeMaxLevel(id) - lv);
            if (remain <= 0)
            {
                buyCount = 0;
                totalCost = BigInteger.Zero;
                return;
            }

            if (CurrentBuyMode == BuyMode.X1)
            {
                buyCount = 1;
                totalCost = GameBalance.UpgradeCost(id, lv);
                return;
            }
            if (CurrentBuyMode == BuyMode.X10)
            {
                buyCount = Math.Min(10, remain);
                totalCost = GameBalance.UpgradeBulkCost(id, lv, buyCount);
                return;
            }

            // BuyMode.Max: dung cong thuc dao nguoc Logarit
            int maxCan = GameBalance.UpgradeMaxAffordable(id, lv, Data.Gold);
            buyCount = maxCan > 0 ? maxCan : 1; // neu chua du mua 1 cap thi van hien gia 1 cap
            totalCost = GameBalance.UpgradeBulkCost(id, lv, buyCount);
        }

        public bool CanBuyUpgrade(UpgradeId id)
        {
            int count;
            BigInteger cost;
            GetUpgradeBuyPlan(id, out count, out cost);
            return count > 0 && Data.Gold >= cost;
        }

        /// <summary>Buoc huong dan 3: chi cho nang cap TU DONG GHEP, cac hang con lai bi khoa.</summary>
        public bool UpgradeBlockedByTutorial(UpgradeId id)
        {
            return Data.TutorialStep == 3 && id != UpgradeId.AutoMerge && GetLevel(UpgradeId.AutoMerge) < GameBalance.UpgradeMaxLevel(UpgradeId.AutoMerge);
        }

        public bool TryBuyUpgrade(UpgradeId id)
        {
            if (UpgradeBlockedByTutorial(id)) return false;
            int count;
            BigInteger cost;
            GetUpgradeBuyPlan(id, out count, out cost);
            if (count <= 0 || Data.Gold < cost) return false;
            Data.Gold -= cost;
            Data.UpgradeLevels[(int)id] += count;
            if (Data.TutorialStep == 3 && id == UpgradeId.AutoMerge) Data.TutorialStep = 4;
            Save();
            RaiseChanged();
            return true;
        }

        // ---------------- Hero (4 Tuong: Passive + Active Skill + AutoSkill), Gear, Shop Gacha, Story & Tutorial ----------------
        public bool TryUnlockHero(HeroId id)
        {
            if (SpendLocked(100)) return false;
            int idx = (int)id;
            if (idx < 0 || idx >= Data.HeroLevels.Length) return false;
            if (Data.HeroLevels[idx] > 0) return false;
            int cost = GameBalance.GetHero(id).UnlockGems;
            if (Data.Gems < cost) return false;

            Data.Gems -= cost;
            Data.HeroLevels[idx] = 1;
            Data.SelectedHero = idx;
            _heroSkillCharge = 1f; // vua mo tuong moi -> day cay Skill de thu ngay!
            Save();
            RaiseChanged();
            return true;
        }

        public bool TrySelectHero(HeroId id)
        {
            int idx = (int)id;
            if (idx < 0 || idx >= Data.HeroLevels.Length) return false;
            if (Data.HeroLevels[idx] <= 0) return false;
            if (Data.SelectedHero == idx) return true;

            Data.SelectedHero = idx;
            Save();
            RaiseChanged();
            return true;
        }

        public bool TryLevelUpHero(HeroId id)
        {
            if (SpendLocked(9)) return false;
            int idx = (int)id;
            if (idx < 0 || idx >= Data.HeroLevels.Length) return false;
            int lv = Data.HeroLevels[idx];
            if (lv <= 0 || lv >= GameBalance.HeroMaxLevel) return false;
            int cost = GameBalance.HeroLevelUpShardCost(lv);
            if (Data.Shards < cost) return false;

            Data.Shards -= cost;
            Data.HeroLevels[idx] = lv + 1;
            if (idx == 0) Data.HeroLevel = Data.HeroLevels[0];
            Save();
            RaiseChanged();
            return true;
        }

        public bool TryLevelUpHero()
        {
            return TryLevelUpHero(SelectedHero);
        }

        public void ToggleAutoSkill()
        {
            Data.AutoSkillEnabled = !Data.AutoSkillEnabled;
            if (Data.AutoSkillEnabled && Data.TutorialStep == 5) Data.TutorialStep = 6;   // Buoc 5: da bat TU DONG
            Save();
            RaiseChanged();
        }

        public bool TryUpgradeGear(GearSlot slot)
        {
            if (SpendLocked(100)) return false;
            int idx = (int)slot;
            int rarity = Data.GearRarity[idx];
            int lv = Data.GearLevel[idx];
            if (rarity <= 0 || lv >= GameBalance.GearMaxLevel) return false;

            int cost = GameBalance.GearUpgradeShardCost(rarity, lv);
            if (Data.Shards < cost) return false;

            Data.Shards -= cost;
            Data.GearLevel[idx] = lv + 1;
            Save();
            RaiseChanged();
            return true;
        }

        /// <summary>Vi tri (0..1) cua quai sau leadSec giay nua (di theo duong, bo qua lech lan nho) de chieu khong danh hut.</summary>
        void PredictMonsterPos(Monster m, float leadSec, out float px, out float py)
        {
            MapDef def = CurrentMapDef;
            if (def == null || def.Paths == null || def.Paths.Length == 0) { px = 0.5f; py = 0.5f; return; }
            int pi = m.PathIndex % def.Paths.Length;
            float slow = (m.SlowTimer > 0f ? 0.5f : 1f);
            float stunned = m.StunTimer > 0f ? Math.Max(0f, leadSec - m.StunTimer) : leadSec;
            float prog = m.Progress + stunned * m.Speed * slow / GameBalance.TravelSeconds(CurrentMapDef.MapId) * GameBalance.PathSpeedScale(def, pi);
            prog = Math.Max(0f, Math.Min(1f, prog));
            GameBalance.EvaluateMapPathLane(def.Paths[pi], prog, m.Lane, ArenaAspect, out px, out py);
        }

        /// <summary>
        /// Chon diem tung chieu: DOAN TRUOC vi tri quai luc chieu trung (thoi gian hero chay toi + nhay) roi chon tam
        /// phu duoc NHIEU quai nhat trong ban kinh chieu. Tra false neu khong co quai nao trong man hinh.
        /// </summary>
        bool PickSkillAim(HeroId hero, out float ax, out float ay)
        {
            ax = _heroPosX; ay = _heroPosY;
            float aspect = ArenaAspect > 0.2f ? ArenaAspect : (9f / 16f);
            float radius = GameBalance.HeroSkillRadius(hero) * 0.85f;
            float speed = Math.Max(0.02f, GameBalance.HeroMoveSpeed(hero) * 1.3f);
            float lead = 0.8f;
            bool found = false;
            for (int pass = 0; pass < 2; pass++)
            {
                int bestCount = 0; float bestProg = -1f; float bx = ax, by = ay;
                var px = new List<float>(); var py = new List<float>(); var pr = new List<float>();
                for (int i = 0; i < _monsters.Count; i++)
                {
                    Monster m = _monsters[i];
                    if (!m.Alive) continue;
                    float x, y;
                    PredictMonsterPos(m, lead, out x, out y);
                    if (x < 0.06f || x > 0.94f || y < 0.08f || y > 0.92f) continue;
                    px.Add(x); py.Add(y); pr.Add(m.Progress);
                }
                for (int i = 0; i < px.Count; i++)
                {
                    int c = 0;
                    for (int j = 0; j < px.Count; j++)
                    {
                        float dx = px[j] - px[i], dy = (py[j] - py[i]) * aspect;
                        if (dx * dx + dy * dy <= radius * radius) c++;
                    }
                    if (c > bestCount || (c == bestCount && pr[i] > bestProg)) { bestCount = c; bestProg = pr[i]; bx = px[i]; by = py[i]; }
                }
                if (bestCount == 0) return false;
                ax = bx; ay = by; found = true;
                float ddx = ax - _heroPosX, ddy = (ay - _heroPosY) * aspect;
                float dist = (float)Math.Sqrt(ddx * ddx + ddy * ddy);
                lead = Math.Min(2.0f, Math.Max(0.35f, Math.Max(0f, dist - 0.19f) / speed) + (hero == HeroId.Aldric ? HeroLeapDuration : 0.25f));
            }
            return found;
        }

        /// <summary>Auto-cast hoac cast nhanh vao cum quai dan dau (dung cho AUTO SKILL).</summary>
        public bool TryCastHeroSkill()
        {
            if (!HeroSkillReady || _heroIsDead) return false;
            float tx = _heroPosX, ty = _heroPosY;
            if (PickSkillAim(SelectedHero, out tx, out ty)) return CastHeroSkillAt(tx, ty);
            tx = _heroPosX; ty = _heroPosY;
            Monster lead = null;
            for (int i = 0; i < _monsters.Count; i++)
            {
                Monster m = _monsters[i];
                if (!m.Alive) continue;
                float mx, my;
                GetMonsterNormPos(m, out mx, out my);
                if (mx < 0.06f || mx > 0.94f || my < 0.08f || my > 0.92f) continue;
                if (lead == null || m.Progress > lead.Progress)
                {
                    lead = m;
                    tx = mx;
                    ty = my;
                }
            }
            return CastHeroSkillAt(tx, ty);
        }

        /// <summary>Tung chieu Active CO CHON VI TRI (Target) tren ban do cho 4 Hero!</summary>
        public bool CastHeroSkillAt(float normX, float normY)
        {
            if (!HeroSkillReady || _heroIsDead) return false;
            float tx = Math.Max(0.06f, Math.Min(0.94f, normX));
            float ty = Math.Max(0.10f, Math.Min(0.90f, normY));

            HeroId hero = SelectedHero;
            int skLv = Math.Max(1, GetHeroSkillLevel(hero, 0));
            _heroManualMove = false;   // Tung chieu ghi de lenh di chuyen tay cu
            _heroSkillCharge = 0f;
            _heroBuffSource = hero;

            BigInteger heroAtk = ComputeHeroNormalAttackDamage(hero);
            BigInteger dmg = GameBalance.HeroSkillDamage(
                hero,
                heroAtk,
                HeroLevel,
                Data.GearRarity[(int)GearSlot.Armor],
                Data.GearLevel[(int)GearSlot.Armor]);
            dmg = NumberFormat.Mul(dmg, 1.0 + 0.25 * (skLv - 1));
            float radius = GameBalance.HeroSkillRadius(hero);

            if (hero == HeroId.Aldric)
            {
                // HIEP SI: Chay den vao tam nhay -> NHAY CAM THUONG -> Sat thuong AOE + CHOANG!
                _pendingSkillType = 1;
                _pendingSkillX = tx;
                _pendingSkillY = ty;
                float aspect = ArenaAspect > 0.2f ? ArenaAspect : (9f / 16f);
                float dx = tx - _heroPosX;
                float dy = (ty - _heroPosY) * aspect;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dist <= 0.19f)
                {
                    _pendingSkillType = 0;
                    StartKnightLeap(tx, ty);
                }
                else
                {
                    _heroTargetX = tx;
                    _heroTargetY = ty;
                    _heroIsMoving = true;
                    if (Math.Abs(dx) > 0.002f) _heroFacingX = dx >= 0f ? 1f : -1f;
                }
            }
            else if (hero == HeroId.Lyra)
            {
                // CUNG THU: Ban 1 mui ten bang gia toi bat ky diem nao -> DONG BANG ke dich trong pham vi!
                _heroIsMoving = false;
                _pendingSkillType = 0;
                if (Math.Abs(tx - _heroPosX) > 0.002f) _heroFacingX = tx >= _heroPosX ? 1f : -1f;
                _frostArrowInFlight = true;
                _frostArrowTimer = 0.36f;
                _frostArrowX = tx;
                _frostArrowY = ty;
                _frostArrowDmg = dmg;
                _frostArrowFreezeDur = 2.4f + 0.7f * (skLv - 1);
                _heroSkillBuffLeft = _frostArrowFreezeDur;
                Publish(new HeroSkillCastMessage(hero, dmg, 0, tx, ty, radius, 0.36f, 0));
            }
            else if (hero == HeroId.Garrick)
            {
                // PHAP SU: Trieu hoi Cot Phao Nang Luong tu troi xuong -> Lam cham + Sat thuong theo thoi gian!
                _heroIsMoving = false;
                _pendingSkillType = 0;
                if (Math.Abs(tx - _heroPosX) > 0.002f) _heroFacingX = tx >= _heroPosX ? 1f : -1f;
                float dur = 4.5f + 1.0f * (skLv - 1);
                _beamZoneActive = true;
                _beamZoneLeft = dur;
                _beamZoneTickCd = 0.05f;
                _beamZoneX = tx;
                _beamZoneY = ty;
                _beamZoneRadius = radius;
                _beamZoneTickDmg = NumberFormat.Mul(dmg, 0.28);
                if (_beamZoneTickDmg < 10) _beamZoneTickDmg = new BigInteger(10);
                _heroSkillBuffLeft = dur;
                Publish(new HeroSkillCastMessage(hero, _beamZoneTickDmg, 0, tx, ty, radius, dur, 1));
            }
            else
            {
                // SAT THU: Chay den vi tri chi dinh -> VAN NO BAT TU + TANG MANH MOI CHI SO!
                _pendingSkillType = 2;
                _pendingSkillX = tx;
                _pendingSkillY = ty;
                float aspect = ArenaAspect > 0.2f ? ArenaAspect : (9f / 16f);
                float dx = tx - _heroPosX;
                float dy = (ty - _heroPosY) * aspect;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dist <= 0.03f)
                {
                    _pendingSkillType = 0;
                    ExecuteAssassinRageActivate(tx, ty);
                }
                else
                {
                    _heroTargetX = tx;
                    _heroTargetY = ty;
                    _heroIsMoving = true;
                    if (Math.Abs(dx) > 0.002f) _heroFacingX = dx >= 0f ? 1f : -1f;
                }
            }

            RaiseChanged();
            return true;
        }

        void StartKnightLeap(float tx, float ty)
        {
            _heroLeapActive = true;
            _heroLeapStartX = _heroPosX;
            _heroLeapStartY = _heroPosY;
            _heroLeapEndX = tx;
            _heroLeapEndY = ty;
            _heroLeapTime = 0f;
            if (Math.Abs(tx - _heroPosX) > 0.002f) _heroFacingX = tx >= _heroPosX ? 1f : -1f;
            Publish(new HeroSkillCastMessage(HeroId.Aldric, BigInteger.Zero, 0, tx, ty, GameBalance.HeroSkillRadius(HeroId.Aldric), HeroLeapDuration, 0));
        }

        void ExecuteKnightSlamImpact(float tx, float ty)
        {
            int skLv = Math.Max(1, GetHeroSkillLevel(HeroId.Aldric, 0));
            BigInteger heroAtk = ComputeHeroNormalAttackDamage(HeroId.Aldric);
            BigInteger dmg = GameBalance.HeroSkillDamage(HeroId.Aldric, heroAtk, HeroLevel,
                Data.GearRarity[(int)GearSlot.Armor], Data.GearLevel[(int)GearSlot.Armor]);
            dmg = NumberFormat.Mul(dmg, 1.0 + 0.25 * (skLv - 1));
            float stunDur = 2.2f + 0.6f * (skLv - 1);
            float radius = GameBalance.HeroSkillRadius(HeroId.Aldric);
            _heroSkillBuffLeft = stunDur;

            int hitCount = ApplySkillAoe(tx, ty, radius, dmg, stunDur, false, 0f);
            Publish(new HeroSkillCastMessage(HeroId.Aldric, dmg, hitCount, tx, ty, radius, stunDur, 1));
            RaiseChanged();
        }

        void ExecuteAssassinRageActivate(float tx, float ty)
        {
            int skLv = Math.Max(1, GetHeroSkillLevel(HeroId.Ignis, 0));
            float dur = 5.0f + 1.2f * (skLv - 1);
            _heroInvincibleLeft = dur;
            _heroSkillBuffLeft = dur;
            _heroCurrentHp = Math.Min(HeroMaxHp, _heroCurrentHp + HeroMaxHp * 0.25f);
            Publish(new HeroSkillCastMessage(HeroId.Ignis, BigInteger.Zero, 0, tx, ty, GameBalance.HeroSkillRadius(HeroId.Ignis), dur, 1));
            RaiseChanged();
        }

        void TickActiveSkillZones(float dt)
        {
            // 1. Sylva Frostbound Arrow bay toi diem chon -> no dong bang!
            if (_frostArrowInFlight)
            {
                _frostArrowTimer -= dt;
                if (_frostArrowTimer <= 0f)
                {
                    _frostArrowInFlight = false;
                    float radius = GameBalance.HeroSkillRadius(HeroId.Lyra);
                    int hits = ApplySkillAoe(_frostArrowX, _frostArrowY, radius, _frostArrowDmg, _frostArrowFreezeDur, true, 4.5f);
                    Publish(new HeroSkillCastMessage(HeroId.Lyra, _frostArrowDmg, hits, _frostArrowX, _frostArrowY, radius, _frostArrowFreezeDur, 1));
                    RaiseChanged();
                }
            }

            // 2. Aelin Celestial Energy Beam — Cot nang luong tu troi gay DoT + Slow lien tuc trong vung!
            if (_beamZoneActive)
            {
                _beamZoneLeft -= dt;
                _beamZoneTickCd -= dt;
                if (_beamZoneTickCd <= 0f)
                {
                    _beamZoneTickCd = 0.45f;
                    ApplySkillAoe(_beamZoneX, _beamZoneY, _beamZoneRadius, _beamZoneTickDmg, 0f, false, 1.6f);
                }
                if (_beamZoneLeft <= 0f)
                {
                    _beamZoneActive = false;
                }
            }
        }

        int ApplySkillAoe(float tx, float ty, float radius, BigInteger dmg, float stunDur, bool freeze, float slowDur)
        {
            float aspect = ArenaAspect > 0.2f ? ArenaAspect : (9f / 16f);
            float r2 = radius * radius;
            int hitCount = 0;
            for (int i = _monsters.Count - 1; i >= 0; i--)
            {
                Monster m = _monsters[i];
                if (!m.Alive) continue;
                float mx, my;
                GetMonsterNormPos(m, out mx, out my);
                float dx = mx - tx;
                float dy = (my - ty) * aspect;
                if (dx * dx + dy * dy > r2) continue;

                m.Hp -= dmg;
                if (m.Alive)
                {
                    if (stunDur > 0f)
                    {
                        m.StunTimer = Math.Max(m.StunTimer, stunDur);
                        if (freeze) m.IsFrozen = true;
                    }
                    if (slowDur > 0f) m.SlowTimer = Math.Max(m.SlowTimer, slowDur);
                }
                hitCount++;
                Publish(new MonsterDamagedMessage(m, dmg));
                if (!m.Alive) KillMonster(m);
            }
            return hitCount;
        }

        /// <summary>Tim 1 cap thap cung cap tren ban (dung cho ngon tay tro cua Tutorial buoc 2).</summary>
        public bool FindMergeablePair(out int slotA, out int slotB)
        {
            for (int tier = 1; tier < GameBalance.MaxTier; tier++)
            {
                int first = -1;
                for (int i = 0; i < Data.UnlockedSlots; i++)
                {
                    if (Data.SlotTiers[i] != tier) continue;
                    if (first < 0) first = i;
                    else
                    {
                        slotA = first;
                        slotB = i;
                        return true;
                    }
                }
            }
            slotA = 0;
            slotB = 1;
            return false;
        }

        public bool OpenGachaChest(bool royal, bool freeAd, out GachaRollResult result)
        {
            if (!freeAd && SpendLocked(3)) { result = null; return false; }
            result = null;
            int cost = freeAd ? 0 : (royal ? GameBalance.RoyalChestGemCost : GameBalance.StandardChestGemCost);
            if (Data.Gems < cost) return false;

            Data.Gems -= cost;
            int bonusGems = freeAd ? GameBalance.AdChestBonusGems : 0;
            if (bonusGems > 0) Data.Gems += bonusGems;

            GearSlot slot = (GearSlot)_rng.Next(GameBalance.GearSlotCount);
            int rolledRarity = RollGachaRarity(royal, freeAd);
            int idx = (int)slot;
            int curRarity = Data.GearRarity[idx];

            bool equippedNew = false;
            int shardsGained = 0;
            if (rolledRarity > curRarity)
            {
                if (curRarity > 0) shardsGained = GameBalance.GearDismantleShards(curRarity);
                Data.GearRarity[idx] = rolledRarity;
                equippedNew = true;
            }
            else
            {
                shardsGained = GameBalance.GearDismantleShards(rolledRarity);
            }

            if (shardsGained > 0) Data.Shards += shardsGained;
            result = new GachaRollResult
            {
                Slot = slot,
                Rarity = rolledRarity,
                EquippedNew = equippedNew,
                ShardsGained = shardsGained,
                BonusGems = bonusGems,
            };

            Save();
            RaiseChanged();
            return true;
        }

        /// <summary>Mo 1 RUONG HAM NGUC (nhan khi thang quai Ham Nguc): Rune 4-5 sao, cap Rune tang theo do kho da dat.</summary>
        public bool OpenDungeonChest(out GachaRollResult best, out int totalShards, out RuneItem bonusRune)
        {
            best = null; totalShards = 0; bonusRune = null;
            if (!DungeonSystem.TakeChest()) return false;
            int bt = DungeonSystem.BestTier;
            int stars = _rng.NextDouble() < Math.Min(0.6, 0.18 + 0.04 * bt) ? 5 : 4;
            int lv = _rng.Next(2, 4 + Math.Min(3, bt / 2) + 1);
            bonusRune = GrantRandomRune(stars, lv);
            int dia = _rng.Next(15, 31);
            totalShards = _rng.Next(6, 13);
            Data.Gems += dia;
            Data.Shards += totalShards;
            best = new GachaRollResult
            {
                Slot = GearSlot.Weapon,
                Rarity = Math.Min(4, Math.Max(2, stars - 1)),
                EquippedNew = true,
                ShardsGained = totalShards,
                BonusGems = dia,
            };
            Save();
            RaiseChanged();
            return true;
        }

        int RollGachaRarity(bool royal, bool freeAd)
        {
            double r = _rng.NextDouble();
            if (royal)
            {
                // Royal Gold Chest: dam bao Rare tro len! (55% Rare, 33% Epic, 12% Legendary)
                if (r < 0.12) return 4;
                if (r < 0.45) return 3;
                return 2;
            }
            if (freeAd)
            {
                // Free Ad Chest: 72% Common, 22% Rare, 5% Epic, 1% Legendary
                if (r < 0.01) return 4;
                if (r < 0.06) return 3;
                if (r < 0.28) return 2;
                return 1;
            }
            // Standard Chest: 60% Common, 28% Rare, 10% Epic, 2% Legendary
            if (r < 0.02) return 4;
            if (r < 0.12) return 3;
            if (r < 0.40) return 2;
            return 1;
        }

        public BigInteger GetGoldPouchAmount()
        {
            BigInteger gps = GameBalance.EstimatedKillGoldPerSec(Data.CurrentMap, Data.CurrentWave, Data.Chapter, TotalGoldMult * ChapterGoldMult);
            BigInteger amount = NumberFormat.Mul(gps, 900.0); // 15 phut vang Idle tu so quai giet
            BigInteger floor = new BigInteger(500L * Math.Max(1, Data.CurrentMap));
            return amount < floor ? floor : amount;
        }

        public bool TryBuyGoldPouch(out BigInteger goldGained)
        {
            goldGained = BigInteger.Zero;
            if (SpendLocked(100)) return false;
            goldGained = BigInteger.Zero;
            if (Data.Gems < GameBalance.GoldPouchGemCost) return false;
            Data.Gems -= GameBalance.GoldPouchGemCost;
            goldGained = GetGoldPouchAmount();
            AddEarnedGold(goldGained);
            Save();
            RaiseChanged();
            return true;
        }

        public bool TryBuyShardBundle()
        {
            if (SpendLocked(100)) return false;
            if (Data.Gems < GameBalance.ShardBundleGemCost) return false;
            Data.Gems -= GameBalance.ShardBundleGemCost;
            Data.Shards += GameBalance.ShardBundleAmount;
            Save();
            RaiseChanged();
            return true;
        }

        public bool TryBuyMegaBoost()
        {
            if (SpendLocked(100)) return false;
            if (Data.Gems < GameBalance.MegaBoostGemCost) return false;
            Data.Gems -= GameBalance.MegaBoostGemCost;
            _adBoostLeft = Math.Max(_adBoostLeft, GameBalance.MegaBoostDuration);
            Save();
            RaiseChanged();
            return true;
        }

        // ---------------- Shop v2: Pity Gacha x1/x5/PurpleGem, 6 Co Vat Thap, Hoi Mau Thanh, Goi Qua ----------------
        RuneItem GrantRandomRune(int stars, int level = 1)
        {
            int rt = _rng.Next(GameBalance.RuneTypeCount);
            int st = Math.Max(3, Math.Min(GameBalance.RuneMaxStars, stars));
            int lv = Math.Max(1, Math.Min(GameBalance.RuneMaxLevel, level));
            var item = new RuneItem
            {
                id = Data.NextRuneId++,
                type = rt,
                level = lv,
                stars = st,
            };
            if (Data.RuneBag == null) Data.RuneBag = new List<RuneItem>();
            Data.RuneBag.Add(item);
            return item;
        }

        public bool OpenGachaChestBatch(bool royal, bool freeAd, int count, bool usePurpleGem,
            out GachaRollResult bestResult, out int totalShards, out RuneItem bonusRune)
        {
            if (!freeAd && SpendLocked(3)) { bestResult = null; totalShards = 0; bonusRune = null; return false; }
            bestResult = null;
            totalShards = 0;
            bonusRune = null;
            int pulls = Math.Max(1, count);

            if (!freeAd)
            {
                if (royal && usePurpleGem)
                {
                    if (Data.Shards < GameBalance.RoyalChestPurpleGemCost) return false;
                    Data.Shards -= GameBalance.RoyalChestPurpleGemCost;
                }
                else
                {
                    int cost = royal ? GameBalance.RoyalChestGemCost : (pulls >= 5 ? GameBalance.StandardChest5GemCost : GameBalance.StandardChestGemCost * pulls);
                    if (Data.Gems < cost) return false;
                    Data.Gems -= cost;
                }
            }

            // Tuy vao loai ruong se roi ra RUNE, DIAMONDS va PURPLE GEMS khac nhau!
            int totalDia = 0;
            bool hitPity = false;
            for (int i = 0; i < pulls; i++)
            {
                Data.GachaPity++;
                if (Data.GachaPity >= GameBalance.GachaPityThreshold)
                {
                    Data.GachaPity = 0;
                    hitPity = true;
                }
            }

            if (freeAd)
            {
                // WOODEN CHEST (LOW TIER): Diamonds + Purple Gems + 50% chance LV.1 Rune (3*)
                totalDia = _rng.Next(15, 26);
                totalShards = _rng.Next(2, 6);
                if (hitPity || _rng.NextDouble() < 0.50)
                    bonusRune = GrantRandomRune(3, 1);
            }
            else if (royal)
            {
                // ROYAL CHEST (HIGH TIER): Guaranteed HIGH-LEVEL Rune (LV.3..6, 4*-5*; Pity = LV.6 5*!) + Rich Dia & P.Gem
                int stars = (hitPity || _rng.NextDouble() < 0.32) ? 5 : 4;
                int lv = hitPity ? 6 : _rng.Next(3, 7); // LV.3 .. LV.6 (max is 10!)
                bonusRune = GrantRandomRune(stars, lv);
                if (usePurpleGem)
                {
                    totalDia = _rng.Next(35, 66);
                    totalShards = _rng.Next(6, 12);
                }
                else
                {
                    totalDia = _rng.Next(15, 32);
                    totalShards = _rng.Next(12, 22);
                }
            }
            else
            {
                // SILVER CHEST (STANDARD TIER): Guaranteed LV.1 Rune (3*-4*, x5 drops 2 Runes!) + Dia & P.Gem
                int runeDrops = pulls >= 5 ? 2 : 1;
                for (int r = 0; r < runeDrops; r++)
                {
                    int stars = (hitPity && r == 0) ? 4 : ((pulls >= 5 && r == 0) || _rng.NextDouble() < 0.28 ? 4 : 3);
                    RuneItem dropped = GrantRandomRune(stars, 1);
                    if (bonusRune == null || dropped.stars > bonusRune.stars) bonusRune = dropped;
                }
                totalDia = pulls >= 5 ? _rng.Next(40, 68) : _rng.Next(10, 20);
                totalShards = pulls >= 5 ? _rng.Next(18, 30) : _rng.Next(4, 9);
            }

            if (totalDia > 0) Data.Gems += totalDia;
            if (totalShards > 0) Data.Shards += totalShards;

            int bestRarity = bonusRune != null ? Math.Min(4, Math.Max(2, bonusRune.stars - 1)) : 1;
            bestResult = new GachaRollResult
            {
                Slot = GearSlot.Weapon,
                Rarity = bestRarity,
                EquippedNew = bonusRune != null,
                ShardsGained = totalShards,
                BonusGems = totalDia,
            };

            Save();
            RaiseChanged();
            return true;
        }

        /// <summary>RUONG VANG (hang giua Bac va Hoang Kim): chac chan 1 Rune 4 sao (Lv.1-3, co co hoi 5 sao) + Kim Cuong & Gem Tim kha.</summary>
        public bool OpenGoldChest(out GachaRollResult bestResult, out int totalShards, out RuneItem bonusRune)
        {
            if (SpendLocked(100)) { bestResult = null; totalShards = 0; bonusRune = null; return false; }
            bestResult = null;
            totalShards = 0;
            bonusRune = null;
            if (Data.Gems < GameBalance.GoldChestGemCost) return false;
            Data.Gems -= GameBalance.GoldChestGemCost;

            Data.GachaPity++;
            bool hitPity = false;
            if (Data.GachaPity >= GameBalance.GachaPityThreshold)
            {
                Data.GachaPity = 0;
                hitPity = true;
            }

            int stars = (hitPity || _rng.NextDouble() < 0.12) ? 5 : 4;
            bonusRune = GrantRandomRune(stars, _rng.Next(1, 4));
            int totalDia = _rng.Next(20, 41);
            totalShards = _rng.Next(8, 15);
            Data.Gems += totalDia;
            Data.Shards += totalShards;

            bestResult = new GachaRollResult
            {
                Slot = GearSlot.Weapon,
                Rarity = Math.Min(4, Math.Max(2, bonusRune.stars - 1)),
                EquippedNew = true,
                ShardsGained = totalShards,
                BonusGems = totalDia,
            };
            Save();
            RaiseChanged();
            return true;
        }

        public bool TryUpgradeTowerRelic(TowerRelicId id)
        {
            if (SpendLocked(100)) return false;
            int idx = (int)id;
            if (Data.TowerRelicLevels == null || idx < 0 || idx >= Data.TowerRelicLevels.Length) return false;
            int lv = Data.TowerRelicLevels[idx];
            if (lv >= GameBalance.TowerRelicMaxLevel) return false;
            TowerRelicDef def = GameBalance.GetTowerRelic(id);
            int cost = GameBalance.TowerRelicCost(id, lv);
            if (def.UsePurpleGem)
            {
                if (Data.Shards < cost) return false;
                Data.Shards -= cost;
            }
            else
            {
                if (Data.Gems < cost) return false;
                Data.Gems -= cost;
            }
            Data.TowerRelicLevels[idx] = lv + 1;
            Save();
            RaiseChanged();
            return true;
        }

        public bool TryBuyHealLives()
        {
            if (SpendLocked(100)) return false;
            if (Data.Gems < GameBalance.HealLivesGemCost) return false;
            if (Data.Lives >= GameBalance.MaxLives) return false;
            Data.Gems -= GameBalance.HealLivesGemCost;
            Data.Lives = Math.Min(GameBalance.MaxLives, Data.Lives + GameBalance.HealLivesAmount);
            Save();
            RaiseChanged();
            return true;
        }

        // ---------------- Huong dan tiep sau qua tan thu (GuideDirector) ----------------

        /// <summary>
        /// BAO VE TIEN: cac cho tieu Kim Cuong / Gem Tim bi khoa cho toi khi chuoi huong dan tuong ung toi buoc minStep
        /// (buoc 3 mo ruong tra tien, 4 cuong hoa Rune, 5 ghep Rune, 8 len cap Tuong, 100 = xong het). Tranh nguoi choi lo tay tieu het truoc luc duoc huong dan.
        /// </summary>
        bool SpendLocked(int minStep)
        {
            if (Data.GuideStep >= minStep) return false;
            if (LockedNotify != null) LockedNotify("Chưa mở: sẽ có hướng dẫn riêng ở Màn 2!");
            return true;
        }

        /// <summary>UI gan de hien thong bao khi bam vao thu con bi khoa.</summary>
        public Action<string> LockedNotify;
        public int GuideStep { get { return Data.GuideStep; } }

        public void SetGuideStep(int step)
        {
            Data.GuideStep = step;
            Save();
            RaiseChanged();
        }

        /// <summary>Dam bao du Kim Cuong / Gem Tim cho buoc huong dan hien tai (khong de nguoi choi ket).</summary>
        public bool GuideEnsureResources(int dia, int gem)
        {
            bool changed = false;
            if (Data.Gems < dia) { Data.Gems = dia; changed = true; }
            if (Data.Shards < gem) { Data.Shards = gem; changed = true; }
            if (changed) RaiseChanged();
            return changed;
        }

        /// <summary>Rương miễn phí ĐẦU TIÊN: tặng thêm 100 Kim Cương.</summary>
        public void GrantGuideChestBonus()
        {
            Data.Gems += 100;
            Save();
            RaiseChanged();
        }

        /// <summary>Tặng 2 Rune GIỐNG NHAU (cùng loại, cùng sao) để hướng dẫn cường hóa + ghép. Chỉ tặng 1 lần.</summary>
        public void GrantGuideRunes(out int idA, out int idB)
        {
            if (Data.RuneBag == null) Data.RuneBag = new List<RuneItem>();
            if (Data.GuideRuneA > 0 && Data.GuideRuneB > 0 && GetRuneById(Data.GuideRuneA) != null && GetRuneById(Data.GuideRuneB) != null)
            {
                idA = Data.GuideRuneA; idB = Data.GuideRuneB; return;
            }
            int rt = _rng.Next(GameBalance.RuneTypeCount);
            var a = new RuneItem { id = Data.NextRuneId++, type = rt, level = 1, stars = 3 };
            var b = new RuneItem { id = Data.NextRuneId++, type = rt, level = 1, stars = 3 };
            Data.RuneBag.Add(a);
            Data.RuneBag.Add(b);
            Data.GuideRuneA = a.id; Data.GuideRuneB = b.id;
            idA = a.id; idB = b.id;
            Save();
            RaiseChanged();
        }

        public bool IsAdChestClaimedToday()
        {
            return string.Equals(Data.LastAdChestDate, DateTime.Now.ToString("yyyy-MM-dd"), StringComparison.Ordinal);
        }

        /// <summary>Rương miễn phí: chỉ 1 lần / ngày. Gọi trước khi mở; trả false nếu hôm nay đã nhận.</summary>
        public bool TryConsumeAdChest()
        {
            if (IsAdChestClaimedToday()) return false;
            Data.LastAdChestDate = DateTime.Now.ToString("yyyy-MM-dd");
            Save();
            return true;
        }

        public bool IsDailyDealClaimedToday()
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            return string.Equals(Data.LastDailyDealDate, today, StringComparison.Ordinal);
        }

        public bool TryClaimDailyDeal()
        {
            if (IsDailyDealClaimedToday()) return false;
            Data.LastDailyDealDate = DateTime.Now.ToString("yyyy-MM-dd");
            Data.Gems += GameBalance.DailyFreeDia;
            Data.Shards += GameBalance.DailyFreePurpleGems;
            Save();
            RaiseChanged();
            return true;
        }

        public bool TryClaimStarterPack(out GachaRollResult gearRes, out RuneItem bonusRune)
        {
            gearRes = null;
            bonusRune = null;
            if (Data.StarterPackClaimed) return false;
            Data.StarterPackClaimed = true;
            Data.Gems += GameBalance.StarterPackDia;
            Data.Shards += GameBalance.StarterPackPurpleGems;
            int shards;
            OpenGachaChestBatch(true, true, 1, false, out gearRes, out shards, out bonusRune);
            if (bonusRune == null) bonusRune = GrantRandomRune(4, 3);
            Save();
            RaiseChanged();
            return true;
        }

        public void ClaimTestDiamondPack(int amount)
        {
            if (amount <= 0) return;
            Data.Gems += amount;
            Save();
            RaiseChanged();
        }

        // ---------------- Hero v3: 3 Skills x 3 Points = 9 Points (Hero Max Lv.9!) ----------------
        public bool TryUpgradeHeroSkill(HeroId h, int skillIndex)
        {
            if (!IsHeroUnlocked(h)) return false;
            if (skillIndex < 0 || skillIndex >= GameBalance.HeroSkillsPerHero) return false;
            if (GetAvailableSkillPoints(h) <= 0) return false;
            int flatIdx = (int)h * GameBalance.HeroSkillsPerHero + skillIndex;
            int curLv = Math.Max(0, Data.HeroSkillLevels[flatIdx]);
            if (curLv >= GameBalance.HeroSkillMaxLevel) return false;

            Data.HeroSkillLevels[flatIdx] = curLv + 1;
            if (skillIndex == 0 && curLv == 0 && h == SelectedHero)
                _heroSkillCharge = 1f; // Vua mo khoa Active Skill -> day cay chieu dung ngay!
            Save();
            RaiseChanged();
            return true;
        }

        public bool TryResetHeroSkills(HeroId h)
        {
            if (!IsHeroUnlocked(h)) return false;
            if (GetSpentSkillPoints(h) <= 0) return false;
            int bIdx = (int)h * GameBalance.HeroSkillsPerHero;
            for (int s = 0; s < GameBalance.HeroSkillsPerHero; s++)
                Data.HeroSkillLevels[bIdx + s] = 0;
            Save();
            RaiseChanged();
            return true;
        }

        public bool TryToggleEquipRune(HeroId h, int runeId, out bool equipped)
        {
            equipped = false;
            if (!IsHeroUnlocked(h)) { if (LockedNotify != null) LockedNotify("Hãy mở khóa tướng này trước khi gắn Rune!"); return false; }
            RuneItem r = GetRuneById(runeId);
            if (r == null) return false;

            int baseIdx = (int)h * GameBalance.HeroRuneSlotCount;
            // Neu dang gan tren tuong nay -> Thao ra
            for (int s = 0; s < GameBalance.HeroRuneSlotCount; s++)
            {
                if (Data.HeroRuneSlots[baseIdx + s] == runeId)
                {
                    Data.HeroRuneSlots[baseIdx + s] = 0;
                    equipped = false;
                    Save();
                    RaiseChanged();
                    return true;
                }
            }

            // Go khoi tuong khac neu dang deo
            for (int i = 0; i < Data.HeroRuneSlots.Length; i++)
            {
                if (Data.HeroRuneSlots[i] == runeId) Data.HeroRuneSlots[i] = 0;
            }

            // Tim o trong tren tuong h (neu full 4 o thi thay o 0)
            int targetSlot = 0;
            for (int s = 0; s < GameBalance.HeroRuneSlotCount; s++)
            {
                if (Data.HeroRuneSlots[baseIdx + s] == 0) { targetSlot = s; break; }
            }
            Data.HeroRuneSlots[baseIdx + targetSlot] = runeId;
            equipped = true;
            Save();
            RaiseChanged();
            return true;
        }

        /// <summary>Gan truc tiep 1 vien Rune vao dung o slotIdx (0..3) cua Hero h (dung khi bam vao o trong dang lac).</summary>
        public bool TryEquipRuneToSlot(HeroId h, int runeId, int slotIdx)
        {
            if (slotIdx < 0 || slotIdx >= GameBalance.HeroRuneSlotCount) return false;
            if (!IsHeroUnlocked(h)) { if (LockedNotify != null) LockedNotify("Hãy mở khóa tướng này trước khi gắn Rune!"); return false; }
            RuneItem r = GetRuneById(runeId);
            if (r == null) return false;

            for (int i = 0; i < Data.HeroRuneSlots.Length; i++)
            {
                if (Data.HeroRuneSlots[i] == runeId) Data.HeroRuneSlots[i] = 0;
            }

            int baseIdx = (int)h * GameBalance.HeroRuneSlotCount;
            Data.HeroRuneSlots[baseIdx + slotIdx] = runeId;
            Save();
            RaiseChanged();
            return true;
        }

        public bool TryEnhanceRune(int runeId, out bool succeeded, out int rateUsed)
        {
            if (SpendLocked(5)) { succeeded = false; rateUsed = 0; return false; }
            succeeded = false;
            rateUsed = 0;
            RuneItem r = GetRuneById(runeId);
            if (r == null || r.level >= GameBalance.RuneMaxLevel) return false;
            int diaCost = GameBalance.RuneEnhanceDiaCost(r.level);
            int gemCost = GameBalance.RuneEnhanceGemCost(r.level);
            if (Data.Gems < diaCost || Data.Shards < gemCost) return false;

            Data.Gems -= diaCost;
            Data.Shards -= gemCost;
            rateUsed = GameBalance.RuneEnhanceSuccessRate(r.level);
            if (_rng.Next(100) < rateUsed)
            {
                r.level++;
                succeeded = true;
            }
            Save();
            RaiseChanged();
            return true;
        }

        /// <summary>Tim 1 vien An Thach cung loai & cung so sao de Ghep (Merge), uu tien vien chua gan & cap thap hon.</summary>
        public RuneItem FindMergePartner(int runeId)
        {
            RuneItem main = GetRuneById(runeId);
            if (main == null || main.stars >= GameBalance.RuneMaxStars || Data.RuneBag == null) return null;

            RuneItem best = null;
            bool bestEquipped = true;
            for (int i = 0; i < Data.RuneBag.Count; i++)
            {
                RuneItem cand = Data.RuneBag[i];
                if (cand == null || cand.id == main.id) continue;
                if (cand.type != main.type || cand.stars != main.stars) continue;
                bool eq = FindRuneOwnerHeroIndex(cand.id) >= 0;
                if (best == null || (!eq && bestEquipped) || (eq == bestEquipped && cand.level < best.level))
                {
                    best = cand;
                    bestEquipped = eq;
                }
            }
            return best;
        }

        /// <summary>Ghep 2 An Thach cung Loai & cung Sao len Sao cao hon (3*->4*->5*->6*) — TON KIM CUONG + GEM TIM!</summary>
        public bool TryMergeRune(int runeId, out int newStars)
        {
            if (SpendLocked(6)) { newStars = 0; return false; }
            newStars = 0;
            RuneItem main = GetRuneById(runeId);
            if (main == null || main.stars >= GameBalance.RuneMaxStars) return false;
            RuneItem partner = FindMergePartner(runeId);
            if (partner == null) return false;

            int diaCost = GameBalance.RuneMergeDiaCost(main.stars);
            int gemCost = GameBalance.RuneMergeGemCost(main.stars);
            if (Data.Gems < diaCost || Data.Shards < gemCost) return false;

            Data.Gems -= diaCost;
            Data.Shards -= gemCost;

            // Go vien bi tieu thu khoi o tuong (neu dang gan) & xoa khoi tui
            for (int i = 0; i < Data.HeroRuneSlots.Length; i++)
            {
                if (Data.HeroRuneSlots[i] == partner.id) Data.HeroRuneSlots[i] = 0;
            }
            Data.RuneBag.Remove(partner);

            main.stars = Math.Min(GameBalance.RuneMaxStars, main.stars + 1);
            if (partner.level > main.level) main.level = partner.level;
            newStars = main.stars;

            Save();
            RaiseChanged();
            return true;
        }

        public bool TrySelectOrBuyHeroSkin(HeroId h, int skinIdx, out bool boughtNew)
        {
            boughtNew = false;
            int hi = (int)h;
            if (hi < 0 || hi >= GameBalance.HeroCount) return false;
            if (skinIdx < 0 || skinIdx >= GameBalance.HeroSkinsPerHero) return false;

            if (!IsHeroSkinOwned(h, skinIdx))
            {
                HeroSkinDef def = GameBalance.GetHeroSkinDef(h, skinIdx);
                if (SpendLocked(100)) return false;
                if (Data.Gems < def.PriceDia) return false;
                Data.Gems -= def.PriceDia;
                Data.HeroOwnedSkinMasks[hi] |= (1 << skinIdx);
                boughtNew = true;
            }
            Data.HeroSelectedSkins[hi] = skinIdx;
            Save();
            RaiseChanged();
            return true;
        }

        public int GetCurrentStoryStage()
        {
            if (Data.Chapter >= 5) return 9;
            return Math.Max(1, Math.Min(8, (Data.Chapter - 1) * 2 + Data.CurrentMap));
        }

        /// <summary>Nguoi choi mo bang TUONG: hoan thanh buoc 6 cua bai huong dan.</summary>
        public void NotifyHeroOpened()
        {
            if (Data.TutorialStep != 6) return;
            Data.TutorialStep = 7;
            Save();
            RaiseChanged();
        }

        /// <summary>Nguoi choi mo CUA HANG: hoan thanh buoc 7 cua bai huong dan (buoc 8 = nhan qua).</summary>
        public void NotifyShopOpened()
        {
            if (Data.TutorialStep != 7) return;
            Data.TutorialStep = 8;
            Save();
            RaiseChanged();
        }

        public bool CheckAndTriggerStory()
        {
            // Nguoi choi moi (Man 1, chua tung huong dan): bat dau bai huong dan 7 buoc
            if (Data.TutorialStep == 0 && Data.CurrentMap == 1)
            {
                Data.TutorialStep = 1;
                RaiseChanged();
            }
            int stage = GetCurrentStoryStage();
            if (stage <= Data.HighestStorySeen) return false;
            if (GameBalance.GetStoryBeat(stage) == null) return false;
            Publish(new StoryBeatReadyMessage(stage));
            return true;
        }

        public void ClaimStoryBeat(int stageId)
        {
            StoryBeat beat = GameBalance.GetStoryBeat(stageId);
            if (beat != null && stageId > Data.HighestStorySeen)
            {
                Data.HighestStorySeen = stageId;
                Data.Gems += beat.RewardGems;
                Data.Shards += beat.RewardShards;
            }
            if (Data.TutorialStep == 0) Data.TutorialStep = 1;
            Save();
            RaiseChanged();
        }

        public bool ClaimTutorialGift()
        {
            if (Data.TutorialStep != TutorialLastStep) return false;
            Data.Gems += GameBalance.TutorialRewardGems;
            Data.Shards += GameBalance.TutorialRewardShards;
            Data.TutorialStep = TutorialDone;
            Data.AllUnlocked = true;
            // Chuoi huong dan tiep (Ruong -> Rune -> Ky nang) KHONG bat dau ngay: GuideDirector tu bat khi QUA MAN 1 (mo Man 2), giong Dau Truong
            Save();
            RaiseChanged();
            return true;
        }

        public void SkipTutorial()
        {
            if (Data.TutorialStep >= TutorialDone) return;
            Data.TutorialStep = TutorialDone;
            // Bo qua huong dan KHONG mo het tinh nang: Tuong / Cua hang van chi mo tu Man 2, Nang cap mo cung luc voi huong dan
            if (Data.UnlockStage < 1) Data.UnlockStage = 1;
            Save();
            RaiseChanged();
        }

        public void ReplayTutorial()
        {
            Data.TutorialStep = 1;
            Data.GuideStep = 0;   // xem lai ca chuoi huong dan tiep (Co vat -> Ruong -> Rune -> Tuong)
            Save();
            RaiseChanged();
        }

        // ---------------- Offline ----------------
        public void CheckOffline()
        {
            if (PendingOffline != null) return;

            long now = NowUnix();
            long last = Data.LastOnlineUnix;
            Data.LastOnlineUnix = now;
            if (last <= 0) return;

            long raw = Math.Max(0L, now - last);
            long maxSec = (long)GameBalance.MaxOfflineSeconds(GetLevel(UpgradeId.MaxOfflineDuration));
            long eff = Math.Min(raw, maxSec);
            if (eff < GameBalance.MinOfflineSecondsToShow) return;

            // Thu nhap treo may tinh thuan theo luong quai giet trung binh cua Map/Wave hien tai (KHONG lien quan DPS!)
            BigInteger gps = GameBalance.EstimatedKillGoldPerSec(Data.CurrentMap, Data.CurrentWave, Data.Chapter, TotalGoldMult * ChapterGoldMult);
            double offMult = GameBalance.OfflineEfficiency * GameBalance.OfflineBonusMultiplier(GetLevel(UpgradeId.MaxOfflineDuration));
            BigInteger gold = NumberFormat.Mul(gps, offMult * eff);
            if (gold.Sign <= 0) return;

            PendingOffline = new OfflineResult { RawSeconds = raw, EffectiveSeconds = eff, Gold = gold };
            Publish(new OfflineRewardReadyMessage(PendingOffline));
        }

        public void ClaimOffline()
        {
            if (PendingOffline == null) return;
            AddEarnedGold(PendingOffline.Gold);
            PendingOffline = null;
            Save();
            RaiseChanged();
        }

        // ---------------- Save / Reset ----------------
        public void Save()
        {
            if (PendingOffline == null) Data.LastOnlineUnix = NowUnix();
            SaveService.Save(Data);
        }

        public void ResetAll()
        {
            SaveService.Delete();
            ArenaSystem.ResetAll();
            QuestSystem.ResetAll();
            Data = PlayerData.CreateNew();
            PendingOffline = null;
            Mode = GameMode.Idle;
            _bossBoardBackup = null;
            _warnSlots.Clear();
            ClearMonsters();
            ClearAllies();
            ResetCooldowns();
            ResetChapterMechanics();
            _adBoostLeft = 0f;
            _heroSkillCharge = 0.5f;
            _heroSkillBuffLeft = 0f;
            _waveSpawned = 0;
            _waveIntermission = 0.8f;
            _monsterTimer = 0.8f;
            _autoMergeTimer = 0f;
            Save();
            Publish(new GameResetMessage());
            RaiseChanged();
        }

        // ---------------- Noi bo ----------------
        BigInteger ApplyCrit(BigInteger dmg, float bonusChance = 0f)
        {
            bool ignored;
            return ApplyCrit(dmg, out ignored, bonusChance);
        }

        BigInteger ApplyCrit(BigInteger dmg, out bool isCrit, float bonusChance = 0f)
        {
            int critLv = GetMetaLevel(MetaUpgradeId.CritMastery);
            float chance = Math.Min(0.85f, GameBalance.CritChance(critLv) + HeroCritBonus + bonusChance);
            if (chance > 0f && _rng.NextDouble() < chance)
            {
                isCrit = true;
                BigInteger c = NumberFormat.Mul(dmg, GameBalance.CritDamageMult);
                return c < 1 ? BigInteger.One : c;
            }
            isCrit = false;
            return dmg;
        }

        void ResetCooldowns()
        {
            for (int i = 0; i < _cooldown.Length; i++) _cooldown[i] = 0.2f + 0.12f * i;
        }

        void SwapSlotStates(int a, int b)
        {
            float tc = _cooldown[a]; _cooldown[a] = _cooldown[b]; _cooldown[b] = tc;
            int tf = _freezeHits[a]; _freezeHits[a] = _freezeHits[b]; _freezeHits[b] = tf;
            float tfa = _freezeAutoTimer[a]; _freezeAutoTimer[a] = _freezeAutoTimer[b]; _freezeAutoTimer[b] = tfa;
            float ttb = _thawBoostTimer[a]; _thawBoostTimer[a] = _thawBoostTimer[b]; _thawBoostTimer[b] = ttb;
            float th = _slotHeat[a]; _slotHeat[a] = _slotHeat[b]; _slotHeat[b] = th;
            bool to = _slotOverheated[a]; _slotOverheated[a] = _slotOverheated[b]; _slotOverheated[b] = to;
        }

        int CollectEmptySlots()
        {
            int n = 0;
            for (int i = 0; i < Data.UnlockedSlots; i++)
            {
                if (Data.SlotTiers[i] == 0) _slotBuffer[n++] = i;
            }
            return n;
        }

        void Shuffle(List<int> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = _rng.Next(i + 1);
                int t = list[i];
                list[i] = list[j];
                list[j] = t;
            }
        }

        // ---------------- Ho so Tai khoan Nguoi choi (Profile + Cloud Save/Load) ----------------
        public string PlayerName { get { return string.IsNullOrWhiteSpace(Data.PlayerName) ? "CHỈ HUY" : Data.PlayerName; } }
        public int PlayerAvatarIndex { get { return Data.PlayerAvatarIndex; } }
        public string LastSaveTime { get { return Data.LastSaveTime ?? ""; } }

        public string PlayerId
        {
            get
            {
                if (string.IsNullOrEmpty(Data.PlayerId))
                {
                    Data.PlayerId = "PLR_" + _rng.Next(10000, 99999) + _rng.Next(10000, 99999);
                    Save();
                }
                return Data.PlayerId;
            }
        }

        public int OwnedHeroesCount
        {
            get
            {
                int c = 0;
                for (int i = 0; i < GameBalance.HeroCount; i++)
                    if (Data.HeroLevels[i] > 0) c++;
                return c;
            }
        }

        public string PlayerRankTitle
        {
            get
            {
                if (Data.HighestMapUnlocked >= 5 && Data.MapCleared) return "HUYỀN THOẠI";
                if (Data.HighestMapUnlocked >= 5) return "KIM CƯƠNG";
                if (Data.HighestMapUnlocked >= 4) return "BẠCH KIM";
                if (Data.HighestMapUnlocked >= 3) return "VÀNG";
                if (Data.HighestMapUnlocked >= 2) return "BẠC";
                return "ĐỒNG";
            }
        }

        public void SetPlayerName(string newName)
        {
            string clean = string.IsNullOrWhiteSpace(newName) ? "CHỈ HUY" : newName.Trim();
            if (clean.Length > 16) clean = clean.Substring(0, 16);
            if (Data.PlayerName == clean) return;
            Data.PlayerName = clean;
            Save();
            RaiseChanged();
        }

        public void SetPlayerAvatar(int index)
        {
            index = Math.Max(0, Math.Min(GameBalance.PlayerAvatarCount - 1, index));
            if (Data.PlayerAvatarIndex == index) return;
            Data.PlayerAvatarIndex = index;
            Save();
            RaiseChanged();
        }

        public void CyclePlayerAvatar()
        {
            Data.PlayerAvatarIndex = (Data.PlayerAvatarIndex + 1) % GameBalance.PlayerAvatarCount;
            Save();
            RaiseChanged();
        }

        public string SaveToCloudBackup()
        {
            Data.LastOnlineUnix = NowUnix();
            if (string.IsNullOrEmpty(Data.PlayerId))
                Data.PlayerId = "PLR_" + _rng.Next(10000, 99999) + _rng.Next(10000, 99999);
            SaveService.SaveCloudBackup(Data);
            RaiseChanged();
            return Data.LastSaveTime;
        }

        public bool LoadFromCloudBackup()
        {
            PlayerData loaded = SaveService.LoadCloudBackup();
            if (loaded == null) return false;
            return ApplyLoadedData(loaded);
        }

        /// <summary>JSON luu hien tai (de day len Firebase).</summary>
        public string ExportSaveJson()
        {
            Data.LastOnlineUnix = NowUnix();
            if (string.IsNullOrEmpty(Data.PlayerId))
                Data.PlayerId = "PLR_" + _rng.Next(10000, 99999) + _rng.Next(10000, 99999);
            Data.LastSaveTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            return Data.ToJson();
        }

        /// <summary>Ap dung ban luu tai tu Firebase (tra ve false neu JSON hong).</summary>
        public bool LoadFromJson(string json)
        {
            PlayerData loaded;
            try { loaded = PlayerData.FromJson(json); }
            catch (Exception) { return false; }
            return ApplyLoadedData(loaded);
        }

        bool ApplyLoadedData(PlayerData loaded)
        {
            if (loaded == null) return false;
            Data = loaded;
            Mode = GameMode.Idle;
            ClearMonsters();
            ClearAllies();
            ResetChapterMechanics();
            _waveSpawned = 0;
            _waveIntermission = 0.8f;
            _monsterTimer = 0.4f;
            Save();
            Publish(new MapChangedMessage(Data.CurrentMap, Data.Chapter));
            RaiseChanged();
            return true;
        }

        static void RaiseChanged()
        {
            Publish(new GameChangedMessage());
        }

        static long NowUnix()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }
    }
}
