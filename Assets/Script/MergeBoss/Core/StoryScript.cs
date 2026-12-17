using System;

namespace MergeBoss.Core
{
    /// <summary>
    /// Khu vuc man hinh duoc khoet sang (Spotlight) khi Sir Aldric dang huong dan.
    /// </summary>
    public enum GuideFocusTarget
    {
        None = 0,
        HeroPortrait = 1,
        SkillButtons = 2,
        UpdateButton = 3,
        HeroButton = 4,
        ShopButton = 5,
        SpawnMergeBar = 6,
        MapCenter = 7,
    }

    /// <summary>
    /// Du lieu cot truyen cho Man hinh Loading chuyen Map (Map 1..5).
    /// </summary>
    public sealed class MapStoryInfo
    {
        public readonly int MapId;
        public readonly string ChapterTag;
        public readonly string MapTitle;
        public readonly HeroId Narrator;
        public readonly string StoryBody;
        public readonly string TacticalTip;

        public MapStoryInfo(int mapId, string chapterTag, string mapTitle, HeroId narrator, string storyBody, string tacticalTip)
        {
            MapId = mapId;
            ChapterTag = chapterTag;
            MapTitle = mapTitle;
            Narrator = narrator;
            StoryBody = storyBody;
            TacticalTip = tacticalTip;
        }
    }

    /// <summary>
    /// Mot cau hoi thoai cua Sir Aldric dan dat nguoi choi (an bat ky dau de tiep tuc, khong dung nut NEXT).
    /// </summary>
    public sealed class DialogueLine
    {
        public readonly HeroId Speaker;
        public readonly string SpeakerTitle;
        public readonly string Text;
        public readonly GuideFocusTarget Focus;

        public DialogueLine(string text, GuideFocusTarget focus = GuideFocusTarget.None)
        {
            Speaker = HeroId.Aldric;
            SpeakerTitle = StoryScript.CommanderTitle;
            Text = text;
            Focus = focus;
        }
    }

    /// <summary>
    /// Toan bo kich ban cot truyen "THE SHATTERED CROWN" & loi thoai dan dat cua Sir Aldric (100% dung Avatar Hiep Si).
    /// </summary>
    public static class StoryScript
    {
        public const string CommanderTitle = "SIR ALDRIC  •  ROYAL COMMANDER";

        private static readonly MapStoryInfo[] MapStories =
        {
            new MapStoryInfo(
                1,
                "CHAPTER I  •  MAP 1",
                "GREEN MEADOW",
                HeroId.Aldric,
                "Goblin warbands have crossed the Emerald River! Hold the stone bridge and defend Eldoria's southern gate before the Shattered Crown falls into darkness.",
                "TIP: Drag two same-level Towers together to MERGE them stronger. You have 3 Castle Lives!"
            ),
            new MapStoryInfo(
                2,
                "CHAPTER II  •  MAP 2",
                "GOLDEN STEPPE",
                HeroId.Aldric,
                "The enemy horde retreats across the sun-baked canyon roads, rallying beneath the Iron Juggernaut. Ancient Solar Runes still pulse beneath these golden sands.",
                "TIP: Move your strongest Tower onto the glowing SOLAR TILE for 1.5x Attack Speed!"
            ),
            new MapStoryInfo(
                3,
                "CHAPTER III  •  MAP 3",
                "FROZEN VALLEY",
                HeroId.Aldric,
                "Bitter blizzards howl through the mountain pass as the Frost Yeti marches south. Freezing winds will encase your towers in solid ice.",
                "TIP: Tap frozen Towers to shatter the ice early and unleash a +30% Speed thaw boost!"
            ),
            new MapStoryInfo(
                4,
                "CHAPTER IV  •  MAP 4",
                "SHADOW FOREST",
                HeroId.Aldric,
                "Beneath the twisted violet canopy, Shadow Stalkers and Brood Spiders strike from twin ambush nests. Only razor-sharp Runes and fearless Heroes survive here.",
                "TIP: Open Chests in SHOP and equip or MERGE Runes inside HERO to crush armored waves!"
            ),
            new MapStoryInfo(
                5,
                "CHAPTER V  •  FINAL MAP",
                "VOLCANO LAVA",
                HeroId.Aldric,
                "At last — the Obsidian Caldera! Beyond the twin magma gates waits the Volcano Overlord who shattered the Sun Crown. End his reign and seal the Rift!",
                "TIP: Rapid fire builds HEAT! Tap smoking Towers to splash cooling water before they overheat."
            ),
        };

        public static MapStoryInfo GetMapStory(int mapId)
        {
            int idx = Math.Max(0, Math.Min(MapStories.Length - 1, mapId - 1));
            return MapStories[idx];
        }

        public static string SpeakerDisplayName(HeroId hero)
        {
            return CommanderTitle;
        }

        /// <summary>Loi thoai dan dat khi bat dau tung Map (Sir Aldric lam dai dien tu dau den cuoi + Spotlight tung nut).</summary>
        public static DialogueLine[] GetMapIntroDialogue(int mapId)
        {
            switch (mapId)
            {
                case 1:
                    return new[]
                    {
                        new DialogueLine(
                            "Commander! Goblins are marching on Green Meadow! Towers auto-spawn on open pads across the battlefield — drag two matching Towers together to MERGE them!",
                            GuideFocusTarget.MapCenter
                        ),
                        new DialogueLine(
                            "Watch the AUTO SPAWN & AUTO MERGE bars below! When the bar fills, a new Tower appears automatically on the field.",
                            GuideFocusTarget.SpawnMergeBar
                        ),
                        new DialogueLine(
                            "Tap my square Hero Portrait at the bottom-left, then tap any road to move me into battle and collect sparkling Gems dropped along the paths!",
                            GuideFocusTarget.HeroPortrait
                        ),
                        new DialogueLine(
                            "Once your Active Skill is unlocked, tap SKILL and aim on the map — or toggle AUTO so I unleash it automatically when charged!",
                            GuideFocusTarget.SkillButtons
                        ),
                        new DialogueLine(
                            "Tap UPDATE at the top-right whenever you earn Gold to speed up Spawning, boost Tower Damage, and unlock Auto-Merge!",
                            GuideFocusTarget.UpdateButton
                        ),
                        new DialogueLine(
                            "Visit HERO to level up Skills, socket Runes, and switch between all 4 Champions — and check SHOP for Chests & Relics! Our gate holds 3 Lives. Defend Eldoria!",
                            GuideFocusTarget.HeroButton
                        ),
                    };

                case 2:
                    return new[]
                    {
                        new DialogueLine(
                            "We've crossed into the Golden Steppe! Seven tower slots are open here — guard all three canyon roads before fast raiders slip past.",
                            GuideFocusTarget.MapCenter
                        ),
                        new DialogueLine(
                            "Watch for the glowing SOLAR TILE shifting across the map! Drag your strongest Tower onto it to boost Attack Speed, and upgrade it in UPDATE.",
                            GuideFocusTarget.UpdateButton
                        ),
                    };

                case 3:
                    return new[]
                    {
                        new DialogueLine(
                            "The Frozen Valley chills even arcane fire! Freezing gusts will trap our towers in solid ice and slow their shots.",
                            GuideFocusTarget.MapCenter
                        ),
                        new DialogueLine(
                            "Tap any frozen Tower to shatter the ice early — it shakes off the chill and surges with +30% Attack Speed!",
                            GuideFocusTarget.None
                        ),
                    };

                case 4:
                    return new[]
                    {
                        new DialogueLine(
                            "Shadow Forest lies ahead! Spiders and dark raiders pour out of twin ambush nests under the violet canopy.",
                            GuideFocusTarget.MapCenter
                        ),
                        new DialogueLine(
                            "Open Chests in SHOP and socket or MERGE Runes inside HERO — you'll need every edge to pierce these armored waves!",
                            GuideFocusTarget.ShopButton
                        ),
                    };

                default:
                    return new[]
                    {
                        new DialogueLine(
                            "The Obsidian Caldera! All ten tower slots are unlocked for our final stand against the Volcano Overlord.",
                            GuideFocusTarget.MapCenter
                        ),
                        new DialogueLine(
                            "Intense magma heat causes rapid-firing Towers to overheat! Tap smoking Towers to splash cooling water and keep our barrage roaring!",
                            GuideFocusTarget.None
                        ),
                    };
            }
        }

        /// <summary>Loi canh bao khi Boss Wave 10 xuat hien tren tung Ban Do.</summary>
        public static DialogueLine[] GetBossWarningDialogue(int mapId)
        {
            switch (mapId)
            {
                case 1:
                    return new[]
                    {
                        new DialogueLine(
                            "BOSS INCOMING! The Goblin Warlord leads Wave 10! Aim your Active Skill right on him — don't let him reach the gate!",
                            GuideFocusTarget.SkillButtons
                        ),
                    };
                case 2:
                    return new[]
                    {
                        new DialogueLine(
                            "Look to the ridge — the Steppe Iron Juggernaut is charging! Keep your strongest Tower on the Solar Tile and focus fire!",
                            GuideFocusTarget.MapCenter
                        ),
                    };
                case 3:
                    return new[]
                    {
                        new DialogueLine(
                            "The Ancient Frost Yeti smashes through the blizzard! Keep your towers thawed and drop everything you have on him!",
                            GuideFocusTarget.MapCenter
                        ),
                    };
                case 4:
                    return new[]
                    {
                        new DialogueLine(
                            "The Dread Brood Queen crawls out of the shadows! Watch your Hero's HP and strike with full fury!",
                            GuideFocusTarget.MapCenter
                        ),
                    };
                default:
                    return new[]
                    {
                        new DialogueLine(
                            "THE VOLCANO OVERLORD RISES! For Eldoria and the Shattered Crown — bring him down and seal the Rift forever!",
                            GuideFocusTarget.MapCenter
                        ),
                    };
            }
        }

        /// <summary>Huong dan lan dau mo bang UPDATE.</summary>
        public static DialogueLine[] GetUpdateGuideDialogue()
        {
            return new[]
            {
                new DialogueLine(
                    "Welcome to UPGRADES! Spend Gold earned from monsters to speed up Auto-Spawn, increase Tower Damage, unlock Auto-Merge, and boost each Map's special power!",
                    GuideFocusTarget.None
                ),
            };
        }

        /// <summary>Huong dan lan dau mo popup HERO (Skills, Runes, Skins, Stats).</summary>
        public static DialogueLine[] GetHeroPopupGuideDialogue()
        {
            return new[]
            {
                new DialogueLine(
                    "Welcome to the HERO HALL! Choose between 4 Champions on the left, level them up with Purple Gems to earn Skill Points, and customize them across 4 tabs below.",
                    GuideFocusTarget.None
                ),
                new DialogueLine(
                    "In SKILLS, unlock Active & Passive abilities. In RUNES, tap any Rune in your bag to equip it, enhance its level, or MERGE two identical Runes into a higher star tier!",
                    GuideFocusTarget.None
                ),
            };
        }

        /// <summary>Huong dan lan dau mo popup SHOP (Chests, Relics, Supplies, Deals).</summary>
        public static DialogueLine[] GetShopPopupGuideDialogue()
        {
            return new[]
            {
                new DialogueLine(
                    "Welcome to the ROYAL SHOP! Open CHESTS for Runes, Diamonds, and Purple Gems — or visit RELICS to permanently empower every Tower class across all 5 Maps!",
                    GuideFocusTarget.None
                ),
            };
        }
    }
}
