using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Game;

namespace SirIsaac.UI
{
    /// <summary>
    /// Keeps a label's font size multiplied by the text size option. Code may
    /// change fontSize at any time; the new value becomes the base size.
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

        void LateUpdate()
        {
            if (text.fontSize != applied) Apply();
        }

        void Apply()
        {
            if (text == null) return;
            if (text.fontSize != applied) baseSize = text.fontSize;
            applied = AccessibilitySettings.Scale(baseSize);
            text.fontSize = applied;
        }
    }
}
