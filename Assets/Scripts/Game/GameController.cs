using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// Port of the GameController autoload (GameController.tscn): owns the scene
    /// container, the minigame overlay, Newton's layer and the overlay layer,
    /// and moves between menus, days and the final screen.
    /// </summary>
    public partial class GameController : MonoBehaviour
    {
        public static GameController I { get; private set; }

        public event Action IngredientsMinigameStarted;
        public event Action IngredientsMinigameTimeout;
        public event Action IngredientsMinigameFinished;

        /// <summary>CanvasLayer 0 of GameController (scene container + minigame overlay).</summary>
        public Stage SceneStage { get; private set; }
        public RectTransform currentSceneContainer;
        public RectTransform minigameOverlay;
        /// <summary>OverlayLayer: final screen, result modal, pause screen.</summary>
        public Stage OverlayStage { get; private set; }
        public RectTransform overlayLayer;

        public GameScreen currentLevel;

        public static GameController Create(Transform parent)
        {
            var go = new GameObject("GameController");
            go.transform.SetParent(parent, false);
            I = go.AddComponent<GameController>();
            I.Build();
            return I;
        }

        void Build()
        {
            SceneStage = Stage.Create("SceneLayer", 0, transform);
            currentSceneContainer = UIFactory.Full(SceneStage.Root, "CurrentSceneContainer");
            minigameOverlay = UIFactory.Full(SceneStage.Root, "MiniGameOverlay");
            OverlayStage = Stage.Create("OverlayLayer", 2, transform);
            overlayLayer = OverlayStage.Root;
            BuildNewtonLayer();

            var gm = GlobalManager.I;
            gm.TimeUp += () => PrepareFinal(GameState.TimeUp);
            gm.GameOver += () => PrepareFinal(GameState.GameOver);
            gm.Win += () => PrepareFinal(GameState.Win);
        }

        public float ScreenWidth => Stage.Width;

        public static void FreeChildren(Transform parent) => UIFactory.Clear(parent);

        /// <summary>Main menu: Play, Options, Credits.</summary>
        public void LoadMainMenu()
        {
            WindowMode.Windowed();
            FreeChildren(currentSceneContainer);
            currentLevel = null;
            GameScreen.Create<MainMenu>(currentSceneContainer);
            newtonStage.gameObject.SetActive(false);
        }

        /// <summary>Any scene but the game level.</summary>
        public T LoadLevel<T>() where T : GameScreen
        {
            if (currentLevel != null) Destroy(currentLevel.gameObject);
            var level = GameScreen.Create<T>(currentSceneContainer);
            currentLevel = level;
            level.LevelCleared += OnLevelCleared;
            return level;
        }

        public PastryLevel Pastry => currentLevel as PastryLevel;

        public void LoadGameLevel() => StartCoroutine(LoadGameLevelRoutine());

        IEnumerator LoadGameLevelRoutine()
        {
            if (currentLevel != null)
            {
                Destroy(currentLevel.gameObject);
                currentLevel = null;
            }
            WindowMode.Fullscreen();
            LoadLevel<PastryLevel>();
            for (int i = 0; i < 8; i++) yield return null;

            // Fade from black once the window settled
            var fade = UIFactory.SolidFull(overlayLayer, "Fade", Color.black, false);
            fade.transform.SetAsLastSibling();
            var t = Runner.Tween(fade);
            t.Alpha(fade, 0f, 0.6f).SetTrans(Trans.Sine).SetEase(Ease.InOut);
            t.Free(fade);
        }

        void OnLevelCleared() => GlobalManager.I.CheckWinCondition();

        /// <summary>Slides the current scene a quarter screen to the left or right.</summary>
        public void SlideCurrentLevel(string direction = "left", float duration = 0.5f)
        {
            var offset = ScreenWidth / 4f;
            float startX = currentSceneContainer.GetPos().x;
            float target;
            if (direction == "left") target = startX - offset;
            else if (direction == "right") target = startX + offset;
            else
            {
                Debug.LogWarning("Invalid direction: " + direction);
                return;
            }
            Runner.Tween(this).PosX(currentSceneContainer, target, duration).SetTrans(Trans.Sine).SetEase(Ease.Out);
        }
    }
}
