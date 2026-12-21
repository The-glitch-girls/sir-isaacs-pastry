using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SirIsaac.Core;
using SirIsaac.Data;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>Ingredients crossing the table with the day's gravity.</summary>
    public partial class PastryLevel
    {
        readonly List<TableIngredient> activeIngredients = new List<TableIngredient>(16);
        readonly List<TableIngredient> releaseBuffer = new List<TableIngredient>(16);
        readonly List<Tween> activeTweens = new List<Tween>(16);
        RectTransform ingredientsContainer;
        ComponentPool<TableIngredient> ingredientPool;
        bool minigameActive;
        int totalIngredientsNeeded;
        List<string> currentRecipeIngredients = new List<string>();

        static readonly Dictionary<string, string> GravitationalMap = new Dictionary<string, string>
        {
            { "ing_002", "ing_202" }, { "ing_005", "ing_205" }, { "ing_007", "ing_207" },
        };

        public void StartIngredientsOnTable(RecipeDefinition recipe, List<string> loop)
        {
            totalIngredientsNeeded = recipe.ingredients.Count;
            currentRecipeIngredients = new List<string>(recipe.ingredients);

            if (ingredientsContainer == null) ingredientsContainer = UIFactory.Full(Root, "IngredientsContainer");
            ingredientsContainer.SetAsLastSibling();
            ClearIngredients();
            CreateMinigameUI();

            float startX = -100f;
            float endX = Stage.Width + 100f;
            const float tableY = 540f;

            // Speed by day and customer (first customer slower, last ones faster)
            var dm = DayManager.I;
            float baseDuration = JsonExt.ToFloat(dm.GetValue("base_duration", 6f));
            float speedIncrease = JsonExt.ToFloat(dm.GetValue("speed_increase", 0.8f));
            float minDuration = JsonExt.ToFloat(dm.GetValue("min_duration", 3f));
            float duration = Mathf.Max(minDuration, baseDuration - currentCustomerIndex * speedIncrease);
            float spawnInterval = JsonExt.ToFloat(dm.GetValue("spawn_interval", 0.6f));
            // Ada's quirk: ingredients pass slower
            string charId = GlobalManager.I.currentCustomer.Str("character_id");
            duration *= JsonExt.ToFloat(dm.GetRule(charId, "speed_mult", 1f));
            // "Slow gear" upgrade
            duration *= 1f + dm.UpgradeEffect("speed_mult");

            float radius = 45f * (1f + dm.UpgradeEffect("grab_mult"));
            for (int i = 0; i < loop.Count; i++)
            {
                var ingredient = SpawnIngredient(loop[i], radius);
                if (ingredient == null) continue;
                ingredient.Pressed += OnTableIngredientClicked;
                activeIngredients.Add(ingredient);

                // Start and movement by the day's gravity ("mix" days pick per ingredient)
                string movement = dm.PickMovement();
                var startPos = IngredientStartPos(startX, endX, tableY, movement);
                ingredient.Root.SetCenter(startPos);
                TintIngredientForDay(ingredient, movement);

                var tween = AnimateIngredient(ingredient, i, startPos, startX, endX, tableY, duration, spawnInterval, movement);
                activeTweens.Add(tween);
                if (i == loop.Count - 1) tween.Finished += OnLastIngredientFinished;
            }

            float total = duration + spawnInterval * (loop.Count - 1);
            StartProgressBarTimer(total);
            minigameActive = true;
            CreateRecipeDisplay();
        }

        // ============ THE DAY'S GRAVITY ============
        // movement in days.json: conveyor | reverse | wind | rain | float

        Vector2 IngredientStartPos(float startX, float endX, float tableY, string movement)
        {
            switch (movement)
            {
                case "reverse": return new Vector2(endX, tableY + Random.Range(-60f, 40f));
                case "rain": return new Vector2(FreeColumnX(80f, Stage.Width - 240f), -80f);
                case "float": return new Vector2(FreeColumnX(100f, Stage.Width - 240f), Stage.Height + 80f);
                default: return new Vector2(startX, tableY + Random.Range(-60f, 40f));
            }
        }

        /// <summary>
        /// Random x outside the HUD band (hearts and clock) so what falls or
        /// rises does not cross the time; the recipe sits on the right.
        /// </summary>
        static float FreeColumnX(float minX, float maxX)
        {
            float hudMin = 380f, hudMax = 780f;
            if (UILayer.I != null)
            {
                var span = UILayer.I.HudSpan;
                hudMin = span.x;
                hudMax = span.y;
            }
            // Margin: the sprite is ~90 px and "float" drifts up to 25 px
            hudMin -= 75f;
            hudMax += 75f;
            float left = Mathf.Max(0f, hudMin - minX);
            float right = Mathf.Max(0f, maxX - hudMax);
            if (left + right <= 0f) return Random.Range(minX, maxX);
            float t = Random.Range(0f, left + right);
            return t < left ? minX + t : hudMax + (t - left);
        }

        Tween AnimateIngredient(TableIngredient ing, int i, Vector2 startPos, float startX, float endX, float tableY,
            float duration, float spawnInterval, string movement)
        {
            var rt = ing.Root;
            var tween = Runner.Tween(ing);
            if (i > 0) tween.Interval(spawnInterval * i);
            switch (movement)
            {
                case "reverse":
                    tween.CenterX(rt, startX, duration).SetTrans(Trans.Linear);
                    break;
                case "wind":
                {
                    // Gusts: vertical zigzag while crossing the table
                    const int steps = 4;
                    for (int step = 1; step <= steps; step++)
                    {
                        float x = Mathf.Lerp(startX, endX, (float)step / steps);
                        float y = tableY + (step % 2 == 1 ? -110f : 60f) + Random.Range(-25f, 25f);
                        tween.Center(rt, new Vector2(x, y), duration / steps).SetTrans(Trans.Sine).SetEase(Ease.InOut);
                    }
                    break;
                }
                case "rain":
                {
                    // Falls accelerating, bounces on the table and slides
                    float landY = tableY + Random.Range(-30f, 40f);
                    tween.CenterY(rt, landY, duration * 0.45f).SetTrans(Trans.Quad).SetEase(Ease.In);
                    tween.CenterY(rt, landY - 50f, duration * 0.12f).SetTrans(Trans.Quad).SetEase(Ease.Out);
                    tween.CenterY(rt, landY, duration * 0.12f).SetTrans(Trans.Quad).SetEase(Ease.In);
                    tween.CenterX(rt, startPos.x + Random.Range(-120f, 120f), duration * 0.31f).SetTrans(Trans.Sine);
                    break;
                }
                case "float":
                {
                    // Inverted gravity: rises with a slight sway
                    float half = duration * 0.5f;
                    tween.Center(rt, new Vector2(startPos.x + Random.Range(-25f, 25f), tableY), half).SetTrans(Trans.Sine).SetEase(Ease.Out);
                    tween.Center(rt, new Vector2(startPos.x + Random.Range(-25f, 25f), -100f), half).SetTrans(Trans.Quad).SetEase(Ease.In);
                    break;
                }
                default:
                    tween.CenterX(rt, endX, duration).SetTrans(Trans.Linear);
                    break;
            }
            // Like Godot, the list keeps the reference: only a click removes it
            tween.Callback(() => ReleaseIngredient(ing));
            return tween;
        }

        // ============ POOL ============

        /// <summary>A table ingredient from the pool, set up as the given id.</summary>
        TableIngredient SpawnIngredient(string id, float radius)
        {
            var tex = Assets.Ingredient(id);
            if (tex == null) return null;
            if (ingredientPool == null)
            {
                var storage = UIFactory.Rect(Root, "IngredientPool");
                storage.gameObject.SetActive(false);
                ingredientPool = new ComponentPool<TableIngredient>(storage, TableIngredient.CreateEmpty);
            }
            var ing = ingredientPool.Get(ingredientsContainer);
            ing.Setup(id, tex, 0.4f, radius);
            return ing;
        }

        /// <summary>Stops the ingredient's tweens and keeps it for the next recipe.</summary>
        void ReleaseIngredient(TableIngredient ing)
        {
            if (ing == null) return;
            Runner.KillTweensOf(ing);
            if (ingredientPool != null) ingredientPool.Release(ing);
            else Destroy(ing.gameObject);
        }

        /// <summary>Slight recolor of the ingredients by the day's gravity.</summary>
        static void TintIngredientForDay(TableIngredient ing, string movement)
        {
            Color c;
            switch (movement)
            {
                case "reverse": c = new Color(1f, 0.96f, 0.88f); break;
                case "wind": c = new Color(0.92f, 1f, 0.9f); break;
                case "rain": c = new Color(0.88f, 0.93f, 1f); break;
                case "float": c = new Color(0.96f, 0.88f, 1f); break;
                default: c = Color.white; break;
            }
            ing.sprite.color = c;
        }

        // ============ COLLECTING ============

        bool IsIngredientValid(string id)
        {
            if (currentRecipeIngredients.Contains(id)) return true;
            foreach (var normal in currentRecipeIngredients)
                if (GravitationalMap.TryGetValue(normal, out var grav) && grav == id) return true;
            return false;
        }

        /// <summary>Gravitational ingredients count as their normal version.</summary>
        static string NormalizeIngredientId(string id)
        {
            foreach (var kv in GravitationalMap) if (kv.Value == id) return kv.Key;
            return id;
        }

        void OnTableIngredientClicked(TableIngredient ing)
        {
            if (ing == null || !activeIngredients.Contains(ing)) return;
            var gm = GlobalManager.I;
            var pos = ing.Root.GetCenter();
            if (IsIngredientValid(ing.id))
            {
                AudioManager.I.PlayCollectIngredient();
                CreateCollectEffect(pos);
                string normalized = NormalizeIngredientId(ing.id);
                gm.collectedIngredients.Add(normalized);
                UpdateRecipeCheckmark(normalized);
            }
            else
            {
                // Wrong ingredient: only a 5 second penalty, not added
                AudioManager.I.PlayWrongRecipe();
                CreateWrongIngredientEffect(pos);
                gm.ApplyPenalty(5f);
            }

            // Both disappear
            var t = Runner.Tween(ing);
            t.Scale(ing.Root, new Vector2(1.5f, 1.5f), 0.1f);
            t.Alpha(ing, 0f, 0.15f);
            t.Callback(() => ReleaseIngredient(ing));
            activeIngredients.Remove(ing);
            UpdateIngredientsCounter();

            if (activeIngredients.Count == 0 && gm.collectedIngredients.Count < totalIngredientsNeeded)
            {
                // Out of ingredients without completing the recipe
                minigameActive = false;
                ClearMinigameUI();
                IngredientsTimeout?.Invoke();
                return;
            }

            if (gm.collectedIngredients.Count >= totalIngredientsNeeded) AutoPrepareDish();
        }

        void ClearIngredients()
        {
            foreach (var t in activeTweens) t.Kill();
            activeTweens.Clear();
            foreach (var ing in activeIngredients) ReleaseIngredient(ing);
            activeIngredients.Clear();
            if (ingredientsContainer != null)
            {
                // Ingredients that already left the table are pooled too
                releaseBuffer.Clear();
                ingredientsContainer.GetComponentsInChildren(true, releaseBuffer);
                for (int i = 0; i < releaseBuffer.Count; i++) ReleaseIngredient(releaseBuffer[i]);
                releaseBuffer.Clear();
                UIFactory.Clear(ingredientsContainer);
            }
        }

        void OnLastIngredientFinished()
        {
            if (!minigameActive) return;
            minigameActive = false;
            ClearMinigameUI();
            IngredientsTimeout?.Invoke();
        }

        void AutoPrepareDish()
        {
            if (!minigameActive) return;
            var gm = GlobalManager.I;
            AudioManager.I.PlayClick();
            gm.recipeStarted = true;
            minigameActive = false;
            ClearIngredients();
            ClearMinigameUI();

            // Double order: another round of ingredients before cooking
            portionsRemaining--;
            var chain = gm.currentCustomer.List("recipe_chain");
            if (chain.Count > 0 && portionsRemaining == portionsTotal - 1)
            {
                bossFirstCollected.Clear();
                bossFirstCollected.AddRange(gm.collectedIngredients);
            }
            if (portionsRemaining > 0)
            {
                StartCoroutine(StartNextPortion());
                return;
            }
            // Boss: her own (first) recipe is judged; the others were completed
            if (chain.Count > 0) gm.collectedIngredients = new List<string>(bossFirstCollected);

            GameController.I.MakeNewtonCook();
        }

        IEnumerator StartNextPortion()
        {
            var gm = GlobalManager.I;
            gm.collectedIngredients.Clear();
            if (currentCustomer != null) CreateCelebrationEffect(currentCustomer.Root.GetCenter());
            yield return Runner.Wait(0.8f);
            var recipe = gm.selectedRecipeData;
            // Boss: her recipe_chain comes after her own recipe
            var chain = gm.currentCustomer.List("recipe_chain");
            int chainIdx = portionsTotal - portionsRemaining - 1;
            if (chainIdx >= 0 && chainIdx < chain.Count)
            {
                var chained = FindRecipe(JsonExt.ToStr(chain[chainIdx]));
                if (chained != null) recipe = chained;
            }
            if (recipe == null) yield break;
            var loop = DayManager.I.BuildIngredientLoop(recipe.ingredients, gm.ingredientsArraySize);
            StartIngredientsOnTable(recipe, loop);
        }

        public void StopIngredientsMinigame()
        {
            minigameActive = false;
            ClearIngredients();
            ClearMinigameUI();
        }

        static RecipeDefinition FindRecipe(string id)
        {
            foreach (var r in GlobalManager.I.currentLevelRecipes) if (r.id == id) return r;
            return null;
        }
    }
}
