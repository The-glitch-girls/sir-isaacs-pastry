namespace SirIsaac.Game
{
    /// <summary>Constants that lived at the top of game_controller.gd.</summary>
    public static class GameConfig
    {
        public const bool IsTesting = false;
        public const float SecondsToLose = 30f;
        public const float SecondsToLoseNotPrepared = 42f;
        public const float SecondsToGain = 15f;
        public const int Lives = IsTesting ? 1 : 4;
        public const int MaxLives = IsTesting ? 2 : 4;
        /// <summary>Ingredients that pass over the table (days.json can override it).</summary>
        public const int IngredientsArraySize = 20;
        public const float TimeLeft = 180f;
        /// <summary>Ingredient movements ("gravity") a day can use in days.json.</summary>
        public static readonly string[] Movements = { "conveyor", "reverse", "wind", "rain", "float" };
        /// <summary>Movement of days that pick one of their "movements" per ingredient.</summary>
        public const string MixMovement = "mix";
        public const string LeaderboardInternalName = "Sir Isaac's Pastry and Apple's Ranking";
    }

    /// <summary>Customer state (GlobalManager.State).</summary>
    public enum CustomerState { Entering, Seated, Fail, Success }

    /// <summary>How a day ends (GlobalManager.GameState).</summary>
    public enum GameState { Win, TimeUp, GameOver }

    /// <summary>Result of a cooked recipe (GlobalManager.ResponseType).</summary>
    public enum ResponseType { RecipeWrong, RecipeNotPrepared, IngredientsWrong, RecipeCorrect, Gravitational }
}
