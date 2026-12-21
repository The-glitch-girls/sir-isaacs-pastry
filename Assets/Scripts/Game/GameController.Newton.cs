using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.Data;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>Newton's layer: the ready/cooking sprites and the minigame overlay slide.</summary>
    public partial class GameController
    {
        Stage newtonStage;
        RectTransform newtonLayer;
        RectTransform newtonReadySprite;
        RectTransform newtonMoodsSprite;
        Image newtonMoodsImage;

        static readonly Vector2 NewtonOriginalScale = new Vector2(0.22f, 0.22f);
        Vector2 newtonOriginalPos = new Vector2(978f, 472f);

        public MinigameOverlay currentMinigame;
        public bool isSuccess;

        /// <summary>Normal ingredient → gravitational versions.</summary>
        static readonly Dictionary<string, string[]> GravitationalEquivalents = new Dictionary<string, string[]>
        {
            { "ing_002", new[] { "ing_202" } }, // Apple → Falling Apple
            { "ing_005", new[] { "ing_205" } }, // Sugar → Gravity Sugar
            { "ing_007", new[] { "ing_207" } }, // Honey → Sticky Fall Honey
        };

        void BuildNewtonLayer()
        {
            newtonStage = Stage.Create("NewtonLayer", 10, transform);
            newtonLayer = newtonStage.Root;
            newtonMoodsSprite = NewSprite(newtonLayer, "NewtonMoodsSprite", Assets.Newton("newton_cooking"), new Vector2(804f, 471f), 0.22f, out newtonMoodsImage);
            newtonReadySprite = NewSprite(newtonLayer, "NewtonReadySprite", Assets.Newton("newton_ready"), newtonOriginalPos, 0.22f, out _);
            newtonStage.gameObject.SetActive(false);
            newtonReadySprite.gameObject.SetActive(false);
            newtonMoodsSprite.gameObject.SetActive(false);
        }

        /// <summary>Sprite2D: art at its native size, centered on pos, with a Godot-like scale.</summary>
        public static RectTransform NewSprite(Transform parent, string name, Sprite sprite, Vector2 pos, float scale, out Image image)
        {
            image = UIFactory.Sprite2D(parent, name, sprite, pos, 1f);
            var rt = image.rectTransform;
            rt.SetScale(new Vector2(scale, scale));
            return rt;
        }

        public void ShowNewtonLayer()
        {
            newtonStage.gameObject.SetActive(true);
            newtonReadySprite.gameObject.SetActive(false);
        }

        public bool NewtonLayerVisible
        {
            get => newtonStage.gameObject.activeSelf;
            set => newtonStage.gameObject.SetActive(value);
        }

        // ============ MINIGAME OVERLAY ============

        public void ShowMinigame()
        {
            SlideMinigameOverlay();
            SlideCurrentLevel("left");
            ResizeNewtonReady(new Vector2(0.15f, 0.15f));
            GlobalManager.I.isMinigameOverlayVisible = true;
        }

        public void FinishMinigame()
        {
            IngredientsMinigameFinished?.Invoke();

            // Slide only if the overlay was visible (avoids sliding several times)
            if (GlobalManager.I.isMinigameOverlayVisible)
            {
                SlideCurrentLevel("right");
                GlobalManager.I.isMinigameOverlayVisible = false;
            }

            ResetNewtonReady();

            if (currentMinigame != null)
            {
                var t = Runner.Tween(this);
                t.Alpha(currentMinigame, 0f, 0.5f);
                t.Finished += OnMinigameHidden;
            }
            else
            {
                CleanupMinigames();
            }
        }

        void SlideMinigameOverlay()
        {
            float targetX = ScreenWidth - 700f;
            var overlay = MinigameOverlay.Create(minigameOverlay);
            overlay.IngredientsMinigameStarted += () =>
            {
                IngredientsMinigameStarted?.Invoke();
                Pastry?.OnIngredientsMinigameStarted();
            };
            overlay.IngredientsMinigameTimeout += () =>
            {
                IngredientsMinigameTimeout?.Invoke();
                OnIngredientsMinigameTimeout();
            };
            overlay.RecipeSelected += OnRecipeSelected;
            currentMinigame = overlay;

            // Starts off screen on the right and slides in
            overlay.Root.SetPos(new Vector2(ScreenWidth, 0f));
            Runner.Tween(this).Pos(overlay.Root, new Vector2(targetX, 0f), 0.5f).SetTrans(Trans.Sine).SetEase(Ease.Out);
        }

        void OnMinigameHidden()
        {
            if (currentMinigame != null)
            {
                Destroy(currentMinigame.gameObject);
                currentMinigame = null;
            }
            CleanupMinigames();
        }

        void CleanupMinigames()
        {
            FreeChildren(minigameOverlay);
            var gm = GlobalManager.I;
            gm.isMinigameOverlayVisible = false;
            gm.collectedIngredients.Clear();
            gm.selectedRecipeIdx = -1;
        }

        void OnRecipeSelected(RecipeDefinition recipe, List<string> ingredients)
        {
            // Close the overlay and bring the level back
            FinishMinigame();
            var level = Pastry;
            if (level == null) return;
            level.StartIngredientsOnTable(recipe, ingredients);
            level.IngredientsTimeout -= OnLevelIngredientsTimeout;
            level.IngredientsTimeout += OnLevelIngredientsTimeout;
        }

        void OnLevelIngredientsTimeout()
        {
            Pastry?.StopIngredientsMinigame();
            // Lose a life straight away (Newton does not show up)
            GlobalManager.I.LoseLife();
            // The customer gets angry and leaves; the heart animation plays while leaving
            Pastry?.ShowCustomerReaction(false);
        }

        void OnIngredientsMinigameTimeout()
        {
            var result = CheckRecipe();
            // Negative feedback when "prepare" was never pressed
            isSuccess = false;
            StartCoroutine(ApplyRecipeResult(result, false, false, ShowNewtonFeedback));
        }

        // ============ NEWTON ============

        public void ResetNewtonReady()
        {
            newtonReadySprite.gameObject.SetActive(false);
            newtonMoodsSprite.gameObject.SetActive(false);
            var t = Runner.Tween(this);
            t.Center(newtonReadySprite, newtonOriginalPos, 0.5f);
            t.Scale(newtonReadySprite, NewtonOriginalScale, 0.5f);
        }

        void ResizeNewtonReady(Vector2 scale) => Runner.Tween(this).Scale(newtonReadySprite, scale, 0.5f);

        /// <summary>Newton cooks for two seconds, then the recipe is judged.</summary>
        public void MakeNewtonCook()
        {
            newtonReadySprite.gameObject.SetActive(false);
            newtonMoodsSprite.gameObject.SetActive(true);
            AudioManager.I.PlayWhisking();

            var originalScale = newtonMoodsSprite.GetScale();
            float originalRotation = newtonMoodsSprite.GetRotation();

            // Horizontal flip every 0.2 s, like flip_h in Godot: mirror scale.x
            // back and forth (right, left, right...) instead of turning around
            cookingFlipped = false;
            cookingFlip = true;
            var flipTimer = Runner.Every(0.2f, () =>
            {
                cookingFlipped = !cookingFlipped;
                ApplyCookingFlip();
            }, this);

            // Bounce
            var bounce = Runner.Tween(this).SetLoops();
            bounce.Scale(newtonMoodsSprite, originalScale * 1.1f, 0.15f).SetTrans(Trans.Sine);
            bounce.Scale(newtonMoodsSprite, originalScale * 0.95f, 0.15f).SetTrans(Trans.Sine);

            // Wobble
            var wobble = Runner.Tween(this).SetLoops();
            wobble.Rotation(newtonMoodsSprite, 5f * Mathf.Deg2Rad, 0.1f).SetTrans(Trans.Sine);
            wobble.Rotation(newtonMoodsSprite, -5f * Mathf.Deg2Rad, 0.2f).SetTrans(Trans.Sine);
            wobble.Rotation(newtonMoodsSprite, 0f, 0.1f).SetTrans(Trans.Sine);
            if (AccessibilitySettings.ReducedMotion)
            {
                bounce.Kill();
                wobble.Kill();
            }

            // Cooking particles
            var particleTimer = Runner.Every(0.15f, () =>
                CreateCookingParticle(newtonMoodsSprite.GetCenter() + new Vector2(0f, -30f)), this);

            Runner.After(2f, () =>
            {
                flipTimer.Stop();
                particleTimer.Stop();
                bounce.Kill();
                wobble.Kill();
                cookingFlip = false;
                cookingFlipped = false;
                newtonMoodsSprite.SetScale(originalScale);
                newtonMoodsSprite.SetRotation(originalRotation);
                AudioManager.I.StopWhisking();
                var result = CheckRecipe();
                StartCoroutine(ShowRecipeResultWithDelay(result));
            }, this);
        }

        bool cookingFlip, cookingFlipped;

        /// <summary>Mirrors Newton while cooking; the bounce tween rewrites the scale, so reapply every frame.</summary>
        void ApplyCookingFlip()
        {
            var tr = newtonMoodsImage.transform;
            var s = tr.localScale;
            float targetX = cookingFlipped ? -Mathf.Abs(s.x) : Mathf.Abs(s.x);
            if (!Mathf.Approximately(s.x, targetX))
            {
                s.x = targetX;
                tr.localScale = s;
            }
        }

        void LateUpdate()
        {
            if (cookingFlip && newtonMoodsImage != null) ApplyCookingFlip();
        }

        static readonly Color[] CookingParticleColors = { new Color(1f, 1f, 0.8f), new Color(1f, 0.9f, 0.6f), new Color(0.9f, 0.8f, 0.5f) };
        ComponentPool<Image> cookingParticlePool;

        void CreateCookingParticle(Vector2 pos)
        {
            if (cookingParticlePool == null)
            {
                var storage = UIFactory.Rect(newtonLayer, "CookingParticlePool");
                storage.gameObject.SetActive(false);
                cookingParticlePool = new ComponentPool<Image>(storage, parent => UIFactory.Solid(parent, "Particle", Color.white, 0f, 0f, 6f, 6f, false), 16);
            }
            var p = cookingParticlePool.Get(newtonLayer);
            p.color = CookingParticleColors.PickRandom();
            p.rectTransform.SetRect(pos.x + Random.Range(-20f, 20f), pos.y, 6f, 6f);
            float targetY = pos.y - Random.Range(40f, 80f);
            float targetX = pos.x + Random.Range(-30f, 30f);
            var t = Runner.Tween(p).SetParallel(true);
            t.Pos(p.rectTransform, new Vector2(targetX, targetY), 0.4f).SetTrans(Trans.Quad).SetEase(Ease.Out);
            t.GraphicAlpha(p, 0f, 0.4f);
            t.SetParallel(false);
            t.TweenCallback(() => { if (p != null && cookingParticlePool != null) cookingParticlePool.Release(p); });
        }

        void ShowNewtonFeedback()
        {
            if (isSuccess) AudioManager.I.PlayCorrectRecipe();
            else AudioManager.I.PlayWrongRecipe();
        }

        IEnumerator ShowRecipeResultWithDelay(RecipeResult result)
        {
            AudioManager.I.PlayRecipeReady();
            yield return ApplyRecipeResult(result, true, true, null);
            ShowNewtonFeedback();
        }
    }
}
