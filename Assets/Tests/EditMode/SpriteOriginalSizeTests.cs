using NUnit.Framework;
using SirIsaac.UI;
using UnityEngine;

namespace SirIsaac.Tests
{
    public class SpriteOriginalSizeTests
    {
        [Test]
        public void LimitedCharacterSpritesReportTheirOriginalArtSize()
        {
            var customer = Assets.Customer("adan_happy");
            Assert.IsNotNull(customer);
            Assert.AreEqual(new Vector2(2362f, 2362f), Assets.Size(customer));
            var newton = Assets.Newton("newton_ready");
            Assert.IsNotNull(newton);
            Assert.AreEqual(new Vector2(2362f, 2362f), Assets.Size(newton));
        }

        [Test]
        public void UnlimitedSpritesReportTheirRectSize()
        {
            var bg = Assets.Background("level1");
            Assert.IsNotNull(bg);
            Assert.AreEqual(bg.rect.size, Assets.Size(bg));
        }
    }
}
