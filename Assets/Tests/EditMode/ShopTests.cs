using NUnit.Framework;

namespace SirIsaac.Tests
{
    public class ShopTests
    {
        TestEnv env;

        [SetUp] public void SetUp() => env = new TestEnv();
        [TearDown] public void TearDown() => env.Dispose();

        [Test]
        public void CostFollowsTheLevelList()
        {
            Assert.AreEqual(40, env.Days.UpgradeCost("paciencia"));
            env.Days.upgradeLevels["paciencia"] = 1;
            Assert.AreEqual(80, env.Days.UpgradeCost("paciencia"));
            env.Days.upgradeLevels["paciencia"] = 2;
            Assert.AreEqual(140, env.Days.UpgradeCost("paciencia"));
        }

        [Test]
        public void MaxedUpgradeCostsMinusOne()
        {
            env.Days.upgradeLevels["vida_extra"] = 1;
            Assert.AreEqual(-1, env.Days.UpgradeCost("vida_extra"));
        }

        [Test]
        public void UnknownUpgradeCostsMinusOne()
        {
            Assert.AreEqual(-1, env.Days.UpgradeCost("does_not_exist"));
        }

        [Test]
        public void CannotBuyWithoutEnoughTips()
        {
            env.Days.AddCoins(39);
            Assert.IsFalse(env.Days.BuyUpgrade("paciencia"));
            Assert.AreEqual(0, env.Days.UpgradeLevel("paciencia"));
            Assert.AreEqual(39, env.Days.coins);
        }

        [Test]
        public void BuyingRaisesTheLevelAndSpendsTips()
        {
            env.Days.AddCoins(100);
            Assert.IsTrue(env.Days.BuyUpgrade("paciencia"));
            Assert.AreEqual(1, env.Days.UpgradeLevel("paciencia"));
            Assert.AreEqual(60, env.Days.coins);
        }

        [Test]
        public void BuyingNotifiesTheNewBalance()
        {
            env.Days.AddCoins(100);
            int notified = -1;
            env.Days.TipsChanged += total => notified = total;
            env.Days.BuyUpgrade("cinta_lenta");
            Assert.AreEqual(50, notified);
        }

        [Test]
        public void EffectIsLevelTimesValue()
        {
            env.Days.upgradeLevels["paciencia"] = 3;
            Assert.AreEqual(0.6f, env.Days.UpgradeEffect("patience_mult"), 1e-4f);
            Assert.AreEqual(0f, env.Days.UpgradeEffect("speed_mult"));
        }

        [Test]
        public void CoinsNeverGoNegative()
        {
            env.Days.AddCoins(-10);
            Assert.AreEqual(0, env.Days.coins);
        }
    }
}
