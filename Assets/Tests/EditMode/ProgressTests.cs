using NUnit.Framework;

namespace SirIsaac.Tests
{
    public class ProgressTests
    {
        TestEnv env;

        [SetUp] public void SetUp() => env = new TestEnv();
        [TearDown] public void TearDown() => env.Dispose();

        [Test]
        public void OnlyTheFirstDayStartsUnlocked()
        {
            Assert.IsTrue(env.Days.IsUnlocked(0));
            Assert.IsFalse(env.Days.IsUnlocked(1));
        }

        [Test]
        public void CompletingADayUnlocksTheNextOne()
        {
            env.Days.currentDayIdx = 0;
            env.Days.CompleteCurrentDay(500);
            Assert.IsTrue(env.Days.IsUnlocked(1));
            Assert.IsTrue(env.Days.IsCompleted(0));
            Assert.IsFalse(env.Days.IsCompleted(1));
        }

        [Test]
        public void BestScoreKeepsTheHighest()
        {
            env.Days.currentDayIdx = 0;
            env.Days.CompleteCurrentDay(700);
            env.Days.CompleteCurrentDay(300);
            Assert.AreEqual(700, env.Days.GetBestScore(0));
        }

        [Test]
        public void ReplayingAnOldDayDoesNotLockLaterDays()
        {
            env.Days.unlockedDays = 4;
            env.Days.currentDayIdx = 0;
            env.Days.CompleteCurrentDay(100);
            Assert.AreEqual(4, env.Days.unlockedDays);
        }

        [Test]
        public void UnlockingStopsAtTheLastDay()
        {
            env.Days.currentDayIdx = 5;
            env.Days.CompleteCurrentDay(100);
            Assert.AreEqual(6, env.Days.unlockedDays);
        }
    }
}
