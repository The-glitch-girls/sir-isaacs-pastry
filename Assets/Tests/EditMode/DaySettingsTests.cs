using NUnit.Framework;
using SirIsaac.Game;

namespace SirIsaac.Tests
{
    public class DaySettingsTests
    {
        TestEnv env;

        [SetUp] public void SetUp() => env = new TestEnv();
        [TearDown] public void TearDown() => env.Dispose();

        [Test]
        public void AppliesLivesTimeAndPoolOfTheDay()
        {
            env.Days.currentDayIdx = 4;
            env.Days.ApplyDaySettings();
            Assert.AreEqual(3, env.Global.lives);
            Assert.AreEqual(4, env.Global.maxLives);
            Assert.AreEqual(300f, env.Global.timeLeft);
            Assert.AreEqual(15, env.Global.ingredientsArraySize);
        }

        [Test]
        public void ExtraLifeUpgradeRaisesLivesAndMaximum()
        {
            env.Days.upgradeLevels["vida_extra"] = 1;
            env.Days.currentDayIdx = 0;
            env.Days.ApplyDaySettings();
            Assert.AreEqual(5, env.Global.lives);
            Assert.AreEqual(5, env.Global.maxLives);
        }

        [Test]
        public void ApplyingADayResetsTodaysTips()
        {
            env.Days.tipsToday = 30;
            env.Days.ApplyDaySettings();
            Assert.AreEqual(0, env.Days.tipsToday);
        }
    }
}
