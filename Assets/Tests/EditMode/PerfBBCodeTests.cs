using NUnit.Framework;
using SirIsaac.UI;

namespace SirIsaac.Tests
{
    public class PerfBBCodeTests
    {
        [Test]
        public void PlainTextFastPathReturnsSameReferenceWithoutAllocating()
        {
            const string plain = "Sir Isaac Newton's Pastry Shop";
            Assert.AreSame(plain, BBCode.ToRichText(plain));
            Assert.AreSame(plain, BBCode.Strip(plain));
        }
    }
}
