using System.Collections.Generic;
using UnityEngine;
using SirIsaac.Core;

namespace SirIsaac.Data
{
    /// <summary>
    /// One café day from days.json. Typed view for the editor; the original
    /// dictionary stays in Raw so DayManager can read any key with a default,
    /// exactly like DayManager.get_value() in Godot.
    /// </summary>
    [CreateAssetMenu(menuName = "Sir Isaac/Day", fileName = "Day")]
    public class DayDefinition : ScriptableObject
    {
        public string id;
        public string icon = "ing_002";
        public int customers = 4;
        public float time = 180f;
        public int lives = 4;
        public int maxLives = 4;
        public int fakeCount = 2;
        public int ingredientsPoolSize = 20;
        /// <summary>conveyor, reverse, wind, rain, float or mix.</summary>
        public string movement = "conveyor";
        public List<string> movements = new List<string>();
        public float baseDuration = 6f;
        public float speedIncrease = 0.8f;
        public float minDuration = 3f;
        public float spawnInterval = 0.6f;
        public float patience;
        public int doubleOrders;
        public bool characterRules;
        public int tip;
        public string tint = "#ffffff";
        public LocalizedText title;
        public LocalizedText description;
        public bool hasBoss;

        [System.NonSerialized] public Dictionary<string, object> Raw = new Dictionary<string, object>();

        public static DayDefinition FromJson(Dictionary<string, object> d)
        {
            var day = CreateInstance<DayDefinition>();
            day.Raw = d;
            day.id = d.Str("id");
            day.name = day.id;
            day.icon = d.Str("icon", "ing_002");
            day.customers = d.Int("customers", 4);
            day.time = d.Float("time", 180f);
            day.lives = d.Int("lives", 4);
            day.maxLives = d.Int("max_lives", 4);
            day.fakeCount = d.Int("fake_count", 2);
            day.ingredientsPoolSize = d.Int("ingredients_pool_size", 20);
            day.movement = d.Str("movement", "conveyor");
            day.movements = d.StrList("movements");
            day.baseDuration = d.Float("base_duration", 6f);
            day.speedIncrease = d.Float("speed_increase", 0.8f);
            day.minDuration = d.Float("min_duration", 3f);
            day.spawnInterval = d.Float("spawn_interval", 0.6f);
            day.patience = d.Float("patience", 0f);
            day.doubleOrders = d.Int("double_orders", 0);
            day.characterRules = d.Bool("character_rules", false);
            day.tip = d.Int("tip", 0);
            day.tint = d.Str("tint", "#ffffff");
            day.title = LocalizedText.From(d.Get("title"));
            day.description = LocalizedText.From(d.Get("description"));
            day.hasBoss = d.Dict("boss").Count > 0;
            return day;
        }
    }
}
