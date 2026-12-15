using System.Collections.Generic;
using SirIsaac.Core;

namespace SirIsaac.Game
{
    /// <summary>
    /// Localized labels. Port of GlobalManager.load_texts/load_button_labels and
    /// get_response_texts: interaction_texts.json and menu_labels.json, keyed by language.
    /// </summary>
    public static class Texts
    {
        static Dictionary<string, object> interaction;
        static Dictionary<string, object> menu;
        static Dictionary<string, object> ui;

        public static string Lang => GlobalManager.I != null ? GlobalManager.I.gameLanguage : GlobalManager.DefaultLanguage;

        public static void Reload()
        {
            // Shared, read-only data: lookups happen every frame of typing effects
            interaction = DataLoader.ReadShared("interaction_texts");
            menu = DataLoader.ReadShared("menu_labels");
            ui = DataLoader.ReadDict("ui_texts");
        }

        static void Ensure()
        {
            if (interaction == null) Reload();
        }

        static Dictionary<string, object> ForLang(System.Func<Dictionary<string, object>> source)
        {
            // Load lazily here: the callers' arguments would be evaluated before Ensure().
            Ensure();
            var dict = source();
            return dict.ContainsKey(Lang) ? dict.Dict(Lang) : dict.Dict(GlobalManager.DefaultLanguage);
        }

        /// <summary>interaction_texts.json entry for the current language.</summary>
        public static string Interaction(string key, string fallback = "") => ForLang(() => interaction).Str(key, fallback == "" ? key : fallback);

        /// <summary>menu_labels.json entry for the current language.</summary>
        public static string Menu(string key) => ForLang(() => menu).Str(key, key);

        /// <summary>
        /// menu_labels.json for the current language (Spanish when missing).
        /// Shared data: read it, never modify it.
        /// </summary>
        public static Dictionary<string, object> MenuLabels => ForLang(() => menu);

        /// <summary>menu_labels.json → "days" section (DayManager.label in Godot).</summary>
        public static string Day(string key) => ForLang(() => menu).Dict("days").Str(key, key);

        /// <summary>Raw ui_texts.json section (intro, options, languages...).</summary>
        public static Dictionary<string, object> Ui(string section)
        {
            Ensure();
            return ui.Dict(section);
        }

        public static string ListenCustomer => Interaction("customer_seated", "Customer");
        public static string HelpCustomer => Interaction("start_helping", "Help");
        public static string RejectRecipe => Interaction("reject_recipe");
        public static string ChooseRecipe => Interaction("choose_recipe");
        public static string CookRecipe => Interaction("newton_cook");
        public static string Continue => Interaction("continue");
        public static string Loading => Interaction("loading");

        static readonly Dictionary<ResponseType, string> ResponseKeys = new Dictionary<ResponseType, string>
        {
            { ResponseType.RecipeWrong, "recipe_wrong_" },
            { ResponseType.RecipeNotPrepared, "recipe_timeout_" },
            { ResponseType.IngredientsWrong, "ingredients_wrong_" },
            { ResponseType.RecipeCorrect, "recipe_correct_" },
            { ResponseType.Gravitational, "gravitational_" },
        };

        /// <summary>[feedback, outcome] shown in Newton's result modal.</summary>
        public static string[] Response(ResponseType type)
        {
            var lang = Ensure2();
            var prefix = ResponseKeys[type];
            return new[] { lang.Str(prefix + "feedback", "feedback"), lang.Str(prefix + "outcome", "outcome") };
        }

        static Dictionary<string, object> Ensure2()
        {
            Ensure();
            return interaction.Dict(Lang);
        }
    }
}
