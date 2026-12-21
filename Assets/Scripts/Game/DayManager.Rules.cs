using System.Collections.Generic;
using SirIsaac.Core;

namespace SirIsaac.Game
{
    /// <summary>Ingredient movement, the ingredient loop and per-character rules.</summary>
    public partial class DayManager
    {
        /// <summary>Movement of one ingredient: the day's, or a random one on "mix" days.</summary>
        public string PickMovement()
        {
            string movement = JsonExt.ToStr(GetValue("movement", "conveyor"));
            if (movement != GameConfig.MixMovement) return movement;
            var options = GetDay().StrList("movements");
            if (options.Count == 0) options.Add(GameConfig.Movements[0]);
            return options.PickRandom();
        }

        /// <summary>
        /// Ingredients that pass over the table: the recipe's, the day's fake
        /// objects (+ the customer's quirk) and gravitational ones after losing lives.
        /// </summary>
        public List<string> BuildIngredientLoop(List<string> baseIds, int baseLen)
        {
            var result = new List<string>(baseIds);
            var gm = GlobalManager.I;
            int fakeCount = JsonExt.ToInt(GetValue("fake_count", 2));
            string characterId = gm.currentCustomer.Str("character_id");
            fakeCount += JsonExt.ToInt(GetRule(characterId, "extra_fakes", 0));
            AddRandom(result, gm.fakeIngredients, fakeCount);

            if (gm.lives < gm.maxLives) AddRandom(result, gm.gravitationalIngredients, 2);

            while (result.Count < baseLen && baseIds.Count > 0) result.Add(baseIds.PickRandom());

            result.Shuffle();
            return result;
        }

        static void AddRandom(List<string> result, List<Data.IngredientDefinition> source, int count)
        {
            if (source.Count == 0) return;
            for (int i = 0; i < count; i++) result.Add(source.PickRandom().id);
        }

        // ============ PER-CHARACTER RULES ============

        /// <summary>Whether the current day enables character quirks.</summary>
        public bool RulesActive => GetDay().Bool("character_rules", false);

        /// <summary>A quirk value of a character on rule days, or fallback.</summary>
        public object GetRule(string characterId, string key, object fallback)
        {
            if (!RulesActive) return fallback;
            return characterRules.Dict(characterId).Get(key, fallback);
        }

        /// <summary>Quirk descriptions in the current language (empty when quirks are off).</summary>
        public List<string> GetRuleTexts()
        {
            var result = new List<string>(16);
            if (!RulesActive) return result;
            foreach (var kv in characterRules) result.Add(kv.Value.AsDict().Dict("text").Tr(Texts.Lang));
            return result;
        }

        /// <summary>Seconds a customer waits before leaving (0 = no limit).</summary>
        public float GetPatience(string characterId)
        {
            float patience = JsonExt.ToFloat(GetValue("patience", 0));
            if (patience <= 0) return 0f;
            patience *= 1f + UpgradeEffect("patience_mult");
            return patience * JsonExt.ToFloat(GetRule(characterId, "patience_mult", 1f));
        }
    }
}
