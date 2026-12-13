using System.Collections;
using UnityEngine;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>Day select, shop, starting a day and the final screen.</summary>
    public partial class GameController
    {
        public FinalScreen finalScreen;
        GameState? pendingFinalState;

        void ClearFinalScreen()
        {
            if (finalScreen == null) return;
            Destroy(finalScreen.gameObject);
            finalScreen = null;
        }

        public void LoadDaySelect()
        {
            ClearFinalScreen();
            NewtonLayerVisible = false;
            WindowMode.LeaveFullscreen();
            FreeChildren(currentSceneContainer);
            currentLevel = null;
            LoadLevel<DaySelect>();
        }

        /// <summary>Shop between days. nextDayIdx = day the main button opens (-1 = none).</summary>
        public void LoadShop(int nextDayIdx = -1)
        {
            DayManager.I.shopNextDay = nextDayIdx;
            // The shop is not a level: no hearts or clock on top
            if (UILayer.I != null) UILayer.I.Visible = false;
            ClearFinalScreen();
            NewtonLayerVisible = false;
            WindowMode.LeaveFullscreen();
            FreeChildren(currentSceneContainer);
            currentLevel = null;
            LoadLevel<Shop>();
        }

        /// <summary>Starts a café day (index in days.json).</summary>
        public void StartDay(int dayIdx)
        {
            var dm = DayManager.I;
            dm.currentDayIdx = Mathf.Clamp(dayIdx, 0, Mathf.Max(dm.DayCount - 1, 0));
            ClearFinalScreen();
            pendingFinalState = null;
            GlobalManager.I.ResetState();
            dm.ApplyDaySettings();
            AudioManager.I.ResetMusicSpeed();
            GlobalManager.I.StartGame();
            UILayer.Ensure().ShowHud();
            UILayer.I.ResetTimerColors();
            FreeChildren(currentSceneContainer);
            currentSceneContainer.SetPos(Vector2.zero);
            currentLevel = null;
            LoadGameLevel();
            ShowNewtonLayer();
        }

        // ============ FINAL SCREEN ============

        void PrepareFinal(GameState state)
        {
            pendingFinalState = state;
            if (GlobalManager.I.isMinigameOverlayVisible) ShowNewtonFeedback();
            else GoToFinalScreen();
        }

        void GoToFinalScreen()
        {
            if (pendingFinalState == null) return;
            var state = pendingFinalState.Value;
            pendingFinalState = null;
            StartCoroutine(LoadFinalScreen(state));
        }

        IEnumerator LoadFinalScreen(GameState state)
        {
            NewtonLayerVisible = false;

            var fade = UIFactory.SolidFull(overlayLayer, "Fade", new Color(0f, 0f, 0f, 1f), false);
            Fx.SetAlpha(fade, 0f);
            var fadeIn = Runner.Tween(fade);
            fadeIn.Alpha(fade, 1f, 0.3f);
            yield return fadeIn.Wait();

            // Back to windowed while the screen is black
            WindowMode.LeaveFullscreen();
            for (int i = 0; i < 5; i++) yield return null;

            ClearFinalScreen();
            finalScreen = FinalScreen.Create(overlayLayer);
            fade.transform.SetAsLastSibling();

            var fadeOut = Runner.Tween(fade);
            fadeOut.Alpha(fade, 0f, 0.4f).SetTrans(Trans.Sine);
            fadeOut.Free(fade);

            finalScreen.ShowFinalScreen(state);
        }
    }
}
