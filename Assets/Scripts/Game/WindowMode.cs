using UnityEngine;

namespace SirIsaac.Game
{
    /// <summary>DisplayServer.window_set_mode / window_set_size equivalents.</summary>
    public static class WindowMode
    {
        public const int BaseWidth = 1152;
        public const int BaseHeight = 648;

        /// <summary>Windowed at 1152x648 (Godot centers the window too; Unity does it itself).</summary>
        public static void Windowed()
        {
            if (Application.isEditor) return;
            Screen.SetResolution(BaseWidth, BaseHeight, FullScreenMode.Windowed);
        }

        public static void Windowed(int width, int height)
        {
            if (Application.isEditor) return;
            Screen.SetResolution(width, height, FullScreenMode.Windowed);
        }

        public static void Fullscreen()
        {
            if (Application.isEditor) return;
            var r = Screen.currentResolution;
            Screen.SetResolution(r.width, r.height, FullScreenMode.FullScreenWindow);
        }

        /// <summary>Back to windowed only when the game is fullscreen (WINDOW_MODE_WINDOWED).</summary>
        public static void LeaveFullscreen()
        {
            if (Screen.fullScreenMode != FullScreenMode.Windowed) Windowed();
        }
    }
}
