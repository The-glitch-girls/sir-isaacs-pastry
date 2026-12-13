using NUnit.Framework;
using SirIsaac.UI;

namespace SirIsaac.Tests
{
    public class BBCodeTests
    {
        [Test]
        public void ConvertsColorTags()
        {
            Assert.AreEqual("<color=#ff0000>hi</color>", BBCode.ToRichText("[color=#ff0000]hi[/color]"));
        }

        [Test]
        public void ConvertsFontSizeTags()
        {
            Assert.AreEqual("<size=30>big</size>", BBCode.ToRichText("[font_size=30]big[/font_size]"));
        }

        [Test]
        public void ConvertsBoldAndItalic()
        {
            Assert.AreEqual("<b>a</b> <i>b</i>", BBCode.ToRichText("[b]a[/b] [i]b[/i]"));
        }

        [Test]
        public void DropsCenterTags()
        {
            Assert.AreEqual("title", BBCode.ToRichText("[center]title[/center]"));
        }

        [Test]
        public void EmptyAndNullBecomeEmpty()
        {
            Assert.AreEqual("", BBCode.ToRichText(null));
            Assert.AreEqual("", BBCode.ToRichText(""));
        }

        [Test]
        public void StripRemovesEveryTag()
        {
            Assert.AreEqual("plain text", BBCode.Strip("[b]plain[/b] [color=red]text[/color]"));
        }
    }
}
