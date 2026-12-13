using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using SirIsaac.Core;
using SirIsaac.Game;

namespace SirIsaac.EditorTools
{
    /// <summary>Menu item that checks Resources/Data/days.json.</summary>
    public static class DaysValidatorMenu
    {
        public const string MenuPath = "Sir Isaac/Validate days.json";

        [MenuItem(MenuPath, priority = 0)]
        public static void ValidateFromMenu()
        {
            var errors = Run();
            if (errors.Count == 0)
            {
                EditorUtility.DisplayDialog("days.json", "days.json is valid.", "OK");
                return;
            }
            EditorUtility.DisplayDialog("days.json", errors.Count + " problem(s) found. See the Console for details.", "OK");
        }

        /// <summary>Validates days.json, checking icons against the imported sprites, and logs each problem.</summary>
        public static List<string> Run()
        {
            DataLoader.ClearCache();
            var errors = DaysValidator.Validate(DataLoader.ReadDict("days"),
                id => Resources.Load<Sprite>("Art/pastry/ingredients/" + id) != null);
            foreach (var e in errors) Debug.LogError("[days.json] " + e);
            if (errors.Count == 0) Debug.Log("[days.json] valid: " + DataLoader.ReadDict("days").List("days").Count + " days");
            return errors;
        }
    }
}
