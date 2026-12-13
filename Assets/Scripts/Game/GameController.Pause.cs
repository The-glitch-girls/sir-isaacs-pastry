using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// Pause screen (ESC or the HUD button). Godot paused the scene tree; here
    /// Time.timeScale = 0 freezes the timer, tweens and ingredients, and the
    /// pause UI animates on unscaled time.
    /// </summary>
    public partial class GameController
    {
        RectTransform pauseScreen;
        public bool isPaused;

        void Update()
        {
            if (!Input.GetKeyDown(KeyCode.Escape)) return;
            if (isPaused) ResumeGame();
            else if (currentLevel != null && currentLevel is PastryLevel) PauseGame();
        }

        /// <summary>The tree is paused, by the pause menu or by the encyclopedia.</summary>
        public static bool TreePaused => Time.timeScale == 0f;

        public static void SetTreePaused(bool paused)
        {
            Time.timeScale = paused ? 0f : 1f;
            AudioManager.SetPaused(paused);
        }

        public void PauseGame()
        {
            if (isPaused || pendingFinalState != null) return;
            isPaused = true;
            SetTreePaused(true);
            CreatePauseScreen();
            SyncPauseIcon();
        }

        public void ResumeGame()
        {
            if (!isPaused) return;
            isPaused = false;
            SetTreePaused(false);
            HidePauseScreen();
            SyncPauseIcon();
        }

        void SyncPauseIcon()
        {
            if (UILayer.I != null) UILayer.I.SyncPauseIcon();
        }

        void CreatePauseScreen()
        {
            if (pauseScreen != null) Destroy(pauseScreen.gameObject);

            pauseScreen = UIFactory.Full(overlayLayer, "PauseScreen");
            UIFactory.SolidFull(pauseScreen, "Background", new Color(0.1f, 0.08f, 0.05f, 0.85f));

            var panelImg = UIFactory.Image(pauseScreen, "Panel",
                StyleBox.Flat(new Color(0.25f, 0.2f, 0.15f, 0.98f), new Color(1f, 0.85f, 0.4f), 4, 20),
                Stage.Width / 2f - 200f, Stage.Height / 2f - 175f, 400f, 350f);
            panelImg.type = Image.Type.Sliced;
            panelImg.raycastTarget = true;
            var panel = panelImg.rectTransform;
            panel.SetPivotKeepPos(new Vector2(200f, 175f));
            Layout.VBox(panel, new RectOffset(40, 40, 30, 30), 25f, TextAnchor.MiddleCenter);

            var title = UIFactory.Label(panel, "Title", PauseLabel("title", "PAUSA"), UITheme.DefaultFont, 42,
                new Color(1f, 0.9f, 0.6f), 0, 0, 320f, 0f, TextAnchor.MiddleCenter);
            Layout.Spacer(panel, 10f);

            UIFactory.OnClick(CreatePauseButton(panel, PauseLabel("continue", "Continuar")), ResumeGame);
            UIFactory.OnClick(CreatePauseButton(panel, PauseLabel("restart", "Reiniciar día")), () =>
            {
                ResumeGame();
                RestartCurrentDay();
            });
            UIFactory.OnClick(CreatePauseButton(panel, PauseLabel("main_menu", "Menú principal")), () =>
            {
                ResumeGame();
                LoadMainMenu();
            });

            panel.SetScale(new Vector2(0.8f, 0.8f));
            Fx.SetAlpha(panel, 0f);
            // Unscaled: the game is paused while this animation runs
            var t = Runner.Tween(pauseScreen, true).SetParallel(true);
            t.Scale(panel, Vector2.one, 0.2f).SetTrans(Trans.Back).SetEase(Ease.Out);
            t.Alpha(panel, 1f, 0.2f);
        }

        /// <summary>Pause texts from menu_labels.json → "pause".</summary>
        static string PauseLabel(string key, string fallback)
        {
            var labels = Core.DataLoader.ReadDict("menu_labels");
            var lang = labels.ContainsKey(Texts.Lang) ? labels.Dict(Texts.Lang) : labels.Dict("es");
            return lang.Dict("pause").Str(key, fallback);
        }

        void HidePauseScreen()
        {
            if (pauseScreen == null) return;
            var screen = pauseScreen;
            var t = Runner.Tween(screen, true);
            t.Alpha(screen, 0f, 0.15f);
            t.Callback(() =>
            {
                if (screen != null) Destroy(screen.gameObject);
                if (pauseScreen == screen) pauseScreen = null;
            });
        }

        /// <summary>Restarts the current day from scratch (same as "Retry day").</summary>
        void RestartCurrentDay()
        {
            if (currentMinigame != null)
            {
                Destroy(currentMinigame.gameObject);
                currentMinigame = null;
            }
            CleanupMinigames();
            StartDay(DayManager.I.currentDayIdx);
        }

        /// <summary>create_pause_button: a flat brown button that fills its box.</summary>
        public static Button CreatePauseButton(Transform parent, string text)
        {
            var normal = StyleBox.Flat(new Color(0.4f, 0.3f, 0.2f), new Color(0.6f, 0.5f, 0.3f), 2, 10);
            var hover = StyleBox.Flat(new Color(0.5f, 0.4f, 0.25f), new Color(1f, 0.85f, 0.4f), 2, 10);
            var pressed = StyleBox.Flat(new Color(0.3f, 0.25f, 0.15f), new Color(0.6f, 0.5f, 0.3f), 2, 10);
            var btn = UIFactory.FlatButton(parent, "Button", text, 0, 0, 250f, 50f, normal, hover, pressed, null,
                UITheme.DefaultFont, 22, new Color(1f, 0.95f, 0.8f));
            Layout.Element(btn, minWidth: 250f, minHeight: 50f);
            return btn;
        }
    }
}
