using UnityEditor;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// Tu dong chay MergeBossBuilder.BuildAll() mot lan sau khi Unity bien dich xong neu chua co scene
    /// hoac asset da cu (MergeBossBuilder.BuildVersion doi). Asset moi nhat roi thi khong lam gi.
    /// </summary>
    [InitializeOnLoad]
    public static class MergeBossAutoBuild
    {
        static MergeBossAutoBuild()
        {
            EditorApplication.update += Poll;
        }

        static void Poll()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            if (EditorApplication.isPlayingOrWillChangePlaymode) return; // cho thoat Play Mode roi moi build
            EditorApplication.update -= Poll;

            if (MergeBossBuilder.IsUpToDate()) return;

            Debug.Log("[MergeBoss] Asset chua co hoac da cu -> tu dong build (sprite + prefab + scene)...");
            try
            {
                MergeBossBuilder.BuildAll();
            }
            catch (System.Exception e)
            {
                Debug.LogError("[MergeBoss] Build that bai: " + e);
            }
        }
    }
}
