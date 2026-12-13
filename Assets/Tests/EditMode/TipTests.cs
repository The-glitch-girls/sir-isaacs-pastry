using NUnit.Framework;

namespace SirIsaac.Tests
{
    public class TipTests
    {
        TestEnv env;

        [SetUp] public void SetUp() => env = new TestEnv();
        [TearDown] public void TearDown() => env.Dispose();

        [Test]
        public void SlowServiceEarnsTheDayTip()
        {
            env.Days.currentDayIdx = 0;
            var tip = env.Days.EarnTip(30f, 1);
            Assert.AreEqual(10, tip.amount);
            Assert.IsFalse(tip.fast);
        }

        [Test]
        public void FastServiceAddsHalfAsBonus()
        {
            env.Days.currentDayIdx = 0;
            var tip = env.Days.EarnTip(5f, 1);
            Assert.AreEqual(15, tip.amount);
            Assert.IsTrue(tip.fast);
        }

        [Test]
        public void DoubleOrdersPayPerPortion()
        {
            env.Days.currentDayIdx = 3;
            Assert.AreEqual(32, env.Days.EarnTip(30f, 2).amount);
        }

        [Test]
        public void TipsAddUpForTodayAndTheWallet()
        {
            env.Days.currentDayIdx = 0;
            env.Days.EarnTip(30f, 1);
            env.Days.EarnTip(30f, 1);
            Assert.AreEqual(20, env.Days.tipsToday);
            Assert.AreEqual(20, env.Days.coins);
        }
    }
}
