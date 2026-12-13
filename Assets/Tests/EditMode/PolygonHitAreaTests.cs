using NUnit.Framework;
using UnityEngine;
using SirIsaac.UI;

namespace SirIsaac.Tests
{
    public class PolygonHitAreaTests
    {
        static readonly Vector2[] Square = { new Vector2(0, 0), new Vector2(10, 0), new Vector2(10, 10), new Vector2(0, 10) };

        // Play button of the main menu (MainMenu.tscn), a slanted quad
        static readonly Vector2[] Play = { new Vector2(3, 79), new Vector2(23, 164), new Vector2(340, 93), new Vector2(320, 5) };

        [Test]
        public void PointInsideIsHit() => Assert.IsTrue(PolygonHitArea.Contains(Square, new Vector2(5, 5)));

        [Test]
        public void PointOutsideIsMissed() => Assert.IsFalse(PolygonHitArea.Contains(Square, new Vector2(15, 5)));

        [Test]
        public void SlantedButtonHitsItsCenter() => Assert.IsTrue(PolygonHitArea.Contains(Play, new Vector2(170, 85)));

        [Test]
        public void SlantedButtonMissesTheCutCorner() => Assert.IsFalse(PolygonHitArea.Contains(Play, new Vector2(10, 10)));

        [Test]
        public void EmptyPolygonNeverHits() => Assert.IsFalse(PolygonHitArea.Contains(new Vector2[0], Vector2.zero));
    }
}
