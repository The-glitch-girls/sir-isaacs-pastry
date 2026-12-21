using System;
using System.Collections.Generic;
using UnityEngine;
using SirIsaac.Core;
using SirIsaac.Data;

namespace SirIsaac.Game
{
    /// <summary>
    /// Port of the GlobalManager autoload: lives, timer, customer queue,
    /// recipes of the level, collected ingredients and the language.
    /// </summary>
    public class GlobalManager : MonoBehaviour
    {
        public static GlobalManager I { get; private set; }

        public event Action<int, int> LivesChanged;
        public event Action<float> TimeChanged;
        public event Action TimeUp;
        public event Action GameOver;
        public event Action Win;
        public event Action<string> LanguageChanged;

        public int lives;
        public int maxLives;
        public float timeLeft;
        public bool isGameRunning;
        public bool isMinigameOverlayVisible;
        public int ingredientsArraySize;

        public string gameLanguage = DefaultLanguage;
        public List<Dictionary<string, object>> customersToServe = new List<Dictionary<string, object>>();
        public List<Dictionary<string, object>> satisfiedCustomers = new List<Dictionary<string, object>>();
        public Dictionary<string, object> currentCustomer = new Dictionary<string, object>(8);
        public List<RecipeDefinition> currentLevelRecipes = new List<RecipeDefinition>();
        public List<IngredientDefinition> allIngredients = new List<IngredientDefinition>();
        public List<IngredientDefinition> fakeIngredients = new List<IngredientDefinition>();
        public List<IngredientDefinition> gravitationalIngredients = new List<IngredientDefinition>();
        public List<string> collectedIngredients = new List<string>(8);
        public int selectedRecipeIdx;
        public RecipeDefinition selectedRecipeData;
        public bool recipeStarted;

        public static GlobalManager Create(Transform parent)
        {
            var go = new GameObject("GlobalManager");
            go.transform.SetParent(parent, false);
            I = go.AddComponent<GlobalManager>();
            I.lives = GameConfig.Lives;
            I.maxLives = GameConfig.MaxLives;
            I.timeLeft = GameConfig.TimeLeft;
            I.ingredientsArraySize = GameConfig.IngredientsArraySize;
            return I;
        }

        public void StartGame()
        {
            isGameRunning = true;
            Texts.Reload();
        }

        // ---- Time and lives ----
        void Update()
        {
            if (!isGameRunning) return;
            timeLeft -= Time.deltaTime;
            TimeChanged?.Invoke(timeLeft);
            if (timeLeft <= 0f)
            {
                timeLeft = 0f;
                isGameRunning = false;
                TimeUp?.Invoke();
            }
        }

        public void ApplyPenalty(float seconds)
        {
            timeLeft = Mathf.Max(timeLeft - seconds, 0f);
            TimeChanged?.Invoke(timeLeft);
            if (timeLeft == 0f && isGameRunning)
            {
                isGameRunning = false;
                TimeUp?.Invoke();
            }
        }

        public void LoseLife()
        {
            if (lives <= 0) return;
            lives--;
            LivesChanged?.Invoke(lives, maxLives);
            if (lives == 0)
            {
                isGameRunning = false;
                GameOver?.Invoke();
            }
        }

        public void GainLife()
        {
            // Same check as Godot (lives <= max_lives), so a full heart bar can overflow by one.
            if (lives <= maxLives)
            {
                lives++;
                LivesChanged?.Invoke(lives, maxLives);
            }
        }

        public void NotifyLives() => LivesChanged?.Invoke(lives, maxLives);

        public void CheckWinCondition()
        {
            if (timeLeft > 0 && lives > 0 && customersToServe.Count == 0)
            {
                isGameRunning = false;
                Win?.Invoke();
            }
        }

        // ---- Customer queue ----
        public void InitializeCustomers(List<Dictionary<string, object>> combos)
        {
            customersToServe = new List<Dictionary<string, object>>(combos);
        }

        public Dictionary<string, object> GetNextCustomer()
        {
            if (customersToServe.Count == 0) return new Dictionary<string, object>();
            currentCustomer = customersToServe[0];
            customersToServe.RemoveAt(0);
            return currentCustomer;
        }

        /// <summary>An angry customer goes back to the end of the queue.</summary>
        public void ReturnCustomer() => customersToServe.Add(currentCustomer);

        public void MarkCustomerAsSatisfied() => satisfiedCustomers.Add(currentCustomer);

        // ---- Recipes ----
        public void InitializeRecipes(string level)
        {
            currentLevelRecipes = GameDatabase.RecipesForLevel(level);
            allIngredients = GameDatabase.IngredientsOfKind(IngredientKind.Real);
            fakeIngredients = GameDatabase.IngredientsOfKind(IngredientKind.Fake);
            gravitationalIngredients = GameDatabase.IngredientsOfKind(IngredientKind.Gravitational);
        }

        // ---- Game controls ----
        public void PauseGame() => isGameRunning = false;
        public void ResumeGame() => isGameRunning = true;

        public void ResetState()
        {
            lives = GameConfig.Lives;
            maxLives = GameConfig.MaxLives;
            timeLeft = GameConfig.TimeLeft;
            isGameRunning = true;
            customersToServe.Clear();
            satisfiedCustomers.Clear();
            currentCustomer = new Dictionary<string, object>();
            currentLevelRecipes.Clear();
            collectedIngredients.Clear();
            selectedRecipeIdx = -1;
            selectedRecipeData = null;
            recipeStarted = false;
            isMinigameOverlayVisible = false;
            ingredientsArraySize = GameConfig.IngredientsArraySize;
        }

        /// <summary>The game starts in English; the options can still switch language.</summary>
        public const string DefaultLanguage = "en";

        // ---- Language ----
        public void SetLanguage(string lang)
        {
            gameLanguage = lang;
            Texts.Reload();
            LanguageChanged?.Invoke(lang);
        }

        public string CurrentCustomerGenre => currentCustomer.Str("genre");
        public string CurrentCustomerMood => currentCustomer.Str("mood_id");
    }
}
