using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using SirIsaac.Data;

namespace SirIsaac.Tests
{
    public class IngredientLoopTests
    {
        TestEnv env;
        readonly List<string> recipe = new List<string> { "ing_001", "ing_002", "ing_003" };

        [SetUp]
        public void SetUp()
        {
            env = new TestEnv();
            env.Global.fakeIngredients.Clear();
            env.Global.fakeIngredients.Add(Ingredient("fake_1", IngredientKind.Fake));
            env.Global.gravitationalIngredients.Clear();
            env.Global.gravitationalIngredients.Add(Ingredient("grav_1", IngredientKind.Gravitational));
        }

        [TearDown] public void TearDown() => env.Dispose();

        static IngredientDefinition Ingredient(string id, IngredientKind kind)
        {
            var i = ScriptableObject.CreateInstance<IngredientDefinition>();
            i.id = id;
            i.kind = kind;
            return i;
        }

        static int Count(List<string> list, string id) => list.FindAll(x => x == id).Count;

        [Test]
        public void LoopKeepsEveryRecipeIngredient()
        {
            env.Days.currentDayIdx = 0;
            var loop = env.Days.BuildIngredientLoop(recipe, 20);
            foreach (var id in recipe) CollectionAssert.Contains(loop, id);
        }

        [Test]
        public void LoopIsFilledUpToThePoolSize()
        {
            env.Days.currentDayIdx = 0;
            Assert.AreEqual(20, env.Days.BuildIngredientLoop(recipe, 20).Count);
        }

        [Test]
        public void LoopAddsTheDaysFakeCount()
        {
            env.Days.currentDayIdx = 1;
            var loop = env.Days.BuildIngredientLoop(recipe, 0);
            Assert.AreEqual(3, Count(loop, "fake_1"));
        }

        [Test]
        public void GravitationalIngredientsOnlyAfterLosingALife()
        {
            env.Days.currentDayIdx = 0;
            env.Global.lives = env.Global.maxLives;
            Assert.AreEqual(0, Count(env.Days.BuildIngredientLoop(recipe, 0), "grav_1"));
            env.Global.lives = env.Global.maxLives - 1;
            Assert.AreEqual(2, Count(env.Days.BuildIngredientLoop(recipe, 0), "grav_1"));
        }
    }
}
