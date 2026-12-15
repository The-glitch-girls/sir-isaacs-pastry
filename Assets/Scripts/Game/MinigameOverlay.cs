using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.Data;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// Newton's recipe book (MinigameOverlay.tscn): the four recipes of the
    /// level, the selected recipe's riddle and ingredients, and the buttons to
    /// choose it or go back. The bowl/recollect part of the Godot scene was
    /// already unused there and is not ported.
    /// </summary>
    public class MinigameOverlay : MonoBehaviour
    {
        public event Action IngredientsMinigameStarted;
        public event Action IngredientsMinigameTimeout;
        public event Action<RecipeDefinition, List<string>> RecipeSelected;

        public RectTransform Root => (RectTransform)transform;

        RectTransform menuContainer;
        RectTransform recipeContainer;
        Text recipeText;
        RectTransform ingredientsContainer;
        Button btnContinue, btnBack, btnPrepare;
        readonly Image[] recipeSprites = new Image[4];
        bool minigameStarted;

        const float RecipeButtonsShiftX = 52.5f;
        const float RecipeButtonsShiftY = 38f;

        // Recipe buttons: position and art scale in the Godot scene
        static readonly Vector2[] ButtonPos = { new Vector2(0f, 11f), new Vector2(331f, 11f), new Vector2(0f, 248f), new Vector2(331f, 248f) };
        static readonly Vector2[] SpritePos = { new Vector2(130f, 97f), new Vector2(141f, 98f), new Vector2(140f, 97f), new Vector2(142f, 96f) };
        static readonly float[] SpriteScale = { 0.475f, 0.6f, 0.45f, 0.55f };

        public static MinigameOverlay Create(Transform parent)
        {
            var rt = UIFactory.Rect(parent, "MinigameOverlay", 0f, 0f, 700f, 648f);
            var overlay = rt.gameObject.AddComponent<MinigameOverlay>();
            overlay.Build();
            return overlay;
        }

        void Build()
        {
            var bg = UIFactory.Image(Root, "TextureRect", Assets.Ui("receta_texture"), 0f, 0f, 700f, 648f);
            bg.raycastTarget = true;
            var tex = bg.rectTransform;

            menuContainer = UIFactory.Rect(tex, "MenuContainer", 38f, 92f, 618f, 440f);
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                var btn = UIFactory.TextureButton(menuContainer, "Recipe" + (i + 1), Assets.Ui("receta-btn"), Assets.Ui("receta-btn-pressed"),
                    ButtonPos[i].x, ButtonPos[i].y, 281f, 194f);
                recipeSprites[i] = UIFactory.Sprite2D(btn.transform, "Sprite2D", Assets.Recipe("recipe_00" + (i + 1)), SpritePos[i], SpriteScale[i]);
                UIFactory.OnClick(btn, () =>
                {
                    AudioManager.I.PlayClick();
                    ShowSelectedRecipe(idx);
                });
            }

            recipeContainer = UIFactory.Rect(tex, "RecipeContainer", 38f, 85f, 618f, 440f);
            recipeText = UIFactory.Label(recipeContainer, "RichTextLabel", "", Assets.Macondo, 42, Color.white, 0f, 0f, 612f, 226f, TextAnchor.UpperLeft);
            UITheme.CustomerMessage.Apply(recipeText);
            ingredientsContainer = UIFactory.Rect(recipeContainer, "IngredientsContainer", 0f, 249f, 612f, 100f);
            Layout.HBox(ingredientsContainer, 20f, TextAnchor.MiddleLeft);
            // Centered as a pair on the paper (the paper starts 38 px left of the container)
            // and moved down so the space above and below the buttons is balanced
            btnContinue = UIFactory.InteractButton(recipeContainer, "BtnContinue", Texts.ChooseRecipe, 268f + RecipeButtonsShiftX, 380f + RecipeButtonsShiftY, 251f, 79f);
            UIFactory.OnClick(btnContinue, OnBtnContinuePressed);
            btnBack = UIFactory.InteractButton(recipeContainer, "BtnBack", Texts.RejectRecipe, RecipeButtonsShiftX, 380f + RecipeButtonsShiftY, 251f, 79f);
            UIFactory.OnClick(btnBack, OnBtnBackPressed);
            recipeContainer.gameObject.SetActive(false);

            btnPrepare = UIFactory.InteractButton(tex, "BtnPrepareRecipe", Texts.CookRecipe, 245f, 563f, 251f, 79f);
            ((RectTransform)btnPrepare.transform).SetScale(new Vector2(0.8f, 0.8f));
            var state = btnPrepare.spriteState;
            state.disabledSprite = Assets.Ui("interact-btn-disabled");
            btnPrepare.spriteState = state;
            btnPrepare.interactable = false;
            UIFactory.OnClick(btnPrepare, OnBtnPrepareRecipePressed);
            btnPrepare.gameObject.SetActive(false);

            LoadMenuData();
        }

        void LoadMenuData()
        {
            var recipes = GlobalManager.I.currentLevelRecipes;
            for (int i = 0; i < recipes.Count && i < recipeSprites.Length; i++)
            {
                var tex = Assets.Recipe(recipes[i].id);
                if (tex == null) continue;
                UIFactory.SetSprite2D(recipeSprites[i], tex, SpriteScale[i]);
            }
        }

        void ShowMenuContainer()
        {
            LoadMenuData();
            menuContainer.gameObject.SetActive(true);
        }

        void ShowSelectedRecipe(int idx)
        {
            var gm = GlobalManager.I;
            if (idx >= gm.currentLevelRecipes.Count) return;
            gm.selectedRecipeIdx = idx;
            LoadSelectedRecipeData(idx);
            LoadIngredientsAssets();
            menuContainer.gameObject.SetActive(false);
            recipeContainer.gameObject.SetActive(true);
        }

        void LoadSelectedRecipeData(int idx)
        {
            string lang = Texts.Lang;
            var recipe = GlobalManager.I.currentLevelRecipes[idx];
            recipeText.alignment = TextAnchor.UpperLeft;
            recipeText.text = "<size=35>" + recipe.displayName.Get(lang) + "</size>\n\n<size=36> " + recipe.riddle.Get(lang) + "</size>";
            // [center] only applied to the title in Godot: center the title line with a separate label
            recipeText.text = "\n\n<size=36> " + recipe.riddle.Get(lang) + "</size>";
            UIFactory.Clear(recipeText.transform);
            UIFactory.Label(recipeText.transform, "Title", "<size=35>" + recipe.displayName.Get(lang) + "</size>", recipeText.font, 35, recipeText.color, 0f, 0f, 612f, 50f, TextAnchor.UpperCenter);
        }

        void LoadIngredientsAssets()
        {
            var gm = GlobalManager.I;
            var recipe = gm.currentLevelRecipes[gm.selectedRecipeIdx];
            UIFactory.Clear(ingredientsContainer);
            foreach (var id in recipe.ingredients)
            {
                var tex = Assets.Ingredient(id);
                if (tex == null) continue;
                var size = Assets.Size(tex) * 0.25f;
                var img = UIFactory.Image(ingredientsContainer, id, tex, 0f, 0f, size.x, size.y, true);
                Layout.Element(img, minWidth: size.x, minHeight: size.y, preferredWidth: size.x, preferredHeight: size.y);
            }
        }

        void OnBtnBackPressed()
        {
            AudioManager.I.PlayClick();
            recipeContainer.gameObject.SetActive(false);
            ShowMenuContainer();
        }

        void OnBtnContinuePressed()
        {
            AudioManager.I.PlayClick();
            IngredientsMinigameStarted?.Invoke();
            minigameStarted = true;
            var gm = GlobalManager.I;
            var recipe = gm.currentLevelRecipes[gm.selectedRecipeIdx];
            gm.selectedRecipeData = recipe;
            var loop = DayManager.I.BuildIngredientLoop(recipe.ingredients, gm.ingredientsArraySize);

            recipeContainer.gameObject.SetActive(false);
            menuContainer.gameObject.SetActive(false);

            RecipeSelected?.Invoke(recipe, loop);

            ShowIngredientsMenu(recipe);

            btnPrepare.gameObject.SetActive(true);
            btnPrepare.interactable = false;
        }

        /// <summary>IngredientsMenu.tscn: small card with the recipe's ingredients (x1 each).</summary>
        void ShowIngredientsMenu(RecipeDefinition recipe)
        {
            var parent = Root.parent;
            if (parent == null) return;
            var card = UIFactory.Image(parent, "IngredientsMenu", Assets.Ui("receta-btn"), 100f, 45f, 228f, 172f);
            var center = UIFactory.Rect(card.rectTransform, "CenterContainer", 228f * 0.053f, 172f * 0.116f, 228f * 0.903f, 172f * 0.779f);
            var grid = center.gameObject.AddComponent<GridLayoutGroup>();
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            grid.cellSize = new Vector2(80f, 40f);
            grid.spacing = new Vector2(25f, 4f);
            grid.childAlignment = TextAnchor.MiddleCenter;
            foreach (var id in recipe.ingredients)
            {
                var tex = Assets.Ingredient(id);
                if (tex == null) continue;
                var cell = UIFactory.Rect(center, id);
                UIFactory.Image(cell, "TextureRect", tex, 0f, 0f, 40f, 40f, true);
                UIFactory.Label(cell, "Label", "x1", Assets.Macondo, 16, Color.white, 44f, 10f, 36f, 20f, TextAnchor.MiddleLeft, false);
            }
        }

        void OnBtnPrepareRecipePressed()
        {
            AudioManager.I.PlayClick();
            AudioManager.I.StopNewtonHumming();
            GlobalManager.I.recipeStarted = true;
            if (!minigameStarted) return;
            GameController.I.Pastry?.StopIngredientsMinigame();
            minigameStarted = false;
            btnPrepare.gameObject.SetActive(false);
            GameController.I.MakeNewtonCook();
        }

        /// <summary>check_prepare_button</summary>
        public void CheckPrepareButton()
        {
            if (GlobalManager.I.collectedIngredients.Count == 0) return;
            btnPrepare.gameObject.SetActive(true);
            btnPrepare.interactable = true;
        }

        /// <summary>Kept for parity: the Godot overlay could time out its own ingredient run.</summary>
        public void RaiseTimeout() => IngredientsMinigameTimeout?.Invoke();
    }
}
