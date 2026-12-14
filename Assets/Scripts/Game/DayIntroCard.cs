using System;
using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// "Day N" card shown before the café opens: what changes that day and
    /// the customers' quirks (when active). Port of day_intro_card.gd.
    /// </summary>
    public class DayIntroCard : MonoBehaviour
    {
        public event Action DayStarted;

        static readonly Color Brown = UIFactory.Hex("#3b2414");
        static readonly Color Red = UIFactory.Hex("#7a3a1c");
        static readonly Color Cream = UIFactory.Hex("#fff4dc");

        RectTransform root;
        bool started;

        public static DayIntroCard Create(Transform parent)
        {
            var stage = Stage.Create("DayIntroCard", 60, parent);
            var card = stage.gameObject.AddComponent<DayIntroCard>();
            card.Build(stage.Root);
            return card;
        }

        void Build(RectTransform stageRoot)
        {
            var dm = DayManager.I;
            var day = dm.GetDay();
            root = UIFactory.Full(stageRoot, "Root");
            UIFactory.SolidFull(root, "Dim", new Color(0.1f, 0.08f, 0.05f, 0.78f));

            // The torn paper fills ~84% x 66% of the texture, so it is enlarged
            var paperSize = new Vector2(900f, 800f);
            var paperImg = UIFactory.Image(root, "Paper", Assets.Ui("text_message"),
                (Stage.Width - paperSize.x) / 2f, Stage.Height / 2f - paperSize.y * 0.468f, paperSize.x, paperSize.y);
            var paper = paperImg.rectTransform;
            paper.SetPivotKeepPos(paperSize / 2f);

            // Inside the torn paper (opaque from about x 68 to 829 and y 108 to 643
            // of the 900x800 image), with a wide margin on every side.
            var vbox = UIFactory.Rect(paper, "VBox", 165f, 146f, paperSize.x - 330f, 392f);
            Layout.VBox(vbox, new RectOffset(), 10f);

            AddLabel(vbox, dm.Label("day") + " " + (dm.currentDayIdx + 1), Assets.Macondo, 40, Brown);
            AddLabel(vbox, dm.GetText(day, "title"), Assets.Macondo, 32, Red);
            var description = AddLabel(vbox, dm.GetText(day, "description"), Assets.Baskerville, 17, Brown);
            description.resizeTextForBestFit = true;
            description.resizeTextMinSize = 12;
            description.resizeTextMaxSize = 17;
            Layout.Element(description, preferredHeight: 64f, minHeight: 64f);

            // Day stats side by side, spaced apart (no separator glyphs)
            int secs = day.Int("time", 180);
            var stats = UIFactory.Rect(vbox, "Stats", 0f, 0f, 0f, 30f);
            Layout.HBox(stats, 44f, TextAnchor.MiddleCenter);
            var green = UIFactory.Hex("#397002");
            Stat(stats, dm.Label("customers") + ": " + day.Int("customers", 4), green);
            Stat(stats, dm.Label("time") + ": " + (secs / 60) + ":" + (secs % 60).ToString("00"), green);
            Stat(stats, dm.Label("lives") + ": " + day.Int("lives", 4) + "/" + day.Int("max_lives", 4), green);

            // Customers' quirks: the character's face + the rule
            if (dm.RulesActive)
            {
                AddLabel(vbox, dm.Label("rules"), Assets.Macondo, 20, Red);
                var center = UIFactory.Rect(vbox, "Center");
                var grid = center.gameObject.AddComponent<GridLayoutGroup>();
                grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                grid.constraintCount = 2;
                grid.cellSize = new Vector2(276f, 62f);
                grid.spacing = new Vector2(14f, 4f);
                grid.childAlignment = TextAnchor.UpperCenter;
                foreach (var kv in dm.characterRules)
                {
                    var row = UIFactory.Rect(center, kv.Key);
                    UIFactory.Image(row, "Face", Assets.Customer(kv.Key + "_happy"), 0f, 0f, 52f, 62f, true);
                    UIFactory.Label(row, "Rule", kv.Value.AsDict().Dict("text").Tr(Texts.Lang), Assets.Baskerville, 13, Brown,
                        58f, 0f, 216f, 62f, TextAnchor.MiddleLeft);
                }
            }

            var btn = UIFactory.TextureButton(paper, "OpenCafe", Assets.Ui("interact-btn"), Assets.Ui("interact-btn-pressed"),
                (paperSize.x - 247f) / 2f, paperSize.y * 0.8f - 100f);
            UIFactory.Label(btn.transform, "Label", dm.Label("open_cafe"), Assets.Macondo, 22, Cream, 0f, 0f, 247f, 76f, TextAnchor.MiddleCenter);
            UIFactory.OnClick(btn, OnStartPressed);

            // Entrance animation
            paper.SetScale(new Vector2(0.85f, 0.85f));
            Fx.SetAlpha(paper, 0f);
            var t = Runner.Tween(this).SetParallel(true);
            t.Scale(paper, Vector2.one, 0.35f).SetTrans(Trans.Back).SetEase(Ease.Out);
            t.Alpha(paper, 1f, 0.25f);
        }

        static void Stat(RectTransform parent, string text, Color color)
        {
            var label = UIFactory.Label(parent, "Stat", text, Assets.Macondo, 20, color, 0f, 0f, 0f, 0f, TextAnchor.MiddleCenter, false);
            Layout.Element(label, minHeight: 30f);
        }

        static Text AddLabel(RectTransform parent, string text, Font font, int size, Color color)
        {
            return UIFactory.Label(parent, "Label", text, font, size, color, 0f, 0f, 570f, 0f, TextAnchor.UpperCenter);
        }

        void OnStartPressed()
        {
            if (started) return;
            started = true;
            AudioManager.I.PlayClick();
            var t = Runner.Tween(this);
            t.Alpha(root, 0f, 0.25f);
            t.Callback(() =>
            {
                DayStarted?.Invoke();
                Destroy(gameObject);
            });
        }
    }
}
