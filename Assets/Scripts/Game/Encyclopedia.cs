using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.Data;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// The encyclopedia opened by the tools button: two tabs listing every
    /// ingredient and every character with their art and texts. Pauses the game.
    /// </summary>
    public class Encyclopedia : MonoBehaviour
    {
        RectTransform root;
        RectTransform ingredientsTab, charactersTab;
        Image ingredientsTabBtn, charactersTabBtn;

        public static Encyclopedia Create(RectTransform parent)
        {
            var rt = UIFactory.Full(parent, "EncyclopediaUI");
            var e = rt.gameObject.AddComponent<Encyclopedia>();
            e.root = rt;
            e.Build();
            rt.gameObject.SetActive(false);
            return e;
        }

        void Build()
        {
            // Godot's default Panel style
            UIFactory.SolidFull(root, "Panel", new Color(0.1f, 0.1f, 0.1f, 0.6f));

            ingredientsTabBtn = TabButton("IngredientsTab", 0f, () => Select(true));
            charactersTabBtn = TabButton("CharactersTab", 160f, () => Select(false));

            var lang = Texts.Lang;
            ingredientsTab = ScrollTab("IngredientsTab");
            var ingredients = new List<Dictionary<string, object>>();
            foreach (var file in new[] { "ingredients", "fake_ingredients", "gravitational_ingredients" })
                foreach (var i in DataLoader.ReadList(file)) ingredients.Add(i.AsDict());
            Populate(ingredientsTab, ingredients, "Art/pastry/ingredients/{0}", new Vector2(250f, 120f), 400f, lang);

            charactersTab = ScrollTab("CharactersTab");
            var characters = new List<Dictionary<string, object>>();
            foreach (var c in DataLoader.ReadDict("characters_moods").List("characters")) characters.Add(c.AsDict());
            Populate(charactersTab, characters, "Art/sprites/customers/{0}_happy", new Vector2(250f, 250f), 500f, lang);

            var close = UIFactory.TextureButton(root, "CloseBtn", Assets.Ui("close-btn"), null, 1048f, 24f, 76f, 71f);
            UIFactory.OnClick(close, Close);
            Select(true);
        }

        Image TabButton(string title, float x, System.Action onClick)
        {
            var btn = UIFactory.FlatButton(root, title, title, x, 100f, 160f, 31f,
                StyleBox.Flat(new Color(0.1f, 0.1f, 0.1f, 0.6f), new Color(0.1f, 0.1f, 0.1f, 0.6f), 0, 4),
                StyleBox.Flat(new Color(0.15f, 0.15f, 0.15f, 0.8f), new Color(0.15f, 0.15f, 0.15f, 0.8f), 0, 4),
                StyleBox.Flat(new Color(0.2f, 0.2f, 0.2f, 1f), new Color(0.2f, 0.2f, 0.2f, 1f), 0, 4),
                null, Assets.Macondo, 18, Color.white);
            UIFactory.OnClick(btn, onClick);
            return (Image)btn.targetGraphic;
        }

        void Select(bool ingredients)
        {
            ingredientsTab.gameObject.SetActive(ingredients);
            charactersTab.gameObject.SetActive(!ingredients);
            ingredientsTabBtn.color = ingredients ? Color.white : new Color(0.7f, 0.7f, 0.7f);
            charactersTabBtn.color = ingredients ? new Color(0.7f, 0.7f, 0.7f) : Color.white;
        }

        /// <summary>ScrollContainer + MarginContainer(30) + VBoxContainer(separation 30).</summary>
        RectTransform ScrollTab(string name)
        {
            var view = UIFactory.Rect(root, name, 0f, 131f, 1154f, 517f);
            view.gameObject.AddComponent<RectMask2D>();
            var hit = view.gameObject.AddComponent<Image>();
            hit.color = new Color(0f, 0f, 0f, 0f);
            var content = UIFactory.Rect(view, "VBoxContainer", 0f, 0f, 1154f, 0f);
            Layout.VBox(content, new RectOffset(30, 0, 30, 0), 30f, TextAnchor.UpperLeft).childForceExpandWidth = false;
            Layout.FitHeight(content);
            var scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.content = content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 30f;
            return view;
        }

        static void Populate(RectTransform tab, List<Dictionary<string, object>> data, string spriteFormat, Vector2 spriteSize, float textWidth, string lang)
        {
            var box = (RectTransform)tab.GetChild(0);
            foreach (var entry in data)
            {
                string id = entry.Str("id");
                var row = UIFactory.Rect(box, id);
                Layout.HBox(row, 4f, TextAnchor.MiddleLeft);
                Layout.Element(row, minHeight: spriteSize.y);

                var img = UIFactory.Image(row, "Sprite", Assets.Sprite(string.Format(spriteFormat, id)), 0, 0, spriteSize.x, spriteSize.y, true);
                Layout.Element(img, minWidth: spriteSize.x, minHeight: spriteSize.y);

                var texts = UIFactory.Rect(row, "Texts");
                Layout.VBox(texts, new RectOffset(), 4f, TextAnchor.MiddleLeft);
                Layout.Element(texts, minWidth: textWidth, preferredWidth: textWidth);
                AddText(texts, entry.Dict("name").Tr(lang), textWidth);
                if (entry.ContainsKey("specialty")) AddText(texts, entry.Dict("specialty").Tr(lang), textWidth);
                if (entry.ContainsKey("description")) AddText(texts, entry.Dict("description").Tr(lang), textWidth);
            }
        }

        static void AddText(RectTransform parent, string text, float width)
        {
            var label = UIFactory.Label(parent, "Label", text, Assets.Macondo, 24, Color.white, 0, 0, width, 0, TextAnchor.UpperLeft);
            Layout.Element(label, minWidth: width);
        }

        public void Open()
        {
            root.gameObject.SetActive(true);
            root.SetAsLastSibling();
            GameController.SetTreePaused(true);
        }

        void Close()
        {
            root.gameObject.SetActive(false);
            GameController.SetTreePaused(false);
        }
    }
}
