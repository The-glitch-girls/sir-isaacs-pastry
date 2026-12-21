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

        // Ink colors of the paper cards (CustomerMessage brown, day card green)
        static readonly Color PaperInk = new Color(0.34902f, 0.137255f, 0.0862745f);
        static readonly Color PendingInk = new Color(0.55f, 0.45f, 0.4f);
        static readonly Color CollectedInk = new Color(0.36f, 0.55f, 0.2f);
        static readonly Color WrongTint = new Color(1f, 0.62f, 0.55f);
        const float RecipePanelRight = 215f;

        // Opaque torn paper inside text_message.png, as fractions of the texture
        const float PaperLeft = 84f / 1092f, PaperRight = 1003f / 1092f;
        const float PaperTop = 99f / 720f, PaperBottom = 575f / 720f;
        const float PaperPadX = 14f, PaperPadTop = 10f, PaperPadBottom = 12f;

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

        static readonly Color ProgressLowColor = new Color(0.9f, 0.2f, 0.2f);
        static readonly Color ProgressMidColor = new Color(0.9f, 0.7f, 0.2f);
        static readonly Color ProgressHighColor = new Color(0.2f, 0.8f, 0.3f);
        int lastProgressBand = -1;
        Vector2 lastRecipeDisplaySize = new Vector2(-1f, -1f);

        void UpdateProgressBar(float progress)
        {
            if (progressBar == null) return;
            progressFill.rectTransform.SetSize(new Vector2(150f * progress, 12f));
            bool visible = progress > 0f;
            if (progressFill.enabled != visible) progressFill.enabled = visible;
            int band = progress < 0.3f ? 0 : (progress < 0.6f ? 1 : 2);
            if (band != lastProgressBand)
            {
                lastProgressBand = band;
                progressFill.color = band == 0 ? ProgressLowColor : (band == 1 ? ProgressMidColor : ProgressHighColor);
            }
        }

        void StartProgressBarTimer(float total)
        {
            progressElapsed = 0f;
            progressTotalDuration = total;
            lastProgressBand = -1;
        }

        void Update()
        {
            FitRecipePaper();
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

            // Torn paper card, the same paper art as the day card and the customer
            // message, instead of the dark flat panel
            recipeDisplay = UIFactory.Rect(uiLayer, "RecipeDisplay", Stage.Width - RecipePanelRight, 145f, 0f, 0f);
            recipeDisplayBg = UIFactory.Image(recipeDisplay, "Paper", Assets.Ui("text_message"), 0f, 0f, 0f, 0f);
            recipeDisplayBg.raycastTarget = false;
            Layout.Element(recipeDisplayBg, minWidth: 0f, minHeight: 0f).ignoreLayout = true;
            recipeDisplayBg.rectTransform.SetAsFirstSibling();
            var vbox = Layout.VBox(recipeDisplay, new RectOffset(18, 18, 10, 14), 6f, TextAnchor.UpperCenter);
            vbox.childForceExpandWidth = false;
            var fit = recipeDisplay.gameObject.AddComponent<ContentSizeFitter>();
            fit.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var dm = DayManager.I;
            string title = dm.Label("recipe") + ":";
            if (portionsTotal > 1) title = dm.Label("recipe") + ": " + (portionsTotal - portionsRemaining + 1) + "/" + portionsTotal;
            UIFactory.Label(recipeDisplay, "Title", title, Assets.Macondo, 22, PaperInk, 0, 0, 0, 0, TextAnchor.UpperCenter, false);

            foreach (var id in currentRecipeIngredients)
            {
                var row = UIFactory.Rect(recipeDisplay, id);
                Layout.HBox(row, 8f, TextAnchor.MiddleLeft);
                var imgContainer = UIFactory.Rect(row, "ImgContainer");
                Layout.Element(imgContainer, minWidth: 40f, minHeight: 40f);
                var tex = Assets.Ingredient(id);
                if (tex != null) UIFactory.Image(imgContainer, "TextureRect", tex, 0f, 0f, 40f, 40f, true);
                var status = UIFactory.Label(row, "Status", "[ ]", Assets.Macondo, 18, PendingInk, 0, 0, 0, 0, TextAnchor.MiddleLeft, false);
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
            for (int i = 0; i < recipeRows.Count; i++)
            {
                var item = recipeRows[i];
                if (item.id != id || item.collected) continue;
                item.collected = true;
                item.status.text = "[✓]";
                item.status.color = CollectedInk;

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
            bg.color = WrongTint;
            Runner.After(0.15f, () =>
            {
                if (bg != null) bg.color = Color.white;
            }, bg);
        }

        /// <summary>Stretches the paper image so its torn edges surround the card content.</summary>
        void FitRecipePaper()
        {
            if (recipeDisplay == null || recipeDisplayBg == null) return;
            var size = recipeDisplay.rect.size;
            if (size.x <= 0f || size.y <= 0f) return;
            if (Mathf.Approximately(size.x, lastRecipeDisplaySize.x) && Mathf.Approximately(size.y, lastRecipeDisplaySize.y)) return;
            lastRecipeDisplaySize = size;
            float w = (size.x + PaperPadX * 2f) / (PaperRight - PaperLeft);
            float h = (size.y + PaperPadTop + PaperPadBottom) / (PaperBottom - PaperTop);
            var rt = recipeDisplayBg.rectTransform;
            if (Mathf.Approximately(rt.sizeDelta.x, w) && Mathf.Approximately(rt.sizeDelta.y, h)) return;
            rt.SetRect(-PaperPadX - PaperLeft * w, -PaperPadTop - PaperTop * h, w, h);
            rt.SetAsFirstSibling();
        }

        void ClearRecipeDisplay()
        {
            if (recipeDisplay != null) Destroy(recipeDisplay.gameObject);
            recipeDisplay = null;
            recipeDisplayBg = null;
            lastRecipeDisplaySize = new Vector2(-1f, -1f);
            recipeRows.Clear();
        }
    }
}
