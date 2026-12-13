using System.Collections.Generic;
using UnityEngine;
using SirIsaac.Core;

namespace SirIsaac.Data
{
    /// <summary>Un personaje de characters_moods.json → "characters".</summary>
    [CreateAssetMenu(menuName = "Sir Isaac/Personaje", fileName = "Personaje")]
    public class CharacterDefinition : ScriptableObject
    {
        public string id;
        public LocalizedText displayName;
        public LocalizedText specialty;
        /// <summary>female / male: elige las voces de sfx/characters.</summary>
        public string genre;
        public LocalizedText description;

        public static CharacterDefinition FromJson(Dictionary<string, object> d)
        {
            var c = CreateInstance<CharacterDefinition>();
            c.id = d.Str("id");
            c.name = c.id;
            c.displayName = LocalizedText.From(d.Get("name"));
            c.specialty = LocalizedText.From(d.Get("specialty"));
            c.genre = d.Str("genre");
            c.description = LocalizedText.From(d.Get("description"));
            return c;
        }
    }
}
