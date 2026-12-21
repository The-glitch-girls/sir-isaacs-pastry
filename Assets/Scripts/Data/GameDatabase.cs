using System.Collections.Generic;
using UnityEngine;
using SirIsaac.Core;

namespace SirIsaac.Data
{
    /// <summary>
    /// Loads every JSON file once and exposes typed lists (ScriptableObjects
    /// created at runtime). Mirrors what GlobalManager.initialize_recipes and
    /// UILayer read in Godot.
    /// </summary>
    public static class GameDatabase
    {
        static List<RecipeDefinition> recipes;
        static List<IngredientDefinition> ingredients;
        static List<CharacterDefinition> characters;

        public static List<RecipeDefinition> AllRecipes
        {
            get
            {
                if (recipes == null)
                {
                    recipes = new List<RecipeDefinition>(16);
                    foreach (var r in DataLoader.ReadList("all_recipes")) recipes.Add(RecipeDefinition.FromJson(r.AsDict()));
                }
                return recipes;
            }
        }

        /// <summary>Recipes of a level from levels_recipes.json, in all_recipes order.</summary>
        public static List<RecipeDefinition> RecipesForLevel(string level)
        {
            var ids = DataLoader.ReadDict("levels_recipes").StrList(level);
            var result = new List<RecipeDefinition>();
            foreach (var r in AllRecipes) if (ids.Contains(r.id)) result.Add(r);
            return result;
        }

        public static RecipeDefinition FindRecipe(string id)
        {
            foreach (var r in AllRecipes) if (r.id == id) return r;
            return null;
        }

        public static List<IngredientDefinition> Ingredients
        {
            get
            {
                if (ingredients == null)
                {
                    ingredients = new List<IngredientDefinition>();
                    Add("ingredients", IngredientKind.Real);
                    Add("fake_ingredients", IngredientKind.Fake);
                    Add("gravitational_ingredients", IngredientKind.Gravitational);
                }
                return ingredients;
            }
        }

        static void Add(string file, IngredientKind kind)
        {
            foreach (var i in DataLoader.ReadList(file)) ingredients.Add(IngredientDefinition.FromJson(i.AsDict(), kind));
        }

        public static List<IngredientDefinition> IngredientsOfKind(IngredientKind kind)
        {
            var result = new List<IngredientDefinition>();
            foreach (var i in Ingredients) if (i.kind == kind) result.Add(i);
            return result;
        }

        public static List<CharacterDefinition> Characters
        {
            get
            {
                if (characters == null)
                {
                    characters = new List<CharacterDefinition>();
                    foreach (var c in DataLoader.ReadDict("characters_moods").List("characters"))
                        characters.Add(CharacterDefinition.FromJson(c.AsDict()));
                }
                return characters;
            }
        }

        /// <summary>Customer combinations (character + mood + texts) as dictionaries.</summary>
        public static List<object> Combinations => DataLoader.ReadDict("characters_moods").List("combinations");
    }
}
