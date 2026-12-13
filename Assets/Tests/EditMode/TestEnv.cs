using System;
using System.IO;
using UnityEngine;
using SirIsaac.Core;
using SirIsaac.Game;

namespace SirIsaac.Tests
{
    /// <summary>
    /// Builds the managers the game logic needs (GlobalManager and DayManager)
    /// under one root, with saves redirected to a temporary folder.
    /// </summary>
    public sealed class TestEnv : IDisposable
    {
        public readonly string SaveDir;
        public readonly GameObject Root;
        public GlobalManager Global => GlobalManager.I;
        public DayManager Days => DayManager.I;

        public TestEnv()
        {
            SaveDir = Path.Combine(Path.GetTempPath(), "sir-isaac-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(SaveDir);
            SaveStore.RootOverride = SaveDir;
            Root = new GameObject("TestRoot");
            GlobalManager.Create(Root.transform);
            DayManager.Create(Root.transform);
        }

        /// <summary>A fresh DayManager that reads the same save folder, as after a restart.</summary>
        public DayManager Restart()
        {
            UnityEngine.Object.DestroyImmediate(Days.gameObject);
            return DayManager.Create(Root.transform);
        }

        public void Dispose()
        {
            UnityEngine.Object.DestroyImmediate(Root);
            SaveStore.RootOverride = null;
            Texts.Reload();
            if (Directory.Exists(SaveDir)) Directory.Delete(SaveDir, true);
        }
    }
}
