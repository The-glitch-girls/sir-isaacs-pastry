using System.Linq;
using NUnit.Framework;
using SirIsaac.Core;
using SirIsaac.Game;

namespace SirIsaac.Tests
{
    public class GravityModeTests
    {
        TestEnv env;

        [SetUp] public void SetUp() => env = new TestEnv();
        [TearDown] public void TearDown() => env.Dispose();

        [Test]
        public void EveryDayUsesAKnownMovement()
        {
            for (int i = 0; i < env.Days.DayCount; i++)
            {
                string movement = env.Days.GetDay(i).Str("movement");
                Assert.IsTrue(movement == GameConfig.MixMovement || GameConfig.Movements.Contains(movement),
                    "day " + (i + 1) + " uses " + movement);
            }
        }

        [Test]
        public void MixDaysOnlyListKnownMovements()
        {
            for (int i = 0; i < env.Days.DayCount; i++)
            {
                var day = env.Days.GetDay(i);
                if (day.Str("movement") != GameConfig.MixMovement) continue;
                var options = day.StrList("movements");
                Assert.IsNotEmpty(options, "day " + (i + 1));
                foreach (var m in options) CollectionAssert.Contains(GameConfig.Movements, m);
            }
        }

        [TestCase(0, "conveyor")]
        [TestCase(1, "reverse")]
        [TestCase(2, "wind")]
        [TestCase(3, "rain")]
        [TestCase(4, "float")]
        public void FixedDaysAlwaysPickTheirMovement(int day, string expected)
        {
            env.Days.currentDayIdx = day;
            for (int i = 0; i < 10; i++) Assert.AreEqual(expected, env.Days.PickMovement());
        }

        [Test]
        public void MixDayPicksFromItsList()
        {
            env.Days.currentDayIdx = 5;
            var options = env.Days.GetDay().StrList("movements");
            for (int i = 0; i < 50; i++) CollectionAssert.Contains(options, env.Days.PickMovement());
        }
    }
}
