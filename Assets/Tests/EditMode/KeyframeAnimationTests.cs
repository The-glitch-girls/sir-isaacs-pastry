using NUnit.Framework;
using UnityEngine;
using SirIsaac.Core;

namespace SirIsaac.Tests
{
    public class KeyframeAnimationTests
    {
        float value;
        KeyframeAnimation anim;

        [SetUp]
        public void SetUp()
        {
            anim = new KeyframeAnimation(4f).Float(v => value = v, new[] { 1f, 3f }, new[] { 10f, 30f });
        }

        [Test]
        public void BeforeTheFirstKeyKeepsTheFirstValue()
        {
            anim.Seek(0f);
            Assert.AreEqual(10f, value);
        }

        [Test]
        public void BetweenKeysInterpolatesLinearly()
        {
            anim.Seek(2f);
            Assert.AreEqual(20f, value, 1e-4f);
        }

        [Test]
        public void AfterTheLastKeyKeepsTheLastValue()
        {
            anim.Seek(4f);
            Assert.AreEqual(30f, value);
        }

        [Test]
        public void Vector2TracksInterpolateBothAxes()
        {
            Vector2 pos = Vector2.zero;
            new KeyframeAnimation(1f)
                .Vector2(p => pos = p, new[] { 0f, 1f }, new[] { Vector2.zero, new Vector2(10f, -20f) })
                .Seek(0.5f);
            Assert.AreEqual(new Vector2(5f, -10f), pos);
        }

        [Test]
        public void ColorTracksInterpolate()
        {
            Color c = Color.clear;
            new KeyframeAnimation(1f)
                .Color(v => c = v, new[] { 0f, 1f }, new[] { Color.black, Color.white })
                .Seek(0.5f);
            Assert.AreEqual(0.5f, c.r, 1e-4f);
        }
    }
}
