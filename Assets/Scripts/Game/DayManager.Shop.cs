using System;
using System.Collections.Generic;
using UnityEngine;
using SirIsaac.Core;

namespace SirIsaac.Game
{
    /// <summary>Tips and the upgrade shop between days.</summary>
    public partial class DayManager
    {
        /// <summary>Raised with the new balance whenever tips are earned or spent.</summary>
        public event Action<int> TipsChanged;

        /// <summary>Tips the player can spend in the shop.</summary>
        public int coins;
        /// <summary>Tips earned during the current day.</summary>
        public int tipsToday;
        /// <summary>Bought level per upgrade id.</summary>
        public Dictionary<string, object> upgradeLevels = new Dictionary<string, object>();
        /// <summary>Upgrades of upgrades.json.</summary>
        public List<Dictionary<string, object>> upgrades = new List<Dictionary<string, object>>();
        /// <summary>Fast service rules (upgrades.json → tips).</summary>
        public Dictionary<string, object> tipRules = new Dictionary<string, object>();
        /// <summary>Day the main shop button opens (-1 = only pick a day).</summary>
        public int shopNextDay = -1;

        partial void InitShop()
        {
            var data = DataLoader.ReadDict("upgrades");
            upgrades.Clear();
            foreach (var u in data.List("upgrades")) upgrades.Add(u.AsDict());
            tipRules = data.Dict("tips");
        }

        /// <summary>A tip earned from one customer.</summary>
        public struct Tip
        {
            /// <summary>Tip amount, bonus included.</summary>
            public int amount;
            /// <summary>Whether the fast service bonus applied.</summary>
            public bool fast;
        }

        /// <summary>
        /// Tip of a served customer: the day's tip per portion, plus a bonus
        /// when served fast (before fast_seconds of waiting).
        /// </summary>
        public Tip EarnTip(float waitSeconds, int portions)
        {
            int baseTip = JsonExt.ToInt(GetValue("tip", 0)) * Mathf.Max(portions, 1);
            bool fast = waitSeconds <= tipRules.Float("fast_seconds", 12f);
            int amount = baseTip;
            if (fast) amount += Mathf.RoundToInt(baseTip * tipRules.Float("fast_bonus", 0.5f));
            AddCoins(amount);
            tipsToday += amount;
            return new Tip { amount = amount, fast = fast };
        }

        /// <summary>Adds (or with a negative amount, spends) tips, never below zero, and saves.</summary>
        public void AddCoins(int amount)
        {
            coins = Mathf.Max(0, coins + amount);
            TipsChanged?.Invoke(coins);
            SaveProgress();
        }

        static readonly Dictionary<string, object> EmptyUpgrade = new Dictionary<string, object>(0);

        /// <summary>The upgrade with this id, or an empty dictionary.</summary>
        public Dictionary<string, object> GetUpgrade(string id)
        {
            for (int i = 0; i < upgrades.Count; i++) if (upgrades[i].Str("id") == id) return upgrades[i];
            return EmptyUpgrade;
        }

        /// <summary>Bought level of an upgrade (0 when never bought).</summary>
        public int UpgradeLevel(string id) => upgradeLevels.Int(id, 0);

        /// <summary>Cost of the next level (-1 when maxed).</summary>
        public int UpgradeCost(string id)
        {
            var u = GetUpgrade(id);
            int lvl = UpgradeLevel(id);
            var costs = u.List("costs");
            if (u.Count == 0 || lvl >= u.Int("max_level", costs.Count) || lvl >= costs.Count) return -1;
            return JsonExt.ToInt(costs[lvl]);
        }

        /// <summary>Buys the next level when affordable; returns whether it was bought.</summary>
        public bool BuyUpgrade(string id)
        {
            int cost = UpgradeCost(id);
            if (cost < 0 || coins < cost) return false;
            upgradeLevels[id] = UpgradeLevel(id) + 1;
            AddCoins(-cost);
            return true;
        }

        /// <summary>Sum of every bought upgrade's effect (level × value).</summary>
        public float UpgradeEffect(string key)
        {
            float total = 0f;
            foreach (var u in upgrades)
            {
                var effect = u.Dict("effect");
                if (effect.ContainsKey(key)) total += effect.Float(key) * UpgradeLevel(u.Str("id"));
            }
            return total;
        }
    }
}
