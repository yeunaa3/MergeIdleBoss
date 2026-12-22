using System.IO;
using Core.UI;
using MergeBoss.Arena;
using MergeBoss.Core;
using MergeBoss.Data;
using MergeBoss.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using static MergeBoss.EditorTools.UIBuildKit;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// Sinh toan bo asset theo cau truc AOG:
    /// - Assets/Art/Sprites/...                 sprite PNG (pixel-art + khung UI mem)
    /// - Assets/Data/ArtConfig.asset            sprite dong theo tier/man/loai quai
    /// - Assets/Prefabs/*.prefab                prefab con (Slot, UpgradeRow, Monster, FxImage, FxText)
    /// - Assets/Resources/Gameplay/Arena.prefab dau truong (StageController tao/gan)
    /// - Assets/Resources/UI/*.prefab           HudScreen, OfflineRewardModal, BossSelectModal, BossResultModal, ToastActivity
    /// - Assets/Scenes/Main.unity               scene duy nhat: Canvas (ArenaRoot + 3 ngan UI), UIManager, StageController
    /// </summary>
    public static class MergeBossBuilder
    {
        /// <summary>Tang len khi doi layout/prefab de MergeBossAutoBuild tu build lai.</summary>
        public const int BuildVersion = 193;

        public const string ScenePath = "Assets/Scenes/Main.unity";
        const string SpriteRoot = "Assets/Art/Sprites";
        const string PartsRoot = "Assets/Prefabs";
        const string ResourcesRoot = "Assets/Resources/";
        const string ArenaPrefabPath = ResourcesRoot + StageController.ArenaKey + ".prefab";
        const string DataRoot = "Assets/Data";
        const string VersionPath = DataRoot + "/BuildVersion.txt";

        // Nen chien truong NGANG HD Pixel-Art 320x180 (Kingdom Rush / Empire Warriors terrain depth)
        const int FieldW = 320;
        const int FieldH = 180;

        sealed class SpriteSet
        {
            public Sprite Panel;       // khung bo tron mem
            public Sprite WoodFrame;       // khung Bang Go dinh tan dong + nen Giay Da (Empire Warriors)
            public Sprite ParchmentCard;   // the Giay Da co vien nau am
            public Sprite CreamCard;       // the kem sang (chu nau dam) cho tab/popup khong phai Dau Truong & Cua Hang
            public Sprite DarkWoodInset;   // khung Go tram khac chim
            public Sprite RibbonBanner;    // dai Ruy-bang do vien vang tieu de
            public Sprite BevelButton;     // nut 3D noi vien muc dam
            public Sprite CloseSeal;       // nut dong Con Dau Sap Do vien vang dong
            public Sprite CurrencyBar;     // thanh den khoi mong cho 2 o Kim cuong / Gem
            public Sprite GreenPlus;       // nut [+] vuong xanh la dau cong kem vang day
            public Sprite CircleMedallion; // khung tron vien vang dong cho Avatar Hero
            public Sprite CircleButton;    // nut tron 3D cho SKILL & AUTO
            public Sprite PillTrack;       // thanh con nhong bo tron hoan hao cho Spawn & Merge
            public Sprite[] PlayerAvatars; // 4 Avatar tai khoan player hinh tron
            public Sprite Grass;
            public Sprite Stone;
            public Sprite Battlefield;
            public Sprite Map2Ground;
            public Sprite Map2CampFloor;
            public Sprite Map2Battlefield;
            public Sprite[] DefenseBattlefields;
            public Sprite[] DefenseBackgrounds;
            public Sprite[] DefenseBoardFloors;
            public Sprite[] SiegeBattlefields;
            public Sprite[] SiegeBackgrounds;
            public Sprite[] SiegeBoardFloors;
            public Sprite Shadow;
            public Sprite Lock;
            public Sprite Coin;
            public Sprite Hero;
            public Sprite[] Heroes;
            public Sprite[] HeroFrames;
            public Sprite[] HeroAvatars;
            public Sprite[] HeroCircleAvatars;
            public Sprite SkillZoneKnight;
            public Sprite SkillZoneFrost;
            public Sprite SkillZoneBeamGround;
            public Sprite SkillBeamColumn;
            public Sprite SkillZoneShadowRage;
            public Sprite SkillTargetReticle;
            public Sprite StartScreenBg;
            public Sprite StartTitleCrest;
            public Sprite Gem;
            public Sprite Shard;
            public Sprite Chest;
            public Sprite Hand;
            public Sprite HighlightFrame;
            public Sprite SlotPadOpen;
            public Sprite SlotPadLocked;
            public Sprite[] MapSprites;
            public Sprite[] MapPadsOpen;
            public Sprite[] MapPadsLocked;
            public Sprite IconUpdate;
            public Sprite IconHero;
            public Sprite IconShop;
            public Sprite IconSettings;
            public Sprite IconHeart;
            public Sprite IconSkull;
            public Sprite IconPurpleGem;
            public Sprite IconCrown;
            public Sprite IconTrophy;
            public Sprite IconQuest;
            public Sprite IconStatSword;
            public Sprite IconStatSpeed;
            public Sprite IconStatTarget;
            public Sprite IconStatShield;
            public Sprite RangeCircle;
            public Sprite ChestWood;
            public Sprite ChestSilver;
            public Sprite ChestRoyal;
            public Sprite ChestGold;
            public Sprite[] ChestOpen;   // ban MO cua 4 ruong: Go, Bac, Vang, Hoang Kim
            public Sprite[] Relics;
            public Sprite PotionGreen;
            public Sprite GiftBox;
            public Sprite LockPad;
            public Sprite[] Runes;
            public Sprite[] HeroTabs;
            public Sprite Projectile;
            public Sprite Arrow;
            public Sprite Boulder;
            public Sprite Fireball;
            public Sprite IceBolt;
            public Sprite Ring;
            public Sprite Slash;
            public Sprite[] Towers;
            public Sprite[] TowerBases;
            public Sprite[] TowerFrames;
            public Sprite[] TowerBackFrames;
            public bool[] TowerSplitFlags;
            public Sprite[] MonstersFront;
            public Sprite[] MonstersBack;
            public Sprite[] SkillIcons;
            public Sprite IconGear;
            public Sprite IconAd;
            public Sprite IconArena;
            public Sprite ArenaBg;
            public Sprite[] TransSky;
            public Sprite[] TransHills;
            public Sprite[] TransTrees;
            public Sprite[] TransRoad;
            public Sprite[] TransClouds;
            public Sprite[] TransProps;
            public Sprite[] TransFar;
            public Sprite TransSign;
            public Sprite TransParticle;
            public Sprite RevealRays;
            public Sprite RevealSparkle;
            public Sprite[] MonstersFrontWalkB;
            public Sprite[] MonstersBackWalkB;
            public Sprite[] MonstersWindup;
            public Sprite[] MonstersPunch;
            public Sprite[] MapBossesFront;
            public Sprite[] MapBossesBack;
            public Sprite[] MapBossFramesFront;
            public Sprite[] MapBossFramesBack;
            public Sprite[] Barracks;
            public Sprite[] Soldiers;
            public Sprite[] Bosses;
        }

        public static bool IsUpToDate()
        {
            if (!File.Exists(ScenePath) || !File.Exists(VersionPath)) return false;
            return File.ReadAllText(VersionPath).Trim() == BuildVersion.ToString();
        }

        [MenuItem("Merge Idle Boss/Build Prototype (Sprites + Prefabs + Scene)")]
        public static void BuildAll()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MergeBoss] Dung Play truoc khi build.");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            ArtGenerator.ClearCache();
            TowerIsoArt.ClearCache();
            MapPixelArt.ClearCache();
            MonsterIsoArt.ClearCache();
            StartArtV2.ClearCache();
            ArenaArt.ClearCache();
            TransitionArt.ClearCache();
            BossIsoArt.ClearCache();
            SkillAndStartArt.ClearCache();
            HeroIsoArt.ClearCache();
            UIStyleArt.ClearCache();
            CleanUnusedLegacySprites();
            EnsureFantasyFonts();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // scene tam de dung prefab

            SpriteSet s = ExportSprites();
            PanelSprite = s.Panel;
            WoodFrameSprite = s.WoodFrame;
            ParchmentCardSprite = s.ParchmentCard;
            CreamCardSprite = s.CreamCard;
            DarkWoodInsetSprite = s.DarkWoodInset;
            RibbonBannerSprite = s.RibbonBanner;
            BevelButtonSprite = s.BevelButton;
            CloseSealSprite = s.CloseSeal;
            CurrencyBarSprite = s.CurrencyBar;
            GreenPlusSprite = s.GreenPlus;
            ArtConfig art = BuildArtConfig(s);

            GameObject slot = SavePrefab(BuildSlot(s), PartsRoot + "/Slot.prefab");
            GameObject row = SavePrefab(BuildUpgradeRow(s.Coin), PartsRoot + "/UpgradeRow.prefab");
            GameObject monster = SavePrefab(BuildMonster(s), PartsRoot + "/Monster.prefab");
            GameObject fxImage = SavePrefab(BuildFxImage(), PartsRoot + "/FxImage.prefab");
            GameObject fxText = SavePrefab(BuildFxText(), PartsRoot + "/FxText.prefab");

            SavePrefab(BuildArena(s, art, slot, monster, fxImage, fxText), ArenaPrefabPath);
            SavePrefab(BuildHud(s, art, row), ResourcesRoot + HudScreen.ResourceKey + ".prefab");
            SavePrefab(BuildOfflineModal(s), ResourcesRoot + OfflineRewardModal.ResourceKey + ".prefab");
            SavePrefab(BuildBossResultModal(s, art), ResourcesRoot + BossResultModal.ResourceKey + ".prefab");
            SavePrefab(BuildSettingsModal(s), ResourcesRoot + SettingsModal.ResourceKey + ".prefab");
            SavePrefab(BuildQuestModal(s), ResourcesRoot + QuestModal.ResourceKey + ".prefab");
            SavePrefab(BuildHeroModal(s, art), ResourcesRoot + HeroModal.ResourceKey + ".prefab");
            SavePrefab(BuildShopModal(s, art), ResourcesRoot + ShopModal.ResourceKey + ".prefab");
            SavePrefab(BuildProfileModal(s, art), ResourcesRoot + ProfileModal.ResourceKey + ".prefab");
            SavePrefab(BuildArenaModal(s, art), ResourcesRoot + ArenaModal.ResourceKey + ".prefab");
            SavePrefab(BuildArenaBattleModal(s, art), ResourcesRoot + ArenaBattleModal.ResourceKey + ".prefab");
            SavePrefab(BuildToast(), ResourcesRoot + ToastActivity.ResourceKey + ".prefab");
            AssetDatabase.SaveAssets();

            if (!BuildScene()) return;

            // Am thanh 8-bit sinh bang code (Resources/Audio/Sfx + Music) cho toi khi co file am thanh that
            SoundGenerator.GenerateAll();

            File.WriteAllText(Path.GetFullPath(VersionPath), BuildVersion.ToString());
            AssetDatabase.ImportAsset(VersionPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[MergeBoss] Build xong (v" + BuildVersion + "): sprite + prefab + scene " + ScenePath + ". Bam Merge Idle Boss > Play Prototype.");
        }

        /// <summary>Don sach toan bo anh PNG cu khong con dung nua (Barracks, Board, Soldiers, Tower_01..12 cu...).</summary>
        static void CleanUnusedLegacySprites()
        {
            string[] oldFolders =
            {
                SpriteRoot + "/Barracks",
                SpriteRoot + "/Board",
                SpriteRoot + "/Soldiers",
            };
            for (int i = 0; i < oldFolders.Length; i++)
            {
                if (AssetDatabase.IsValidFolder(oldFolders[i]))
                    AssetDatabase.DeleteAsset(oldFolders[i]);
            }
            for (int t = 1; t <= 12; t++)
            {
                string p = SpriteRoot + "/Towers/Tower_" + t.ToString("00") + ".png";
                if (File.Exists(Path.GetFullPath(p))) AssetDatabase.DeleteAsset(p);
            }
            // Xoa sach 45 anh Boss cu (Boss_01..45.png) va anh Boss 1-frame / Hero 1-frame cu!
            for (int b = 1; b <= 45; b++)
            {
                string p = SpriteRoot + "/Bosses/Boss_" + b.ToString("00") + ".png";
                if (File.Exists(Path.GetFullPath(p))) AssetDatabase.DeleteAsset(p);
            }
            for (int b = 1; b <= 5; b++)
            {
                string pf = SpriteRoot + "/Bosses/MapBoss_0" + b + "_F.png";
                string pb = SpriteRoot + "/Bosses/MapBoss_0" + b + "_B.png";
                if (File.Exists(Path.GetFullPath(pf))) AssetDatabase.DeleteAsset(pf);
                if (File.Exists(Path.GetFullPath(pb))) AssetDatabase.DeleteAsset(pb);
            }
            for (int h = 0; h < 4; h++)
            {
                string ph = SpriteRoot + "/UI/Hero_" + h + ".png";
                if (File.Exists(Path.GetFullPath(ph))) AssetDatabase.DeleteAsset(ph);
            }
            string[] oldFiles =
            {
                SpriteRoot + "/UI/HeroCommander.png",
                SpriteRoot + "/UI/Shard.png",
                // Xoa font Serif cu (chuyen sang font Sans-Serif gon sac Trebuchet MS giong anh mau!)
                "Assets/Art/Fonts/FantasyTitle.ttf",
                "Assets/Art/Fonts/FantasyBody.ttf",
                // Xoa sach 3 Prefab UI cu khong con dung (Boss phu, Prestige/META reset, Story cu!)
                ResourcesRoot + "UI/BossSelectModal.prefab",
                ResourcesRoot + "UI/PrestigeModal.prefab",
                ResourcesRoot + "UI/StoryModal.prefab",
            };
            for (int i = 0; i < oldFiles.Length; i++)
            {
                if (File.Exists(Path.GetFullPath(oldFiles[i]))) AssetDatabase.DeleteAsset(oldFiles[i]);
            }
        }

        /// <summary>Cai dat bo font vao Assets/Art/Fonts/. Dung Be Vietnam Pro (OFL, DU dau tieng Viet nen WebGL khong mat chu). Trebuchet MS thieu cac chu Viet (a. e. o. u. ...) — Editor tren Windows tu lay font he thong de vá nen khong thay loi, con WebGL thi mat.</summary>
        static void EnsureFantasyFonts()
        {
            const string fontFolder = "Assets/Art/Fonts";
            EnsureFolder(fontFolder);
            const string vnPath = fontFolder + "/BeVietnamPro-Bold.ttf";
            if (File.Exists(Path.GetFullPath(vnPath))) AssetDatabase.ImportAsset(vnPath, ImportAssetOptions.ForceSynchronousImport);
            Font vn = AssetDatabase.LoadAssetAtPath<Font>(vnPath);
            Font boldF = vn
                ?? ImportOsFont(@"C:\Windows\Fonts\arialbd.ttf", fontFolder + "/GameFontBold.ttf")
                ?? ImportOsFont(@"C:\Windows\Fonts\segoeuib.ttf", fontFolder + "/GameFontBold.ttf");
            Font regF = vn
                ?? ImportOsFont(@"C:\Windows\Fonts\arialbd.ttf", fontFolder + "/GameFontUI.ttf")
                ?? ImportOsFont(@"C:\Windows\Fonts\segoeuib.ttf", fontFolder + "/GameFontUI.ttf");
            if (regF != null) UIBuildKit.Font = regF;
            if (boldF != null) UIBuildKit.TitleFont = boldF;
        }

        static Font ImportOsFont(string osPath, string assetPath)
        {
            if (!File.Exists(osPath)) return null;
            string dest = Path.GetFullPath(assetPath);
            if (!File.Exists(dest))
            {
                File.Copy(osPath, dest, true);
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            }
            return AssetDatabase.LoadAssetAtPath<Font>(assetPath);
        }

        // =====================================================================
        // Sprite
        // =====================================================================
        static SpriteSet ExportSprites()
        {
            var set = new SpriteSet();
            // Khung UI: bo tron mem + Bo Bang Go & Giay Da 9-slice (Empire Warriors / Kingdom Rush!)
            set.Panel = Export(ArtGenerator.SoftPanel(), SpriteRoot + "/UI/Panel.png", new Vector4(24f, 24f, 24f, 24f), FilterMode.Bilinear, 100f);
            set.WoodFrame = Export(UIStyleArt.WoodFramePanel(), SpriteRoot + "/UI/WoodFrame.png", new Vector4(28f, 28f, 28f, 28f), FilterMode.Bilinear, 100f);
            set.ParchmentCard = Export(UIStyleArt.ParchmentCard(), SpriteRoot + "/UI/ParchmentCard.png", new Vector4(16f, 16f, 16f, 16f), FilterMode.Bilinear, 100f);
            set.CreamCard = Export(UIStyleArt.CreamCard(), SpriteRoot + "/UI/CreamCard.png", new Vector4(16f, 16f, 16f, 16f), FilterMode.Bilinear, 100f);
            set.DarkWoodInset = Export(UIStyleArt.DarkWoodInset(), SpriteRoot + "/UI/DarkWoodInset.png", new Vector4(16f, 16f, 16f, 16f), FilterMode.Bilinear, 100f);
            set.RibbonBanner = Export(UIStyleArt.RibbonBanner(), SpriteRoot + "/UI/RibbonBanner.png", new Vector4(48f, 14f, 48f, 14f), FilterMode.Bilinear, 100f);
            set.BevelButton = Export(UIStyleArt.BevelButton(), SpriteRoot + "/UI/BevelButton.png", new Vector4(16f, 16f, 16f, 16f), FilterMode.Bilinear, 100f);
            set.CloseSeal = Export(UIStyleArt.CloseSealButton(), SpriteRoot + "/UI/CloseSeal.png", Vector4.zero, FilterMode.Bilinear, 100f);
            set.CurrencyBar = Export(UIStyleArt.CurrencyBar(), SpriteRoot + "/UI/CurrencyBar.png", new Vector4(14f, 12f, 14f, 12f), FilterMode.Bilinear, 100f);
            set.GreenPlus = Export(UIStyleArt.GreenPlusSquare(), SpriteRoot + "/UI/GreenPlus.png", Vector4.zero, FilterMode.Point, 100f);
            set.CircleMedallion = Export(UIStyleArt.CircleMedallion(), SpriteRoot + "/UI/CircleMedallion.png", Vector4.zero, FilterMode.Point, 100f);
            set.CircleButton = Export(UIStyleArt.CircleButton(), SpriteRoot + "/UI/CircleButton.png", Vector4.zero, FilterMode.Point, 100f);
            set.PillTrack = Export(UIStyleArt.PillTrack(), SpriteRoot + "/UI/PillTrack.png", new Vector4(18f, 10f, 18f, 10f), FilterMode.Bilinear, 100f);
            set.PlayerAvatars = new Sprite[4];
            for (int pa = 0; pa < 4; pa++)
                set.PlayerAvatars[pa] = Export(UIStyleArt.PlayerAvatar(pa), SpriteRoot + "/UI/PlayerAvatar_" + pa + ".png", Vector4.zero, FilterMode.Bilinear, 100f);
            set.Coin = Export(UIStyleArt.RoyalGoldCoin(), SpriteRoot + "/UI/Coin.png", Vector4.zero);
            set.Lock = Export(ArtGenerator.Lock(), SpriteRoot + "/UI/Lock.png", Vector4.zero);
            // 4 Tuong Ultra-HD 64x64 x 16 frame (0..3 Idle, 4..7 Walk, 8..11 Attack, 12..15 Skill) + 4 Avatar can mat
            set.Heroes = new Sprite[HeroIsoArt.HeroCount];
            set.HeroFrames = new Sprite[HeroIsoArt.HeroCount * HeroIsoArt.FrameCount];
            set.HeroAvatars = new Sprite[HeroIsoArt.HeroCount];
            set.HeroCircleAvatars = new Sprite[HeroIsoArt.HeroCount];
            for (int h = 0; h < HeroIsoArt.HeroCount; h++)
            {
                for (int f = 0; f < HeroIsoArt.FrameCount; f++)
                {
                    Sprite hs = Export(
                        HeroIsoArt.GenerateHeroFrame(h, f),
                        SpriteRoot + "/UI/Hero_" + h + "_F" + f + ".png",
                        Vector4.zero);
                    set.HeroFrames[h * HeroIsoArt.FrameCount + f] = hs;
                    if (f == 0) set.Heroes[h] = hs;
                }
                set.HeroAvatars[h] = Export(
                    HeroIsoArt.GenerateHeroAvatar(h, false),
                    SpriteRoot + "/UI/HeroAvatar_" + h + ".png",
                    Vector4.zero);
                set.HeroCircleAvatars[h] = Export(
                    HeroIsoArt.GenerateHeroAvatar(h, true),
                    SpriteRoot + "/UI/HeroCircleAvatar_" + h + ".png",
                    Vector4.zero);
            }
            // Hero Active Skill AoE FX + Full-Screen Start Screen Art (v67)
            set.SkillZoneKnight = Export(SkillAndStartArt.SkillZoneKnight(), SpriteRoot + "/FX/SkillZoneKnight.png", Vector4.zero);
            set.SkillZoneFrost = Export(SkillAndStartArt.SkillZoneFrost(), SpriteRoot + "/FX/SkillZoneFrost.png", Vector4.zero);
            set.SkillZoneBeamGround = Export(SkillAndStartArt.SkillZoneBeamGround(), SpriteRoot + "/FX/SkillZoneBeamGround.png", Vector4.zero);
            set.SkillBeamColumn = Export(SkillAndStartArt.SkillBeamColumn(), SpriteRoot + "/FX/SkillBeamColumn.png", Vector4.zero);
            set.SkillZoneShadowRage = Export(SkillAndStartArt.SkillZoneShadowRage(), SpriteRoot + "/FX/SkillZoneShadowRage.png", Vector4.zero);
            set.SkillTargetReticle = Export(SkillAndStartArt.SkillTargetReticle(), SpriteRoot + "/FX/SkillTargetReticle.png", Vector4.zero);
            set.StartScreenBg = Export(StartArtV2.Backdrop(), SpriteRoot + "/UI/StartScreenBg.png", Vector4.zero);
            set.StartTitleCrest = Export(StartArtV2.LogoSwords(), SpriteRoot + "/UI/StartTitleCrest.png", Vector4.zero);
            set.Hero = set.Heroes[0];
            set.Gem = Export(ArtGenerator.Gem(), SpriteRoot + "/UI/Gem.png", Vector4.zero);
            set.Chest = Export(ArtGenerator.Chest(), SpriteRoot + "/UI/Chest.png", Vector4.zero);
            set.Hand = Export(ArtGenerator.TutorialHand(), SpriteRoot + "/UI/TutorialHand.png", Vector4.zero);
            set.HighlightFrame = Export(ArtGenerator.HighlightFrame(), SpriteRoot + "/UI/HighlightFrame.png", new Vector4(6f, 6f, 6f, 6f), FilterMode.Point, 100f);

            // 5 Ban Do Full-Screen (640x360) + 5 Bo Bai Dat + Bo Icon Nen Den (Empire Warriors Style)
            set.MapSprites = new Sprite[GameBalance.TotalMaps];
            set.MapPadsOpen = new Sprite[GameBalance.TotalMaps];
            set.MapPadsLocked = new Sprite[GameBalance.TotalMaps];
            for (int m = 1; m <= GameBalance.TotalMaps; m++)
            {
                set.MapSprites[m - 1] = Export(MapPixelArt.GenerateMap(m), SpriteRoot + "/Maps/Map_0" + m + ".png", Vector4.zero);
                set.MapPadsOpen[m - 1] = Export(MapPixelArt.SlotPadForMap(m, true), SpriteRoot + "/Maps/Pad_0" + m + "_Open.png", Vector4.zero);
                set.MapPadsLocked[m - 1] = Export(MapPixelArt.SlotPadForMap(m, false), SpriteRoot + "/Maps/Pad_0" + m + "_Locked.png", Vector4.zero);
            }
            set.SlotPadOpen = set.MapPadsOpen[0];
            set.SlotPadLocked = set.MapPadsLocked[0];
            set.IconUpdate = Export(MapPixelArt.IconUpdateHammer(), SpriteRoot + "/UI/IconUpdate.png", Vector4.zero);
            set.IconHero = Export(MapPixelArt.IconHeroHelmet(), SpriteRoot + "/UI/IconHero.png", Vector4.zero);
            set.IconShop = Export(MapPixelArt.IconShopStall(), SpriteRoot + "/UI/IconShop.png", Vector4.zero);
            set.IconSettings = Export(MapPixelArt.IconSettingsGear(), SpriteRoot + "/UI/IconSettings.png", Vector4.zero);
            set.IconHeart = Export(MapPixelArt.IconHeart(), SpriteRoot + "/UI/IconHeart.png", Vector4.zero);
            set.IconSkull = Export(MapPixelArt.IconSkull(), SpriteRoot + "/UI/IconSkull.png", Vector4.zero);
            set.IconPurpleGem = Export(UIStyleArt.PurpleCrystalGem(), SpriteRoot + "/UI/IconPurpleGem.png", Vector4.zero);
            set.Shard = set.IconPurpleGem;
            set.IconCrown = Export(MapPixelArt.IconCrown(), SpriteRoot + "/UI/IconCrown.png", Vector4.zero);
            set.IconStatSword = Export(UIStyleArt.StatIconSword(), SpriteRoot + "/UI/IconStatSword.png", Vector4.zero);
            set.IconStatSpeed = Export(UIStyleArt.StatIconSpeed(), SpriteRoot + "/UI/IconStatSpeed.png", Vector4.zero);
            set.IconStatTarget = Export(UIStyleArt.StatIconTarget(), SpriteRoot + "/UI/IconStatTarget.png", Vector4.zero);
            set.IconStatShield = Export(UIStyleArt.StatIconShield(), SpriteRoot + "/UI/IconStatShield.png", Vector4.zero);
            set.RangeCircle = Export(UIStyleArt.RangeCircleRing(), SpriteRoot + "/UI/RangeCircle.png", Vector4.zero, FilterMode.Bilinear, 100f);

            // Canh mo ruong (tia sang xoay + sao lap lanh) va canh chuyen man "hanh trinh" (5 chu de)
            // Icon HUD ve bang code: banh rang cai dat, icon quang cao, 4 icon ky nang tuong
            set.IconGear = Export(TransitionArt.Half(UIStyleArt.IconGear()), SpriteRoot + "/UI/IconGear.png", Vector4.zero, FilterMode.Point, 100f);
            set.IconAd = Export(TransitionArt.Half(UIStyleArt.IconAd()), SpriteRoot + "/UI/IconAd.png", Vector4.zero, FilterMode.Point, 100f);
            set.IconArena = Export(ArenaArt.Icon(), SpriteRoot + "/UI/IconArena.png", Vector4.zero, FilterMode.Point, 100f);
            set.IconTrophy = Export(ArenaArt.IconTrophy(), SpriteRoot + "/UI/IconTrophy.png", Vector4.zero, FilterMode.Point, 100f);
            set.IconQuest = Export(ArenaArt.IconQuest(), SpriteRoot + "/UI/IconQuest.png", Vector4.zero, FilterMode.Point, 100f);
            set.ArenaBg = Export(ArenaArt.Backdrop(), SpriteRoot + "/UI/ArenaBg.png", Vector4.zero, FilterMode.Point, 100f);
            set.SkillIcons = new Sprite[4];
            for (int sk = 0; sk < 4; sk++)
                set.SkillIcons[sk] = Export(TransitionArt.Half(UIStyleArt.SkillIcon(sk)), SpriteRoot + "/UI/SkillIcon_" + sk + ".png", Vector4.zero, FilterMode.Point, 100f);   // do phan giai thap (pixel to) nhu icon cu
            set.RevealRays = Export(TransitionArt.Rays(), SpriteRoot + "/UI/RevealRays.png", Vector4.zero, FilterMode.Bilinear, 100f);
            set.RevealSparkle = Export(TransitionArt.Sparkle(), SpriteRoot + "/UI/RevealSparkle.png", Vector4.zero, FilterMode.Bilinear, 100f);
            set.TransSky = new Sprite[GameBalance.TotalMaps];
            set.TransHills = new Sprite[GameBalance.TotalMaps];
            set.TransTrees = new Sprite[GameBalance.TotalMaps];
            set.TransRoad = new Sprite[GameBalance.TotalMaps];
            set.TransClouds = new Sprite[GameBalance.TotalMaps];
            set.TransProps = new Sprite[GameBalance.TotalMaps];
            set.TransFar = new Sprite[GameBalance.TotalMaps];
            set.TransSign = Export(TransitionArt.Half(TransitionArt.Sign()), SpriteRoot + "/Transition/Sign.png", Vector4.zero, FilterMode.Point, 100f);
            set.TransParticle = Export(TransitionArt.Particle(), SpriteRoot + "/Transition/Particle.png", Vector4.zero, FilterMode.Bilinear, 100f);
            for (int tm = 1; tm <= GameBalance.TotalMaps; tm++)
            {
                string tn = SpriteRoot + "/Transition/" + tm.ToString("00");
                int th = tm <= 5 ? 1 : (tm <= 10 ? 3 : (tm <= 15 ? 2 : 5));   // map co (1..5): canh CO (chu de 1); map bang (6..10): canh TUYET (chu de 3); map sa mac (11..15): canh dong vang (chu de 2)
                set.TransSky[tm - 1] = Export(TransitionArt.Sky(th), tn + "_Sky.png", Vector4.zero, FilterMode.Bilinear, 100f);
                set.TransHills[tm - 1] = ExportTile(TransitionArt.Half(TransitionArt.Hills(th)), tn + "_Hills.png");
                set.TransTrees[tm - 1] = ExportTile(TransitionArt.Half(TransitionArt.Trees(th)), tn + "_Trees.png");
                set.TransRoad[tm - 1] = ExportTile(TransitionArt.Half(TransitionArt.Road(th)), tn + "_Road.png");
                set.TransClouds[tm - 1] = ExportTile(TransitionArt.Half(TransitionArt.Clouds(th)), tn + "_Clouds.png");
                set.TransProps[tm - 1] = ExportTile(TransitionArt.Half(TransitionArt.Props(th)), tn + "_Props.png");
                set.TransFar[tm - 1] = Export(TransitionArt.Half(TransitionArt.Far(th)), tn + "_Far.png", Vector4.zero, FilterMode.Point, 100f);
            }
            set.ChestWood = Export(ChestArt.Closed(0), SpriteRoot + "/UI/ChestWood.png", Vector4.zero);
            set.ChestSilver = Export(ChestArt.Closed(1), SpriteRoot + "/UI/ChestSilver.png", Vector4.zero);
            set.ChestGold = Export(ChestArt.Closed(2), SpriteRoot + "/UI/ChestGold.png", Vector4.zero);
            set.ChestRoyal = Export(ChestArt.Closed(3), SpriteRoot + "/UI/ChestRoyal.png", Vector4.zero);
            set.ChestOpen = new Sprite[ChestArt.TierCount];
            for (int ci = 0; ci < ChestArt.TierCount; ci++)
                set.ChestOpen[ci] = Export(ChestArt.Open(ci), SpriteRoot + "/UI/ChestOpen_" + ci + ".png", Vector4.zero);
            set.Relics = new Sprite[6];
            for (int r = 0; r < 6; r++)
                set.Relics[r] = Export(UIStyleArt.RelicIcon(r), SpriteRoot + "/UI/Relic_" + r + ".png", Vector4.zero);
            set.PotionGreen = Export(UIStyleArt.PotionGreenIcon(), SpriteRoot + "/UI/PotionGreen.png", Vector4.zero);
            set.GiftBox = Export(UIStyleArt.GiftBoxIcon(), SpriteRoot + "/UI/GiftBox.png", Vector4.zero);
            set.LockPad = Export(UIStyleArt.LockPadIcon(), SpriteRoot + "/UI/LockPad.png", Vector4.zero);
            set.Runes = new Sprite[6];
            for (int r = 0; r < 6; r++)
                set.Runes[r] = Export(UIStyleArt.RunePentagonIcon(r), SpriteRoot + "/UI/Rune_" + r + ".png", Vector4.zero);
            set.HeroTabs = new Sprite[4];
            for (int t = 0; t < 4; t++)
                set.HeroTabs[t] = Export(UIStyleArt.HeroTabIcon(t), SpriteRoot + "/UI/HeroTab_" + t + ".png", Vector4.zero);

            // Dung chung 5 Map Full-Screen moi thay cho cac nen Board cu (khong xuat rac vao Board/ nua!)
            set.DefenseBattlefields = new[] { set.MapSprites[0], set.MapSprites[1], set.MapSprites[2], set.MapSprites[3] };
            set.DefenseBackgrounds = set.DefenseBattlefields;
            set.DefenseBoardFloors = set.DefenseBattlefields;
            set.SiegeBattlefields = set.DefenseBattlefields;
            set.SiegeBackgrounds = set.DefenseBattlefields;
            set.SiegeBoardFloors = set.DefenseBattlefields;
            set.Grass = set.MapSprites[0];
            set.Stone = set.MapSprites[0];
            set.Battlefield = set.MapSprites[0];
            set.Map2Ground = set.MapSprites[1];
            set.Map2CampFloor = set.MapSprites[1];
            set.Map2Battlefield = set.MapSprites[1];

            set.Shadow = Export(ArtGenerator.Shadow(), SpriteRoot + "/Bosses/Shadow.png", Vector4.zero);
            set.Projectile = Export(ArtGenerator.Projectile(), SpriteRoot + "/Projectiles/Projectile.png", Vector4.zero);
            set.Arrow = Export(ArtGenerator.ArrowProjectile(), SpriteRoot + "/Projectiles/Arrow.png", Vector4.zero);
            set.Boulder = Export(ArtGenerator.BoulderProjectile(), SpriteRoot + "/Projectiles/Boulder.png", Vector4.zero);
            set.Fireball = Export(ArtGenerator.FireballProjectile(), SpriteRoot + "/Projectiles/Fireball.png", Vector4.zero);
            set.IceBolt = Export(ArtGenerator.IceBoltProjectile(), SpriteRoot + "/Projectiles/IceBolt.png", Vector4.zero);
            set.Ring = Export(ArtGenerator.ShockwaveRing(), SpriteRoot + "/Projectiles/Ring.png", Vector4.zero);
            set.Slash = Export(ArtGenerator.SlashArc(), SpriteRoot + "/Projectiles/Slash.png", Vector4.zero);

            set.Towers = new Sprite[GameBalance.MaxTier];
            set.TowerBases = new Sprite[GameBalance.MaxTier];
            set.TowerFrames = new Sprite[GameBalance.MaxTier * TowerIsoArt.FrameCount];
            set.TowerBackFrames = new Sprite[GameBalance.MaxTier * TowerIsoArt.FrameCount];
            set.TowerSplitFlags = new bool[GameBalance.MaxTier];
            for (int t = 1; t <= GameBalance.MaxTier; t++)
            {
                bool split = TowerIsoArt.IsSplitTower(t);
                set.TowerSplitFlags[t - 1] = split;
                // Anh ghep day du (De + Dau) dung cho Ghost keo-tha & Preview
                set.Towers[t - 1] = Export(
                    TowerIsoArt.TowerFrame(t, 0, false),
                    SpriteRoot + "/Towers/Tower_" + t.ToString("00") + "_Full.png",
                    Vector4.zero);
                if (split)
                {
                    set.TowerBases[t - 1] = Export(
                        TowerIsoArt.TowerBase(t),
                        SpriteRoot + "/Towers/Tower_" + t.ToString("00") + "_Base.png",
                        Vector4.zero);
                }
                for (int f = 0; f < TowerIsoArt.FrameCount; f++)
                {
                    int idx = (t - 1) * TowerIsoArt.FrameCount + f;
                    Sprite frameSp = Export(
                        split ? TowerIsoArt.TowerTopFrame(t, f, false) : TowerIsoArt.TowerFrame(t, f, false),
                        SpriteRoot + "/Towers/Tower_" + t.ToString("00") + "_F" + f + ".png",
                        Vector4.zero);
                    Sprite backSp = Export(
                        split ? TowerIsoArt.TowerTopFrame(t, f, true) : TowerIsoArt.TowerFrame(t, f, true),
                        SpriteRoot + "/Towers/Tower_" + t.ToString("00") + "_B" + f + ".png",
                        Vector4.zero);
                    set.TowerFrames[idx] = frameSp;
                    set.TowerBackFrames[idx] = backSp;
                }
            }

            set.MonstersFront = new Sprite[MonsterIsoArt.SpeciesCount];
            set.MonstersBack = new Sprite[MonsterIsoArt.SpeciesCount];
            set.MonstersFrontWalkB = new Sprite[MonsterIsoArt.SpeciesCount];
            set.MonstersBackWalkB = new Sprite[MonsterIsoArt.SpeciesCount];
            set.MonstersWindup = new Sprite[MonsterIsoArt.SpeciesCount];
            set.MonstersPunch = new Sprite[MonsterIsoArt.SpeciesCount];
            for (int m = 0; m < MonsterIsoArt.SpeciesCount; m++)
            {
                string mn = SpriteRoot + "/Monsters/Monster_" + m.ToString("00");
                set.MonstersFrontWalkB[m] = Export(MonsterIsoArt.GenerateMonsterPose(m, false, MonsterIsoArt.PoseWalkB), mn + "_F_W2.png", Vector4.zero);
                set.MonstersBackWalkB[m] = Export(MonsterIsoArt.GenerateMonsterPose(m, true, MonsterIsoArt.PoseWalkB), mn + "_B_W2.png", Vector4.zero);
                set.MonstersWindup[m] = Export(MonsterIsoArt.GenerateMonsterPose(m, false, MonsterIsoArt.PoseWindup), mn + "_A1.png", Vector4.zero);
                set.MonstersPunch[m] = Export(MonsterIsoArt.GenerateMonsterPose(m, false, MonsterIsoArt.PosePunch), mn + "_A2.png", Vector4.zero);

                set.MonstersFront[m] = Export(
                    MonsterIsoArt.GenerateMonster(m, false),
                    SpriteRoot + "/Monsters/Monster_" + m.ToString("00") + "_F.png",
                    Vector4.zero);
                set.MonstersBack[m] = Export(
                    MonsterIsoArt.GenerateMonster(m, true),
                    SpriteRoot + "/Monsters/Monster_" + m.ToString("00") + "_B.png",
                    Vector4.zero);
            }

            // 5 Boss Ban Do Ultra-HD 96x96 x 8 frame (0..3 Walk, 4..7 Special Skill) x 2 mat Truoc/Lung = 80 sprite!
            set.MapBossesFront = new Sprite[BossIsoArt.BossCount];
            set.MapBossesBack = new Sprite[BossIsoArt.BossCount];
            set.MapBossFramesFront = new Sprite[BossIsoArt.BossCount * BossIsoArt.FrameCount];
            set.MapBossFramesBack = new Sprite[BossIsoArt.BossCount * BossIsoArt.FrameCount];
            for (int b = 0; b < BossIsoArt.BossCount; b++)
            {
                for (int f = 0; f < BossIsoArt.FrameCount; f++)
                {
                    int idx = b * BossIsoArt.FrameCount + f;
                    Sprite fSp = Export(
                        BossIsoArt.GenerateBossFrame(b, f, false),
                        SpriteRoot + "/Bosses/MapBoss_0" + (b + 1) + "_F" + f + ".png",
                        Vector4.zero);
                    Sprite bSp = Export(
                        BossIsoArt.GenerateBossFrame(b, f, true),
                        SpriteRoot + "/Bosses/MapBoss_0" + (b + 1) + "_B" + f + ".png",
                        Vector4.zero);
                    set.MapBossFramesFront[idx] = fSp;
                    set.MapBossFramesBack[idx] = bSp;
                    if (f == 0)
                    {
                        set.MapBossesFront[b] = fSp;
                        set.MapBossesBack[b] = bSp;
                    }
                }
            }

            // Bo han model Doanh trai, Linh cu va 45 Boss cu (da xoa sach Boss_01..45.png)!
            set.Barracks = set.Towers;
            set.Soldiers = set.Towers;
            set.Bosses = set.MapBossesFront;
            return set;
        }

        /// <summary>Xuat dai tile (lap ngang): Wrap = Repeat de cuon vo han bang RawImage.uvRect.</summary>
        static Sprite ExportTile(Sprite src, string assetPath)
        {
            Sprite sp = Export(src, assetPath, Vector4.zero, FilterMode.Point, 100f);   // pixel to, do phan giai thap
            var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
            if (importer != null && importer.wrapMode != TextureWrapMode.Repeat)
            {
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.SaveAndReimport();
                sp = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            }
            return sp;
        }

        static Sprite Export(Sprite src, string assetPath, Vector4 border, FilterMode filter = FilterMode.Point, float ppu = 0f)
        {
            EnsureFolder(Path.GetDirectoryName(assetPath).Replace('\\', '/'));
            File.WriteAllBytes(Path.GetFullPath(assetPath), src.texture.EncodeToPNG());
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);

            if (ppu <= 0f) ppu = 100f / ArtGenerator.PixelScale;
            var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = filter;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spritePixelsPerUnit = ppu;
            settings.spriteBorder = border;
            settings.filterMode = filter;
            settings.mipmapEnabled = false;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();

            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        static ArtConfig BuildArtConfig(SpriteSet s)
        {
            ArtConfig art = LoadOrCreate<ArtConfig>(DataRoot + "/ArtConfig.asset");
            art.Towers = s.Towers;
            art.TowerBases = s.TowerBases;
            art.TowerFrames = s.TowerFrames;
            art.TowerBackFrames = s.TowerBackFrames;
            art.TowerSplitFlags = s.TowerSplitFlags;
            art.MonstersFront = s.MonstersFront;
            art.MonstersBack = s.MonstersBack;
            art.SkillIcons = s.SkillIcons;
            art.IconGearSprite = s.IconGear;
            art.IconAdSprite = s.IconAd;
            art.IconArenaSprite = s.IconArena;
            art.ArenaBgSprite = s.ArenaBg;
            art.TransSky = s.TransSky;
            art.TransHills = s.TransHills;
            art.TransTrees = s.TransTrees;
            art.TransRoad = s.TransRoad;
            art.TransClouds = s.TransClouds;
            art.TransProps = s.TransProps;
            art.TransFar = s.TransFar;
            art.TransSign = s.TransSign;
            art.TransParticle = s.TransParticle;
            art.RevealRays = s.RevealRays;
            art.RevealSparkle = s.RevealSparkle;
            art.MonstersFrontWalkB = s.MonstersFrontWalkB;
            art.MonstersBackWalkB = s.MonstersBackWalkB;
            art.MonstersWindup = s.MonstersWindup;
            art.MonstersPunch = s.MonstersPunch;
            art.MapBossesFront = s.MapBossesFront;
            art.MapBossesBack = s.MapBossesBack;
            art.MapBossFramesFront = s.MapBossFramesFront;
            art.MapBossFramesBack = s.MapBossFramesBack;
            art.Barracks = s.Barracks;
            art.Soldiers = s.Soldiers;
            art.Bosses = s.Bosses;
            art.ProjectileSprite = s.Projectile;
            art.ArrowSprite = s.Arrow;
            art.BoulderSprite = s.Boulder;
            art.FireballSprite = s.Fireball;
            art.IceBoltSprite = s.IceBolt;
            art.RingSprite = s.Ring;
            art.SlashSprite = s.Slash;
            art.CoinSprite = s.Coin;
            art.HeroSprite = s.Hero;
            art.Heroes = s.Heroes;
            art.HeroFrames = s.HeroFrames;
            art.HeroAvatars = s.HeroAvatars;
            art.HeroCircleAvatars = s.HeroCircleAvatars;
            art.SkillZoneKnightSprite = s.SkillZoneKnight;
            art.SkillZoneFrostSprite = s.SkillZoneFrost;
            art.SkillZoneBeamGroundSprite = s.SkillZoneBeamGround;
            art.SkillBeamColumnSprite = s.SkillBeamColumn;
            art.SkillZoneShadowRageSprite = s.SkillZoneShadowRage;
            art.SkillTargetReticleSprite = s.SkillTargetReticle;
            art.StartScreenBgSprite = s.StartScreenBg;
            art.StartTitleCrestSprite = s.StartTitleCrest;
            art.PlayerAvatars = s.PlayerAvatars;
            art.GemSprite = s.Gem;
            art.ShardSprite = s.Shard;
            art.ChestSprite = s.Chest;
            art.HandSprite = s.Hand;
            art.HighlightFrameSprite = s.HighlightFrame;
            art.SlotPadOpenSprite = s.SlotPadOpen;
            art.SlotPadLockedSprite = s.SlotPadLocked;
            art.MapSprites = s.MapSprites;
            art.MapPadsOpen = s.MapPadsOpen;
            art.MapPadsLocked = s.MapPadsLocked;
            art.IconUpdateSprite = s.IconUpdate;
            art.IconHeroSprite = s.IconHero;
            art.IconShopSprite = s.IconShop;
            art.IconSettingsSprite = s.IconSettings;
            art.IconHeartSprite = s.IconHeart;
            art.IconSkullSprite = s.IconSkull;
            art.IconPurpleGemSprite = s.IconPurpleGem;
            art.IconCrownSprite = s.IconCrown;
            art.IconStatSword = s.IconStatSword;
            art.IconStatSpeed = s.IconStatSpeed;
            art.IconStatTarget = s.IconStatTarget;
            art.IconStatShield = s.IconStatShield;
            art.RangeCircleSprite = s.RangeCircle;
            art.ChestWoodSprite = s.ChestWood;
            art.ChestSilverSprite = s.ChestSilver;
            art.ChestRoyalSprite = s.ChestRoyal;
            art.ChestGoldSprite = s.ChestGold;
            art.ChestOpenSprites = s.ChestOpen;
            art.RelicSprites = s.Relics;
            art.PotionGreenSprite = s.PotionGreen;
            art.GiftBoxSprite = s.GiftBox;
            art.LockPadSprite = s.LockPad;
            art.RuneSprites = s.Runes;
            art.HeroTabSprites = s.HeroTabs;
            art.DefenseBattlefields = s.DefenseBattlefields;
            art.DefenseBackgrounds = s.DefenseBackgrounds;
            art.DefenseBoardFloors = s.DefenseBoardFloors;
            art.SiegeBattlefields = s.SiegeBattlefields;
            art.SiegeBackgrounds = s.SiegeBackgrounds;
            art.SiegeBoardFloors = s.SiegeBoardFloors;
            art.TowerColors = new Color[GameBalance.MaxTier];
            for (int i = 0; i < art.TowerColors.Length; i++) art.TowerColors[i] = ArtGenerator.TowerColors[i];
            art.BossColors = new Color[9];
            for (int i = 0; i < art.BossColors.Length; i++) art.BossColors[i] = ArtGenerator.BossColor(i + 1);
            EditorUtility.SetDirty(art);
            AssetDatabase.SaveAssets();
            return art;
        }

        // =====================================================================
        // Prefab con (Assets/Prefabs)
        // =====================================================================
        static GameObject BuildSlot(SpriteSet s)
        {
            Image bg = MakeImage(null, "Slot", s.MapPadsOpen[0], Color.white, Image.Type.Simple, true);

            Image tower = MakeImage(bg.transform, "Tower", null, Color.white);
            Place(tower.rectTransform, 0.5f, 0.62f, 168f, 168f);

            Image turret = MakeImage(bg.transform, "Turret", null, Color.white);
            Place(turret.rectTransform, 0.5f, 0.62f, 168f, 168f);

            Text tier = MakeText(bg.transform, "Tier", string.Empty, 32, new Color(1f, 0.94f, 0.45f, 1f), TextAnchor.LowerRight, true, false);
            Anchor(tier.rectTransform, 0.08f, 0.02f, 0.92f, 0.34f);

            Image lockImage = MakeImage(bg.transform, "Lock", s.Lock, Color.white);
            Place(lockImage.rectTransform, 0.5f, 0.6f, 56f, 68f);

            Text cost = MakeText(bg.transform, "Cost", string.Empty, 28, Color.white);
            Place(cost.rectTransform, 0.5f, 0.16f, 200f, 40f);

            // Overlay trang thai theo Chuong (Ch.2 Power Tile x2, Ch.3 Dong Bang, Ch.4 Qua Nhiet)
            Image statusOverlay = MakeImage(bg.transform, "StatusOverlay", s.Panel, new Color(1f, 0.85f, 0.2f, 0.3f), Image.Type.Sliced);
            Stretch(statusOverlay.rectTransform);
            Text statusText = MakeText(bg.transform, "StatusText", string.Empty, 26, Color.white, TextAnchor.MiddleCenter, true, false);
            Anchor(statusText.rectTransform, 0.04f, 0.72f, 0.96f, 0.97f);
            statusText.fontStyle = FontStyle.Bold;

            Image warning = MakeImage(bg.transform, "Warning", s.Panel, new Color(1f, 0.15f, 0.15f, 0.55f), Image.Type.Sliced);
            Stretch(warning.rectTransform);
            Text warningText = MakeText(bg.transform, "WarningText", string.Empty, 40, Color.white, TextAnchor.MiddleCenter, true, false);
            Place(warningText.rectTransform, 0.5f, 0.5f, 130f, 60f);
            warningText.fontStyle = FontStyle.Bold;

            // Mac dinh: o trong, dang mo (SlotView.SetState se ghi de luc chay)
            bg.color = Cream;
            tower.enabled = false;
            turret.enabled = false;
            tier.enabled = false;
            lockImage.enabled = false;
            cost.gameObject.SetActive(false);
            statusOverlay.enabled = false;
            statusText.enabled = false;
            warning.enabled = false;
            warningText.enabled = false;

            var view = bg.gameObject.AddComponent<SlotView>();
            SetObject(view, "background", bg);
            SetObject(view, "towerImage", tower);
            SetObject(view, "turretImage", turret);
            SetObject(view, "lockImage", lockImage);
            SetObject(view, "tierText", tier);
            SetObject(view, "costText", cost);
            SetObject(view, "warningImage", warning);
            SetObject(view, "warningText", warningText);
            SetObject(view, "statusOverlay", statusOverlay);
            SetObject(view, "statusText", statusText);
            return bg.gameObject;
        }

        /// <summary>Doi thanh tien do (MakeBar) sang kieu tren the kem: ranh nau #CDBA8C, chu nau dam khong vien.</summary>
        static void StyleBarOnCream(RectTransform bar, Text label)
        {
            Image track = bar.GetComponent<Image>();
            if (track != null) track.color = new Color(0.90f, 0.873f, 0.843f, 1f);   // x nen #E4D5A6 = #CDBA8C
            if (label == null) return;
            label.color = BrownInk;
            Outline o = label.GetComponent<Outline>();
            if (o != null) Object.DestroyImmediate(o);
        }

        /// <summary>Dong nang cap ngang trong Bang Go: The Giay Da co vien nau, chu serif dam, nut mua 3D xanh la.</summary>
        /// <summary>Gan icon tien te (vang / Kim Cuong / Gem Tim) vao ben TRAI nut mua, chu gia dich sang phai de nguoi choi nhan ra ngay loai tien.</summary>
        static void AddPriceIcon(Button btn, Text label, Sprite icon)
        {
            if (btn == null || icon == null) return;
            Image ic = MakeImage(btn.transform, "PriceIcon", icon, Color.white, Image.Type.Simple);
            ic.raycastTarget = false;
            ic.preserveAspect = true;
            Anchor(ic.rectTransform, 0.05f, 0.14f, 0.34f, 0.86f);
            Anchor(label.rectTransform, 0.30f, 0f, 1f, 1f, 2f, 7f, 8f, 5f);
        }

        static GameObject BuildUpgradeRow(Sprite coin)
        {
            Image card = MakeImage(null, "UpgradeRow", CreamCardSprite != null ? CreamCardSprite : PanelSprite, Color.white, Image.Type.Sliced);
            RectTransform row = card.rectTransform;

            Text title = MakeText(row, "Title", string.Empty, 23, BrownInk, TextAnchor.MiddleLeft, false, true, true);
            Anchor(title.rectTransform, 0.04f, 0.52f, 0.64f, 0.92f);
            title.fontStyle = FontStyle.Bold;

            Text effect = MakeText(row, "Effect", string.Empty, 19, BrownSub, TextAnchor.MiddleLeft, false, true, false);
            Anchor(effect.rectTransform, 0.04f, 0.10f, 0.64f, 0.52f);

            Text costLabel;
            Button buy = MakeButton(row, "Buy", string.Empty, Green, 23, out costLabel);
            Anchor((RectTransform)buy.transform, 0.67f, 0.16f, 0.96f, 0.84f);
            costLabel.fontStyle = FontStyle.Bold;
            AddPriceIcon(buy, costLabel, coin);

            var layout = row.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = 80f;          // 4 dong chi so hien du trong bang tab nua duoi (khong can cuon)
            layout.preferredHeight = 80f;

            var view = row.gameObject.AddComponent<UpgradeRowView>();
            SetObject(view, "titleText", title);
            SetObject(view, "effectText", effect);
            SetObject(view, "costText", costLabel);
            SetObject(view, "buyButton", buy);
            return row.gameObject;
        }

        static GameObject BuildMonster(SpriteSet s)
        {
            RectTransform root = MakeNode("Monster", null);
            Place(root, 0.5f, 0.5f, 140f, 140f);

            Image body = MakeImage(root, "Body", null, Color.white);
            Stretch(body.rectTransform);

            // Thanh mau Enemy manh gon mau DO phia tren dau (chuan Kingdom Rush / Empire Warriors)
            Image hpBack = MakeImage(root, "HpBack", s.Panel, new Color(0.10f, 0.06f, 0.06f, 0.96f), Image.Type.Sliced);
            Anchor(hpBack.rectTransform, 0.25f, 0.95f, 0.75f, 1.035f);
            Image fill = MakeImage(hpBack.transform, "Fill", s.Panel, new Color(0.92f, 0.16f, 0.14f, 1f), Image.Type.Sliced);
            Anchor(fill.rectTransform, 0f, 0f, 1f, 1f, 2f, 2f, 2f, 2f);

            var view = root.gameObject.AddComponent<MonsterView>();
            SetObject(view, "body", body);
            SetObject(view, "hpFill", fill.rectTransform);
            return root.gameObject;
        }

        static GameObject BuildFxImage()
        {
            Image img = MakeImage(null, "FxImage", null, Color.white);
            Place(img.rectTransform, 0.5f, 0.5f, 40f, 40f);
            return img.gameObject;
        }

        static GameObject BuildFxText()
        {
            Text t = MakeText(null, "FxText", string.Empty, 40, Color.white, TextAnchor.MiddleCenter, true, false);
            Place(t.rectTransform, 0.5f, 0.5f, 600f, 120f);
            return t.gameObject;
        }

        // =====================================================================
        // Dau truong (Resources/Gameplay/Arena)
        // =====================================================================
        static GameObject BuildArena(SpriteSet s, ArtConfig art, GameObject slotPrefab, GameObject monsterPrefab,
            GameObject fxImagePrefab, GameObject fxTextPrefab)
        {
            // Prefab dau truong tu co Canvas rieng, StageController dat no o goc scene nhu AOG dat Arena_MapX.
            // sortingOrder PHAI am: ngan Screens cua UIManager dung overrideSorting voi orderInLayer 0 -> neu Arena
            // cung la 0 thi Unity ve Arena de len HUD (HUD mat hinh nhung van keo thap duoc).
            RectTransform root = MakeNode("Arena", null);
            var arenaCanvas = root.gameObject.AddComponent<Canvas>();
            arenaCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            arenaCanvas.sortingOrder = -100;
            var arenaScaler = root.gameObject.AddComponent<CanvasScaler>();
            arenaScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            // MAN DOC 9:16: khop theo CHIEU RONG de o dat/tower giu dung ty le tren moi may
            arenaScaler.referenceResolution = new Vector2(1080f, 1920f);
            arenaScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            arenaScaler.matchWidthOrHeight = 0f;
            root.gameObject.AddComponent<GraphicRaycaster>();
            var arena = root.gameObject.AddComponent<ArenaView>();

            // Nen Ban Do Full-Screen (100% man hinh ngang 1920x1080 - BO HAN KHUNG BOARD TACH RIENG!)
            // MAN DOC: khu chien dau chiem ~62% phia tren (BattleBottom..1), ~38% phia duoi danh cho bang tab + taskbar.
            const float BattleBottom = 0.38f;
            Image bg = MakeImage(root, "Background", s.MapSprites[0], Color.white);
            Anchor(bg.rectTransform, 0f, BattleBottom, 1f, 1f);

            RectTransform safe = MakeNode("SafeArea", root);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();

            // Ban do + noi dung chien truong phu KIN toan man hinh (KHONG nam trong SafeArea): tren dien thoai man dai co tai tho,
            // SafeArea thut vao lam lo ban do nen phia sau o canh trai -> trong nhu hinh bi lap. Chi HUD moi can tranh tai tho.
            RectTransform fieldFull = Zone("Battlefield", root, 0f, BattleBottom, 1f, 1f);
            Image fieldBg = MakeImage(fieldFull, "BattlefieldBG", s.MapSprites[0], Color.white);
            Stretch(fieldBg.rectTransform);

            RectTransform field = Zone("FieldContent", root, 0f, BattleBottom, 1f, 1f);

            // Vong hien thi Tam Danh cua Thap dang chon (nam ngay duoi cac o Thap & Quai!)
            Image rangeCircle = MakeImage(field, "RangeCircle", s.RangeCircle, Color.white, Image.Type.Simple, false);
            Place(rangeCircle.rectTransform, 0.5f, 0.5f, 600f, 600f);
            rangeCircle.preserveAspect = true;
            rangeCircle.gameObject.SetActive(false);

            // 10 O Dat Dat Thap nam TRUC TIEP tren ban do (Map 1..5 hien tu 6..10 o theo MapDef!)
            RectTransform slotsRoot = MakeNode("SlotsRoot", field);
            Stretch(slotsRoot);
            MapDef map1 = GameBalance.GetMapDef(1);
            var slotViews = new SlotView[GameBalance.TotalSlots];
            for (int i = 0; i < slotViews.Length; i++)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(slotPrefab, slotsRoot);
                go.name = "Slot" + i;
                var srt = (RectTransform)go.transform;
                bool inMap1 = i < map1.SlotAnchors.Length;
                Vector2 anchor = inMap1 ? new Vector2(map1.SlotAnchors[i][0], map1.SlotAnchors[i][1]) : new Vector2(0.5f, 0.5f);
                srt.anchorMin = anchor;
                srt.anchorMax = anchor;
                srt.pivot = new Vector2(0.5f, 0.5f);
                srt.anchoredPosition = Vector2.zero;
                srt.sizeDelta = new Vector2(124f, 112f);
                slotViews[i] = go.GetComponent<SlotView>();
                PreviewSlot(go, art, i);
                if (!inMap1) go.SetActive(false);
            }

            RectTransform monsterRoot = MakeNode("MonsterRoot", field);
            Stretch(monsterRoot);
            PreviewMonster(monsterPrefab, monsterRoot, art, 1, 560f, 140f);
            PreviewMonster(monsterPrefab, monsterRoot, art, 2, 260f, 20f);
            PreviewMonster(monsterPrefab, monsterRoot, art, 3, -120f, -240f);

            RectTransform allyRoot = MakeNode("AllyRoot", field);
            Stretch(allyRoot);

            // Hero dung gac ngay tai diem thu thanh cua Map!
            Image hero = MakeImage(field, "HeroCommander", s.Hero, Color.white);
            Place(hero.rectTransform, map1.HeroStand[0], map1.HeroStand[1], 112f, 124f);

            // Thanh tien do (an trong che do 10 Wave moi, chi giu tham chieu an toan)
            RectTransform fortressFill;
            Text fortressText;
            RectTransform fortressBar = MakeBar(s.Panel, field, "EnemyFortressBar", new Color(0.24f, 0.74f, 0.92f, 1f), 28, out fortressFill, out fortressText);
            Anchor(fortressBar, 0.30f, 0.90f, 0.70f, 0.96f);
            fortressBar.gameObject.SetActive(false);

            RectTransform bossGroup = MakeNode("BossGroup", field);
            Stretch(bossGroup);

            RectTransform hpFill;
            Text hpText;
            RectTransform hpBar = MakeBar(s.Panel, bossGroup, "HpBar", new Color(1f, 0.35f, 0.4f, 1f), 32, out hpFill, out hpText);
            Anchor(hpBar, 0.25f, 0.88f, 0.75f, 0.95f);
            hpText.text = "40.0s    300 / 300";

            Image shadow = MakeImage(bossGroup, "Shadow", s.Shadow, Color.white);
            Place(shadow.rectTransform, 0.50f, 0.34f, 340f, 84f);

            Image boss = MakeImage(bossGroup, "Boss", art.Boss(1), Color.white);
            Place(boss.rectTransform, 0.50f, 0.54f, 360f, 360f);
            bossGroup.gameObject.SetActive(false);

            Image bricks = null;

            // ---- Fx (tren cung cua dau truong) ----
            RectTransform fx = MakeNode("Fx", root); // cung khong gian voi FieldContent (phu kin man hinh)
            Stretch(fx);
            Image strikeFlash = MakeImage(fx, "StrikeFlash", null, new Color(1f, 0.15f, 0.1f, 0f)); // nhay do khi Boss dap
            Stretch(strikeFlash.rectTransform);
            Image ghost = MakeImage(fx, "Ghost", null, Color.white);
            Place(ghost.rectTransform, 0.5f, 0.5f, 170f, 170f);
            Text ghostText = MakeText(ghost.transform, "Tier", string.Empty, 60, Color.white, TextAnchor.MiddleCenter, true, false);
            Stretch(ghostText.rectTransform);
            ghost.gameObject.SetActive(false);

            SetObject(arena, "art", art);
            SetObject(arena, "backgroundImage", bg);
            SetObject(arena, "battlefieldImage", fieldBg);
            SetObject(arena, "boardBricksImage", bricks);
            SetObject(arena, "monsterRoot", monsterRoot);
            SetObject(arena, "allyRoot", allyRoot);
            SetObject(arena, "heroImage", hero);
            SetObject(arena, "monsterPrefab", monsterPrefab.GetComponent<MonsterView>());
            SetObject(arena, "fortressBarGroup", fortressBar.gameObject);
            SetObject(arena, "fortressFill", fortressFill);
            SetObject(arena, "fortressText", fortressText);
            SetObject(arena, "bossGroup", bossGroup.gameObject);
            SetObject(arena, "hpFill", hpFill);
            SetObject(arena, "hpText", hpText);
            SetObject(arena, "bossRect", boss.rectTransform);
            SetObject(arena, "bossImage", boss);
            SetArray(arena, "slots", slotViews);
            SetObject(arena, "rangeCircle", rangeCircle);
            SetObject(arena, "fxRoot", fx);
            SetObject(arena, "fxImagePrefab", fxImagePrefab.GetComponent<Image>());
            SetObject(arena, "fxTextPrefab", fxTextPrefab.GetComponent<Text>());
            SetObject(arena, "ghostImage", ghost);
            SetObject(arena, "ghostText", ghostText);
            SetObject(arena, "strikeFlash", strikeFlash);
            return root.gameObject;
        }

        /// <summary>Quai mau dat san de nhin tren Scene view (ArenaView.Bind se xoa khi chay).</summary>
        static void PreviewMonster(GameObject monsterPrefab, RectTransform parent, ArtConfig art, int level, float x, float y)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(monsterPrefab, parent);
            go.name = "PreviewMonster" + level;
            var rt = (RectTransform)go.transform;
            rt.anchoredPosition = new Vector2(x, y);
            rt.localScale = Vector3.one * (0.5f + 0.04f * level);
            go.transform.Find("Body").GetComponent<Image>().sprite = art.Monster(level % 5, level);
        }

        /// <summary>Hien thi mau tren Scene view: slot 0-1 co thap (to theo cap), 0-2 mo, 3 la o ke tiep can mo, 4-7 khoa.</summary>
        static void PreviewSlot(GameObject slot, ArtConfig art, int index)
        {
            var bg = slot.GetComponent<Image>();
            var tower = slot.transform.Find("Tower").GetComponent<Image>();
            var tier = slot.transform.Find("Tier").GetComponent<Text>();
            var lockImage = slot.transform.Find("Lock").GetComponent<Image>();
            var cost = slot.transform.Find("Cost").GetComponent<Text>();

            if (index < 2)
            {
                int t = index == 0 ? 1 : 4; // xem truoc Tier 1 (Thap Cung Bia Ngam) va Tier 4 (Golem Da)!
                tower.enabled = true;
                tower.sprite = art.Tower(t);
                tower.rectTransform.localScale = Vector3.one * (0.80f + 0.025f * t);
                tier.enabled = true;
                tier.text = t.ToString();
                bg.sprite = art.SlotPadOpenSprite;
                bg.color = new Color(0.95f, 0.95f, 0.92f, 0.72f);
            }
            else if (index == 2)
            {
                bg.sprite = art.SlotPadOpenSprite;
                bg.color = Color.white;
            }
            else if (index >= 3)
            {
                bg.sprite = art.SlotPadLockedSprite;
                bg.color = new Color(0.82f, 0.80f, 0.78f, 0.92f);
                lockImage.enabled = true;
                if (index == 3)
                {
                    cost.gameObject.SetActive(true);
                    cost.text = "MỞ 400";
                }
            }
        }

        // =====================================================================
        // HUD (Resources/UI/HudScreen) - Phong cach Empire Warriors: Nut nen den mo nhe + 2 o Gem/Diamond co nut + xanh!
        // =====================================================================
        /// <summary>Kieu o tab taskbar: nen xanh dam dac, icon lon, chu to dam.</summary>
        static void StyleTab(Button btn, Text label, Color bgColor)
        {
            btn.GetComponent<Image>().color = bgColor;
            label.fontSize = 22;
            label.fontStyle = FontStyle.Bold;
            Image ico = btn.transform.Find("Icon").GetComponent<Image>();
            Anchor(ico.rectTransform, 0.18f, 0.32f, 0.82f, 0.96f);
        }

        static Button MakeDarkIconButton(Transform parent, string name, Sprite panelSp, Sprite iconSp, string label, out Text labelText)
        {
            // Giam do den nen xuong 45% de lo nen ban do thoang mat, van giu icon & chu ro net!
            Color darkBtn = new Color(0.09f, 0.11f, 0.16f, 0.45f);
            Image bg = MakeImage(parent, name, panelSp, darkBtn, Image.Type.Sliced, true);
            Button btn = bg.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;

            Image ico = MakeImage(bg.transform, "Icon", iconSp, Color.white);
            Anchor(ico.rectTransform, 0.14f, 0.28f, 0.86f, 0.94f);
            ico.preserveAspect = true;

            labelText = MakeText(bg.transform, "Label", label, 15, Color.white, TextAnchor.MiddleCenter, true, false);
            Anchor(labelText.rectTransform, 0.02f, 0.02f, 0.98f, 0.30f);
            labelText.fontStyle = FontStyle.Bold;
            return btn;
        }

        /// <summary>O hien thi Kim Cuong Xanh / Gem Tim chuan 1:1 anh mau:
        /// thanh den khoi mong gon, icon vien ngoc to troi cao ra mep trai, so trang nho gon o giua, nut [+] xanh la vuong troi cao ben phai!</summary>
        static RectTransform MakeCurrencyPill(Transform parent, string name, Sprite barSp, Sprite plusSp, Sprite iconSp, string initialValue, out Text valueText, out Button plusBtn)
        {
            // Thanh ngang den khoi mong gon
            Image bar = MakeImage(parent, name, barSp, Color.white, Image.Type.Sliced);

            // So luong mau trang gon sac, de nhin can giua
            valueText = MakeText(bar.transform, "Value", initialValue, 22, Color.white, TextAnchor.MiddleCenter, true, true, true);
            Anchor(valueText.rectTransform, 0.30f, 0.04f, 0.76f, 0.96f);
            valueText.resizeTextForBestFit = true;   // so lon (vd 1.2M) tu thu nho, khong tran ra de len o ben canh
            valueText.resizeTextMinSize = 10;
            valueText.resizeTextMaxSize = 18;
            valueText.fontStyle = FontStyle.Bold;

            // Nut [+] vuong bo goc xanh la tuoi co dau cong kem-vang day, troi cao hon thanh sat canh phai!
            Image plusImg = MakeImage(bar.transform, "PlusBtn", plusSp, Color.white, Image.Type.Simple, true);
            Anchor(plusImg.rectTransform, 0.78f, 0.08f, 0.99f, 0.92f);   // nut + nho nam GON trong o
            plusImg.preserveAspect = true;
            plusBtn = plusImg.gameObject.AddComponent<Button>();
            plusBtn.targetGraphic = plusImg;

            // Icon Kim cuong / Gem to sac net troi han ra ngoai mep trai (ve sau cung de de len thanh!)
            Image ico = MakeImage(bar.transform, "Icon", iconSp, Color.white);
            Anchor(ico.rectTransform, 0.03f, 0.10f, 0.29f, 0.90f);   // icon nam GON trong o, khong tran ra de len o ben canh
            ico.preserveAspect = true;

            return bar.rectTransform;
        }

        /// <summary>Dai hoa tiet lap ngang (RawImage) dat o day band, cao height px, cuon bang uvRect luc chay.</summary>
        /// <summary>Nut TAB trong bang NANG CAP: the bo tron kieu tab (nut bevel + icon + chu to + vach sang duoi chan).</summary>
        static Button MakeDrawerTab(Transform parent, string name, string label, Sprite icon, Color tint, float x0, float x1, SpriteSet s)
        {
            Image bg = MakeImage(parent, name, s.BevelButton, tint, Image.Type.Sliced, true);
            Anchor(bg.rectTransform, x0, 0.855f, x1, 0.99f);
            Button btn = bg.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;
            var cb = btn.colors;
            cb.highlightedColor = new Color(1f, 1f, 1f, 1f);
            cb.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            btn.colors = cb;
            Image ico = MakeImage(bg.transform, "Ico", icon, Color.white, Image.Type.Simple, false);
            Anchor(ico.rectTransform, 0.05f, 0.12f, 0.27f, 0.90f);
            ico.preserveAspect = true;
            Text lbl = MakeText(bg.transform, "Label", label, 24, Color.white, TextAnchor.MiddleLeft, true, true, true);
            Anchor(lbl.rectTransform, 0.30f, 0.04f, 0.98f, 0.96f);
            lbl.fontStyle = FontStyle.Bold;
            return btn;
        }

        static RawImage MakeTileStrip(Transform parent, string name, float bottomY, float height, Sprite tile)
        {
            RectTransform rt = MakeNode(name, parent);
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(0f, height);
            rt.anchoredPosition = new Vector2(0f, bottomY);
            var raw = rt.gameObject.AddComponent<RawImage>();
            raw.texture = tile != null ? tile.texture : null;
            raw.raycastTarget = false;
            return raw;
        }

        static GameObject BuildHud(SpriteSet s, ArtConfig art, GameObject rowPrefab)
        {
            RectTransform root = MakeNode("HudScreen", null);
            Stretch(root);
            var hud = root.gameObject.AddComponent<HudScreen>();

            RectTransform safe = MakeNode("SafeArea", root);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();

            Color darkPill = new Color(0.09f, 0.10f, 0.12f, 0.72f);   // nen den mo dung chung cho cac bang phu tren HUD

            // ---- GOC TREN-TRAI: AVATAR TAI KHOAN PLAYER (bam mo Profile & Save/Load) + Thong so Mau / Vang / Wave ----
            Image profileBar = MakeImage(safe, "ProfilePill", s.CurrencyBar, Color.white, Image.Type.Sliced, true);
            Anchor(profileBar.rectTransform, 0.04f, 0.940f, 0.32f, 0.988f);
            Button profileBtn = profileBar.gameObject.AddComponent<Button>();
            profileBtn.targetGraphic = profileBar;

            Text profileName = MakeText(profileBar.transform, "PlayerName", "CHỈ HUY", 16, Color.white, TextAnchor.MiddleCenter, true, true, true);
            Anchor(profileName.rectTransform, 0.24f, 0.06f, 0.95f, 0.94f);
            profileName.fontStyle = FontStyle.Bold;

            Image profileAvatar = MakeImage(profileBar.transform, "Avatar", s.PlayerAvatars[0], Color.white);
            Anchor(profileAvatar.rectTransform, -0.14f, -0.32f, 0.28f, 1.32f);
            profileAvatar.preserveAspect = true;

            // ---- THANH TREN GON (theo anh mau): hang 1 = avatar | VANG | KIM CUONG | GEM TIM; hang 2 = MANG | TEN DOT (giua) | CAI DAT ----
            Text goldText;
            Button goldPlusBtn;
            RectTransform goldPanel = MakeCurrencyPill(safe, "GoldPanel", s.CurrencyBar, s.GreenPlus, s.Coin, "0", out goldText, out goldPlusBtn);
            Anchor(goldPanel, 0.476f, 0.958f, 0.609f, 0.982f);   // 4 o tien te bang nhau: TIM | VANG | KIM CUONG | GEM TIM
            goldText.fontSize = 16;
            goldPlusBtn.gameObject.SetActive(false);
            goldText.color = new Color(1f, 0.93f, 0.45f, 1f);

            Image livesPill = MakeImage(safe, "LivesPill", s.CurrencyBar, Color.white, Image.Type.Sliced);
            Anchor(livesPill.rectTransform, 0.335f, 0.958f, 0.468f, 0.982f);   // trai tim o BEN TRAI o vang, cung do rong
            Image heartIco = MakeImage(livesPill.transform, "HeartIcon", s.IconHeart, Color.white);
            Anchor(heartIco.rectTransform, 0.03f, 0.10f, 0.29f, 0.90f);   // trai tim nam gon TRONG o, khong tran ra ngoai
            heartIco.preserveAspect = true;
            Text livesText = MakeText(livesPill.transform, "Lives", "10", 18, new Color(1f, 0.55f, 0.55f, 1f), TextAnchor.MiddleCenter, true, true, true);
            Anchor(livesText.rectTransform, 0.30f, 0.04f, 0.96f, 0.96f);
            livesText.fontStyle = FontStyle.Bold;

            Text title = MakeText(safe, "Title", "ĐỢT 1/10  •  ĐỒNG XANH", 30, Color.white, TextAnchor.MiddleCenter, true, true, true);
            Anchor(title.rectTransform, 0.22f, 0.893f, 0.78f, 0.935f);
            title.fontStyle = FontStyle.Bold;

            // ---- COT NUT BEN TRAI (xep doc tu tren xuong, nut sau dat o y thap hon ~0.095 moi nut): NHIEM VU ----
            Image questBg = MakeImage(safe, "QuestButton", s.Panel, darkPill, Image.Type.Sliced, true);
            Anchor(questBg.rectTransform, 0.020f, 0.815f, 0.108f, 0.865f);
            Button questButton = questBg.gameObject.AddComponent<Button>();
            questButton.targetGraphic = questBg;
            Image questIcon = MakeImage(questBg.transform, "Icon", s.IconQuest, Color.white);
            Anchor(questIcon.rectTransform, 0.16f, 0.30f, 0.84f, 0.96f);
            questIcon.preserveAspect = true;
            Text questLabel = MakeText(questBg.transform, "Label", "NHIỆM VỤ", 16, Color.white, TextAnchor.MiddleCenter, true, false);
            Anchor(questLabel.rectTransform, 0.0f, 0.02f, 1.0f, 0.30f);
            questLabel.fontStyle = FontStyle.Bold;
            Image questBadgeImg = MakeImage(questBg.transform, "QuestBadge", s.CircleButton, new Color(0.95f, 0.18f, 0.18f, 1f), Image.Type.Simple);
            Place(questBadgeImg.rectTransform, 0.92f, 0.92f, 24f, 24f);
            Text questBadgeTxt = MakeText(questBadgeImg.transform, "Txt", "1", 15, Color.white, TextAnchor.MiddleCenter, false, false, true);
            questBadgeTxt.fontStyle = FontStyle.Bold;
            Stretch(questBadgeTxt.rectTransform);
            questBadgeImg.gameObject.SetActive(false);

            // ---- NUT RUONG BAU (duoi nut quang cao): cham do khi con RUONG MIEN PHI chua mo ----
            Image chestBg = MakeImage(safe, "ChestButton", s.Panel, darkPill, Image.Type.Sliced, true);
            Anchor(chestBg.rectTransform, 0.020f, 0.690f, 0.108f, 0.745f);
            Button chestButton = chestBg.gameObject.AddComponent<Button>();
            chestButton.targetGraphic = chestBg;
            Image chestIcon = MakeImage(chestBg.transform, "Icon", s.ChestGold, Color.white);
            Anchor(chestIcon.rectTransform, 0.12f, 0.28f, 0.88f, 0.98f);
            chestIcon.preserveAspect = true;
            Text chestLabel = MakeText(chestBg.transform, "Label", "RƯƠNG", 16, Color.white, TextAnchor.MiddleCenter, true, false);
            Anchor(chestLabel.rectTransform, 0.0f, 0.02f, 1.0f, 0.30f);
            chestLabel.fontStyle = FontStyle.Bold;
            Image chestDot = MakeImage(chestBg.transform, "ChestDot", s.CircleButton, new Color(0.95f, 0.18f, 0.18f, 1f), Image.Type.Simple);
            Place(chestDot.rectTransform, 0.92f, 0.92f, 20f, 20f);
            chestDot.gameObject.SetActive(false);

            // ---- GOC TREN-PHAI (Chuan 1:1 anh mau): 2 O Kim Cuong Xanh & Gem Tim mong gon + 4 NUT ICON NEN MO ----
            Text gemsText;
            Button diamondPlusBtn;
            RectTransform gemsPanel = MakeCurrencyPill(safe, "BlueDiamondPanel", s.CurrencyBar, s.GreenPlus, s.Gem, "50", out gemsText, out diamondPlusBtn);
            Anchor(gemsPanel, 0.617f, 0.958f, 0.750f, 0.982f);
            gemsText.fontSize = 16;

            Text shardsText;
            Button purpleGemPlusBtn;
            RectTransform shardsPanel = MakeCurrencyPill(safe, "PurpleGemPanel", s.CurrencyBar, s.GreenPlus, s.IconPurpleGem, "10", out shardsText, out purpleGemPlusBtn);
            Anchor(shardsPanel, 0.758f, 0.958f, 0.891f, 0.982f);
            shardsText.fontSize = 16;

            // ---- TASKBAR DAY MAN HINH (5 tab): DAU TRUONG | HAM NGUC (khoa) | NANG CAP | TUONG | CUA HANG ----
            // Nen thanh phu ca vung tai tho day man hinh (nam ngoai SafeArea), nam duoi cac nut.
            Image taskbarBg = MakeImage(root, "TaskbarBg", s.Panel, new Color(0.06f, 0.07f, 0.08f, 1f), Image.Type.Sliced, true);
            Anchor(taskbarBg.rectTransform, 0f, 0f, 1f, 0.096f);
            taskbarBg.rectTransform.offsetMin = new Vector2(-80f, -140f);   // tran qua mep man hinh (trai/phai/day) de khong bao gio ho nen
            taskbarBg.rectTransform.offsetMax = new Vector2(80f, 0f);
            taskbarBg.transform.SetAsFirstSibling();
            // Nen dac phia sau toan bo vung dock (khong de lo co/ban do o goc bo tron va ke ho cua cac bang)
            Image dockBg = MakeImage(root, "DockBg", s.Panel, new Color(0.93f, 0.87f, 0.72f, 1f), Image.Type.Sliced, true);   // cung mau kem voi bang -> khong lo vien
            Anchor(dockBg.rectTransform, 0f, 0.09f, 1f, 0.382f);
            dockBg.rectTransform.offsetMin = new Vector2(-80f, -140f);
            dockBg.rectTransform.offsetMax = new Vector2(80f, 0f);
            dockBg.transform.SetAsFirstSibling();
            Image taskbarTop = MakeImage(taskbarBg.transform, "TopEdge", null, new Color(0.02f, 0.03f, 0.03f, 1f), Image.Type.Simple, false);
            Anchor(taskbarTop.rectTransform, 0f, 0.94f, 1f, 1f);

            Color tabCol = new Color(0.13f, 0.15f, 0.16f, 1f);

            // Tab 1: DAU TRUONG
            Text arenaBtnLabel;
            Button arenaButton = MakeDarkIconButton(root, "ArenaButton", s.Panel, s.IconArena, "ĐẤU TRƯỜNG", out arenaBtnLabel);
            Anchor((RectTransform)arenaButton.transform, 0f, 0f, 0.199f, 0.095f);
            StyleTab(arenaButton, arenaBtnLabel, tabCol);

            // Tab 2: HAM NGUC (tam khoa)
            Text dungeonLabel;
            Button dungeonBtn = MakeDarkIconButton(root, "DungeonButton", s.Panel, s.Lock, "HẦM NGỤC", out dungeonLabel);
            Anchor((RectTransform)dungeonBtn.transform, 0.201f, 0f, 0.399f, 0.095f);
            StyleTab(dungeonBtn, dungeonLabel, new Color(0.09f, 0.10f, 0.10f, 1f));
            dungeonBtn.transform.Find("Icon").GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.7f);

            // Tab 3: NANG CAP CHI SO
            Text toggleLabel;
            Button toggleBtn = MakeDarkIconButton(root, "UpgradeToggle", s.Panel, s.IconUpdate, "NÂNG CẤP", out toggleLabel);
            Anchor((RectTransform)toggleBtn.transform, 0.401f, 0f, 0.599f, 0.095f);
            StyleTab(toggleBtn, toggleLabel, tabCol);

            // Tab 4: TUONG
            Text heroBtnLabel;
            Button heroButton = MakeDarkIconButton(root, "HeroButton", s.Panel, s.IconHero, "TƯỚNG", out heroBtnLabel);
            Anchor((RectTransform)heroButton.transform, 0.601f, 0f, 0.799f, 0.095f);
            StyleTab(heroButton, heroBtnLabel, tabCol);

            // Tab 5: CUA HANG
            Text shopBtnLabel;
            Button shopButton = MakeDarkIconButton(root, "ShopButton", s.Panel, s.IconShop, "CỬA HÀNG", out shopBtnLabel);
            Anchor((RectTransform)shopButton.transform, 0.801f, 0f, 1f, 0.095f);
            StyleTab(shopButton, shopBtnLabel, tabCol);
            Image arenaIconImg = arenaButton.transform.Find("Icon").GetComponent<Image>();
            Image arenaBadgeImg = MakeImage(arenaButton.transform, "NewBadge", s.Panel, new Color(0.92f, 0.22f, 0.22f, 1f), Image.Type.Sliced);
            Anchor(arenaBadgeImg.rectTransform, 0.50f, 0.74f, 1.12f, 1.14f);
            Text arenaBadgeTxt = MakeText(arenaBadgeImg.transform, "Txt", "MỚI", 13, Color.white, TextAnchor.MiddleCenter, false, false, true);
            arenaBadgeTxt.fontStyle = FontStyle.Bold;
            Stretch(arenaBadgeTxt.rectTransform);
            arenaBadgeImg.gameObject.SetActive(false);

            // Nut CAI DAT: chi con banh rang (khong nen den, khong chu), vung bam van lon
            Image settingsImg = MakeImage(safe, "Settings", s.IconGear, new Color(0.62f, 0.66f, 0.76f, 1f), Image.Type.Simple, true);   // xam xanh vua: du sang de thay, vien toi de noi tren moi nen
            var gearOutline = settingsImg.gameObject.AddComponent<Outline>();
            gearOutline.effectColor = new Color(0.06f, 0.07f, 0.10f, 0.95f);
            gearOutline.effectDistance = new Vector2(2f, -2f);
            settingsImg.preserveAspect = true;
            Anchor(settingsImg.rectTransform, 0.925f, 0.9505f, 0.988f, 0.9855f);   // cung hang voi cac o tai nguyen, sat goc tren-phai
            Button settings = settingsImg.gameObject.AddComponent<Button>();
            settings.targetGraphic = settingsImg;
            var settingsColors = settings.colors;
            settingsColors.highlightedColor = new Color(1.5f, 1.4f, 1.1f, 1f);
            settingsColors.pressedColor = new Color(0.6f, 0.6f, 0.6f, 1f);
            settings.colors = settingsColors;

            // ---- GOC DUOI-TRAI: Avatar Hero HINH VUONG dong bo moi noi + 2 Thanh SPAWN & MERGE bo tron ----
            Image heroFrame = MakeImage(safe, "HeroPortraitFrame", s.Panel, new Color(0.08f, 0.09f, 0.11f, 0.78f), Image.Type.Sliced, true);   // nen den xam mo, khong vien vang/cam
            Place(heroFrame.rectTransform, 0.078f, 0.440f, 124f, 124f);   // hang UI nho gon sat day khu chien dau
            Button heroPortraitBtn = heroFrame.gameObject.AddComponent<Button>();
            heroPortraitBtn.targetGraphic = heroFrame;
            Image heroPortrait = MakeImage(heroFrame.transform, "Portrait", s.HeroAvatars[0], Color.white);
            Stretch(heroPortrait.rectTransform, 4f);
            heroPortrait.preserveAspect = true;
            // Vong sang vang bao quanh avatar khi DANG CHON Tuong (bat/tat o HudScreen)
            Image heroRing = MakeImage(heroFrame.transform, "SelectRing", s.HighlightFrame, new Color(1f, 0.86f, 0.28f, 1f), Image.Type.Sliced, false);
            Stretch(heroRing.rectTransform, -5f);
            heroRing.gameObject.SetActive(false);
            // Badge hien thi LEVEL hien tai cua Hero ngay goc duoi-phai Avatar!
            Image heroLvBg = MakeImage(heroFrame.transform, "HeroLvBadge", s.Panel, new Color(0.08f, 0.06f, 0.10f, 0.92f), Image.Type.Sliced);
            Anchor(heroLvBg.rectTransform, 0.44f, 0.03f, 0.97f, 0.31f);
            Text heroLvTxt = MakeText(heroLvBg.transform, "LvText", "LV.1", 15, new Color(1f, 0.92f, 0.36f, 1f), TextAnchor.MiddleCenter, true, true, true);
            Stretch(heroLvTxt.rectTransform, 1f);
            heroLvTxt.fontStyle = FontStyle.Bold;

            // Thanh AUTO SPAWN (chi hien tien do tu dong spawn, da bo co che bam Tap Spawn!)
            Image spawnBg = MakeImage(safe, "SpawnBar", s.PillTrack, Color.white, Image.Type.Sliced);
            Anchor(spawnBg.rectTransform, 0.150f, 0.4375f, 0.500f, 0.4725f);
            Image spawnFillImg = MakeImage(spawnBg.transform, "Fill", s.Panel, new Color(0.24f, 0.78f, 0.34f, 0.90f), Image.Type.Sliced);
            Anchor(spawnFillImg.rectTransform, 0f, 0f, 0.6f, 1f, 4f, 4f, 4f, 4f);
            RectTransform spawnFill = spawnFillImg.rectTransform;
            Text spawnText = MakeText(spawnBg.transform, "Label", "TỰ SINH THÁP  5.0s", 19, Color.white, TextAnchor.MiddleCenter, true, true, true);
            spawnText.fontStyle = FontStyle.Bold;
            Stretch(spawnText.rectTransform, 4f);

            // Thanh AUTO MERGE (BO TRON CON NHONG HOAN HAO, nen den khoi mo dong bo thanh Wave!)
            Image autoBg = MakeImage(safe, "AutoMergeBar", s.PillTrack, Color.white, Image.Type.Sliced);
            Anchor(autoBg.rectTransform, 0.150f, 0.4000f, 0.500f, 0.4340f);
            Image autoFillImg = MakeImage(autoBg.transform, "Fill", s.Panel, new Color(0.96f, 0.66f, 0.20f, 0.92f), Image.Type.Sliced);
            Anchor(autoFillImg.rectTransform, 0f, 0f, 0.001f, 1f, 4f, 4f, 4f, 4f);
            RectTransform autoFill = autoFillImg.rectTransform;
            Text autoText = MakeText(autoBg.transform, "Label", "TỰ GHÉP", 19, Color.white, TextAnchor.MiddleCenter, true, true, true);
            autoText.fontStyle = FontStyle.Bold;
            Stretch(autoText.rectTransform, 4f);

            // ---- O THONG SO THAP / HERO (Dong bo style den mo nhu thanh Wave, dat ngay BEN TRAI nut NEXT MAP!) ----
            Image unitInfoPanel = MakeImage(safe, "UnitInfoPanel", s.Panel, darkPill, Image.Type.Sliced, true);   // bang nho gon CHO CU (canh thanh Tu sinh / Tu ghep)
            Anchor(unitInfoPanel.rectTransform, 0.505f, 0.400f, 0.865f, 0.4725f);   // cung hang voi 2 thanh, tren cung ben canh o ky nang
            RectTransform infoContent = MakeNode("Content", unitInfoPanel.transform);
            Stretch(infoContent);   // nam CUNG HANG voi UI day, ngay canh thanh Tu sinh / Tu ghep

            Image infoMedallion = MakeImage(infoContent, "Medallion", s.CircleMedallion, Color.white, Image.Type.Simple);
            Anchor(infoMedallion.rectTransform, -0.07f, -0.10f, 0.20f, 1.10f);
            infoMedallion.preserveAspect = true;
            Image infoPortrait = MakeImage(infoMedallion.transform, "Portrait", s.Towers[0], Color.white);
            Anchor(infoPortrait.rectTransform, 0.17f, 0.20f, 0.83f, 0.80f);   // anh VUONG nam gon trong the tron phia sau
            infoPortrait.preserveAspect = true;

            Text infoName = MakeText(infoContent, "Name", "NỎ THẦN  LV.1", 24, Color.white, TextAnchor.MiddleLeft, true, true, true);
            infoName.fontStyle = FontStyle.Bold;
            Anchor(infoName.rectTransform, 0.21f, 0.68f, 0.70f, 0.98f);

            Text infoSub = MakeText(infoContent, "Sub", "<Vật lý>", 18, new Color(1f, 0.88f, 0.36f, 1f), TextAnchor.MiddleLeft, true, true, false);
            Anchor(infoSub.rectTransform, 0.70f, 0.68f, 0.90f, 0.98f);

            // 4 Chi so kem Icon Pixel-Art (2 hang x 2 cot gon sac nhu anh mau!)
            Image st1Ico = MakeImage(infoContent, "Stat1Ico", s.IconStatSword, Color.white);
            Anchor(st1Ico.rectTransform, 0.21f, 0.37f, 0.28f, 0.65f); st1Ico.preserveAspect = true;
            Text st1Txt = MakeText(infoContent, "Stat1Txt", "20", 21, Color.white, TextAnchor.MiddleLeft, true, true, true);
            st1Txt.fontStyle = FontStyle.Bold;
            Anchor(st1Txt.rectTransform, 0.28f, 0.35f, 0.60f, 0.67f);

            Image st2Ico = MakeImage(infoContent, "Stat2Ico", s.IconStatSpeed, Color.white);
            Anchor(st2Ico.rectTransform, 0.60f, 0.37f, 0.67f, 0.65f); st2Ico.preserveAspect = true;
            Text st2Txt = MakeText(infoContent, "Stat2Txt", "Nhanh", 21, Color.white, TextAnchor.MiddleLeft, true, true, true);
            st2Txt.fontStyle = FontStyle.Bold;
            Anchor(st2Txt.rectTransform, 0.67f, 0.35f, 0.99f, 0.67f);

            Image st3Ico = MakeImage(infoContent, "Stat3Ico", s.IconStatTarget, Color.white);
            Anchor(st3Ico.rectTransform, 0.21f, 0.04f, 0.28f, 0.32f); st3Ico.preserveAspect = true;
            Text st3Txt = MakeText(infoContent, "Stat3Txt", "Gần", 21, Color.white, TextAnchor.MiddleLeft, true, true, true);
            st3Txt.fontStyle = FontStyle.Bold;
            Anchor(st3Txt.rectTransform, 0.28f, 0.02f, 0.60f, 0.34f);

            Image st4Ico = MakeImage(infoContent, "Stat4Ico", s.IconStatShield, Color.white);
            Anchor(st4Ico.rectTransform, 0.60f, 0.04f, 0.67f, 0.32f); st4Ico.preserveAspect = true;
            Text st4Txt = MakeText(infoContent, "Stat4Txt", "DPS 30", 20, new Color(0.86f, 0.94f, 1f, 1f), TextAnchor.MiddleLeft, true, true, true);
            st4Txt.fontStyle = FontStyle.Bold;
            Anchor(st4Txt.rectTransform, 0.67f, 0.02f, 0.99f, 0.34f);

            Image infoCloseImg = MakeImage(unitInfoPanel.transform, "CloseInfo", s.CircleButton, new Color(0.86f, 0.16f, 0.16f, 1f), Image.Type.Simple, true);   // nut X tron mau do
            Place(infoCloseImg.rectTransform, 0.965f, 0.86f, 44f, 44f);
            infoCloseImg.preserveAspect = true;
            Button infoCloseBtn = infoCloseImg.gameObject.AddComponent<Button>();
            infoCloseBtn.targetGraphic = infoCloseImg;
            Text infoCloseTxt = MakeText(infoCloseImg.transform, "X", "X", 16, Color.white, TextAnchor.MiddleCenter, false, false, true);
            infoCloseTxt.fontStyle = FontStyle.Bold;
            Stretch(infoCloseTxt.rectTransform);

            unitInfoPanel.gameObject.SetActive(false);

            // ---- GOC DUOI-PHAI: NEXT MAP | AD x2 | Nut AUTO HINH TRON | Nut SKILL HINH TRON ----
            Text nextPhaseLabel;
            Button nextPhaseButton = MakeButton(safe, "NextPhaseButton", "MÀN TIẾP", new Color(0.95f, 0.72f, 0.12f, 1f), 20, out nextPhaseLabel);
            Anchor((RectTransform)nextPhaseButton.transform, 0.80f, 0.480f, 0.985f, 0.523f);   // ngay TREN o skill
            nextPhaseLabel.fontStyle = FontStyle.Bold;
            nextPhaseButton.gameObject.SetActive(false);

            Text adBoostLabel;
            Button adBoostButton = MakeButton(safe, "AdBoostButton", "AD x2", darkPill, 19, out adBoostLabel);
            Anchor((RectTransform)adBoostButton.transform, 0.020f, 0.755f, 0.108f, 0.805f);   // cot trai, ngay DUOI nut Nhiem vu
            adBoostLabel.fontStyle = FontStyle.Bold;
            // Icon quang cao (tivi + play + nhan AD) ben trai, chu "x2" ben phai
            Image adIcon = MakeImage(adBoostButton.transform, "Icon", s.IconAd, Color.white, Image.Type.Simple, false);
            Anchor(adIcon.rectTransform, 0.04f, 0.06f, 0.50f, 0.94f);
            adIcon.preserveAspect = true;
            Anchor(adBoostLabel.rectTransform, 0.48f, 0.04f, 0.98f, 0.96f);
            adBoostLabel.text = "x2";

            // Nut AUTO HINH TRON nho gon ben canh nut SKILL
            Image autoSkillImg = MakeImage(safe, "AutoSkillButton", s.CircleButton, new Color(0.26f, 0.28f, 0.36f, 0.92f), Image.Type.Simple, true);
            Place(autoSkillImg.rectTransform, 0.915f, 0.568f, 64f, 64f);   // tren o ky nang, cao hon nut MAN TIEP de khong de nhau
            autoSkillImg.preserveAspect = true;
            Button autoSkillButton = autoSkillImg.gameObject.AddComponent<Button>();
            autoSkillButton.targetGraphic = autoSkillImg;
            Text autoSkillLabel = MakeText(autoSkillImg.transform, "Label", "TỰ ĐỘNG\nTẮT", 14, Color.white, TextAnchor.MiddleCenter, true, true, true);
            autoSkillLabel.fontStyle = FontStyle.Bold;
            Stretch(autoSkillLabel.rectTransform, 10f);

            // Nut SKILL HINH TRON noi bat goc Duoi-Phai
            Image skillImg = MakeImage(safe, "SkillButton", s.CircleButton, new Color(0.28f, 0.32f, 0.40f, 0.94f), Image.Type.Simple, true);
            Place(skillImg.rectTransform, 0.915f, 0.436f, 84f, 84f);
            skillImg.preserveAspect = true;
            Button skillButton = skillImg.gameObject.AddComponent<Button>();
            skillButton.targetGraphic = skillImg;
            // Icon ky nang cua tuong dang chon (doi theo SelectedHero luc chay)
            Image skillIcon = MakeImage(skillImg.transform, "SkillIcon", s.SkillIcons[0], Color.white, Image.Type.Simple, false);
            Anchor(skillIcon.rectTransform, 0.14f, 0.20f, 0.86f, 0.92f);
            skillIcon.preserveAspect = true;
            // Lop toi quay tron phu giam dan theo thoi gian hoi chieu
            Image skillCooldown = MakeImage(skillImg.transform, "CooldownFill", s.CircleButton, new Color(0f, 0f, 0f, 0.62f), Image.Type.Filled, false);
            skillCooldown.fillMethod = Image.FillMethod.Radial360;
            skillCooldown.fillOrigin = (int)Image.Origin360.Top;
            skillCooldown.fillClockwise = false;
            skillCooldown.fillAmount = 0.5f;
            Stretch(skillCooldown.rectTransform, 4f);
            Text skillBtnLabel = MakeText(skillImg.transform, "Label", "50%", 17, Color.white, TextAnchor.MiddleCenter, true, true, true);
            skillBtnLabel.fontStyle = FontStyle.Bold;
            Anchor(skillBtnLabel.rectTransform, 0.04f, -0.02f, 0.96f, 0.28f);

            // ---- Pop-up Drawer Nang Cap phong cach Nau Ca Cao Phang + Ruy-Bang Xanh La Tuoi + Nut X tron! ----
            // Khung go TRAN RA NGOAI man hinh 60px moi ben (het vien kem o 2 mep); noi dung ben trong van nam gon trong man hinh
            Image upgradeFrameBg = MakeImage(root, "UpgradeFrameBg", s.WoodFrame, Color.white, Image.Type.Sliced, false);
            Anchor(upgradeFrameBg.rectTransform, 0f, 0.095f, 1f, 0.382f);
            upgradeFrameBg.rectTransform.offsetMin = new Vector2(-60f, 0f);
            upgradeFrameBg.rectTransform.offsetMax = new Vector2(60f, 0f);
            Image upgrades = MakeImage(root, "UpgradeDrawer", null, new Color(1f, 1f, 1f, 0f), Image.Type.Simple, true);
            Anchor(upgrades.rectTransform, 0f, 0.095f, 1f, 0.382f);
            upgrades.rectTransform.offsetMin = Vector2.zero;   // vua khit be rong man hinh, khong cat noi dung o 2 mep
            upgrades.rectTransform.offsetMax = Vector2.zero;

            Image drawerRibbon = MakeImage(upgrades.transform, "TitleRibbon", s.RibbonBanner, Color.white, Image.Type.Sliced);
            Anchor(drawerRibbon.rectTransform, 0.03f, 0.862f, 0.50f, 0.992f);   // nam GON trong tab, khong tran len ban do
            Text drawerTitle = MakeText(drawerRibbon.transform, "DrawerTitle", "NÂNG CẤP", 28, Color.white, TextAnchor.MiddleCenter, false, true, true);
            Anchor(drawerTitle.rectTransform, 0.16f, 0.14f, 0.84f, 0.88f);
            drawerTitle.fontStyle = FontStyle.Bold;

            Button closeDrawerBtn = MakeCloseSeal(upgrades.transform, "CloseDrawer");
            closeDrawerBtn.gameObject.SetActive(false);   // tab NANG CAP luon mo mac dinh -> khong can nut dong

            Text buyModeLabel;
            Button buyModeBtn = MakeButton(upgrades.transform, "BuyMode", "MUA: x1", RoyalBlue, 22, out buyModeLabel);
            Anchor((RectTransform)buyModeBtn.transform, 0.53f, 0.852f, 0.84f, 0.935f);
            buyModeLabel.fontStyle = FontStyle.Bold;

            Image upgInset = MakeImage(upgrades.transform, "ListInset", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(upgInset.rectTransform, 0.03f, 0.03f, 0.97f, 0.835f);

            RectTransform viewport = MakeNode("Viewport", upgInset.transform);
            Anchor(viewport, 0f, 0f, 1f, 1f, 8f, 8f, 8f, 8f);
            viewport.gameObject.AddComponent<RectMask2D>();

            RectTransform content = MakeNode("Content", viewport);
            content.anchorMin = Vector2.zero;   // rows DAN DEU het chieu cao khung (4 dong khong de thua cho tren man dai)
            content.anchorMax = Vector2.one;
            content.pivot = new Vector2(0.5f, 0.5f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;
            var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 6f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = true;

            var scroll = upgInset.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40f;

            // ---- TAB thu 2 trong bang NANG CAP: CO VAT (6 co vat vinh vien, mua bang Kim Cuong / Gem Tim, khong can vao Cua Hang) ----
            drawerRibbon.gameObject.SetActive(false);
            Button tabUpgBtn = MakeDrawerTab(upgrades.transform, "TabUpgrade", "NÂNG CẤP", s.IconUpdate, new Color(1f, 0.70f, 0.14f, 1f), 0.03f, 0.255f, s);
            Button tabRelBtn = MakeDrawerTab(upgrades.transform, "TabRelic", "CỔ VẬT", s.Relics[4], new Color(0.62f, 0.38f, 0.98f, 1f), 0.265f, 0.49f, s);

            Image relicInset = MakeImage(upgrades.transform, "RelicInset", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(relicInset.rectTransform, 0.03f, 0.03f, 0.97f, 0.835f);
            RectTransform relicViewport = MakeNode("Viewport", relicInset.transform);
            Anchor(relicViewport, 0f, 0f, 1f, 1f, 8f, 8f, 8f, 8f);
            relicViewport.gameObject.AddComponent<RectMask2D>();
            RectTransform relicContent = MakeNode("Content", relicViewport);
            relicContent.anchorMin = new Vector2(0f, 1f);
            relicContent.anchorMax = new Vector2(1f, 1f);
            relicContent.pivot = new Vector2(0.5f, 1f);
            relicContent.anchoredPosition = Vector2.zero;
            relicContent.sizeDelta = Vector2.zero;
            var relicVlg = relicContent.gameObject.AddComponent<VerticalLayoutGroup>();
            relicVlg.spacing = 6f;
            relicVlg.childControlWidth = true;
            relicVlg.childControlHeight = true;
            relicVlg.childForceExpandWidth = true;
            relicVlg.childForceExpandHeight = false;
            var relicFitter = relicContent.gameObject.AddComponent<ContentSizeFitter>();
            relicFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var relicScroll = relicInset.gameObject.AddComponent<ScrollRect>();
            relicScroll.viewport = relicViewport;
            relicScroll.content = relicContent;
            relicScroll.horizontal = false;
            relicScroll.vertical = true;
            relicScroll.movementType = ScrollRect.MovementType.Clamped;
            relicScroll.scrollSensitivity = 40f;

            var hudRelicLv = new Text[GameBalance.TowerRelicCount];
            var hudRelicBonus = new Text[GameBalance.TowerRelicCount];
            var hudRelicBtn = new Button[GameBalance.TowerRelicCount];
            var hudRelicBtnLbl = new Text[GameBalance.TowerRelicCount];
            for (int r = 0; r < GameBalance.TowerRelicCount; r++)
            {
                TowerRelicDef rdef = GameBalance.TowerRelics[r];
                Image rcard = MakeImage(relicContent, "RelicRow" + r, CreamCardSprite != null ? CreamCardSprite : PanelSprite, Color.white, Image.Type.Sliced);
                var rle = rcard.gameObject.AddComponent<LayoutElement>();
                rle.minHeight = 92f;
                rle.preferredHeight = 92f;
                Image rico = MakeImage(rcard.transform, "Ico", s.Relics[r], Color.white);
                Anchor(rico.rectTransform, 0.015f, 0.10f, 0.135f, 0.90f);
                rico.preserveAspect = true;
                Text rname = MakeText(rcard.transform, "Name", rdef.Name, 25, BrownInk, TextAnchor.MiddleLeft, false, true);
                Anchor(rname.rectTransform, 0.15f, 0.52f, 0.52f, 0.94f);
                rname.fontStyle = FontStyle.Bold;
                Text rlv = MakeText(rcard.transform, "Lv", "LV.0/20", 21, new Color(0.62f, 0.34f, 0.04f, 1f), TextAnchor.MiddleLeft, false, true);
                Anchor(rlv.rectTransform, 0.52f, 0.52f, 0.69f, 0.94f);
                rlv.fontStyle = FontStyle.Bold;
                Text rbon = MakeText(rcard.transform, "Bonus", rdef.BonusDesc(1), 21, new Color(0.10f, 0.45f, 0.14f, 1f), TextAnchor.MiddleLeft, false, true);
                Anchor(rbon.rectTransform, 0.15f, 0.06f, 0.69f, 0.52f);
                rbon.fontStyle = FontStyle.Bold;
                Text rbl;
                Button rbtn = MakeButton(rcard.transform, "BuyBtn", rdef.BaseCost.ToString(), rdef.UsePurpleGem ? RoyalPurple : Green, 22, out rbl);
                AddPriceIcon(rbtn, rbl, rdef.UsePurpleGem ? s.IconPurpleGem : s.Gem);
                Anchor((RectTransform)rbtn.transform, 0.71f, 0.14f, 0.985f, 0.86f);
                rbl.fontStyle = FontStyle.Bold;
                hudRelicLv[r] = rlv; hudRelicBonus[r] = rbon; hudRelicBtn[r] = rbtn; hudRelicBtnLbl[r] = rbl;
            }
            relicInset.gameObject.SetActive(false);

            // Bang NANG CAP chi hien cac chi so chung; dong "Rieng man" (ChapterSpecial, cuoi enum) da bi go khoi giao dien
            var rows = new UpgradeRowView[(int)UpgradeId.ChapterSpecial];
            for (int r = 0; r < rows.Length; r++)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(rowPrefab, content);
                go.name = "UpgradeRow" + r;
                rows[r] = go.GetComponent<UpgradeRowView>();
                PreviewRow(go, r);
            }
            upgrades.gameObject.SetActive(false);

            // ---- Lop Huong dan tan thu (Spotlight Cutout + Khung sang vang + Ngon tay tro) - nam TREN CUNG ----
            RectTransform tutOverlay = MakeNode("TutorialOverlay", root); // phu toi ca phan tai tho tren man dai
            Stretch(tutOverlay);

            Color dimColor = new Color(0.02f, 0.04f, 0.08f, 0.78f);
            Image dimTop = MakeImage(tutOverlay, "DimTop", null, dimColor, Image.Type.Simple, true);
            Image dimBottom = MakeImage(tutOverlay, "DimBottom", null, dimColor, Image.Type.Simple, true);
            Image dimLeft = MakeImage(tutOverlay, "DimLeft", null, dimColor, Image.Type.Simple, true);
            Image dimRight = MakeImage(tutOverlay, "DimRight", null, dimColor, Image.Type.Simple, true);

            Image tutHighlight = MakeImage(tutOverlay, "HighlightFrame", s.HighlightFrame, new Color(1f, 0.88f, 0.22f, 1f), Image.Type.Sliced, false);

            Image tutBanner = MakeImage(tutOverlay, "TutorialBanner", s.Panel, new Color(0.10f, 0.11f, 0.13f, 0.94f), Image.Type.Sliced, true);
            Anchor(tutBanner.rectTransform, 0.06f, 0.60f, 0.94f, 0.725f);

            // Tieu de buoc (vang) + noi dung (trang) + nut phu (BO QUA / NHAN QUA)
            Text tutTitle = MakeText(tutBanner.transform, "TutTitle", "1/7  •  THÁP TỰ SINH", 24, new Color(1f, 0.88f, 0.30f, 1f), TextAnchor.MiddleLeft, true, false);
            Anchor(tutTitle.rectTransform, 0.035f, 0.64f, 0.965f, 0.95f);
            tutTitle.fontStyle = FontStyle.Bold;
            Text tutStepCount = MakeText(tutBanner.transform, "TutStepCount", "1/8", 24, new Color(0.84f, 0.86f, 0.92f, 0.85f), TextAnchor.MiddleRight, true, false);
            Anchor(tutStepCount.rectTransform, 0.70f, 0.64f, 0.965f, 0.95f);
            tutStepCount.fontStyle = FontStyle.Bold;
            tutTitle.rectTransform.anchorMax = new Vector2(0.70f, tutTitle.rectTransform.anchorMax.y);
            Text tutHintTxt = MakeText(tutBanner.transform, "TutHint", "CHẠM BẤT KỲ ĐÂU ĐỂ TIẾP TỤC", 20, new Color(1f, 0.92f, 0.48f, 1f), TextAnchor.MiddleRight, true, false);
            Anchor(tutHintTxt.rectTransform, 0.30f, 0.02f, 0.965f, 0.20f);
            tutHintTxt.fontStyle = FontStyle.Bold;
            tutHintTxt.gameObject.SetActive(false);

            Text tutText = MakeText(tutBanner.transform, "TutText", "", 29, Color.white, TextAnchor.MiddleLeft, false, true);
            Anchor(tutText.rectTransform, 0.035f, 0.04f, 0.73f, 0.66f);
            tutText.fontStyle = FontStyle.Bold;

            Text tutActionLabel;
            Button tutActionBtn = MakeButton(tutBanner.transform, "TutAction", "BỎ QUA", Orange, 22, out tutActionLabel);
            Anchor((RectTransform)tutActionBtn.transform, 0.75f, 0.14f, 0.97f, 0.62f);
            tutActionLabel.fontStyle = FontStyle.Bold;

            Image tutHand = MakeImage(tutOverlay, "HandPointer", s.Hand, Color.white, Image.Type.Simple, false);
            Place(tutHand.rectTransform, 0.5f, 0.1f, 112f, 126f);

            tutOverlay.gameObject.SetActive(false);

            // ---- GOI Y CUA TUONG hien len dau man hinh (khung sang + ngon tay + hop thoai, khong chan thao tac) ----
            Image hintFrameImg = MakeImage(safe, "HintFrame", s.HighlightFrame, new Color(1f, 0.88f, 0.22f, 1f), Image.Type.Sliced, false);
            hintFrameImg.gameObject.SetActive(false);
            Image hintHandImg = MakeImage(safe, "HintHand", s.Hand, Color.white, Image.Type.Simple, false);
            Place(hintHandImg.rectTransform, 0.5f, 0.5f, 88f, 99f);
            hintHandImg.gameObject.SetActive(false);
            // Bong bong thoai nho tren dau Tuong: nen kem, chu den nho gon (vi tri dat luc chay theo vi tri Tuong)
            Image hintBannerImg = MakeImage(safe, "HeroHintBanner", s.DarkWoodInset, new Color(0.16f, 0.10f, 0.12f, 0.97f), Image.Type.Sliced, true);
            Anchor(hintBannerImg.rectTransform, 0.375f, 0.40f, 0.625f, 0.505f);
            Button hintDismissBtn = hintBannerImg.gameObject.AddComponent<Button>();
            hintDismissBtn.transition = Selectable.Transition.None;
            Image hintAvatarImg = MakeImage(hintBannerImg.transform, "HeroAvatar", s.HeroAvatars[0], Color.white, Image.Type.Simple, false);
            Anchor(hintAvatarImg.rectTransform, 0.012f, 0.08f, 0.15f, 0.92f);
            hintAvatarImg.preserveAspect = true;
            hintAvatarImg.gameObject.SetActive(false);   // bong bong nho: khong can anh tuong
            Text hintTextTxt = MakeText(hintBannerImg.transform, "HintText", "", 26, new Color(1f, 0.95f, 0.80f, 1f), TextAnchor.MiddleCenter, true, true);
            Anchor(hintTextTxt.rectTransform, 0.04f, 0.04f, 0.96f, 0.96f);
            hintTextTxt.fontStyle = FontStyle.Bold;
            hintTextTxt.resizeTextForBestFit = true;
            hintTextTxt.resizeTextMinSize = 18;
            hintTextTxt.resizeTextMaxSize = 26;
            hintTextTxt.fontStyle = FontStyle.Bold;
            hintBannerImg.gameObject.SetActive(false);

            // ---- HOP HOI THOAI SIR ALDRIC HUONG DAN & SPOTLIGHT TOI MAN HINH (v69 - Bo nut NEXT, an bat ky dau de tiep tuc!) ----
            RectTransform dlgOverlay = MakeNode("HeroDialogueOverlay", root);
            Stretch(dlgOverlay);

            Color dlgDimCol = new Color(0.01f, 0.01f, 0.03f, 0.78f);
            Image dlgDimTop = MakeImage(dlgOverlay, "DimTop", null, dlgDimCol, Image.Type.Simple, true);
            Image dlgDimBottom = MakeImage(dlgOverlay, "DimBottom", null, dlgDimCol, Image.Type.Simple, true);
            Image dlgDimLeft = MakeImage(dlgOverlay, "DimLeft", null, dlgDimCol, Image.Type.Simple, true);
            Image dlgDimRight = MakeImage(dlgOverlay, "DimRight", null, dlgDimCol, Image.Type.Simple, true);

            Image dlgHighlight = MakeImage(dlgOverlay, "HighlightFrame", s.HighlightFrame, new Color(1f, 0.88f, 0.22f, 1f), Image.Type.Sliced, false);
            dlgHighlight.gameObject.SetActive(false);

            // Hop hoi thoai CUNG KIEU hop huong dan dau: nen panel toi, tieu de vang, chu trang to, nut/goi y nho
            Image dlgBox = MakeImage(dlgOverlay, "DialogueBox", s.Panel, new Color(0.10f, 0.11f, 0.13f, 0.94f), Image.Type.Sliced, true);
            Anchor(dlgBox.rectTransform, 0.04f, 0.105f, 0.96f, 0.345f);

            Image dlgAvaFrame = MakeImage(dlgBox.transform, "AvatarFrame", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(dlgAvaFrame.rectTransform, 0.018f, 0.11f, 0.148f, 0.89f);
            Image dlgAva = MakeImage(dlgAvaFrame.transform, "HeroAvatar", s.HeroAvatars[0], Color.white);
            Stretch(dlgAva.rectTransform, 6f);
            dlgAva.preserveAspect = true;
            dlgAvaFrame.gameObject.SetActive(false);   // khong dung chan dung nua (giong hop huong dan dau)

            Text dlgSpeaker = MakeText(dlgBox.transform, "SpeakerName", StoryScript.CommanderTitle, 26, new Color(1f, 0.88f, 0.30f, 1f), TextAnchor.MiddleLeft, true, false, true);
            Anchor(dlgSpeaker.rectTransform, 0.035f, 0.78f, 0.72f, 0.96f);
            dlgSpeaker.fontStyle = FontStyle.Bold;

            Text dlgStep = MakeText(dlgBox.transform, "StepCount", "1/4", 24, new Color(0.84f, 0.86f, 0.92f, 0.85f), TextAnchor.MiddleRight, true, false, true);
            Anchor(dlgStep.rectTransform, 0.72f, 0.78f, 0.965f, 0.96f);
            dlgStep.fontStyle = FontStyle.Bold;

            Text dlgBody = MakeText(dlgBox.transform, "DialogueBody", string.Empty, 34, Color.white, TextAnchor.MiddleLeft, true, true, false);
            Anchor(dlgBody.rectTransform, 0.035f, 0.20f, 0.965f, 0.78f);
            dlgBody.lineSpacing = 1.05f;
            dlgBody.fontStyle = FontStyle.Bold;
            dlgBody.resizeTextForBestFit = true;
            dlgBody.resizeTextMinSize = 22;
            dlgBody.resizeTextMaxSize = 34;

            Text dlgTapHint = MakeText(dlgBox.transform, "TapHint", "CHẠM ĐỂ TIẾP TỤC", 20, new Color(1f, 0.92f, 0.48f, 1f), TextAnchor.MiddleRight, true, false, true);
            Anchor(dlgTapHint.rectTransform, 0.50f, 0.03f, 0.965f, 0.19f);
            dlgTapHint.fontStyle = FontStyle.Bold;

            Image dlgHand = MakeImage(dlgOverlay, "HandPointer", s.Hand, Color.white, Image.Type.Simple, false);
            Place(dlgHand.rectTransform, 0.5f, 0.5f, 96f, 108f);
            dlgHand.gameObject.SetActive(false);

            // Nut trong suot phu toan man hinh -> cham bat ky dau de tiep tuc (bo han nut NEXT!)
            Image dlgTapImg = MakeImage(dlgOverlay, "TapAnywhere", null, Color.clear, Image.Type.Simple, true);
            Stretch(dlgTapImg.rectTransform);
            Button dlgTapBtn = dlgTapImg.gameObject.AddComponent<Button>();
            dlgTapBtn.transition = Selectable.Transition.None;

            dlgOverlay.gameObject.SetActive(false);

            // ---- MAN HINH LOADING COT TRUYEN CHUYEN MAP (v68) ----
            Image mapLoadOverlay = MakeImage(root, "MapLoadingOverlay", null, new Color(0.05f, 0.04f, 0.07f, 1f), Image.Type.Simple, true);
            Stretch(mapLoadOverlay.rectTransform);

            Image mapLoadBg = MakeImage(mapLoadOverlay.transform, "MapPreviewBg", s.MapSprites[0], new Color(0.55f, 0.55f, 0.62f, 1f), Image.Type.Simple, false);
            Stretch(mapLoadBg.rectTransform);

            Image mapLoadVignette = MakeImage(mapLoadOverlay.transform, "Vignette", null, new Color(0.06f, 0.04f, 0.08f, 0.56f), Image.Type.Simple, false);
            Stretch(mapLoadVignette.rectTransform);

            // ---- CANH HANH TRINH: Tuong dang cam di tren duong toi cong thanh cua man ke tiep ----
            // Canh phim TOAN MAN HINH: troi > vat the tren troi > may > doi xa > hang cay > con duong > chi tiet rieng map > bang chi duong > tuong > hat
            // (moi dai tile cao = chieu cao texture x 6 don vi canvas)
            RectTransform journeyBand = MakeNode("JourneyScene", mapLoadOverlay.transform);
            Stretch(journeyBand);

            Image jSky = MakeImage(journeyBand, "Sky", s.TransSky[0], Color.white, Image.Type.Simple, false);
            Stretch(jSky.rectTransform);
            Image jFar = MakeImage(journeyBand, "Far", s.TransFar[0], Color.white, Image.Type.Simple, false);
            jFar.rectTransform.anchorMin = new Vector2(0.11f, 0.80f);
            jFar.rectTransform.anchorMax = new Vector2(0.11f, 0.80f);
            jFar.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            jFar.rectTransform.sizeDelta = new Vector2(384f, 384f);
            jFar.rectTransform.anchoredPosition = Vector2.zero;
            RawImage jClouds = MakeTileStrip(journeyBand, "Clouds", 720f, 192f, s.TransClouds[0]);
            RawImage jHills = MakeTileStrip(journeyBand, "Hills", 176f, 288f, s.TransHills[0]);
            RawImage jTrees = MakeTileStrip(journeyBand, "Trees", 170f, 288f, s.TransTrees[0]);
            RawImage jRoad = MakeTileStrip(journeyBand, "Road", 0f, 192f, s.TransRoad[0]);
            RawImage jProps = MakeTileStrip(journeyBand, "Props", 156f, 240f, s.TransProps[0]);

            // Bang chi duong go o diem den (thay cho cong thanh): ghi ten man ke tiep
            Image jSign = MakeImage(journeyBand, "Sign", s.TransSign, Color.white, Image.Type.Simple, false);
            jSign.rectTransform.anchorMin = new Vector2(0.90f, 0f);
            jSign.rectTransform.anchorMax = new Vector2(0.90f, 0f);
            jSign.rectTransform.pivot = new Vector2(0.5f, 0f);
            jSign.rectTransform.sizeDelta = new Vector2(192f, 288f);
            jSign.rectTransform.anchoredPosition = new Vector2(0f, 70f);
            Text jSignLabel = MakeText(journeyBand, "SignLabel", "MÀN 2", 26, new Color(0.22f, 0.12f, 0.06f, 1f), TextAnchor.MiddleCenter, false, false, true);
            jSignLabel.rectTransform.anchorMin = new Vector2(0.90f, 0f);
            jSignLabel.rectTransform.anchorMax = new Vector2(0.90f, 0f);
            jSignLabel.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            jSignLabel.rectTransform.sizeDelta = new Vector2(150f, 90f);
            jSignLabel.rectTransform.anchoredPosition = new Vector2(0f, 70f + 210f);
            jSignLabel.fontStyle = FontStyle.Bold;

            Image jShadow = MakeImage(journeyBand, "HeroShadow", s.Shadow, new Color(0f, 0f, 0f, 0.55f), Image.Type.Simple, false);
            jShadow.rectTransform.anchorMin = new Vector2(0.1f, 0f);
            jShadow.rectTransform.anchorMax = new Vector2(0.1f, 0f);
            jShadow.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            jShadow.rectTransform.sizeDelta = new Vector2(230f, 60f);
            jShadow.rectTransform.anchoredPosition = new Vector2(0f, 62f);
            Image jHero = MakeImage(journeyBand, "JourneyHero", s.HeroAvatars[0], Color.white, Image.Type.Simple, false);
            jHero.rectTransform.anchorMin = new Vector2(0.1f, 0f);
            jHero.rectTransform.anchorMax = new Vector2(0.1f, 0f);
            jHero.rectTransform.pivot = new Vector2(0.5f, 0f);
            jHero.rectTransform.sizeDelta = new Vector2(320f, 320f);
            jHero.rectTransform.anchoredPosition = new Vector2(0f, 56f);
            jHero.preserveAspect = true;

            // Hat hieu ung theo map (tuyet / dom dom / tan lua / bui / buom) - HudScreen.UpdateJourney dieu khien
            RectTransform partRoot = MakeNode("Particles", journeyBand);
            Stretch(partRoot);
            var jParts = new Image[44];
            for (int pi = 0; pi < jParts.Length; pi++)
            {
                Image pimg = MakeImage(partRoot, "P" + pi, s.TransParticle, Color.white, Image.Type.Simple, false);
                pimg.rectTransform.anchorMin = new Vector2(0f, 0f);
                pimg.rectTransform.anchorMax = new Vector2(0f, 0f);
                pimg.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                pimg.rectTransform.sizeDelta = new Vector2(12f, 12f);
                pimg.gameObject.SetActive(false);
                jParts[pi] = pimg;
            }

            Image mapStoryCard = MakeImage(mapLoadOverlay.transform, "StoryCard", s.WoodFrame, Color.white, Image.Type.Sliced, true);
            Anchor(mapStoryCard.rectTransform, 0.16f, 0.52f, 0.84f, 0.975f);

            Image mapRibbon = MakeImage(mapStoryCard.transform, "ChapterRibbon", s.RibbonBanner, Color.white, Image.Type.Sliced);
            Anchor(mapRibbon.rectTransform, 0.24f, 0.885f, 0.76f, 1.035f);
            Text mapLoadChapter = MakeText(mapRibbon.transform, "ChapterTag", "CHƯƠNG I  •  MÀN 1", 24, Color.white, TextAnchor.MiddleCenter, true, false, true);
            Anchor(mapLoadChapter.rectTransform, 0.06f, 0.12f, 0.94f, 0.88f);
            mapLoadChapter.fontStyle = FontStyle.Bold;

            Text mapLoadTitle = MakeText(mapStoryCard.transform, "MapTitle", "ĐỒNG XANH", 44, new Color(1f, 0.91f, 0.42f, 1f), TextAnchor.MiddleCenter, true, false, true);
            Anchor(mapLoadTitle.rectTransform, 0.08f, 0.735f, 0.92f, 0.875f);
            mapLoadTitle.fontStyle = FontStyle.Bold;

            Image mapHeroFrame = MakeImage(mapStoryCard.transform, "NarratorFrame", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(mapHeroFrame.rectTransform, 0.045f, 0.295f, 0.265f, 0.715f);
            Image mapLoadHeroAva = MakeImage(mapHeroFrame.transform, "NarratorAvatar", s.HeroAvatars[0], Color.white);
            Anchor(mapLoadHeroAva.rectTransform, 0.06f, 0.19f, 0.94f, 0.95f);
            mapLoadHeroAva.preserveAspect = true;
            Text mapLoadHeroName = MakeText(mapHeroFrame.transform, "NarratorName", "ALDRIC", 15, Ink, TextAnchor.MiddleCenter, false, false, true);
            Anchor(mapLoadHeroName.rectTransform, 0.04f, 0.02f, 0.96f, 0.18f);
            mapLoadHeroName.fontStyle = FontStyle.Bold;

            Image mapLoreBox = MakeImage(mapStoryCard.transform, "LoreBox", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(mapLoreBox.rectTransform, 0.290f, 0.295f, 0.955f, 0.715f);
            Text mapLoadStory = MakeText(mapLoreBox.transform, "StoryBody", string.Empty, 24, Ink, TextAnchor.MiddleLeft, false, true, false);
            Anchor(mapLoadStory.rectTransform, 0.045f, 0.08f, 0.955f, 0.92f);
            mapLoadStory.lineSpacing = 1.18f;

            Image mapTipStrip = MakeImage(mapStoryCard.transform, "TipStrip", s.DarkWoodInset, new Color(0.18f, 0.13f, 0.15f, 0.94f), Image.Type.Sliced);
            Anchor(mapTipStrip.rectTransform, 0.045f, 0.075f, 0.955f, 0.245f);
            Text mapLoadTip = MakeText(mapTipStrip.transform, "TipText", string.Empty, 20, new Color(0.60f, 0.98f, 0.68f, 1f), TextAnchor.MiddleCenter, true, true, false);
            Anchor(mapLoadTip.rectTransform, 0.03f, 0.08f, 0.97f, 0.92f);
            mapLoadTip.fontStyle = FontStyle.Bold;

            // Thanh Loading Map kieu kim loai + ruot xanh luc (o sat day)
            Image mapBarBorder = MakeImage(mapLoadOverlay.transform, "MapLoadBar", s.PillTrack, new Color(0.14f, 0.12f, 0.13f, 0.96f), Image.Type.Sliced);
            Anchor(mapBarBorder.rectTransform, 0.16f, 0.445f, 0.84f, 0.505f);
            Image mapBarTrack = MakeImage(mapBarBorder.transform, "Track", s.PillTrack, new Color(0.26f, 0.22f, 0.20f, 0.96f), Image.Type.Sliced);
            Stretch(mapBarTrack.rectTransform, 5f);
            Image mapBarFill = MakeImage(mapBarTrack.transform, "Fill", s.BevelButton, new Color(0.30f, 0.88f, 0.38f, 1f), Image.Type.Sliced);   // ruot XANH LA sang (khong bi toi theo anh nen)
            Anchor(mapBarFill.rectTransform, 0f, 0f, 0.02f, 1f);
            Text mapBarTxt = MakeText(mapBarTrack.transform, "Label", "ĐANG TẢI MÀN... 0%", 21, Color.white, TextAnchor.MiddleCenter, true, false, true);
            Stretch(mapBarTxt.rectTransform);
            mapBarTxt.fontStyle = FontStyle.Bold;

            Text mapContLbl;
            Button mapContBtn = MakeButton(mapLoadOverlay.transform, "EnterBattleButton", "VÀO TRẬN", Green, 30, out mapContLbl);
            Anchor((RectTransform)mapContBtn.transform, 0.37f, 0.435f, 0.63f, 0.515f);
            mapContLbl.fontStyle = FontStyle.Bold;
            mapContBtn.gameObject.SetActive(false);

            mapLoadOverlay.gameObject.SetActive(false);

            // ---- FULL-SCREEN COMIC-FANTASY START SCREEN OVERLAY (v68 - Empire Warriors Style) ----
            Image startOverlayImg = MakeImage(root, "StartOverlay", null, new Color(0.07f, 0.04f, 0.23f, 1f), Image.Type.Simple, true);
            Stretch(startOverlayImg.rectTransform);
            // Nen tranh DOC 270x600 (9:20): phu kin man hinh (cat bot tren/duoi) de vua moi ti le dien thoai 16:9 -> 20:9, khong bi meo
            Image startBgImg = MakeImage(startOverlayImg.transform, "Bg", s.StartScreenBg, Color.white, Image.Type.Simple, false);
            startBgImg.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            startBgImg.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            startBgImg.rectTransform.sizeDelta = new Vector2(1080f, 2400f);
            AspectRatioFitter startBgFit = startBgImg.gameObject.AddComponent<AspectRatioFitter>();
            startBgFit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            startBgFit.aspectRatio = 270f / 600f;

            // ---- HON CHIEN: 4 Tuong danh quai tren nen moi truong (dong tac chay bang code trong HudScreen) ----
            Image startDim = MakeImage(startOverlayImg.transform, "Dim", null, new Color(0f, 0.02f, 0.08f, 0.04f), Image.Type.Simple, false);
            Stretch(startDim.rectTransform);
            RectTransform brawlRoot = MakeNode("BrawlRoot", startOverlayImg.transform);
            Stretch(brawlRoot);

            // Poster tinh: Trum lon phia sau -> 3 thap hai ben -> quai -> 4 Tuong -> chu BUM (thu tu ve tu sau ra truoc)
            Image startBossImg = MakeImage(brawlRoot, "PosterBoss", s.MonstersFront[0], Color.white, Image.Type.Simple, false);
            Place(startBossImg.rectTransform, 0.5f, 0.5f, 560f, 560f);
            startBossImg.preserveAspect = true;
            var startTowers = new Image[3];
            for (int ti = 0; ti < startTowers.Length; ti++)
            {
                Image tImg = MakeImage(brawlRoot, "PosterTower" + ti, s.Towers[0], Color.white, Image.Type.Simple, false);
                Place(tImg.rectTransform, 0.5f, 0.5f, 300f, 300f);
                tImg.preserveAspect = true;
                startTowers[ti] = tImg;
            }

            var startMonsters = new Image[14];
            for (int mi = 0; mi < startMonsters.Length; mi++)
            {
                Image mImg = MakeImage(brawlRoot, "BrawlMonster" + mi, s.MonstersFront[mi % s.MonstersFront.Length], Color.white, Image.Type.Simple, false);
                Place(mImg.rectTransform, 0.5f, 0.5f, 170f, 170f);
                mImg.preserveAspect = true;
                startMonsters[mi] = mImg;
            }
            var startHeroes = new Image[4];
            for (int hi = 0; hi < 4; hi++)
            {
                Image hImg = MakeImage(brawlRoot, "BrawlHero" + hi, s.HeroAvatars[hi], Color.white, Image.Type.Simple, false);
                Place(hImg.rectTransform, 0.5f, 0.5f, 300f, 300f);
                hImg.preserveAspect = true;
                startHeroes[hi] = hImg;
            }
            var startFx = new Text[10];
            for (int fi = 0; fi < startFx.Length; fi++)
            {
                Text fx = MakeText(brawlRoot, "BrawlFx" + fi, "", 46, Color.white, TextAnchor.MiddleCenter, true, false, true);
                Place(fx.rectTransform, 0.5f, 0.5f, 360f, 80f);
                fx.fontStyle = FontStyle.Bold;
                fx.gameObject.SetActive(false);
                startFx[fi] = fx;
            }

            // ---- LOGO: 2 kiem bat cheo + chu "MERGE" cam / "IDLE BOSS" vang (nhu logo game phong thu thap) ----
            Image logoSwords = MakeImage(startOverlayImg.transform, "LogoSwords", s.StartTitleCrest, Color.white, Image.Type.Simple, false);
            Place(logoSwords.rectTransform, 0.5f, 0.74f, 780f, 507f);
            logoSwords.preserveAspect = true;
            Text logoMerge = MakeText(startOverlayImg.transform, "LogoMerge", "MERGE", 150, new Color(1f, 0.56f, 0.12f, 1f), TextAnchor.MiddleCenter, true, false, true);
            Anchor(logoMerge.rectTransform, 0.20f, 0.745f, 0.80f, 0.93f);
            logoMerge.fontStyle = FontStyle.Bold;
            Text logoIdle = MakeText(startOverlayImg.transform, "LogoIdleBoss", "IDLE BOSS", 104, new Color(1f, 0.88f, 0.22f, 1f), TextAnchor.MiddleCenter, true, false, true);
            Anchor(logoIdle.rectTransform, 0.20f, 0.615f, 0.80f, 0.77f);
            logoIdle.fontStyle = FontStyle.Bold;

            // Bong toi nhe o chan man hinh cho chu de doc
            Image bottomShade = MakeImage(startOverlayImg.transform, "BottomShade", null, new Color(0f, 0.03f, 0.08f, 0.34f), Image.Type.Simple, false);
            Anchor(bottomShade.rectTransform, 0f, 0f, 1f, 0.2f);
            Text pressTxt = MakeText(startOverlayImg.transform, "PressToStart", "CHẠM ĐỂ BẮT ĐẦU", 58, new Color(1f, 0.96f, 0.80f, 1f), TextAnchor.MiddleCenter, true, false, true);
            Anchor(pressTxt.rectTransform, 0.15f, 0.045f, 0.85f, 0.16f);
            pressTxt.fontStyle = FontStyle.Bold;
            pressTxt.gameObject.SetActive(false);

            // Thanh Loading kim loai + thanh tien do xanh luc sat day man hinh (giong mau Empire Warriors TD!)
            Image startBarBorder = MakeImage(startOverlayImg.transform, "StartLoadingBar", s.PillTrack, new Color(0.14f, 0.12f, 0.12f, 0.96f), Image.Type.Sliced);
            Anchor(startBarBorder.rectTransform, 0.085f, 0.048f, 0.915f, 0.098f);
            Image startBarTrack = MakeImage(startBarBorder.transform, "Track", s.PillTrack, new Color(0.28f, 0.24f, 0.20f, 0.96f), Image.Type.Sliced);
            Stretch(startBarTrack.rectTransform, 5f);
            Image startBarFill = MakeImage(startBarTrack.transform, "Fill", s.PillTrack, new Color(0.20f, 0.84f, 0.34f, 1f), Image.Type.Sliced);
            Anchor(startBarFill.rectTransform, 0f, 0f, 0.02f, 1f);
            Text startBarTxt = MakeText(startBarTrack.transform, "Label", "ĐANG TẢI... 0%", 20, Color.white, TextAnchor.MiddleCenter, true, false, true);
            Stretch(startBarTxt.rectTransform);
            startBarTxt.fontStyle = FontStyle.Bold;

            // Cham BAT KY DAU tren man hinh de bat dau (hien khi tai xong)
            Image tapCatcher = MakeImage(startOverlayImg.transform, "StartPlayButton", null, new Color(0f, 0f, 0f, 0f), Image.Type.Simple, true);
            Stretch(tapCatcher.rectTransform);
            Button startPlayBtn = tapCatcher.gameObject.AddComponent<Button>();
            startPlayBtn.transition = Selectable.Transition.None;
            startPlayBtn.gameObject.SetActive(false);

            Text verTxt = MakeText(startOverlayImg.transform, "VersionText", "v1.68", 16, Color.white, TextAnchor.MiddleLeft, true, false, true);
            Anchor(verTxt.rectTransform, 0.015f, 0.012f, 0.10f, 0.046f);
            verTxt.fontStyle = FontStyle.Bold;

            SetObject(hud, "startOverlay", startOverlayImg.gameObject);
            SetArray(hud, "startHeroes", startHeroes);
            SetArray(hud, "startMonsters", startMonsters);
            SetArray(hud, "startTowers", startTowers);
            SetObject(hud, "startBoss", startBossImg);
            SetArray(hud, "startFx", startFx);
            SetObject(hud, "startPressText", pressTxt);
            SetObject(hud, "startLoadingBarRoot", startBarBorder.gameObject);
            SetObject(hud, "startLoadingFill", startBarFill.rectTransform);
            SetObject(hud, "startLoadingText", startBarTxt);
            SetObject(hud, "startPlayButton", startPlayBtn);

            SetObject(hud, "mapLoadingOverlay", mapLoadOverlay.gameObject);
            SetObject(hud, "mapLoadBgImage", mapLoadBg);
            SetObject(hud, "journeySky", jSky);
            SetObject(hud, "journeyHills", jHills);
            SetObject(hud, "journeyTrees", jTrees);
            SetObject(hud, "journeyRoad", jRoad);
            SetObject(hud, "journeyHero", jHero);
            SetObject(hud, "journeyHeroShadow", jShadow);
            SetObject(hud, "journeySign", jSign);
            SetObject(hud, "journeySignLabel", jSignLabel);
            SetObject(hud, "journeyFar", jFar);
            SetObject(hud, "journeyClouds", jClouds);
            SetObject(hud, "journeyProps", jProps);
            SetArray(hud, "journeyParticles", jParts);
            SetObject(hud, "mapLoadChapterText", mapLoadChapter);
            SetObject(hud, "mapLoadTitleText", mapLoadTitle);
            SetObject(hud, "mapLoadHeroAvatar", mapLoadHeroAva);
            SetObject(hud, "mapLoadHeroNameText", mapLoadHeroName);
            SetObject(hud, "mapLoadStoryText", mapLoadStory);
            SetObject(hud, "mapLoadTipText", mapLoadTip);
            SetObject(hud, "mapLoadBarRoot", mapBarBorder.gameObject);
            SetObject(hud, "mapLoadBarFill", mapBarFill.rectTransform);
            SetObject(hud, "mapLoadBarText", mapBarTxt);
            SetObject(hud, "mapLoadContinueButton", mapContBtn);

            SetObject(hud, "dialogueOverlay", dlgOverlay.gameObject);
            SetObject(hud, "dlgDimTop", dlgDimTop.rectTransform);
            SetObject(hud, "dlgDimBottom", dlgDimBottom.rectTransform);
            SetObject(hud, "dlgDimLeft", dlgDimLeft.rectTransform);
            SetObject(hud, "dlgDimRight", dlgDimRight.rectTransform);
            SetObject(hud, "dlgHighlight", dlgHighlight.rectTransform);
            SetObject(hud, "dlgHighlightImage", dlgHighlight);
            SetObject(hud, "dlgHand", dlgHand.rectTransform);
            SetObject(hud, "dlgBoxRect", dlgBox.rectTransform);
            SetObject(hud, "dialogueAvatarImage", dlgAva);
            SetObject(hud, "dialogueSpeakerText", dlgSpeaker);
            SetObject(hud, "dialogueStepText", dlgStep);
            SetObject(hud, "dialogueBodyText", dlgBody);
            SetObject(hud, "dialogueTapHintText", dlgTapHint);
            SetObject(hud, "dialogueTapButton", dlgTapBtn);

            SetObject(hud, "art", art);
            SetObject(hud, "livesText", livesText);
            SetObject(hud, "titleText", title);
            SetObject(hud, "goldText", goldText);
            SetObject(hud, "gemsText", gemsText);
            SetObject(hud, "shardsText", shardsText);
            SetObject(hud, "heroPortraitImage", heroPortrait);
            SetObject(hud, "heroPortraitButton", heroPortraitBtn);
            SetObject(hud, "heroPortraitRing", heroRing);
            SetObject(hud, "heroPortraitLevelText", heroLvTxt);
            SetObject(hud, "unitInfoPanel", unitInfoPanel.gameObject);
            SetObject(hud, "unitInfoPortrait", infoPortrait);
            SetObject(hud, "unitInfoName", infoName);
            SetObject(hud, "unitInfoSub", infoSub);
            SetObject(hud, "unitInfoStat1Icon", st1Ico);
            SetObject(hud, "unitInfoStat1Text", st1Txt);
            SetObject(hud, "unitInfoStat2Icon", st2Ico);
            SetObject(hud, "unitInfoStat2Text", st2Txt);
            SetObject(hud, "unitInfoStat3Icon", st3Ico);
            SetObject(hud, "unitInfoStat3Text", st3Txt);
            SetObject(hud, "unitInfoStat4Icon", st4Ico);
            SetObject(hud, "unitInfoStat4Text", st4Txt);
            SetObject(hud, "unitInfoCloseButton", infoCloseBtn);
            SetObject(hud, "settingsButton", settings);
            SetObject(hud, "diamondPlusButton", diamondPlusBtn);
            SetObject(hud, "purpleGemPlusButton", purpleGemPlusBtn);
            SetObject(hud, "profileButton", profileBtn);
            SetObject(hud, "profileAvatarImage", profileAvatar);
            SetObject(hud, "profileNameText", profileName);
            SetObject(hud, "adBoostButton", adBoostButton);
            SetObject(hud, "adBoostLabel", adBoostLabel);
            SetObject(hud, "nextPhaseButton", nextPhaseButton);
            SetObject(hud, "nextPhaseLabel", nextPhaseLabel);
            SetObject(hud, "heroButton", heroButton);
            SetObject(hud, "heroButtonLabel", heroBtnLabel);
            SetObject(hud, "shopButton", shopButton);
            SetObject(hud, "arenaButton", arenaButton);
            SetObject(hud, "dungeonButton", dungeonBtn);
            SetObject(hud, "arenaIconImage", arenaIconImg);
            SetObject(hud, "arenaLabel", arenaBtnLabel);
            SetObject(hud, "arenaBadge", arenaBadgeImg.gameObject);
            SetObject(hud, "questButton", questButton);
            SetObject(hud, "questBadge", questBadgeImg.gameObject);
            SetObject(hud, "questBadgeText", questBadgeTxt);
            SetObject(hud, "chestButton", chestButton);
            SetObject(hud, "chestDot", chestDot.gameObject);
            SetObject(hud, "skillButton", skillButton);
            SetObject(hud, "skillLabel", skillBtnLabel);
            SetObject(hud, "skillIconImage", skillIcon);
            SetObject(hud, "skillCooldownFill", skillCooldown);
            SetObject(hud, "autoSkillButton", autoSkillButton);
            SetObject(hud, "autoSkillLabel", autoSkillLabel);
            SetObject(hud, "tutorialTitleText", tutTitle);
            SetObject(hud, "hintBanner", hintBannerImg.rectTransform);
            SetObject(hud, "hintAvatar", hintAvatarImg);
            SetObject(hud, "hintText", hintTextTxt);
            SetObject(hud, "hintHand", hintHandImg.rectTransform);
            SetObject(hud, "hintFrame", hintFrameImg.rectTransform);
            SetObject(hud, "hintFrameImage", hintFrameImg);
            SetObject(hud, "hintDismissButton", hintDismissBtn);
            SetObject(hud, "tutorialOverlay", tutOverlay.gameObject);
            SetObject(hud, "tutDimTop", dimTop.rectTransform);
            SetObject(hud, "tutDimBottom", dimBottom.rectTransform);
            SetObject(hud, "tutDimLeft", dimLeft.rectTransform);
            SetObject(hud, "tutDimRight", dimRight.rectTransform);
            SetObject(hud, "tutHighlight", tutHighlight.rectTransform);
            SetObject(hud, "tutHighlightImage", tutHighlight);
            SetObject(hud, "tutHand", tutHand.rectTransform);
            SetObject(hud, "tutorialBannerRect", tutBanner.rectTransform);
            SetObject(hud, "tutorialBanner", tutBanner.gameObject);
            SetObject(hud, "tutorialText", tutText);
            SetObject(hud, "tutorialStepText", tutStepCount);
            SetObject(hud, "tutorialHintText", tutHintTxt);
            SetObject(hud, "tutorialActionButton", tutActionBtn);
            SetObject(hud, "tutorialActionLabel", tutActionLabel);
            SetObject(hud, "spawnBarButton", null);
            SetObject(hud, "spawnFill", spawnFill);
            SetObject(hud, "spawnText", spawnText);
            SetObject(hud, "autoFill", autoFill);
            SetObject(hud, "autoText", autoText);
            SetObject(hud, "upgradeDrawer", upgrades.gameObject);
            SetObject(hud, "upgradeToggleButton", toggleBtn);
            SetObject(hud, "upgradeToggleLabel", toggleLabel);
            SetObject(hud, "upgradeCloseButton", closeDrawerBtn);
            SetObject(hud, "buyModeButton", buyModeBtn);
            SetObject(hud, "tabUpgradeButton", tabUpgBtn);
            SetObject(hud, "tabRelicButton", tabRelBtn);
            SetObject(hud, "upgradeListPanel", upgInset.gameObject);
            SetObject(hud, "relicListPanel", relicInset.gameObject);
            SetObject(hud, "relicScrollContent", relicContent);
            SetArray(hud, "hudRelicLvTexts", hudRelicLv);
            SetArray(hud, "hudRelicBonusTexts", hudRelicBonus);
            SetArray(hud, "hudRelicBuyButtons", hudRelicBtn);
            SetArray(hud, "hudRelicBuyLabels", hudRelicBtnLbl);
            SetObject(hud, "buyModeLabel", buyModeLabel);
            SetArray(hud, "upgradeRows", rows);
            return root.gameObject;
        }

        static void PreviewRow(GameObject row, int index)
        {
            var id = (UpgradeId)index;
            row.transform.Find("Title").GetComponent<Text>().text = GameBalance.UpgradeName(id);
            row.transform.Find("Effect").GetComponent<Text>().text = "Lv.0   " + GameBalance.UpgradeEffectShort(id, 0);
            row.transform.Find("Buy/Label").GetComponent<Text>().text = NumberFormat.Format(GameBalance.UpgradeCost(id, 0));
        }

        // =====================================================================
        // Popup + Toast (Resources/UI) — Phong cach Bang Go & Giay Da Co Dien (Empire Warriors / Kingdom Rush!)
        // =====================================================================
        static GameObject BuildOfflineModal(SpriteSet s)
        {
            Image dim = MakeModalRoot("OfflineRewardModal");
            Stretch(dim.rectTransform);

            Text title;
            Image panel = MakeWoodPopup(dim.transform, 860f, 540f, "CHÀO MỪNG TRỞ LẠI!", 38, out title);

            Image scrollCard = MakeImage(panel.transform, "ScrollCard", s.CreamCard, Color.white, Image.Type.Sliced);   // the kem sang, chu nau dam
            Anchor(scrollCard.rectTransform, 0.08f, 0.30f, 0.92f, 0.84f);

            Text body = MakeText(scrollCard.transform, "Body", string.Empty, 26, BrownInk, TextAnchor.MiddleCenter, false, true, false);
            Anchor(body.rectTransform, 0.05f, 0.44f, 0.95f, 0.94f);
            body.fontStyle = FontStyle.Bold;

            RewardRow offlineReward = MakeRewardRow(scrollCard.transform, "RewardRow", s, 52, AccentInk);   // icon vang + so
            Anchor((RectTransform)offlineReward.transform, 0.05f, 0.06f, 0.95f, 0.46f);

            Text claimLabel;
            Button claim = MakeButton(panel.transform, "Claim", "NHẬN THƯỞNG", Green, 32, out claimLabel);
            Anchor((RectTransform)claim.transform, 0.18f, 0.08f, 0.82f, 0.25f);

            var modal = dim.gameObject.AddComponent<OfflineRewardModal>();
            SetObject(modal, "bodyText", body);
            SetObject(modal, "rewardRow", offlineReward);
            SetObject(modal, "claimButton", claim);
            SetBool(modal, "closeOnBackdropClick", false);
            SetBool(modal, "closeOnEscape", false);
            return dim.gameObject;
        }

        static GameObject BuildBossSelectModal(SpriteSet s, ArtConfig art)
        {
            Image dim = MakeModalRoot("BossSelectModal");
            Stretch(dim.rectTransform);

            Image panel = MakeImage(dim.transform, "Panel", s.CreamCard, Color.white, Image.Type.Sliced, true);
            Place(panel.rectTransform, 0.5f, 0.5f, 1060f, 820f);

            Text title = MakeText(panel.transform, "Title", "CHỌN TRÙM", 72, BrownInk, TextAnchor.MiddleCenter, false);
            Anchor(title.rectTransform, 0.05f, 0.88f, 0.95f, 0.98f);

            Image boss = MakeImage(panel.transform, "Boss", art.Boss(1), Color.white);
            Place(boss.rectTransform, 0.5f, 0.68f, 340f, 340f);

            Text stage = MakeText(panel.transform, "Stage", "TRÙM 1/5", 52, BrownInk, TextAnchor.MiddleCenter, false);
            Anchor(stage.rectTransform, 0.14f, 0.48f, 0.86f, 0.54f);

            Text info = MakeText(panel.transform, "Info", string.Empty, 32, BrownInk, TextAnchor.MiddleCenter, false);
            Anchor(info.rectTransform, 0.06f, 0.28f, 0.94f, 0.47f);

            Text map2Label;
            Button map2 = MakeButton(panel.transform, "GoToMap2", "ĐI MÀN 2 (TIÊN ĐỒN)", new Color(0.42f, 0.46f, 0.52f, 1f), 40, out map2Label);
            Anchor((RectTransform)map2.transform, 0.1f, 0.19f, 0.9f, 0.28f);
            map2.gameObject.SetActive(false);

            Text prevLabel;
            Button prev = MakeButton(panel.transform, "Prev", "<", Orange, 64, out prevLabel);
            Anchor((RectTransform)prev.transform, 0.04f, 0.6f, 0.18f, 0.76f);

            Text nextLabel;
            Button next = MakeButton(panel.transform, "Next", ">", Orange, 64, out nextLabel);
            Anchor((RectTransform)next.transform, 0.82f, 0.6f, 0.96f, 0.76f);

            Text fightLabel;
            Button fight = MakeButton(panel.transform, "Fight", "CHIẾN", Green, 60, out fightLabel);
            Anchor((RectTransform)fight.transform, 0.1f, 0.04f, 0.58f, 0.17f);

            Text closeLabel;
            Button close = MakeButton(panel.transform, "Close", "QUAY LẠI", Red, 50, out closeLabel);
            Anchor((RectTransform)close.transform, 0.62f, 0.04f, 0.9f, 0.17f);

            var modal = dim.gameObject.AddComponent<BossSelectModal>();
            SetObject(modal, "art", art);
            SetObject(modal, "bossImage", boss);
            SetObject(modal, "stageText", stage);
            SetObject(modal, "infoText", info);
            SetObject(modal, "prevButton", prev);
            SetObject(modal, "nextButton", next);
            SetObject(modal, "fightButton", fight);
            SetObject(modal, "closeButton", close);
            SetObject(modal, "map2Button", map2);
            SetObject(modal, "map2Label", map2Label);
            return dim.gameObject;
        }

        /// <summary>Hieu ung THANG/THUA kieu mo ruong: tia sang + ruong + sao (nam sau bang, ruong nho len tren mep bang), flash toan man hinh.</summary>
        static ResultFx MakeResultFx(Transform host, SpriteSet s, float centerYOffset, float chestW, float chestH, RectTransform[] pops)
        {
            RectTransform node = MakeNode("ResultFx", host);
            Place(node, 0.5f, 0.5f, 10f, 10f);
            node.anchoredPosition = new Vector2(0f, centerYOffset);
            node.SetAsFirstSibling();

            Image raysA = MakeImage(node, "RaysA", s.RevealRays, new Color(1f, 0.9f, 0.5f, 0f), Image.Type.Simple, false);
            Place(raysA.rectTransform, 0.5f, 0.5f, 1500f, 1500f);
            Image raysB = MakeImage(node, "RaysB", s.RevealRays, new Color(1f, 1f, 1f, 0f), Image.Type.Simple, false);
            Place(raysB.rectTransform, 0.5f, 0.5f, 1000f, 1000f);
            Image glow = MakeImage(node, "Glow", s.RangeCircle, new Color(1f, 0.88f, 0.35f, 0f), Image.Type.Simple, false);
            Place(glow.rectTransform, 0.5f, 0.5f, 620f, 620f);
            Image chest = MakeImage(node, "Chest", s.ChestGold, Color.white, Image.Type.Simple, false);
            Place(chest.rectTransform, 0.5f, 0.5f, chestW, chestH);
            chest.preserveAspect = true;

            var sparkles = new Image[26];
            for (int i = 0; i < sparkles.Length; i++)
            {
                Image sp = MakeImage(node, "Sparkle" + i, s.RevealSparkle, Color.white, Image.Type.Simple, false);
                Place(sp.rectTransform, 0.5f, 0.5f, 28f, 28f);
                sp.gameObject.SetActive(false);
                sparkles[i] = sp;
            }

            Image flash = MakeImage(host, "ResultFlash", null, new Color(1f, 1f, 1f, 0f), Image.Type.Simple, false);
            Stretch(flash.rectTransform);

            var fx = node.gameObject.AddComponent<ResultFx>();
            SetObject(fx, "raysA", raysA);
            SetObject(fx, "raysB", raysB);
            SetObject(fx, "glow", glow);
            SetObject(fx, "chest", chest);
            SetObject(fx, "flash", flash);
            SetArray(fx, "sparkles", sparkles);
            SetArray(fx, "popTargets", pops);
            return fx;
        }

        static GameObject BuildBossResultModal(SpriteSet s, ArtConfig art)
        {
            Image dim = MakeModalRoot("BossResultModal");
            Stretch(dim.rectTransform);

            Text title;
            Image panel = MakeWoodPopup(dim.transform, 860f, 540f, "CHIẾN THẮNG!", 40, out title);

            Image scrollCard = MakeImage(panel.transform, "ScrollCard", s.CreamCard, Color.white, Image.Type.Sliced);   // the kem sang, chu nau dam
            Anchor(scrollCard.rectTransform, 0.08f, 0.30f, 0.92f, 0.84f);

            Text body = MakeText(scrollCard.transform, "Body", string.Empty, 28, BrownInk, TextAnchor.MiddleCenter, false, true, false);
            Anchor(body.rectTransform, 0.06f, 0.36f, 0.94f, 0.94f);
            body.fontStyle = FontStyle.Bold;

            RewardRow resultReward = MakeRewardRow(scrollCard.transform, "RewardRow", s, 34, AccentInk);   // icon KC / Gem Tim / Vang + so
            Anchor((RectTransform)resultReward.transform, 0.06f, 0.06f, 0.94f, 0.36f);

            Text continueLabel;
            Button cont = MakeButton(panel.transform, "Continue", "Ở LẠI", Orange, 30, out continueLabel);
            Anchor((RectTransform)cont.transform, 0.08f, 0.08f, 0.48f, 0.24f);

            Text retryLabel;
            Button retry = MakeButton(panel.transform, "Retry", "MÀN TIẾP", Green, 30, out retryLabel);
            Anchor((RectTransform)retry.transform, 0.52f, 0.08f, 0.92f, 0.24f);

            ResultFx bossFx = MakeResultFx(dim.transform, s, 385f, 300f, 262f,
                new RectTransform[] { (RectTransform)resultReward.transform, (RectTransform)cont.transform, (RectTransform)retry.transform });

            var modal = dim.gameObject.AddComponent<BossResultModal>();
            SetObject(modal, "art", art);
            SetObject(modal, "resultFx", bossFx);
            SetObject(modal, "titleText", title);
            SetObject(modal, "bodyText", body);
            SetObject(modal, "rewardRow", resultReward);
            SetObject(modal, "continueButton", cont);
            SetObject(modal, "retryButton", retry);
            SetObject(modal, "retryLabel", retryLabel);
            SetBool(modal, "closeOnBackdropClick", false);
            SetBool(modal, "closeOnEscape", false);
            return dim.gameObject;
        }

        static GameObject BuildSettingsModal(SpriteSet s)
        {
            Image dim = MakeModalRoot("SettingsModal");

            Text title;
            Image panel = MakeWoodPopup(dim.transform, 780f, 1000f, "CÀI ĐẶT", 34, out title);
            Button close = MakeCloseSeal(panel.transform, "Close");

            Image inset = MakeImage(panel.transform, "Inset", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(inset.rectTransform, 0.06f, 0.05f, 0.94f, 0.88f);

            Text soundLabel;
            Button sound = MakeButton(inset.transform, "Sound", "ÂM THANH: BẬT", Green, 22, out soundLabel);
            Anchor((RectTransform)sound.transform, 0.06f, 0.880f, 0.49f, 0.980f);

            Text musicLabel;
            Button music = MakeButton(inset.transform, "Music", "NHẠC: BẬT", Green, 22, out musicLabel);
            Anchor((RectTransform)music.transform, 0.51f, 0.880f, 0.94f, 0.980f);

            Text vibrationLabel;
            Button vibration = MakeButton(inset.transform, "Vibration", "RUNG: BẬT", Green, 23, out vibrationLabel);
            Anchor((RectTransform)vibration.transform, 0.06f, 0.765f, 0.94f, 0.865f);

            Text testChapterLabel;
            Button testChapter = MakeButton(inset.transform, "TestChapter", "SANG MÀN TIẾP THEO", RoyalPurple, 22, out testChapterLabel);
            Anchor((RectTransform)testChapter.transform, 0.06f, 0.650f, 0.94f, 0.750f);

            Text testResLabel;
            Button testRes = MakeButton(inset.transform, "TestResources", "TEST: +999 VÀNG / KC / GEM", Orange, 21, out testResLabel);
            Anchor((RectTransform)testRes.transform, 0.06f, 0.535f, 0.94f, 0.635f);
            testResLabel.fontStyle = FontStyle.Bold;

            Text unlockAllLabel;
            Button unlockAll = MakeButton(inset.transform, "UnlockAll", "TEST: MỞ HẾT", Orange, 21, out unlockAllLabel);
            Anchor((RectTransform)unlockAll.transform, 0.06f, 0.420f, 0.49f, 0.520f);
            Text nextStepLabel;
            Button nextStep = MakeButton(inset.transform, "NextStep", "TEST: BƯỚC TIẾP", Orange, 21, out nextStepLabel);
            Anchor((RectTransform)nextStep.transform, 0.51f, 0.420f, 0.94f, 0.520f);
            Text relockLabel;
            Button relock = MakeButton(inset.transform, "Relock", "TEST: KHÓA LẠI (CHƠI MỞ DẦN)", RoyalPurple, 20, out relockLabel);
            Anchor((RectTransform)relock.transform, 0.06f, 0.305f, 0.94f, 0.405f);

            Text replayTutLabel;
            Button replayTut = MakeButton(inset.transform, "ReplayTutorial", "XEM LẠI HƯỚNG DẪN", new Color(0.42f, 0.46f, 0.52f, 1f), 22, out replayTutLabel);
            Anchor((RectTransform)replayTut.transform, 0.06f, 0.190f, 0.94f, 0.290f);

            Text resetLabel;
            Button reset = MakeButton(inset.transform, "Reset", "XÓA TIẾN ĐỘ", Red, 22, out resetLabel);
            Anchor((RectTransform)reset.transform, 0.06f, 0.075f, 0.94f, 0.175f);

            var modal = dim.gameObject.AddComponent<SettingsModal>();
            SetObject(modal, "soundButton", sound);
            SetObject(modal, "soundLabel", soundLabel);
            SetObject(modal, "musicButton", music);
            SetObject(modal, "musicLabel", musicLabel);
            SetObject(modal, "vibrationButton", vibration);
            SetObject(modal, "vibrationLabel", vibrationLabel);
            SetObject(modal, "testChapterButton", testChapter);
            SetObject(modal, "testChapterLabel", testChapterLabel);
            SetObject(modal, "testResourcesButton", testRes);
            SetObject(modal, "replayTutorialButton", replayTut);
            SetObject(modal, "unlockAllButton", unlockAll);
            SetObject(modal, "relockButton", relock);
            SetObject(modal, "nextStepButton", nextStep);
            SetObject(modal, "resetButton", reset);
            SetObject(modal, "resetLabel", resetLabel);
            SetObject(modal, "closeButton", close);
            return dim.gameObject;
        }

        /// <summary>Popup NHIEM VU 980x1450: tieu de, tom tat "Da nhan x/y", danh sach cuon cac dong nhiem vu (dong mau an trong prefab, nhan ban luc chay).</summary>
        static GameObject BuildQuestModal(SpriteSet s)
        {
            Image dim = MakeModalRoot("QuestModal");

            Text title;
            Image panel = MakeWoodPopup(dim.transform, 980f, 1450f, "NHIỆM VỤ", 44, out title);
            Button close = MakeCloseSeal(panel.transform, "Close");

            Text summary = MakeText(panel.transform, "Summary", "Đã nhận 0/16", 28, BrownInk, TextAnchor.MiddleCenter, false, true, true);
            Anchor(summary.rectTransform, 0.06f, 0.862f, 0.94f, 0.912f);
            summary.fontStyle = FontStyle.Bold;

            Image inset = MakeImage(panel.transform, "Inset", s.DarkWoodInset, Color.white, Image.Type.Sliced, true);
            Anchor(inset.rectTransform, 0.03f, 0.025f, 0.97f, 0.855f);

            RectTransform viewport = MakeNode("Viewport", inset.transform);
            Anchor(viewport, 0f, 0f, 1f, 1f, 12f, 12f, 12f, 12f);
            viewport.gameObject.AddComponent<RectMask2D>();

            RectTransform content = MakeNode("Content", viewport);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;
            var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = true;
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = inset.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 45f;

            // Dong mau (an): 900x150
            Image card = MakeImage(panel.transform, "RowTemplate", s.CreamCard, Color.white, Image.Type.Sliced, false);
            Place(card.rectTransform, 0.5f, 0.5f, 900f, 150f);
            var le = card.gameObject.AddComponent<LayoutElement>();
            le.minHeight = 150f;
            le.preferredHeight = 150f;

            Image badge = MakeImage(card.transform, "Badge", s.Panel, new Color(0.20f, 0.22f, 0.26f, 1f), Image.Type.Sliced);
            Anchor(badge.rectTransform, 0.02f, 0.20f, 0.115f, 0.80f);
            Text number = MakeText(badge.transform, "Number", "1", 32, Color.white, TextAnchor.MiddleCenter, false, true, true);
            number.fontStyle = FontStyle.Bold;
            Stretch(number.rectTransform, 2f);

            Text rowTitle = MakeText(card.transform, "Title", "Nhiệm vụ", 28, BrownInk, TextAnchor.MiddleLeft, false, true, true);
            Anchor(rowTitle.rectTransform, 0.13f, 0.56f, 0.70f, 0.96f);
            rowTitle.fontStyle = FontStyle.Bold;

            Text rowHint = MakeText(card.transform, "Hint", string.Empty, 22, BrownSub, TextAnchor.MiddleLeft, false, true);
            Anchor(rowHint.rectTransform, 0.13f, 0.27f, 0.70f, 0.57f);

            RectTransform barFill;
            Text barText;
            RectTransform bar = MakeBar(s.Panel, card.transform, "Bar", Orange, 20, out barFill, out barText);
            Anchor(bar, 0.13f, 0.05f, 0.70f, 0.26f);
            StyleBarOnCream(bar, barText);

            Text claimLabel;
            Button claim = MakeButton(card.transform, "Claim", "NHẬN", Green, 24, out claimLabel);
            Anchor((RectTransform)claim.transform, 0.72f, 0.14f, 0.98f, 0.86f);
            var claimColors = claim.colors;
            claimColors.disabledColor = Color.white;   // nut xam/đã nhận tự đổi màu bằng Image, không bị mờ đi khi tắt interactable
            claim.colors = claimColors;

            var rowView = card.gameObject.AddComponent<QuestRowView>();
            SetObject(rowView, "background", card);
            SetObject(rowView, "badge", badge);
            SetObject(rowView, "numberText", number);
            SetObject(rowView, "titleText", rowTitle);
            SetObject(rowView, "hintText", rowHint);
            SetObject(rowView, "barFill", barFill);
            SetObject(rowView, "barText", barText);
            SetObject(rowView, "barFillImage", barFill.GetComponent<Image>());
            SetObject(rowView, "claimButton", claim);
            SetObject(rowView, "claimImage", claim.GetComponent<Image>());
            SetObject(rowView, "claimLabel", claimLabel);
            card.gameObject.SetActive(false);

            var modal = dim.gameObject.AddComponent<QuestModal>();
            SetObject(modal, "closeButton", close);
            SetObject(modal, "summaryText", summary);
            SetObject(modal, "scroll", scroll);
            SetObject(modal, "content", content);
            SetObject(modal, "rowTemplate", rowView);
            return dim.gameObject;
        }

        static GameObject BuildPrestigeModal(SpriteSet s)
        {
            Image dim = MakeModalRoot("PrestigeModal");

            Image panel = MakeImage(dim.transform, "Panel", s.CreamCard, Color.white, Image.Type.Sliced, true);
            Place(panel.rectTransform, 0.5f, 0.5f, 1280f, 940f);

            Text title = MakeText(panel.transform, "Title", "TÁI SINH", 64, new Color(0.36f, 0.22f, 0.68f, 1f), TextAnchor.MiddleCenter, false);
            Anchor(title.rectTransform, 0.05f, 0.91f, 0.95f, 0.98f);
            title.fontStyle = FontStyle.Bold;

            Text summary = MakeText(panel.transform, "Summary", string.Empty, 30, BrownInk, TextAnchor.MiddleCenter, false);
            Anchor(summary.rectTransform, 0.04f, 0.815f, 0.96f, 0.908f);

            Text prestigeLabel;
            Button prestigeBtn = MakeButton(panel.transform, "PrestigeBtn", "TÁI SINH", new Color(0.54f, 0.34f, 0.92f, 1f), 34, out prestigeLabel);
            Anchor((RectTransform)prestigeBtn.transform, 0.06f, 0.725f, 0.94f, 0.805f);
            prestigeLabel.fontStyle = FontStyle.Bold;

            // Vung cuon doc chua 10 chi muc Meta (ScrollRect + RectMask2D + VerticalLayoutGroup)
            Image listBox = MakeImage(panel.transform, "MetaList", s.Panel, new Color(0.90f, 0.87f, 0.79f, 1f), Image.Type.Sliced, true);
            Anchor(listBox.rectTransform, 0.05f, 0.125f, 0.95f, 0.708f);

            RectTransform viewport = MakeNode("Viewport", listBox.transform);
            Anchor(viewport, 0f, 0f, 1f, 1f, 12f, 12f, 12f, 12f);
            viewport.gameObject.AddComponent<RectMask2D>();

            RectTransform content = MakeNode("Content", viewport);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;
            var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = true;
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = listBox.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 45f;

            int count = GameBalance.MetaUpgradeCount;
            var titles = new Text[count];
            var descs = new Text[count];
            var buttons = new Button[count];
            var costLabels = new Text[count];

            for (int i = 0; i < count; i++)
            {
                Image card = MakeImage(content, "MetaRow" + i, s.Panel, new Color(0.98f, 0.96f, 0.90f, 1f), Image.Type.Sliced);
                var le = card.gameObject.AddComponent<LayoutElement>();
                le.minHeight = 136f;
                le.preferredHeight = 136f;

                Text rt = MakeText(card.transform, "Title", GameBalance.MetaUpgrades[i].Name, 34, BrownInk, TextAnchor.MiddleLeft, false, false);
                Anchor(rt.rectTransform, 0.04f, 0.50f, 0.67f, 0.94f);
                rt.fontStyle = FontStyle.Bold;

                Text rd = MakeText(card.transform, "Desc", string.Empty, 26, BrownSub, TextAnchor.MiddleLeft, false, false);
                Anchor(rd.rectTransform, 0.04f, 0.08f, 0.67f, 0.50f);

                Text cl;
                Button b = MakeButton(card.transform, "Buy", "20 M", Green, 32, out cl);
                Anchor((RectTransform)b.transform, 0.69f, 0.14f, 0.96f, 0.86f);
                cl.fontStyle = FontStyle.Bold;

                titles[i] = rt;
                descs[i] = rd;
                buttons[i] = b;
                costLabels[i] = cl;
            }

            Text closeLabel;
            Button close = MakeButton(panel.transform, "Close", "ĐÓNG", Orange, 44, out closeLabel);
            Anchor((RectTransform)close.transform, 0.25f, 0.025f, 0.75f, 0.105f);

            var modal = dim.gameObject.AddComponent<PrestigeModal>();
            SetObject(modal, "summaryText", summary);
            SetObject(modal, "prestigeButton", prestigeBtn);
            SetObject(modal, "prestigeLabel", prestigeLabel);
            SetArray(modal, "metaTitles", titles);
            SetArray(modal, "metaDescs", descs);
            SetArray(modal, "metaButtons", buttons);
            SetArray(modal, "metaCostLabels", costLabels);
            SetObject(modal, "closeButton", close);
            return dim.gameObject;
        }

        static GameObject BuildHeroModal(SpriteSet s, ArtConfig art)
        {
            Image dim = MakeModalRoot("HeroModal");

            // BANG DOCK (man doc 1080x1920): chiem DUNG vung dock (0,0.098)-(1,0.372) ~ 1080x526, chia 2 nua trai/phai.
            // Goc modal trong suot, backdrop duoc BaseModal.IsDockPanel tat -> thanh taskbar va khu chien dau van bam duoc.
            RectTransform wrapper = MakeNode("HeroWrapper", dim.transform);
            Anchor(wrapper, 0f, 0.095f, 1f, 0.382f);
            wrapper.offsetMin = Vector2.zero;   // KHONG tran ra ngoai man hinh (truoc day -60/+60 lam cat mat nut o 2 mep)
            wrapper.offsetMax = Vector2.zero;

            // 1. COT DOC CHON 4 ANH HUNG BEN TRAI
            // Khung chinh (sky blue) phu kin dock; moi thu khac nam trong no
            Image heroFrameBg = MakeImage(wrapper, "FrameBg", s.WoodFrame, Color.white, Image.Type.Sliced, false);
            Stretch(heroFrameBg.rectTransform);
            heroFrameBg.rectTransform.offsetMin = new Vector2(-60f, 0f);   // khung tran ra 2 mep man hinh
            heroFrameBg.rectTransform.offsetMax = new Vector2(60f, 0f);
            Image panel = MakeImage(wrapper, "MainPanel", null, new Color(1f, 1f, 1f, 0f), Image.Type.Simple, true);
            Stretch(panel.rectTransform);

            // Hang ngang 4 tuong o NUA TRAI, phia tren
            Image rosterBar = MakeImage(panel.transform, "HeroRosterStrip", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(rosterBar.rectTransform, 0.022f, 0.775f, 0.495f, 0.975f);

            int heroCount = GameBalance.HeroCount;
            var rosterBtns = new Button[heroCount];
            var rosterBgs = new Image[heroCount];
            var rosterIcons = new Image[heroCount];
            var rosterLvs = new Text[heroCount];
            for (int h = 0; h < heroCount; h++)
            {
                float cx0 = 0.014f + h * 0.246f;   // 4 o deu nhau: le 0.014, khe 0.012, rong 0.234
                Image cellBg = MakeImage(rosterBar.transform, "RosterHero" + h, s.CreamCard, Color.white, Image.Type.Sliced, true);
                Anchor(cellBg.rectTransform, cx0, 0.10f, cx0 + 0.234f, 0.90f);
                Button rb = cellBg.gameObject.AddComponent<Button>();
                rb.targetGraphic = cellBg;

                Image icon = MakeImage(cellBg.transform, "Icon", s.HeroAvatars[h], Color.white);
                Anchor(icon.rectTransform, 0.10f, 0.30f, 0.90f, 0.95f);   // chan dung CAN GIUA o, khong de huy hieu de len
                icon.preserveAspect = true;

                Image lvBadge = MakeImage(cellBg.transform, "LvBadge", s.PillTrack, new Color(0.10f, 0.11f, 0.13f, 0.95f), Image.Type.Sliced);
                Anchor(lvBadge.rectTransform, 0.10f, 0.05f, 0.90f, 0.30f);   // thanh cap nam DUOI chan dung
                Text lvTxt = MakeText(lvBadge.transform, "Lv", "Lv.1", 19, new Color(1f, 0.94f, 0.50f, 1f), TextAnchor.MiddleCenter, false, true, true);
                Stretch(lvTxt.rectTransform, 1f);
                lvTxt.fontStyle = FontStyle.Bold;

                rosterBtns[h] = rb;
                rosterBgs[h] = cellBg;
                rosterIcons[h] = icon;
                rosterLvs[h] = lvTxt;
            }

            // 2. Nut dong (nho, goc tren-phai dock). Bam lai tab TUONG o taskbar cung dong duoc.
            Button close = MakeCloseSeal(panel.transform, "Close");
            Place((RectTransform)close.transform, 0.990f, 0.990f, 38f, 38f);
            close.gameObject.SetActive(false);   // bo dau X: da co thanh tab o duoi de chuyen (bam lai tab TUONG de dong)

            // Status bar (trong sach khi idle, chi hien thong bao ngan khi thao tac) + 2 Currency Chips
            Text statusTxt = MakeText(panel.transform, "StatusBar", string.Empty, 20, BrownInk, TextAnchor.MiddleLeft, false, true, true);
            Anchor(statusTxt.rectTransform, 0.03f, 0.64f, 0.49f, 0.76f);   // thong bao ngan noi tren the tuong (chi hien khi thao tac)
            statusTxt.fontStyle = FontStyle.Bold;

            // Chip tien (kim cuong / gem tim) da hien o thanh tren cua HUD -> an khoi bang Tuong de dung cho noi dung
            // (van tao de HeroModal.cs cap nhat chu binh thuong, khong bi null)
            Text diaTxt = MakeMiniCurrencyChip(s, panel.transform, "DiaChip", s.Gem, 0.52f, 0.73f, 0.895f, 0.980f);
            Text gemTxt = MakeMiniCurrencyChip(s, panel.transform, "GemChip", s.IconPurpleGem, 0.74f, 0.935f, 0.895f, 0.980f);
            diaTxt.transform.parent.gameObject.SetActive(false);
            gemTxt.transform.parent.gameObject.SetActive(false);

            // ==================== NUA TRAI (0.022..0.495) ====================
            // MODE A: The Anh Hung + 6 O An Thach (2 khoa tren + 4 o gan ben duoi)
            Image heroCardStage = MakeImage(panel.transform, "HeroCardStage", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(heroCardStage.rectTransform, 0.022f, 0.165f, 0.495f, 0.765f);

            // (bo 2 o khoa trang tri o tren: chi gay roi mat, bang chi con 4 o Rune that)

            // 4 O Gan An Thach quanh the tuong (2 trai, 2 phai)
            var eqSlotBtns = new Button[GameBalance.HeroRuneSlotCount];
            var eqSlotBgs = new Image[GameBalance.HeroRuneSlotCount];
            var eqSlotIcons = new Image[GameBalance.HeroRuneSlotCount];
            var eqSlotLvs = new Text[GameBalance.HeroRuneSlotCount];
            var eqSlotFrames = new Image[GameBalance.HeroRuneSlotCount];
            float[,] slotRects =
            {
                { 0.03f, 0.63f, 0.25f, 0.97f },
                { 0.03f, 0.27f, 0.25f, 0.61f },
                { 0.75f, 0.63f, 0.97f, 0.97f },
                { 0.75f, 0.27f, 0.97f, 0.61f },
            };
            for (int r = 0; r < GameBalance.HeroRuneSlotCount; r++)
            {
                Image sb = MakeImage(heroCardStage.transform, "EqRuneSlot" + r, s.CreamCard, new Color(0.93f, 0.90f, 0.82f, 1f), Image.Type.Sliced, true);
                Anchor(sb.rectTransform, slotRects[r, 0], slotRects[r, 1], slotRects[r, 2], slotRects[r, 3]);
                Button btn = sb.gameObject.AddComponent<Button>();
                btn.targetGraphic = sb;

                // Vien mau theo so sao + icon phia tren + the toi phia duoi chua "+cap  sao*" (to, ro, tuong phan cao)
                Image frame = MakeImage(sb.transform, "StarFrame", s.HighlightFrame, new Color(1f, 0.82f, 0.24f, 1f), Image.Type.Sliced, false);
                Stretch(frame.rectTransform, -3f);
                frame.gameObject.SetActive(false);

                Image ico = MakeImage(sb.transform, "Icon", s.Runes[r], Color.white);
                Anchor(ico.rectTransform, 0.18f, 0.40f, 0.82f, 0.98f);
                ico.preserveAspect = true;

                Image lvPill = MakeImage(sb.transform, "LvPill", s.PillTrack, new Color(0.10f, 0.11f, 0.13f, 0.95f), Image.Type.Sliced);
                Anchor(lvPill.rectTransform, 0.04f, 0.03f, 0.96f, 0.40f);
                Text lv = MakeText(lvPill.transform, "Lv", "+", 20, new Color(1f, 0.94f, 0.50f, 1f), TextAnchor.MiddleCenter, true, false, true);
                Stretch(lv.rectTransform, 1f);
                lv.fontStyle = FontStyle.Bold;
                lv.supportRichText = true;

                eqSlotFrames[r] = frame;
                eqSlotBtns[r] = btn;
                eqSlotBgs[r] = sb;
                eqSlotIcons[r] = ico;
                eqSlotLvs[r] = lv;
            }

            // The Chan Dung Tuong o giua
            Image portraitCard = MakeImage(heroCardStage.transform, "PortraitFrame", s.CreamCard, Color.white, Image.Type.Sliced);
            Anchor(portraitCard.rectTransform, 0.27f, 0.27f, 0.73f, 0.97f);
            Image portrait = MakeImage(portraitCard.transform, "Portrait", s.Hero, Color.white);
            Anchor(portrait.rectTransform, 0.08f, 0.30f, 0.92f, 0.98f);
            portrait.preserveAspect = true;

            Text hName = MakeText(portraitCard.transform, "HeroName", "ALDRIC LV.1", 26, AccentInk, TextAnchor.MiddleCenter, false, true, true);
            Anchor(hName.rectTransform, 0.02f, 0.14f, 0.98f, 0.31f);
            hName.fontStyle = FontStyle.Bold;

            Text hRole = MakeText(portraitCard.transform, "HeroRole", "Hiệp sĩ Hoàng gia", 20, BrownSub, TextAnchor.MiddleCenter, false, true, true);
            Anchor(hRole.rectTransform, 0.02f, 0.0f, 0.98f, 0.15f);

            // 2 Nut Hanh Dong ben duoi The Tuong: XUAT TRAN & LV UP
            Text primaryLbl;
            Button primaryBtn = MakeButton(heroCardStage.transform, "PrimaryBtn", "ĐANG DÙNG", Orange, 22, out primaryLbl);   // sang khi bam duoc (RA TRAN / MO), toi khi da ra tran
            Anchor((RectTransform)primaryBtn.transform, 0.02f, 0.03f, 0.495f, 0.24f);
            primaryLbl.fontStyle = FontStyle.Bold;

            Text lvUpLbl;
            Button lvUpBtn = MakeButton(heroCardStage.transform, "LvUpBtn", "LÊN CẤP", Green, 22, out lvUpLbl);
            Anchor((RectTransform)lvUpBtn.transform, 0.505f, 0.03f, 0.98f, 0.24f);
            lvUpLbl.fontStyle = FontStyle.Bold;

            // (Rune Info / Enhance panel duoc dat o NUA DUOI 1/2 cua Tab RUNES de luon nhin thay Hero & 4 o Rune ben trai!)

            // 4 BOTTOM PIXEL-ART TABS (SKILLS | RUNES | SKINS | STATS)
            string[] subTabNames = { "KỸ NĂNG", "RUNE", "TRANG PHỤC", "CHỈ SỐ" };
            var subTabBtns = new Button[4];
            var subTabBgs = new Image[4];
            for (int t = 0; t < 4; t++)
            {
                float w = 0.473f / 4f;
                float x0 = 0.022f + t * w + 0.003f;
                float x1 = 0.022f + (t + 1) * w - 0.003f;
                Image tbBg = MakeImage(panel.transform, "SubTab" + t, s.CreamCard, Color.white, Image.Type.Sliced, true);
                Anchor(tbBg.rectTransform, x0, 0.03f, x1, 0.155f);
                Button tb = tbBg.gameObject.AddComponent<Button>();
                tb.targetGraphic = tbBg;

                Image tIco = MakeImage(tbBg.transform, "Ico", s.HeroTabs[t], Color.white);
                Anchor(tIco.rectTransform, 0.28f, 0.37f, 0.72f, 0.96f);
                tIco.preserveAspect = true;

                Text tLbl = MakeText(tbBg.transform, "Lbl", subTabNames[t], 21, BrownInk, TextAnchor.MiddleCenter, false, true, true);
                Anchor(tLbl.rectTransform, 0.02f, 0.03f, 0.98f, 0.38f);
                tLbl.fontStyle = FontStyle.Bold;

                subTabBtns[t] = tb;
                subTabBgs[t] = tbBg;
            }

            // ==================== NUA PHAI (0.505..0.978) ====================
            Image rightFrame = MakeImage(panel.transform, "RightStage", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(rightFrame.rectTransform, 0.505f, 0.03f, 0.975f, 0.975f);

            var rightPanels = new GameObject[4];

            // --- TAB 0: SKILLS (Skill Points Header + Reset + 3 Skill Cards [0/3..3/3]) ---
            RectTransform pSkills = MakeNode("Panel_Skills", rightFrame.transform);
            Stretch(pSkills, 14f);
            rightPanels[0] = pSkills.gameObject;

            Text skPtsHeader = MakeText(pSkills, "SkillPointsHeader", "ĐIỂM KỸ NĂNG: 1 (đã dùng 0/9)", 21, BrownInk, TextAnchor.MiddleLeft, false, true, true);
            Anchor(skPtsHeader.rectTransform, 0.00f, 0.915f, 0.68f, 0.995f);
            skPtsHeader.fontStyle = FontStyle.Bold;

            Text resetSkLbl;
            Button resetSkBtn = MakeButton(pSkills, "ResetSkillsBtn", "ĐẶT LẠI", Red, 20, out resetSkLbl);
            Anchor((RectTransform)resetSkBtn.transform, 0.70f, 0.915f, 1.00f, 0.995f);
            resetSkLbl.fontStyle = FontStyle.Bold;

            var skTitles = new Text[3];
            var skTags = new Text[3];
            var skDescs = new Text[3];
            var skBtns = new Button[3];
            var skLbls = new Text[3];
            for (int k = 0; k < 3; k++)
            {
                float y1 = 0.905f - k * 0.265f;
                float y0 = y1 - 0.25f;
                Image card = MakeImage(pSkills, "SkillCard" + k, s.CreamCard, Color.white, Image.Type.Sliced);
                Anchor(card.rectTransform, 0.0f, y0, 1.0f, y1);

                Image sIco = MakeImage(card.transform, "Ico", k == 0 ? s.HeroTabs[0] : (k == 1 ? s.IconStatSword : s.IconStatShield), Color.white);
                Place(sIco.rectTransform, 0.06f, 0.50f, 52f, 52f);
                sIco.preserveAspect = true;

                Text st = MakeText(card.transform, "Title", "KỸ NĂNG", 24, AccentInk, TextAnchor.MiddleLeft, false, true, true);
                Anchor(st.rectTransform, 0.12f, 0.58f, 0.76f, 0.99f);
                st.fontStyle = FontStyle.Bold;

                Text stag = MakeText(card.transform, "Tag", "CHỦ ĐỘNG", 17, BrownSub, TextAnchor.MiddleLeft, false, true, true);
                Anchor(stag.rectTransform, 0.12f, 0.39f, 0.72f, 0.59f);
                stag.fontStyle = FontStyle.Bold;
                stag.gameObject.SetActive(false);   // bo dong phu de mo ta lon, de doc hon tren dien thoai

                Text sd = MakeText(card.transform, "Desc", string.Empty, 22, BrownInk, TextAnchor.MiddleLeft, false, true, false);
                Anchor(sd.rectTransform, 0.12f, 0.03f, 0.76f, 0.58f);

                Text sl;
                Button sb = MakeButton(card.transform, "UpBtn", "NÂNG CẤP", RoyalPurple, 17, out sl);
                Anchor((RectTransform)sb.transform, 0.78f, 0.26f, 0.985f, 0.74f);
                sl.fontStyle = FontStyle.Bold;

                skTitles[k] = st; skTags[k] = stag; skDescs[k] = sd; skBtns[k] = sb; skLbls[k] = sl;
            }
            Text openShopLbl;
            Button openShopBtn = MakeButton(pSkills, "OpenShopBtn", "MỞ RƯƠNG Ở CỬA HÀNG ->", RoyalBlue, 22, out openShopLbl);
            Anchor((RectTransform)openShopBtn.transform, 0.12f, 0.0f, 0.88f, 0.115f);
            openShopLbl.fontStyle = FontStyle.Bold;

            // --- TAB 1: SPLIT 50/50 — TOP 1/2 RUNE BAG GRID + BOTTOM 1/2 SELECTED RUNE INFO & ACTIONS ---
            RectTransform pRunes = MakeNode("Panel_Runes", rightFrame.transform);
            Stretch(pRunes, 12f);
            rightPanels[1] = pRunes.gameObject;

            Text bagHeader = MakeText(pRunes, "BagHeader", "TÚI RUNE", 22, BrownInk, TextAnchor.MiddleLeft, false, true, true);
            Anchor(bagHeader.rectTransform, 0.01f, 0.93f, 0.99f, 1.00f);
            bagHeader.fontStyle = FontStyle.Bold;

            // TOP 1/2: Scrollable 4-column Rune Bag Grid (0.505..0.930)
            Image bagScrollBg = MakeImage(pRunes, "BagScroll", s.Panel, new Color(0.89f, 0.835f, 0.65f, 1f), Image.Type.Sliced, true);
            Anchor(bagScrollBg.rectTransform, 0.0f, 0.615f, 1.0f, 0.925f);
            RectTransform bagVp = MakeNode("Viewport", bagScrollBg.transform);
            Stretch(bagVp, 6f);
            bagVp.gameObject.AddComponent<RectMask2D>();
            RectTransform bagContent = MakeNode("Content", bagVp);
            bagContent.anchorMin = new Vector2(0f, 1f);
            bagContent.anchorMax = new Vector2(1f, 1f);
            bagContent.pivot = new Vector2(0.5f, 1f);
            bagContent.anchoredPosition = Vector2.zero;
            bagContent.sizeDelta = Vector2.zero;
            var grid = bagContent.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(108f, 60f);
            grid.spacing = new Vector2(8f, 8f);
            grid.padding = new RectOffset(6, 6, 6, 6);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 4;
            var bagFitter = bagContent.gameObject.AddComponent<ContentSizeFitter>();
            bagFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var bagScroll = bagScrollBg.gameObject.AddComponent<ScrollRect>();
            bagScroll.viewport = bagVp;
            bagScroll.content = bagContent;
            bagScroll.horizontal = false;
            bagScroll.vertical = true;
            bagScroll.scrollSensitivity = 45f;

            // BOTTOM 1/2: Selected Rune Info + Enhance / Equip / Merge Controls (0.00..0.490)
            Image enhStage = MakeImage(pRunes, "RuneEnhanceStage", s.Panel, new Color(0.88f, 0.81f, 0.62f, 1f), Image.Type.Sliced);
            Anchor(enhStage.rectTransform, 0.0f, 0.0f, 1.0f, 0.60f);

            Text enhTitle = MakeText(enhStage.transform, "EnhTitle", "RUNE +1 (1/15)", 20, BrownInk, TextAnchor.MiddleLeft, false, true, true);
            Anchor(enhTitle.rectTransform, 0.03f, 0.875f, 0.97f, 0.995f);
            enhTitle.fontStyle = FontStyle.Bold;

            Image enhCard = MakeImage(enhStage.transform, "EnhCard", s.CreamCard, Color.white, Image.Type.Sliced);
            Anchor(enhCard.rectTransform, 0.03f, 0.50f, 0.97f, 0.865f);

            Image enhIconBg = MakeImage(enhCard.transform, "IconBg", s.Panel, new Color(0.55f, 0.45f, 0.85f, 1f), Image.Type.Sliced);
            Anchor(enhIconBg.rectTransform, 0.03f, 0.10f, 0.19f, 0.90f);
            Image enhIconImg = MakeImage(enhIconBg.transform, "Icon", s.Runes[5], Color.white);
            Anchor(enhIconImg.rectTransform, 0.10f, 0.10f, 0.90f, 0.90f);
            enhIconImg.preserveAspect = true;
            Text enhLvBadge = MakeText(enhIconBg.transform, "Lv", "+1", 22, new Color(1f, 0.90f, 0.36f, 1f), TextAnchor.UpperRight, true, true, true);
            Anchor(enhLvBadge.rectTransform, 0.04f, 0.56f, 0.96f, 1.0f);
            enhLvBadge.fontStyle = FontStyle.Bold;

            Text enhCur = MakeText(enhCard.transform, "Cur", "HIỆN TẠI: +0", 18, BrownInk, TextAnchor.MiddleLeft, false, true, true);
            Anchor(enhCur.rectTransform, 0.22f, 0.66f, 0.97f, 0.97f);
            enhCur.fontStyle = FontStyle.Bold;

            Text enhNext = MakeText(enhCard.transform, "Next", "TIẾP: +0", 18, GoodInk, TextAnchor.MiddleLeft, false, true, true);
            Anchor(enhNext.rectTransform, 0.22f, 0.35f, 0.97f, 0.66f);
            enhNext.fontStyle = FontStyle.Bold;

            Text enhRate = MakeText(enhCard.transform, "Rate", "Tỉ lệ thành công: 85%", 18, AccentInk, TextAnchor.MiddleLeft, false, true, true);
            Anchor(enhRate.rectTransform, 0.22f, 0.03f, 0.97f, 0.36f);

            Image enhSetBox = MakeImage(enhStage.transform, "SetBox", s.CreamCard, Color.white, Image.Type.Sliced);
            Anchor(enhSetBox.rectTransform, 0.03f, 0.365f, 0.55f, 0.485f);
            Text enhSetTxt = MakeText(enhSetBox.transform, "SetTxt", "BỘ 2", 18, AccentInk, TextAnchor.MiddleCenter, false, true, true);
            Stretch(enhSetTxt.rectTransform, 4f);
            enhSetTxt.fontStyle = FontStyle.Bold;

            Text enhCostTxt = MakeText(enhStage.transform, "Cost", "GIÁ: 30 KC + 3 GEM", 18, BrownInk, TextAnchor.MiddleRight, false, true, true);
            Anchor(enhCostTxt.rectTransform, 0.56f, 0.365f, 0.97f, 0.485f);
            enhCostTxt.fontStyle = FontStyle.Bold;

            Text enhUpLbl;
            Button enhUpBtn = MakeButton(enhStage.transform, "EnhUpBtn", "CƯỜNG HÓA +1", Green, 19, out enhUpLbl);
            Anchor((RectTransform)enhUpBtn.transform, 0.03f, 0.195f, 0.97f, 0.355f);
            enhUpLbl.fontStyle = FontStyle.Bold;

            Text enhEqLbl;
            Button enhEqBtn = MakeButton(enhStage.transform, "EnhEqBtn", "TRANG BỊ", RoyalBlue, 19, out enhEqLbl);
            Anchor((RectTransform)enhEqBtn.transform, 0.51f, 0.195f, 0.97f, 0.355f);
            enhEqBtn.gameObject.SetActive(false);   // bo nut GAN NGOC: cham ngoc -> cac o lac len -> cham o muon gan
            enhEqLbl.fontStyle = FontStyle.Bold;

            Text enhMergeLbl;
            Button enhMergeBtn = MakeButton(enhStage.transform, "EnhMergeBtn", "GHÉP", Orange, 19, out enhMergeLbl);
            Anchor((RectTransform)enhMergeBtn.transform, 0.03f, 0.02f, 0.97f, 0.185f);
            enhMergeLbl.fontStyle = FontStyle.Bold;

            const int MaxBagCells = 28;
            var cellBtns = new Button[MaxBagCells];
            var cellBgs = new Image[MaxBagCells];
            var cellIcons = new Image[MaxBagCells];
            var cellLvs = new Text[MaxBagCells];
            var cellTags = new Text[MaxBagCells];
            for (int c = 0; c < MaxBagCells; c++)
            {
                Image cb = MakeImage(bagContent, "RuneCell" + c, s.CreamCard, Color.white, Image.Type.Sliced, true);
                Button btn = cb.gameObject.AddComponent<Button>();
                btn.targetGraphic = cb;

                // Bo cuc DE DOC: icon ben trai (to), ben phai la 2 the toi chua CAP (+n) va SAO (n*) chu to, tuong phan cao
                Image ico = MakeImage(cb.transform, "Icon", s.Runes[c % 6], Color.white);
                Anchor(ico.rectTransform, 0.05f, 0.10f, 0.47f, 0.90f);
                ico.preserveAspect = true;

                Image lvPill = MakeImage(cb.transform, "LvPill", s.PillTrack, new Color(0.10f, 0.11f, 0.13f, 0.95f), Image.Type.Sliced);
                Anchor(lvPill.rectTransform, 0.50f, 0.52f, 0.98f, 0.96f);
                Text lv = MakeText(lvPill.transform, "Lv", "+1", 22, new Color(1f, 0.92f, 0.40f, 1f), TextAnchor.MiddleCenter, true, false, true);
                Stretch(lv.rectTransform, 2f);
                lv.fontStyle = FontStyle.Bold;

                Image tagPill = MakeImage(cb.transform, "TagPill", s.PillTrack, new Color(0.10f, 0.11f, 0.13f, 0.95f), Image.Type.Sliced);
                Anchor(tagPill.rectTransform, 0.50f, 0.04f, 0.98f, 0.48f);
                Text tag = MakeText(tagPill.transform, "Tag", "5*", 22, new Color(1f, 0.80f, 0.22f, 1f), TextAnchor.MiddleCenter, true, false, true);
                Stretch(tag.rectTransform, 2f);
                tag.fontStyle = FontStyle.Bold;

                cellBtns[c] = btn; cellBgs[c] = cb; cellIcons[c] = ico; cellLvs[c] = lv; cellTags[c] = tag;
            }

            // --- TAB 2: TRANG PHUC (3 THE SKIN PIXEL) ---
            RectTransform pSkins = MakeNode("Panel_Skins", rightFrame.transform);
            Stretch(pSkins, 14f);
            rightPanels[2] = pSkins.gameObject;

            Text skinHeader = MakeText(pSkins, "SkinHeader", "TRANG PHỤC (THÊM CHỈ SỐ VĨNH VIỄN)", 20, BrownInk, TextAnchor.MiddleLeft, false, true, true);
            Anchor(skinHeader.rectTransform, 0.01f, 0.91f, 0.99f, 0.995f);
            skinHeader.fontStyle = FontStyle.Bold;

            var skinImgs = new Image[3];
            var skinNames = new Text[3];
            var skinBonuses = new Text[3];
            var skinBtns = new Button[3];
            var skinLbls = new Text[3];
            for (int sk = 0; sk < 3; sk++)
            {
                float x0 = sk * 0.338f;
                float x1 = x0 + 0.320f;
                Image sc = MakeImage(pSkins, "SkinCard" + sk, s.CreamCard, Color.white, Image.Type.Sliced);
                Anchor(sc.rectTransform, x0, 0.02f, x1, 0.89f);

                Image sImg = MakeImage(sc.transform, "Preview", s.Hero, Color.white);
                Anchor(sImg.rectTransform, 0.14f, 0.44f, 0.86f, 0.92f);
                sImg.preserveAspect = true;

                Text sn = MakeText(sc.transform, "Name", "Trang phục", 20, BrownInk, TextAnchor.MiddleCenter, false, true, true);
                Anchor(sn.rectTransform, 0.04f, 0.32f, 0.96f, 0.44f);
                sn.fontStyle = FontStyle.Bold;

                Text sb = MakeText(sc.transform, "Bonus", "Mặc định", 18, GoodInk, TextAnchor.MiddleCenter, false, true, false);
                Anchor(sb.rectTransform, 0.04f, 0.17f, 0.96f, 0.32f);

                Text sl;
                Button btn = MakeButton(sc.transform, "SelectBtn", "TRANG BỊ", Green, 18, out sl);
                Anchor((RectTransform)btn.transform, 0.06f, 0.03f, 0.94f, 0.16f);
                sl.fontStyle = FontStyle.Bold;

                skinImgs[sk] = sImg; skinNames[sk] = sn; skinBonuses[sk] = sb; skinBtns[sk] = btn; skinLbls[sk] = sl;
            }

            // --- TAB 3: FULL STATS (2 COLS x 5 ROWS = 10 STATS + SET SUMMARY) ---
            RectTransform pStats = MakeNode("Panel_Stats", rightFrame.transform);
            Stretch(pStats, 14f);
            rightPanels[3] = pStats.gameObject;

            string[] statLabels = { "MÁU", "TẤN CÔNG", "PHÒNG THỦ", "KHÁNG PHÉP", "TỐC ĐÁNH", "TẦM ĐÁNH", "TỈ LỆ CHÍ MẠNG", "ST CHÍ MẠNG", "HỒI MÁU", "HỒI CHIÊU" };
            Sprite[] statIcons = { s.IconHeart, s.IconStatSword, s.IconStatShield, s.Runes[5], s.IconStatSpeed, s.IconStatTarget, s.Runes[4], s.Runes[1], s.Runes[0], s.Runes[5] };
            var statValues = new Text[10];
            for (int st = 0; st < 10; st++)
            {
                int col = st % 2;
                int row = st / 2;
                float x0 = col == 0 ? 0.0f : 0.51f;
                float x1 = col == 0 ? 0.49f : 1.0f;
                float y1 = 0.98f - row * 0.175f;
                float y0 = y1 - 0.155f;

                Image rowBg = MakeImage(pStats, "StatRow" + st, s.CreamCard, Color.white, Image.Type.Sliced);
                Anchor(rowBg.rectTransform, x0, y0, x1, y1);

                Image ico = MakeImage(rowBg.transform, "Ico", statIcons[st], Color.white);
                Place(ico.rectTransform, 0.10f, 0.50f, 36f, 36f);
                ico.preserveAspect = true;

                Text lbl = MakeText(rowBg.transform, "Lbl", statLabels[st], 17, BrownSub, TextAnchor.MiddleLeft, false, true, true);
                Anchor(lbl.rectTransform, 0.21f, 0.50f, 0.98f, 0.96f);
                lbl.fontStyle = FontStyle.Bold;

                Text val = MakeText(rowBg.transform, "Val", "0", 20, BrownInk, TextAnchor.MiddleLeft, false, true, true);
                Anchor(val.rectTransform, 0.21f, 0.04f, 0.98f, 0.52f);
                val.fontStyle = FontStyle.Bold;
                val.supportRichText = true;
                statValues[st] = val;
            }

            Image setFoot = MakeImage(pStats, "SetSummary", s.CreamCard, Color.white, Image.Type.Sliced);
            Anchor(setFoot.rectTransform, 0.0f, 0.0f, 1.0f, 0.105f);
            Text setSumTxt = MakeText(setFoot.transform, "Txt", "BỘ RUNE ĐANG DÙNG: Không", 18, AccentInk, TextAnchor.MiddleCenter, false, true, true);
            Stretch(setSumTxt.rectTransform, 6f);
            setSumTxt.fontStyle = FontStyle.Bold;

            var modal = dim.gameObject.AddComponent<HeroModal>();
            SetObject(modal, "art", art);
            SetObject(modal, "statusText", statusTxt);
            SetObject(modal, "diaText", diaTxt);
            SetObject(modal, "gemText", gemTxt);
            SetObject(modal, "closeButton", close);
            SetArray(modal, "heroRosterButtons", rosterBtns);
            SetArray(modal, "heroRosterBgs", rosterBgs);
            SetArray(modal, "heroRosterIcons", rosterIcons);
            SetArray(modal, "heroRosterLvTexts", rosterLvs);
            SetObject(modal, "heroCardStage", heroCardStage.gameObject);
            SetObject(modal, "portraitImage", portrait);
            SetObject(modal, "heroNameText", hName);
            SetObject(modal, "heroRoleText", hRole);
            SetObject(modal, "primaryActionButton", primaryBtn);
            SetObject(modal, "primaryActionLabel", primaryLbl);
            SetObject(modal, "levelUpButton", lvUpBtn);
            SetObject(modal, "levelUpLabel", lvUpLbl);
            SetArray(modal, "equippedRuneSlotButtons", eqSlotBtns);
            SetArray(modal, "equippedRuneSlotBgs", eqSlotBgs);
            SetArray(modal, "equippedRuneSlotIcons", eqSlotIcons);
            SetArray(modal, "equippedRuneSlotLvs", eqSlotLvs);
            SetArray(modal, "equippedRuneSlotFrames", eqSlotFrames);
            SetObject(modal, "runeEnhanceStage", enhStage.gameObject);
            SetObject(modal, "enhTitleText", enhTitle);
            SetObject(modal, "enhIconBg", enhIconBg);
            SetObject(modal, "enhIconImg", enhIconImg);
            SetObject(modal, "enhLvBadgeText", enhLvBadge);
            SetObject(modal, "enhCurrentText", enhCur);
            SetObject(modal, "enhNextText", enhNext);
            SetObject(modal, "enhRateText", enhRate);
            SetObject(modal, "enhSetBonusText", enhSetTxt);
            SetObject(modal, "enhCostText", enhCostTxt);
            SetObject(modal, "enhUpgradeButton", enhUpBtn);
            SetObject(modal, "enhUpgradeLabel", enhUpLbl);
            SetObject(modal, "enhEquipButton", enhEqBtn);
            SetObject(modal, "enhEquipLabel", enhEqLbl);
            SetObject(modal, "enhMergeButton", enhMergeBtn);
            SetObject(modal, "enhMergeLabel", enhMergeLbl);
            SetArray(modal, "subTabButtons", subTabBtns);
            SetArray(modal, "subTabBgs", subTabBgs);
            SetArray(modal, "rightTabPanels", rightPanels);
            SetObject(modal, "skillPointsHeaderText", skPtsHeader);
            SetObject(modal, "resetSkillsButton", resetSkBtn);
            SetArray(modal, "skillTitleTexts", skTitles);
            SetArray(modal, "skillTagTexts", skTags);
            SetArray(modal, "skillDescTexts", skDescs);
            SetArray(modal, "skillUpButtons", skBtns);
            SetArray(modal, "skillUpLabels", skLbls);
            SetObject(modal, "openShopButton", openShopBtn);
            SetObject(modal, "runeBagHeaderText", bagHeader);
            SetArray(modal, "runeBagCellButtons", cellBtns);
            SetArray(modal, "runeBagCellBgs", cellBgs);
            SetArray(modal, "runeBagCellIcons", cellIcons);
            SetArray(modal, "runeBagCellLvs", cellLvs);
            SetArray(modal, "runeBagCellTags", cellTags);
            SetArray(modal, "skinPreviewImages", skinImgs);
            SetArray(modal, "skinNameTexts", skinNames);
            SetArray(modal, "skinBonusTexts", skinBonuses);
            SetArray(modal, "skinActionButtons", skinBtns);
            SetArray(modal, "skinActionLabels", skinLbls);
            SetArray(modal, "statValueTexts", statValues);
            SetObject(modal, "statsSetSummaryText", setSumTxt);
            RectTransform heroSubTabsRect = MakeNode("SubTabsRect", panel.transform);   // vung 4 tab nho (Ky nang / Rune / Trang phuc / Chi so) cho huong dan
            Anchor(heroSubTabsRect, 0.022f, 0.03f, 0.495f, 0.155f);
            SetObject(modal, "guideOverlay", BuildAldricGuideOverlay(dim.transform, s, art,
                new RectTransform[] { rosterBar.rectTransform, (RectTransform)primaryBtn.transform, (RectTransform)lvUpBtn.transform, heroSubTabsRect }));
            return dim.gameObject;
        }

        /// <summary>Hang tai nguyen CO ICON (Vang / Kim Cuong / Gem Tim) cho cac thong bao; dung RewardRow.Set(...) de dien so.</summary>
        static RewardRow MakeRewardRow(Transform parent, string name, SpriteSet s, int fontSize, Color textColor, Sprite firstIcon = null)
        {
            RectTransform row = MakeNode(name, parent);
            var hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.spacing = 36f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            Sprite[] icons = { firstIcon != null ? firstIcon : s.Coin, s.Gem, s.IconPurpleGem };
            var items = new GameObject[3];
            var texts = new Text[3];
            for (int i = 0; i < 3; i++)
            {
                RectTransform item = MakeNode("Item" + i, row);
                var ih = item.gameObject.AddComponent<HorizontalLayoutGroup>();
                ih.childAlignment = TextAnchor.MiddleCenter;
                ih.spacing = 10f;
                ih.childControlWidth = true;
                ih.childControlHeight = true;
                ih.childForceExpandWidth = false;
                ih.childForceExpandHeight = false;

                Image ico = MakeImage(item, "Icon", icons[i], Color.white);
                ico.preserveAspect = true;
                var le = ico.gameObject.AddComponent<LayoutElement>();
                le.minWidth = le.preferredWidth = fontSize * 1.5f;
                le.minHeight = le.preferredHeight = fontSize * 1.5f;

                Text t = MakeText(item, "Val", "+0", fontSize, textColor, TextAnchor.MiddleLeft, false, false, true);
                t.fontStyle = FontStyle.Bold;
                items[i] = item.gameObject;
                texts[i] = t;
            }

            var rr = row.gameObject.AddComponent<RewardRow>();
            SetObject(rr, "goldItem", items[0]);
            SetObject(rr, "goldText", texts[0]);
            SetObject(rr, "gemItem", items[1]);
            SetObject(rr, "gemText", texts[1]);
            SetObject(rr, "shardItem", items[2]);
            SetObject(rr, "shardText", texts[2]);
            return rr;
        }

        static Text MakeMiniCurrencyChip(SpriteSet s, Transform parent, string name, Sprite icon, float x0, float x1, float y0, float y1)
        {
            Image bg = MakeImage(parent, name, s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(bg.rectTransform, x0, y0, x1, y1);
            Image ico = MakeImage(bg.transform, "Ico", icon, Color.white);
            Place(ico.rectTransform, 0.14f, 0.50f, 32f, 32f);
            ico.preserveAspect = true;
            Text val = MakeText(bg.transform, "Val", "0", 20, Color.white, TextAnchor.MiddleRight, true, true, true);
            Anchor(val.rectTransform, 0.28f, 0.05f, 0.92f, 0.95f);
            val.fontStyle = FontStyle.Bold;
            return val;
        }

        static GameObject BuildShopModal(SpriteSet s, ArtConfig art)
        {
            Image dim = MakeModalRoot("ShopModal");

            Text title;
            // DOC 1080x1920: popup gan het man hinh (1040x1700), phu len HUD
            Image panel = MakeWoodPopup(dim.transform, 1040f, 1700f, "CỬA HÀNG HOÀNG GIA", 44, out title);
            Button close = MakeCloseSeal(panel.transform, "Close");
            Place((RectTransform)close.transform, 0.965f, 0.975f, 100f, 100f); // nut dong to, de cham
            Text closeX = close.GetComponentInChildren<Text>();
            if (closeX != null) closeX.fontSize = 44;

            // Hang tien te (Vang, Kim Cuong, Gem Tim)
            Text goldTxt = MakeShopCurrencyChip(s, panel.transform, "GoldChip", s.Coin, 0.04f, 0.34f, 0.865f, 0.915f);
            Text diaTxt = MakeShopCurrencyChip(s, panel.transform, "DiaChip", s.Gem, 0.36f, 0.65f, 0.865f, 0.915f);
            Text gemTxt = MakeShopCurrencyChip(s, panel.transform, "GemChip", s.IconPurpleGem, 0.67f, 0.96f, 0.865f, 0.915f);

            // 4 PIXEL-ART TABS (CHESTS | RELICS | SUPPLIES | DEALS)
            string[] tabTitles = { "RƯƠNG", "CỔ VẬT", "VẬT TƯ", "ƯU ĐÃI" };
            Sprite[] tabIcons = { s.ChestRoyal, s.Relics[4], s.PotionGreen, s.GiftBox };
            var tabBtns = new Button[4];
            var tabBgs = new Image[4];
            for (int t = 0; t < 4; t++)
            {
                // CO VAT (tab 1) da chuyen sang bang NANG CAP o man hinh chinh: Cua Hang chi hien 3 tab (RUONG | VAT TU | UU DAI), tab co vat bi an
                int vis = t == 0 ? 0 : t - 1;
                float w = 0.92f / 3f;
                float x0 = 0.04f + vis * w + 0.005f;
                float x1 = 0.04f + (vis + 1) * w - 0.005f;
                Image bg = MakeImage(panel.transform, "ShopTab" + t, s.BevelButton, RoyalBlue, Image.Type.Sliced, true);
                if (t == 1) bg.gameObject.SetActive(false);
                Anchor(bg.rectTransform, x0, 0.795f, x1, 0.855f);
                Button btn = bg.gameObject.AddComponent<Button>();
                btn.targetGraphic = bg;

                Image ico = MakeImage(bg.transform, "Ico", tabIcons[t], Color.white);
                Place(ico.rectTransform, 0.17f, 0.50f, 48f, 48f);
                ico.preserveAspect = true;

                Text lbl = MakeText(bg.transform, "Lbl", tabTitles[t], 24, Color.white, TextAnchor.MiddleCenter, true, true, true);
                Anchor(lbl.rectTransform, 0.31f, 0.06f, 0.97f, 0.94f);
                lbl.fontStyle = FontStyle.Bold;

                tabBtns[t] = btn;
                tabBgs[t] = bg;
            }

            // Status / Loot Banner
            Image bannerBg = MakeImage(panel.transform, "ResultBanner", s.DarkWoodInset, new Color(0.28f, 0.30f, 0.34f, 1f), Image.Type.Sliced);
            Anchor(bannerBg.rectTransform, 0.04f, 0.733f, 0.96f, 0.785f);
            Text bannerText = MakeText(bannerBg.transform, "BannerText", "Mở rương để nhận trang bị & Rune!", 24, Color.white, TextAnchor.MiddleCenter, true, true, false);
            Stretch(bannerText.rectTransform, 10f);
            bannerText.fontStyle = FontStyle.Bold;

            // Main Content Box
            Image contentBox = MakeImage(panel.transform, "ShopContent", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(contentBox.rectTransform, 0.04f, 0.115f, 0.96f, 0.785f);

            var tabPanels = new GameObject[4];

            // ==================== TAB 0: CHESTS (PITY + 3 PIXEL-ART CHESTS) ====================
            RectTransform tGacha = MakeNode("Tab_Gacha", contentBox.transform);
            Stretch(tGacha, 16f);
            tabPanels[0] = tGacha.gameObject;

            Image pityBox = MakeImage(tGacha, "PityBox", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(pityBox.rectTransform, 0.0f, 0.89f, 1.0f, 1.0f);
            Text pityTxt = MakeText(pityBox.transform, "PityTxt", "BẢO ĐẢM (SỬ THI+): 0/10", 26, new Color(1f, 0.90f, 0.42f, 1f), TextAnchor.MiddleLeft, true, true, true);
            Anchor(pityTxt.rectTransform, 0.03f, 0.10f, 0.60f, 0.90f);
            pityTxt.fontStyle = FontStyle.Bold;
            Image pityTrack = MakeImage(pityBox.transform, "PityTrack", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(pityTrack.rectTransform, 0.62f, 0.26f, 0.97f, 0.74f);
            Image pityFill = MakeImage(pityTrack.transform, "PityFill", s.BevelButton, new Color(0.95f, 0.65f, 0.14f, 1f), Image.Type.Filled);
            pityFill.fillMethod = Image.FillMethod.Horizontal;
            pityFill.fillAmount = 0f;
            Stretch(pityFill.rectTransform, 2f);

            // Card 1: Free Ad Wooden Chest
            Image cWood = MakeImage(tGacha, "ChestWoodCard", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(cWood.rectTransform, 0.00f, 0.45f, 0.49f, 0.87f);
            ShopChestHeader(cWood.transform, s.ChestWood, "XEM QUẢNG CÁO", new Color(0.30f, 0.92f, 0.50f, 1f), "RƯƠNG GỖ", "Kim Cương + Gem Tím\n50% ra 1 Rune 3 sao");
            Text adLbl;
            Button adBtn = MakeButton(cWood.transform, "AdBtn", "XEM QUẢNG CÁO (MIỄN PHÍ)", Green, 22, out adLbl);
            Anchor((RectTransform)adBtn.transform, 0.06f, 0.04f, 0.94f, 0.22f);
            adLbl.fontStyle = FontStyle.Bold;

            // Card 2: Silver Chest (x1 & x5)
            Image cSilv = MakeImage(tGacha, "ChestSilverCard", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(cSilv.rectTransform, 0.51f, 0.45f, 1.00f, 0.87f);
            ShopChestHeader(cSilv.transform, s.ChestSilver, "RUNE 3-4*", new Color(0.48f, 0.78f, 1f, 1f), "RƯƠNG BẠC", "Chắc chắn 1 Rune 3-4 sao\n+ Kim Cương & Gem Tím");
            Text s1Lbl, s5Lbl;
            Button std1Btn = MakeButton(cSilv.transform, "Std1Btn", "x1 - 100 KC", RoyalBlue, 22, out s1Lbl);
            Anchor((RectTransform)std1Btn.transform, 0.04f, 0.04f, 0.49f, 0.22f);
            s1Lbl.fontStyle = FontStyle.Bold;
            Button std5Btn = MakeButton(cSilv.transform, "Std5Btn", "x5 - 450 KC", RoyalPurple, 22, out s5Lbl);
            Anchor((RectTransform)std5Btn.transform, 0.51f, 0.04f, 0.96f, 0.22f);
            s5Lbl.fontStyle = FontStyle.Bold;

            // Card 3: Gold Chest (180 KC)
            Image cGold = MakeImage(tGacha, "ChestGoldCard", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(cGold.rectTransform, 0.00f, 0.00f, 0.49f, 0.43f);
            ShopChestHeader(cGold.transform, s.ChestGold, "RUNE 4-5*", new Color(1f, 0.80f, 0.26f, 1f), "RƯƠNG VÀNG", "Chắc chắn 1 Rune 4 sao\n+ Kim Cương & Gem Tím");
            Text goldChestLbl;
            Button goldChestBtn = MakeButton(cGold.transform, "GoldChestBtn", "180 KC", Orange, 24, out goldChestLbl);
            Anchor((RectTransform)goldChestBtn.transform, 0.12f, 0.04f, 0.88f, 0.20f);
            goldChestLbl.fontStyle = FontStyle.Bold;

            // Card 4: Hoang Kim Chest (280 KC / 40 Gem Tim)
            Image cRoy = MakeImage(tGacha, "ChestRoyalCard", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(cRoy.rectTransform, 0.51f, 0.00f, 1.00f, 0.43f);
            ShopChestHeader(cRoy.transform, s.ChestRoyal, "RUNE CAO", new Color(1f, 0.86f, 0.34f, 1f), "RƯƠNG HOÀNG KIM", "Rune 4-5 sao cường hóa sẵn\n+ Nhiều Kim Cương & Gem Tím");
            Text rDiaLbl, rGemLbl;
            Button royalDiaBtn = MakeButton(cRoy.transform, "RoyalDiaBtn", "280 KC", Orange, 24, out rDiaLbl);
            Anchor((RectTransform)royalDiaBtn.transform, 0.04f, 0.04f, 0.49f, 0.20f);
            rDiaLbl.fontStyle = FontStyle.Bold;
            Button royalGemBtn = MakeButton(cRoy.transform, "RoyalGemBtn", "40 GEM", RoyalPurple, 24, out rGemLbl);
            Anchor((RectTransform)royalGemBtn.transform, 0.51f, 0.04f, 0.96f, 0.20f);
            rGemLbl.fontStyle = FontStyle.Bold;

            // ==================== TAB 1: 6 PERMANENT TOWER RELICS (2 COLS x 3 ROWS) ====================
            RectTransform tRelics = MakeNode("Tab_Relics", contentBox.transform);
            Stretch(tRelics, 16f);
            tabPanels[1] = tRelics.gameObject;

            var rLvs = new Text[GameBalance.TowerRelicCount];
            var rBonuses = new Text[GameBalance.TowerRelicCount];
            var rBtns = new Button[GameBalance.TowerRelicCount];
            var rLbls = new Text[GameBalance.TowerRelicCount];
            for (int r = 0; r < GameBalance.TowerRelicCount; r++)
            {
                TowerRelicDef def = GameBalance.TowerRelics[r];
                int col = r % 2;
                int row = r / 2;
                float x0 = col == 0 ? 0.0f : 0.51f;
                float x1 = col == 0 ? 0.49f : 1.0f;
                float y1 = 1.0f - row * 0.34f;
                float y0 = y1 - 0.32f;

                Image rc = MakeImage(tRelics, "RelicCard" + r, s.ParchmentCard, Color.white, Image.Type.Sliced);
                Anchor(rc.rectTransform, x0, y0, x1, y1);

                Image ico = MakeImage(rc.transform, "Ico", s.Relics[r], Color.white);
                Place(ico.rectTransform, 0.17f, 0.74f, 100f, 100f);
                ico.preserveAspect = true;

                Text rn = MakeText(rc.transform, "Name", def.Name, 26, Color.white, TextAnchor.MiddleLeft, true, true, true);
                Anchor(rn.rectTransform, 0.34f, 0.72f, 0.97f, 0.95f);
                rn.fontStyle = FontStyle.Bold;

                Text rl = MakeText(rc.transform, "Lv", "LV.0/20", 22, new Color(1f, 0.88f, 0.40f, 1f), TextAnchor.MiddleLeft, true, true, true);
                Anchor(rl.rectTransform, 0.34f, 0.55f, 0.97f, 0.72f);
                rl.fontStyle = FontStyle.Bold;

                Text rg = MakeText(rc.transform, "Grp", def.GroupText, 20, new Color(0.88f, 0.94f, 1f, 1f), TextAnchor.MiddleLeft, true, true, true);
                Anchor(rg.rectTransform, 0.06f, 0.40f, 0.97f, 0.55f);

                Text rb = MakeText(rc.transform, "Bonus", def.BonusDesc(1), 22, new Color(0.62f, 1f, 0.55f, 1f), TextAnchor.MiddleLeft, true, true, true);
                Anchor(rb.rectTransform, 0.06f, 0.26f, 0.97f, 0.40f);
                rb.fontStyle = FontStyle.Bold;

                Text bl;
                Button btn = MakeButton(rc.transform, "BuyBtn", def.BaseCost.ToString(), def.UsePurpleGem ? RoyalPurple : Green, 24, out bl);
                AddPriceIcon(btn, bl, def.UsePurpleGem ? s.IconPurpleGem : s.Gem);
                Anchor((RectTransform)btn.transform, 0.06f, 0.04f, 0.94f, 0.24f);
                bl.fontStyle = FontStyle.Bold;

                rLvs[r] = rl; rBonuses[r] = rb; rBtns[r] = btn; rLbls[r] = bl;
            }

            // ==================== TAB 2: 4 SUPPLIES (2x2 GRID) ====================
            RectTransform tSupply = MakeNode("Tab_Supply", contentBox.transform);
            Stretch(tSupply, 16f);
            tabPanels[2] = tSupply.gameObject;

            Text goldDesc, healDesc, ignored;
            Button goldBtn = ShopSupplyCard(s, tSupply, "SupGold", s.Coin, "TÚI VÀNG", "Nhận ngay vàng treo 30 phút", GameBalance.GoldPouchGemCost + " KC", Orange, 0.0f, 0.52f, 0.49f, 0.98f, out goldDesc);
            Button shardBtn = ShopSupplyCard(s, tSupply, "SupGem", s.IconPurpleGem, "HỘP GEM TÍM", "Nhận ngay +" + GameBalance.ShardBundleAmount + " Gem Tím để nâng tướng", GameBalance.ShardBundleGemCost + " KC", RoyalPurple, 0.51f, 0.52f, 1.0f, 0.98f, out ignored);
            Button boostBtn = ShopSupplyCard(s, tSupply, "SupBoost", s.PotionGreen, "THUỐC x2", "x2 tốc bắn & x2 vàng trong 5 phút", GameBalance.MegaBoostGemCost + " KC", Green, 0.0f, 0.02f, 0.49f, 0.48f, out ignored);
            Button healBtn = ShopSupplyCard(s, tSupply, "SupHeal", s.IconHeart, "TIM THÀNH", "Hồi đầy 3 mạng của thành ngay", GameBalance.HealLivesGemCost + " KC", Red, 0.51f, 0.02f, 1.0f, 0.48f, out healDesc);

            // ==================== TAB 3: DEALS (DAILY + STARTER + 3 DIA PACKS) ====================
            RectTransform tDeals = MakeNode("Tab_Deals", contentBox.transform);
            Stretch(tDeals, 16f);
            tabPanels[3] = tDeals.gameObject;

            Image dailyCard = MakeImage(tDeals, "DailyCard", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(dailyCard.rectTransform, 0.0f, 0.74f, 1.0f, 1.0f);
            Image dIco = MakeImage(dailyCard.transform, "Ico", s.GiftBox, Color.white);
            Place(dIco.rectTransform, 0.11f, 0.50f, 120f, 120f);
            dIco.preserveAspect = true;
            Text dTitle = MakeText(dailyCard.transform, "Title", "QUÀ MIỄN PHÍ HẰNG NGÀY", 28, Color.white, TextAnchor.MiddleLeft, true, true, true);
            Anchor(dTitle.rectTransform, 0.21f, 0.52f, 0.68f, 0.92f);
            dTitle.fontStyle = FontStyle.Bold;
            Text dDesc = MakeText(dailyCard.transform, "Desc", "+" + GameBalance.DailyFreeDia + " Kim Cương & +" + GameBalance.DailyFreePurpleGems + " Gem Tím mỗi ngày!", 22, new Color(0.62f, 1f, 0.55f, 1f), TextAnchor.MiddleLeft, true, true, true);
            Anchor(dDesc.rectTransform, 0.21f, 0.08f, 0.68f, 0.52f);
            Text dailyLbl;
            Button dailyBtn = MakeButton(dailyCard.transform, "DailyBtn", "NHẬN QUÀ", Green, 26, out dailyLbl);
            Anchor((RectTransform)dailyBtn.transform, 0.70f, 0.22f, 0.97f, 0.78f);
            dailyLbl.fontStyle = FontStyle.Bold;

            Image startCard = MakeImage(tDeals, "StarterCard", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(startCard.rectTransform, 0.0f, 0.46f, 1.0f, 0.72f);
            Image stIco = MakeImage(startCard.transform, "Ico", s.ChestRoyal, Color.white);
            Place(stIco.rectTransform, 0.11f, 0.50f, 130f, 130f);
            stIco.preserveAspect = true;
            Text stTitle = MakeText(startCard.transform, "Title", "GÓI KHỞI ĐẦU (1 LẦN)", 28, new Color(1f, 0.88f, 0.36f, 1f), TextAnchor.MiddleLeft, true, true, true);
            Anchor(stTitle.rectTransform, 0.21f, 0.62f, 0.68f, 0.92f);
            stTitle.fontStyle = FontStyle.Bold;
            Text stDesc = MakeText(startCard.transform, "Desc", "+500 Kim Cương  |  +50 Gem Tím  |  1 Trang bị Hiếm+  |  1 Rune 5 sao!", 22, Color.white, TextAnchor.MiddleLeft, true, true, true);
            Anchor(stDesc.rectTransform, 0.21f, 0.08f, 0.68f, 0.62f);
            Text startLbl;
            Button starterBtn = MakeButton(startCard.transform, "StarterBtn", "NHẬN MIỄN PHÍ", Orange, 26, out startLbl);
            Anchor((RectTransform)starterBtn.transform, 0.70f, 0.22f, 0.97f, 0.78f);
            startLbl.fontStyle = FontStyle.Bold;

            string[] packTitles = { "+300 KIM CƯƠNG", "+900 KIM CƯƠNG", "+2.500 KIM CƯƠNG" };
            string[] packBtnsTxt = { "$0.99 (DEMO)", "$2.99 (DEMO)", "$6.99 (DEMO)" };
            var diaPackBtns = new Button[3];
            for (int p = 0; p < 3; p++)
            {
                float x0 = p * 0.338f;
                float x1 = x0 + 0.322f;
                Image pc = MakeImage(tDeals, "DiaPack" + p, s.ParchmentCard, Color.white, Image.Type.Sliced);
                Anchor(pc.rectTransform, x0, 0.00f, x1, 0.44f);

                Image pIco = MakeImage(pc.transform, "Ico", s.Gem, Color.white);
                Place(pIco.rectTransform, 0.5f, 0.70f, 120f, 120f);
                pIco.preserveAspect = true;

                Text pt = MakeText(pc.transform, "Title", packTitles[p], 26, Color.white, TextAnchor.MiddleCenter, true, true, true);
                Anchor(pt.rectTransform, 0.04f, 0.32f, 0.96f, 0.50f);
                pt.fontStyle = FontStyle.Bold;

                Text pl;
                Button pb = MakeButton(pc.transform, "BuyBtn", packBtnsTxt[p], p == 2 ? Orange : Green, 22, out pl);
                Anchor((RectTransform)pb.transform, 0.06f, 0.05f, 0.94f, 0.26f);
                pl.fontStyle = FontStyle.Bold;
                diaPackBtns[p] = pb;
                pc.gameObject.SetActive(false);   // goi Kim Cuong NAP THU (demo) da go khoi ban phat hanh
            }

            // Footer: Tip + Quick Jump to HERO BAG
            Text tipTxt = MakeText(panel.transform, "FooterTip", string.Empty, 22, Color.white, TextAnchor.MiddleLeft, true, true, true);
            Anchor(tipTxt.rectTransform, 0.04f, 0.020f, 0.58f, 0.100f);

            Text heroLbl;
            Button heroBtn = MakeButton(panel.transform, "OpenHero", "TÚI TƯỚNG ->", RoyalBlue, 26, out heroLbl);
            Anchor((RectTransform)heroBtn.transform, 0.60f, 0.022f, 0.96f, 0.098f);
            heroLbl.fontStyle = FontStyle.Bold;

            // ==================== ANIMATED CHEST OPENING & LOOT REVEAL OVERLAY ====================
            // Nen PHANG, toi, phu KIN toan man hinh (truoc day dung sprite bo goc nen ho 4 goc va chi phu 1 phan)
            Image revealOverlay = MakeImage(dim.transform, "ChestRevealOverlay", null, new Color(0.03f, 0.02f, 0.06f, 0.95f), Image.Type.Simple, true);
            Stretch(revealOverlay.rectTransform, -120f);

            Image revealBox = MakeImage(revealOverlay.transform, "RevealBox", null, new Color(0f, 0f, 0f, 0f), Image.Type.Simple, false);
            Stretch(revealBox.rectTransform, 120f);

            // 2 lop tia sang xoay nguoc chieu phia sau ruong
            Image revealRaysA = MakeImage(revealBox.transform, "RaysA", s.RevealRays, new Color(1f, 0.9f, 0.5f, 0f), Image.Type.Simple, false);
            Place(revealRaysA.rectTransform, 0.5f, 0.5f, 1700f, 1700f);
            Image revealRaysB = MakeImage(revealBox.transform, "RaysB", s.RevealRays, new Color(1f, 1f, 1f, 0f), Image.Type.Simple, false);
            Place(revealRaysB.rectTransform, 0.5f, 0.5f, 1150f, 1150f);

            Image revealGlow = MakeImage(revealBox.transform, "RevealGlow", s.RangeCircle, new Color(1f, 0.88f, 0.35f, 0.35f), Image.Type.Simple, false);
            Place(revealGlow.rectTransform, 0.5f, 0.5f, 760f, 760f);
            revealGlow.preserveAspect = true;

            Text revealHeader = MakeText(revealBox.transform, "RevealHeader", "ĐANG MỞ RƯƠNG...", 36, new Color(1f, 0.90f, 0.40f, 1f), TextAnchor.MiddleCenter, true, true, true);
            Anchor(revealHeader.rectTransform, 0.06f, 0.83f, 0.94f, 0.95f);
            revealHeader.fontStyle = FontStyle.Bold;

            Image revealChest = MakeImage(revealBox.transform, "RevealChest", s.ChestRoyal, Color.white);
            Place(revealChest.rectTransform, 0.5f, 0.5f, 440f, 385f);
            revealChest.preserveAspect = true;

            RectTransform revealRow = MakeNode("RevealCardsRow", revealBox.transform);
            Anchor(revealRow, 0.06f, 0.17f, 0.94f, 0.56f);
            var hlg = revealRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 22f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            var revCards = new GameObject[3];
            var revCardBgs = new Image[3];
            var revCardIcons = new Image[3];
            var revCardTitles = new Text[3];
            var revCardSubs = new Text[3];
            for (int c = 0; c < 3; c++)
            {
                Image cardBg = MakeImage(revealRow, "LootCard" + c, s.ParchmentCard, RoyalBlue, Image.Type.Sliced);
                cardBg.rectTransform.sizeDelta = new Vector2(272f, 268f);

                Image cardInner = MakeImage(cardBg.transform, "Inner", s.DarkWoodInset, new Color(0.10f, 0.11f, 0.13f, 0.92f), Image.Type.Sliced);
                Stretch(cardInner.rectTransform, 6f);

                Image ico = MakeImage(cardInner.transform, "Icon", s.Runes[c], Color.white);
                Place(ico.rectTransform, 0.5f, 0.67f, 108f, 108f);
                ico.preserveAspect = true;

                Text ct = MakeText(cardInner.transform, "Title", "VẬT PHẨM", 22, Color.white, TextAnchor.MiddleCenter, true, true, false);
                Anchor(ct.rectTransform, 0.06f, 0.22f, 0.94f, 0.45f);
                ct.fontStyle = FontStyle.Bold;

                Text cs = MakeText(cardInner.transform, "Sub", "+Chỉ số", 20, new Color(0.62f, 1f, 0.55f, 1f), TextAnchor.MiddleCenter, true, true, true);
                Anchor(cs.rectTransform, 0.06f, 0.04f, 0.94f, 0.22f);
                cs.fontStyle = FontStyle.Bold;

                revCards[c] = cardBg.gameObject;
                revCardBgs[c] = cardBg;
                revCardIcons[c] = ico;
                revCardTitles[c] = ct;
                revCardSubs[c] = cs;
            }

            Text collectLbl;
            Button collectBtn = MakeButton(revealBox.transform, "CollectBtn", "NHẬN", Green, 26, out collectLbl);
            Anchor((RectTransform)collectBtn.transform, 0.30f, 0.05f, 0.70f, 0.17f);
            collectLbl.fontStyle = FontStyle.Bold;

            // Sao lap lanh (dung lai nhieu lan) + nhay sang toan man hinh luc ruong bung mo
            RectTransform sparkRoot = MakeNode("Sparkles", revealBox.transform);
            Stretch(sparkRoot);
            var revealSparkles = new Image[30];
            for (int sp = 0; sp < revealSparkles.Length; sp++)
            {
                Image spImg = MakeImage(sparkRoot, "Sparkle" + sp, s.RevealSparkle, Color.white, Image.Type.Simple, false);
                Place(spImg.rectTransform, 0.5f, 0.5f, 28f, 28f);
                spImg.gameObject.SetActive(false);
                revealSparkles[sp] = spImg;
            }
            Image revealFlash = MakeImage(revealOverlay.transform, "Flash", null, new Color(1f, 1f, 1f, 0f), Image.Type.Simple, false);
            Stretch(revealFlash.rectTransform);

            revealOverlay.gameObject.SetActive(false);

            var modal = dim.gameObject.AddComponent<ShopModal>();
            SetObject(modal, "art", art);
            SetObject(modal, "goldText", goldTxt);
            SetObject(modal, "diaText", diaTxt);
            SetObject(modal, "gemText", gemTxt);
            SetObject(modal, "resultBannerText", bannerText);
            SetObject(modal, "resultBannerBg", bannerBg);
            SetObject(modal, "footerTipText", tipTxt);
            SetArray(modal, "tabButtons", tabBtns);
            SetArray(modal, "tabBgs", tabBgs);
            SetArray(modal, "tabPanels", tabPanels);
            SetObject(modal, "pityText", pityTxt);
            SetObject(modal, "pityFill", pityFill);
            SetObject(modal, "adChestButton", adBtn);
            SetObject(modal, "stdChest1Button", std1Btn);
            SetObject(modal, "stdChest5Button", std5Btn);
            SetObject(modal, "goldChestButton", goldChestBtn);
            SetObject(modal, "royalDiaButton", royalDiaBtn);
            SetObject(modal, "royalGemButton", royalGemBtn);
            SetArray(modal, "relicLvTexts", rLvs);
            SetArray(modal, "relicBonusTexts", rBonuses);
            SetArray(modal, "relicBuyButtons", rBtns);
            SetArray(modal, "relicBuyLabels", rLbls);
            SetObject(modal, "goldPouchButton", goldBtn);
            SetObject(modal, "goldPouchDescText", goldDesc);
            SetObject(modal, "shardBundleButton", shardBtn);
            SetObject(modal, "megaBoostButton", boostBtn);
            SetObject(modal, "healLivesButton", healBtn);
            SetObject(modal, "healLivesDescText", healDesc);
            SetObject(modal, "dailyDealButton", dailyBtn);
            SetObject(modal, "dailyDealLabel", dailyLbl);
            SetObject(modal, "starterPackButton", starterBtn);
            SetObject(modal, "starterPackLabel", startLbl);
            SetArray(modal, "diaPackButtons", diaPackBtns);
            SetObject(modal, "chestRevealOverlay", revealOverlay.gameObject);
            SetObject(modal, "revealGlowImage", revealGlow);
            SetObject(modal, "revealRaysA", revealRaysA);
            SetObject(modal, "revealRaysB", revealRaysB);
            SetObject(modal, "revealFlash", revealFlash);
            SetArray(modal, "revealSparkles", revealSparkles);
            SetObject(modal, "revealChestImage", revealChest);
            SetObject(modal, "revealHeaderText", revealHeader);
            SetObject(modal, "revealCardsRow", revealRow.gameObject);
            SetArray(modal, "revealCards", revCards);
            SetArray(modal, "revealCardBgs", revCardBgs);
            SetArray(modal, "revealCardIcons", revCardIcons);
            SetArray(modal, "revealCardTitles", revCardTitles);
            SetArray(modal, "revealCardSubs", revCardSubs);
            SetObject(modal, "revealCollectButton", collectBtn);
            SetObject(modal, "openHeroButton", heroBtn);
            SetObject(modal, "closeButton", close);
            RectTransform shopTabsRect = MakeNode("ShopTabsRect", panel.transform);   // hang 4 tab cua Cua Hang cho huong dan
            Anchor(shopTabsRect, 0.04f, 0.795f, 0.96f, 0.855f);
            SetObject(modal, "guideOverlay", BuildAldricGuideOverlay(dim.transform, s, art,
                new RectTransform[] { shopTabsRect, contentBox.rectTransform, pityBox.rectTransform, tabBgs[1].rectTransform }));
            return dim.gameObject;
        }

        static AldricGuideOverlay BuildAldricGuideOverlay(Transform parent, SpriteSet s, ArtConfig art, RectTransform[] targets)
        {
            Image overlay = MakeImage(parent, "AldricGuideOverlay", null, Color.clear, Image.Type.Simple, true);
            Stretch(overlay.rectTransform);

            // 4 tam toi bao quanh lo sang (AldricGuideOverlay.ApplySpotlight dat anchor theo tung buoc)
            Color gdim = new Color(0.02f, 0.04f, 0.08f, 0.72f);
            Image gDimTop = MakeImage(overlay.transform, "DimTop", null, gdim, Image.Type.Simple, false);
            Image gDimBottom = MakeImage(overlay.transform, "DimBottom", null, gdim, Image.Type.Simple, false);
            Image gDimLeft = MakeImage(overlay.transform, "DimLeft", null, gdim, Image.Type.Simple, false);
            Image gDimRight = MakeImage(overlay.transform, "DimRight", null, gdim, Image.Type.Simple, false);
            Image gHighlight = MakeImage(overlay.transform, "HighlightFrame", s.HighlightFrame, new Color(1f, 0.88f, 0.22f, 1f), Image.Type.Sliced, false);
            gHighlight.gameObject.SetActive(false);

            // Hop hoi thoai CUNG KIEU hop huong dan dau (nen panel toi, tieu de vang, chu trang)
            Image box = MakeImage(overlay.transform, "DialogueBox", s.Panel, new Color(0.10f, 0.11f, 0.13f, 0.94f), Image.Type.Sliced, true);
            Anchor(box.rectTransform, 0.06f, 0.10f, 0.94f, 0.26f);

            Image avaFrame = MakeImage(box.transform, "AvatarFrame", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(avaFrame.rectTransform, 0.018f, 0.11f, 0.148f, 0.89f);
            Image ava = MakeImage(avaFrame.transform, "HeroAvatar", s.HeroAvatars[0], Color.white);
            Stretch(ava.rectTransform, 6f);
            ava.preserveAspect = true;
            avaFrame.gameObject.SetActive(false);

            Text speaker = MakeText(box.transform, "SpeakerName", StoryScript.CommanderTitle, 24, new Color(1f, 0.88f, 0.30f, 1f), TextAnchor.MiddleLeft, true, false, true);
            Anchor(speaker.rectTransform, 0.035f, 0.70f, 0.72f, 0.95f);
            speaker.fontStyle = FontStyle.Bold;

            Text step = MakeText(box.transform, "StepCount", "1/1", 24, new Color(0.84f, 0.86f, 0.92f, 0.85f), TextAnchor.MiddleRight, true, false, true);
            Anchor(step.rectTransform, 0.72f, 0.70f, 0.965f, 0.95f);
            step.fontStyle = FontStyle.Bold;

            Text body = MakeText(box.transform, "DialogueBody", string.Empty, 29, Color.white, TextAnchor.MiddleLeft, true, true, false);
            Anchor(body.rectTransform, 0.035f, 0.22f, 0.965f, 0.70f);
            body.lineSpacing = 1.05f;
            body.fontStyle = FontStyle.Bold;
            body.resizeTextForBestFit = true;
            body.resizeTextMinSize = 20;
            body.resizeTextMaxSize = 29;

            Text tapHint = MakeText(box.transform, "TapHint", "CHẠM ĐỂ TIẾP TỤC", 18, new Color(1f, 0.92f, 0.48f, 1f), TextAnchor.MiddleRight, true, false, true);
            Anchor(tapHint.rectTransform, 0.50f, 0.03f, 0.965f, 0.20f);
            tapHint.fontStyle = FontStyle.Bold;

            Image gHand = MakeImage(overlay.transform, "HandPointer", s.Hand, Color.white, Image.Type.Simple, false);
            Place(gHand.rectTransform, 0.5f, 0.5f, 96f, 108f);
            gHand.gameObject.SetActive(false);

            Image tapImg = MakeImage(overlay.transform, "TapAnywhere", null, Color.clear, Image.Type.Simple, true);
            Stretch(tapImg.rectTransform);
            Button tapBtn = tapImg.gameObject.AddComponent<Button>();
            tapBtn.transition = Selectable.Transition.None;

            overlay.gameObject.SetActive(false);
            var comp = overlay.gameObject.AddComponent<AldricGuideOverlay>();
            SetArray(comp, "targets", targets);
            SetObject(comp, "dimTop", gDimTop.rectTransform);
            SetObject(comp, "dimBottom", gDimBottom.rectTransform);
            SetObject(comp, "dimLeft", gDimLeft.rectTransform);
            SetObject(comp, "dimRight", gDimRight.rectTransform);
            SetObject(comp, "highlight", gHighlight.rectTransform);
            SetObject(comp, "highlightImage", gHighlight);
            SetObject(comp, "hand", gHand.rectTransform);
            SetObject(comp, "boxRect", box.rectTransform);
            SetObject(comp, "art", art);
            SetObject(comp, "avatarImage", ava);
            SetObject(comp, "speakerText", speaker);
            SetObject(comp, "stepText", step);
            SetObject(comp, "bodyText", body);
            SetObject(comp, "tapHintText", tapHint);
            SetObject(comp, "tapAnywhereButton", tapBtn);
            return comp;
        }

        /// <summary>Chip tien te cua Cua Hang (doc): bieu tuong lon + so lon, chu vien de doc tren nen sang.</summary>
        static Text MakeShopCurrencyChip(SpriteSet s, Transform parent, string name, Sprite icon, float x0, float x1, float y0, float y1)
        {
            Image bg = MakeImage(parent, name, s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(bg.rectTransform, x0, y0, x1, y1);
            Image ico = MakeImage(bg.transform, "Ico", icon, Color.white);
            Place(ico.rectTransform, 0.15f, 0.50f, 48f, 48f);
            ico.preserveAspect = true;
            Text val = MakeText(bg.transform, "Val", "0", 28, Color.white, TextAnchor.MiddleRight, true, true, true);
            Anchor(val.rectTransform, 0.30f, 0.05f, 0.94f, 0.95f);
            val.fontStyle = FontStyle.Bold;
            return val;
        }

        /// <summary>Dau the ruong cho the rong ~455px: chu to de doc.</summary>
        static void ShopChestHeader(Transform parent, Sprite chestIcon, string tag, Color tagColor, string title, string desc)
        {
            Text tg = MakeText(parent, "Tag", tag, 22, tagColor, TextAnchor.MiddleCenter, true, true, true);
            Anchor(tg.rectTransform, 0.06f, 0.89f, 0.94f, 0.99f);
            tg.fontStyle = FontStyle.Bold;

            Image ico = MakeImage(parent, "ChestIco", chestIcon, Color.white);
            Anchor(ico.rectTransform, 0.10f, 0.47f, 0.90f, 0.89f);   // ruong to, chiem gan nua the
            ico.preserveAspect = true;

            Text t = MakeText(parent, "Title", title, 28, Color.white, TextAnchor.MiddleCenter, true, true, true);
            Anchor(t.rectTransform, 0.04f, 0.36f, 0.96f, 0.47f);
            t.fontStyle = FontStyle.Bold;

            Text d = MakeText(parent, "Desc", desc, 19, new Color(0.90f, 0.95f, 1f, 1f), TextAnchor.MiddleCenter, true, true, false);
            Anchor(d.rectTransform, 0.04f, 0.21f, 0.96f, 0.36f);
        }

        /// <summary>The vat tu doc (~455 x 490): bieu tuong tren, ten, mo ta, nut gia duoi.</summary>
        static Button ShopSupplyCard(SpriteSet s, Transform parent, string name, Sprite icon, string title, string desc,
            string priceLabel, Color btnColor, float x0, float y0, float x1, float y1, out Text descText)
        {
            Image card = MakeImage(parent, name, s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(card.rectTransform, x0, y0, x1, y1);

            Image ico = MakeImage(card.transform, "Icon", icon, Color.white);
            Place(ico.rectTransform, 0.5f, 0.74f, 130f, 130f);
            ico.preserveAspect = true;

            Text t = MakeText(card.transform, "Title", title, 28, Color.white, TextAnchor.MiddleCenter, true, true, true);
            Anchor(t.rectTransform, 0.05f, 0.47f, 0.95f, 0.60f);
            t.fontStyle = FontStyle.Bold;

            descText = MakeText(card.transform, "Desc", desc, 21, new Color(0.90f, 0.95f, 1f, 1f), TextAnchor.UpperCenter, true, true, false);
            Anchor(descText.rectTransform, 0.06f, 0.26f, 0.94f, 0.47f);

            Text bl;
            Button btn = MakeButton(card.transform, "Buy", priceLabel, btnColor, 26, out bl);
            Anchor((RectTransform)btn.transform, 0.08f, 0.05f, 0.92f, 0.23f);
            bl.fontStyle = FontStyle.Bold;
            return btn;
        }

        static void BuildChestHeader(Transform parent, Sprite chestIcon, string tag, Color tagColor, string title, string desc)
        {
            Text tg = MakeText(parent, "Tag", tag, 15, tagColor, TextAnchor.MiddleCenter, false, true, true);
            Anchor(tg.rectTransform, 0.06f, 0.85f, 0.94f, 0.96f);
            tg.fontStyle = FontStyle.Bold;

            Image ico = MakeImage(parent, "ChestIco", chestIcon, Color.white);
            Anchor(ico.rectTransform, 0.24f, 0.48f, 0.76f, 0.85f);
            ico.preserveAspect = true;

            Text t = MakeText(parent, "Title", title, 21, Color.white, TextAnchor.MiddleCenter, false, true, true);
            Anchor(t.rectTransform, 0.05f, 0.36f, 0.95f, 0.48f);
            t.fontStyle = FontStyle.Bold;

            Text d = MakeText(parent, "Desc", desc, 16, new Color(0.86f, 0.77f, 0.74f, 1f), TextAnchor.MiddleCenter, false, true, false);
            Anchor(d.rectTransform, 0.05f, 0.22f, 0.95f, 0.37f);
        }

        static Button MakeSupplyCard(SpriteSet s, Transform parent, string name, Sprite icon, string title, string desc,
            string priceLabel, Color btnColor, float x0, float y0, float x1, float y1, out Text descText)
        {
            Image card = MakeImage(parent, name, s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(card.rectTransform, x0, y0, x1, y1);

            Image ico = MakeImage(card.transform, "Icon", icon, Color.white);
            Place(ico.rectTransform, 0.10f, 0.50f, 74f, 74f);
            ico.preserveAspect = true;

            Text t = MakeText(card.transform, "Title", title, 20, Color.white, TextAnchor.MiddleLeft, false, true, true);
            Anchor(t.rectTransform, 0.20f, 0.54f, 0.72f, 0.92f);
            t.fontStyle = FontStyle.Bold;

            descText = MakeText(card.transform, "Desc", desc, 16, new Color(0.86f, 0.77f, 0.74f, 1f), TextAnchor.MiddleLeft, false, true, false);
            Anchor(descText.rectTransform, 0.20f, 0.10f, 0.72f, 0.54f);

            Text bl;
            Button btn = MakeButton(card.transform, "Buy", priceLabel, btnColor, 19, out bl);
            Anchor((RectTransform)btn.transform, 0.74f, 0.20f, 0.97f, 0.80f);
            bl.fontStyle = FontStyle.Bold;
            return btn;
        }

        /// <summary>Popup DAU TRUONG: 6 doi thu moi ngay (avatar Tuong, THONG TIN, KHIEU CHIEN) + bang thong tin doi thu + 3 trang huong dan.</summary>
        static GameObject BuildArenaModal(SpriteSet s, ArtConfig art)
        {
            Image dim = MakeModalRoot("ArenaModal");
            // Toan man hinh doc 1080x1920: khung chiem gan het man, dai ruy-bang + nut dong nam o vien tren.
            Image panel = MakeImage(dim.transform, "Panel", s.WoodFrame, Color.white, Image.Type.Sliced, true);
            Anchor(panel.rectTransform, 0f, 0f, 1f, 1f, 12f, 12f, 12f, 150f);
            Image titleRib = MakeImage(panel.transform, "TitleRibbon", s.RibbonBanner, Color.white, Image.Type.Sliced);
            Place(titleRib.rectTransform, 0.5f, 1f, 720f, 120f);
            Text title = MakeText(titleRib.transform, "Title", "ĐẤU TRƯỜNG", 52, Color.white, TextAnchor.MiddleCenter, false, true, true);
            title.fontStyle = FontStyle.Bold;
            Anchor(title.rectTransform, 0.14f, 0.14f, 0.86f, 0.88f);
            Button close = MakeCloseSeal(panel.transform, "Close");
            Place((RectTransform)close.transform, 0.94f, 1f, 96f, 96f);

            Image inset = MakeImage(panel.transform, "Inset", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(inset.rectTransform, 0.03f, 0.025f, 0.97f, 0.94f);

            Image rankStrip = MakeImage(inset.transform, "RankStrip", s.Panel, RoyalBlue, Image.Type.Sliced);
            Anchor(rankStrip.rectTransform, 0.01f, 0.932f, 0.99f, 0.992f);
            Image trophyIco = MakeImage(rankStrip.transform, "TrophyIcon", s.IconTrophy, Color.white);
            Anchor(trophyIco.rectTransform, 0.015f, 0.08f, 0.075f, 0.92f);
            trophyIco.preserveAspect = true;
            Text rankText = MakeText(rankStrip.transform, "Rank", "HẠNG ĐỒNG  •  0", 32, new Color(1f, 0.92f, 0.45f, 1f), TextAnchor.MiddleLeft, true, true, true);
            rankText.fontStyle = FontStyle.Bold;
            Anchor(rankText.rectTransform, 0.085f, 0.05f, 0.50f, 0.95f);
            Image swordsIco = MakeImage(rankStrip.transform, "AttemptsIcon", s.IconArena, Color.white);
            Anchor(swordsIco.rectTransform, 0.505f, 0.08f, 0.565f, 0.92f);
            swordsIco.preserveAspect = true;
            Text attemptsText = MakeText(rankStrip.transform, "Attempts", "5/5", 34, Color.white, TextAnchor.MiddleLeft, true, true, true);
            attemptsText.fontStyle = FontStyle.Bold;
            Anchor(attemptsText.rectTransform, 0.575f, 0.05f, 0.70f, 0.95f);
            Text rankBtnLbl;
            Button rankBtn = MakeButton(rankStrip.transform, "LeaderboardButton", "XẾP HẠNG", Orange, 28, out rankBtnLbl);
            Anchor((RectTransform)rankBtn.transform, 0.715f, 0.10f, 0.985f, 0.90f);
            Text hintText = MakeText(inset.transform, "Hint", "", 24, Color.white, TextAnchor.MiddleCenter, true, true, false);
            Anchor(hintText.rectTransform, 0.02f, 0.885f, 0.98f, 0.93f);

            // Vung cuon doc chua 6 the doi thu (dat tay, khong dung layout de de bind)
            Image listBox = MakeImage(inset.transform, "List", null, new Color(1f, 1f, 1f, 0f), Image.Type.Simple, true);
            Anchor(listBox.rectTransform, 0.01f, 0.01f, 0.99f, 0.88f);
            RectTransform viewport = MakeNode("Viewport", listBox.transform);
            Anchor(viewport, 0f, 0f, 1f, 1f, 4f, 4f, 4f, 4f);
            viewport.gameObject.AddComponent<RectMask2D>();
            const int Rows = 6;
            const float CardW = 840f, CardH = 250f, CardGap = 14f, CardPad = 12f;
            RectTransform listContent = MakeNode("Content", viewport);
            listContent.anchorMin = new Vector2(0f, 1f);
            listContent.anchorMax = new Vector2(1f, 1f);
            listContent.pivot = new Vector2(0.5f, 1f);
            listContent.anchoredPosition = Vector2.zero;
            listContent.sizeDelta = new Vector2(0f, CardPad * 2f + Rows * CardH + (Rows - 1) * CardGap);
            var listScroll = listBox.gameObject.AddComponent<ScrollRect>();
            listScroll.viewport = viewport;
            listScroll.content = listContent;
            listScroll.horizontal = false;
            listScroll.vertical = true;
            listScroll.movementType = ScrollRect.MovementType.Clamped;
            listScroll.scrollSensitivity = 45f;

            var rowRoots = new Object[Rows];
            var rowAvatar = new Object[Rows];
            var rowName = new Object[Rows];
            var rowSub = new Object[Rows];
            var rowReward = new Object[Rows];
            var rowInfo = new Object[Rows];
            var rowFight = new Object[Rows];
            var rowFightLabel = new Object[Rows];
            for (int i = 0; i < Rows; i++)
            {
                float cy = CardPad + i * (CardH + CardGap);
                Image card = MakeImage(listContent, "Row" + i, s.Panel, new Color(0.24f, 0.26f, 0.30f, 1f), Image.Type.Sliced, false);
                // The vua phai (~840px), can giua vung cuon
                card.rectTransform.anchorMin = new Vector2(0.5f, 1f);
                card.rectTransform.anchorMax = new Vector2(0.5f, 1f);
                card.rectTransform.pivot = new Vector2(0.5f, 1f);
                card.rectTransform.sizeDelta = new Vector2(CardW, CardH);
                card.rectTransform.anchoredPosition = new Vector2(0f, -cy);
                Image avBg = MakeImage(card.transform, "AvatarBg", s.ParchmentCard, Color.white, Image.Type.Sliced);
                Anchor(avBg.rectTransform, 0.02f, 0.08f, 0.19f, 0.92f);
                Image av = MakeImage(avBg.transform, "Avatar", s.HeroAvatars[0], Color.white);
                Stretch(av.rectTransform, 6f);
                av.preserveAspect = true;
                Text nm = MakeText(card.transform, "Name", "ĐỐI THỦ", 34, Color.white, TextAnchor.MiddleLeft, true, true, true);
                nm.fontStyle = FontStyle.Bold;
                Anchor(nm.rectTransform, 0.205f, 0.64f, 0.635f, 0.96f);
                Text sub = MakeText(card.transform, "Sub", "", 24, Color.white, TextAnchor.MiddleLeft, true, true, false);
                Anchor(sub.rectTransform, 0.205f, 0.34f, 0.635f, 0.64f);
                Text rew = MakeText(card.transform, "Reward", "", 22, new Color(1f, 0.94f, 0.5f, 1f), TextAnchor.MiddleLeft, true, true, false);
                Anchor(rew.rectTransform, 0.205f, 0.03f, 0.635f, 0.34f);
                Text infoLbl;
                Button infoBtn = MakeButton(card.transform, "Info", "THÔNG TIN", Orange, 26, out infoLbl);
                Anchor((RectTransform)infoBtn.transform, 0.655f, 0.53f, 0.98f, 0.92f);
                Text fightLbl;
                Button fightBtn = MakeButton(card.transform, "Fight", "KHIÊU CHIẾN", Red, 26, out fightLbl);
                Anchor((RectTransform)fightBtn.transform, 0.655f, 0.08f, 0.98f, 0.47f);
                rowRoots[i] = card.gameObject; rowAvatar[i] = av; rowName[i] = nm; rowSub[i] = sub; rowReward[i] = rew;
                rowInfo[i] = infoBtn; rowFight[i] = fightBtn; rowFightLabel[i] = fightLbl;
            }

            // ---- Bang THONG TIN doi thu ----
            // Nam TREN popup Dau Truong va PHU KIN no (cung kich thuoc bang Xep Hang)
            Image info = MakeImage(dim.transform, "InfoPanel", s.WoodFrame, Color.white, Image.Type.Sliced, true);
            Anchor(info.rectTransform, 0f, 0f, 1f, 1f, 12f, 12f, 12f, 150f);
            Image infoBg = MakeImage(info.transform, "Bg", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(infoBg.rectTransform, 0.03f, 0.03f, 0.97f, 0.93f);
            // Dai ruy-bang tieu de nhu bang thong tin Tuong
            Image infoRib = MakeImage(info.transform, "Ribbon", s.RibbonBanner, Color.white, Image.Type.Sliced);
            Place(infoRib.rectTransform, 0.5f, 1f, 720f, 120f);
            Text infoRibTxt = MakeText(infoRib.transform, "Title", "THÔNG TIN ĐỐI THỦ", 38, Color.white, TextAnchor.MiddleCenter, false, true, true);
            infoRibTxt.fontStyle = FontStyle.Bold;
            Anchor(infoRibTxt.rectTransform, 0.15f, 0.12f, 0.85f, 0.90f);

            // Hang tren: the Tuong giua + 4 o trang bi hai ben (nhu o Rune cua Sanh Tuong)
            Image portraitCard = MakeImage(infoBg.transform, "PortraitFrame", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(portraitCard.rectTransform, 0.18f, 0.62f, 0.82f, 0.94f);
            Image infoPortrait = MakeImage(portraitCard.transform, "Portrait", s.Hero, Color.white);
            Anchor(infoPortrait.rectTransform, 0.06f, 0.06f, 0.94f, 0.96f);
            infoPortrait.preserveAspect = true;

            Sprite[] gearIcons = { s.IconStatSword, s.IconStatShield, s.IconCrown, s.IconPurpleGem };
            float[,] gearRects =
            {
                { 0.05f, 0.785f, 0.26f, 0.94f },
                { 0.05f, 0.62f, 0.26f, 0.775f },
                { 0.74f, 0.785f, 0.95f, 0.94f },
                { 0.74f, 0.62f, 0.95f, 0.775f },
            };
            var slotFrames = new Object[4];
            var slotLabels = new Object[4];
            for (int g = 0; g < 4; g++)
            {
                Image sb = MakeImage(infoBg.transform, "GearSlot" + g, s.ParchmentCard, Color.white, Image.Type.Sliced);
                Anchor(sb.rectTransform, gearRects[g, 0], gearRects[g, 1], gearRects[g, 2], gearRects[g, 3]);
                Image frame = MakeImage(sb.transform, "RarityFrame", s.HighlightFrame, new Color(0.74f, 0.70f, 0.60f, 1f), Image.Type.Sliced);
                Stretch(frame.rectTransform, -3f);
                Image ico = MakeImage(sb.transform, "Icon", gearIcons[g], Color.white);
                Anchor(ico.rectTransform, 0.14f, 0.38f, 0.86f, 0.96f);
                ico.preserveAspect = true;
                Image pill = MakeImage(sb.transform, "Pill", s.PillTrack, new Color(0.10f, 0.11f, 0.13f, 0.96f), Image.Type.Sliced);
                Anchor(pill.rectTransform, 0.04f, 0.03f, 0.96f, 0.34f);
                Text pt = MakeText(pill.transform, "Lv", "TRỐNG", 22, new Color(1f, 0.94f, 0.50f, 1f), TextAnchor.MiddleCenter, false, true, true);
                Stretch(pt.rectTransform, 1f);
                pt.fontStyle = FontStyle.Bold;
                sb.gameObject.SetActive(false);   // bo 4 o (kiem / khien / vuong mien / ngoc) o popup thong tin doi thu
                slotFrames[g] = frame;
                slotLabels[g] = pt;
            }
            Text infoName = MakeText(infoBg.transform, "HeroName", "", 42, new Color(1f, 0.92f, 0.45f, 1f), TextAnchor.MiddleCenter, true, true, true);
            infoName.fontStyle = FontStyle.Bold;
            Anchor(infoName.rectTransform, 0.04f, 0.545f, 0.96f, 0.615f);
            Text infoRole = MakeText(infoBg.transform, "Role", "", 26, Color.white, TextAnchor.MiddleCenter, true, true, true);
            Anchor(infoRole.rectTransform, 0.04f, 0.49f, 0.96f, 0.545f);
            Image powerPill = MakeImage(infoBg.transform, "PowerPill", s.PillTrack, new Color(0.10f, 0.11f, 0.13f, 0.96f), Image.Type.Sliced);
            Anchor(powerPill.rectTransform, 0.18f, 0.425f, 0.82f, 0.485f);
            Text infoPower = MakeText(powerPill.transform, "Power", "", 32, new Color(1f, 0.92f, 0.45f, 1f), TextAnchor.MiddleCenter, true, true, true);
            infoPower.fontStyle = FontStyle.Bold;
            Stretch(infoPower.rectTransform, 2f);

            // Hang giua: so sanh luc chien; duoi: 6 chi so (2 cot x 3 hang) co icon
            Text infoCompare = MakeText(infoBg.transform, "Compare", "", 28, Color.white, TextAnchor.MiddleCenter, true, true, true);
            infoCompare.fontStyle = FontStyle.Bold;
            Anchor(infoCompare.rectTransform, 0.04f, 0.335f, 0.96f, 0.415f);
            Sprite[] statIcons = { s.IconHeart, s.IconStatSword, s.IconStatShield, s.IconStatTarget, s.IconStatSpeed, s.IconSkull };
            string[] statNames = { "MÁU", "CÔNG", "THỦ", "CHÍ MẠNG", "TỐC ĐÁNH", "ST CHÍ MẠNG" };
            var statValues = new Object[6];
            for (int st = 0; st < 6; st++)
            {
                float yTop = 0.325f - (st / 2) * 0.080f;
                float sx0 = (st % 2 == 0) ? 0.03f : 0.51f;
                Image row = MakeImage(infoBg.transform, "Stat" + st, s.Panel, new Color(0.24f, 0.26f, 0.30f, 1f), Image.Type.Sliced);
                Anchor(row.rectTransform, sx0, yTop - 0.072f, sx0 + 0.46f, yTop);
                Image si = MakeImage(row.transform, "Icon", statIcons[st], Color.white);
                Anchor(si.rectTransform, 0.02f, 0.10f, 0.14f, 0.90f);
                si.preserveAspect = true;
                Text sl = MakeText(row.transform, "Label", statNames[st], 22, Color.white, TextAnchor.MiddleLeft, true, true, true);
                Anchor(sl.rectTransform, 0.16f, 0.05f, 0.62f, 0.95f);
                Text sv = MakeText(row.transform, "Value", "0", 28, new Color(1f, 0.94f, 0.5f, 1f), TextAnchor.MiddleRight, true, true, true);
                sv.fontStyle = FontStyle.Bold;
                Anchor(sv.rectTransform, 0.62f, 0.05f, 0.96f, 0.95f);
                statValues[st] = sv;
            }
            // Dau X tron o goc tren-phai de dong; ben duoi CHI con 1 nut: KHIEU CHIEN hoac DA THANG
            Button infoClose = MakeCloseSeal(info.transform, "InfoClose");
            Place((RectTransform)infoClose.transform, 0.94f, 1f, 96f, 96f);
            Text infoFightLbl;
            Button infoFight = MakeButton(infoBg.transform, "InfoFight", "KHIÊU CHIẾN", Red, 36, out infoFightLbl);
            Anchor((RectTransform)infoFight.transform, 0.08f, 0.02f, 0.92f, 0.09f);
            info.gameObject.SetActive(false);

            // ---- Huong dan 3 trang (chi hien 1 lan) ----
            Image guide = MakeImage(panel.transform, "Guide", null, new Color(0f, 0f, 0f, 0.80f), Image.Type.Simple, true);
            Stretch(guide.rectTransform);
            Image gCard = MakeImage(guide.transform, "Card", s.Panel, new Color(0.10f, 0.11f, 0.13f, 0.96f), Image.Type.Sliced, true);   // dong bo hop huong dan: nen panel toi
            Anchor(gCard.rectTransform, 0.05f, 0.31f, 0.95f, 0.69f);
            Image gAv = MakeImage(gCard.transform, "Aldric", s.HeroAvatars[0], Color.white);
            Anchor(gAv.rectTransform, 0.04f, 0.60f, 0.27f, 0.94f);
            gAv.preserveAspect = true;
            Text gStep = MakeText(gCard.transform, "Step", "HƯỚNG DẪN 1/3", 28, new Color(1f, 0.92f, 0.45f, 1f), TextAnchor.MiddleLeft, true, true, true);
            Anchor(gStep.rectTransform, 0.30f, 0.82f, 0.96f, 0.94f);
            Text gTitle = MakeText(gCard.transform, "Title", "", 38, Color.white, TextAnchor.MiddleLeft, true, true, true);
            gTitle.fontStyle = FontStyle.Bold;
            Anchor(gTitle.rectTransform, 0.30f, 0.60f, 0.96f, 0.82f);
            Text gBody = MakeText(gCard.transform, "Body", "", 30, Color.white, TextAnchor.UpperLeft, true, true, false);
            Anchor(gBody.rectTransform, 0.06f, 0.25f, 0.94f, 0.58f);
            gBody.resizeTextForBestFit = true; gBody.resizeTextMinSize = 20; gBody.resizeTextMaxSize = 30;
            Text gNextLbl;
            Button gNext = MakeButton(gCard.transform, "Next", "TIẾP", Green, 34, out gNextLbl);
            Anchor((RectTransform)gNext.transform, 0.50f, 0.05f, 0.94f, 0.20f);

            // ---- Bang XEP HANG: PHU TOAN BO popup Dau Truong (cung khung go, cung le voi Panel; anh em SAU Panel nen nam tren cung) ----
            Image lb = MakeImage(dim.transform, "LeaderboardPanel", s.WoodFrame, Color.white, Image.Type.Sliced, true);
            Anchor(lb.rectTransform, 0f, 0f, 1f, 1f, 12f, 12f, 12f, 150f);
            Image lbBg = MakeImage(lb.transform, "Bg", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(lbBg.rectTransform, 0.03f, 0.025f, 0.97f, 0.94f);
            Image lbRib = MakeImage(lb.transform, "Ribbon", s.RibbonBanner, Color.white, Image.Type.Sliced);
            Place(lbRib.rectTransform, 0.5f, 1f, 720f, 120f);
            Text lbRibTxt = MakeText(lbRib.transform, "Title", "XẾP HẠNG", 52, Color.white, TextAnchor.MiddleCenter, false, true, true);
            lbRibTxt.fontStyle = FontStyle.Bold;
            Anchor(lbRibTxt.rectTransform, 0.14f, 0.14f, 0.86f, 0.88f);
            Button lbClose = MakeCloseSeal(lb.transform, "Close");
            Place((RectTransform)lbClose.transform, 0.94f, 1f, 96f, 96f);

            Image lbListBox = MakeImage(lbBg.transform, "List", null, new Color(1f, 1f, 1f, 0f), Image.Type.Simple, true);
            Anchor(lbListBox.rectTransform, 0.01f, 0.115f, 0.99f, 0.985f);
            RectTransform lbViewport = MakeNode("Viewport", lbListBox.transform);
            Anchor(lbViewport, 0f, 0f, 1f, 1f, 4f, 4f, 4f, 4f);
            lbViewport.gameObject.AddComponent<RectMask2D>();
            RectTransform lbContent = MakeNode("Content", lbViewport);
            lbContent.anchorMin = new Vector2(0f, 1f);
            lbContent.anchorMax = new Vector2(1f, 1f);
            lbContent.pivot = new Vector2(0.5f, 1f);
            lbContent.anchoredPosition = Vector2.zero;
            lbContent.sizeDelta = new Vector2(0f, 400f);
            var lbScroll = lbListBox.gameObject.AddComponent<ScrollRect>();
            lbScroll.viewport = lbViewport;
            lbScroll.content = lbContent;
            lbScroll.horizontal = false;
            lbScroll.vertical = true;
            lbScroll.movementType = ScrollRect.MovementType.Clamped;
            lbScroll.scrollSensitivity = 45f;
            ArenaRankRow rankTemplate = BuildRankRow(s, lbContent, "RowTemplate", true);
            rankTemplate.gameObject.SetActive(false);

            Image mineZone = MakeImage(lbBg.transform, "MineZone", s.Panel, new Color(0.08f, 0.09f, 0.11f, 0.85f), Image.Type.Sliced);
            Anchor(mineZone.rectTransform, 0.01f, 0.008f, 0.99f, 0.105f);
            ArenaRankRow rankMine = BuildRankRow(s, mineZone.transform, "MyRow", false);
            lb.gameObject.SetActive(false);

            var modal = dim.gameObject.AddComponent<ArenaModal>();
            SetObject(modal, "rankButton", rankBtn);
            SetObject(modal, "rankRoot", lb.gameObject);
            SetObject(modal, "rankCloseButton", lbClose);
            SetObject(modal, "rankScroll", lbScroll);
            SetObject(modal, "rankContent", lbContent);
            SetObject(modal, "rankRowTemplate", rankTemplate);
            SetObject(modal, "rankMine", rankMine);
            SetObject(modal, "art", art);
            SetObject(modal, "closeButton", close);
            SetObject(modal, "rankText", rankText);
            SetObject(modal, "attemptsText", attemptsText);
            SetObject(modal, "hintText", hintText);
            SetArray(modal, "rowRoots", rowRoots);
            SetArray(modal, "rowAvatar", rowAvatar);
            SetArray(modal, "rowName", rowName);
            SetArray(modal, "rowSub", rowSub);
            SetArray(modal, "rowReward", rowReward);
            SetArray(modal, "rowInfo", rowInfo);
            SetArray(modal, "rowFight", rowFight);
            SetArray(modal, "rowFightLabel", rowFightLabel);
            SetObject(modal, "infoRoot", info.gameObject);
            SetObject(modal, "infoPortrait", infoPortrait);
            SetObject(modal, "infoName", infoName);
            SetObject(modal, "infoRole", infoRole);
            SetObject(modal, "infoCompare", infoCompare);
            SetObject(modal, "infoPower", infoPower);
            SetArray(modal, "infoSlotFrame", slotFrames);
            SetArray(modal, "infoSlotLabel", slotLabels);
            SetArray(modal, "infoStatValue", statValues);
            SetObject(modal, "infoCloseButton", infoClose);
            SetObject(modal, "infoFightButton", infoFight);
            SetObject(modal, "infoFightLabel", infoFightLbl);
            SetObject(modal, "guideRoot", guide.gameObject);
            SetObject(modal, "guideStepText", gStep);
            SetObject(modal, "guideTitleText", gTitle);
            SetObject(modal, "guideBodyText", gBody);
            SetObject(modal, "guideNextButton", gNext);
            SetObject(modal, "guideNextLabel", gNextLbl);
            return dim.gameObject;
        }

        /// <summary>Mot dong bang XEP HANG 840x100: huy hieu hang, avatar, ten, diem + icon cup. listRow = true thi neo tren-giua de xep doc.</summary>
        static ArenaRankRow BuildRankRow(SpriteSet s, Transform parent, string name, bool listRow)
        {
            Image bg = MakeImage(parent, name, s.Panel, new Color(0.24f, 0.26f, 0.30f, 1f), Image.Type.Sliced, false);
            RectTransform rt = bg.rectTransform;
            if (listRow)
            {
                rt.anchorMin = new Vector2(0.5f, 1f);
                rt.anchorMax = new Vector2(0.5f, 1f);
                rt.pivot = new Vector2(0.5f, 1f);
                rt.sizeDelta = new Vector2(840f, 100f);
                rt.anchoredPosition = Vector2.zero;
            }
            else
            {
                Place(rt, 0.5f, 0.5f, 840f, 100f);
            }
            Image medal = MakeImage(bg.transform, "Medal", s.Panel, new Color(0.20f, 0.22f, 0.26f, 1f), Image.Type.Sliced);
            Anchor(medal.rectTransform, 0.02f, 0.10f, 0.115f, 0.90f);
            Text rankTxt = MakeText(medal.transform, "Rank", "1", 36, Color.white, TextAnchor.MiddleCenter, false, true, true);
            rankTxt.fontStyle = FontStyle.Bold;
            Stretch(rankTxt.rectTransform, 2f);
            Image avBg = MakeImage(bg.transform, "AvatarBg", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(avBg.rectTransform, 0.135f, 0.08f, 0.235f, 0.92f);
            Image av = MakeImage(avBg.transform, "Avatar", s.HeroAvatars[0], Color.white);
            Stretch(av.rectTransform, 5f);
            av.preserveAspect = true;
            Text nm = MakeText(bg.transform, "Name", "", 28, Color.white, TextAnchor.MiddleLeft, true, true, true);
            nm.fontStyle = FontStyle.Bold;
            Anchor(nm.rectTransform, 0.255f, 0.08f, 0.66f, 0.92f);
            Image cup = MakeImage(bg.transform, "Trophy", s.IconTrophy, Color.white);
            Anchor(cup.rectTransform, 0.675f, 0.14f, 0.76f, 0.86f);
            cup.preserveAspect = true;
            Text pts = MakeText(bg.transform, "Points", "0", 34, new Color(1f, 0.94f, 0.5f, 1f), TextAnchor.MiddleLeft, true, true, true);
            pts.fontStyle = FontStyle.Bold;
            Anchor(pts.rectTransform, 0.775f, 0.08f, 0.98f, 0.92f);

            var row = bg.gameObject.AddComponent<ArenaRankRow>();
            SetObject(row, "background", bg);
            SetObject(row, "medal", medal);
            SetObject(row, "rankText", rankTxt);
            SetObject(row, "avatar", av);
            SetObject(row, "nameText", nm);
            SetObject(row, "pointsText", pts);
            return row;
        }

        /// <summary>Tran DAU TRUONG toan man hinh: san dau, 2 Tuong, thanh mau, chu bay, ket qua.</summary>
        static GameObject BuildArenaBattleModal(SpriteSet s, ArtConfig art)
        {
            Image dim = MakeModalRoot("ArenaBattleModal");
            // Nen toan man hinh doc; san dau la mot dai gan vuong o giua (1080x941, anh nen ArenaBg 360x314 x3) giua 2 bang thong tin.
            Image block = MakeImage(dim.transform, "Block", null, new Color(0.16f, 0.11f, 0.09f, 1f), Image.Type.Simple, true);
            Stretch(block.rectTransform);

            RectTransform stage = MakeNode("Stage", dim.transform);
            Anchor(stage, 0f, 0.345f, 1f, 0.835f);
            stage.gameObject.AddComponent<RectMask2D>();
            Image bg = MakeImage(stage, "Background", s.ArenaBg, Color.white, Image.Type.Simple, true);
            Stretch(bg.rectTransform, -30f);

            var heroRect = new Object[2];
            var heroImage = new Object[2];
            for (int i = 0; i < 2; i++)
            {
                Image h = MakeImage(stage, i == 0 ? "HeroMe" : "HeroFoe", s.Heroes[0], Color.white);
                RectTransform rt = h.rectTransform;
                rt.pivot = new Vector2(0.5f, 0f);
                rt.sizeDelta = new Vector2(230f, 253f);
                h.preserveAspect = true;
                heroRect[i] = rt;
                heroImage[i] = h;
            }

            // Bo hieu ung dung chung (mui ten, nhat chem, vong ky nang, tru sang...)
            const int FxCount = 20;
            var fxImages = new Object[FxCount];
            for (int i = 0; i < FxCount; i++)
            {
                Image fx = MakeImage(stage, "Fx" + i, null, Color.white);
                fx.rectTransform.sizeDelta = new Vector2(100f, 100f);
                fx.preserveAspect = true;
                fx.gameObject.SetActive(false);
                fxImages[i] = fx;
            }

            const int FloaterCount = 14;
            var floaters = new Object[FloaterCount];
            for (int i = 0; i < FloaterCount; i++)
            {
                Text f = MakeText(stage, "Floater" + i, "", 38, Color.white, TextAnchor.MiddleCenter, true, false, true);
                f.fontStyle = FontStyle.Bold;
                f.rectTransform.sizeDelta = new Vector2(420f, 90f);
                f.gameObject.SetActive(false);
                floaters[i] = f;
            }

            // ---- Thanh mau 2 ben (ngoai Stage de khong rung) ----
            var hpFill = new Object[2];
            var hpText = new Object[2];
            var skillFill = new Object[2];
            var skillText = new Object[2];
            var nameText = new Object[2];
            var avatar = new Object[2];
            for (int i = 0; i < 2; i++)
            {
                bool left = i == 0;
                // Doi thu o tren (y 0.835..0.975), ban o duoi san dau (y 0.205..0.345)
                Image pnl = MakeImage(dim.transform, left ? "MePanel" : "FoePanel", s.Panel, left ? new Color(0.28f, 0.70f, 0.34f, 1f) : new Color(0.93f, 0.40f, 0.36f, 1f), Image.Type.Sliced);
                if (left) Anchor(pnl.rectTransform, 0.03f, 0.205f, 0.97f, 0.345f); else Anchor(pnl.rectTransform, 0.03f, 0.835f, 0.97f, 0.975f);
                Image avBg = MakeImage(pnl.transform, "AvatarBg", s.ParchmentCard, Color.white, Image.Type.Sliced);
                if (left) Anchor(avBg.rectTransform, 0.015f, 0.08f, 0.17f, 0.92f); else Anchor(avBg.rectTransform, 0.83f, 0.08f, 0.985f, 0.92f);
                Image av = MakeImage(avBg.transform, "Avatar", s.HeroAvatars[0], Color.white);
                Stretch(av.rectTransform, 5f);
                av.preserveAspect = true;
                Text nm = MakeText(pnl.transform, "Name", "", 34, Color.white, left ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight, true, true, true);
                nm.fontStyle = FontStyle.Bold;
                if (left) Anchor(nm.rectTransform, 0.19f, 0.62f, 0.98f, 0.96f); else Anchor(nm.rectTransform, 0.02f, 0.62f, 0.81f, 0.96f);
                RectTransform fill; Text lbl;
                RectTransform bar = MakeBar(s.Panel, pnl.transform, "HpBar", left ? new Color(0.22f, 0.8f, 0.3f, 1f) : new Color(0.98f, 0.82f, 0.22f, 1f), 24, out fill, out lbl);
                if (left) Anchor(bar, 0.19f, 0.33f, 0.98f, 0.60f); else Anchor(bar, 0.02f, 0.33f, 0.81f, 0.60f);
                RectTransform sFill; Text sLbl;
                RectTransform sBar = MakeBar(s.Panel, pnl.transform, "SkillBar", new Color(0.62f, 0.40f, 0.96f, 1f), 20, out sFill, out sLbl);
                if (left) Anchor(sBar, 0.19f, 0.07f, 0.75f, 0.29f); else Anchor(sBar, 0.25f, 0.07f, 0.81f, 0.29f);
                hpFill[i] = fill; hpText[i] = lbl; nameText[i] = nm; avatar[i] = av;
                skillFill[i] = sFill; skillText[i] = sLbl;
            }
            Text vs = MakeText(dim.transform, "VS", "VS", 80, new Color(1f, 0.92f, 0.3f, 1f), TextAnchor.MiddleCenter, true, false, true);
            vs.fontStyle = FontStyle.Bold;
            Anchor(vs.rectTransform, 0.35f, 0.725f, 0.65f, 0.81f);

            Text banner = MakeText(dim.transform, "Banner", "SẴN SÀNG!", 96, new Color(1f, 0.92f, 0.3f, 1f), TextAnchor.MiddleCenter, true, false, true);
            banner.fontStyle = FontStyle.Bold;
            Anchor(banner.rectTransform, 0.02f, 0.52f, 0.98f, 0.64f);

            Text speedLbl;
            Button speed = MakeButton(dim.transform, "Speed", "TỐC ĐỘ x1", RoyalPurple, 32, out speedLbl);
            Anchor((RectTransform)speed.transform, 0.30f, 0.07f, 0.70f, 0.145f);

            // ---- Ket qua ----
            Image resRoot = MakeImage(dim.transform, "Result", null, new Color(0f, 0f, 0f, 0.72f), Image.Type.Simple, true);
            Stretch(resRoot.rectTransform);
            Image card = MakeImage(resRoot.transform, "Card", s.WoodFrame, Color.white, Image.Type.Sliced, true);
            Place(card.rectTransform, 0.5f, 0.5f, 960f, 860f);
            Text rTitle = MakeText(card.transform, "Title", "CHIẾN THẮNG!", 88, new Color(1f, 0.90f, 0.30f, 1f), TextAnchor.MiddleCenter, true, true, true);
            rTitle.fontStyle = FontStyle.Bold;
            Anchor(rTitle.rectTransform, 0.05f, 0.76f, 0.95f, 0.95f);
            // Hang thuong CO ICON: cup (diem xep hang) | kim cuong | gem tim
            RewardRow arenaRewards = MakeRewardRow(card.transform, "Rewards", s, 54, BrownInk, s.IconTrophy);
            Anchor(arenaRewards.GetComponent<RectTransform>(), 0.05f, 0.50f, 0.95f, 0.74f);
            Text rl3 = MakeText(card.transform, "Line3", "", 38, new Color(0.92f, 0.78f, 1f, 1f), TextAnchor.MiddleCenter, true, true, true);
            Anchor(rl3.rectTransform, 0.05f, 0.35f, 0.95f, 0.49f);
            rl3.gameObject.SetActive(false);   // bo dong dong vien "hay manh hon nua..." (nhan chan)

            // Hang HANG + LUOT co icon: cup | hang, diem  va  kiem-cheo | con X luot
            RectTransform rankRow = MakeNode("RankRow", card.transform);
            Anchor(rankRow, 0.05f, 0.30f, 0.95f, 0.44f);
            var rankHlg = rankRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            rankHlg.childAlignment = TextAnchor.MiddleCenter;
            rankHlg.spacing = 56f;
            rankHlg.childControlWidth = true;
            rankHlg.childControlHeight = true;
            rankHlg.childForceExpandWidth = false;
            rankHlg.childForceExpandHeight = false;
            Text[] rankTexts = new Text[2];
            Sprite[] rankIcons = { s.IconTrophy, s.IconArena };
            for (int ri = 0; ri < 2; ri++)
            {
                RectTransform it = MakeNode("Item" + ri, rankRow);
                var ih2 = it.gameObject.AddComponent<HorizontalLayoutGroup>();
                ih2.childAlignment = TextAnchor.MiddleCenter;
                ih2.spacing = 12f;
                ih2.childControlWidth = true;
                ih2.childControlHeight = true;
                ih2.childForceExpandWidth = false;
                ih2.childForceExpandHeight = false;
                Image ic = MakeImage(it, "Icon", rankIcons[ri], Color.white);
                ic.preserveAspect = true;
                var icLe = ic.gameObject.AddComponent<LayoutElement>();
                icLe.minWidth = icLe.preferredWidth = 66f;
                icLe.minHeight = icLe.preferredHeight = 66f;
                Text rt2 = MakeText(it, "Val", "", 38, BrownInk, TextAnchor.MiddleLeft, false, false, true);
                rt2.fontStyle = FontStyle.Bold;
                rankTexts[ri] = rt2;
            }
            Text rRank = rankTexts[0];
            Text rAttempts = rankTexts[1];
            Text claimLbl;
            Button claim = MakeButton(card.transform, "Claim", "NHẬN THƯỞNG", Green, 44, out claimLbl);
            Anchor((RectTransform)claim.transform, 0.20f, 0.05f, 0.80f, 0.19f);
            ResultFx arenaFx = MakeResultFx(resRoot.transform, s, 560f, 380f, 332f,
                new RectTransform[] { (RectTransform)arenaRewards.transform, rankRow, (RectTransform)claim.transform });
            resRoot.gameObject.SetActive(false);

            var modal = dim.gameObject.AddComponent<ArenaBattleModal>();
            SetBool(modal, "closeOnBackdropClick", false);
            SetBool(modal, "closeOnEscape", false);
            SetObject(modal, "art", art);
            SetObject(modal, "stage", stage);
            SetArray(modal, "heroRect", heroRect);
            SetArray(modal, "heroImage", heroImage);
            SetArray(modal, "hpFill", hpFill);
            SetArray(modal, "hpText", hpText);
            SetArray(modal, "nameText", nameText);
            SetArray(modal, "avatarImage", avatar);
            SetArray(modal, "floaters", floaters);
            SetObject(modal, "bannerText", banner);
            SetArray(modal, "fxImages", fxImages);
            SetArray(modal, "skillFill", skillFill);
            SetArray(modal, "skillText", skillText);
            SetObject(modal, "speedButton", speed);
            SetObject(modal, "speedLabel", speedLbl);
            SetObject(modal, "resultRoot", resRoot.gameObject);
            SetObject(modal, "resultTitle", rTitle);
            SetObject(modal, "resultRewards", arenaRewards);
            SetObject(modal, "resultFx", arenaFx);
            SetObject(modal, "resultLine3", rl3);
            SetObject(modal, "resultRank", rRank);
            SetObject(modal, "resultAttempts", rAttempts);
            SetObject(modal, "claimButton", claim);
            return dim.gameObject;
        }

        /// <summary>Popup Thong Tin Tai Khoan & Save/Load (giu nguyen style Nau Ca Cao + Ruy-bang Xanh La Tuoi!).</summary>
        static GameObject BuildProfileModal(SpriteSet s, ArtConfig art)
        {
            Image dim = MakeModalRoot("ProfileModal");

            Text title;
            Image panel = MakeWoodPopup(dim.transform, 1080f, 760f, "HỒ SƠ", 34, out title);
            Button close = MakeCloseSeal(panel.transform, "Close");

            // ---- COT TRAI: Avatar tai khoan (bam doi 4 mau) + O nhap Ten + Hang & Tuong ----
            Image avatarImg = MakeImage(panel.transform, "Avatar", s.PlayerAvatars[0], Color.white, Image.Type.Simple, true);
            Place(avatarImg.rectTransform, 0.28f, 0.815f, 104f, 104f);
            avatarImg.preserveAspect = true;
            Button avatarBtn = avatarImg.gameObject.AddComponent<Button>();
            avatarBtn.targetGraphic = avatarImg;
            // Nhan nho "DOI" de nguoi choi biet anh dai dien bam duoc
            Image avHint = MakeImage(avatarImg.transform, "EditHint", s.Panel, new Color(0.95f, 0.72f, 0.12f, 1f), Image.Type.Sliced, false);
            Anchor(avHint.rectTransform, 0.52f, -0.04f, 1.10f, 0.30f);
            Text avHintTxt = MakeText(avHint.transform, "T", "ĐỔI", 16, Color.white, TextAnchor.MiddleCenter, false, true, true);
            avHintTxt.fontStyle = FontStyle.Bold;
            Stretch(avHintTxt.rectTransform, 2f);

            // O nhap Ten nguoi choi (mau xanh duong bo mem giong anh mau!)
            Image nameBg = MakeImage(panel.transform, "NameInput", s.BevelButton, RoyalBlue, Image.Type.Sliced, true);
            Anchor(nameBg.rectTransform, 0.06f, 0.640f, 0.50f, 0.720f);
            Text namePlaceholder = MakeText(nameBg.transform, "Placeholder", "NHẬP TÊN...", 22, new Color(1f, 1f, 1f, 0.55f), TextAnchor.MiddleCenter, false, false, true);
            Anchor(namePlaceholder.rectTransform, 0.03f, 0f, 0.76f, 1f);
            Text nameText = MakeText(nameBg.transform, "Text", "CHỈ HUY", 24, Color.white, TextAnchor.MiddleCenter, false, false, true);
            nameText.fontStyle = FontStyle.Bold;
            Anchor(nameText.rectTransform, 0.03f, 0f, 0.76f, 1f);
            InputField nameInput = nameBg.gameObject.AddComponent<InputField>();
            nameInput.targetGraphic = nameBg;
            nameInput.textComponent = nameText;
            nameInput.placeholder = namePlaceholder;
            nameInput.characterLimit = 16;
            Image nameHint = MakeImage(nameBg.transform, "EditHint", s.Panel, new Color(0.95f, 0.72f, 0.12f, 1f), Image.Type.Sliced, false);
            Anchor(nameHint.rectTransform, 0.78f, 0.16f, 0.97f, 0.84f);
            Text nameHintTxt = MakeText(nameHint.transform, "T", "ĐỔI", 15, Color.white, TextAnchor.MiddleCenter, false, true, true);
            nameHintTxt.fontStyle = FontStyle.Bold;
            Stretch(nameHintTxt.rectTransform, 2f);

            Text rankLabel = MakeText(panel.transform, "RankLbl", "HẠNG", 18, BrownSub, TextAnchor.MiddleLeft, false, false, true);
            Anchor(rankLabel.rectTransform, 0.07f, 0.565f, 0.30f, 0.615f);
            Text rankVal = MakeText(panel.transform, "RankVal", "ĐỒNG", 20, AccentInk, TextAnchor.MiddleRight, false, false, true);
            rankVal.fontStyle = FontStyle.Bold;
            Anchor(rankVal.rectTransform, 0.30f, 0.565f, 0.49f, 0.615f);

            Text heroesLabel = MakeText(panel.transform, "HeroesLbl", "TƯỚNG SỞ HỮU", 18, BrownSub, TextAnchor.MiddleLeft, false, false, true);
            Anchor(heroesLabel.rectTransform, 0.07f, 0.512f, 0.34f, 0.562f);
            Text heroesVal = MakeText(panel.transform, "HeroesVal", "1/4", 20, BrownInk, TextAnchor.MiddleRight, false, false, true);
            heroesVal.fontStyle = FontStyle.Bold;
            Anchor(heroesVal.rectTransform, 0.34f, 0.512f, 0.49f, 0.562f);

            // ---- COT PHAI: CLOUD SAVE & LOAD + Thoi gian luu gan nhat ----
            Image cloudCard = MakeImage(panel.transform, "CloudBox", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(cloudCard.rectTransform, 0.54f, 0.510f, 0.94f, 0.870f);

            Text cloudTitle = MakeText(cloudCard.transform, "CloudTitle", "LƯU & TẢI ĐÁM MÂY", 22, BrownInk, TextAnchor.MiddleCenter, false, true, true);
            cloudTitle.fontStyle = FontStyle.Bold;
            Anchor(cloudTitle.rectTransform, 0.06f, 0.72f, 0.94f, 0.94f);

            Text saveLbl;
            Button saveBtn = MakeButton(cloudCard.transform, "SaveBtn", "LƯU", Green, 24, out saveLbl);
            Anchor((RectTransform)saveBtn.transform, 0.06f, 0.34f, 0.48f, 0.68f);

            Text loadLbl;
            Button loadBtn = MakeButton(cloudCard.transform, "LoadBtn", "TẢI", Orange, 24, out loadLbl);
            Anchor((RectTransform)loadBtn.transform, 0.52f, 0.34f, 0.94f, 0.68f);

            Text lastSave = MakeText(cloudCard.transform, "LastSave", "LẦN LƯU CUỐI: Chưa có", 17, BrownInk, TextAnchor.MiddleCenter, false, true, false);
            Anchor(lastSave.rectTransform, 0.04f, 0.06f, 0.96f, 0.30f);

            // ---- 6 THE THONG SO TAI KHOAN (2 COT x 3 HANG, giong bo cuc anh mau!) ----
            Text diaVal = MakeProfileStatRow(s, panel.transform, "StatDiamonds", s.Gem, "KIM CƯƠNG", "50", 0.06f, 0.395f, 0.485f, 0.470f);
            Text pgemVal = MakeProfileStatRow(s, panel.transform, "StatPurpleGems", s.IconPurpleGem, "GEM TÍM", "10", 0.515f, 0.395f, 0.94f, 0.470f);

            Text goldVal = MakeProfileStatRow(s, panel.transform, "StatGold", s.Coin, "VÀNG", "0", 0.06f, 0.295f, 0.485f, 0.370f);
            Text mapVal = MakeProfileStatRow(s, panel.transform, "StatMaps", s.IconCrown, "MÀN", "1/5", 0.515f, 0.295f, 0.94f, 0.370f);

            Text progVal = MakeProfileStatRow(s, panel.transform, "StatProgress", s.IconUpdate, "TIẾN ĐỘ", "MÀN 1", 0.06f, 0.195f, 0.485f, 0.270f);
            Text bossVal = MakeProfileStatRow(s, panel.transform, "StatBosses", s.IconSkull, "TRÙM", "0/5", 0.515f, 0.195f, 0.94f, 0.270f);

            // ---- CHAN TRANG: ID TAI KHOAN & PHIEN BAN ----
            Text idVer = MakeText(panel.transform, "IdVersion", "ID: PLR_0000000000\nv1.0.52  (GHÉP THÁP TỰ ĐỘNG)", 17, BrownSub, TextAnchor.MiddleLeft, false, true, false);
            Anchor(idVer.rectTransform, 0.07f, 0.045f, 0.93f, 0.165f);

            var modal = dim.gameObject.AddComponent<ProfileModal>();
            SetObject(modal, "art", art);
            SetObject(modal, "avatarButton", avatarBtn);
            SetObject(modal, "avatarImage", avatarImg);
            SetObject(modal, "nameInput", nameInput);
            SetObject(modal, "rankValueText", rankVal);
            SetObject(modal, "heroesValueText", heroesVal);
            SetObject(modal, "saveButton", saveBtn);
            SetObject(modal, "loadButton", loadBtn);
            SetObject(modal, "lastSaveText", lastSave);
            SetObject(modal, "diamondsText", diaVal);
            SetObject(modal, "purpleGemsText", pgemVal);
            SetObject(modal, "goldText", goldVal);
            SetObject(modal, "mapsText", mapVal);
            SetObject(modal, "progressText", progVal);
            SetObject(modal, "bossesText", bossVal);
            SetObject(modal, "idVersionText", idVer);
            SetObject(modal, "closeButton", close);
            return dim.gameObject;
        }

        static Text MakeProfileStatRow(SpriteSet s, Transform parent, string name, Sprite icon, string label, string val,
            float x0, float y0, float x1, float y1)
        {
            Image row = MakeImage(parent, name, s.CreamCard, Color.white, Image.Type.Sliced);
            Anchor(row.rectTransform, x0, y0, x1, y1);

            Image ico = MakeImage(row.transform, "Icon", icon, Color.white);
            Anchor(ico.rectTransform, -0.02f, -0.10f, 0.16f, 1.10f);
            ico.preserveAspect = true;

            Text lbl = MakeText(row.transform, "Label", label, 16, BrownSub, TextAnchor.MiddleLeft, false, true, true);
            Anchor(lbl.rectTransform, 0.18f, 0.08f, 0.50f, 0.92f);

            Text valTxt = MakeText(row.transform, "Value", val, 22, BrownInk, TextAnchor.MiddleRight, false, true, true);
            valTxt.fontStyle = FontStyle.Bold;
            Anchor(valTxt.rectTransform, 0.48f, 0.08f, 0.94f, 0.92f);
            return valTxt;
        }

        static GameObject BuildStoryModal(SpriteSet s)
        {
            Image dim = MakeModalRoot("StoryModal");
            Stretch(dim.rectTransform);

            Image panel = MakeImage(dim.transform, "Panel", s.CreamCard, Color.white, Image.Type.Sliced, true);
            Place(panel.rectTransform, 0.5f, 0.5f, 1180f, 740f);

            Image headerBg = MakeImage(panel.transform, "HeaderBg", s.Panel, new Color(0.20f, 0.22f, 0.26f, 1f), Image.Type.Sliced);
            Anchor(headerBg.rectTransform, 0.04f, 0.84f, 0.96f, 0.965f);
            Text header = MakeText(headerBg.transform, "Header", "CHƯƠNG 1", 36, new Color(1f, 0.88f, 0.35f, 1f), TextAnchor.MiddleCenter, false);
            Stretch(header.rectTransform, 10f);
            header.fontStyle = FontStyle.Bold;

            Image portrait = MakeImage(panel.transform, "Portrait", s.Hero, Color.white);
            Place(portrait.rectTransform, 0.18f, 0.60f, 180f, 200f);

            Text speaker = MakeText(panel.transform, "Speaker", "CHỈ HUY ALDRIC", 34, BrownInk, TextAnchor.MiddleLeft, false, false);
            Anchor(speaker.rectTransform, 0.34f, 0.72f, 0.95f, 0.82f);
            speaker.fontStyle = FontStyle.Bold;

            Image dlgBox = MakeImage(panel.transform, "DialogueBox", s.Panel, new Color(0.94f, 0.90f, 0.80f, 1f), Image.Type.Sliced);
            Anchor(dlgBox.rectTransform, 0.34f, 0.37f, 0.95f, 0.71f);
            Text body = MakeText(dlgBox.transform, "Body", string.Empty, 30, BrownInk, TextAnchor.MiddleLeft, false, false);
            Stretch(body.rectTransform, 18f);

            Image rewBar = MakeImage(panel.transform, "RewardBar", s.Panel, Dark, Image.Type.Sliced);
            Anchor(rewBar.rectTransform, 0.06f, 0.24f, 0.94f, 0.335f);
            Text reward = MakeText(rewBar.transform, "Reward", "THƯỞNG: +30 KIM CƯƠNG  +5 GEM TÍM", 30, new Color(1f, 0.88f, 0.30f, 1f), TextAnchor.MiddleCenter, false);
            Stretch(reward.rectTransform, 8f);
            reward.fontStyle = FontStyle.Bold;

            Text contLabel;
            Button cont = MakeButton(panel.transform, "Continue", "NHẬN & RA TRẬN!", Green, 40, out contLabel);
            Anchor((RectTransform)cont.transform, 0.14f, 0.05f, 0.86f, 0.20f);
            contLabel.fontStyle = FontStyle.Bold;

            var modal = dim.gameObject.AddComponent<StoryModal>();
            SetObject(modal, "headerText", header);
            SetObject(modal, "speakerText", speaker);
            SetObject(modal, "bodyText", body);
            SetObject(modal, "rewardText", reward);
            SetObject(modal, "continueButton", cont);
            SetObject(modal, "continueLabel", contLabel);
            SetBool(modal, "closeOnBackdropClick", false);
            SetBool(modal, "closeOnEscape", false);
            return dim.gameObject;
        }

        static GameObject BuildToast()
        {
            RectTransform root = MakeNode("ToastActivity", null);
            Stretch(root);

            Image box = MakeImage(root, "ToastBox", ParchmentCardSprite != null ? ParchmentCardSprite : PanelSprite, Color.white, Image.Type.Sliced);
            Place(box.rectTransform, 0.5f, 0.62f, 780f, 70f);
            CanvasGroup cg = box.gameObject.AddComponent<CanvasGroup>();

            Text label = MakeText(box.transform, "Label", string.Empty, 25, Color.white, TextAnchor.MiddleCenter, false, true, true);
            label.fontStyle = FontStyle.Bold;
            Stretch(label.rectTransform, 14f);

            var toast = root.gameObject.AddComponent<ToastActivity>();
            label.raycastTarget = false;
            SetObject(toast, "label", label);
            SetObject(toast, "toastBox", box.rectTransform);
            SetObject(toast, "toastGroup", cg);
            return root.gameObject;
        }

        // =====================================================================
        // Scene duy nhat (Assets/Scenes/Main.unity)
        // =====================================================================
        static bool BuildScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // NewScene giai phong asset khong con duoc tham chieu khoi bo nho -> nap lai tu duong dan truoc khi gan
            GameObject arenaPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ArenaPrefabPath);
            if (arenaPrefab == null)
            {
                Debug.LogError("[MergeBoss] Khong nap lai duoc Arena prefab - dung build scene.");
                return false;
            }

            var camGo = new GameObject("Main Camera", typeof(Camera));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.93f, 0.87f, 0.72f, 1f);   // be (cung mau bang dock) - khong lo mau xanh la qua cac khe ho
            cam.orthographic = true;
            cam.cullingMask = 0;

            // Input System (activeInputHandler = 1) nhu AOG: EventSystem + InputSystemUIInputModule
            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            eventSystem.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();

            // Giong scene AOG: chi co Camera, EventSystem, StageController (UIManager + canvas UI do UIManager tu tao
            // luc chay trong DontDestroyOnLoad). Them Arena dat san de nhin/chinh trong Scene view; StageController
            // dung lai no thay vi tao moi.
            var stageGo = new GameObject("StageController");
            stageGo.AddComponent<StageController>();

            var arenaInstance = (GameObject)PrefabUtility.InstantiatePrefab(arenaPrefab);
            arenaInstance.name = "Arena";

            EnsureFolder("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings();
            return true;
        }

        /// <summary>Goc cua popup: trong suot, khong chan raycast (nen toi do ModalContainer + DefaultModalBackdrop lo).</summary>
        static Image MakeModalRoot(string name)
        {
            Image root = MakeImage(null, name, null, new Color(0f, 0f, 0f, 0f), Image.Type.Simple, false);
            Stretch(root.rectTransform);
            return root;
        }

        static RectTransform Layer(string name, RectTransform parent)
        {
            RectTransform rt = MakeNode(name, parent);
            Stretch(rt);
            return rt;
        }

        static void AddToBuildSettings()
        {
            var scenes = EditorBuildSettings.scenes;
            for (int i = 0; i < scenes.Length; i++)
            {
                if (scenes[i].path == ScenePath) return;
            }
            var list = new EditorBuildSettingsScene[scenes.Length + 1];
            System.Array.Copy(scenes, list, scenes.Length);
            list[scenes.Length] = new EditorBuildSettingsScene(ScenePath, true);
            EditorBuildSettings.scenes = list;
        }

        // =====================================================================
        // Helper chung
        // =====================================================================
        static GameObject SavePrefab(GameObject root, string path)
        {
            EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }
            return asset;
        }

        static void EnsureFolder(string assetFolder)
        {
            if (AssetDatabase.IsValidFolder(assetFolder)) return;
            string parent = Path.GetDirectoryName(assetFolder).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(assetFolder));
        }

        static void SetObject(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(field);
            if (p == null)
            {
                Debug.LogError("[MergeBoss] Khong tim thay field '" + field + "' tren " + target.GetType().Name);
                return;
            }
            p.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetBool(Object target, string field, bool value)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(field);
            if (p == null)
            {
                Debug.LogError("[MergeBoss] Khong tim thay field '" + field + "' tren " + target.GetType().Name);
                return;
            }
            p.boolValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetArray(Object target, string field, Object[] values)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(field);
            if (p == null)
            {
                Debug.LogError("[MergeBoss] Khong tim thay field '" + field + "' tren " + target.GetType().Name);
                return;
            }
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
