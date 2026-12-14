using System.Collections.Generic;
using UnityEngine;
using SirIsaac.Core;

namespace SirIsaac.Game
{
    /// <summary>Unlocked days, best scores, coins and upgrades (user://progress.cfg).</summary>
    public partial class DayManager
    {
        /// <summary>How many days can be played, counting from the first.</summary>
        public int unlockedDays = 1;
        /// <summary>Best score per day id.</summary>
        public Dictionary<string, object> bestScores = new Dictionary<string, object>();
        readonly SaveStore progress = new SaveStore("progress.json");

        partial void InitProgress() => LoadProgress();

        /// <summary>Whether the day at idx can be played.</summary>
        public bool IsUnlocked(int idx) => idx < unlockedDays;

        /// <summary>Records a won day: keeps the best score, unlocks the next day and saves.</summary>
        public void CompleteCurrentDay(int score)
        {
            var day = GetDay();
            if (day.Count == 0) return;
            string id = day.Str("id");
            bestScores[id] = Mathf.Max(bestScores.Int(id, 0), score);
            unlockedDays = Mathf.Clamp(Mathf.Max(unlockedDays, currentDayIdx + 2), 1, days.Count);
            SaveProgress();
        }

        /// <summary>Best score of the day at idx (0 when never won).</summary>
        public int GetBestScore(int idx)
        {
            var day = GetDay(idx);
            return day.Count == 0 ? 0 : bestScores.Int(day.Str("id"), 0);
        }

        /// <summary>Whether the day at idx was won at least once.</summary>
        public bool IsCompleted(int idx)
        {
            var day = GetDay(idx);
            return day.Count > 0 && bestScores.ContainsKey(day.Str("id"));
        }

        /// <summary>Writes unlocks, best scores, tips and upgrades to progress.json.</summary>
        public void SaveProgress()
        {
            progress.SetValue("progress", "unlocked_days", unlockedDays);
            progress.SetValue("progress", "best_scores", bestScores);
            progress.SetValue("progress", "coins", coins);
            progress.SetValue("progress", "upgrades", upgradeLevels);
            progress.Save();
        }

        void LoadProgress()
        {
            if (!progress.Load()) return;
            unlockedDays = Mathf.Clamp(JsonExt.ToInt(progress.GetValue("progress", "unlocked_days", 1)), 1, Mathf.Max(days.Count, 1));
            bestScores = progress.GetValue("progress", "best_scores").AsDict();
            coins = JsonExt.ToInt(progress.GetValue("progress", "coins", 0));
            upgradeLevels = progress.GetValue("progress", "upgrades").AsDict();
        }
    }
}
