using System;
using System.Collections.Generic;
using UnityEngine;
using SirIsaac.Core;

namespace SirIsaac.Game
{
    /// <summary>
    /// Café days: reads Data/days.json and keeps the player's progress.
    /// Adding a day only needs a new entry in days.json.
    /// Port of day_manager.gd, split by topic into partial files.
    /// </summary>
    public partial class DayManager : MonoBehaviour
    {
        /// <summary>The single instance, created by GameRoot.</summary>
        public static DayManager I { get; private set; }

        /// <summary>Days of days.json, in play order.</summary>
        public List<Dictionary<string, object>> days = new List<Dictionary<string, object>>();
        /// <summary>Per-character quirks (days.json → character_rules).</summary>
        public Dictionary<string, object> characterRules = new Dictionary<string, object>();
        /// <summary>Text appended to a customer's order for double orders, per language.</summary>
        public Dictionary<string, object> doubleOrderText = new Dictionary<string, object>();
        /// <summary>Index of the day being played or about to start.</summary>
        public int currentDayIdx;

        /// <summary>Creates the manager under parent, loads days.json, upgrades and saved progress.</summary>
        public static DayManager Create(Transform parent)
        {
            var go = new GameObject("DayManager");
            go.transform.SetParent(parent, false);
            I = go.AddComponent<DayManager>();
            I.LoadDays();
            I.Init();
            return I;
        }

        partial void InitShop();
        partial void InitProgress();

        void Init()
        {
            InitShop();
            InitProgress();
        }

        void LoadDays()
        {
            var data = DataLoader.ReadDict("days");
            if (!data.ContainsKey("days"))
            {
                Debug.LogError("days.json has no 'days' section");
                return;
            }
            days.Clear();
            foreach (var d in data.List("days")) days.Add(d.AsDict());
            characterRules = data.Dict("character_rules");
            doubleOrderText = data.Dict("double_order_text");
        }

        /// <summary>Number of days in days.json.</summary>
        public int DayCount => days.Count;

        /// <summary>Day at idx (current day when -1); empty when out of range.</summary>
        public Dictionary<string, object> GetDay(int idx = -1)
        {
            if (idx < 0) idx = currentDayIdx;
            if (idx < 0 || idx >= days.Count) return new Dictionary<string, object>();
            return days[idx];
        }

        /// <summary>A field of the current day, or fallback.</summary>
        public object GetValue(string key, object fallback = null) => GetDay().Get(key, fallback);

        /// <summary>A day's text field (title, description) in the current language.</summary>
        public string GetText(Dictionary<string, object> day, string key) => day.Dict(key).Tr(Texts.Lang);

        /// <summary>Day UI labels (menu_labels.json → "days").</summary>
        public string Label(string key) => Texts.Day(key);

        /// <summary>"Día 3" and the day's title on its own line, used by the HUD.</summary>
        public string GetFullTitle(int idx = -1)
        {
            if (idx < 0) idx = currentDayIdx;
            return Label("day") + " " + (idx + 1) + "\n" + GetText(GetDay(idx), "title");
        }

        /// <summary>Whether the current day is the last one.</summary>
        public bool IsLastDay => currentDayIdx >= days.Count - 1;

        // ============ DAY SETTINGS ============

        /// <summary>Applies the day's lives, time and number of ingredients.</summary>
        public void ApplyDaySettings()
        {
            var day = GetDay();
            if (day.Count == 0) return;
            var gm = GlobalManager.I;
            int extra = (int)UpgradeEffect("extra_lives");
            gm.maxLives = day.Int("max_lives", GameConfig.MaxLives) + extra;
            gm.lives = day.Int("lives", gm.maxLives - extra) + extra;
            tipsToday = 0;
            gm.timeLeft = day.Float("time", GameConfig.TimeLeft);
            gm.ingredientsArraySize = day.Int("ingredients_pool_size", GameConfig.IngredientsArraySize);
        }
    }
}
