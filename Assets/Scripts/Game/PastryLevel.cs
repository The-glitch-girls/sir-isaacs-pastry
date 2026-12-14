using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.Data;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// The café (PastryLevel1.tscn + pastry_level_1.gd): customers come in one
    /// by one, Newton picks a recipe and the ingredients cross the table.
    /// Split in partial files: customers, table, recipe panel, effects and boss.
    /// </summary>
    public partial class PastryLevel : GameScreen
    {
        public event Action IngredientsTimeout;

        Image fondo;
        RectTransform characters;
        /// <summary>The level's own CanvasLayer (layer 2 in Godot).</summary>
        Stage uiStage;
        RectTransform uiLayer;

        public Customer currentCustomer;
        int currentCustomerIndex;
        Text dayLabel, tipsLabel;

        // Double orders (to go): portions still to prepare
        int portionsTotal = 1;
        int portionsRemaining = 1;
        // Boss: what was collected for her first recipe (the one judged at the end)
        List<string> bossFirstCollected = new List<string>();

        protected override void Build()
        {
            fondo = UIFactory.Image(Root, "Fondo", Assets.Background("level1"), 0f, 0f, Stage.Width, Stage.Height);
            characters = UIFactory.Full(Root, "Personajes");
            UIFactory.Image(Root, "Barra", Assets.Background("mesa"), 0f, 572f, 1152f, 80f);
            uiStage = Stage.Create("LevelUILayer", 3, GameController.I.transform);
            uiLayer = uiStage.Root;

            Runner.After(0f, StartLevelMusic, this);

            var gc = GameController.I;
            gc.ShowNewtonLayer();
            // The customer queue depends on the day (DayManager / days.json)
            var combos = GetRandomCombinations(99);
            var dayCustomers = DayManager.I.BuildCustomerQueue(combos);
            if (GameConfig.IsTesting && dayCustomers.Count > 1) dayCustomers = dayCustomers.GetRange(0, 1);
            GlobalManager.I.InitializeCustomers(dayCustomers);
            AudioManager.I.PlayCrowdTalking();

            GlobalManager.I.InitializeRecipes("level1");
            // "Day N" card: the clock does not run until the café opens
            ShowDayIntroCard();

            ApplyDayTint();
            ShowDayLabel();
        }

        void OnDestroy()
        {
            if (uiStage != null) Destroy(uiStage.gameObject);
            var gm = GlobalManager.I;
            if (gm != null)
            {
                gm.Win -= HideDayLabel;
                gm.TimeUp -= HideDayLabel;
                gm.GameOver -= HideDayLabel;
            }
            if (DayManager.I != null) DayManager.I.TipsChanged -= OnTipsChanged;
        }

        void ShowDayIntroCard()
        {
            GlobalManager.I.PauseGame();
            var card = DayIntroCard.Create(GameController.I.transform);
            card.DayStarted += OnDayStarted;
        }

        void OnDayStarted()
        {
            if (this == null) return;
            GlobalManager.I.ResumeGame();
            SpawnNextCustomer();
        }

        /// <summary>Each day recolors the café (no new art, only modulate).</summary>
        void ApplyDayTint()
        {
            fondo.color = UIFactory.Hex(JsonExt.ToStr(DayManager.I.GetValue("tint", "#ffffff")));
        }

        /// <summary>"Day N" and the title on two lines in the corner under the tools button, and the tips below.</summary>
        void ShowDayLabel()
        {
            var dm = DayManager.I;
            dayLabel = UIFactory.Label(uiLayer, "DayLabel", dm.GetFullTitle(), Assets.Macondo, 27, new Color(1f, 0.97f, 0.88f),
                20f, 76f, 216f, 66f, TextAnchor.UpperLeft, false);
            AddLegibleOutline(dayLabel);
            tipsLabel = UIFactory.Label(uiLayer, "TipsLabel", "", Assets.Macondo, 25, UIFactory.Hex("#ffe27a"),
                20f, 146f, 216f, 34f, TextAnchor.UpperLeft, false);
            AddLegibleOutline(tipsLabel);
            OnTipsChanged(dm.coins);
            dm.TipsChanged += OnTipsChanged;
            var gm = GlobalManager.I;
            gm.Win += HideDayLabel;
            gm.TimeUp += HideDayLabel;
            gm.GameOver += HideDayLabel;
        }

        /// <summary>
        /// Readable over the bright café without a backing panel: two stacked dark
        /// outlines in four directions plus a soft drop shadow.
        /// </summary>
        static void AddLegibleOutline(Text label)
        {
            var dark = new Color(0f, 0f, 0f, 0.95f);
            UIFactory.AddOutline(label, dark, 7f);
            var outer = label.gameObject.AddComponent<Outline>();
            outer.effectColor = new Color(0f, 0f, 0f, 0.8f);
            outer.effectDistance = new Vector2(4.5f, -4.5f);
            var shadow = label.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.6f);
            shadow.effectDistance = new Vector2(3f, -4f);
        }

        void OnTipsChanged(int total)
        {
            if (tipsLabel != null) tipsLabel.text = DayManager.I.Label("tips") + ": " + total;
        }

        void HideDayLabel()
        {
            if (dayLabel != null) dayLabel.gameObject.SetActive(false);
            if (tipsLabel != null) tipsLabel.gameObject.SetActive(false);
        }

        void StartLevelMusic()
        {
            var audio = AudioManager.I;
            audio.StopEndMusic();
            audio.PlayGameMusic();
            audio.PlayCrowdTalking();
        }

        static List<object> GetRandomCombinations(int count)
        {
            var combos = new List<object>(GameDatabase.Combinations);
            combos.Shuffle();
            return combos.GetRange(0, Mathf.Min(count, combos.Count));
        }

        // ============ CUSTOMERS ============

        void SpawnNextCustomer()
        {
            var gm = GlobalManager.I;
            gm.recipeStarted = false;
            var next = gm.GetNextCustomer();
            if (next.Count == 0)
            {
                RaiseLevelCleared();
                return;
            }

            // Progressive speed
            currentCustomerIndex++;
            // Music speeds up with every customer (Club Penguin style)
            if (currentCustomerIndex > 1) AudioManager.I.SpeedUpMusicGradually(0.03f);

            var customer = Customer.Create(characters);
            currentCustomer = customer;
            customer.gameObject.SetActive(false); // avoid seeing the new customer in the corner
            customer.Setup(next, gm.gameLanguage);
            customer.patienceLimit = DayManager.I.GetPatience(next.Str("character_id"));
            portionsTotal = next.Int("portions", 1);
            portionsRemaining = portionsTotal;
            bossFirstCollected = new List<string>();
            if (next.Bool("boss", false)) DressBoss(next);

            customer.ArrivedAtCenter += OnCustomerSeated;
            customer.ListenCustomerPressed += OnListenCustomerPressed;
            customer.PatienceExpired += OnCustomerPatienceExpired;
            customer.SetState(CustomerState.Entering);

            Runner.After(0f, () =>
            {
                if (customer == null) return;
                customer.gameObject.SetActive(true);
                customer.Root.SetCenter(customer.InitialPosition);
                customer.MoveTo(customer.TargetPosition);
            }, this);
        }

        void OnCustomerSeated(Customer c) { }

        void OnListenCustomerPressed()
        {
            if (currentCustomer == null) return;
            UILayer.I.ShowMessage(currentCustomer.texts.Tr(currentCustomer.language));
        }

        /// <summary>The customer got tired of waiting (days with limited patience).</summary>
        void OnCustomerPatienceExpired()
        {
            if (currentCustomer == null) return;
            currentCustomer.HideListenButton();
            UILayer.I.HideMessage();
            AudioManager.I.StopCustomer();
            GlobalManager.I.LoseLife();
            ShowCustomerReaction(false);
        }

        public void OnIngredientsMinigameStarted()
        {
            if (currentCustomer != null) currentCustomer.HideListenButton();
        }

        /// <summary>The reaction (animation + sfx) lasts at most 2.5 s; the next customer overlaps the exit.</summary>
        public void ShowCustomerReaction(bool success) => StartCoroutine(CustomerReaction(success));

        IEnumerator CustomerReaction(bool success)
        {
            if (currentCustomer != null)
            {
                var pos = currentCustomer.Root.GetCenter();
                if (success)
                {
                    currentCustomer.ReactHappy();
                    CreateCelebrationEffect(pos);
                }
                else
                {
                    currentCustomer.ReactAngry();
                    ShowLifeLostAnimation(pos);
                }
            }

            yield return new WaitForSeconds(0.8f);

            if (currentCustomer == null) yield break;
            var exiting = currentCustomer;
            var exitPos = new Vector2(Stage.Width + 200f, exiting.Root.GetCenter().y);
            // Face right
            exiting.sprite.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
            var t = Runner.Tween(exiting).SetParallel(true);
            t.Center(exiting.Root, exitPos, 1.5f).SetTrans(Trans.Linear);
            t.Scale(exiting.Root, exiting.Root.GetScale() * 0.8f, 1.5f);
            t.SetParallel(false);
            t.Free(exiting);

            // Overlap: bring the next customer while this one leaves
            yield return new WaitForSeconds(0.3f);
            currentCustomer = null;
            AudioManager.I.StopCustomer();
            SpawnNextCustomer();
        }
    }
}
