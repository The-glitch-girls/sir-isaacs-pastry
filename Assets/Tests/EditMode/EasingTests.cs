using NUnit.Framework;
using SirIsaac.Core;

namespace SirIsaac.Tests
{
    public class EasingTests
    {
        static readonly Trans[] AllTrans = { Trans.Linear, Trans.Sine, Trans.Quad, Trans.Back };
        static readonly Ease[] AllEase = { Ease.In, Ease.Out, Ease.InOut };

        [Test]
        public void EveryCurveStartsAtZeroAndEndsAtOne()
        {
            foreach (var trans in AllTrans)
                foreach (var ease in AllEase)
                {
                    Assert.AreEqual(0f, Easing.Apply(trans, ease, 0f), 1e-5f, trans + " " + ease);
                    Assert.AreEqual(1f, Easing.Apply(trans, ease, 1f), 1e-5f, trans + " " + ease);
                }
        }

        [Test]
        public void LinearIsTheIdentity()
        {
            Assert.AreEqual(0.3f, Easing.Apply(Trans.Linear, Ease.InOut, 0.3f), 1e-6f);
        }

        [Test]
        public void InOutCurvesPassThroughTheMiddle()
        {
            foreach (var trans in AllTrans)
                Assert.AreEqual(0.5f, Easing.Apply(trans, Ease.InOut, 0.5f), 1e-5f, trans.ToString());
        }

        [Test]
        public void BackOutOvershoots()
        {
            Assert.Greater(Easing.Apply(Trans.Back, Ease.Out, 0.7f), 1f);
        }

        [Test]
        public void TimeIsClamped()
        {
            Assert.AreEqual(1f, Easing.Apply(Trans.Quad, Ease.In, 2f), 1e-6f);
        }
    }
}
