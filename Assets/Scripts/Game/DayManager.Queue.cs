using System.Collections.Generic;
using UnityEngine;
using SirIsaac.Core;

namespace SirIsaac.Game
{
    /// <summary>The day's customer queue, double orders and the boss.</summary>
    public partial class DayManager
    {
        /// <summary>
        /// Builds the day's queue, repeating characters when there are more
        /// customers than combinations (never the same one twice in a row).
        /// </summary>
        public List<Dictionary<string, object>> BuildCustomerQueue(List<object> combinations)
        {
            var day = GetDay();
            int count = day.Int("customers", combinations.Count);
            var boss = day.Dict("boss");
            if (boss.Count > 0) count -= 1; // the boss is the last customer of the day
            var visitTexts = day.Dict("visit_texts");
            var queue = new List<Dictionary<string, object>>(16);
            var seen = new HashSet<string>();
            if (combinations.Count == 0) return queue;

            while (queue.Count < count)
            {
                var round = new List<object>(combinations);
                round.Shuffle();
                if (queue.Count > 0 && round.Count > 1 &&
                    round[0].AsDict().Str("character_id") == queue.Last().Str("character_id"))
                {
                    round.Add(round[0]);
                    round.RemoveAt(0);
                }
                foreach (var combo in round)
                {
                    if (queue.Count >= count) break;
                    var customer = combo.AsDict().DeepCopy();
                    string charId = customer.Str("character_id");
                    // The first visit of the day uses the day's own line
                    if (visitTexts.ContainsKey(charId) && !seen.Contains(charId))
                        customer["texts"] = visitTexts.Dict(charId).DeepCopy();
                    seen.Add(charId);
                    customer["portions"] = 1;
                    queue.Add(customer);
                }
            }

            AddDoubleOrders(queue, day);

            if (boss.Count > 0)
            {
                var bossCustomer = BuildBoss(boss, combinations);
                if (bossCustomer.Count > 0)
                {
                    // Keep the boss from arriving right after her regular self
                    string bossChar = bossCustomer.Str("character_id");
                    if (queue.Count > 1 && queue.Last().Str("character_id") == bossChar)
                    {
                        for (int i = queue.Count - 2; i >= 0; i--)
                        {
                            if (queue[i].Str("character_id") == bossChar) continue;
                            (queue[i], queue[queue.Count - 1]) = (queue[queue.Count - 1], queue[i]);
                            break;
                        }
                    }
                    queue.Add(bossCustomer);
                }
            }
            return queue;
        }

        /// <summary>Double orders: some customers ask for another portion to go.</summary>
        void AddDoubleOrders(List<Dictionary<string, object>> queue, Dictionary<string, object> day)
        {
            int doubles = Mathf.Min(day.Int("double_orders", 0), queue.Count);
            var idxs = new List<int>();
            for (int i = 0; i < queue.Count; i++) idxs.Add(i);
            idxs.Shuffle();
            for (int i = 0; i < doubles; i++)
            {
                var customer = queue[idxs[i]];
                customer["portions"] = 2;
                var texts = customer.Dict("texts");
                foreach (var lang in new List<string>(texts.Keys))
                    texts[lang] = JsonExt.ToStr(texts[lang]) + " " + doubleOrderText.Str(lang);
            }
        }

        /// <summary>
        /// The boss: an existing character, bigger and recolored, who orders her
        /// recipe and then the ones in recipe_chain, one after another.
        /// </summary>
        Dictionary<string, object> BuildBoss(Dictionary<string, object> boss, List<object> combinations)
        {
            foreach (var c in combinations)
            {
                var combo = c.AsDict();
                if (combo.Str("character_id") != boss.Str("character_id")) continue;
                var customer = combo.DeepCopy();
                customer["boss"] = true;
                customer["texts"] = (boss.ContainsKey("texts") ? boss.Dict("texts") : customer.Dict("texts")).DeepCopy();
                customer["boss_name"] = boss.Dict("name");
                var chain = new List<object>(boss.List("recipe_chain"));
                customer["recipe_chain"] = chain;
                customer["portions"] = 1 + chain.Count;
                customer["boss_scale"] = boss.Float("scale", 1f);
                customer["boss_tint"] = boss.Str("tint", "#ffffff");
                customer["boss_hue_shift"] = boss.Float("hue_shift", 0f);
                customer["boss_patience_mult"] = boss.Float("patience_mult", 1f);
                return customer;
            }
            Debug.LogError("Boss character does not exist: " + boss.Str("character_id"));
            return new Dictionary<string, object>();
        }
    }
}
