using NUnit.Framework;
using SirIsaac.Game;

namespace SirIsaac.Tests
{
    public class ScoreTests
    {
        [Test]
        public void NoServedCustomersScoresZero()
        {
            Assert.AreEqual(0, FinalScreen.CalculateScore(0, 120f, 4));
        }

        [Test]
        public void ScoreCountsSecondsLeftAndLives()
        {
            Assert.AreEqual(1200 + 300, FinalScreen.CalculateScore(3, 120f, 3));
        }

        [Test]
        public void SecondsLeftAreRounded()
        {
            Assert.AreEqual(1210, FinalScreen.CalculateScore(1, 120.6f, 0));
        }
    }
}
