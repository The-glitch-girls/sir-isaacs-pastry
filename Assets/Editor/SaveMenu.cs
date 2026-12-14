using System.IO;
using UnityEditor;
using UnityEngine;
using SirIsaac.Core;
using SirIsaac.Game;

namespace SirIsaac.EditorTools
{
    /// <summary>Menu items to inspect and edit the player's saved progress while developing.</summary>
    public static class SaveMenu
    {
        const string ProgressFile = "progress.json";

        [MenuItem("Sir Isaac/Saves/Open Save Folder", priority = 20)]
        public static void OpenSaveFolder()
        {
            Directory.CreateDirectory(SaveStore.Root);
            EditorUtility.RevealInFinder(SaveStore.Root);
        }

        [MenuItem("Sir Isaac/Saves/Reset Progress", priority = 21)]
        public static void ResetProgress()
        {
            if (!EditorUtility.DisplayDialog("Reset progress",
                "Delete unlocked days, best scores, tips and upgrades?", "Delete", "Cancel")) return;
            string path = Path.Combine(SaveStore.Root, ProgressFile);
            if (File.Exists(path)) File.Delete(path);
            if (Application.isPlaying && DayManager.I != null)
            {
                var dm = DayManager.I;
                dm.unlockedDays = 1;
                dm.bestScores.Clear();
                dm.upgradeLevels.Clear();
                dm.coins = 0;
            }
            Debug.Log("[Saves] progress reset");
        }

        [MenuItem("Sir Isaac/Saves/Unlock All Days", priority = 22)]
        public static void UnlockAllDays()
        {
            int count = DataLoader.ReadDict("days").List("days").Count;
            if (Application.isPlaying && DayManager.I != null)
            {
                DayManager.I.unlockedDays = count;
                DayManager.I.SaveProgress();
            }
            else
            {
                var store = new SaveStore(ProgressFile);
                store.Load();
                store.SetValue("progress", "unlocked_days", count);
                store.Save();
            }
            Debug.Log("[Saves] unlocked " + count + " days");
        }

        [MenuItem("Sir Isaac/Saves/Add 500 Tips", priority = 23)]
        public static void AddTips() => DayManager.I.AddCoins(500);

        [MenuItem("Sir Isaac/Saves/Add 500 Tips", true)]
        static bool CanAddTips() => Application.isPlaying && DayManager.I != null;
    }
}
