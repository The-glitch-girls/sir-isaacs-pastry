using NUnit.Framework;
using UnityEngine;
using SirIsaac.UI;

namespace SirIsaac.Tests
{
    public class PerfAssetsSizeCacheTests
    {
        [Test]
        public void SizeReturnsConsistentOriginalArtDimensionsAcrossRepeatedCalls()
        {
            var tex = new Texture2D(64, 32);
            var sprite = Sprite.Create(tex, new Rect(0, 0, 64, 32), new Vector2(0.5f, 0.5f));
            sprite.name = "adalovelace_entering";
            try
            {
                var first = Assets.Size(sprite);
                var second = Assets.Size(sprite);
                Assert.AreEqual(new Vector2(2362f, 2362f), first);
                Assert.AreEqual(first, second);
            }
            finally
            {
                Object.DestroyImmediate(sprite);
                Object.DestroyImmediate(tex);
            }
        }
    }
}
