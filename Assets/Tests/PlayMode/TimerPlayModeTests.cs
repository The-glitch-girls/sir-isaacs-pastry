using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using SirIsaac.Core;

namespace SirIsaac.Tests
{
    public class TimerPlayModeTests
    {
        [UnityTest]
        public IEnumerator AfterRunsOnceAfterTheDelay()
        {
            int calls = 0;
            Runner.After(0.1f, () => calls++);
            Assert.AreEqual(0, calls);
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(1, calls);
        }

        [UnityTest]
        public IEnumerator EveryRepeatsUntilStopped()
        {
            int calls = 0;
            var timer = Runner.Every(0.05f, () => calls++);
            yield return new WaitForSeconds(0.3f);
            timer.Stop();
            int stoppedAt = calls;
            Assert.GreaterOrEqual(stoppedAt, 2);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(stoppedAt, calls);
        }

        [UnityTest]
        public IEnumerator TimersBoundToADestroyedOwnerStop()
        {
            var owner = new GameObject("TimerOwner");
            int calls = 0;
            Runner.After(0.1f, () => calls++, owner);
            Object.Destroy(owner);
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(0, calls);
        }
    }
}
