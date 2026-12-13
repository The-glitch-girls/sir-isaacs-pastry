using System.Collections.Generic;
using NUnit.Framework;
using SirIsaac.Core;

namespace SirIsaac.Tests
{
    /// <summary>Every text file has the same keys in es, en and fr.</summary>
    public class LocalizationKeyTests
    {
        public static readonly string[] Languages = { "es", "en", "fr" };

        /// <summary>Paths of every key under a dictionary, e.g. "days/choose_day".</summary>
        public static HashSet<string> KeyPaths(Dictionary<string, object> d, string prefix = "")
        {
            var result = new HashSet<string>();
            foreach (var kv in d)
            {
                string path = prefix + "/" + kv.Key;
                result.Add(path);
                if (kv.Value is Dictionary<string, object> child) result.UnionWith(KeyPaths(child, path));
            }
            return result;
        }

        static void AssertSameKeys(string file)
        {
            var data = DataLoader.ReadDict(file);
            var spanish = KeyPaths(data.Dict("es"));
            Assert.IsNotEmpty(spanish, file + " has no Spanish texts");
            foreach (var lang in Languages)
            {
                Assert.IsTrue(data.ContainsKey(lang), file + " has no " + lang);
                CollectionAssert.AreEquivalent(spanish, KeyPaths(data.Dict(lang)), file + " (" + lang + ")");
            }
        }

        [TestCase("menu_labels")]
        [TestCase("interaction_texts")]
        [TestCase("tutorial_texts")]
        [TestCase("credits")]
        public void TextFileHasTheSameKeysInEveryLanguage(string file) => AssertSameKeys(file);
    }
}
