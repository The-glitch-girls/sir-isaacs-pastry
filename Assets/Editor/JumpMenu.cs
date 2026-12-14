using UnityEditor;
using SirIsaac.Game;

namespace SirIsaac.EditorTools
{
    /// <summary>Jump to a screen while playing, without going through the menus.</summary>
    public static class JumpMenu
    {
        const string Root = "Sir Isaac/Jump To/";

        [MenuItem(Root + "Main Menu", priority = 60)] static void MainMenu() => GameController.I.LoadMainMenu();
        [MenuItem(Root + "Day Select", priority = 61)] static void DaySelect() => GameController.I.LoadDaySelect();
        [MenuItem(Root + "Shop", priority = 62)] static void Shop() => GameController.I.LoadShop(-1);
        [MenuItem(Root + "Day 6 (Boss)", priority = 63)] static void BossDay() => GameController.I.StartDay(5);

        [MenuItem(Root + "Main Menu", true)]
        [MenuItem(Root + "Day Select", true)]
        [MenuItem(Root + "Shop", true)]
        [MenuItem(Root + "Day 6 (Boss)", true)]
        static bool CanJump() => EditorApplication.isPlaying && GameController.I != null;
    }
}
