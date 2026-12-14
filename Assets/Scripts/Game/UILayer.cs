using System.Collections;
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
        RectTransform hudContainer;
        Text timerLabel;
        Outline timerOutline;
        RectTransform messageTexture;
        RectTransform timerPanel;
        Text messageText;
        Button btnHelp;
        Button pauseBtn;
        Encyclopedia encyclopedia;
        Coroutine typing;

        const float TypingSpeed = 0.01f;
        static readonly Color TimerColor = UIFactory.Hex("#a79e91");
        static readonly Color TimerText = UIFactory.Hex("#fff6df");
        static readonly Color TimerOutline = new Color(0f, 0f, 0f, 0.95f);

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
            timerOutline = UIFactory.AddOutline(timerLabel, TimerOutline, 8f);
            var timerShadow = timerLabel.gameObject.AddComponent<Shadow>();
            timerShadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            timerShadow.effectDistance = new Vector2(2f, -2f);

            // Semi-transparent dark backing behind the clock, following its place in the row
            timerPanel = UIFactory.Solid(gameHud, "TimerPanel", new Color(0.06f, 0.04f, 0.03f, 0.62f), 0f, 0f, 10f, 10f, false).rectTransform;
            timerPanel.SetAsFirstSibling();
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
            UIFactory.Clear(heartsContainer);
            for (int i = 0; i < maxLives; i++)
            {
                var heart = UIFactory.Image(heartsContainer, "Heart", Assets.Ui(i < current ? "heart_full" : "heart_empty"), 0, 0, 64f, 64f, true);
                Layout.Element(heart, minWidth: 64f, minHeight: 64f);
            }
        }

        void UpdateTimer(float time)
        {
            int seconds = (int)time;
            timerLabel.text = (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
        }

        public void ShowHud()
        {
            Visible = true;
            gameHud.gameObject.SetActive(true);
            UpdateHearts(GlobalManager.I.lives, GlobalManager.I.maxLives);
            UpdateTimer(GlobalManager.I.timeLeft);
        }

        readonly Vector3[] timerCorners = new Vector3[4];

        void LateUpdate()
        {
            if (timerPanel == null || timerLabel == null) return;
            var rt = timerLabel.rectTransform;
            rt.GetWorldCorners(timerCorners);
            var min = gameHud.InverseTransformPoint(timerCorners[0]);
            var max = gameHud.InverseTransformPoint(timerCorners[2]);
            var hudRect = gameHud.rect;
            float x = min.x - hudRect.xMin - 12f;
            float y = hudRect.yMax - max.y - 6f;
            timerPanel.SetRect(x, y, max.x - min.x + 24f, max.y - min.y + 12f);
        }

        /// <summary>Swaps the clock's fill and outline colors (minigame open or closed).</summary>
        public void InvertLabelColors()
        {
            var fill = timerLabel.color;
            timerLabel.color = timerOutline.effectColor;
            timerOutline.effectColor = fill;
            timerOutline.effectDistance = new Vector2(3f, -3f);
        }

        public void ResetTimerColors()
        {
            timerLabel.color = TimerColor;
            timerOutline.effectColor = TimerOutline;
            timerOutline.effectDistance = new Vector2(5f, -5f);
        }

        // ============ CUSTOMER MESSAGE ============

        void BuildMessage()
        {
            var img = UIFactory.Image(gameHud, "MessageTexture", Assets.Ui("text_message"), 16f, 4f, 1120f, 720f);
            messageTexture = img.rectTransform;
            messageText = UIFactory.Label(messageTexture, "RichTextLabel", "", Assets.Macondo, 42, Color.white, 192f, 202f, 737f, 192f, TextAnchor.UpperLeft);
            UITheme.CustomerMessage.Apply(messageText);
            btnHelp = UIFactory.InteractButton(messageTexture, "BtnHelp", Texts.HelpCustomer, 450.5f, 413f, 251f, 79f);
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
                yield return new WaitForSeconds(TypingSpeed);
            }
            typing = null;
            UIFactory.ButtonLabel(btnHelp).text = Texts.HelpCustomer;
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
