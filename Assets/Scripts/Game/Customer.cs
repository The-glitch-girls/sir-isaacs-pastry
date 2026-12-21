using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// Port of Customer.tscn + customer.gd: walks in, waits with growing
    /// impatience, can run out of patience and reacts to the recipe.
    /// The root is a zero-size node centered on the customer (Node2D position).
    /// </summary>
    public class Customer : MonoBehaviour
    {
        public event Action<Customer> ArrivedAtCenter;
        public event Action ListenCustomerPressed;
        public event Action PatienceExpired;

        public float speed = 300f;

        public const float BaseStartX = -200f;
        public const float SpritePositionY = 414f;
        /// <summary>Horizontally centered in the play area (Godot used 1152/2 - 80, which looked off-center).</summary>
        public const float SpritePositionX = 1152f / 2f;
        public const float CustomerScale = 0.165f;
        /// <summary>The "hear their story" button is drawn smaller than the other buttons.</summary>
        public const float ListenButtonScale = 0.7f;

        public RectTransform Root => (RectTransform)transform;
        public RectTransform spriteRt;
        public Image sprite;
        Button btnListen;
        RectTransform btnListenRt;
        Text btnListenLabel;
        AudioSource sfxEntering;

        /// <summary>Godot self_modulate: a tint multiplied with the patience color (modulate).</summary>
        Color selfModulate = Color.white;
        Color modulate = Color.white;

        public Color SelfModulate
        {
            get => selfModulate;
            set { selfModulate = value; ApplyColor(); }
        }

        Color Modulate
        {
            set { modulate = value; ApplyColor(); }
        }

        void ApplyColor()
        {
            var next = modulate * selfModulate;
            if (sprite.color != next) sprite.color = next;
        }

        public string characterId;
        public string moodId;
        public Dictionary<string, object> texts;
        public string language;
        public CustomerState state = CustomerState.Entering;

        Tween idleTween;
        float wait;
        int currentPatienceLevel;
        static readonly float[] PatienceThresholds = { 8f, 16f, 24f };

        /// <summary>Seconds before leaving (0 = waits forever).</summary>
        public float patienceLimit;
        public float patienceTime;
        public bool beingServed;
        bool patienceDone;

        public static Customer Create(Transform parent)
        {
            var rt = UIFactory.Node(parent, "Customer", new Vector2(BaseStartX, SpritePositionY));
            var c = rt.gameObject.AddComponent<Customer>();
            c.Build();
            return c;
        }

        void Build()
        {
            sprite = UIFactory.Sprite2D(Root, "Sprite2D", Assets.Customer("adalovelace_entering"), Vector2.zero, 1f);
            spriteRt = sprite.rectTransform;
            spriteRt.SetScale(new Vector2(CustomerScale, CustomerScale));
            btnListen = UIFactory.InteractButton(Root, "BtnListen", Texts.ListenCustomer, 0f, 0f);
            btnListenRt = (RectTransform)btnListen.transform;
            btnListenLabel = UIFactory.ButtonLabel(btnListen);
            btnListenRt.SetScale(new Vector2(ListenButtonScale, ListenButtonScale));
            UIFactory.OnClick(btnListen, OnBtnListenPressed);
            btnListen.gameObject.SetActive(false);
            sfxEntering = gameObject.AddComponent<AudioSource>();
            sfxEntering.playOnAwake = false;
            sfxEntering.clip = Assets.Clip("Audio/sfx/global/sfx_entering");
            sfxEntering.volume = Mathf.Pow(10f, -15f / 20f) * AudioManager.I.SfxVolume;
        }

        void Update()
        {
            if (state != CustomerState.Seated) return;
            wait += Time.deltaTime;
            // Patience stops counting once Newton starts helping
            if (GlobalManager.I.isMinigameOverlayVisible) beingServed = true;
            if (!beingServed) patienceTime += Time.deltaTime;
            UpdatePatienceExpression();
            if (patienceLimit > 0 && !beingServed && !patienceDone && patienceTime >= patienceLimit)
            {
                patienceDone = true;
                PatienceExpired?.Invoke();
            }
        }

        public void Setup(Dictionary<string, object> data, string lang)
        {
            characterId = data.Str("character_id");
            moodId = data.Str("mood_id");
            texts = data.Dict("texts");
            language = lang;
            btnListen.gameObject.SetActive(false);
        }

        public void MoveTo(Vector2 target)
        {
            sfxEntering.Play();
            float dist = (target - Root.GetCenter()).magnitude;
            var t = Runner.Tween(this);
            t.Center(Root, target, dist / speed);
            t.Finished += CustomerPositioned;
        }

        void CustomerPositioned()
        {
            sfxEntering.Stop();
            SetState(CustomerState.Seated);
            btnListenLabel.text = Texts.ListenCustomer;
            btnListen.gameObject.SetActive(true);
            StartIdleAnimation();
            wait = 0f;
            ArrivedAtCenter?.Invoke(this);
        }

        public void SetState(CustomerState newState)
        {
            state = newState;
            switch (state)
            {
                case CustomerState.Entering:
                    LoadTexture(characterId + "_entering", "adalovelace_entering");
                    break;
                case CustomerState.Seated:
                    LoadTexture(characterId + "_" + moodId, "adalovelace_sleepy");
                    break;
                case CustomerState.Fail:
                    LoadTexture(characterId + "_" + moodId + "_fail", characterId + "_" + moodId);
                    break;
                case CustomerState.Success:
                    LoadTexture(characterId + "_happy", "adalovelace_happy");
                    break;
            }
            if (sprite.sprite != null) PositionListenButton();
        }

        void LoadTexture(string name, string altName)
        {
            var tex = Assets.Customer(name) ?? Assets.Customer(altName);
            UIFactory.SetSprite2D(sprite, tex, 1f);
        }

        /// <summary>The listen button right above the sprite.</summary>
        void PositionListenButton()
        {
            var texSize = GetSpriteSize();
            // The button is scaled around its top left corner, so place it by its drawn size
            var btnSize = btnListenRt.sizeDelta * ListenButtonScale;
            btnListenRt.SetPos(new Vector2(-btnSize.x / 2f, -texSize.y / 2f - btnSize.y - 10f));
        }

        public Vector2 GetSpriteSize() => sprite.sprite == null ? Vector2.zero : Assets.Size(sprite.sprite) * spriteRt.GetScale().x;

        public Vector2 InitialPosition => new Vector2(BaseStartX, SpritePositionY);
        public Vector2 TargetPosition => new Vector2(SpritePositionX, SpritePositionY);

        // ============ REACTIONS ============

        public void ReactAngry()
        {
            ResetWaitingState();
            var gm = GlobalManager.I;
            AudioManager.I.PlayCustomer(gm.CurrentCustomerGenre, gm.CurrentCustomerMood, true);
            SetState(CustomerState.Fail);
            gm.ReturnCustomer();
        }

        public void ReactHappy()
        {
            var gm = GlobalManager.I;
            // The tip depends on how long they waited before Newton helped
            var tip = DayManager.I.EarnTip(patienceTime, gm.currentCustomer.Int("portions", 1));
            if (tip.amount > 0) ShowTipPopup(tip.amount, tip.fast);
            ResetWaitingState();
            AudioManager.I.PlayCustomer(gm.CurrentCustomerGenre, "happy", true);
            SetState(CustomerState.Success);
            gm.MarkCustomerAsSatisfied();
        }

        void OnBtnListenPressed()
        {
            AudioManager.I.PlayClick();
            var gm = GlobalManager.I;
            if (gm.currentCustomer.Count == 0) return;
            AudioManager.I.PlayCustomer(gm.CurrentCustomerGenre, gm.CurrentCustomerMood);
            ListenCustomerPressed?.Invoke();
        }

        public void HideListenButton() => btnListen.gameObject.SetActive(false);

        // ============ WAITING ============

        void StartIdleAnimation()
        {
            if (idleTween != null && idleTween.IsRunning) return;
            if (AccessibilitySettings.ReducedMotion) return;
            idleTween = Runner.Tween(this).SetLoops();
            float originalY = spriteRt.GetCenter().y;
            // Subtle breathing
            idleTween.CenterY(spriteRt, originalY - 3f, 1f).SetTrans(Trans.Sine).SetEase(Ease.InOut);
            idleTween.CenterY(spriteRt, originalY + 2f, 1f).SetTrans(Trans.Sine).SetEase(Ease.InOut);
        }

        void StopIdleAnimation()
        {
            if (idleTween != null && idleTween.IsRunning) idleTween.Kill();
            idleTween = null;
            spriteRt.SetCenter(new Vector2(spriteRt.GetCenter().x, 0f));
        }

        void UpdatePatienceExpression()
        {
            int newLevel;
            if (patienceLimit > 0f)
            {
                // With a patience limit the faces warn before they leave
                float elapsed = beingServed ? 0f : patienceTime;
                if (elapsed >= patienceLimit * 0.9f) newLevel = 3;
                else if (elapsed >= patienceLimit * 0.7f) newLevel = 2;
                else if (elapsed >= patienceLimit * 0.4f) newLevel = 1;
                else newLevel = 0;
            }
            else
            {
                float elapsed = wait;
                if (elapsed >= PatienceThresholds[2]) newLevel = 3;
                else if (elapsed >= PatienceThresholds[1]) newLevel = 2;
                else if (elapsed >= PatienceThresholds[0]) newLevel = 1;
                else newLevel = 0;
            }
            if (newLevel == currentPatienceLevel) return;
            currentPatienceLevel = newLevel;
            ApplyPatienceVisual();
        }

        void ApplyPatienceVisual()
        {
            switch (currentPatienceLevel)
            {
                case 0:
                    Modulate = Color.white;
                    break;
                case 1:
                    Modulate = new Color(0.95f, 0.95f, 0.9f);
                    ShowImpatienceIndicator("...");
                    break;
                case 2:
                    Modulate = new Color(0.9f, 0.85f, 0.8f);
                    ShowImpatienceIndicator("?");
                    ShakeCustomer();
                    break;
                case 3:
                    Modulate = new Color(1f, 0.8f, 0.75f);
                    ShowImpatienceIndicator("!");
                    ShakeCustomer();
                    break;
            }
        }

        void ShowImpatienceIndicator(string symbol)
        {
            float y = -GetSpriteSize().y / 2f - 40f;
            var indicator = UIFactory.Label(Root, "Indicator", symbol, Assets.Macondo, 28, new Color(0.8f, 0.3f, 0.2f), 20f, y, 60f, 40f, TextAnchor.UpperLeft, false);
            Fx.SetAlpha(indicator, 0f);
            var t = Runner.Tween(indicator);
            t.Alpha(indicator, 1f, 0.2f);
            t.PosY(indicator.rectTransform, y - 15f, 0.3f).SetTrans(Trans.Back).SetEase(Ease.Out);
            t.Interval(1.5f);
            t.Alpha(indicator, 0f, 0.3f);
            t.Free(indicator);
        }

        void ShakeCustomer()
        {
            float x = spriteRt.GetCenter().x;
            var t = Runner.Tween(this);
            t.CenterX(spriteRt, x + 5f, 0.05f);
            t.CenterX(spriteRt, x - 5f, 0.1f);
            t.CenterX(spriteRt, x + 3f, 0.1f);
            t.CenterX(spriteRt, x, 0.05f);
        }

        void ResetWaitingState()
        {
            wait = 0f;
            patienceTime = 0f;
            currentPatienceLevel = 0;
            Modulate = Color.white;
            StopIdleAnimation();
        }

        /// <summary>"+12 tips" rising and fading above the customer.</summary>
        void ShowTipPopup(int amount, bool fast)
        {
            var parent = Root.parent;
            if (parent == null) return;
            var dm = DayManager.I;
            string text = "+" + amount + " " + dm.Label("tips").ToLowerInvariant();
            if (fast) text = dm.Label("fast") + "\n" + text;
            var center = Root.GetCenter();
            float top = center.y - GetSpriteSize().y / 2f;
            var label = UIFactory.Label(parent, "TipPopup", text, Assets.Macondo, 30, UIFactory.Hex("#ffd75e"),
                center.x - 160f, Mathf.Max(110f, top - 20f), 320f, 90f, TextAnchor.UpperCenter);
            UIFactory.AddOutline(label, UIFactory.Hex("#3b2414"), 8f);
            label.transform.SetAsLastSibling();
            var t = Runner.Tween(label);
            t.PosY(label.rectTransform, label.rectTransform.GetPos().y - 60f, 1.6f).SetTrans(Trans.Sine).SetEase(Ease.Out);
            t.Parallel().Alpha(label, 0f, 0.6f).SetDelay(1f);
            t.Free(label);
        }
    }
}
