using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Game;

namespace SirIsaac.UI
{
    /// <summary>
    /// Keeps a label's font size multiplied by the text size option. Callers
    /// that change fontSize after creation call Refresh so no per-frame polling is needed.
    /// </summary>
    [RequireComponent(typeof(Text))]
    public class TextScaler : MonoBehaviour
    {
        Text text;
        int baseSize;
        int applied = -1;

        void Awake() => text = GetComponent<Text>();

        void OnEnable()
        {
            AccessibilitySettings.Changed += Apply;
            Apply();
        }

        void OnDisable() => AccessibilitySettings.Changed -= Apply;

        /// <summary>Updates the base size and reapplies accessibility scaling when fontSize is changed directly.</summary>
        public static void Refresh(Text label)
        {
            if (label == null) return;
            var scaler = label.GetComponent<TextScaler>();
            if (scaler != null) scaler.Apply();
        }

        public void Apply()
        {
            if (text == null) text = GetComponent<Text>();
            if (text == null) return;
            if (text.fontSize != applied) baseSize = text.fontSize;
            applied = AccessibilitySettings.Scale(baseSize);
            text.fontSize = applied;
        }
    }
}
