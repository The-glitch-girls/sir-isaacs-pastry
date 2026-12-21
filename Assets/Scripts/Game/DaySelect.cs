using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// Day select (DaySelect.tscn + day_select.gd): one paper card per day
    /// from days.json with its stats, lock state and best score.
    /// </summary>
    public class DaySelect : GameScreen
    {
        public const float CardGap = 18f;
        static readonly Color Brown = UIFactory.Hex("#3b2414");
        static readonly Color Cream = UIFactory.Hex("#fff4dc");

        // Narrows when more days than fit (6 days or more)
        Vector2 cardSize = new Vector2(196f, 330f);
        readonly List<Button> cards = new List<Button>(8);

        protected override void Build()
        {
            var dm = DayManager.I;
            int count = dm.DayCount;
            float maxW = (Stage.Width - 40f - (count - 1) * CardGap) / Mathf.Max(count, 1);
            cardSize.x = Mathf.Min(cardSize.x, maxW);
            BuildBackground();
            BuildTitle();
            BuildCards();
            BuildBackButton();
        }

        void BuildBackground()
        {
            var bg = UIFactory.Image(Root, "Background", Assets.Background("level1"), 0f, 0f, Stage.Width, Stage.Height);
            bg.color = new Color(0.45f, 0.36f, 0.28f);
        }

        void BuildTitle()
        {
            var title = UIFactory.Label(Root, "Title", DayManager.I.Label("choose_day"), Assets.Macondo, 52, Cream,
                0f, 28f, Stage.Width, 70f, TextAnchor.UpperCenter);
            UIFactory.AddOutline(title, UIFactory.Hex("#19211f"), 10f);
        }

        void BuildCards()
        {
            int count = DayManager.I.DayCount;
            float totalW = count * cardSize.x + (count - 1) * CardGap;
            float x0 = (Stage.Width - totalW) / 2f;
            for (int i = 0; i < count; i++)
            {
                var holder = UIFactory.Rect(Root, "Day" + (i + 1), x0 + i * (cardSize.x + CardGap), 125f, cardSize.x, cardSize.y);
                var card = CreateCard(holder, i);
                cards.Add(card);
                if (AccessibilitySettings.ReducedMotion) continue;
                // Staggered entrance
                Fx.SetAlpha(holder, 0f);
                float y = holder.GetPos().y;
                holder.SetPosY(y + 30f);
                var tween = Runner.Tween(holder);
                tween.Interval(0.08f * i);
                tween.Alpha(holder, 1f, 0.3f);
                tween.Parallel().PosY(holder, y, 0.35f).SetTrans(Trans.Back).SetEase(Ease.Out);
            }
        }

        Button CreateCard(RectTransform holder, int idx)
        {
            var dm = DayManager.I;
            var day = dm.GetDay(idx);
            bool unlocked = dm.IsUnlocked(idx);

            // The paper scales around its center (pivot_offset = size / 2)
            var card = UIFactory.TextureButton(holder, "Card", Assets.Ui("receta_texture"), null, 0f, 0f, cardSize.x, cardSize.y);
            var rt = (RectTransform)card.transform;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(cardSize.x / 2f, -cardSize.y / 2f);
            card.interactable = unlocked;
            // Locked: the paper looks dimmed but stays readable
            card.GetComponent<Image>().color = unlocked ? Color.white : new Color(0.8f, 0.76f, 0.72f);
            var colors = card.colors;
            colors.disabledColor = Color.white;
            card.colors = colors;

            if (!unlocked && AccessibilitySettings.ColorblindLocks)
            {
                // Shape and text, not only a darker paper, tell the day is locked
                var stripes = UIFactory.Image(card.transform, "LockedStripes", Patterns.Stripes(new Color(0.23f, 0.14f, 0.08f, 0.35f)),
                    8f, 8f, cardSize.x - 16f, cardSize.y - 16f);
                stripes.type = Image.Type.Tiled;
                stripes.pixelsPerUnitMultiplier = 0.5f;
            }

            var vbox = UIFactory.Rect(card.transform, "VBox", 14f, 18f, cardSize.x - 28f, cardSize.y - 36f);
            Layout.VBox(vbox, new RectOffset(), 6f, TextAnchor.UpperCenter);

            var dayLabel = Label(vbox, dm.Label("day") + " " + (idx + 1), Assets.Macondo, 34, Brown);
            Layout.Element(dayLabel, minHeight: 42f);
            var title = Label(vbox, dm.GetText(day, "title"), Assets.Macondo, 21, UIFactory.Hex("#7a3a1c"));
            Layout.Element(title, minHeight: 52f);

            // Day icon: an ingredient that already exists in the game
            var icon = UIFactory.Image(vbox, "Icon", Assets.Ingredient(day.Str("icon", "ing_002")), 0f, 0f, 0f, 92f, true);
            // The sprite's own height (hundreds of px) would be its preferred height and
            // squeeze the labels, so the icon keeps the 92 px slot of the Godot original.
            Layout.Element(icon, minHeight: 92f, preferredHeight: 92f);
            if (!unlocked)
            {
                // Grey icon, visible but clearly locked
                icon.material = UIMaterials.Grayscale;
                icon.color = new Color(1f, 1f, 1f, 0.85f);
            }

            int time = day.Int("time", 180);
            string stats = dm.Label("customers") + ": " + day.Int("customers", 4) + "\n" +
                dm.Label("time") + ": " + (time / 60) + ":" + (time % 60).ToString("00");
            var statsLabel = Label(vbox, stats, Assets.Baskerville, 14, Brown);
            // Reserve room for both lines even when the layout measures the label narrowly
            Layout.Element(statsLabel, minHeight: 40f);

            string status = "";
            var statusColor = UIFactory.Hex("#397002");
            if (!unlocked)
            {
                status = "— " + dm.Label("locked") + " —";
                statusColor = UIFactory.Hex("#2b2b2b");
                if (AccessibilitySettings.ColorblindLocks) status = "[X] " + dm.Label("locked").ToUpperInvariant();
            }
            else if (dm.IsCompleted(idx))
            {
                status = "✓ " + dm.Label("completed") + "\n" + dm.Label("best") + " " + dm.GetBestScore(idx);
            }
            var statusLabel = Label(vbox, status, Assets.Baskerville, 13, statusColor);
            if (status != "") Layout.Element(statusLabel, minHeight: 22f);

            UIFactory.OnClick(card, () => OnDayPressed(idx));
            HoverScale.Add(card);
            return card;
        }

        static Text Label(Transform parent, string text, Font font, int size, Color color)
        {
            return UIFactory.Label(parent, "Label", text, font, size, color, 0f, 0f, 0f, 0f, TextAnchor.UpperCenter);
        }

        void BuildBackButton()
        {
            // Back and Shop side by side
            var dm = DayManager.I;
            float x = (Stage.Width - (247f * 2f + 24f)) / 2f;
            var buttons = new (string text, System.Action action)[]
            {
                (dm.Label("back"), OnBackPressed),
                (dm.Label("shop_button"), OnShopPressed),
            };
            foreach (var b in buttons)
            {
                var btn = UIFactory.TextureButton(Root, "Button", Assets.Ui("interact-btn"), Assets.Ui("interact-btn-pressed"), x, Stage.Height - 100f);
                UIFactory.Label(btn.transform, "Label", b.text, Assets.Macondo, 24, Cream, 0f, 0f, 247f, 76f, TextAnchor.MiddleCenter);
                UIFactory.OnClick(btn, b.action);
                x += 247f + 24f;
            }
        }

        void OnShopPressed()
        {
            AudioManager.I.PlayClick();
            GameController.I.LoadShop(-1);
        }

        void OnDayPressed(int idx)
        {
            AudioManager.I.PlayClick();
            foreach (var c in cards) c.interactable = false;
            GameController.I.StartDay(idx);
        }

        void OnBackPressed()
        {
            AudioManager.I.PlayClick();
            GameController.I.LoadMainMenu();
        }
    }
}
