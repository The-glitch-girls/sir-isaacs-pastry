using System;
using System.Collections.Generic;
using UnityEngine;
using SirIsaac.Core;

namespace SirIsaac.Game
{
    /// <summary>Tips and the upgrade shop between days.</summary>
    public partial class DayManager
    {
        public event Action<int> TipsChanged;

        public int coins;
        public int tipsToday;
        public Dictionary<string, object> upgradeLevels = new Dictionary<string, object>();
        public List<Dictionary<string, object>> upgrades = new List<Dictionary<string, object>>();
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

        public struct Tip
        {
            public int amount;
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

        public void AddCoins(int amount)
        {
            coins = Mathf.Max(0, coins + amount);
            TipsChanged?.Invoke(coins);
            SaveProgress();
        }

        public Dictionary<string, object> GetUpgrade(string id)
        {
            foreach (var u in upgrades) if (u.Str("id") == id) return u;
            return new Dictionary<string, object>();
        }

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
