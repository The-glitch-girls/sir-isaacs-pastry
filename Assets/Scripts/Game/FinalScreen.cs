using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// End of day screen (FinalScreen.tscn + final_screen.gd): animated message,
    /// recipe and Newton, the day summary, score, name input for the Talo ranking
    /// and the buttons to the shop or the main menu.
    /// </summary>
    public class FinalScreen : MonoBehaviour
    {
        public RectTransform Root => (RectTransform)transform;

        Image bg;
        RectTransform message;
        Text messageLabel;
        RectTransform recipe;
        Image recipeImage;
        RectTransform newton;
        Image newtonImage;
        RectTransform scoreContainer;
        Text scoreLabel, nameLabel;
        RectTransform rankingContainer;
        Button playAgainBtn, backToMenuBtn;
        Text loadingLabel;
        Text daySummary;

        const float DotSpeed = 0.5f;
        const int MaxDots = 3;
        TimerHandle loadingTimer;
        int currentDots;

        bool nameEntered;
        bool acceptingName;
        int score = 100;
        const int MaxNameLength = 12;
        string currentName = "";
        List<TaloClient.Entry> cachedEntries = new List<TaloClient.Entry>();
        int playerPosition = -1;
        Dictionary<string, object> menuLabels;
        GameState currentState;
        bool dayUnlockedNow;
        TimerHandle confettiTimer;
        RectTransform confettiContainer;

        public static FinalScreen Create(Transform parent)
        {
            var rt = UIFactory.Rect(parent, "FinalScreen", 0f, 0f, 1154f, 648f);
            var fs = rt.gameObject.AddComponent<FinalScreen>();
            fs.Build();
            return fs;
        }

        void Build()
        {
            menuLabels = Texts.MenuLabels;

            bg = UIFactory.Image(Root, "Background", Assets.Background("bad_score_bg"), 0f, 0f, 1154f, 648f);
            bg.raycastTarget = true;
            bg.color = new Color(0.121512f, 0.0134418f, 0.0559318f, 0.14902f);

            message = UIFactory.Image(Root, "Message", Assets.Ui("btn1"), 248f, -300f, 369f, 188f).rectTransform;
            message.SetRotation(0.0698132f);
            message.SetScale(new Vector2(1.2f, 1.2f));
            messageLabel = UIFactory.Label(message, "Label", "Bravo!", null, 50, Color.white, 5f, 84f, 336f, 92f, TextAnchor.MiddleCenter);
            var style = UITheme.Ranking;
            style.size = 50;
            style.Apply(messageLabel);
            messageLabel.rectTransform.SetRotation(-0.226893f);

            recipeImage = UIFactory.Image(Root, "Recipe", Assets.Recipe("recipe_003"), -400f, 466f, 442f, 381f);
            recipe = recipeImage.rectTransform;
            recipe.SetRotation(-0.188496f);
            recipe.SetScale(new Vector2(0.6f, 0.6f));
            recipeImage.color = new Color(1f, 1f, 1f, 0.341176f);

            newton = UIFactory.Rect(Root, "Newton", -500f, 217f, 3969f, 3786f);
            newtonImage = UIFactory.Image(newton, "Texture", Assets.Newton("newton_sad"), 0f, 0f, 3969f, 3786f);
            newtonImage.raycastTarget = false;
            newton.SetRotation(-0.0942478f);
            newton.SetScale(new Vector2(0.135f, 0.135f));
            // flip_h: mirror the texture in place around its center
            newtonImage.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            newtonImage.rectTransform.anchoredPosition = new Vector2(3969f / 2f, -3786f / 2f);
            newtonImage.rectTransform.localScale = new Vector3(-1f, 1f, 1f);

            loadingLabel = UIFactory.Label(Root, "LoadingLabel", "", null, 30, Color.white, 0f, 0f, 1154f, 648f, TextAnchor.MiddleCenter);
            UITheme.Ranking.Apply(loadingLabel);
            loadingLabel.gameObject.SetActive(false);

            scoreContainer = UIFactory.Rect(Root, "ScoreContainer", 384f, 900f, 325f, 151f);
            Layout.VBox(scoreContainer, new RectOffset(), 16f, TextAnchor.MiddleCenter);
            scoreLabel = UITheme.Ranking.Apply(UIFactory.Label(scoreContainer, "Score", "", null, 30, Color.white, 0, 0, 325f, 0f, TextAnchor.UpperLeft));
            nameLabel = UITheme.Ranking.Apply(UIFactory.Label(scoreContainer, "Name", "", null, 30, Color.white, 0, 0, 325f, 0f, TextAnchor.UpperLeft));

            rankingContainer = UIFactory.Rect(Root, "RankingContainer", 383f, 96f, 594f, 380f);
            Layout.VBox(rankingContainer, new RectOffset(), 4f, TextAnchor.UpperLeft);
            rankingContainer.gameObject.SetActive(false);

            playAgainBtn = FinalButton("BtnPlayAgain", 502f, OnBtnPlayAgainPressed);
            backToMenuBtn = FinalButton("BtnBackToMenu", 590f, OnBtnBackToMenuPressed);

            AudioManager.I.PlayEndMusic();
            nameLabel.text = "";
            scoreContainer.gameObject.SetActive(false);

            var gm = GlobalManager.I;
            score = CalculateScore(gm.satisfiedCustomers.Count, gm.timeLeft, gm.lives);
            scoreLabel.text = menuLabels.Dict("ranking").Str("score") + " " + score;
        }

        /// <summary>
        /// Day score: nothing when no customer was served, otherwise 10 points
        /// per second left plus 100 per remaining life.
        /// </summary>
        public static int CalculateScore(int satisfiedCustomers, float timeLeft, int lives)
        {
            if (satisfiedCustomers == 0) return 0;
            return Mathf.RoundToInt(timeLeft) * 10 + lives * 100;
        }

        Button FinalButton(string name, float y, System.Action onClick)
        {
            var btn = UIFactory.InteractButton(Root, name, "", 461f, y, 247f, 76f);
            var state = btn.spriteState;
            state.disabledSprite = Assets.Ui("interact-btn-disabled");
            btn.spriteState = state;
            UIFactory.OnClick(btn, onClick);
            btn.gameObject.SetActive(false);
            return btn;
        }

        // ============ SEQUENCE ============

        public void ShowFinalScreen(GameState state)
        {
            currentState = state;
            var dm = DayManager.I;
            if (state == GameState.Win)
            {
                int before = dm.unlockedDays;
                dm.CompleteCurrentDay(score);
                dayUnlockedNow = dm.unlockedDays > before;
            }
            AddDaySummary();
            AudioManager.I.StopGameMusic();
            recipeImage.sprite = Assets.Recipe("recipe_003_wrong");

            var finalTexts = menuLabels.Dict("final_screen");
            switch (state)
            {
                case GameState.TimeUp:
                    bg.sprite = Assets.Background("bad_score_bg");
                    newtonImage.sprite = Assets.Newton("newton_sad");
                    messageLabel.text = finalTexts.Str("time_up");
                    AudioManager.I.PlayTimeUp();
                    break;
                case GameState.Win:
                    bg.sprite = Assets.Background("good_score_bg");
                    recipeImage.sprite = Assets.Recipe("recipe_003");
                    newtonImage.sprite = Assets.Newton("newton_happy");
                    messageLabel.text = finalTexts.Str("win");
                    AudioManager.I.PlayWin();
                    StartConfettiCelebration();
                    break;
                case GameState.GameOver:
                    bg.sprite = Assets.Background("bad_score_bg");
                    newtonImage.sprite = Assets.Newton("newton_sad");
                    messageLabel.text = finalTexts.Str("game_over");
                    AudioManager.I.PlayGameOver();
                    break;
            }

            FinalSequence().Play(this);
            Runner.After(3.5f, () => StartNewtonAnimation(state), this);
            Runner.After(5f, () =>
            {
                scoreContainer.gameObject.SetActive(true);
                if (daySummary != null) daySummary.gameObject.SetActive(true);
                ShowNameInput();
            }, this);
        }

        /// <summary>The "final_sequence" animation of FinalScreen.tscn.</summary>
        static readonly float[] MsgTimes = { 0f, 0.166667f, 0.498737f, 2f };
        static readonly Vector2[] MsgPosValues = { new Vector2(-232f, -228f), new Vector2(215f, 112f), new Vector2(215.056f, 111.956f), new Vector2(372f, -10f) };
        static readonly Vector2[] MsgScaleValues = { new Vector2(5f, 5f), new Vector2(1.99542f, 1.99542f), new Vector2(1.995f, 1.995f), new Vector2(1.2f, 1.2f) };
        static readonly float[] RecipePosTimes = { 2.3f, 2.5109f };
        static readonly Vector2[] RecipePosValues = { new Vector2(-400f, 466f), new Vector2(694f, 400f) };
        static readonly float[] RecipeColorTimes = { 2.3f, 2.5f };
        static readonly Color[] RecipeColorValues = { new Color(1f, 1f, 1f, 0.341176f), Color.white };
        static readonly float[] NewtonPosTimes = { 3.1f, 3.4f, 3.6996f };
        static readonly Vector2[] NewtonPosValues = { new Vector2(-500f, 217f), new Vector2(-125f, 217f), new Vector2(-208f, 161f) };
        static readonly float[] NewtonScaleTimes = { 3.4f, 3.6996f };
        static readonly Vector2[] NewtonScaleValues = { new Vector2(0.135f, 0.135f), new Vector2(0.175f, 0.175f) };
        static readonly float[] ScorePosTimes = { 3.6096f, 3.8382f };
        static readonly Vector2[] ScorePosValues = { new Vector2(384f, 900f), new Vector2(460f, 294f) };
        static readonly float[] ScoreAlphaTimes = { 3.6131f, 4.2669f };
        static readonly float[] ScoreAlphaValues = { 0.105882f, 1f };
        static readonly float[] BgColorTimes = { 0.466667f, 1.7f };
        static readonly Color[] BgColorValues = { new Color(0.121512f, 0.0134418f, 0.0559318f, 0.14902f), Color.white };

        KeyframeAnimation FinalSequence()
        {
            return new KeyframeAnimation(4.5f)
                .Vector2(message.SetPos, MsgTimes, MsgPosValues)
                .Vector2(message.SetScale, MsgTimes, MsgScaleValues)
                .Vector2(recipe.SetPos, RecipePosTimes, RecipePosValues)
                .Color(c => recipeImage.color = c, RecipeColorTimes, RecipeColorValues)
                .Vector2(newton.SetPos, NewtonPosTimes, NewtonPosValues)
                .Vector2(newton.SetScale, NewtonScaleTimes, NewtonScaleValues)
                .Vector2(scoreContainer.SetPos, ScorePosTimes, ScorePosValues)
                .Float(a => Fx.SetAlpha(scoreContainer, a), ScoreAlphaTimes, ScoreAlphaValues)
                .Color(c => bg.color = c, BgColorTimes, BgColorValues);
        }

        /// <summary>The day's summary on the paper, above the score.</summary>
        void AddDaySummary()
        {
            var dm = DayManager.I;
            var day = dm.GetDay();
            if (day.Count == 0) return;
            int served = GlobalManager.I.satisfiedCustomers.Count;
            int total = day.Int("customers", served);
            var lines = new List<string> { dm.GetFullTitle() };
            if (currentState == GameState.Win) lines.Add(dm.Label(dm.IsLastDay ? "all_complete" : "day_complete"));
            lines.Add(dm.Label("served") + ": " + Mathf.Min(served, total) + "/" + total + "\n" + dm.Label("tips") + ": +" + dm.tipsToday);
            if (dayUnlockedNow) lines.Add(dm.Label("new_day_unlocked"));
            daySummary = UIFactory.Label(Root, "DaySummary", string.Join("\n", lines), Assets.Macondo, 20, UIFactory.Hex("#3b2414"),
                372f, 130f, 410f, 158f, TextAnchor.LowerCenter);
            daySummary.gameObject.SetActive(false);
        }

        // ============ NAME INPUT ============

        void ShowNameInput()
        {
            currentName = "";
            acceptingName = true;
            nameLabel.text = menuLabels.Str("enter_name", "Enter your name:") + "\n\n_";
            ShowButtons();
        }

        void UpdateNameDisplay()
        {
            nameLabel.text = menuLabels.Str("enter_name", "Enter your name:") + "\n\n" + currentName + "_";
        }

        void Update()
        {
            // Godot read keys from the very start; typing only shows once the label is there
            if (nameEntered) { enabled = false; return; }
            if (!Input.anyKeyDown) return;
            string typed = Input.inputString;
            for (int i = 0; i < typed.Length; i++)
            {
                char c = typed[i];
                if (c == '\b')
                {
                    if (currentName.Length > 0)
                    {
                        currentName = currentName.Substring(0, currentName.Length - 1);
                        UpdateNameDisplay();
                    }
                }
                else if (c == '\n' || c == '\r')
                {
                    if (currentName.Length > 0) StartCoroutine(SubmitName());
                    return;
                }
                else if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || c == ' ')
                {
                    if (currentName.Length < MaxNameLength)
                    {
                        currentName += char.ToUpperInvariant(c);
                        UpdateNameDisplay();
                    }
                }
            }
        }

        IEnumerator SubmitName()
        {
            nameEntered = true;
            message.gameObject.SetActive(false);
            scoreContainer.gameObject.SetActive(false);
            AnimateLoadingLabel();
            yield return StoreInTalo(currentName, score);
            StopLoadingAnimation();
            yield return ShowRankingWithAnimation();
        }

        void AnimateLoadingLabel()
        {
            loadingLabel.gameObject.SetActive(true);
            loadingLabel.text = Texts.Loading;
            loadingTimer?.Stop();
            loadingTimer = Runner.Every(DotSpeed, () =>
            {
                currentDots = (currentDots + 1) % (MaxDots + 1);
                loadingLabel.text = Texts.Loading + new string('.', currentDots);
            }, this);
        }

        void StopLoadingAnimation()
        {
            loadingTimer?.Stop();
            loadingLabel.gameObject.SetActive(false);
            currentDots = 0;
        }

        IEnumerator StoreInTalo(string username, int value)
        {
            yield return TaloClient.Identify("username", username);
            yield return TaloClient.AddEntry(GameConfig.LeaderboardInternalName, value);
            BuildEntries();
        }

        // ============ RANKING ============

        IEnumerator ShowRankingWithAnimation()
        {
            loadingLabel.gameObject.SetActive(false);
            cachedEntries = TaloClient.CachedEntries(GameConfig.LeaderboardInternalName);

            // The player is the newest entry with their name and score
            playerPosition = -1;
            for (int i = 0; i < cachedEntries.Count; i++)
            {
                if (cachedEntries[i].identifier == currentName && (int)cachedEntries[i].score == score)
                {
                    playerPosition = i;
                    break;
                }
            }
            if (playerPosition == -1) playerPosition = cachedEntries.Count - 1;

            if (cachedEntries.Count == 0)
            {
                // Offline or empty board
                FreeContainerChildren();
                var empty = UIFactory.Label(rankingContainer, "Empty", menuLabels.Dict("ranking").Str("empty", "Be the first on the leaderboard!"),
                    null, 30, Color.white, 0, 0, 594f, 0f, TextAnchor.UpperLeft);
                UITheme.Ranking.Apply(empty);
                rankingContainer.gameObject.SetActive(true);
                ShowButtons();
                yield break;
            }

            // Phase 1: top 5
            BuildTopEntries();
            rankingContainer.gameObject.SetActive(true);
            Fx.SetAlpha(rankingContainer, 1f);
            yield return Runner.Wait(1.2f);

            // Phase 2: fade out
            var fadeOut = Runner.Tween(this);
            fadeOut.Alpha(rankingContainer, 0f, 0.3f);
            yield return fadeOut.Wait();

            // Phase 3: around the player
            BuildContextualEntries();
            var fadeIn = Runner.Tween(this);
            fadeIn.Alpha(rankingContainer, 1f, 0.4f);
            yield return fadeIn.Wait();

            ShowButtons();
        }

        void BuildEntries()
        {
            FreeContainerChildren();
            cachedEntries = TaloClient.CachedEntries(GameConfig.LeaderboardInternalName);
            foreach (var e in cachedEntries) CreateEntry(e);
        }

        void BuildTopEntries()
        {
            FreeContainerChildren();
            for (int i = 0; i < Mathf.Min(5, cachedEntries.Count); i++) CreateEntry(cachedEntries[i]);
        }

        void BuildContextualEntries()
        {
            FreeContainerChildren();
            if (playerPosition == -1 || cachedEntries.Count == 0) return;
            int start = Mathf.Max(0, playerPosition - 1);
            int end = Mathf.Min(cachedEntries.Count - 1, playerPosition + 1);
            // In the top 3: show the top 5
            if (playerPosition < 3)
            {
                end = Mathf.Min(4, cachedEntries.Count - 1);
                start = 0;
            }
            for (int i = start; i <= end; i++) CreateEntry(cachedEntries[i], i == playerPosition);
        }

        void CreateEntry(TaloClient.Entry entry, bool highlight = false)
        {
            string player = string.IsNullOrEmpty(entry.identifier) ? "Jugador" : entry.identifier;
            var label = UIFactory.Label(rankingContainer, "Entry", entry.position + ". " + player + " - " + (int)entry.score,
                null, 30, Color.white, 0, 0, 594f, 0f, TextAnchor.UpperLeft);
            var style = UITheme.Ranking;
            if (highlight)
            {
                style.color = new Color(1f, 0.85f, 0.2f);
                style.size = 56;
            }
            style.Apply(label);
        }

        void FreeContainerChildren() => UIFactory.Clear(rankingContainer);

        // ============ BUTTONS ============

        void ShowButtons()
        {
            var dm = DayManager.I;
            // Days: next day after a win, or retry the same day
            string play;
            if (currentState == GameState.Win) play = dm.Label(dm.IsLastDay ? "choose_other" : "next_day");
            else play = dm.Label("retry_day");
            UIFactory.ButtonLabel(playAgainBtn).text = play;
            UIFactory.ButtonLabel(backToMenuBtn).text = menuLabels.Str("back_to_menu", "Main menu");

            AnimateButton(playAgainBtn, 0f);
            AnimateButton(backToMenuBtn, 0.15f);
        }

        void AnimateButton(Button btn, float delay)
        {
            btn.gameObject.SetActive(true);
            var rt = (RectTransform)btn.transform;
            Fx.SetAlpha(btn, 0f);
            rt.SetScale(new Vector2(0.8f, 0.8f));
            var t = Runner.Tween(btn).SetParallel(true);
            t.Alpha(btn, 1f, 0.4f).SetDelay(delay);
            t.Scale(rt, Vector2.one, 0.4f).SetDelay(delay).SetTrans(Trans.Back).SetEase(Ease.Out);
        }

        void OnBtnPlayAgainPressed()
        {
            AudioManager.I.PlayClick();
            var dm = DayManager.I;
            Destroy(gameObject);
            // Retry day: start the day the player failed on again from its
            // beginning, with fresh lives and timer (StartDay resets them and
            // keeps the saved progression and upgrades)
            if (currentState != GameState.Win) GameController.I.StartDay(dm.currentDayIdx);
            // Between days the shop opens to spend the tips
            else if (dm.IsLastDay) GameController.I.LoadShop(-1);
            else GameController.I.LoadShop(dm.currentDayIdx + 1);
        }

        void OnBtnBackToMenuPressed()
        {
            AudioManager.I.PlayClick();
            Destroy(gameObject);
            GameController.I.LoadMainMenu();
        }

        // ============ CELEBRATION ============

        void StartConfettiCelebration()
        {
            if (AccessibilitySettings.ReducedMotion) return;
            if (confettiContainer != null) Destroy(confettiContainer.gameObject);
            confettiContainer = UIFactory.Full(Root, "ConfettiContainer");
            confettiTimer?.Stop();
            confettiTimer = Runner.Every(0.05f, CreateConfettiParticle, this);
            Runner.After(5f, () => confettiTimer?.Stop(), this);
        }

        static readonly Color[] ConfettiColors =
        {
            new Color(1f, 0.3f, 0.3f), new Color(1f, 0.8f, 0.2f), new Color(0.3f, 0.8f, 0.3f),
            new Color(0.3f, 0.6f, 1f), new Color(1f, 0.5f, 0.8f), new Color(0.8f, 0.4f, 1f),
        };

        void CreateConfettiParticle()
        {
            if (confettiContainer == null) return;
            var c = UIFactory.Solid(confettiContainer, "Confetti", ConfettiColors.PickRandom(),
                Random.Range(0f, Stage.Width), -20f, Random.Range(8f, 16f), Random.Range(4f, 8f), false);
            var rt = c.rectTransform;
            float rotation = Random.value * Mathf.PI * 2f;
            rt.SetRotation(rotation);
            float duration = Random.Range(2f, 4f);
            var t = Runner.Tween(c).SetParallel(true);
            t.PosY(rt, Stage.Height + 50f, duration).SetTrans(Trans.Quad).SetEase(Ease.In);
            t.PosX(rt, rt.GetPos().x + Random.Range(-100f, 100f), duration);
            t.Rotation(rt, rotation + Random.Range(-Mathf.PI * 2f, Mathf.PI * 2f), duration);
            t.SetParallel(false);
            t.Free(c);
        }

        void StartNewtonAnimation(GameState state)
        {
            if (AccessibilitySettings.ReducedMotion)
            {
                // Tears still tell the result, without the sway
                if (state != GameState.Win) CreateTearEffect();
                return;
            }
            var originalScale = newton.GetScale();
            if (state == GameState.Win)
            {
                var bounce = Runner.Tween(this).SetLoops();
                bounce.Scale(newton, originalScale * 1.1f, 0.2f).SetTrans(Trans.Sine);
                bounce.Scale(newton, originalScale * 0.95f, 0.2f).SetTrans(Trans.Sine);
                bounce.Scale(newton, originalScale, 0.1f);
                var rotation = Runner.Tween(this).SetLoops();
                rotation.Rotation(newton, 5f * Mathf.Deg2Rad, 0.15f);
                rotation.Rotation(newton, -5f * Mathf.Deg2Rad, 0.3f);
                rotation.Rotation(newton, 0f, 0.15f);
            }
            else
            {
                // Sad: slow sway and tears
                float y = newton.GetPos().y;
                var sway = Runner.Tween(this).SetLoops();
                sway.PosY(newton, y + 5f, 1f).SetTrans(Trans.Sine);
                sway.PosY(newton, y - 5f, 1f).SetTrans(Trans.Sine);
                CreateTearEffect();
            }
        }

        void CreateTearEffect()
        {
            var tears = Runner.Every(0.8f, () =>
            {
                var p = newton.GetPos();
                var tear = UIFactory.Solid(Root, "Tear", new Color(0.5f, 0.7f, 1f, 0.8f), p.x + Random.Range(-20f, 20f), p.y + 30f, 4f, 8f, false);
                var t = Runner.Tween(tear);
                t.PosY(tear.rectTransform, p.y + 90f, 0.8f);
                t.Parallel().Alpha(tear, 0f, 0.8f);
                t.Free(tear);
            }, this);
            Runner.After(6f, tears.Stop, this);
        }
    }
}
