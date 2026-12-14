using UnityEditor;
using UnityEngine;

namespace SirIsaac.EditorTools
{
    /// <summary>Validates days.json every time Unity imports it.</summary>
    public class DaysJsonPostprocessor : AssetPostprocessor
    {
        public const string DaysPath = "Assets/Resources/Data/days.json";

        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            foreach (var path in imported)
            {
                if (path != DaysPath) continue;
                var errors = DaysValidatorMenu.Run();
                if (errors.Count > 0) Debug.LogWarning("[days.json] " + errors.Count + " problem(s) after import");
            }
        }
    }
}
