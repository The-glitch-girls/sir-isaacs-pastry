using NUnit.Framework;
using UnityEngine;
using SirIsaac.Game;

namespace SirIsaac.Tests
{
    public class AudioSettingsTests
    {
        TestEnv env;

        [SetUp]
        public void SetUp()
        {
            env = new TestEnv();
            AudioManager.Create(env.Root.transform);
        }

        [TearDown] public void TearDown() => env.Dispose();

        static AudioManager Restart(TestEnv env)
        {
            Object.DestroyImmediate(AudioManager.I.gameObject);
            return AudioManager.Create(env.Root.transform);
        }

        [Test]
        public void VolumesStartAtFull()
        {
            Assert.AreEqual(1f, AudioManager.I.MusicVolume);
            Assert.AreEqual(1f, AudioManager.I.SfxVolume);
        }

        [Test]
        public void VolumesSurviveARestart()
        {
            AudioManager.I.SetMusicVolume(0.25f);
            AudioManager.I.SetSfxVolume(0.6f);
            var restarted = Restart(env);
            Assert.AreEqual(0.25f, restarted.MusicVolume, 1e-4f);
            Assert.AreEqual(0.6f, restarted.SfxVolume, 1e-4f);
        }

        [Test]
        public void VolumesAreClamped()
        {
            AudioManager.I.SetMusicVolume(3f);
            AudioManager.I.SetSfxVolume(-1f);
            Assert.AreEqual(1f, AudioManager.I.MusicVolume);
            Assert.AreEqual(0f, AudioManager.I.SfxVolume);
        }
    }
}
