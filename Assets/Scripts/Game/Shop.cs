using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// Shop between days (Shop.tscn + shop.gd): tips are spent on the
    /// upgrades from upgrades.json.
    /// </summary>
    public class Shop : GameScreen
    {
        public static readonly Vector2 CardSize = new Vector2(236f, 330f);
        public const float CardGap = 22f;
        static readonly Color Brown = UIFactory.Hex("#3b2414");
        static readonly Color Cream = UIFactory.Hex("#fff4dc");
        static readonly Color Gold = UIFactory.Hex("#ffd75e");
        static readonly Color OutlineColor = UIFactory.Hex("#19211f");

        Text coinsLabel;
        RectTransform cardsBox;

        protected override void Build()
        {
            BuildBackground();
            BuildHeader();
            cardsBox = UIFactory.Rect(Root, "CardsBox", 0f, 0f, Stage.Width, Stage.Height);
            BuildCards(true);
            BuildBottomButtons();
            DayManager.I.TipsChanged += OnTipsChanged;
        }

        void OnDestroy()
        {
            if (DayManager.I != null) DayManager.I.TipsChanged -= OnTipsChanged;
        }

        void BuildBackground()
        {
            var bg = UIFactory.Image(Root, "Background", Assets.Background("level1"), 0f, 0f, Stage.Width, Stage.Height);
            bg.color = new Color(0.42f, 0.33f, 0.26f);
            // A happy Newton runs the shop
            UIFactory.Image(Root, "Newton", Assets.Newton("newton_happy"), 16f, Stage.Height - 165f, 130f, 160f, true);
        }

        void BuildHeader()
        {
            var dm = DayManager.I;
            var title = Label(Root, dm.Label("shop"), Assets.Macondo, 48, Cream);
            UIFactory.AddOutline(title, OutlineColor, 10f);
            title.rectTransform.SetRect(0f, 18f, Stage.Width, 64f);

            var hint = Label(Root, dm.Label("shop_hint"), Assets.Baskerville, 15, Cream);
            hint.rectTransform.SetRect(0f, 80f, Stage.Width, 24f);

            coinsLabel = Label(Root, "", Assets.Macondo, 30, Gold);
            UIFactory.AddOutline(coinsLabel, OutlineColor, 8f);
            coinsLabel.rectTransform.SetRect(0f, 104f, Stage.Width, 40f);
            OnTipsChanged(dm.coins);
        }

        void OnTipsChanged(int total)
        {
            if (coinsLabel != null) coinsLabel.text = DayManager.I.Label("tips") + ": " + total;
        }

        void BuildCards(bool animate = false)
        {
            UIFactory.Clear(cardsBox);
            var list = DayManager.I.upgrades;
            int count = list.Count;
            float totalW = count * CardSize.x + (count - 1) * CardGap;
            float x0 = (Stage.Width - totalW) / 2f;
            for (int i = 0; i < count; i++)
            {
                var card = CreateCard(list[i], x0 + i * (CardSize.x + CardGap), 150f);
                if (animate && !AccessibilitySettings.ReducedMotion)
                {
                    Fx.SetAlpha(card, 0f);
                    var tween = Runner.Tween(card);
                    tween.Interval(0.07f * i);
                    tween.Alpha(card, 1f, 0.25f);
                }
            }
        }

        static string Text(Dictionary<string, object> u, string key) => u.Dict(key).Tr(GlobalManager.I.gameLanguage);

        RectTransform CreateCard(Dictionary<string, object> u, float x, float y)
        {
            var dm = DayManager.I;
            string id = u.Str("id");
            int lvl = dm.UpgradeLevel(id);
            int maxLvl = u.Int("max_level", 1);
            int cost = dm.UpgradeCost(id);
            bool canBuy = cost >= 0 && dm.coins >= cost;

            // The holder keeps the slot; the paper scales around its center
            var holder = UIFactory.Rect(cardsBox, "Card_" + id, x, y, CardSize.x, CardSize.y);
            var card = UIFactory.Image(holder, "Paper", Assets.Ui("receta_texture"), 0f, 0f, CardSize.x, CardSize.y).rectTransform;
            card.pivot = new Vector2(0.5f, 0.5f);
            card.anchoredPosition = new Vector2(CardSize.x / 2f, -CardSize.y / 2f);

            var vbox = UIFactory.Rect(card, "VBox", 14f, 16f, CardSize.x - 28f, CardSize.y - 30f);
            var layout = Layout.VBox(vbox, new RectOffset(), 4f, TextAnchor.UpperCenter);

            var nameLabel = Label(vbox, Text(u, "name"), Assets.Macondo, 25, Brown);
            Layout.Element(nameLabel, minHeight: 32f);

            var icon = UIFactory.Image(vbox, "Icon", Assets.Ingredient(u.Str("icon", "ing_002")), 0f, 0f, 0f, 80f, true);
            // Keep the icon in its 80 px slot; its sprite height would otherwise be the
            // preferred height and squeeze the name and level labels.
            Layout.Element(icon, minHeight: 80f, preferredHeight: 80f);

            var desc = Label(vbox, Text(u, "description"), Assets.Baskerville, 13, Brown);
            desc.alignment = TextAnchor.MiddleCenter;
            Layout.Element(desc, minHeight: 92f);

            var levelLabel = Label(vbox, dm.Label("level") + " " + lvl + "/" + maxLvl, Assets.Baskerville, 14, UIFactory.Hex("#7a3a1c"));
            Layout.Element(levelLabel, minHeight: 20f);

            string text;
            bool disabled;
            if (cost < 0) { text = dm.Label("max_level"); disabled = true; }
            else if (canBuy) { text = dm.Label("buy") + "  " + cost; disabled = false; }
            else { text = dm.Label("not_enough") + " (" + cost + ")"; disabled = true; }

            // SIZE_SHRINK_CENTER: a centered row keeps the button at its minimum width
            var row = UIFactory.Rect(vbox, "BuyRow", 0f, 0f, 0f, 40f);
            Layout.HBox(row, 0f, TextAnchor.MiddleCenter);
            Layout.Element(row, minHeight: 40f);
            var btn = StyledButton(row, text, canBuy);
            btn.name = "BuyBtn";
            Layout.Element(btn, minWidth: CardSize.x - 40f, minHeight: 40f);
            btn.interactable = !disabled;
            UIFactory.OnClick(btn, () => OnBuyPressed(id));
            return holder;
        }

        static Button StyledButton(Transform parent, string text, bool active)
        {
            var bg = active ? new Color(0.4f, 0.3f, 0.2f) : new Color(0.55f, 0.5f, 0.45f, 0.7f);
            var border = new Color(0.6f, 0.5f, 0.3f);
            var normal = StyleBox.Flat(bg, border, 2, 10);
            var hover = StyleBox.Flat(new Color(0.5f, 0.4f, 0.25f), new Color(1f, 0.85f, 0.4f), 2, 10);
            var pressed = StyleBox.Flat(new Color(0.3f, 0.25f, 0.15f), border, 2, 10);
            var btn = UIFactory.FlatButton(parent, "Button", text, 0f, 0f, CardSize.x - 40f, 40f,
                normal, hover, pressed, normal, Assets.Macondo, 19, Cream);
            var label = UIFactory.ButtonLabel(btn);
            // font_disabled_color
            if (!active) label.color = new Color(1f, 0.95f, 0.85f, 0.85f);
            return btn;
        }

        void OnBuyPressed(string id)
        {
            if (!DayManager.I.BuyUpgrade(id)) return;
            AudioManager.I.PlayClick();
            BuildCards();
            var holder = cardsBox.Find("Card_" + id);
            if (holder == null) return;
            var card = (RectTransform)holder.Find("Paper");
            card.localScale = new Vector3(1.08f, 1.08f, 1f);
            var tween = Runner.Tween(card);
            tween.Scale(card, Vector2.one, 0.25f).SetTrans(Trans.Back).SetEase(Ease.Out);
        }

        void BuildBottomButtons()
        {
            var dm = DayManager.I;
            int next = dm.shopNextDay;
            var buttons = new List<(string text, System.Action action)>();
            if (next >= 0 && next < dm.DayCount) buttons.Add((dm.Label("open_day") + " " + (next + 1), OnOpenDayPressed));
            buttons.Add((dm.Label("choose_other"), OnChooseDayPressed));
            float totalW = buttons.Count * 247f + (buttons.Count - 1) * 24f;
            float x = (Stage.Width - totalW) / 2f;
            foreach (var b in buttons)
            {
                var btn = UIFactory.TextureButton(Root, "Button", Assets.Ui("interact-btn"), Assets.Ui("interact-btn-pressed"), x, Stage.Height - 92f);
                UIFactory.Label(btn.transform, "Label", b.text, Assets.Macondo, 22, Cream, 0f, 0f, 247f, 76f, TextAnchor.MiddleCenter);
                UIFactory.OnClick(btn, b.action);
                x += 247f + 24f;
            }
        }

        void OnOpenDayPressed()
        {
            AudioManager.I.PlayClick();
            int next = DayManager.I.shopNextDay;
            DayManager.I.shopNextDay = -1;
            GameController.I.StartDay(next);
        }

        void OnChooseDayPressed()
        {
            AudioManager.I.PlayClick();
            DayManager.I.shopNextDay = -1;
            GameController.I.LoadDaySelect();
        }

        static Text Label(Transform parent, string text, Font font, int size, Color color)
        {
            return UIFactory.Label(parent, "Label", text, font, size, color, 0f, 0f, 0f, 0f, TextAnchor.UpperCenter);
        }
    }
}
