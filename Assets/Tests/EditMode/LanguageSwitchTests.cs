using NUnit.Framework;
using SirIsaac.Game;
using SirIsaac.UI;

namespace SirIsaac.Tests
{
    public class LanguageSwitchTests
    {
        TestEnv env;

        [SetUp] public void SetUp() => env = new TestEnv();
        [TearDown] public void TearDown() => env.Dispose();

        [Test]
        public void EnglishIsTheDefaultLanguage()
        {
            Assert.AreEqual("en", Texts.Lang);
            Assert.AreEqual("PLAY", Texts.Menu("jugar"));
        }

        [Test]
        public void SwitchingLanguageChangesTheLabels()
        {
            env.Global.SetLanguage("es");
            string spanish = env.Days.Label("choose_day");
            env.Global.SetLanguage("en");
            string english = env.Days.Label("choose_day");
            env.Global.SetLanguage("fr");
            string french = env.Days.Label("choose_day");
            Assert.AreNotEqual(spanish, english);
            Assert.AreNotEqual(english, french);
        }

        [Test]
        public void SwitchingLanguageNotifiesListeners()
        {
            string received = null;
            env.Global.LanguageChanged += lang => received = lang;
            env.Global.SetLanguage("fr");
            Assert.AreEqual("fr", received);
        }

        [Test]
        public void UnknownLanguageFallsBackToEnglish()
        {
            env.Global.SetLanguage("en");
            string english = env.Days.Label("choose_day");
            env.Global.SetLanguage("de");
            Assert.AreEqual(english, env.Days.Label("choose_day"));
        }

        [Test]
        public void DayTitlesFollowTheLanguage()
        {
            var day = env.Days.GetDay(0);
            env.Global.SetLanguage("es");
            string spanish = env.Days.GetText(day, "title");
            env.Global.SetLanguage("en");
            Assert.AreNotEqual(spanish, env.Days.GetText(day, "title"));
        }
    }
}
