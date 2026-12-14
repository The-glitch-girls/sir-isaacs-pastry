using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace SirIsaac.Tests
{
    /// <summary>No middle dots or bullet glyphs as separators in the game texts or scripts.</summary>
    public class SeparatorGlyphTests
    {
        static readonly char[] Separators = { '\u00b7', '\u2022', '\u25cf', '\u2219', '\u2027', '\u30fb' };

        static void AssertNoSeparators(string path)
        {
            string text = File.ReadAllText(path);
            foreach (char c in Separators)
                Assert.IsFalse(text.Contains(c.ToString()), path + " contains the separator U+" + ((int)c).ToString("X4"));
        }

        [Test]
        public void DataFilesHaveNoSeparatorGlyphs()
        {
            string dir = Path.Combine(Application.dataPath, "Resources/Data");
            var files = Directory.GetFiles(dir, "*.json");
            Assert.IsNotEmpty(files);
            foreach (var file in files) AssertNoSeparators(file);
        }

        [Test]
        public void ScriptsHaveNoSeparatorGlyphs()
        {
            string dir = Path.Combine(Application.dataPath, "Scripts");
            foreach (var file in Directory.GetFiles(dir, "*.cs", SearchOption.AllDirectories)) AssertNoSeparators(file);
        }
    }
}
