using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// Port of UILayer.tscn + GameHUD.gd + UILayerManager: hearts, clock,
    /// the customer's message with its help button, pause and encyclopedia buttons.
    /// </summary>
    public class UILayer : MonoBehaviour
    {
        public static UILayer I { get; private set; }

        Stage stage;
        RectTransform gameHud;
        RectTransform heartsContainer;
        readonly List<Image> heartImages = new List<Image>(6);
        RectTransform hudContainer;
        Text timerLabel;
        GlyphOutline timerOutline;
        RectTransform messageTexture;
        Text messageText;
        Button btnHelp;
        Text btnHelpLabel;
        Button pauseBtn;
        Encyclopedia encyclopedia;
        Coroutine typing;
        int lastDisplayedSeconds = -1;

        const float TypingSpeed = 0.01f;
        static readonly WaitForSeconds TypingWait = new WaitForSeconds(TypingSpeed);
        // Light fill with a dark outline, readable without a backing panel
        static readonly Color TimerText = UIFactory.Hex("#fff6df");
        static readonly Color TimerOutline = UIFactory.Hex("#19211f");

        /// <summary>UILayerManager.init_ui_layer: created once, on the first day.</summary>
        public static UILayer Ensure()
        {
            if (I != null) return I;
            var go = new GameObject("UILayer");
            go.transform.SetParent(GameController.I.transform.parent, false);
            I = go.AddComponent<UILayer>();
            I.Build();
            return I;
        }

        public bool Visible
        {
            get => stage.gameObject.activeSelf;
            set => stage.gameObject.SetActive(value);
        }

        void Build()
        {
            stage = Stage.Create("UILayer", 1, transform);
            var root = stage.Root;

            gameHud = UIFactory.Full(root, "GameHUD");
            BuildHud();
            BuildMessage();

            pauseBtn = UIFactory.TextureButton(root, "PauseBtn", Assets.Ui("pause_btn"), null, 1069f, 27f, 49f, 49f);
            UIFactory.OnClick(pauseBtn, OnPauseBtnPressed);

            var toolsBtn = UIFactory.TextureButton(root, "ToolsBtn", Assets.Ui("tools-btn"), null, 36f, 27f, 76f, 71f);
            ((RectTransform)toolsBtn.transform).SetScale(new Vector2(0.65f, 0.65f));
            encyclopedia = Encyclopedia.Create(root);
            UIFactory.OnClick(toolsBtn, encyclopedia.Open);

            gameHud.gameObject.SetActive(false);

            var gm = GlobalManager.I;
            gm.LivesChanged += UpdateHearts;
            gm.TimeChanged += UpdateTimer;
            gm.TimeUp += Hide;
            gm.GameOver += Hide;
            gm.Win += Hide;
            GameController.I.IngredientsMinigameFinished += InvertLabelColors;
        }

        void OnDestroy()
        {
            if (I == this) I = null;
            var gm = GlobalManager.I;
            if (gm == null) return;
            gm.LivesChanged -= UpdateHearts;
            gm.TimeChanged -= UpdateTimer;
            gm.TimeUp -= Hide;
            gm.GameOver -= Hide;
            gm.Win -= Hide;
            if (GameController.I != null) GameController.I.IngredientsMinigameFinished -= InvertLabelColors;
        }

        void Hide() => Visible = false;

        // ============ HUD ============

        void BuildHud()
        {
            var container = UIFactory.Rect(gameHud, "HUDContainer", 416.5f, 15f, 287f, 64f);
            hudContainer = container;
            var h = Layout.HBox(container, 2f, TextAnchor.LowerLeft);
            var fit = container.gameObject.AddComponent<ContentSizeFitter>();
            fit.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

            heartsContainer = UIFactory.Rect(container, "Hearts");
            Layout.HBox(heartsContainer, 4f, TextAnchor.MiddleLeft);
            Layout.Element(heartsContainer, minHeight: 64f);

            var spacer = UIFactory.Rect(container, "Spacer");
            Layout.Element(spacer, minWidth: 38f);

            timerLabel = UIFactory.Label(container, "TimerLabel", "03:00", Assets.Macondo, 54, TimerText, 0, 0, 0, 0, TextAnchor.LowerCenter, false);
            timerOutline = UIFactory.AddOutline(timerLabel, TimerOutline, 10f);
        }

        /// <summary>Horizontal span of hearts + clock in stage pixels (min x, max x).</summary>
        public Vector2 HudSpan
        {
            get
            {
                float x = hudContainer.GetPos().x;
                return new Vector2(x, x + hudContainer.sizeDelta.x);
            }
        }

        void UpdateHearts(int current, int maxLives)
        {
            var full = Assets.Ui("heart_full");
            var empty = Assets.Ui("heart_empty");
            while (heartImages.Count < maxLives)
            {
                var heart = UIFactory.Image(heartsContainer, "Heart", empty, 0, 0, 64f, 64f, true);
                Layout.Element(heart, minWidth: 64f, minHeight: 64f);
                heartImages.Add(heart);
            }
            for (int i = 0; i < heartImages.Count; i++)
            {
                bool active = i < maxLives;
                var heart = heartImages[i];
                if (heart.gameObject.activeSelf != active) heart.gameObject.SetActive(active);
                if (active)
                {
                    var sp = i < current ? full : empty;
                    if (heart.sprite != sp) heart.sprite = sp;
                }
            }
        }

        void UpdateTimer(float time)
        {
            int seconds = (int)time;
            if (seconds == lastDisplayedSeconds) return;
            lastDisplayedSeconds = seconds;
            timerLabel.text = (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
        }

        public void ShowHud()
        {
            Visible = true;
            gameHud.gameObject.SetActive(true);
            UpdateHearts(GlobalManager.I.lives, GlobalManager.I.maxLives);
            UpdateTimer(GlobalManager.I.timeLeft);
        }

        /// <summary>Swaps the clock's fill and outline colors (minigame open or closed).</summary>
        public void InvertLabelColors()
        {
            var fill = timerLabel.color;
            timerLabel.color = timerOutline.effectColor;
            timerOutline.effectColor = fill;
            timerOutline.size = 6f;
        }

        public void ResetTimerColors()
        {
            timerLabel.color = TimerText;
            timerOutline.effectColor = TimerOutline;
            timerOutline.size = 10f;
        }

        // ============ CUSTOMER MESSAGE ============

        void BuildMessage()
        {
            var img = UIFactory.Image(gameHud, "MessageTexture", Assets.Ui("text_message"), 16f, 4f, 1120f, 720f);
            messageTexture = img.rectTransform;
            messageText = UIFactory.Label(messageTexture, "RichTextLabel", "", Assets.Macondo, 42, Color.white, 192f, 202f, 737f, 192f, TextAnchor.UpperLeft);
            UITheme.CustomerMessage.Apply(messageText);
            btnHelp = UIFactory.InteractButton(messageTexture, "BtnHelp", Texts.HelpCustomer, 450.5f, 413f, 251f, 79f);
            btnHelpLabel = UIFactory.ButtonLabel(btnHelp);
            UIFactory.OnClick(btnHelp, OnBtnHelpPressed);
            btnHelp.gameObject.SetActive(false);
            messageTexture.gameObject.SetActive(false);
        }

        public void ShowMessage(string message = "...")
        {
            messageTexture.gameObject.SetActive(true);
            btnHelp.gameObject.SetActive(false);
            messageText.text = "";
            if (typing != null) StopCoroutine(typing);
            typing = StartCoroutine(TypeMessage(message));
        }

        IEnumerator TypeMessage(string message)
        {
            for (int i = 1; i <= message.Length; i++)
            {
                messageText.text = message.Substring(0, i);
                yield return TypingWait;
            }
            typing = null;
            btnHelpLabel.text = Texts.HelpCustomer;
            btnHelp.gameObject.SetActive(true);
        }

        public void HideMessage()
        {
            if (typing != null) StopCoroutine(typing);
            typing = null;
            messageTexture.gameObject.SetActive(false);
        }

        /// <summary>Help the customer: Newton opens the recipe book.</summary>
        void OnBtnHelpPressed()
        {
            var audio = AudioManager.I;
            audio.PlayClick();
            audio.StopCustomer();
            audio.PlayNewtonHumming();
            messageTexture.gameObject.SetActive(false);
            InvertLabelColors();
            if (!GlobalManager.I.isMinigameOverlayVisible) GameController.I.ShowMinigame();
        }

        // ============ PAUSE ============

        /// <summary>The pause button opens the same pause menu as ESC.</summary>
        void OnPauseBtnPressed()
        {
            var gc = GameController.I;
            if (gc.isPaused) gc.ResumeGame();
            else if (GameController.TreePaused) GameController.SetTreePaused(false);
            else gc.PauseGame();
            SyncPauseIcon();
        }

        public void SyncPauseIcon()
        {
            var img = (Image)pauseBtn.targetGraphic;
            img.sprite = Assets.Ui(GameController.TreePaused ? "playbtn" : "pause_btn");
        }
    }
}
