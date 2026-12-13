using System.Collections.Generic;
using NUnit.Framework;
using SirIsaac.Core;

namespace SirIsaac.Tests
{
    public class ListExtTests
    {
        [Test]
        public void ShuffleKeepsEveryElement()
        {
            var list = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            list.Shuffle();
            CollectionAssert.AreEquivalent(new[] { 1, 2, 3, 4, 5, 6, 7, 8 }, list);
        }

        [Test]
        public void PickRandomReturnsAMember()
        {
            var list = new List<string> { "a", "b", "c" };
            for (int i = 0; i < 30; i++) CollectionAssert.Contains(list, list.PickRandom());
        }

        [Test]
        public void PopFrontRemovesTheFirst()
        {
            var list = new List<int> { 7, 8, 9 };
            Assert.AreEqual(7, list.PopFront());
            CollectionAssert.AreEqual(new[] { 8, 9 }, list);
        }

        [Test]
        public void LastReturnsTheLastElement()
        {
            Assert.AreEqual(9, new List<int> { 7, 8, 9 }.Last());
        }
    }
}
