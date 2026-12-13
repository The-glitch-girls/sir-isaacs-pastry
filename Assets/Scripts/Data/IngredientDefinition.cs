using System.Collections.Generic;
using UnityEngine;
using SirIsaac.Core;

namespace SirIsaac.Data
{
    public enum IngredientKind { Real, Fake, Gravitational }

    /// <summary>Un ingrediente de ingredients.json, fake_ingredients.json o gravitational_ingredients.json.</summary>
    [CreateAssetMenu(menuName = "Sir Isaac/Ingrediente", fileName = "Ingrediente")]
    public class IngredientDefinition : ScriptableObject
    {
        public string id;
        public LocalizedText displayName;
        public string category;
        public LocalizedText description;
        public IngredientKind kind;

        public string SpritePath => "Art/pastry/ingredients/" + id;

        public static IngredientDefinition FromJson(Dictionary<string, object> d, IngredientKind kind)
        {
            var i = CreateInstance<IngredientDefinition>();
            i.id = d.Str("id");
            i.name = i.id;
            i.displayName = LocalizedText.From(d.Get("name"));
            i.category = d.Str("category");
            i.description = LocalizedText.From(d.Get("description"));
            i.kind = kind;
            return i;
        }
    }
}
