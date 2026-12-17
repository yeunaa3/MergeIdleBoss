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
        public const int BuildVersion = 86;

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
            public Sprite IconStatSword;
            public Sprite IconStatSpeed;
            public Sprite IconStatTarget;
            public Sprite IconStatShield;
            public Sprite RangeCircle;
            public Sprite ChestWood;
            public Sprite ChestSilver;
            public Sprite ChestRoyal;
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
            DarkWoodInsetSprite = s.DarkWoodInset;
            RibbonBannerSprite = s.RibbonBanner;
            BevelButtonSprite = s.BevelButton;
            CloseSealSprite = s.CloseSeal;
            CurrencyBarSprite = s.CurrencyBar;
            GreenPlusSprite = s.GreenPlus;
            ArtConfig art = BuildArtConfig(s);

            GameObject slot = SavePrefab(BuildSlot(s), PartsRoot + "/Slot.prefab");
            GameObject row = SavePrefab(BuildUpgradeRow(), PartsRoot + "/UpgradeRow.prefab");
            GameObject monster = SavePrefab(BuildMonster(s), PartsRoot + "/Monster.prefab");
            GameObject fxImage = SavePrefab(BuildFxImage(), PartsRoot + "/FxImage.prefab");
            GameObject fxText = SavePrefab(BuildFxText(), PartsRoot + "/FxText.prefab");

            SavePrefab(BuildArena(s, art, slot, monster, fxImage, fxText), ArenaPrefabPath);
            SavePrefab(BuildHud(s, art, row), ResourcesRoot + HudScreen.ResourceKey + ".prefab");
            SavePrefab(BuildOfflineModal(s), ResourcesRoot + OfflineRewardModal.ResourceKey + ".prefab");
            SavePrefab(BuildBossResultModal(s), ResourcesRoot + BossResultModal.ResourceKey + ".prefab");
            SavePrefab(BuildSettingsModal(s), ResourcesRoot + SettingsModal.ResourceKey + ".prefab");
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

        /// <summary>Cai dat bo Font Gon Sac De Nhin (Trebuchet MS Bold — chuan y phong chu anh mau Empire Warriors!) vao Assets/Art/Fonts/.</summary>
        static void EnsureFantasyFonts()
        {
            const string fontFolder = "Assets/Art/Fonts";
            EnsureFolder(fontFolder);
            Font boldF = ImportOsFont(@"C:\Windows\Fonts\trebucbd.ttf", fontFolder + "/GameFontBold.ttf")
                ?? ImportOsFont(@"C:\Windows\Fonts\Candarab.ttf", fontFolder + "/GameFontBold.ttf")
                ?? ImportOsFont(@"C:\Windows\Fonts\calibrib.ttf", fontFolder + "/GameFontBold.ttf");
            Font regF = ImportOsFont(@"C:\Windows\Fonts\trebucbd.ttf", fontFolder + "/GameFontUI.ttf")
                ?? ImportOsFont(@"C:\Windows\Fonts\trebuc.ttf", fontFolder + "/GameFontUI.ttf");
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
            set.DarkWoodInset = Export(UIStyleArt.DarkWoodInset(), SpriteRoot + "/UI/DarkWoodInset.png", new Vector4(16f, 16f, 16f, 16f), FilterMode.Bilinear, 100f);
            set.RibbonBanner = Export(UIStyleArt.RibbonBanner(), SpriteRoot + "/UI/RibbonBanner.png", new Vector4(48f, 14f, 48f, 14f), FilterMode.Bilinear, 100f);
            set.BevelButton = Export(UIStyleArt.BevelButton(), SpriteRoot + "/UI/BevelButton.png", new Vector4(16f, 16f, 16f, 16f), FilterMode.Bilinear, 100f);
            set.CloseSeal = Export(UIStyleArt.CloseSealButton(), SpriteRoot + "/UI/CloseSeal.png", Vector4.zero, FilterMode.Bilinear, 100f);
            set.CurrencyBar = Export(UIStyleArt.CurrencyBar(), SpriteRoot + "/UI/CurrencyBar.png", new Vector4(8f, 6f, 8f, 6f), FilterMode.Point, 100f);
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
                set.TransSky[tm - 1] = Export(TransitionArt.Sky(tm), tn + "_Sky.png", Vector4.zero, FilterMode.Bilinear, 100f);
                set.TransHills[tm - 1] = ExportTile(TransitionArt.Half(TransitionArt.Hills(tm)), tn + "_Hills.png");
                set.TransTrees[tm - 1] = ExportTile(TransitionArt.Half(TransitionArt.Trees(tm)), tn + "_Trees.png");
                set.TransRoad[tm - 1] = ExportTile(TransitionArt.Half(TransitionArt.Road(tm)), tn + "_Road.png");
                set.TransClouds[tm - 1] = ExportTile(TransitionArt.Half(TransitionArt.Clouds(tm)), tn + "_Clouds.png");
                set.TransProps[tm - 1] = ExportTile(TransitionArt.Half(TransitionArt.Props(tm)), tn + "_Props.png");
                set.TransFar[tm - 1] = Export(TransitionArt.Half(TransitionArt.Far(tm)), tn + "_Far.png", Vector4.zero, FilterMode.Point, 100f);
            }
            set.ChestWood = Export(UIStyleArt.ChestWoodIcon(), SpriteRoot + "/UI/ChestWood.png", Vector4.zero);
            set.ChestSilver = Export(UIStyleArt.ChestSilverIcon(), SpriteRoot + "/UI/ChestSilver.png", Vector4.zero);
            set.ChestRoyal = Export(UIStyleArt.ChestRoyalIcon(), SpriteRoot + "/UI/ChestRoyal.png", Vector4.zero);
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

        /// <summary>Dong nang cap ngang trong Bang Go: The Giay Da co vien nau, chu serif dam, nut mua 3D xanh la.</summary>
        static GameObject BuildUpgradeRow()
        {
            Image card = MakeImage(null, "UpgradeRow", ParchmentCardSprite != null ? ParchmentCardSprite : PanelSprite, Color.white, Image.Type.Sliced);
            RectTransform row = card.rectTransform;

            Text title = MakeText(row, "Title", string.Empty, 23, Ink, TextAnchor.MiddleLeft, false, true, true);
            Anchor(title.rectTransform, 0.04f, 0.52f, 0.64f, 0.92f);
            title.fontStyle = FontStyle.Bold;

            Text effect = MakeText(row, "Effect", string.Empty, 19, SubInk, TextAnchor.MiddleLeft, false, true, false);
            Anchor(effect.rectTransform, 0.04f, 0.10f, 0.64f, 0.52f);

            Text costLabel;
            Button buy = MakeButton(row, "Buy", string.Empty, Green, 23, out costLabel);
            Anchor((RectTransform)buy.transform, 0.67f, 0.16f, 0.96f, 0.84f);
            costLabel.fontStyle = FontStyle.Bold;

            var layout = row.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = 104f;
            layout.preferredHeight = 104f;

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
            arenaScaler.referenceResolution = new Vector2(1920f, 1080f);
            arenaScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            arenaScaler.matchWidthOrHeight = 0.5f;
            root.gameObject.AddComponent<GraphicRaycaster>();
            var arena = root.gameObject.AddComponent<ArenaView>();

            // Nen Ban Do Full-Screen (100% man hinh ngang 1920x1080 - BO HAN KHUNG BOARD TACH RIENG!)
            Image bg = MakeImage(root, "Background", s.MapSprites[0], Color.white);
            Stretch(bg.rectTransform);

            RectTransform safe = MakeNode("SafeArea", root);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();

            // Ban do + noi dung chien truong phu KIN toan man hinh (KHONG nam trong SafeArea): tren dien thoai man dai co tai tho,
            // SafeArea thut vao lam lo ban do nen phia sau o canh trai -> trong nhu hinh bi lap. Chi HUD moi can tranh tai tho.
            RectTransform fieldFull = Zone("Battlefield", root, 0f, 0f, 1f, 1f);
            Image fieldBg = MakeImage(fieldFull, "BattlefieldBG", s.MapSprites[0], Color.white);
            Stretch(fieldBg.rectTransform);

            RectTransform field = Zone("FieldContent", root, 0f, 0f, 1f, 1f);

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
                srt.sizeDelta = new Vector2(158f, 144f);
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
            Anchor(valueText.rectTransform, 0.22f, 0.04f, 0.78f, 0.96f);
            valueText.fontStyle = FontStyle.Bold;

            // Nut [+] vuong bo goc xanh la tuoi co dau cong kem-vang day, troi cao hon thanh sat canh phai!
            Image plusImg = MakeImage(bar.transform, "PlusBtn", plusSp, Color.white, Image.Type.Simple, true);
            Anchor(plusImg.rectTransform, 0.77f, -0.18f, 1.03f, 1.18f);
            plusImg.preserveAspect = true;
            plusBtn = plusImg.gameObject.AddComponent<Button>();
            plusBtn.targetGraphic = plusImg;

            // Icon Kim cuong / Gem to sac net troi han ra ngoai mep trai (ve sau cung de de len thanh!)
            Image ico = MakeImage(bar.transform, "Icon", iconSp, Color.white);
            Anchor(ico.rectTransform, -0.15f, -0.34f, 0.24f, 1.34f);
            ico.preserveAspect = true;

            return bar.rectTransform;
        }

        /// <summary>Dai hoa tiet lap ngang (RawImage) dat o day band, cao height px, cuon bang uvRect luc chay.</summary>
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

            Color darkPill = new Color(0.09f, 0.11f, 0.16f, 0.56f);

            // ---- GOC TREN-TRAI: AVATAR TAI KHOAN PLAYER (bam mo Profile & Save/Load) + Thong so Mau / Vang / Wave ----
            Image profileBar = MakeImage(safe, "ProfilePill", s.CurrencyBar, Color.white, Image.Type.Sliced, true);
            Anchor(profileBar.rectTransform, 0.022f, 0.916f, 0.155f, 0.968f);
            Button profileBtn = profileBar.gameObject.AddComponent<Button>();
            profileBtn.targetGraphic = profileBar;

            Text profileName = MakeText(profileBar.transform, "PlayerName", "CHỈ HUY", 16, Color.white, TextAnchor.MiddleCenter, true, true, true);
            Anchor(profileName.rectTransform, 0.24f, 0.06f, 0.95f, 0.94f);
            profileName.fontStyle = FontStyle.Bold;

            Image profileAvatar = MakeImage(profileBar.transform, "Avatar", s.PlayerAvatars[0], Color.white);
            Anchor(profileAvatar.rectTransform, -0.14f, -0.32f, 0.28f, 1.32f);
            profileAvatar.preserveAspect = true;

            Image topLeft = MakeImage(safe, "TopLeftStats", s.Panel, darkPill, Image.Type.Sliced);
            Anchor(topLeft.rectTransform, 0.165f, 0.876f, 0.375f, 0.986f);

            Image heartIco = MakeImage(topLeft.transform, "HeartIcon", s.IconHeart, Color.white);
            Anchor(heartIco.rectTransform, 0.03f, 0.52f, 0.13f, 0.94f);
            heartIco.preserveAspect = true;
            Text livesText = MakeText(topLeft.transform, "Lives", "10", 24, new Color(1f, 0.44f, 0.44f, 1f), TextAnchor.MiddleLeft);
            Anchor(livesText.rectTransform, 0.14f, 0.50f, 0.30f, 0.96f);
            livesText.fontStyle = FontStyle.Bold;

            Image coin = MakeImage(topLeft.transform, "Coin", s.Coin, Color.white);
            Anchor(coin.rectTransform, 0.32f, 0.52f, 0.42f, 0.94f);
            coin.preserveAspect = true;
            Text goldText = MakeText(topLeft.transform, "Gold", "0", 24, new Color(1f, 0.86f, 0.24f, 1f), TextAnchor.MiddleLeft);
            Anchor(goldText.rectTransform, 0.44f, 0.50f, 0.97f, 0.96f);
            goldText.fontStyle = FontStyle.Bold;

            Image skullIco = MakeImage(topLeft.transform, "SkullIcon", s.IconSkull, Color.white);
            Anchor(skullIco.rectTransform, 0.03f, 0.06f, 0.13f, 0.48f);
            skullIco.preserveAspect = true;
            Text title = MakeText(topLeft.transform, "Title", "ĐỢT 1/10  •  ĐỒNG XANH", 18, Color.white, TextAnchor.MiddleLeft);
            Anchor(title.rectTransform, 0.14f, 0.04f, 0.97f, 0.48f);
            title.fontStyle = FontStyle.Bold;

            // ---- GOC TREN-PHAI (Chuan 1:1 anh mau): 2 O Kim Cuong Xanh & Gem Tim mong gon + 4 NUT ICON NEN MO ----
            Text gemsText;
            Button diamondPlusBtn;
            RectTransform gemsPanel = MakeCurrencyPill(safe, "BlueDiamondPanel", s.CurrencyBar, s.GreenPlus, s.Gem, "50", out gemsText, out diamondPlusBtn);
            Anchor(gemsPanel, 0.388f, 0.920f, 0.498f, 0.964f);

            Text shardsText;
            Button purpleGemPlusBtn;
            RectTransform shardsPanel = MakeCurrencyPill(safe, "PurpleGemPanel", s.CurrencyBar, s.GreenPlus, s.IconPurpleGem, "10", out shardsText, out purpleGemPlusBtn);
            Anchor(shardsPanel, 0.510f, 0.920f, 0.620f, 0.964f);

            Text toggleLabel;
            Button toggleBtn = MakeDarkIconButton(safe, "UpgradeToggle", s.Panel, s.IconUpdate, "NÂNG CẤP", out toggleLabel);
            Anchor((RectTransform)toggleBtn.transform, 0.632f, 0.868f, 0.700f, 0.988f);

            Text heroBtnLabel;
            Button heroButton = MakeDarkIconButton(safe, "HeroButton", s.Panel, s.IconHero, "TƯỚNG", out heroBtnLabel);
            Anchor((RectTransform)heroButton.transform, 0.707f, 0.868f, 0.775f, 0.988f);

            Text shopBtnLabel;
            Button shopButton = MakeDarkIconButton(safe, "ShopButton", s.Panel, s.IconShop, "CỬA HÀNG", out shopBtnLabel);
            Anchor((RectTransform)shopButton.transform, 0.782f, 0.868f, 0.850f, 0.988f);

            // Nut DAU TRUONG nam giua CUA HANG va CAI DAT
            Text arenaBtnLabel;
            Button arenaButton = MakeDarkIconButton(safe, "ArenaButton", s.Panel, s.IconArena, "ĐẤU TRƯỜNG", out arenaBtnLabel);
            Anchor((RectTransform)arenaButton.transform, 0.857f, 0.868f, 0.925f, 0.988f);
            Image arenaIconImg = arenaButton.transform.Find("Icon").GetComponent<Image>();
            Image arenaBadgeImg = MakeImage(arenaButton.transform, "NewBadge", s.Panel, new Color(0.92f, 0.22f, 0.22f, 1f), Image.Type.Sliced);
            Anchor(arenaBadgeImg.rectTransform, 0.50f, 0.74f, 1.12f, 1.14f);
            Text arenaBadgeTxt = MakeText(arenaBadgeImg.transform, "Txt", "MỚI", 13, Color.white, TextAnchor.MiddleCenter, false, false, true);
            arenaBadgeTxt.fontStyle = FontStyle.Bold;
            Stretch(arenaBadgeTxt.rectTransform);
            arenaBadgeImg.gameObject.SetActive(false);

            // Nut CAI DAT: chi con banh rang (khong nen den, khong chu), vung bam van lon
            Image settingsImg = MakeImage(safe, "Settings", s.IconGear, Color.white, Image.Type.Simple, true);
            settingsImg.preserveAspect = true;
            Anchor(settingsImg.rectTransform, 0.930f, 0.880f, 0.985f, 0.985f);
            Button settings = settingsImg.gameObject.AddComponent<Button>();
            settings.targetGraphic = settingsImg;
            var settingsColors = settings.colors;
            settingsColors.highlightedColor = new Color(1f, 0.96f, 0.8f, 1f);
            settingsColors.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
            settings.colors = settingsColors;

            // ---- GOC DUOI-TRAI: Avatar Hero HINH VUONG dong bo moi noi + 2 Thanh SPAWN & MERGE bo tron ----
            Image heroFrame = MakeImage(safe, "HeroPortraitFrame", s.ParchmentCard, Color.white, Image.Type.Sliced, true);
            Place(heroFrame.rectTransform, 0.044f, 0.064f, 98f, 98f);
            Button heroPortraitBtn = heroFrame.gameObject.AddComponent<Button>();
            heroPortraitBtn.targetGraphic = heroFrame;
            Image heroPortrait = MakeImage(heroFrame.transform, "Portrait", s.HeroAvatars[0], Color.white);
            Stretch(heroPortrait.rectTransform, 6f);
            heroPortrait.preserveAspect = true;
            // Badge hien thi LEVEL hien tai cua Hero ngay goc duoi-phai Avatar!
            Image heroLvBg = MakeImage(heroFrame.transform, "HeroLvBadge", s.Panel, new Color(0.08f, 0.06f, 0.10f, 0.92f), Image.Type.Sliced);
            Anchor(heroLvBg.rectTransform, 0.44f, 0.03f, 0.97f, 0.31f);
            Text heroLvTxt = MakeText(heroLvBg.transform, "LvText", "LV.1", 15, new Color(1f, 0.92f, 0.36f, 1f), TextAnchor.MiddleCenter, true, true, true);
            Stretch(heroLvTxt.rectTransform, 1f);
            heroLvTxt.fontStyle = FontStyle.Bold;

            // Thanh AUTO SPAWN (chi hien tien do tu dong spawn, da bo co che bam Tap Spawn!)
            Image spawnBg = MakeImage(safe, "SpawnBar", s.PillTrack, Color.white, Image.Type.Sliced);
            Anchor(spawnBg.rectTransform, 0.084f, 0.068f, 0.305f, 0.108f);
            Image spawnFillImg = MakeImage(spawnBg.transform, "Fill", s.Panel, new Color(0.24f, 0.78f, 0.34f, 0.90f), Image.Type.Sliced);
            Anchor(spawnFillImg.rectTransform, 0f, 0f, 0.6f, 1f, 4f, 4f, 4f, 4f);
            RectTransform spawnFill = spawnFillImg.rectTransform;
            Text spawnText = MakeText(spawnBg.transform, "Label", "TỰ SINH THÁP  5.0s", 16, Color.white, TextAnchor.MiddleCenter, true, true, true);
            spawnText.fontStyle = FontStyle.Bold;
            Stretch(spawnText.rectTransform, 4f);

            // Thanh AUTO MERGE (BO TRON CON NHONG HOAN HAO, nen den khoi mo dong bo thanh Wave!)
            Image autoBg = MakeImage(safe, "AutoMergeBar", s.PillTrack, Color.white, Image.Type.Sliced);
            Anchor(autoBg.rectTransform, 0.084f, 0.020f, 0.305f, 0.060f);
            Image autoFillImg = MakeImage(autoBg.transform, "Fill", s.Panel, new Color(0.24f, 0.68f, 0.94f, 0.90f), Image.Type.Sliced);
            Anchor(autoFillImg.rectTransform, 0f, 0f, 0.001f, 1f, 4f, 4f, 4f, 4f);
            RectTransform autoFill = autoFillImg.rectTransform;
            Text autoText = MakeText(autoBg.transform, "Label", "TỰ GHÉP", 15, Color.white, TextAnchor.MiddleCenter, true, true, true);
            autoText.fontStyle = FontStyle.Bold;
            Stretch(autoText.rectTransform, 4f);

            // ---- O THONG SO THAP / HERO (Dong bo style den mo nhu thanh Wave, dat ngay BEN TRAI nut NEXT MAP!) ----
            Image unitInfoPanel = MakeImage(safe, "UnitInfoPanel", s.Panel, darkPill, Image.Type.Sliced, true);
            Anchor(unitInfoPanel.rectTransform, 0.326f, 0.018f, 0.650f, 0.106f);

            Image infoMedallion = MakeImage(unitInfoPanel.transform, "Medallion", s.CircleMedallion, Color.white, Image.Type.Simple);
            Anchor(infoMedallion.rectTransform, -0.055f, -0.14f, 0.145f, 1.14f);
            infoMedallion.preserveAspect = true;
            Image infoPortrait = MakeImage(infoMedallion.transform, "Portrait", s.Towers[0], Color.white);
            Stretch(infoPortrait.rectTransform, 12f);
            infoPortrait.preserveAspect = true;

            Text infoName = MakeText(unitInfoPanel.transform, "Name", "NỎ THẦN  LV.1", 17, Color.white, TextAnchor.MiddleLeft, true, true, true);
            infoName.fontStyle = FontStyle.Bold;
            Anchor(infoName.rectTransform, 0.155f, 0.50f, 0.455f, 0.94f);

            Text infoSub = MakeText(unitInfoPanel.transform, "Sub", "<Vật lý>", 13, new Color(1f, 0.88f, 0.36f, 1f), TextAnchor.MiddleLeft, true, true, false);
            Anchor(infoSub.rectTransform, 0.155f, 0.06f, 0.455f, 0.50f);

            // 4 Chi so kem Icon Pixel-Art (2 hang x 2 cot gon sac nhu anh mau!)
            Image st1Ico = MakeImage(unitInfoPanel.transform, "Stat1Ico", s.IconStatSword, Color.white);
            Anchor(st1Ico.rectTransform, 0.460f, 0.54f, 0.515f, 0.92f); st1Ico.preserveAspect = true;
            Text st1Txt = MakeText(unitInfoPanel.transform, "Stat1Txt", "20", 15, Color.white, TextAnchor.MiddleLeft, true, true, true);
            st1Txt.fontStyle = FontStyle.Bold;
            Anchor(st1Txt.rectTransform, 0.520f, 0.52f, 0.695f, 0.94f);

            Image st2Ico = MakeImage(unitInfoPanel.transform, "Stat2Ico", s.IconStatSpeed, Color.white);
            Anchor(st2Ico.rectTransform, 0.700f, 0.54f, 0.755f, 0.92f); st2Ico.preserveAspect = true;
            Text st2Txt = MakeText(unitInfoPanel.transform, "Stat2Txt", "Nhanh", 15, Color.white, TextAnchor.MiddleLeft, true, true, true);
            st2Txt.fontStyle = FontStyle.Bold;
            Anchor(st2Txt.rectTransform, 0.760f, 0.52f, 0.920f, 0.94f);

            Image st3Ico = MakeImage(unitInfoPanel.transform, "Stat3Ico", s.IconStatTarget, Color.white);
            Anchor(st3Ico.rectTransform, 0.460f, 0.08f, 0.515f, 0.46f); st3Ico.preserveAspect = true;
            Text st3Txt = MakeText(unitInfoPanel.transform, "Stat3Txt", "Gần", 15, Color.white, TextAnchor.MiddleLeft, true, true, true);
            st3Txt.fontStyle = FontStyle.Bold;
            Anchor(st3Txt.rectTransform, 0.520f, 0.06f, 0.695f, 0.48f);

            Image st4Ico = MakeImage(unitInfoPanel.transform, "Stat4Ico", s.IconStatShield, Color.white);
            Anchor(st4Ico.rectTransform, 0.700f, 0.08f, 0.755f, 0.46f); st4Ico.preserveAspect = true;
            Text st4Txt = MakeText(unitInfoPanel.transform, "Stat4Txt", "DPS 30", 14, new Color(0.86f, 0.94f, 1f, 1f), TextAnchor.MiddleLeft, true, true, true);
            st4Txt.fontStyle = FontStyle.Bold;
            Anchor(st4Txt.rectTransform, 0.760f, 0.06f, 0.920f, 0.48f);

            Image infoCloseImg = MakeImage(unitInfoPanel.transform, "CloseInfo", s.Panel, new Color(0.06f, 0.07f, 0.10f, 0.75f), Image.Type.Sliced, true);
            Anchor(infoCloseImg.rectTransform, 0.925f, 0.14f, 0.990f, 0.86f);
            Button infoCloseBtn = infoCloseImg.gameObject.AddComponent<Button>();
            infoCloseBtn.targetGraphic = infoCloseImg;
            Text infoCloseTxt = MakeText(infoCloseImg.transform, "X", "X", 16, Color.white, TextAnchor.MiddleCenter, false, false, true);
            infoCloseTxt.fontStyle = FontStyle.Bold;
            Stretch(infoCloseTxt.rectTransform);

            unitInfoPanel.gameObject.SetActive(false);

            // ---- GOC DUOI-PHAI: NEXT MAP | AD x2 | Nut AUTO HINH TRON | Nut SKILL HINH TRON ----
            Text nextPhaseLabel;
            Button nextPhaseButton = MakeButton(safe, "NextPhaseButton", "MÀN TIẾP", new Color(0.95f, 0.72f, 0.12f, 1f), 20, out nextPhaseLabel);
            Anchor((RectTransform)nextPhaseButton.transform, 0.658f, 0.024f, 0.770f, 0.100f);
            nextPhaseLabel.fontStyle = FontStyle.Bold;
            nextPhaseButton.gameObject.SetActive(false);

            Text adBoostLabel;
            Button adBoostButton = MakeButton(safe, "AdBoostButton", "AD x2", darkPill, 19, out adBoostLabel);
            Anchor((RectTransform)adBoostButton.transform, 0.774f, 0.024f, 0.850f, 0.100f);
            adBoostLabel.fontStyle = FontStyle.Bold;
            // Icon quang cao (tivi + play + nhan AD) ben trai, chu "x2" ben phai
            Image adIcon = MakeImage(adBoostButton.transform, "Icon", s.IconAd, Color.white, Image.Type.Simple, false);
            Anchor(adIcon.rectTransform, 0.04f, 0.06f, 0.50f, 0.94f);
            adIcon.preserveAspect = true;
            Anchor(adBoostLabel.rectTransform, 0.48f, 0.04f, 0.98f, 0.96f);
            adBoostLabel.text = "x2";

            // Nut AUTO HINH TRON nho gon ben canh nut SKILL
            Image autoSkillImg = MakeImage(safe, "AutoSkillButton", s.CircleButton, new Color(0.26f, 0.28f, 0.36f, 0.92f), Image.Type.Simple, true);
            Place(autoSkillImg.rectTransform, 0.888f, 0.060f, 78f, 78f);
            autoSkillImg.preserveAspect = true;
            Button autoSkillButton = autoSkillImg.gameObject.AddComponent<Button>();
            autoSkillButton.targetGraphic = autoSkillImg;
            Text autoSkillLabel = MakeText(autoSkillImg.transform, "Label", "TỰ ĐỘNG\nTẮT", 14, Color.white, TextAnchor.MiddleCenter, true, true, true);
            autoSkillLabel.fontStyle = FontStyle.Bold;
            Stretch(autoSkillLabel.rectTransform, 10f);

            // Nut SKILL HINH TRON noi bat goc Duoi-Phai
            Image skillImg = MakeImage(safe, "SkillButton", s.CircleButton, new Color(0.28f, 0.32f, 0.40f, 0.94f), Image.Type.Simple, true);
            Place(skillImg.rectTransform, 0.952f, 0.072f, 118f, 118f);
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
            Image upgrades = MakeImage(safe, "UpgradeDrawer", s.WoodFrame, Color.white, Image.Type.Sliced, true);
            Anchor(upgrades.rectTransform, 0.545f, 0.145f, 0.985f, 0.840f);

            Image drawerRibbon = MakeImage(upgrades.transform, "TitleRibbon", s.RibbonBanner, Color.white, Image.Type.Sliced);
            Anchor(drawerRibbon.rectTransform, 0.12f, 0.915f, 0.86f, 1.045f);
            Text drawerTitle = MakeText(drawerRibbon.transform, "DrawerTitle", "NÂNG CẤP", 28, Color.white, TextAnchor.MiddleCenter, false, true, true);
            Anchor(drawerTitle.rectTransform, 0.16f, 0.14f, 0.84f, 0.88f);
            drawerTitle.fontStyle = FontStyle.Bold;

            Button closeDrawerBtn = MakeCloseSeal(upgrades.transform, "CloseDrawer");

            Text buyModeLabel;
            Button buyModeBtn = MakeButton(upgrades.transform, "BuyMode", "MUA: x1", RoyalBlue, 22, out buyModeLabel);
            Anchor((RectTransform)buyModeBtn.transform, 0.60f, 0.825f, 0.94f, 0.905f);
            buyModeLabel.fontStyle = FontStyle.Bold;

            Image upgInset = MakeImage(upgrades.transform, "ListInset", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(upgInset.rectTransform, 0.045f, 0.045f, 0.955f, 0.810f);

            RectTransform viewport = MakeNode("Viewport", upgInset.transform);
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
            vlg.childForceExpandHeight = false;
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = upgInset.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40f;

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

            Color dimColor = new Color(0.02f, 0.04f, 0.08f, 0.68f);
            Image dimTop = MakeImage(tutOverlay, "DimTop", null, dimColor, Image.Type.Simple, true);
            Image dimBottom = MakeImage(tutOverlay, "DimBottom", null, dimColor, Image.Type.Simple, true);
            Image dimLeft = MakeImage(tutOverlay, "DimLeft", null, dimColor, Image.Type.Simple, true);
            Image dimRight = MakeImage(tutOverlay, "DimRight", null, dimColor, Image.Type.Simple, true);

            Image tutHighlight = MakeImage(tutOverlay, "HighlightFrame", s.HighlightFrame, new Color(1f, 0.88f, 0.22f, 1f), Image.Type.Sliced, false);

            Image tutBanner = MakeImage(tutOverlay, "TutorialBanner", s.Panel, new Color(0.10f, 0.16f, 0.30f, 0.96f), Image.Type.Sliced, true);
            Anchor(tutBanner.rectTransform, 0.27f, 0.77f, 0.73f, 0.97f);

            // Tieu de buoc (vang) + noi dung (trang) + nut phu (BO QUA / NHAN QUA)
            Text tutTitle = MakeText(tutBanner.transform, "TutTitle", "BƯỚC 1/7  •  GỌI THÁP", 26, new Color(1f, 0.88f, 0.30f, 1f), TextAnchor.MiddleLeft, true, false);
            Anchor(tutTitle.rectTransform, 0.035f, 0.64f, 0.965f, 0.95f);
            tutTitle.fontStyle = FontStyle.Bold;

            Text tutText = MakeText(tutBanner.transform, "TutText", "", 24, Color.white, TextAnchor.UpperLeft, false, true);
            Anchor(tutText.rectTransform, 0.035f, 0.07f, 0.70f, 0.64f);

            Text tutActionLabel;
            Button tutActionBtn = MakeButton(tutBanner.transform, "TutAction", "BỎ QUA", Orange, 22, out tutActionLabel);
            Anchor((RectTransform)tutActionBtn.transform, 0.73f, 0.10f, 0.97f, 0.50f);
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
            Text hintTextTxt = MakeText(hintBannerImg.transform, "HintText", "", 17, new Color(1f, 0.95f, 0.80f, 1f), TextAnchor.MiddleCenter, true, true);
            Anchor(hintTextTxt.rectTransform, 0.05f, 0.08f, 0.95f, 0.92f);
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

            Image dlgBox = MakeImage(dlgOverlay, "DialogueBox", s.WoodFrame, Color.white, Image.Type.Sliced, true);
            Anchor(dlgBox.rectTransform, 0.125f, 0.165f, 0.875f, 0.355f);

            Image dlgAvaFrame = MakeImage(dlgBox.transform, "AvatarFrame", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(dlgAvaFrame.rectTransform, 0.018f, 0.11f, 0.148f, 0.89f);
            Image dlgAva = MakeImage(dlgAvaFrame.transform, "HeroAvatar", s.HeroAvatars[0], Color.white);
            Stretch(dlgAva.rectTransform, 6f);
            dlgAva.preserveAspect = true;

            Image dlgNamePlate = MakeImage(dlgBox.transform, "NamePlate", s.DarkWoodInset, new Color(0.20f, 0.14f, 0.16f, 0.96f), Image.Type.Sliced);
            Anchor(dlgNamePlate.rectTransform, 0.162f, 0.69f, 0.978f, 0.91f);

            Text dlgSpeaker = MakeText(dlgNamePlate.transform, "SpeakerName", StoryScript.CommanderTitle, 20, new Color(1f, 0.88f, 0.38f, 1f), TextAnchor.MiddleLeft, true, false, true);
            Anchor(dlgSpeaker.rectTransform, 0.025f, 0.05f, 0.85f, 0.95f);
            dlgSpeaker.fontStyle = FontStyle.Bold;

            Text dlgStep = MakeText(dlgNamePlate.transform, "StepCount", "1/4", 18, new Color(0.84f, 0.86f, 0.92f, 0.92f), TextAnchor.MiddleRight, true, false, true);
            Anchor(dlgStep.rectTransform, 0.85f, 0.05f, 0.975f, 0.95f);
            dlgStep.fontStyle = FontStyle.Bold;

            Image dlgTextBg = MakeImage(dlgBox.transform, "BodyInset", s.DarkWoodInset, new Color(0.16f, 0.12f, 0.14f, 0.88f), Image.Type.Sliced);
            Anchor(dlgTextBg.rectTransform, 0.162f, 0.21f, 0.978f, 0.66f);

            Text dlgBody = MakeText(dlgTextBg.transform, "DialogueBody", string.Empty, 20, new Color(0.98f, 0.96f, 0.92f, 1f), TextAnchor.MiddleLeft, true, true, false);
            Anchor(dlgBody.rectTransform, 0.022f, 0.06f, 0.978f, 0.94f);
            dlgBody.lineSpacing = 1.12f;

            Text dlgTapHint = MakeText(dlgBox.transform, "TapHint", "CHẠM ĐỂ TIẾP TỤC", 15, new Color(1f, 0.92f, 0.48f, 1f), TextAnchor.MiddleRight, true, false, true);
            Anchor(dlgTapHint.rectTransform, 0.50f, 0.04f, 0.975f, 0.19f);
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
            RawImage jHills = MakeTileStrip(journeyBand, "Hills", 210f, 288f, s.TransHills[0]);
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
            Image mapBarFill = MakeImage(mapBarTrack.transform, "Fill", s.PillTrack, new Color(0.20f, 0.84f, 0.34f, 1f), Image.Type.Sliced);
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
            Image startOverlayImg = MakeImage(root, "StartOverlay", s.StartScreenBg, Color.white, Image.Type.Simple, true);
            Stretch(startOverlayImg.rectTransform);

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
            SetObject(hud, "arenaIconImage", arenaIconImg);
            SetObject(hud, "arenaLabel", arenaBtnLabel);
            SetObject(hud, "arenaBadge", arenaBadgeImg.gameObject);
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

            Image scrollCard = MakeImage(panel.transform, "ScrollCard", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(scrollCard.rectTransform, 0.08f, 0.30f, 0.92f, 0.84f);

            Text body = MakeText(scrollCard.transform, "Body", string.Empty, 26, Ink, TextAnchor.MiddleCenter, false, true, false);
            Anchor(body.rectTransform, 0.05f, 0.44f, 0.95f, 0.94f);
            body.fontStyle = FontStyle.Bold;

            Text gold = MakeText(scrollCard.transform, "Gold", string.Empty, 52, new Color(1f, 0.78f, 0.14f, 1f), TextAnchor.MiddleCenter, true, true, true);
            Anchor(gold.rectTransform, 0.05f, 0.06f, 0.95f, 0.46f);
            gold.fontStyle = FontStyle.Bold;

            Text claimLabel;
            Button claim = MakeButton(panel.transform, "Claim", "NHẬN THƯỞNG", Green, 32, out claimLabel);
            Anchor((RectTransform)claim.transform, 0.18f, 0.08f, 0.82f, 0.25f);

            var modal = dim.gameObject.AddComponent<OfflineRewardModal>();
            SetObject(modal, "bodyText", body);
            SetObject(modal, "goldText", gold);
            SetObject(modal, "claimButton", claim);
            SetBool(modal, "closeOnBackdropClick", false);
            SetBool(modal, "closeOnEscape", false);
            return dim.gameObject;
        }

        static GameObject BuildBossSelectModal(SpriteSet s, ArtConfig art)
        {
            Image dim = MakeModalRoot("BossSelectModal");
            Stretch(dim.rectTransform);

            Image panel = MakeImage(dim.transform, "Panel", s.Panel, Cream, Image.Type.Sliced, true);
            Place(panel.rectTransform, 0.5f, 0.5f, 1060f, 820f);

            Text title = MakeText(panel.transform, "Title", "CHỌN TRÙM", 72, Ink, TextAnchor.MiddleCenter, false);
            Anchor(title.rectTransform, 0.05f, 0.88f, 0.95f, 0.98f);

            Image boss = MakeImage(panel.transform, "Boss", art.Boss(1), Color.white);
            Place(boss.rectTransform, 0.5f, 0.68f, 340f, 340f);

            Text stage = MakeText(panel.transform, "Stage", "TRÙM 1/5", 52, Ink, TextAnchor.MiddleCenter, false);
            Anchor(stage.rectTransform, 0.14f, 0.48f, 0.86f, 0.54f);

            Text info = MakeText(panel.transform, "Info", string.Empty, 32, Ink, TextAnchor.MiddleCenter, false);
            Anchor(info.rectTransform, 0.06f, 0.28f, 0.94f, 0.47f);

            Text map2Label;
            Button map2 = MakeButton(panel.transform, "GoToMap2", "ĐI MÀN 2 (TIÊN ĐỒN)", new Color(0.24f, 0.56f, 0.95f, 1f), 40, out map2Label);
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

        static GameObject BuildBossResultModal(SpriteSet s)
        {
            Image dim = MakeModalRoot("BossResultModal");
            Stretch(dim.rectTransform);

            Text title;
            Image panel = MakeWoodPopup(dim.transform, 860f, 540f, "CHIẾN THẮNG!", 40, out title);

            Image scrollCard = MakeImage(panel.transform, "ScrollCard", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(scrollCard.rectTransform, 0.08f, 0.30f, 0.92f, 0.84f);

            Text body = MakeText(scrollCard.transform, "Body", string.Empty, 28, Ink, TextAnchor.MiddleCenter, false, true, false);
            Anchor(body.rectTransform, 0.06f, 0.08f, 0.94f, 0.92f);
            body.fontStyle = FontStyle.Bold;

            Text continueLabel;
            Button cont = MakeButton(panel.transform, "Continue", "Ở LẠI", Orange, 30, out continueLabel);
            Anchor((RectTransform)cont.transform, 0.08f, 0.08f, 0.48f, 0.24f);

            Text retryLabel;
            Button retry = MakeButton(panel.transform, "Retry", "MÀN TIẾP", Green, 30, out retryLabel);
            Anchor((RectTransform)retry.transform, 0.52f, 0.08f, 0.92f, 0.24f);

            var modal = dim.gameObject.AddComponent<BossResultModal>();
            SetObject(modal, "titleText", title);
            SetObject(modal, "bodyText", body);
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
            Image panel = MakeWoodPopup(dim.transform, 780f, 820f, "CÀI ĐẶT", 34, out title);
            Button close = MakeCloseSeal(panel.transform, "Close");

            Image inset = MakeImage(panel.transform, "Inset", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(inset.rectTransform, 0.06f, 0.05f, 0.94f, 0.88f);

            Text soundLabel;
            Button sound = MakeButton(inset.transform, "Sound", "ÂM THANH: BẬT", Green, 22, out soundLabel);
            Anchor((RectTransform)sound.transform, 0.06f, 0.855f, 0.49f, 0.968f);

            Text musicLabel;
            Button music = MakeButton(inset.transform, "Music", "NHẠC: BẬT", Green, 22, out musicLabel);
            Anchor((RectTransform)music.transform, 0.51f, 0.855f, 0.94f, 0.968f);

            Text vibrationLabel;
            Button vibration = MakeButton(inset.transform, "Vibration", "RUNG: BẬT", Green, 23, out vibrationLabel);
            Anchor((RectTransform)vibration.transform, 0.06f, 0.700f, 0.94f, 0.813f);

            Text testChapterLabel;
            Button testChapter = MakeButton(inset.transform, "TestChapter", "SANG MÀN TIẾP THEO", RoyalPurple, 22, out testChapterLabel);
            Anchor((RectTransform)testChapter.transform, 0.06f, 0.545f, 0.94f, 0.658f);

            Text testResLabel;
            Button testRes = MakeButton(inset.transform, "TestResources", "TEST: +999 VÀNG / KC / GEM", Orange, 21, out testResLabel);
            Anchor((RectTransform)testRes.transform, 0.06f, 0.390f, 0.94f, 0.503f);
            testResLabel.fontStyle = FontStyle.Bold;

            Text replayTutLabel;
            Button replayTut = MakeButton(inset.transform, "ReplayTutorial", "XEM LẠI HƯỚNG DẪN", new Color(0.16f, 0.68f, 0.56f, 1f), 22, out replayTutLabel);
            Anchor((RectTransform)replayTut.transform, 0.06f, 0.235f, 0.94f, 0.348f);

            Text resetLabel;
            Button reset = MakeButton(inset.transform, "Reset", "XÓA TIẾN ĐỘ", Red, 22, out resetLabel);
            Anchor((RectTransform)reset.transform, 0.06f, 0.080f, 0.94f, 0.193f);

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
            SetObject(modal, "resetButton", reset);
            SetObject(modal, "resetLabel", resetLabel);
            SetObject(modal, "closeButton", close);
            return dim.gameObject;
        }

        static GameObject BuildPrestigeModal(SpriteSet s)
        {
            Image dim = MakeModalRoot("PrestigeModal");

            Image panel = MakeImage(dim.transform, "Panel", s.Panel, Cream, Image.Type.Sliced, true);
            Place(panel.rectTransform, 0.5f, 0.5f, 1280f, 940f);

            Text title = MakeText(panel.transform, "Title", "TÁI SINH", 64, new Color(0.36f, 0.22f, 0.68f, 1f), TextAnchor.MiddleCenter, false);
            Anchor(title.rectTransform, 0.05f, 0.91f, 0.95f, 0.98f);
            title.fontStyle = FontStyle.Bold;

            Text summary = MakeText(panel.transform, "Summary", string.Empty, 30, Ink, TextAnchor.MiddleCenter, false);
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
            vlg.childForceExpandHeight = false;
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

                Text rt = MakeText(card.transform, "Title", GameBalance.MetaUpgrades[i].Name, 34, Ink, TextAnchor.MiddleLeft, false, false);
                Anchor(rt.rectTransform, 0.04f, 0.50f, 0.67f, 0.94f);
                rt.fontStyle = FontStyle.Bold;

                Text rd = MakeText(card.transform, "Desc", string.Empty, 26, new Color(0.4f, 0.33f, 0.5f, 1f), TextAnchor.MiddleLeft, false, false);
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

            // Khung bao ngoai gom Cot Chon 4 Tuong ben trai + Khung Chinh Cocoa ben phai
            RectTransform wrapper = MakeNode("HeroWrapper", dim.transform);
            Place(wrapper, 0.5f, 0.49f, 1520f, 870f);

            // 1. COT DOC CHON 4 ANH HUNG BEN TRAI
            Image rosterBar = MakeImage(wrapper, "HeroRosterStrip", s.WoodFrame, Color.white, Image.Type.Sliced);
            Anchor(rosterBar.rectTransform, 0.0f, 0.14f, 0.088f, 0.88f);
            Text rosterLbl = MakeText(rosterBar.transform, "Lbl", "TƯỚNG", 16, new Color(0.86f, 0.76f, 0.72f, 1f), TextAnchor.MiddleCenter, false, true, true);
            Anchor(rosterLbl.rectTransform, 0.05f, 0.91f, 0.95f, 0.98f);
            rosterLbl.fontStyle = FontStyle.Bold;

            int heroCount = GameBalance.HeroCount;
            var rosterBtns = new Button[heroCount];
            var rosterBgs = new Image[heroCount];
            var rosterIcons = new Image[heroCount];
            var rosterLvs = new Text[heroCount];
            for (int h = 0; h < heroCount; h++)
            {
                float y1 = 0.89f - h * 0.215f;
                float y0 = y1 - 0.195f;
                Image cellBg = MakeImage(rosterBar.transform, "RosterHero" + h, s.ParchmentCard, Color.white, Image.Type.Sliced, true);
                Anchor(cellBg.rectTransform, 0.10f, y0, 0.90f, y1);
                Button rb = cellBg.gameObject.AddComponent<Button>();
                rb.targetGraphic = cellBg;

                Image icon = MakeImage(cellBg.transform, "Icon", s.HeroAvatars[h], Color.white);
                Anchor(icon.rectTransform, 0.06f, 0.06f, 0.94f, 0.94f);
                icon.preserveAspect = true;

                Image lvBadge = MakeImage(cellBg.transform, "LvBadge", s.Panel, new Color(0.76f, 0.14f, 0.14f, 1f), Image.Type.Sliced);
                Anchor(lvBadge.rectTransform, 0.04f, 0.68f, 0.42f, 0.96f);
                Text lvTxt = MakeText(lvBadge.transform, "Lv", "1", 15, Color.white, TextAnchor.MiddleCenter, false, true, true);
                Stretch(lvTxt.rectTransform, 1f);
                lvTxt.fontStyle = FontStyle.Bold;

                rosterBtns[h] = rb;
                rosterBgs[h] = cellBg;
                rosterIcons[h] = icon;
                rosterLvs[h] = lvTxt;
            }

            // 2. KHUNG POPUP CHINH NAU COCOA + RUY-BANG XANH LA
            Image panel = MakeImage(wrapper, "MainPanel", s.WoodFrame, Color.white, Image.Type.Sliced, true);
            Anchor(panel.rectTransform, 0.100f, 0.0f, 1.0f, 1.0f);

            Image ribbon = MakeImage(panel.transform, "Ribbon", s.RibbonBanner, Color.white, Image.Type.Sliced);
            Place(ribbon.rectTransform, 0.5f, 0.995f, 520f, 88f);
            Text ribTitle = MakeText(ribbon.transform, "Title", "SẢNH TƯỚNG", 34, Color.white, TextAnchor.MiddleCenter, false, true, true);
            Anchor(ribTitle.rectTransform, 0.15f, 0.12f, 0.85f, 0.90f);
            ribTitle.fontStyle = FontStyle.Bold;

            Button close = MakeCloseSeal(panel.transform, "Close");

            // Status bar (trong sach khi idle, chi hien thong bao ngan khi thao tac) + 2 Currency Chips
            Text statusTxt = MakeText(panel.transform, "StatusBar", string.Empty, 17, new Color(0.92f, 0.84f, 0.82f, 1f), TextAnchor.MiddleLeft, false, true, true);
            Anchor(statusTxt.rectTransform, 0.03f, 0.875f, 0.68f, 0.925f);
            statusTxt.fontStyle = FontStyle.Bold;

            Text diaTxt = MakeMiniCurrencyChip(s, panel.transform, "DiaChip", s.Gem, 0.695f, 0.835f, 0.875f, 0.925f);
            Text gemTxt = MakeMiniCurrencyChip(s, panel.transform, "GemChip", s.IconPurpleGem, 0.845f, 0.970f, 0.875f, 0.925f);

            // ==================== COT TRAI (0.03..0.44) ====================
            // MODE A: The Anh Hung + 6 O An Thach (2 khoa tren + 4 o gan ben duoi)
            Image heroCardStage = MakeImage(panel.transform, "HeroCardStage", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(heroCardStage.rectTransform, 0.03f, 0.165f, 0.44f, 0.865f);

            // 2 O Khoa phia tren 2 ben
            for (int lk = 0; lk < 2; lk++)
            {
                float x0 = lk == 0 ? 0.04f : 0.77f;
                float x1 = lk == 0 ? 0.23f : 0.96f;
                Image lkBg = MakeImage(heroCardStage.transform, "LockSlot" + lk, s.ParchmentCard, new Color(0.45f, 0.68f, 0.76f, 0.35f), Image.Type.Sliced);
                Anchor(lkBg.rectTransform, x0, 0.76f, x1, 0.93f);
                Image lkIco = MakeImage(lkBg.transform, "Padlock", s.LockPad, Color.white);
                Anchor(lkIco.rectTransform, 0.18f, 0.18f, 0.82f, 0.82f);
                lkIco.preserveAspect = true;
            }

            // 4 O Gan An Thach quanh the tuong (2 trai, 2 phai)
            var eqSlotBtns = new Button[GameBalance.HeroRuneSlotCount];
            var eqSlotBgs = new Image[GameBalance.HeroRuneSlotCount];
            var eqSlotIcons = new Image[GameBalance.HeroRuneSlotCount];
            var eqSlotLvs = new Text[GameBalance.HeroRuneSlotCount];
            var eqSlotFrames = new Image[GameBalance.HeroRuneSlotCount];
            float[,] slotRects =
            {
                { 0.04f, 0.56f, 0.23f, 0.73f },
                { 0.04f, 0.36f, 0.23f, 0.53f },
                { 0.77f, 0.56f, 0.96f, 0.73f },
                { 0.77f, 0.36f, 0.96f, 0.53f },
            };
            for (int r = 0; r < GameBalance.HeroRuneSlotCount; r++)
            {
                Image sb = MakeImage(heroCardStage.transform, "EqRuneSlot" + r, s.ParchmentCard, new Color(0.18f, 0.11f, 0.11f, 1f), Image.Type.Sliced, true);
                Anchor(sb.rectTransform, slotRects[r, 0], slotRects[r, 1], slotRects[r, 2], slotRects[r, 3]);
                Button btn = sb.gameObject.AddComponent<Button>();
                btn.targetGraphic = sb;

                // Vien mau theo so sao + icon phia tren + the toi phia duoi chua "+cap  sao*" (to, ro, tuong phan cao)
                Image frame = MakeImage(sb.transform, "StarFrame", s.HighlightFrame, new Color(1f, 0.82f, 0.24f, 1f), Image.Type.Sliced, false);
                Stretch(frame.rectTransform, -3f);
                frame.gameObject.SetActive(false);

                Image ico = MakeImage(sb.transform, "Icon", s.Runes[r], Color.white);
                Anchor(ico.rectTransform, 0.14f, 0.36f, 0.86f, 0.96f);
                ico.preserveAspect = true;

                Image lvPill = MakeImage(sb.transform, "LvPill", s.PillTrack, new Color(0.08f, 0.05f, 0.07f, 0.94f), Image.Type.Sliced);
                Anchor(lvPill.rectTransform, 0.04f, 0.03f, 0.96f, 0.36f);
                Text lv = MakeText(lvPill.transform, "Lv", "+", 22, new Color(1f, 0.94f, 0.50f, 1f), TextAnchor.MiddleCenter, true, false, true);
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
            Image portraitCard = MakeImage(heroCardStage.transform, "PortraitFrame", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(portraitCard.rectTransform, 0.25f, 0.35f, 0.75f, 0.94f);
            Image portrait = MakeImage(portraitCard.transform, "Portrait", s.Hero, Color.white);
            Anchor(portrait.rectTransform, 0.08f, 0.22f, 0.92f, 0.94f);
            portrait.preserveAspect = true;

            Text hName = MakeText(portraitCard.transform, "HeroName", "ALDRIC LV.1", 22, new Color(1f, 0.88f, 0.36f, 1f), TextAnchor.MiddleCenter, true, true, true);
            Anchor(hName.rectTransform, 0.04f, 0.10f, 0.96f, 0.24f);
            hName.fontStyle = FontStyle.Bold;

            Text hRole = MakeText(portraitCard.transform, "HeroRole", "Hiệp sĩ Hoàng gia", 15, new Color(0.90f, 0.82f, 0.78f, 1f), TextAnchor.MiddleCenter, false, true, true);
            Anchor(hRole.rectTransform, 0.04f, 0.01f, 0.96f, 0.12f);

            // 2 Nut Hanh Dong ben duoi The Tuong: XUAT TRAN & LV UP
            Text primaryLbl;
            Button primaryBtn = MakeButton(heroCardStage.transform, "PrimaryBtn", "ĐANG DÙNG", RoyalBlue, 19, out primaryLbl);
            Anchor((RectTransform)primaryBtn.transform, 0.04f, 0.05f, 0.49f, 0.27f);
            primaryLbl.fontStyle = FontStyle.Bold;

            Text lvUpLbl;
            Button lvUpBtn = MakeButton(heroCardStage.transform, "LvUpBtn", "LÊN CẤP", Green, 19, out lvUpLbl);
            Anchor((RectTransform)lvUpBtn.transform, 0.51f, 0.05f, 0.96f, 0.27f);
            lvUpLbl.fontStyle = FontStyle.Bold;

            // (Rune Info / Enhance panel duoc dat o NUA DUOI 1/2 cua Tab RUNES de luon nhin thay Hero & 4 o Rune ben trai!)

            // 4 BOTTOM PIXEL-ART TABS (SKILLS | RUNES | SKINS | STATS)
            string[] subTabNames = { "KỸ NĂNG", "RUNE", "TRANG PHỤC", "CHỈ SỐ" };
            var subTabBtns = new Button[4];
            var subTabBgs = new Image[4];
            for (int t = 0; t < 4; t++)
            {
                float w = 0.41f / 4f;
                float x0 = 0.03f + t * w + 0.003f;
                float x1 = 0.03f + (t + 1) * w - 0.003f;
                Image tbBg = MakeImage(panel.transform, "SubTab" + t, s.BevelButton, new Color(0.28f, 0.19f, 0.19f, 1f), Image.Type.Sliced, true);
                Anchor(tbBg.rectTransform, x0, 0.032f, x1, 0.148f);
                Button tb = tbBg.gameObject.AddComponent<Button>();
                tb.targetGraphic = tbBg;

                Image tIco = MakeImage(tbBg.transform, "Ico", s.HeroTabs[t], Color.white);
                Anchor(tIco.rectTransform, 0.22f, 0.36f, 0.78f, 0.92f);
                tIco.preserveAspect = true;

                Text tLbl = MakeText(tbBg.transform, "Lbl", subTabNames[t], 14, Color.white, TextAnchor.MiddleCenter, false, true, true);
                Anchor(tLbl.rectTransform, 0.03f, 0.05f, 0.97f, 0.36f);
                tLbl.fontStyle = FontStyle.Bold;

                subTabBtns[t] = tb;
                subTabBgs[t] = tbBg;
            }

            // ==================== COT PHAI (0.455..0.97) ====================
            Image rightFrame = MakeImage(panel.transform, "RightStage", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(rightFrame.rectTransform, 0.455f, 0.032f, 0.970f, 0.865f);

            var rightPanels = new GameObject[4];

            // --- TAB 0: SKILLS (Skill Points Header + Reset + 3 Skill Cards [0/3..3/3]) ---
            RectTransform pSkills = MakeNode("Panel_Skills", rightFrame.transform);
            Stretch(pSkills, 14f);
            rightPanels[0] = pSkills.gameObject;

            Text skPtsHeader = MakeText(pSkills, "SkillPointsHeader", "ĐIỂM KỸ NĂNG: 1 (đã dùng 0/9)", 17, new Color(0.45f, 0.98f, 0.56f, 1f), TextAnchor.MiddleLeft, false, true, true);
            Anchor(skPtsHeader.rectTransform, 0.00f, 0.90f, 0.76f, 0.99f);
            skPtsHeader.fontStyle = FontStyle.Bold;

            Text resetSkLbl;
            Button resetSkBtn = MakeButton(pSkills, "ResetSkillsBtn", "ĐẶT LẠI", new Color(0.46f, 0.24f, 0.24f, 1f), 15, out resetSkLbl);
            Anchor((RectTransform)resetSkBtn.transform, 0.78f, 0.90f, 1.00f, 0.99f);
            resetSkLbl.fontStyle = FontStyle.Bold;

            var skTitles = new Text[3];
            var skTags = new Text[3];
            var skDescs = new Text[3];
            var skBtns = new Button[3];
            var skLbls = new Text[3];
            for (int k = 0; k < 3; k++)
            {
                float y1 = 0.88f - k * 0.252f;
                float y0 = y1 - 0.232f;
                Image card = MakeImage(pSkills, "SkillCard" + k, s.ParchmentCard, Color.white, Image.Type.Sliced);
                Anchor(card.rectTransform, 0.0f, y0, 1.0f, y1);

                Image sIco = MakeImage(card.transform, "Ico", k == 0 ? s.HeroTabs[0] : (k == 1 ? s.IconStatSword : s.IconStatShield), Color.white);
                Place(sIco.rectTransform, 0.075f, 0.50f, 64f, 64f);
                sIco.preserveAspect = true;

                Text st = MakeText(card.transform, "Title", "KỸ NĂNG", 20, new Color(1f, 0.90f, 0.42f, 1f), TextAnchor.MiddleLeft, false, true, true);
                Anchor(st.rectTransform, 0.15f, 0.60f, 0.72f, 0.94f);
                st.fontStyle = FontStyle.Bold;

                Text stag = MakeText(card.transform, "Tag", "CHỦ ĐỘNG", 15, new Color(0.55f, 0.85f, 1f, 1f), TextAnchor.MiddleLeft, false, true, true);
                Anchor(stag.rectTransform, 0.15f, 0.42f, 0.72f, 0.62f);
                stag.fontStyle = FontStyle.Bold;

                Text sd = MakeText(card.transform, "Desc", string.Empty, 16, new Color(0.92f, 0.85f, 0.82f, 1f), TextAnchor.MiddleLeft, false, true, false);
                Anchor(sd.rectTransform, 0.15f, 0.06f, 0.72f, 0.44f);

                Text sl;
                Button sb = MakeButton(card.transform, "UpBtn", "NÂNG CẤP", RoyalPurple, 18, out sl);
                Anchor((RectTransform)sb.transform, 0.74f, 0.18f, 0.97f, 0.82f);
                sl.fontStyle = FontStyle.Bold;

                skTitles[k] = st; skTags[k] = stag; skDescs[k] = sd; skBtns[k] = sb; skLbls[k] = sl;
            }
            Text openShopLbl;
            Button openShopBtn = MakeButton(pSkills, "OpenShopBtn", "MỞ RƯƠNG Ở CỬA HÀNG ->", RoyalBlue, 20, out openShopLbl);
            Anchor((RectTransform)openShopBtn.transform, 0.12f, 0.02f, 0.88f, 0.13f);
            openShopLbl.fontStyle = FontStyle.Bold;

            // --- TAB 1: SPLIT 50/50 — TOP 1/2 RUNE BAG GRID + BOTTOM 1/2 SELECTED RUNE INFO & ACTIONS ---
            RectTransform pRunes = MakeNode("Panel_Runes", rightFrame.transform);
            Stretch(pRunes, 12f);
            rightPanels[1] = pRunes.gameObject;

            Text bagHeader = MakeText(pRunes, "BagHeader", "TÚI RUNE", 17, Color.white, TextAnchor.MiddleLeft, false, true, true);
            Anchor(bagHeader.rectTransform, 0.01f, 0.935f, 0.99f, 1.00f);
            bagHeader.fontStyle = FontStyle.Bold;

            // TOP 1/2: Scrollable 4-column Rune Bag Grid (0.505..0.930)
            Image bagScrollBg = MakeImage(pRunes, "BagScroll", s.Panel, new Color(0.16f, 0.10f, 0.10f, 0.75f), Image.Type.Sliced, true);
            Anchor(bagScrollBg.rectTransform, 0.0f, 0.505f, 1.0f, 0.930f);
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
            grid.cellSize = new Vector2(142f, 96f);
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
            Image enhStage = MakeImage(pRunes, "RuneEnhanceStage", s.Panel, new Color(0.20f, 0.12f, 0.12f, 0.88f), Image.Type.Sliced);
            Anchor(enhStage.rectTransform, 0.0f, 0.0f, 1.0f, 0.490f);

            Text enhTitle = MakeText(enhStage.transform, "EnhTitle", "RUNE +1 (1/15)", 18, new Color(0.86f, 0.74f, 1f, 1f), TextAnchor.MiddleLeft, false, true, true);
            Anchor(enhTitle.rectTransform, 0.03f, 0.84f, 0.97f, 0.98f);
            enhTitle.fontStyle = FontStyle.Bold;

            Image enhCard = MakeImage(enhStage.transform, "EnhCard", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(enhCard.rectTransform, 0.03f, 0.46f, 0.97f, 0.83f);

            Image enhIconBg = MakeImage(enhCard.transform, "IconBg", s.Panel, new Color(0.28f, 0.16f, 0.38f, 1f), Image.Type.Sliced);
            Anchor(enhIconBg.rectTransform, 0.03f, 0.12f, 0.20f, 0.88f);
            Image enhIconImg = MakeImage(enhIconBg.transform, "Icon", s.Runes[5], Color.white);
            Anchor(enhIconImg.rectTransform, 0.10f, 0.10f, 0.90f, 0.90f);
            enhIconImg.preserveAspect = true;
            Text enhLvBadge = MakeText(enhIconBg.transform, "Lv", "+1", 24, new Color(1f, 0.90f, 0.36f, 1f), TextAnchor.UpperRight, true, true, true);
            Anchor(enhLvBadge.rectTransform, 0.04f, 0.56f, 0.96f, 1.0f);
            enhLvBadge.fontStyle = FontStyle.Bold;

            Text enhCur = MakeText(enhCard.transform, "Cur", "HIỆN TẠI: +0", 16, Color.white, TextAnchor.MiddleLeft, false, true, true);
            Anchor(enhCur.rectTransform, 0.23f, 0.64f, 0.97f, 0.95f);
            enhCur.fontStyle = FontStyle.Bold;

            Text enhNext = MakeText(enhCard.transform, "Next", "TIẾP: +0", 16, new Color(0.30f, 0.92f, 0.50f, 1f), TextAnchor.MiddleLeft, false, true, true);
            Anchor(enhNext.rectTransform, 0.23f, 0.34f, 0.97f, 0.65f);
            enhNext.fontStyle = FontStyle.Bold;

            Text enhRate = MakeText(enhCard.transform, "Rate", "Tỉ lệ thành công: 85%", 15, new Color(1f, 0.88f, 0.40f, 1f), TextAnchor.MiddleLeft, false, true, true);
            Anchor(enhRate.rectTransform, 0.23f, 0.04f, 0.97f, 0.35f);

            Image enhSetBox = MakeImage(enhStage.transform, "SetBox", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(enhSetBox.rectTransform, 0.03f, 0.32f, 0.55f, 0.44f);
            Text enhSetTxt = MakeText(enhSetBox.transform, "SetTxt", "BỘ 2", 14, new Color(1f, 0.84f, 0.36f, 1f), TextAnchor.MiddleCenter, false, true, true);
            Stretch(enhSetTxt.rectTransform, 4f);
            enhSetTxt.fontStyle = FontStyle.Bold;

            Text enhCostTxt = MakeText(enhStage.transform, "Cost", "GIÁ: 30 KC + 3 GEM", 15, Color.white, TextAnchor.MiddleRight, false, true, true);
            Anchor(enhCostTxt.rectTransform, 0.56f, 0.32f, 0.97f, 0.44f);
            enhCostTxt.fontStyle = FontStyle.Bold;

            Text enhUpLbl;
            Button enhUpBtn = MakeButton(enhStage.transform, "EnhUpBtn", "CƯỜNG HÓA +1", Green, 16, out enhUpLbl);
            Anchor((RectTransform)enhUpBtn.transform, 0.03f, 0.17f, 0.49f, 0.30f);
            enhUpLbl.fontStyle = FontStyle.Bold;

            Text enhEqLbl;
            Button enhEqBtn = MakeButton(enhStage.transform, "EnhEqBtn", "TRANG BỊ", RoyalBlue, 16, out enhEqLbl);
            Anchor((RectTransform)enhEqBtn.transform, 0.51f, 0.17f, 0.97f, 0.30f);
            enhEqLbl.fontStyle = FontStyle.Bold;

            Text enhMergeLbl;
            Button enhMergeBtn = MakeButton(enhStage.transform, "EnhMergeBtn", "GHÉP", Orange, 15, out enhMergeLbl);
            Anchor((RectTransform)enhMergeBtn.transform, 0.03f, 0.02f, 0.97f, 0.15f);
            enhMergeLbl.fontStyle = FontStyle.Bold;

            const int MaxBagCells = 28;
            var cellBtns = new Button[MaxBagCells];
            var cellBgs = new Image[MaxBagCells];
            var cellIcons = new Image[MaxBagCells];
            var cellLvs = new Text[MaxBagCells];
            var cellTags = new Text[MaxBagCells];
            for (int c = 0; c < MaxBagCells; c++)
            {
                Image cb = MakeImage(bagContent, "RuneCell" + c, s.ParchmentCard, Color.white, Image.Type.Sliced, true);
                Button btn = cb.gameObject.AddComponent<Button>();
                btn.targetGraphic = cb;

                // Bo cuc DE DOC: icon ben trai (to), ben phai la 2 the toi chua CAP (+n) va SAO (n*) chu to, tuong phan cao
                Image ico = MakeImage(cb.transform, "Icon", s.Runes[c % 6], Color.white);
                Anchor(ico.rectTransform, 0.05f, 0.10f, 0.47f, 0.90f);
                ico.preserveAspect = true;

                Image lvPill = MakeImage(cb.transform, "LvPill", s.PillTrack, new Color(0.10f, 0.07f, 0.09f, 0.92f), Image.Type.Sliced);
                Anchor(lvPill.rectTransform, 0.50f, 0.54f, 0.97f, 0.94f);
                Text lv = MakeText(lvPill.transform, "Lv", "+1", 26, new Color(1f, 0.92f, 0.40f, 1f), TextAnchor.MiddleCenter, true, false, true);
                Stretch(lv.rectTransform, 2f);
                lv.fontStyle = FontStyle.Bold;

                Image tagPill = MakeImage(cb.transform, "TagPill", s.PillTrack, new Color(0.10f, 0.07f, 0.09f, 0.92f), Image.Type.Sliced);
                Anchor(tagPill.rectTransform, 0.50f, 0.08f, 0.97f, 0.48f);
                Text tag = MakeText(tagPill.transform, "Tag", "5*", 24, new Color(1f, 0.80f, 0.22f, 1f), TextAnchor.MiddleCenter, true, false, true);
                Stretch(tag.rectTransform, 2f);
                tag.fontStyle = FontStyle.Bold;

                cellBtns[c] = btn; cellBgs[c] = cb; cellIcons[c] = ico; cellLvs[c] = lv; cellTags[c] = tag;
            }

            // --- TAB 2: TRANG PHUC (3 THE SKIN PIXEL) ---
            RectTransform pSkins = MakeNode("Panel_Skins", rightFrame.transform);
            Stretch(pSkins, 14f);
            rightPanels[2] = pSkins.gameObject;

            Text skinHeader = MakeText(pSkins, "SkinHeader", "TRANG PHỤC (THÊM CHỈ SỐ VĨNH VIỄN)", 19, new Color(1f, 0.90f, 0.42f, 1f), TextAnchor.MiddleLeft, false, true, true);
            Anchor(skinHeader.rectTransform, 0.01f, 0.90f, 0.99f, 0.99f);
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
                Image sc = MakeImage(pSkins, "SkinCard" + sk, s.ParchmentCard, Color.white, Image.Type.Sliced);
                Anchor(sc.rectTransform, x0, 0.06f, x1, 0.86f);

                Image sImg = MakeImage(sc.transform, "Preview", s.Hero, Color.white);
                Anchor(sImg.rectTransform, 0.14f, 0.44f, 0.86f, 0.92f);
                sImg.preserveAspect = true;

                Text sn = MakeText(sc.transform, "Name", "Trang phục", 18, Color.white, TextAnchor.MiddleCenter, false, true, true);
                Anchor(sn.rectTransform, 0.05f, 0.31f, 0.95f, 0.44f);
                sn.fontStyle = FontStyle.Bold;

                Text sb = MakeText(sc.transform, "Bonus", "Mặc định", 15, new Color(0.45f, 0.96f, 0.55f, 1f), TextAnchor.MiddleCenter, false, true, false);
                Anchor(sb.rectTransform, 0.05f, 0.17f, 0.95f, 0.31f);

                Text sl;
                Button btn = MakeButton(sc.transform, "SelectBtn", "TRANG BỊ", Green, 17, out sl);
                Anchor((RectTransform)btn.transform, 0.08f, 0.04f, 0.92f, 0.16f);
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

                Image rowBg = MakeImage(pStats, "StatRow" + st, s.ParchmentCard, Color.white, Image.Type.Sliced);
                Anchor(rowBg.rectTransform, x0, y0, x1, y1);

                Image ico = MakeImage(rowBg.transform, "Ico", statIcons[st], Color.white);
                Place(ico.rectTransform, 0.10f, 0.50f, 40f, 40f);
                ico.preserveAspect = true;

                Text lbl = MakeText(rowBg.transform, "Lbl", statLabels[st], 15, new Color(0.84f, 0.75f, 0.72f, 1f), TextAnchor.MiddleLeft, false, true, true);
                Anchor(lbl.rectTransform, 0.21f, 0.52f, 0.96f, 0.94f);
                lbl.fontStyle = FontStyle.Bold;

                Text val = MakeText(rowBg.transform, "Val", "0", 18, Color.white, TextAnchor.MiddleLeft, false, true, true);
                Anchor(val.rectTransform, 0.21f, 0.06f, 0.96f, 0.54f);
                val.fontStyle = FontStyle.Bold;
                val.supportRichText = true;
                statValues[st] = val;
            }

            Image setFoot = MakeImage(pStats, "SetSummary", s.ParchmentCard, new Color(0.28f, 0.22f, 0.18f, 1f), Image.Type.Sliced);
            Anchor(setFoot.rectTransform, 0.0f, 0.01f, 1.0f, 0.10f);
            Text setSumTxt = MakeText(setFoot.transform, "Txt", "BỘ RUNE ĐANG DÙNG: Không", 16, new Color(1f, 0.88f, 0.40f, 1f), TextAnchor.MiddleCenter, false, true, true);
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
            SetObject(modal, "guideOverlay", BuildAldricGuideOverlay(dim.transform, s, art));
            return dim.gameObject;
        }

        static Text MakeMiniCurrencyChip(SpriteSet s, Transform parent, string name, Sprite icon, float x0, float x1, float y0, float y1)
        {
            Image bg = MakeImage(parent, name, s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(bg.rectTransform, x0, y0, x1, y1);
            Image ico = MakeImage(bg.transform, "Ico", icon, Color.white);
            Place(ico.rectTransform, 0.14f, 0.50f, 32f, 32f);
            ico.preserveAspect = true;
            Text val = MakeText(bg.transform, "Val", "0", 18, Color.white, TextAnchor.MiddleRight, false, true, true);
            Anchor(val.rectTransform, 0.28f, 0.05f, 0.92f, 0.95f);
            val.fontStyle = FontStyle.Bold;
            return val;
        }

        static GameObject BuildShopModal(SpriteSet s, ArtConfig art)
        {
            Image dim = MakeModalRoot("ShopModal");

            Text title;
            Image panel = MakeWoodPopup(dim.transform, 1340f, 880f, "CỬA HÀNG HOÀNG GIA", 34, out title);
            Button close = MakeCloseSeal(panel.transform, "Close");

            // Top Currency Row (Gold, Diamond, Purple Gem)
            Text goldTxt = MakeMiniCurrencyChip(s, panel.transform, "GoldChip", s.Coin, 0.04f, 0.34f, 0.870f, 0.922f);
            Text diaTxt = MakeMiniCurrencyChip(s, panel.transform, "DiaChip", s.Gem, 0.36f, 0.65f, 0.870f, 0.922f);
            Text gemTxt = MakeMiniCurrencyChip(s, panel.transform, "GemChip", s.IconPurpleGem, 0.67f, 0.96f, 0.870f, 0.922f);

            // 4 PIXEL-ART TABS (CHESTS | RELICS | SUPPLIES | DEALS)
            string[] tabTitles = { "RƯƠNG", "CỔ VẬT", "VẬT TƯ", "ƯU ĐÃI" };
            Sprite[] tabIcons = { s.ChestRoyal, s.Relics[4], s.PotionGreen, s.GiftBox };
            var tabBtns = new Button[4];
            var tabBgs = new Image[4];
            for (int t = 0; t < 4; t++)
            {
                float w = 0.92f / 4f;
                float x0 = 0.04f + t * w + 0.005f;
                float x1 = 0.04f + (t + 1) * w - 0.005f;
                Image bg = MakeImage(panel.transform, "ShopTab" + t, s.BevelButton, new Color(0.28f, 0.19f, 0.19f, 1f), Image.Type.Sliced, true);
                Anchor(bg.rectTransform, x0, 0.790f, x1, 0.858f);
                Button btn = bg.gameObject.AddComponent<Button>();
                btn.targetGraphic = bg;

                Image ico = MakeImage(bg.transform, "Ico", tabIcons[t], Color.white);
                Place(ico.rectTransform, 0.15f, 0.50f, 34f, 34f);
                ico.preserveAspect = true;

                Text lbl = MakeText(bg.transform, "Lbl", tabTitles[t], 18, Color.white, TextAnchor.MiddleCenter, false, true, true);
                Anchor(lbl.rectTransform, 0.24f, 0.06f, 0.96f, 0.94f);
                lbl.fontStyle = FontStyle.Bold;

                tabBtns[t] = btn;
                tabBgs[t] = bg;
            }

            // Status / Loot Banner
            Image bannerBg = MakeImage(panel.transform, "ResultBanner", s.DarkWoodInset, new Color(0.22f, 0.14f, 0.14f, 1f), Image.Type.Sliced);
            Anchor(bannerBg.rectTransform, 0.04f, 0.710f, 0.96f, 0.778f);
            Text bannerText = MakeText(bannerBg.transform, "BannerText", "Mở rương để nhận trang bị & Rune!", 18, Color.white, TextAnchor.MiddleCenter, false, true, false);
            Stretch(bannerText.rectTransform, 10f);
            bannerText.fontStyle = FontStyle.Bold;

            // Main Content Box
            Image contentBox = MakeImage(panel.transform, "ShopContent", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(contentBox.rectTransform, 0.04f, 0.118f, 0.96f, 0.698f);

            var tabPanels = new GameObject[4];

            // ==================== TAB 0: CHESTS (PITY + 3 PIXEL-ART CHESTS) ====================
            RectTransform tGacha = MakeNode("Tab_Gacha", contentBox.transform);
            Stretch(tGacha, 16f);
            tabPanels[0] = tGacha.gameObject;

            Image pityBox = MakeImage(tGacha, "PityBox", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(pityBox.rectTransform, 0.0f, 0.82f, 1.0f, 1.0f);
            Text pityTxt = MakeText(pityBox.transform, "PityTxt", "BẢO ĐẢM (SỬ THI+): 0/10", 18, new Color(1f, 0.90f, 0.42f, 1f), TextAnchor.MiddleLeft, false, true, true);
            Anchor(pityTxt.rectTransform, 0.02f, 0.10f, 0.64f, 0.90f);
            pityTxt.fontStyle = FontStyle.Bold;
            Image pityTrack = MakeImage(pityBox.transform, "PityTrack", s.Panel, new Color(0.16f, 0.10f, 0.10f, 1f), Image.Type.Sliced);
            Anchor(pityTrack.rectTransform, 0.66f, 0.28f, 0.98f, 0.72f);
            Image pityFill = MakeImage(pityTrack.transform, "PityFill", s.BevelButton, new Color(0.95f, 0.65f, 0.14f, 1f), Image.Type.Filled);
            pityFill.fillMethod = Image.FillMethod.Horizontal;
            pityFill.fillAmount = 0f;
            Stretch(pityFill.rectTransform, 2f);

            // Card 1: Free Ad Wooden Chest
            Image cWood = MakeImage(tGacha, "ChestWoodCard", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(cWood.rectTransform, 0.00f, 0.02f, 0.32f, 0.78f);
            BuildChestHeader(cWood.transform, s.ChestWood, "XEM QUẢNG CÁO", new Color(0.30f, 0.92f, 0.50f, 1f), "RƯƠNG GỖ", "Kim Cương + Gem Tím\n50% ra 1 Rune 3 sao");
            Text adLbl;
            Button adBtn = MakeButton(cWood.transform, "AdBtn", "XEM QUẢNG CÁO (MIỄN PHÍ)", Green, 19, out adLbl);
            Anchor((RectTransform)adBtn.transform, 0.07f, 0.05f, 0.93f, 0.22f);
            adLbl.fontStyle = FontStyle.Bold;

            // Card 2: Silver Chest (x1 & x5)
            Image cSilv = MakeImage(tGacha, "ChestSilverCard", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(cSilv.rectTransform, 0.34f, 0.02f, 0.66f, 0.78f);
            BuildChestHeader(cSilv.transform, s.ChestSilver, "RUNE 3-4*", new Color(0.48f, 0.78f, 1f, 1f), "RƯƠNG BẠC", "Chắc chắn 1 Rune 3-4 sao\n+ Kim Cương & Gem Tím");
            Text s1Lbl, s5Lbl;
            Button std1Btn = MakeButton(cSilv.transform, "Std1Btn", "x1 - 100 KC", RoyalBlue, 17, out s1Lbl);
            Anchor((RectTransform)std1Btn.transform, 0.05f, 0.05f, 0.48f, 0.22f);
            s1Lbl.fontStyle = FontStyle.Bold;
            Button std5Btn = MakeButton(cSilv.transform, "Std5Btn", "x5 - 450 KC", new Color(0.39f, 0.40f, 0.95f, 1f), 17, out s5Lbl);
            Anchor((RectTransform)std5Btn.transform, 0.52f, 0.05f, 0.95f, 0.22f);
            s5Lbl.fontStyle = FontStyle.Bold;

            // Card 3: Royal Chest (280 Dia / 40 P.Gem)
            Image cRoy = MakeImage(tGacha, "ChestRoyalCard", s.ParchmentCard, new Color(0.35f, 0.24f, 0.18f, 1f), Image.Type.Sliced);
            Anchor(cRoy.rectTransform, 0.68f, 0.02f, 1.00f, 0.78f);
            BuildChestHeader(cRoy.transform, s.ChestRoyal, "RUNE CAO", new Color(1f, 0.86f, 0.34f, 1f), "RƯƠNG HOÀNG GIA", "Chắc chắn 1 Rune 4-5 sao (đã cường hóa sẵn)\n+ Nhiều Kim Cương & Gem Tím");
            Text rDiaLbl, rGemLbl;
            Button royalDiaBtn = MakeButton(cRoy.transform, "RoyalDiaBtn", "280 KC", Orange, 18, out rDiaLbl);
            Anchor((RectTransform)royalDiaBtn.transform, 0.05f, 0.05f, 0.48f, 0.22f);
            rDiaLbl.fontStyle = FontStyle.Bold;
            Button royalGemBtn = MakeButton(cRoy.transform, "RoyalGemBtn", "40 GEM", RoyalPurple, 18, out rGemLbl);
            Anchor((RectTransform)royalGemBtn.transform, 0.52f, 0.05f, 0.95f, 0.22f);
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
                float y0 = y1 - 0.31f;

                Image rc = MakeImage(tRelics, "RelicCard" + r, s.ParchmentCard, Color.white, Image.Type.Sliced);
                Anchor(rc.rectTransform, x0, y0, x1, y1);

                Image ico = MakeImage(rc.transform, "Ico", s.Relics[r], Color.white);
                Place(ico.rectTransform, 0.09f, 0.50f, 66f, 66f);
                ico.preserveAspect = true;

                Text rn = MakeText(rc.transform, "Name", def.Name, 18, Color.white, TextAnchor.MiddleLeft, false, true, true);
                Anchor(rn.rectTransform, 0.19f, 0.64f, 0.72f, 0.94f);
                rn.fontStyle = FontStyle.Bold;

                Text rl = MakeText(rc.transform, "Lv", "LV.0/20", 15, new Color(1f, 0.88f, 0.40f, 1f), TextAnchor.MiddleRight, false, true, true);
                Anchor(rl.rectTransform, 0.52f, 0.64f, 0.72f, 0.94f);
                rl.fontStyle = FontStyle.Bold;

                Text rg = MakeText(rc.transform, "Grp", def.GroupText, 14, new Color(0.84f, 0.75f, 0.72f, 1f), TextAnchor.MiddleLeft, false, true, true);
                Anchor(rg.rectTransform, 0.19f, 0.38f, 0.72f, 0.64f);

                Text rb = MakeText(rc.transform, "Bonus", def.BonusDesc(1), 15, new Color(0.35f, 0.94f, 0.52f, 1f), TextAnchor.MiddleLeft, false, true, true);
                Anchor(rb.rectTransform, 0.19f, 0.08f, 0.72f, 0.38f);
                rb.fontStyle = FontStyle.Bold;

                Text bl;
                Button btn = MakeButton(rc.transform, "BuyBtn", def.BaseCost + (def.UsePurpleGem ? " GEM" : " KC"), def.UsePurpleGem ? RoyalPurple : Green, 17, out bl);
                Anchor((RectTransform)btn.transform, 0.74f, 0.16f, 0.97f, 0.84f);
                bl.fontStyle = FontStyle.Bold;

                rLvs[r] = rl; rBonuses[r] = rb; rBtns[r] = btn; rLbls[r] = bl;
            }

            // ==================== TAB 2: 4 SUPPLIES (2x2 GRID) ====================
            RectTransform tSupply = MakeNode("Tab_Supply", contentBox.transform);
            Stretch(tSupply, 16f);
            tabPanels[2] = tSupply.gameObject;

            Text goldDesc, healDesc, ignored;
            Button goldBtn = MakeSupplyCard(s, tSupply, "SupGold", s.Coin, "TÚI VÀNG", "Nhận ngay vàng treo 30 phút", GameBalance.GoldPouchGemCost + " KC", Orange, 0.0f, 0.52f, 0.49f, 0.98f, out goldDesc);
            Button shardBtn = MakeSupplyCard(s, tSupply, "SupGem", s.IconPurpleGem, "HỘP GEM TÍM", "Nhận ngay +" + GameBalance.ShardBundleAmount + " Gem Tím để nâng tướng", GameBalance.ShardBundleGemCost + " KC", RoyalPurple, 0.51f, 0.52f, 1.0f, 0.98f, out ignored);
            Button boostBtn = MakeSupplyCard(s, tSupply, "SupBoost", s.PotionGreen, "THUỐC x2", "x2 tốc bắn & x2 vàng trong 5 phút", GameBalance.MegaBoostGemCost + " KC", Green, 0.0f, 0.02f, 0.49f, 0.48f, out ignored);
            Button healBtn = MakeSupplyCard(s, tSupply, "SupHeal", s.IconHeart, "TIM THÀNH", "Hồi đầy 3 mạng của thành ngay", GameBalance.HealLivesGemCost + " KC", new Color(0.88f, 0.28f, 0.28f, 1f), 0.51f, 0.02f, 1.0f, 0.48f, out healDesc);

            // ==================== TAB 3: DEALS (DAILY + STARTER + 3 DIA PACKS) ====================
            RectTransform tDeals = MakeNode("Tab_Deals", contentBox.transform);
            Stretch(tDeals, 16f);
            tabPanels[3] = tDeals.gameObject;

            Image dailyCard = MakeImage(tDeals, "DailyCard", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(dailyCard.rectTransform, 0.0f, 0.68f, 1.0f, 1.0f);
            Image dIco = MakeImage(dailyCard.transform, "Ico", s.GiftBox, Color.white);
            Place(dIco.rectTransform, 0.06f, 0.50f, 70f, 70f);
            dIco.preserveAspect = true;
            Text dTitle = MakeText(dailyCard.transform, "Title", "QUÀ MIỄN PHÍ HẰNG NGÀY", 21, Color.white, TextAnchor.MiddleLeft, false, true, true);
            Anchor(dTitle.rectTransform, 0.13f, 0.52f, 0.72f, 0.92f);
            dTitle.fontStyle = FontStyle.Bold;
            Text dDesc = MakeText(dailyCard.transform, "Desc", "+" + GameBalance.DailyFreeDia + " Kim Cương & +" + GameBalance.DailyFreePurpleGems + " Gem Tím mỗi ngày!", 17, new Color(0.45f, 0.96f, 0.55f, 1f), TextAnchor.MiddleLeft, false, true, true);
            Anchor(dDesc.rectTransform, 0.13f, 0.10f, 0.72f, 0.52f);
            Text dailyLbl;
            Button dailyBtn = MakeButton(dailyCard.transform, "DailyBtn", "NHẬN QUÀ", Green, 19, out dailyLbl);
            Anchor((RectTransform)dailyBtn.transform, 0.75f, 0.16f, 0.97f, 0.84f);
            dailyLbl.fontStyle = FontStyle.Bold;

            Image startCard = MakeImage(tDeals, "StarterCard", s.ParchmentCard, new Color(0.36f, 0.24f, 0.18f, 1f), Image.Type.Sliced);
            Anchor(startCard.rectTransform, 0.0f, 0.34f, 1.0f, 0.65f);
            Image stIco = MakeImage(startCard.transform, "Ico", s.ChestRoyal, Color.white);
            Place(stIco.rectTransform, 0.06f, 0.50f, 72f, 72f);
            stIco.preserveAspect = true;
            Text stTitle = MakeText(startCard.transform, "Title", "GÓI KHỞI ĐẦU (1 LẦN)", 21, new Color(1f, 0.88f, 0.36f, 1f), TextAnchor.MiddleLeft, false, true, true);
            Anchor(stTitle.rectTransform, 0.13f, 0.52f, 0.72f, 0.92f);
            stTitle.fontStyle = FontStyle.Bold;
            Text stDesc = MakeText(startCard.transform, "Desc", "+500 Kim Cương  |  +50 Gem Tím  |  1 Trang bị Hiếm+  |  1 Rune 5 sao!", 17, Color.white, TextAnchor.MiddleLeft, false, true, true);
            Anchor(stDesc.rectTransform, 0.13f, 0.10f, 0.72f, 0.52f);
            Text startLbl;
            Button starterBtn = MakeButton(startCard.transform, "StarterBtn", "NHẬN (DEMO)", Orange, 18, out startLbl);
            Anchor((RectTransform)starterBtn.transform, 0.75f, 0.16f, 0.97f, 0.84f);
            startLbl.fontStyle = FontStyle.Bold;

            string[] packTitles = { "+300 KIM CƯƠNG", "+900 KIM CƯƠNG", "+2.500 KIM CƯƠNG" };
            string[] packBtnsTxt = { "$0.99 (DEMO)", "$2.99 (DEMO)", "$6.99 (DEMO)" };
            var diaPackBtns = new Button[3];
            for (int p = 0; p < 3; p++)
            {
                float x0 = p * 0.338f;
                float x1 = x0 + 0.322f;
                Image pc = MakeImage(tDeals, "DiaPack" + p, s.ParchmentCard, Color.white, Image.Type.Sliced);
                Anchor(pc.rectTransform, x0, 0.00f, x1, 0.31f);

                Image pIco = MakeImage(pc.transform, "Ico", s.Gem, Color.white);
                Place(pIco.rectTransform, 0.16f, 0.68f, 44f, 44f);
                pIco.preserveAspect = true;

                Text pt = MakeText(pc.transform, "Title", packTitles[p], 18, Color.white, TextAnchor.MiddleLeft, false, true, true);
                Anchor(pt.rectTransform, 0.28f, 0.48f, 0.96f, 0.92f);
                pt.fontStyle = FontStyle.Bold;

                Text pl;
                Button pb = MakeButton(pc.transform, "BuyBtn", packBtnsTxt[p], p == 2 ? Orange : RoyalBlue, 17, out pl);
                Anchor((RectTransform)pb.transform, 0.07f, 0.08f, 0.93f, 0.44f);
                pl.fontStyle = FontStyle.Bold;
                diaPackBtns[p] = pb;
            }

            // Footer: Tip + Quick Jump to HERO BAG
            Text tipTxt = MakeText(panel.transform, "FooterTip", string.Empty, 16, new Color(0.86f, 0.76f, 0.72f, 1f), TextAnchor.MiddleLeft, false, true, true);
            Anchor(tipTxt.rectTransform, 0.04f, 0.032f, 0.70f, 0.104f);

            Text heroLbl;
            Button heroBtn = MakeButton(panel.transform, "OpenHero", "TÚI TƯỚNG ->", RoyalBlue, 20, out heroLbl);
            Anchor((RectTransform)heroBtn.transform, 0.72f, 0.032f, 0.96f, 0.104f);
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
            Place(revealChest.rectTransform, 0.5f, 0.5f, 330f, 300f);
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

                Image cardInner = MakeImage(cardBg.transform, "Inner", s.DarkWoodInset, new Color(0.18f, 0.12f, 0.12f, 0.90f), Image.Type.Sliced);
                Stretch(cardInner.rectTransform, 6f);

                Image ico = MakeImage(cardInner.transform, "Icon", s.Runes[c], Color.white);
                Place(ico.rectTransform, 0.5f, 0.67f, 108f, 108f);
                ico.preserveAspect = true;

                Text ct = MakeText(cardInner.transform, "Title", "VẬT PHẨM", 19, Color.white, TextAnchor.MiddleCenter, false, true, false);
                Anchor(ct.rectTransform, 0.06f, 0.22f, 0.94f, 0.45f);
                ct.fontStyle = FontStyle.Bold;

                Text cs = MakeText(cardInner.transform, "Sub", "+Chỉ số", 16, new Color(0.45f, 0.96f, 0.55f, 1f), TextAnchor.MiddleCenter, false, true, true);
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
            SetObject(modal, "guideOverlay", BuildAldricGuideOverlay(dim.transform, s, art));
            return dim.gameObject;
        }

        static AldricGuideOverlay BuildAldricGuideOverlay(Transform parent, SpriteSet s, ArtConfig art)
        {
            Image overlay = MakeImage(parent, "AldricGuideOverlay", null, new Color(0.01f, 0.01f, 0.03f, 0.78f), Image.Type.Simple, true);
            Stretch(overlay.rectTransform);

            Image box = MakeImage(overlay.transform, "DialogueBox", s.WoodFrame, Color.white, Image.Type.Sliced, true);
            Anchor(box.rectTransform, 0.125f, 0.12f, 0.875f, 0.32f);

            Image avaFrame = MakeImage(box.transform, "AvatarFrame", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(avaFrame.rectTransform, 0.018f, 0.11f, 0.148f, 0.89f);
            Image ava = MakeImage(avaFrame.transform, "HeroAvatar", s.HeroAvatars[0], Color.white);
            Stretch(ava.rectTransform, 6f);
            ava.preserveAspect = true;

            Image namePlate = MakeImage(box.transform, "NamePlate", s.DarkWoodInset, new Color(0.20f, 0.14f, 0.16f, 0.96f), Image.Type.Sliced);
            Anchor(namePlate.rectTransform, 0.162f, 0.69f, 0.978f, 0.91f);

            Text speaker = MakeText(namePlate.transform, "SpeakerName", StoryScript.CommanderTitle, 20, new Color(1f, 0.88f, 0.38f, 1f), TextAnchor.MiddleLeft, true, false, true);
            Anchor(speaker.rectTransform, 0.025f, 0.05f, 0.85f, 0.95f);
            speaker.fontStyle = FontStyle.Bold;

            Text step = MakeText(namePlate.transform, "StepCount", "1/1", 18, new Color(0.84f, 0.86f, 0.92f, 0.92f), TextAnchor.MiddleRight, true, false, true);
            Anchor(step.rectTransform, 0.85f, 0.05f, 0.975f, 0.95f);
            step.fontStyle = FontStyle.Bold;

            Image textBg = MakeImage(box.transform, "BodyInset", s.DarkWoodInset, new Color(0.16f, 0.12f, 0.14f, 0.88f), Image.Type.Sliced);
            Anchor(textBg.rectTransform, 0.162f, 0.21f, 0.978f, 0.66f);

            Text body = MakeText(textBg.transform, "DialogueBody", string.Empty, 20, new Color(0.98f, 0.96f, 0.92f, 1f), TextAnchor.MiddleLeft, true, true, false);
            Anchor(body.rectTransform, 0.022f, 0.06f, 0.978f, 0.94f);
            body.lineSpacing = 1.12f;

            Text tapHint = MakeText(box.transform, "TapHint", "CHẠM ĐỂ TIẾP TỤC", 15, new Color(1f, 0.92f, 0.48f, 1f), TextAnchor.MiddleRight, true, false, true);
            Anchor(tapHint.rectTransform, 0.50f, 0.04f, 0.975f, 0.19f);
            tapHint.fontStyle = FontStyle.Bold;

            Image tapImg = MakeImage(overlay.transform, "TapAnywhere", null, Color.clear, Image.Type.Simple, true);
            Stretch(tapImg.rectTransform);
            Button tapBtn = tapImg.gameObject.AddComponent<Button>();
            tapBtn.transition = Selectable.Transition.None;

            overlay.gameObject.SetActive(false);
            var comp = overlay.gameObject.AddComponent<AldricGuideOverlay>();
            SetObject(comp, "art", art);
            SetObject(comp, "avatarImage", ava);
            SetObject(comp, "speakerText", speaker);
            SetObject(comp, "stepText", step);
            SetObject(comp, "bodyText", body);
            SetObject(comp, "tapHintText", tapHint);
            SetObject(comp, "tapAnywhereButton", tapBtn);
            return comp;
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
            Text title;
            Image panel = MakeWoodPopup(dim.transform, 1500f, 860f, "ĐẤU TRƯỜNG", 38, out title);
            Button close = MakeCloseSeal(panel.transform, "Close");

            Image inset = MakeImage(panel.transform, "Inset", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(inset.rectTransform, 0.03f, 0.04f, 0.97f, 0.89f);

            Text rankText = MakeText(inset.transform, "Rank", "HẠNG ĐỒNG  •  0 ĐIỂM", 30, new Color(1f, 0.86f, 0.34f, 1f), TextAnchor.MiddleLeft, true, true, true);
            rankText.fontStyle = FontStyle.Bold;
            Anchor(rankText.rectTransform, 0.02f, 0.905f, 0.56f, 0.99f);
            Text attemptsText = MakeText(inset.transform, "Attempts", "LƯỢT HÔM NAY: 5/5", 28, Color.white, TextAnchor.MiddleRight, true, true, true);
            attemptsText.fontStyle = FontStyle.Bold;
            Anchor(attemptsText.rectTransform, 0.58f, 0.905f, 0.98f, 0.99f);
            Text hintText = MakeText(inset.transform, "Hint", "", 19, SubInk, TextAnchor.MiddleCenter, false, true, false);
            Anchor(hintText.rectTransform, 0.02f, 0.835f, 0.98f, 0.90f);

            const int Rows = 6;
            var rowRoots = new Object[Rows];
            var rowAvatar = new Object[Rows];
            var rowName = new Object[Rows];
            var rowSub = new Object[Rows];
            var rowReward = new Object[Rows];
            var rowInfo = new Object[Rows];
            var rowFight = new Object[Rows];
            var rowFightLabel = new Object[Rows];
            float rh = 0.248f, gap = 0.016f;
            for (int i = 0; i < Rows; i++)
            {
                int col = i % 2, r = i / 2;
                float x0 = col == 0 ? 0.015f : 0.51f;
                float x1 = col == 0 ? 0.49f : 0.985f;
                float y1 = 0.825f - r * (rh + gap);
                Image card = MakeImage(inset.transform, "Row" + i, s.Panel, new Color(0.30f, 0.20f, 0.20f, 0.95f), Image.Type.Sliced, false);
                Anchor(card.rectTransform, x0, y1 - rh, x1, y1);
                Image avBg = MakeImage(card.transform, "AvatarBg", s.ParchmentCard, Color.white, Image.Type.Sliced);
                Anchor(avBg.rectTransform, 0.02f, 0.10f, 0.17f, 0.90f);
                Image av = MakeImage(avBg.transform, "Avatar", s.HeroAvatars[0], Color.white);
                Stretch(av.rectTransform, 6f);
                av.preserveAspect = true;
                Text nm = MakeText(card.transform, "Name", "ĐỐI THỦ", 26, Color.white, TextAnchor.MiddleLeft, true, true, true);
                nm.fontStyle = FontStyle.Bold;
                Anchor(nm.rectTransform, 0.19f, 0.64f, 0.62f, 0.96f);
                Text sub = MakeText(card.transform, "Sub", "", 18, SubInk, TextAnchor.MiddleLeft, false, true, false);
                Anchor(sub.rectTransform, 0.19f, 0.34f, 0.62f, 0.64f);
                Text rew = MakeText(card.transform, "Reward", "", 16, new Color(0.62f, 1f, 0.62f, 1f), TextAnchor.MiddleLeft, false, true, false);
                Anchor(rew.rectTransform, 0.19f, 0.05f, 0.62f, 0.34f);
                Text infoLbl;
                Button infoBtn = MakeButton(card.transform, "Info", "THÔNG TIN", RoyalBlue, 20, out infoLbl);
                Anchor((RectTransform)infoBtn.transform, 0.64f, 0.54f, 0.98f, 0.92f);
                Text fightLbl;
                Button fightBtn = MakeButton(card.transform, "Fight", "KHIÊU CHIẾN", Red, 20, out fightLbl);
                Anchor((RectTransform)fightBtn.transform, 0.64f, 0.08f, 0.98f, 0.46f);
                rowRoots[i] = card.gameObject; rowAvatar[i] = av; rowName[i] = nm; rowSub[i] = sub; rowReward[i] = rew;
                rowInfo[i] = infoBtn; rowFight[i] = fightBtn; rowFightLabel[i] = fightLbl;
            }

            // ---- Bang THONG TIN doi thu ----
            Image info = MakeImage(panel.transform, "InfoPanel", s.WoodFrame, Color.white, Image.Type.Sliced, true);
            Anchor(info.rectTransform, 0.14f, 0.07f, 0.86f, 0.90f);
            Image infoBg = MakeImage(info.transform, "Bg", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(infoBg.rectTransform, 0.03f, 0.04f, 0.97f, 0.96f);
            // Dai ruy-bang tieu de nhu bang thong tin Tuong
            Image infoRib = MakeImage(info.transform, "Ribbon", s.RibbonBanner, Color.white, Image.Type.Sliced);
            Place(infoRib.rectTransform, 0.5f, 0.995f, 560f, 84f);
            Text infoRibTxt = MakeText(infoRib.transform, "Title", "THÔNG TIN ĐỐI THỦ", 32, Color.white, TextAnchor.MiddleCenter, false, true, true);
            infoRibTxt.fontStyle = FontStyle.Bold;
            Anchor(infoRibTxt.rectTransform, 0.15f, 0.12f, 0.85f, 0.90f);

            // COT TRAI: the Tuong giua + 4 o trang bi hai ben (nhu o Rune cua Sanh Tuong)
            Image portraitCard = MakeImage(infoBg.transform, "PortraitFrame", s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(portraitCard.rectTransform, 0.125f, 0.40f, 0.315f, 0.93f);
            Image infoPortrait = MakeImage(portraitCard.transform, "Portrait", s.Hero, Color.white);
            Anchor(infoPortrait.rectTransform, 0.06f, 0.06f, 0.94f, 0.96f);
            infoPortrait.preserveAspect = true;

            Sprite[] gearIcons = { s.IconStatSword, s.IconStatShield, s.IconCrown, s.IconPurpleGem };
            float[,] gearRects =
            {
                { 0.02f, 0.72f, 0.115f, 0.92f },
                { 0.02f, 0.47f, 0.115f, 0.67f },
                { 0.325f, 0.72f, 0.42f, 0.92f },
                { 0.325f, 0.47f, 0.42f, 0.67f },
            };
            var slotFrames = new Object[4];
            var slotLabels = new Object[4];
            for (int g = 0; g < 4; g++)
            {
                Image sb = MakeImage(infoBg.transform, "GearSlot" + g, s.ParchmentCard, new Color(0.18f, 0.11f, 0.11f, 1f), Image.Type.Sliced);
                Anchor(sb.rectTransform, gearRects[g, 0], gearRects[g, 1], gearRects[g, 2], gearRects[g, 3]);
                Image frame = MakeImage(sb.transform, "RarityFrame", s.HighlightFrame, new Color(0.35f, 0.3f, 0.3f, 1f), Image.Type.Sliced);
                Stretch(frame.rectTransform, -3f);
                Image ico = MakeImage(sb.transform, "Icon", gearIcons[g], Color.white);
                Anchor(ico.rectTransform, 0.14f, 0.38f, 0.86f, 0.96f);
                ico.preserveAspect = true;
                Image pill = MakeImage(sb.transform, "Pill", s.PillTrack, new Color(0.08f, 0.05f, 0.07f, 0.94f), Image.Type.Sliced);
                Anchor(pill.rectTransform, 0.04f, 0.03f, 0.96f, 0.34f);
                Text pt = MakeText(pill.transform, "Lv", "TRỐNG", 15, new Color(1f, 0.94f, 0.50f, 1f), TextAnchor.MiddleCenter, false, true, true);
                Stretch(pt.rectTransform, 1f);
                pt.fontStyle = FontStyle.Bold;
                slotFrames[g] = frame;
                slotLabels[g] = pt;
            }
            Text infoName = MakeText(infoBg.transform, "HeroName", "", 28, new Color(1f, 0.88f, 0.36f, 1f), TextAnchor.MiddleCenter, true, true, true);
            infoName.fontStyle = FontStyle.Bold;
            Anchor(infoName.rectTransform, 0.02f, 0.31f, 0.42f, 0.395f);
            Text infoRole = MakeText(infoBg.transform, "Role", "", 18, new Color(0.9f, 0.82f, 0.78f, 1f), TextAnchor.MiddleCenter, false, true, true);
            Anchor(infoRole.rectTransform, 0.02f, 0.24f, 0.42f, 0.31f);
            Image powerPill = MakeImage(infoBg.transform, "PowerPill", s.PillTrack, new Color(0.08f, 0.05f, 0.07f, 0.94f), Image.Type.Sliced);
            Anchor(powerPill.rectTransform, 0.05f, 0.165f, 0.39f, 0.235f);
            Text infoPower = MakeText(powerPill.transform, "Power", "", 24, new Color(1f, 0.86f, 0.34f, 1f), TextAnchor.MiddleCenter, true, true, true);
            infoPower.fontStyle = FontStyle.Bold;
            Stretch(infoPower.rectTransform, 2f);

            // COT PHAI: so sanh + 6 hang chi so co icon + chieu & noi tai
            Text infoCompare = MakeText(infoBg.transform, "Compare", "", 24, new Color(1f, 0.86f, 0.34f, 1f), TextAnchor.UpperLeft, true, true, true);
            infoCompare.fontStyle = FontStyle.Bold;
            Anchor(infoCompare.rectTransform, 0.46f, 0.82f, 0.98f, 0.96f);
            Sprite[] statIcons = { s.IconHeart, s.IconStatSword, s.IconStatShield, s.IconStatTarget, s.IconStatSpeed, s.IconSkull };
            string[] statNames = { "MÁU", "CÔNG", "THỦ", "CHÍ MẠNG", "TỐC ĐÁNH", "ST CHÍ MẠNG" };
            var statValues = new Object[6];
            for (int st = 0; st < 6; st++)
            {
                float yTop = 0.79f - st * 0.075f;
                Image row = MakeImage(infoBg.transform, "Stat" + st, s.Panel, new Color(0.30f, 0.20f, 0.20f, 0.95f), Image.Type.Sliced);
                Anchor(row.rectTransform, 0.46f, yTop - 0.068f, 0.98f, yTop);
                Image si = MakeImage(row.transform, "Icon", statIcons[st], Color.white);
                Anchor(si.rectTransform, 0.02f, 0.10f, 0.10f, 0.90f);
                si.preserveAspect = true;
                Text sl = MakeText(row.transform, "Label", statNames[st], 20, SubInk, TextAnchor.MiddleLeft, false, true, true);
                Anchor(sl.rectTransform, 0.13f, 0.05f, 0.58f, 0.95f);
                Text sv = MakeText(row.transform, "Value", "0", 24, Color.white, TextAnchor.MiddleRight, true, true, true);
                sv.fontStyle = FontStyle.Bold;
                Anchor(sv.rectTransform, 0.58f, 0.05f, 0.97f, 0.95f);
                statValues[st] = sv;
            }
            Text infoCloseLbl;
            Button infoClose = MakeButton(infoBg.transform, "InfoClose", "ĐÓNG", RoyalBlue, 26, out infoCloseLbl);
            Anchor((RectTransform)infoClose.transform, 0.06f, 0.03f, 0.46f, 0.15f);
            Text infoFightLbl;
            Button infoFight = MakeButton(infoBg.transform, "InfoFight", "KHIÊU CHIẾN", Red, 26, out infoFightLbl);
            Anchor((RectTransform)infoFight.transform, 0.54f, 0.03f, 0.94f, 0.15f);
            info.gameObject.SetActive(false);

            // ---- Huong dan 3 trang (chi hien 1 lan) ----
            Image guide = MakeImage(panel.transform, "Guide", null, new Color(0f, 0f, 0f, 0.80f), Image.Type.Simple, true);
            Stretch(guide.rectTransform);
            Image gCard = MakeImage(guide.transform, "Card", s.WoodFrame, Color.white, Image.Type.Sliced, true);
            Anchor(gCard.rectTransform, 0.14f, 0.22f, 0.86f, 0.78f);
            Image gAv = MakeImage(gCard.transform, "Aldric", s.HeroAvatars[0], Color.white);
            Anchor(gAv.rectTransform, 0.03f, 0.40f, 0.20f, 0.92f);
            gAv.preserveAspect = true;
            Text gStep = MakeText(gCard.transform, "Step", "HƯỚNG DẪN 1/3", 22, new Color(1f, 0.86f, 0.34f, 1f), TextAnchor.MiddleLeft, true, true, true);
            Anchor(gStep.rectTransform, 0.23f, 0.80f, 0.96f, 0.92f);
            Text gTitle = MakeText(gCard.transform, "Title", "", 32, Color.white, TextAnchor.MiddleLeft, true, true, true);
            gTitle.fontStyle = FontStyle.Bold;
            Anchor(gTitle.rectTransform, 0.23f, 0.65f, 0.96f, 0.80f);
            Text gBody = MakeText(gCard.transform, "Body", "", 26, Color.white, TextAnchor.UpperLeft, true, true, false);
            Anchor(gBody.rectTransform, 0.23f, 0.26f, 0.96f, 0.65f);
            Text gNextLbl;
            Button gNext = MakeButton(gCard.transform, "Next", "TIẾP", Green, 28, out gNextLbl);
            Anchor((RectTransform)gNext.transform, 0.62f, 0.06f, 0.94f, 0.22f);

            var modal = dim.gameObject.AddComponent<ArenaModal>();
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

        /// <summary>Tran DAU TRUONG toan man hinh: san dau, 2 Tuong, thanh mau, chu bay, ket qua.</summary>
        static GameObject BuildArenaBattleModal(SpriteSet s, ArtConfig art)
        {
            Image dim = MakeModalRoot("ArenaBattleModal");
            Image block = MakeImage(dim.transform, "Block", null, new Color(0.04f, 0.03f, 0.06f, 1f), Image.Type.Simple, true);
            Stretch(block.rectTransform);

            RectTransform stage = MakeNode("Stage", dim.transform);
            Stretch(stage);
            Image bg = MakeImage(stage, "Background", s.ArenaBg, Color.white, Image.Type.Simple, true);
            Stretch(bg.rectTransform, -30f);

            var heroRect = new Object[2];
            var heroImage = new Object[2];
            for (int i = 0; i < 2; i++)
            {
                Image h = MakeImage(stage, i == 0 ? "HeroMe" : "HeroFoe", s.Heroes[0], Color.white);
                RectTransform rt = h.rectTransform;
                rt.pivot = new Vector2(0.5f, 0f);
                rt.sizeDelta = new Vector2(250f, 275f);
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
                Image pnl = MakeImage(dim.transform, left ? "MePanel" : "FoePanel", s.Panel, new Color(0.09f, 0.11f, 0.16f, 0.72f), Image.Type.Sliced);
                if (left) Anchor(pnl.rectTransform, 0.02f, 0.835f, 0.45f, 0.985f); else Anchor(pnl.rectTransform, 0.55f, 0.835f, 0.98f, 0.985f);
                Image avBg = MakeImage(pnl.transform, "AvatarBg", s.ParchmentCard, Color.white, Image.Type.Sliced);
                if (left) Anchor(avBg.rectTransform, 0.012f, 0.08f, 0.135f, 0.92f); else Anchor(avBg.rectTransform, 0.865f, 0.08f, 0.988f, 0.92f);
                Image av = MakeImage(avBg.transform, "Avatar", s.HeroAvatars[0], Color.white);
                Stretch(av.rectTransform, 5f);
                av.preserveAspect = true;
                Text nm = MakeText(pnl.transform, "Name", "", 26, Color.white, left ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight, true, true, true);
                nm.fontStyle = FontStyle.Bold;
                if (left) Anchor(nm.rectTransform, 0.15f, 0.64f, 0.99f, 0.97f); else Anchor(nm.rectTransform, 0.01f, 0.64f, 0.85f, 0.97f);
                RectTransform fill; Text lbl;
                RectTransform bar = MakeBar(s.Panel, pnl.transform, "HpBar", left ? new Color(0.22f, 0.8f, 0.3f, 1f) : new Color(0.92f, 0.28f, 0.26f, 1f), 17, out fill, out lbl);
                if (left) Anchor(bar, 0.15f, 0.34f, 0.99f, 0.62f); else Anchor(bar, 0.01f, 0.34f, 0.85f, 0.62f);
                RectTransform sFill; Text sLbl;
                RectTransform sBar = MakeBar(s.Panel, pnl.transform, "SkillBar", new Color(0.98f, 0.76f, 0.16f, 1f), 14, out sFill, out sLbl);
                if (left) Anchor(sBar, 0.15f, 0.07f, 0.70f, 0.30f); else Anchor(sBar, 0.30f, 0.07f, 0.85f, 0.30f);
                hpFill[i] = fill; hpText[i] = lbl; nameText[i] = nm; avatar[i] = av;
                skillFill[i] = sFill; skillText[i] = sLbl;
            }
            Text vs = MakeText(dim.transform, "VS", "VS", 64, new Color(1f, 0.86f, 0.3f, 1f), TextAnchor.MiddleCenter, true, false, true);
            vs.fontStyle = FontStyle.Bold;
            Anchor(vs.rectTransform, 0.46f, 0.88f, 0.54f, 0.985f);

            Text banner = MakeText(dim.transform, "Banner", "SẴN SÀNG!", 84, new Color(1f, 0.9f, 0.3f, 1f), TextAnchor.MiddleCenter, true, false, true);
            banner.fontStyle = FontStyle.Bold;
            Anchor(banner.rectTransform, 0.10f, 0.66f, 0.90f, 0.80f);

            Text speedLbl;
            Button speed = MakeButton(dim.transform, "Speed", "TỐC ĐỘ x1", RoyalPurple, 24, out speedLbl);
            Anchor((RectTransform)speed.transform, 0.83f, 0.03f, 0.98f, 0.10f);

            // ---- Ket qua ----
            Image resRoot = MakeImage(dim.transform, "Result", null, new Color(0f, 0f, 0f, 0.72f), Image.Type.Simple, true);
            Stretch(resRoot.rectTransform);
            Image card = MakeImage(resRoot.transform, "Card", s.WoodFrame, Color.white, Image.Type.Sliced, true);
            Place(card.rectTransform, 0.5f, 0.5f, 820f, 640f);
            Text rTitle = MakeText(card.transform, "Title", "CHIẾN THẮNG!", 76, new Color(1f, 0.88f, 0.25f, 1f), TextAnchor.MiddleCenter, true, true, true);
            rTitle.fontStyle = FontStyle.Bold;
            Anchor(rTitle.rectTransform, 0.05f, 0.74f, 0.95f, 0.95f);
            Text rl1 = MakeText(card.transform, "Line1", "", 38, Color.white, TextAnchor.MiddleCenter, true, true, true);
            Anchor(rl1.rectTransform, 0.05f, 0.58f, 0.95f, 0.72f);
            Text rl2 = MakeText(card.transform, "Line2", "", 38, new Color(0.5f, 0.85f, 1f, 1f), TextAnchor.MiddleCenter, true, true, true);
            Anchor(rl2.rectTransform, 0.05f, 0.44f, 0.95f, 0.58f);
            Text rl3 = MakeText(card.transform, "Line3", "", 34, new Color(0.84f, 0.6f, 1f, 1f), TextAnchor.MiddleCenter, true, true, true);
            Anchor(rl3.rectTransform, 0.05f, 0.30f, 0.95f, 0.44f);
            Text rRank = MakeText(card.transform, "Rank", "", 26, SubInk, TextAnchor.MiddleCenter, false, true, false);
            Anchor(rRank.rectTransform, 0.05f, 0.20f, 0.95f, 0.29f);
            Text claimLbl;
            Button claim = MakeButton(card.transform, "Claim", "NHậN THƯỞNG", Green, 34, out claimLbl);
            Anchor((RectTransform)claim.transform, 0.28f, 0.05f, 0.72f, 0.18f);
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
            SetObject(modal, "resultLine1", rl1);
            SetObject(modal, "resultLine2", rl2);
            SetObject(modal, "resultLine3", rl3);
            SetObject(modal, "resultRank", rRank);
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

            // O nhap Ten nguoi choi (mau xanh duong bo mem giong anh mau!)
            Image nameBg = MakeImage(panel.transform, "NameInput", s.BevelButton, RoyalBlue, Image.Type.Sliced, true);
            Anchor(nameBg.rectTransform, 0.06f, 0.640f, 0.50f, 0.720f);
            Text namePlaceholder = MakeText(nameBg.transform, "Placeholder", "NHẬP TÊN...", 22, new Color(1f, 1f, 1f, 0.55f), TextAnchor.MiddleCenter, false, false, true);
            Stretch(namePlaceholder.rectTransform, 8f);
            Text nameText = MakeText(nameBg.transform, "Text", "CHỈ HUY", 24, Color.white, TextAnchor.MiddleCenter, false, false, true);
            nameText.fontStyle = FontStyle.Bold;
            Stretch(nameText.rectTransform, 8f);
            InputField nameInput = nameBg.gameObject.AddComponent<InputField>();
            nameInput.targetGraphic = nameBg;
            nameInput.textComponent = nameText;
            nameInput.placeholder = namePlaceholder;
            nameInput.characterLimit = 16;

            Text rankLabel = MakeText(panel.transform, "RankLbl", "HẠNG", 18, SubInk, TextAnchor.MiddleLeft, false, false, true);
            Anchor(rankLabel.rectTransform, 0.07f, 0.565f, 0.30f, 0.615f);
            Text rankVal = MakeText(panel.transform, "RankVal", "ĐỒNG", 20, new Color(1f, 0.86f, 0.34f, 1f), TextAnchor.MiddleRight, false, false, true);
            rankVal.fontStyle = FontStyle.Bold;
            Anchor(rankVal.rectTransform, 0.30f, 0.565f, 0.49f, 0.615f);

            Text heroesLabel = MakeText(panel.transform, "HeroesLbl", "TƯỚNG SỞ HỮU", 18, SubInk, TextAnchor.MiddleLeft, false, false, true);
            Anchor(heroesLabel.rectTransform, 0.07f, 0.512f, 0.34f, 0.562f);
            Text heroesVal = MakeText(panel.transform, "HeroesVal", "1/4", 20, Color.white, TextAnchor.MiddleRight, false, false, true);
            heroesVal.fontStyle = FontStyle.Bold;
            Anchor(heroesVal.rectTransform, 0.34f, 0.512f, 0.49f, 0.562f);

            // ---- COT PHAI: CLOUD SAVE & LOAD + Thoi gian luu gan nhat ----
            Image cloudCard = MakeImage(panel.transform, "CloudBox", s.DarkWoodInset, Color.white, Image.Type.Sliced);
            Anchor(cloudCard.rectTransform, 0.54f, 0.510f, 0.94f, 0.870f);

            Text cloudTitle = MakeText(cloudCard.transform, "CloudTitle", "LƯU & TẢI ĐÁM MÂY", 22, Color.white, TextAnchor.MiddleCenter, false, true, true);
            cloudTitle.fontStyle = FontStyle.Bold;
            Anchor(cloudTitle.rectTransform, 0.06f, 0.72f, 0.94f, 0.94f);

            Text saveLbl;
            Button saveBtn = MakeButton(cloudCard.transform, "SaveBtn", "LƯU", Green, 24, out saveLbl);
            Anchor((RectTransform)saveBtn.transform, 0.06f, 0.34f, 0.48f, 0.68f);

            Text loadLbl;
            Button loadBtn = MakeButton(cloudCard.transform, "LoadBtn", "TẢI", Orange, 24, out loadLbl);
            Anchor((RectTransform)loadBtn.transform, 0.52f, 0.34f, 0.94f, 0.68f);

            Text lastSave = MakeText(cloudCard.transform, "LastSave", "LẦN LƯU CUỐI: Chưa có", 17, SubInk, TextAnchor.MiddleCenter, false, true, false);
            Anchor(lastSave.rectTransform, 0.04f, 0.06f, 0.96f, 0.30f);

            // ---- 6 THE THONG SO TAI KHOAN (2 COT x 3 HANG, giong bo cuc anh mau!) ----
            Text diaVal = MakeProfileStatRow(s, panel.transform, "StatDiamonds", s.Gem, "KIM CƯƠNG", "50", 0.06f, 0.395f, 0.485f, 0.470f);
            Text pgemVal = MakeProfileStatRow(s, panel.transform, "StatPurpleGems", s.IconPurpleGem, "GEM TÍM", "10", 0.515f, 0.395f, 0.94f, 0.470f);

            Text goldVal = MakeProfileStatRow(s, panel.transform, "StatGold", s.Coin, "VÀNG", "0", 0.06f, 0.295f, 0.485f, 0.370f);
            Text mapVal = MakeProfileStatRow(s, panel.transform, "StatMaps", s.IconCrown, "MÀN", "1/5", 0.515f, 0.295f, 0.94f, 0.370f);

            Text progVal = MakeProfileStatRow(s, panel.transform, "StatProgress", s.IconUpdate, "TIẾN ĐỘ", "MÀN 1", 0.06f, 0.195f, 0.485f, 0.270f);
            Text bossVal = MakeProfileStatRow(s, panel.transform, "StatBosses", s.IconSkull, "TRÙM", "0/5", 0.515f, 0.195f, 0.94f, 0.270f);

            // ---- CHAN TRANG: ID TAI KHOAN & PHIEN BAN ----
            Text idVer = MakeText(panel.transform, "IdVersion", "ID: PLR_0000000000\nv1.0.52  (GHÉP THÁP TỰ ĐỘNG)", 17, SubInk, TextAnchor.MiddleLeft, false, true, false);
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
            Image row = MakeImage(parent, name, s.ParchmentCard, Color.white, Image.Type.Sliced);
            Anchor(row.rectTransform, x0, y0, x1, y1);

            Image ico = MakeImage(row.transform, "Icon", icon, Color.white);
            Anchor(ico.rectTransform, -0.02f, -0.10f, 0.16f, 1.10f);
            ico.preserveAspect = true;

            Text lbl = MakeText(row.transform, "Label", label, 16, SubInk, TextAnchor.MiddleLeft, false, true, true);
            Anchor(lbl.rectTransform, 0.18f, 0.08f, 0.50f, 0.92f);

            Text valTxt = MakeText(row.transform, "Value", val, 22, Color.white, TextAnchor.MiddleRight, false, true, true);
            valTxt.fontStyle = FontStyle.Bold;
            Anchor(valTxt.rectTransform, 0.48f, 0.08f, 0.94f, 0.92f);
            return valTxt;
        }

        static GameObject BuildStoryModal(SpriteSet s)
        {
            Image dim = MakeModalRoot("StoryModal");
            Stretch(dim.rectTransform);

            Image panel = MakeImage(dim.transform, "Panel", s.Panel, Cream, Image.Type.Sliced, true);
            Place(panel.rectTransform, 0.5f, 0.5f, 1180f, 740f);

            Image headerBg = MakeImage(panel.transform, "HeaderBg", s.Panel, new Color(0.18f, 0.24f, 0.40f, 1f), Image.Type.Sliced);
            Anchor(headerBg.rectTransform, 0.04f, 0.84f, 0.96f, 0.965f);
            Text header = MakeText(headerBg.transform, "Header", "CHƯƠNG 1", 36, new Color(1f, 0.88f, 0.35f, 1f), TextAnchor.MiddleCenter, false);
            Stretch(header.rectTransform, 10f);
            header.fontStyle = FontStyle.Bold;

            Image portrait = MakeImage(panel.transform, "Portrait", s.Hero, Color.white);
            Place(portrait.rectTransform, 0.18f, 0.60f, 180f, 200f);

            Text speaker = MakeText(panel.transform, "Speaker", "CHỈ HUY ALDRIC", 34, new Color(0.18f, 0.36f, 0.74f, 1f), TextAnchor.MiddleLeft, false, false);
            Anchor(speaker.rectTransform, 0.34f, 0.72f, 0.95f, 0.82f);
            speaker.fontStyle = FontStyle.Bold;

            Image dlgBox = MakeImage(panel.transform, "DialogueBox", s.Panel, new Color(0.94f, 0.90f, 0.80f, 1f), Image.Type.Sliced);
            Anchor(dlgBox.rectTransform, 0.34f, 0.37f, 0.95f, 0.71f);
            Text body = MakeText(dlgBox.transform, "Body", string.Empty, 30, Ink, TextAnchor.MiddleLeft, false, false);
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
            cam.backgroundColor = new Color(0.46f, 0.76f, 0.36f, 1f);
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
