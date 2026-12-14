using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using SirIsaac.Core;

namespace SirIsaac.Tests
{
    public class KillTweensPlayModeTests
    {
        [UnityTest]
        public IEnumerator KillTweensOfStopsOnlyThatOwner()
        {
            var a = new GameObject("A");
            var b = new GameObject("B");
            float va = 0f, vb = 0f;
            Runner.Tween(a).TweenFloat(() => va, v => va = v, 1f, 0.2f);
            Runner.Tween(b).TweenFloat(() => vb, v => vb = v, 1f, 0.2f);
            Runner.KillTweensOf(a);
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(0f, va);
            Assert.AreEqual(1f, vb, 1e-4f);
            Object.Destroy(a);
            Object.Destroy(b);
        }
    }
}
