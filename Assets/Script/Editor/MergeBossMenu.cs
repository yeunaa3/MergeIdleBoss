using System;
using MergeBoss.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>Menu Merge Idle Boss: choi thu, mo scene, reset save, gia lap offline de test.</summary>
    public static class MergeBossMenu
    {
        [MenuItem("Merge Idle Boss/Play Prototype")]
        static void PlayPrototype()
        {
            if (EditorApplication.isPlaying)
            {
                EditorApplication.isPlaying = false;
                return;
            }
            if (!OpenMainScene()) return;
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Merge Idle Boss/Open Main Scene")]
        static void OpenMain()
        {
            OpenMainScene();
        }

        [MenuItem("Merge Idle Boss/Reset Save")]
        static void ResetSave()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MergeBoss] Dung Play truoc khi reset (hoac bam nut RESET tren HUD).");
                return;
            }
            SaveService.Delete();
            Debug.Log("[MergeBoss] Da xoa save.");
        }

        [MenuItem("Merge Idle Boss/Fake Offline (+1 hour)")]
        static void FakeOffline()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MergeBoss] Dung Play truoc, roi bam menu nay, roi Play lai de thay popup offline.");
                return;
            }
            PlayerData data = SaveService.Load();
            if (data == null)
            {
                Debug.LogWarning("[MergeBoss] Chua co save. Choi vai giay roi dung Play truoc.");
                return;
            }
            data.LastOnlineUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 3600;
            SaveService.Save(data);
            Debug.Log("[MergeBoss] Da lui thoi diem online cuoi 1 gio. Bam Play de nhan thuong offline.");
        }

        [MenuItem("Merge Idle Boss/Preview Map 1 (Towers Tiers 1-8)")]
        static void PreviewMap1Low()
        {
            SetupMapPreview(1, 1, 1);
        }

        [MenuItem("Merge Idle Boss/Preview Map 1 (Towers Tiers 3-10)")]
        static void PreviewMap1High()
        {
            SetupMapPreview(1, 3, 1);
        }

        [MenuItem("Merge Idle Boss/Preview Map 2 (Barracks + Soldiers 1-8)")]
        static void PreviewMap2Low()
        {
            SetupMapPreview(2, 1, 1);
        }

        [MenuItem("Merge Idle Boss/Preview Map 2 (Barracks + Soldiers 3-10)")]
        static void PreviewMap2High()
        {
            SetupMapPreview(2, 3, 1);
        }

        [MenuItem("Merge Idle Boss/Preview Chapter 2 Theme (Defense)")]
        static void PreviewChapter2()
        {
            SetupMapPreview(1, 3, 2);
        }

        [MenuItem("Merge Idle Boss/Preview Chapter 3 Theme (Snow Defense)")]
        static void PreviewChapter3()
        {
            SetupMapPreview(1, 3, 3);
        }

        [MenuItem("Merge Idle Boss/Preview Chapter 4 Theme (Lava Defense)")]
        static void PreviewChapter4()
        {
            SetupMapPreview(1, 3, 4);
        }

        [MenuItem("Merge Idle Boss/Unlock Map 2 on Map 1 (Phase Cleared)")]
        static void UnlockMap2FromMap1()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MergeBoss] Dung Play truoc khi dung menu nay.");
                return;
            }
            PlayerData data = SaveService.Load() ?? PlayerData.CreateNew();
            data.CurrentMap = 1;
            data.DefenseRemainingHp = 0;
            data.HighestBossCleared = GameBalance.Map1MaxBoss;
            data.HighestMapUnlocked = 2;
            SaveService.Save(data);
            Debug.Log("[MergeBoss] Da hoan thanh tien do Map 1 va mo khoa Map 2! Bam Play -> NEXT MAP de sang Map 2.");
        }

        static void SetupMapPreview(int mapId, int startTier, int chapter)
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MergeBoss] Dung Play truoc khi dung menu nay.");
                return;
            }
            PlayerData data = SaveService.Load() ?? PlayerData.CreateNew();
            data.Chapter = Mathf.Max(1, chapter);
            data.CurrentMap = mapId;
            data.HighestMapUnlocked = Mathf.Max(data.HighestMapUnlocked, mapId);
            data.UnlockedSlots = GameBalance.TotalSlots;
            for (int i = 0; i < GameBalance.TotalSlots; i++)
                data.SlotTiers[i] = Mathf.Clamp(startTier + i, 1, GameBalance.MaxTier);
            data.HighestTierReached = Mathf.Clamp(startTier + GameBalance.TotalSlots - 1, 1, GameBalance.MaxTier);
            SaveService.Save(data);
            string kind = mapId >= 2 ? "Doanh Trai + Linh" : "Thap";
            Debug.Log("[MergeBoss] Ch." + data.Chapter + " Map " + mapId + " + 8 " + kind + " Tier " + startTier + ".." + (startTier + 7) + ". Bam Play de xem!");
        }

        static bool OpenMainScene()
        {
            if (!MergeBossBuilder.IsUpToDate())
            {
                MergeBossBuilder.BuildAll(); // chua co hoac da cu -> sinh sprite + prefab + scene (scene duoc mo san)
                return MergeBossBuilder.IsUpToDate();
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
            EditorSceneManager.OpenScene(MergeBossBuilder.ScenePath, OpenSceneMode.Single);
            return true;
        }
    }
}
