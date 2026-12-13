using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using SirIsaac.Game;

namespace SirIsaac.Tests
{
    /// <summary>The game boots itself on play, like Godot's autoloads and main scene.</summary>
    public class BootPlayModeTests
    {
        [UnityTest]
        public IEnumerator BootCreatesEveryManager()
        {
            yield return null;
            Assert.IsNotNull(GameRoot.I, "GameRoot");
            Assert.IsNotNull(GlobalManager.I, "GlobalManager");
            Assert.IsNotNull(AudioManager.I, "AudioManager");
            Assert.IsNotNull(DayManager.I, "DayManager");
            Assert.IsNotNull(GameController.I, "GameController");
            Assert.AreEqual(6, DayManager.I.DayCount);
        }

        [UnityTest]
        public IEnumerator SplashLeadsToTheMainMenu()
        {
            float waited = 0f;
            while (Object.FindAnyObjectByType<MainMenu>() == null && waited < 5f)
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }
            Assert.IsNotNull(Object.FindAnyObjectByType<MainMenu>());
        }
    }
}
