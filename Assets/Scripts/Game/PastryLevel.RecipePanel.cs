using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>Ingredient counter, time bar and the recipe panel with checkmarks.</summary>
    public partial class PastryLevel
    {
        Text ingredientsCounterLabel;
        RectTransform progressBar;
        Image progressFill;
        float progressElapsed;
        float progressTotalDuration;
        RectTransform recipeDisplay;
        Image recipeDisplayBg;

        class RecipeRow
        {
            public string id;
            public Text status;
            public RectTransform img;
            public RectTransform row;
            public bool collected;
        }
        readonly List<RecipeRow> recipeRows = new List<RecipeRow>();

        static readonly Color PanelBorder = new Color(0.8f, 0.65f, 0.3f);

        void CreateMinigameUI()
        {
            // Counter in the top right corner, under the pause button
            if (ingredientsCounterLabel != null) Destroy(ingredientsCounterLabel.gameObject);
            ingredientsCounterLabel = UIFactory.Label(uiLayer, "IngredientsCounter", "0/" + totalIngredientsNeeded, UITheme.DefaultFont, 24, Color.white,
                Stage.Width - 80f, 90f, 80f, 30f, TextAnchor.UpperLeft, false);
            UIFactory.AddShadow(ingredientsCounterLabel, new Color(0f, 0f, 0f, 0.8f), new Vector2(2f, 2f));

            // Time bar under the counter
            if (progressBar != null) Destroy(progressBar.gameObject);
            var bg = UIFactory.Image(uiLayer, "ProgressBar", StyleBox.Rounded(new Color(0.2f, 0.2f, 0.2f, 0.8f), 5), Stage.Width - 170f, 120f, 150f, 12f);
            bg.type = Image.Type.Sliced;
            progressBar = bg.rectTransform;
            progressFill = UIFactory.Image(progressBar, "Fill", StyleBox.Rounded(Color.white, 5), 0f, 0f, 150f, 12f);
            progressFill.type = Image.Type.Sliced;
            progressFill.color = new Color(0.2f, 0.8f, 0.3f);
        }

        void UpdateIngredientsCounter()
        {
            if (ingredientsCounterLabel == null) return;
            int collected = GlobalManager.I.collectedIngredients.Count;
            ingredientsCounterLabel.text = collected + "/" + totalIngredientsNeeded;
            if (collected >= totalIngredientsNeeded) ingredientsCounterLabel.color = new Color(0.2f, 1f, 0.2f);
        }

        void UpdateProgressBar(float progress)
        {
            if (progressBar == null) return;
            progressFill.rectTransform.SetSize(new Vector2(150f * progress, 12f));
            progressFill.enabled = progress > 0f;
            if (progress < 0.3f) progressFill.color = new Color(0.9f, 0.2f, 0.2f);
            else if (progress < 0.6f) progressFill.color = new Color(0.9f, 0.7f, 0.2f);
            else progressFill.color = new Color(0.2f, 0.8f, 0.3f);
        }

        void StartProgressBarTimer(float total)
        {
            progressElapsed = 0f;
            progressTotalDuration = total;
        }

        void Update()
        {
            if (!minigameActive || progressTotalDuration <= 0f) return;
            // Scaled time: the bar stops while paused (Godot kept it on wall time)
            progressElapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(1f - progressElapsed / progressTotalDuration);
            UpdateProgressBar(progress);
            if (progress <= 0f && GlobalManager.I.collectedIngredients.Count < totalIngredientsNeeded)
            {
                minigameActive = false;
                ClearIngredients();
                ClearMinigameUI();
                IngredientsTimeout?.Invoke();
            }
        }

        void ClearMinigameUI()
        {
            progressTotalDuration = 0f;
            if (ingredientsCounterLabel != null) Destroy(ingredientsCounterLabel.gameObject);
            ingredientsCounterLabel = null;
            if (progressBar != null) Destroy(progressBar.gameObject);
            progressBar = null;
            ClearRecipeDisplay();
        }

        // ============ RECIPE PANEL WITH CHECKMARKS ============

        void CreateRecipeDisplay()
        {
            ClearRecipeDisplay();
            if (currentRecipeIngredients.Count == 0) return;

            recipeDisplayBg = UIFactory.Image(uiLayer, "RecipeDisplay", StyleBox.Flat(new Color(0.15f, 0.12f, 0.08f, 0.92f), PanelBorder, 3, 12),
                Stage.Width - 200f, 145f, 0f, 0f);
            recipeDisplayBg.type = Image.Type.Sliced;
            recipeDisplay = recipeDisplayBg.rectTransform;
            var vbox = Layout.VBox(recipeDisplay, new RectOffset(16, 16, 12, 12), 6f, TextAnchor.UpperLeft);
            vbox.childForceExpandWidth = false;
            var fit = recipeDisplay.gameObject.AddComponent<ContentSizeFitter>();
            fit.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var dm = DayManager.I;
            string title = dm.Label("recipe") + ":";
            if (portionsTotal > 1) title = dm.Label("recipe") + ": " + (portionsTotal - portionsRemaining + 1) + "/" + portionsTotal;
            UIFactory.Label(recipeDisplay, "Title", title, UITheme.DefaultFont, 18, new Color(1f, 0.9f, 0.6f), 0, 0, 0, 0, TextAnchor.UpperLeft, false);

            foreach (var id in currentRecipeIngredients)
            {
                var row = UIFactory.Rect(recipeDisplay, id);
                Layout.HBox(row, 8f, TextAnchor.MiddleLeft);
                var imgContainer = UIFactory.Rect(row, "ImgContainer");
                Layout.Element(imgContainer, minWidth: 40f, minHeight: 40f);
                var tex = Assets.Ingredient(id);
                if (tex != null) UIFactory.Image(imgContainer, "TextureRect", tex, 0f, 0f, 40f, 40f, true);
                var status = UIFactory.Label(row, "Status", "[ ]", UITheme.DefaultFont, 16, new Color(0.6f, 0.6f, 0.6f), 0, 0, 0, 0, TextAnchor.MiddleLeft, false);
                Layout.Element(status, minWidth: 30f);
                recipeRows.Add(new RecipeRow { id = id, status = status, img = imgContainer, row = row });
            }

            // Entrance
            Fx.SetAlpha(recipeDisplay, 0f);
            recipeDisplay.SetScale(new Vector2(0.9f, 0.9f));
            var t = Runner.Tween(recipeDisplay).SetParallel(true);
            t.Alpha(recipeDisplay, 1f, 0.3f);
            t.Scale(recipeDisplay, Vector2.one, 0.3f).SetTrans(Trans.Back).SetEase(Ease.Out);
        }

        void UpdateRecipeCheckmark(string id)
        {
            foreach (var item in recipeRows)
            {
                if (item.id != id || item.collected) continue;
                item.collected = true;
                item.status.text = "[✓]";
                item.status.color = new Color(0.2f, 0.9f, 0.3f);

                // Strike line over the picture
                UIFactory.Solid(item.img, "Line2D", new Color(0.2f, 0.9f, 0.3f, 0.9f), 0f, 18.5f, 40f, 3f, false);
                Runner.Tween(item.row).Alpha(item.row, 0.5f, 0.3f);

                var pulse = Runner.Tween(item.status);
                pulse.Scale(item.status.rectTransform, new Vector2(1.3f, 1.3f), 0.1f);
                pulse.Scale(item.status.rectTransform, Vector2.one, 0.1f);
                return;
            }
            // Not in the recipe: visual hint only, no penalty
            ShowWrongIngredientIndicator();
        }

        void ShowWrongIngredientIndicator()
        {
            if (recipeDisplay == null) return;
            var bg = recipeDisplayBg;
            bg.sprite = StyleBox.Flat(new Color(0.15f, 0.12f, 0.08f, 0.92f), new Color(0.9f, 0.3f, 0.2f), 3, 12);
            Runner.After(0.15f, () =>
            {
                if (bg != null) bg.sprite = StyleBox.Flat(new Color(0.15f, 0.12f, 0.08f, 0.92f), PanelBorder, 3, 12);
            }, bg);
        }

        void ClearRecipeDisplay()
        {
            if (recipeDisplay != null) Destroy(recipeDisplay.gameObject);
            recipeDisplay = null;
            recipeRows.Clear();
        }
    }
}
