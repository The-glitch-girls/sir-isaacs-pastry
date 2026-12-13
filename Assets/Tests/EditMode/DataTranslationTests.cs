using NUnit.Framework;
using SirIsaac.Core;

namespace SirIsaac.Tests
{
    /// <summary>Texts inside days.json and upgrades.json exist in every language.</summary>
    public class DataTranslationTests
    {
        static void AssertTranslated(System.Collections.Generic.Dictionary<string, object> texts, string what)
        {
            foreach (var lang in LocalizationKeyTests.Languages)
                Assert.IsFalse(string.IsNullOrEmpty(texts.Str(lang)), what + " has no " + lang);
        }

        [Test]
        public void EveryDayHasATranslatedTitleAndDescription()
        {
            foreach (var d in DataLoader.ReadDict("days").List("days"))
            {
                var day = d.AsDict();
                AssertTranslated(day.Dict("title"), day.Str("id") + " title");
                AssertTranslated(day.Dict("description"), day.Str("id") + " description");
            }
        }

        [Test]
        public void EveryCharacterRuleHasATranslatedText()
        {
            foreach (var kv in DataLoader.ReadDict("days").Dict("character_rules"))
                AssertTranslated(kv.Value.AsDict().Dict("text"), kv.Key + " rule");
        }

        [Test]
        public void EveryUpgradeHasATranslatedNameAndDescription()
        {
            foreach (var u in DataLoader.ReadDict("upgrades").List("upgrades"))
            {
                var upgrade = u.AsDict();
                AssertTranslated(upgrade.Dict("name"), upgrade.Str("id") + " name");
                AssertTranslated(upgrade.Dict("description"), upgrade.Str("id") + " description");
            }
        }

        [Test]
        public void TheBossAnnouncementIsTranslated()
        {
            foreach (var d in DataLoader.ReadDict("days").List("days"))
            {
                var day = d.AsDict();
                if (day.ContainsKey("boss")) AssertTranslated(day.Dict("boss").Dict("name"), day.Str("id") + " boss");
            }
        }
    }
}
