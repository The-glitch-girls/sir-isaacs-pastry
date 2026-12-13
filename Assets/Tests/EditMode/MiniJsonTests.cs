using System;
using System.Collections.Generic;
using NUnit.Framework;
using SirIsaac.Core;

namespace SirIsaac.Tests
{
    public class MiniJsonTests
    {
        [Test]
        public void ParsesNestedObjectsAndLists()
        {
            var d = MiniJson.Parse("{\"a\":{\"b\":[1,2,3]},\"s\":\"x\"}").AsDict();
            Assert.AreEqual(3, d.Dict("a").List("b").Count);
            Assert.AreEqual("x", d.Str("s"));
        }

        [Test]
        public void ParsesNumbersBooleansAndNull()
        {
            var d = MiniJson.Parse("{\"i\":4,\"f\":0.5,\"t\":true,\"n\":null}").AsDict();
            Assert.AreEqual(4, d.Int("i"));
            Assert.AreEqual(0.5f, d.Float("f"), 1e-6f);
            Assert.IsTrue(d.Bool("t"));
            Assert.IsNull(d.Get("n"));
        }

        [Test]
        public void ParsesEscapesAndUnicode()
        {
            var d = MiniJson.Parse("{\"s\":\"D\\u00eda \\\"1\\\"\"}").AsDict();
            Assert.AreEqual("Día \"1\"", d.Str("s"));
        }

        [Test]
        public void SerializeRoundTrips()
        {
            var original = new Dictionary<string, object>
            {
                { "name", "Sir Isaac" },
                { "lives", 4 },
                { "scores", new Dictionary<string, object> { { "day_1", 700 } } },
            };
            var back = MiniJson.Parse(MiniJson.Serialize(original, true)).AsDict();
            Assert.AreEqual("Sir Isaac", back.Str("name"));
            Assert.AreEqual(4, back.Int("lives"));
            Assert.AreEqual(700, back.Dict("scores").Int("day_1"));
        }

        [Test]
        public void UnclosedObjectThrows()
        {
            Assert.Throws<FormatException>(() => MiniJson.Parse("{\"a\":1"));
        }
    }
}
