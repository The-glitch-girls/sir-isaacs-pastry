using System;
using System.Collections.Generic;
using SirIsaac.Core;
using UnityEngine;

namespace SirIsaac.Game
{
    /// <summary>
    /// Checks days.json before it reaches the game: required fields, sane
    /// numbers, known movements and texts in every language. The editor menu
    /// "Sir Isaac/Validate days.json" and the tests use it.
    /// </summary>
    public static class DaysValidator
    {
        public static readonly string[] Languages = { "es", "en", "fr" };

        static readonly string[] PositiveInts = { "customers", "time", "lives", "max_lives", "ingredients_pool_size" };
        static readonly string[] NonNegativeNumbers = { "fake_count", "tip", "patience", "double_orders", "spawn_interval", "base_duration", "min_duration" };

        /// <summary>Validates the days.json shipped in Resources/Data.</summary>
        public static List<string> ValidateShipped() => Validate(DataLoader.ReadDict("days"));

        /// <summary>Returns one message per problem; an empty list means the file is valid.</summary>
        /// <param name="data">Parsed days.json.</param>
        /// <param name="iconExists">Optional check that an ingredient icon exists.</param>
        public static List<string> Validate(Dictionary<string, object> data, Func<string, bool> iconExists = null)
        {
            var errors = new List<string>(16);
            if (data == null || !data.ContainsKey("days"))
            {
                errors.Add("days.json has no \"days\" list");
                return errors;
            }
            var days = data.List("days");
            if (days.Count == 0) errors.Add("days.json has no days");

            var ids = new HashSet<string>();
            for (int i = 0; i < days.Count; i++)
            {
                var day = days[i].AsDict();
                string where = "day " + (i + 1);
                string id = day.Str("id");
                if (id == "") errors.Add(where + ": missing id");
                else if (!ids.Add(id)) errors.Add(where + ": duplicate id " + id);
                if (id != "") where += " (" + id + ")";
                ValidateNumbers(day, where, errors);
                ValidateMovement(day, where, errors);
                ValidateTexts(day.Dict("title"), where + " title", errors);
                ValidateTexts(day.Dict("description"), where + " description", errors);
                if (day.ContainsKey("tint") && !ColorUtility.TryParseHtmlString(day.Str("tint"), out _))
                    errors.Add(where + ": tint " + day.Str("tint") + " is not a color");
                if (iconExists != null && day.ContainsKey("icon") && !iconExists(day.Str("icon")))
                    errors.Add(where + ": icon " + day.Str("icon") + " does not exist");
                if (day.ContainsKey("boss")) ValidateTexts(day.Dict("boss").Dict("name"), where + " boss name", errors);
            }

            foreach (var kv in data.Dict("character_rules"))
                ValidateTexts(kv.Value.AsDict().Dict("text"), "character rule " + kv.Key, errors);
            return errors;
        }

        static void ValidateNumbers(Dictionary<string, object> day, string where, List<string> errors)
        {
            foreach (var key in PositiveInts)
            {
                if (!day.ContainsKey(key)) errors.Add(where + ": missing " + key);
                else if (day.Float(key) <= 0f) errors.Add(where + ": " + key + " must be greater than 0");
            }
            foreach (var key in NonNegativeNumbers)
                if (day.ContainsKey(key) && day.Float(key) < 0f) errors.Add(where + ": " + key + " cannot be negative");

            if (day.Int("lives") > day.Int("max_lives"))
                errors.Add(where + ": lives cannot exceed max_lives");
            if (day.Int("double_orders") > day.Int("customers"))
                errors.Add(where + ": double_orders cannot exceed customers");
            if (day.ContainsKey("min_duration") && day.ContainsKey("base_duration") && day.Float("min_duration") > day.Float("base_duration"))
                errors.Add(where + ": min_duration cannot exceed base_duration");
        }

        static void ValidateMovement(Dictionary<string, object> day, string where, List<string> errors)
        {
            string movement = day.Str("movement", GameConfig.Movements[0]);
            if (movement == GameConfig.MixMovement)
            {
                var options = day.StrList("movements");
                if (options.Count == 0) errors.Add(where + ": mix days need a \"movements\" list");
                foreach (var m in options)
                    if (Array.IndexOf(GameConfig.Movements, m) < 0) errors.Add(where + ": unknown movement " + m);
            }
            else if (Array.IndexOf(GameConfig.Movements, movement) < 0)
            {
                errors.Add(where + ": unknown movement " + movement);
            }
        }

        static void ValidateTexts(Dictionary<string, object> texts, string where, List<string> errors)
        {
            foreach (var lang in Languages)
                if (string.IsNullOrEmpty(texts.Str(lang))) errors.Add(where + ": missing " + lang + " text");
        }
    }
}
