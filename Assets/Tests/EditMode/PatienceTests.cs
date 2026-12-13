using NUnit.Framework;

namespace SirIsaac.Tests
{
    public class PatienceTests
    {
        TestEnv env;

        [SetUp] public void SetUp() => env = new TestEnv();
        [TearDown] public void TearDown() => env.Dispose();

        [Test]
        public void FirstDayCustomersWaitForever()
        {
            env.Days.currentDayIdx = 0;
            Assert.AreEqual(0f, env.Days.GetPatience("adan"));
        }

        [Test]
        public void PatienceComesFromTheDay()
        {
            env.Days.currentDayIdx = 1;
            Assert.AreEqual(45f, env.Days.GetPatience("adan"), 1e-4f);
        }

        [Test]
        public void TeaUpgradeMakesCustomersMorePatient()
        {
            env.Days.currentDayIdx = 1;
            env.Days.upgradeLevels["paciencia"] = 1;
            Assert.AreEqual(54f, env.Days.GetPatience("adan"), 1e-3f);
        }

        [Test]
        public void CharacterQuirksOnlyApplyOnRuleDays()
        {
            env.Days.currentDayIdx = 1;
            Assert.AreEqual(45f, env.Days.GetPatience("grimhilde"), 1e-4f);
            env.Days.currentDayIdx = 2;
            Assert.AreEqual(42f * 0.65f, env.Days.GetPatience("grimhilde"), 1e-3f);
            Assert.AreEqual(42f * 1.5f, env.Days.GetPatience("renemagritte"), 1e-3f);
        }

        [Test]
        public void RuleTextsListEveryQuirkOnRuleDays()
        {
            env.Days.currentDayIdx = 0;
            Assert.IsEmpty(env.Days.GetRuleTexts());
            env.Days.currentDayIdx = 2;
            Assert.AreEqual(env.Days.characterRules.Count, env.Days.GetRuleTexts().Count);
        }
    }
}
