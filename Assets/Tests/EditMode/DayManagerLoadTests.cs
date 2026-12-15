using NUnit.Framework;
using SirIsaac.Core;

namespace SirIsaac.Tests
{
    public class DayManagerLoadTests
    {
        TestEnv env;

        [SetUp] public void SetUp() => env = new TestEnv();
        [TearDown] public void TearDown() => env.Dispose();

        [Test]
        public void LoadsTheSixDaysInOrder()
        {
            Assert.AreEqual(6, env.Days.DayCount);
            for (int i = 0; i < 6; i++)
                Assert.AreEqual("day_" + (i + 1), env.Days.GetDay(i).Str("id"));
        }

        [Test]
        public void GetDayOutOfRangeIsEmpty()
        {
            Assert.IsEmpty(env.Days.GetDay(99));
        }

        [Test]
        public void GetDayWithoutIndexUsesTheCurrentDay()
        {
            env.Days.currentDayIdx = 2;
            Assert.AreEqual("day_3", env.Days.GetDay().Str("id"));
        }

        [Test]
        public void OnlyTheSixthDayIsTheLast()
        {
            env.Days.currentDayIdx = 4;
            Assert.IsFalse(env.Days.IsLastDay);
            env.Days.currentDayIdx = 5;
            Assert.IsTrue(env.Days.IsLastDay);
        }

        [Test]
        public void OnlyTheLastDayHasABoss()
        {
            for (int i = 0; i < 5; i++) Assert.IsFalse(env.Days.GetDay(i).ContainsKey("boss"), "day " + (i + 1));
            Assert.IsTrue(env.Days.GetDay(5).ContainsKey("boss"));
        }

        [Test]
        public void FullTitleNumbersTheDay()
        {
            StringAssert.StartsWith("Day 3\n", env.Days.GetFullTitle(2));
            StringAssert.DoesNotContain("\u00b7", env.Days.GetFullTitle(2));
        }
    }
}
