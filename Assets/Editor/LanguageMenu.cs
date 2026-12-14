using UnityEditor;
using SirIsaac.Game;

namespace SirIsaac.EditorTools
{
    /// <summary>Switch the game language while playing, to review es, en and fr texts.</summary>
    public static class LanguageMenu
    {
        const string Root = "Sir Isaac/Language/";

        [MenuItem(Root + "Español", priority = 40)] static void Spanish() => Set("es");
        [MenuItem(Root + "English", priority = 41)] static void English() => Set("en");
        [MenuItem(Root + "Français", priority = 42)] static void French() => Set("fr");

        [MenuItem(Root + "Español", true)]
        [MenuItem(Root + "English", true)]
        [MenuItem(Root + "Français", true)]
        static bool CanSet() => EditorApplication.isPlaying && GlobalManager.I != null;

        static void Set(string lang) => GlobalManager.I.SetLanguage(lang);
    }
}
