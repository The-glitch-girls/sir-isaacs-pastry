using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace SirIsaac.Tests
{
    public class SaveLoadTests
    {
        TestEnv env;

        [SetUp] public void SetUp() => env = new TestEnv();
        [TearDown] public void TearDown() => env.Dispose();

        [Test]
        public void ProgressSurvivesARestart()
        {
            env.Days.currentDayIdx = 1;
            env.Days.unlockedDays = 2;
            env.Days.CompleteCurrentDay(420);
            env.Days.AddCoins(75);
            env.Days.upgradeLevels["paciencia"] = 2;
            env.Days.SaveProgress();

            var restarted = env.Restart();
            Assert.AreEqual(3, restarted.unlockedDays);
            Assert.AreEqual(420, restarted.GetBestScore(1));
            Assert.AreEqual(75, restarted.coins);
            Assert.AreEqual(2, restarted.UpgradeLevel("paciencia"));
        }

        [Test]
        public void SavesGoToTheRedirectedFolder()
        {
            env.Days.SaveProgress();
            Assert.IsTrue(File.Exists(Path.Combine(env.SaveDir, "progress.json")));
        }

        [Test]
        public void ACorruptSaveStartsFresh()
        {
            File.WriteAllText(Path.Combine(env.SaveDir, "progress.json"), "{ not json");
            LogAssert.Expect(LogType.Warning, new Regex("progress.json"));
            var restarted = env.Restart();
            Assert.AreEqual(1, restarted.unlockedDays);
            Assert.AreEqual(0, restarted.coins);
        }

        [Test]
        public void SavedUnlocksAreClampedToTheDayCount()
        {
            File.WriteAllText(Path.Combine(env.SaveDir, "progress.json"),
                "{\"progress\":{\"unlocked_days\":40,\"best_scores\":{},\"coins\":0,\"upgrades\":{}}}");
            var restarted = env.Restart();
            Assert.AreEqual(6, restarted.unlockedDays);
        }
    }
}
