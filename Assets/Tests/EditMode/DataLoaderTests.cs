using NUnit.Framework;
using SirIsaac.Core;

namespace SirIsaac.Tests
{
    public class DataLoaderTests
    {
        [SetUp] public void SetUp() => DataLoader.ClearCache();

        [Test]
        public void ReadReturnsAnIndependentCopy()
        {
            var first = DataLoader.ReadDict("days");
            first.Remove("days");
            Assert.IsTrue(DataLoader.ReadDict("days").ContainsKey("days"));
        }

        [Test]
        public void ReadSharedReturnsTheSameInstance()
        {
            Assert.AreSame(DataLoader.ReadShared("menu_labels"), DataLoader.ReadShared("menu_labels"));
        }

        [Test]
        public void ReadSharedMatchesRead()
        {
            Assert.AreEqual(DataLoader.ReadDict("upgrades").List("upgrades").Count,
                DataLoader.ReadShared("upgrades").List("upgrades").Count);
        }
    }
}
