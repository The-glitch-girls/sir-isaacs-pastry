using System.Collections.Generic;
using UnityEngine;
using SirIsaac.Core;

namespace SirIsaac.Data
{
    /// <summary>Una receta de all_recipes.json.</summary>
    [CreateAssetMenu(menuName = "Sir Isaac/Receta", fileName = "Receta")]
    public class RecipeDefinition : ScriptableObject
    {
        public string id;
        public LocalizedText displayName;
        /// <summary>Ánimo del cliente que cura esta receta (sleepy, stressed, sad, annoyed).</summary>
        public string mood;
        public List<string> ingredients = new List<string>();
        public LocalizedText benefits;
        public LocalizedText riddle;

        public static RecipeDefinition FromJson(Dictionary<string, object> d)
        {
            var r = CreateInstance<RecipeDefinition>();
            r.id = d.Str("id");
            r.name = r.id;
            r.displayName = LocalizedText.From(d.Get("name"));
            r.mood = d.Str("mood");
            r.ingredients = d.StrList("ingredients");
            r.benefits = LocalizedText.From(d.Get("benefits"));
            r.riddle = LocalizedText.From(d.Get("riddle"));
            return r;
        }
    }
}
