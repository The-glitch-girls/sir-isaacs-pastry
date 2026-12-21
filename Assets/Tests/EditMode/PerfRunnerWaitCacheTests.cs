using NUnit.Framework;
using SirIsaac.Core;

namespace SirIsaac.Tests
{
    public class PerfRunnerWaitCacheTests
    {
        [Test]
        public void WaitReusesCachedWaitForSecondsInstance()
        {
            var a = Runner.Wait(0.5f);
            var b = Runner.Wait(0.5f);
            var c = Runner.Wait(1.0f);
            Assert.AreSame(a, b);
            Assert.AreNotSame(a, c);
        }
    }
}
