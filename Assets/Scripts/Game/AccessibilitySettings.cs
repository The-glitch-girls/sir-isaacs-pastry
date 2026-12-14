using System;
using UnityEngine;
using SirIsaac.Core;

namespace SirIsaac.Game
{
    /// <summary>
    /// Player accessibility options, saved in settings.json: text size,
    /// reduced motion and colorblind-safe locked days. Not in the Godot
    /// original; added for the Unity port.
    /// </summary>
    public static class AccessibilitySettings
    {
        /// <summary>Text size steps offered in the settings menu.</summary>
        public static readonly float[] TextScales = { 1f, 1.15f, 1.3f };

        const string Section = "accessibility";
        static SaveStore store;
        static float textScale = 1f;
        static bool reducedMotion;
        static bool colorblindLocks = true;

        /// <summary>Raised after any option changes.</summary>
        public static event Action Changed;

        /// <summary>Multiplier for every label's font size.</summary>
        public static float TextScale
        {
            get { EnsureLoaded(); return textScale; }
            set { EnsureLoaded(); textScale = Mathf.Clamp(value, 0.8f, 1.6f); Save(); }
        }

        /// <summary>Skips decorative motion: confetti, bounces, sways and entrance slides.</summary>
        public static bool ReducedMotion
        {
            get { EnsureLoaded(); return reducedMotion; }
            set { EnsureLoaded(); reducedMotion = value; Save(); }
        }

        /// <summary>Marks locked days with a pattern and text, not only with a darker color.</summary>
        public static bool ColorblindLocks
        {
            get { EnsureLoaded(); return colorblindLocks; }
            set { EnsureLoaded(); colorblindLocks = value; Save(); }
        }

        /// <summary>Rereads settings.json, e.g. after tests redirect the save folder.</summary>
        public static void Reload()
        {
            store = new SaveStore("settings.json");
            store.Load();
            textScale = Mathf.Clamp(JsonExt.ToFloat(store.GetValue(Section, "text_scale", 1f)), 0.8f, 1.6f);
            reducedMotion = store.GetValue(Section, "reduced_motion", false) is bool rm && rm;
            colorblindLocks = !(store.GetValue(Section, "colorblind_locks", true) is bool cl) || cl;
        }

        /// <summary>Font size scaled by the text size option.</summary>
        public static int Scale(int baseSize) => Mathf.Max(1, Mathf.RoundToInt(baseSize * TextScale));

        static void EnsureLoaded()
        {
            if (store == null) Reload();
        }

        static void Save()
        {
            store.SetValue(Section, "text_scale", textScale);
            store.SetValue(Section, "reduced_motion", reducedMotion);
            store.SetValue(Section, "colorblind_locks", colorblindLocks);
            store.Save();
            Changed?.Invoke();
        }
    }
}
