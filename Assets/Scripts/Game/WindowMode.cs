using UnityEngine;

namespace SirIsaac.Game
{
    /// <summary>DisplayServer.window_set_mode / window_set_size equivalents.</summary>
    public static class WindowMode
    {
        public const int BaseWidth = 1152;
        public const int BaseHeight = 648;

        /// <summary>
        /// In the browser the page owns the canvas size, and Unity's Screen.SetResolution
        /// enters or leaves browser fullscreen there, which changed the game's framing
        /// when a day started (fullscreen) and when it ended (windowed). Ignore it on WebGL.
        /// </summary>
        static bool Browser => Application.platform == RuntimePlatform.WebGLPlayer;

        /// <summary>Windowed at 1152x648 (Godot centers the window too; Unity does it itself).</summary>
        public static void Windowed()
        {
            if (Application.isEditor || Browser) return;
            Screen.SetResolution(BaseWidth, BaseHeight, FullScreenMode.Windowed);
        }

        public static void Windowed(int width, int height)
        {
            if (Application.isEditor || Browser) return;
            Screen.SetResolution(width, height, FullScreenMode.Windowed);
        }

        public static void Fullscreen()
        {
            if (Application.isEditor || Browser) return;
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
