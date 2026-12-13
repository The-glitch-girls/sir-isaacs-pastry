using System.Collections.Generic;
using UnityEngine;
using SirIsaac.Core;

namespace SirIsaac.Data
{
    /// <summary>Una mejora de la tienda de Newton (upgrades.json).</summary>
    [CreateAssetMenu(menuName = "Sir Isaac/Mejora", fileName = "Mejora")]
    public class UpgradeDefinition : ScriptableObject
    {
        public string id;
        public string icon;
        public int maxLevel = 1;
        public List<int> costs = new List<int>();
        /// <summary>Efecto por nivel: patience_mult, speed_mult, grab_mult o extra_lives.</summary>
        public List<string> effectKeys = new List<string>();
        public List<float> effectValues = new List<float>();
        public LocalizedText displayName;
        public LocalizedText description;

        public float Effect(string key)
        {
            int i = effectKeys.IndexOf(key);
            return i < 0 ? 0f : effectValues[i];
        }

        public static UpgradeDefinition FromJson(Dictionary<string, object> d)
        {
            var u = CreateInstance<UpgradeDefinition>();
            u.id = d.Str("id");
            u.name = u.id;
            u.icon = d.Str("icon", "ing_002");
            foreach (var c in d.List("costs")) u.costs.Add(JsonExt.ToInt(c));
            u.maxLevel = d.Int("max_level", u.costs.Count);
            foreach (var kv in d.Dict("effect"))
            {
                u.effectKeys.Add(kv.Key);
                u.effectValues.Add(JsonExt.ToFloat(kv.Value));
            }
            u.displayName = LocalizedText.From(d.Get("name"));
            u.description = LocalizedText.From(d.Get("description"));
            return u;
        }
    }
}
