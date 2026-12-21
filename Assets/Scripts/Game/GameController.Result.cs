using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    public struct RecipeResult
    {
        public ResponseType type;
        /// <summary>Recipe art to show (null when the recipe was not prepared).</summary>
        public Sprite sprite;
        public string feedback;
        public string outcome;
    }

    /// <summary>Judging the cooked recipe and Newton's result modal.</summary>
    public partial class GameController
    {
        public RecipeResult CheckRecipe()
        {
            var gm = GlobalManager.I;
            var recipe = gm.selectedRecipeData;
            var collected = gm.collectedIngredients;
            string customerMood = gm.CurrentCustomerMood;

            bool correctRecipeSelected = recipe != null && recipe.mood == customerMood;
            bool exactMatch = recipe != null && ArraysMatchWithGravity(collected, recipe.ingredients);
            isSuccess = correctRecipeSelected && exactMatch;
            bool gravitational = recipe != null && IsGravitational(collected, recipe.ingredients);

            string spriteId = recipe != null ? recipe.id : "";
            var result = new RecipeResult();
            if (!gm.recipeStarted) result.type = ResponseType.RecipeNotPrepared;
            else if (!correctRecipeSelected)
            {
                result.sprite = Assets.Recipe(spriteId + "_wrong");
                result.type = ResponseType.RecipeWrong;
            }
            else if (!exactMatch)
            {
                result.sprite = Assets.Recipe(spriteId + "_wrong");
                result.type = ResponseType.IngredientsWrong;
            }
            else if (gravitational)
            {
                result.sprite = Assets.Recipe(spriteId + "_gravitational");
                result.type = ResponseType.Gravitational;
            }
            else
            {
                result.sprite = Assets.Recipe(spriteId + "_correct");
                result.type = ResponseType.RecipeCorrect;
            }
            var texts = Texts.Response(result.type);
            result.feedback = texts[0];
            result.outcome = texts[1];
            return result;
        }

        /// <summary>Every recipe ingredient (or one of its gravitational versions) was collected.</summary>
        public static bool ArraysMatchWithGravity(List<string> collected, List<string> recipe)
        {
            for (int i = 0; i < recipe.Count; i++)
            {
                var id = recipe[i];
                bool matched = collected.Contains(id);
                if (!matched && GravitationalEquivalents.TryGetValue(id, out var gravs))
                {
                    for (int g = 0; g < gravs.Length; g++)
                        if (collected.Contains(gravs[g])) { matched = true; break; }
                }
                if (!matched) return false;
            }
            return true;
        }

        /// <summary>The recipe was made with at least one gravitational ingredient.</summary>
        public static bool IsGravitational(List<string> collected, List<string> recipe)
        {
            for (int i = 0; i < recipe.Count; i++)
            {
                if (GravitationalEquivalents.TryGetValue(recipe[i], out var gravs))
                    for (int g = 0; g < gravs.Length; g++)
                        if (collected.Contains(gravs[g])) return true;
            }
            return false;
        }

        /// <summary>Applies the consequences, then shows the result modal (or goes to the final screen).</summary>
        IEnumerator ApplyRecipeResult(RecipeResult result, bool showSprite, bool delayed, Action after)
        {
            if (delayed) yield return Runner.Wait(1.5f);

            var gm = GlobalManager.I;
            switch (result.type)
            {
                case ResponseType.RecipeWrong: gm.LoseLife(); break;
                case ResponseType.RecipeNotPrepared: gm.ApplyPenalty(GameConfig.SecondsToLoseNotPrepared); break;
                case ResponseType.IngredientsWrong: gm.ApplyPenalty(GameConfig.SecondsToLose); break;
                case ResponseType.RecipeCorrect: gm.ApplyPenalty(-GameConfig.SecondsToGain); break;
                case ResponseType.Gravitational: gm.GainLife(); break;
            }

            // One frame so game over / time up are processed
            yield return null;

            if (pendingFinalState != null)
            {
                ResetNewtonReady();
                FinishMinigame();
                GoToFinalScreen();
                after?.Invoke();
                yield break;
            }

            CreateResultModal(result, showSprite);
            after?.Invoke();
        }

        void CreateResultModal(RecipeResult result, bool showSprite)
        {
            newtonReadySprite.gameObject.SetActive(false);
            newtonMoodsSprite.gameObject.SetActive(false);

            var modal = UIFactory.Full(overlayLayer, "ResultModal");
            UIFactory.SolidFull(modal, "Background", new Color(0.1f, 0.08f, 0.05f, 0.85f));

            var panelImg = UIFactory.Image(modal, "Panel",
                StyleBox.Flat(new Color(0.95f, 0.93f, 0.88f, 0.98f), new Color(0.85f, 0.65f, 0.4f), 4, 20),
                Stage.Width / 2f - 300f, Stage.Height / 2f - 225f, 600f, 450f);
            panelImg.type = Image.Type.Sliced;
            panelImg.raycastTarget = true;
            var panel = panelImg.rectTransform;
            panel.SetPivotKeepPos(new Vector2(300f, 225f));
            Layout.VBox(panel, new RectOffset(40, 40, 30, 30), 25f);

            if (showSprite && result.sprite != null)
            {
                var spriteContainer = UIFactory.Rect(panel, "SpriteContainer");
                Layout.Element(spriteContainer, minHeight: 180f);
                var spriteCopy = NewSprite(spriteContainer, "Recipe", result.sprite, new Vector2(260f, 90f), 0.2f, out _);
                Runner.Tween(spriteCopy).Scale(spriteCopy, new Vector2(0.5f, 0.5f), 0.3f).SetTrans(Trans.Back).SetEase(Ease.Out);
            }

            var feedback = UIFactory.Label(panel, "Feedback", BBCode.ToRichText(result.feedback), Assets.Macondo, 26,
                new Color(0.2f, 0.15f, 0.1f), 0, 0, 520f, 0f, TextAnchor.UpperCenter);
            Layout.Element(feedback, minWidth: 520f);
            Layout.Spacer(panel, 5f);
            var outcome = UIFactory.Label(panel, "Outcome", BBCode.ToRichText(result.outcome), Assets.Macondo, 32,
                Color.white, 0, 0, 520f, 0f, TextAnchor.UpperCenter);
            Layout.Element(outcome, minWidth: 520f);
            Layout.Spacer(panel, -1f);

            // Same art and label style as the other game buttons (interact-btn, Macondo)
            // The column stretches its children, so center the button at its own
            // size inside a holder row
            var holder = UIFactory.Rect(panel, "ContinueHolder");
            var btn = UIFactory.InteractButton(holder, "BtnContinue", Texts.Continue, 0f, 0f);
            var btnSize = ((RectTransform)btn.transform).sizeDelta;
            Layout.Element(holder, minHeight: btnSize.y, preferredHeight: btnSize.y);
            var btnRt = (RectTransform)btn.transform;
            btnRt.anchorMin = btnRt.anchorMax = new Vector2(0.5f, 0.5f);
            btnRt.pivot = new Vector2(0.5f, 0.5f);
            btnRt.anchoredPosition = Vector2.zero;
            UIFactory.OnClick(btn, () =>
            {
                var close = Runner.Tween(modal);
                close.Scale(panel, new Vector2(0.8f, 0.8f), 0.15f);
                close.Parallel().Alpha(panel, 0f, 0.15f);
                close.Callback(() =>
                {
                    Destroy(modal.gameObject);
                    ResetNewtonReady();
                    FinishMinigame();
                    // The level shows the customer's reaction
                    Pastry?.ShowCustomerReaction(isSuccess);
                    if (pendingFinalState != null) GoToFinalScreen();
                });
            });

            panel.SetScale(new Vector2(0.8f, 0.8f));
            Fx.SetAlpha(panel, 0f);
            var t = Runner.Tween(modal).SetParallel(true);
            t.Scale(panel, Vector2.one, 0.3f).SetTrans(Trans.Back).SetEase(Ease.Out);
            t.Alpha(panel, 1f, 0.2f);
        }
    }
}
