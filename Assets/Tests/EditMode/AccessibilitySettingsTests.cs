using NUnit.Framework;
using SirIsaac.Game;

namespace SirIsaac.Tests
{
    public class AccessibilitySettingsTests
    {
        TestEnv env;

        [SetUp]
        public void SetUp()
        {
            env = new TestEnv();
            AccessibilitySettings.Reload();
        }

        [TearDown]
        public void TearDown()
        {
            env.Dispose();
            AccessibilitySettings.Reload();
        }

        [Test]
        public void DefaultsKeepTheOriginalLook()
        {
            Assert.AreEqual(1f, AccessibilitySettings.TextScale);
            Assert.IsFalse(AccessibilitySettings.ReducedMotion);
            Assert.IsTrue(AccessibilitySettings.ColorblindLocks);
        }

        [Test]
        public void OptionsSurviveARestart()
        {
            AccessibilitySettings.TextScale = 1.3f;
            AccessibilitySettings.ReducedMotion = true;
            AccessibilitySettings.ColorblindLocks = false;
            AccessibilitySettings.Reload();
            Assert.AreEqual(1.3f, AccessibilitySettings.TextScale, 1e-4f);
            Assert.IsTrue(AccessibilitySettings.ReducedMotion);
            Assert.IsFalse(AccessibilitySettings.ColorblindLocks);
        }

        [Test]
        public void TextScaleIsClamped()
        {
            AccessibilitySettings.TextScale = 5f;
            Assert.AreEqual(1.6f, AccessibilitySettings.TextScale, 1e-4f);
        }

        [Test]
        public void ScaleRoundsFontSizes()
        {
            AccessibilitySettings.TextScale = 1.15f;
            Assert.AreEqual(46, AccessibilitySettings.Scale(40));
        }

        [Test]
        public void ChangingAnOptionRaisesChanged()
        {
            int calls = 0;
            System.Action handler = () => calls++;
            AccessibilitySettings.Changed += handler;
            AccessibilitySettings.ReducedMotion = true;
            AccessibilitySettings.Changed -= handler;
            Assert.AreEqual(1, calls);
        }
    }
}
