using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using SirIsaac.Core;

namespace SirIsaac.Tests
{
    public class TweenPlayModeTests
    {
        GameObject owner;

        [SetUp] public void SetUp() => owner = new GameObject("TweenOwner");

        [TearDown]
        public void TearDown()
        {
            if (owner != null) Object.Destroy(owner);
        }

        [UnityTest]
        public IEnumerator TweenReachesItsTarget()
        {
            float value = 0f;
            var tween = Runner.Tween(owner);
            tween.TweenFloat(() => value, v => value = v, 10f, 0.2f);
            yield return tween.Wait();
            Assert.AreEqual(10f, value, 1e-4f);
        }

        [UnityTest]
        public IEnumerator FinishedFiresOnce()
        {
            float value = 0f;
            int finished = 0;
            var tween = Runner.Tween(owner);
            tween.TweenFloat(() => value, v => value = v, 1f, 0.1f);
            tween.Finished += () => finished++;
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(1, finished);
        }

        [UnityTest]
        public IEnumerator SequentialStepsRunInOrder()
        {
            string log = "";
            var tween = Runner.Tween(owner);
            tween.Callback(() => log += "a");
            tween.Interval(0.05f);
            tween.Callback(() => log += "b");
            yield return tween.Wait();
            Assert.AreEqual("ab", log);
        }

        [UnityTest]
        public IEnumerator DestroyingTheOwnerKillsWithoutFinished()
        {
            float value = 0f;
            bool finished = false;
            var tween = Runner.Tween(owner);
            tween.TweenFloat(() => value, v => value = v, 1f, 0.3f);
            tween.Finished += () => finished = true;
            yield return null;
            Object.Destroy(owner);
            yield return new WaitForSeconds(0.5f);
            Assert.IsFalse(finished);
            Assert.Less(value, 1f);
        }

        [UnityTest]
        public IEnumerator KillStopsTheTween()
        {
            float value = 0f;
            var tween = Runner.Tween(owner);
            tween.TweenFloat(() => value, v => value = v, 1f, 0.3f);
            yield return null;
            tween.Kill();
            float frozen = value;
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(frozen, value);
            Assert.IsFalse(tween.IsRunning);
        }
    }
}
