using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// Splash screen (SplashScreen.tscn, the Godot main scene): fades the splash
    /// art in, starts the music and the main menu, then fades out over it.
    /// </summary>
    /// <remarks>
    /// In Godot the TextureRect had a zero size with expand_mode IGNORE_SIZE,
    /// so the art never showed; here it fills the stage as intended.
    /// </remarks>
    public class SplashScreen : MonoBehaviour
    {
        public const int Layer = 90;

        Image splashTexture;

        public static SplashScreen Create()
        {
            var stage = Stage.Create("SplashScreen", Layer);
            var splash = stage.gameObject.AddComponent<SplashScreen>();
            splash.splashTexture = UIFactory.Image(stage.Root, "TextureRect", Assets.Background("splash"), 0f, 0f, Stage.Width, Stage.Height);
            splash.Play();
            return splash;
        }

        void Play()
        {
            Fx.SetAlpha(splashTexture, 0f);
            var tween = Runner.Tween(this);
            tween.Alpha(splashTexture, 1f, 1f).SetTrans(Trans.Sine).SetEase(Ease.In);
            tween.Interval(1f);
            // The main menu is created before the fade out starts
            tween.Callback(ShowMainMenu);
            tween.Alpha(splashTexture, 0f, 1f).SetTrans(Trans.Sine).SetEase(Ease.Out);
            tween.Finished += () => Destroy(gameObject);
        }

        static void ShowMainMenu()
        {
            AudioManager.I.PlayGameMusic();
            GameController.I.LoadMainMenu();
        }
    }
}
