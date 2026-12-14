using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SirIsaac.UI
{
    /// <summary>
    /// Code-built stand-ins for Godot's default HSlider and OptionButton,
    /// drawn with flat style boxes like the default Godot theme.
    /// </summary>
    public static class Widgets
    {
        internal static readonly Color TrackColor = new Color(0.1f, 0.1f, 0.1f, 0.6f);
        internal static readonly Color FillColor = new Color(0.4f, 0.4f, 0.4f, 0.8f);
        internal static readonly Color PanelColor = new Color(0.1f, 0.1f, 0.1f, 0.85f);
        internal static readonly Color HoverColor = new Color(0.3f, 0.3f, 0.3f, 0.9f);

        /// <summary>HSlider from 0 to 100 with step 1.</summary>
        public static Slider HSlider(Transform parent, string name, float x, float y, float w, float h)
        {
            var root = UIFactory.Rect(parent, name, x, y, w, h);

            var track = UIFactory.Image(root, "Track", StyleBox.Rounded(TrackColor, 2), 0f, h / 2f - 2f, w, 4f);
            track.type = Image.Type.Sliced;

            var fillArea = UIFactory.Rect(root, "FillArea", 0f, h / 2f - 2f, w, 4f);
            var fill = UIFactory.Image(fillArea, "Fill", StyleBox.Rounded(FillColor, 2), 0f, 0f, 0f, 4f);
            fill.type = Image.Type.Sliced;

            var handleArea = UIFactory.Rect(root, "HandleArea", 0f, 0f, w, h);
            var handle = UIFactory.Image(handleArea, "Handle", StyleBox.Rounded(Color.white, 8), 0f, 0f, 16f, 16f);
            handle.type = Image.Type.Sliced;
            handle.raycastTarget = true;

            // The slider drives anchors, so the fill and handle stretch vertically
            var fillRt = fill.rectTransform;
            fillRt.anchorMin = new Vector2(0f, 0f);
            fillRt.anchorMax = new Vector2(0f, 1f);
            fillRt.offsetMin = fillRt.offsetMax = Vector2.zero;
            var handleRt = handle.rectTransform;
            handleRt.anchorMin = new Vector2(0f, 0.5f);
            handleRt.anchorMax = new Vector2(0f, 0.5f);
            handleRt.pivot = new Vector2(0.5f, 0.5f);
            handleRt.sizeDelta = new Vector2(16f, 16f);
            handleRt.anchoredPosition = Vector2.zero;

            // A transparent hit area makes the whole track clickable
            var hit = root.gameObject.AddComponent<Image>();
            hit.color = new Color(0f, 0f, 0f, 0f);

            var slider = root.gameObject.AddComponent<Slider>();
            slider.fillRect = fillRt;
            slider.handleRect = handleRt;
            slider.targetGraphic = handle;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 100f;
            slider.wholeNumbers = true;
            var nav = slider.navigation;
            nav.mode = Navigation.Mode.None;
            slider.navigation = nav;
            return slider;
        }

        /// <summary>
        /// Switch that shows its state as text ("On" / "Off") and with a filled
        /// or empty box, so the state never depends on color alone.
        /// </summary>
        public static Button Switch(Transform parent, string name, float x, float y, float w, float h, Font font, int fontSize,
            bool value, string onText, string offText, Action<bool> changed)
        {
            var btn = UIFactory.FlatButton(parent, name, "", x, y, w, h,
                StyleBox.Rounded(PanelColor, 3), StyleBox.Rounded(HoverColor, 3), StyleBox.Rounded(HoverColor, 3), null,
                font, fontSize, new Color(0.875f, 0.875f, 0.875f));
            var label = UIFactory.ButtonLabel(btn);
            bool state = value;
            void Refresh() => label.text = (state ? "[x] " : "[  ] ") + (state ? onText : offText);
            Refresh();
            UIFactory.OnClick(btn, () =>
            {
                state = !state;
                Refresh();
                changed?.Invoke(state);
            });
            return btn;
        }

        /// <summary>OptionButton: shows the selected item and opens a list below it.</summary>
        public static OptionButton OptionButton(Transform parent, string name, float x, float y, float w, float h, Font font, int fontSize)
        {
            var btn = UIFactory.FlatButton(parent, name, "", x, y, w, h,
                StyleBox.Rounded(PanelColor, 3), StyleBox.Rounded(HoverColor, 3), StyleBox.Rounded(HoverColor, 3), null,
                font, fontSize, new Color(0.875f, 0.875f, 0.875f));
            var option = btn.gameObject.AddComponent<OptionButton>();
            option.Init(btn, font, fontSize);
            return option;
        }
    }

    /// <summary>Godot's OptionButton: add_item, select and the item_selected signal.</summary>
    public class OptionButton : MonoBehaviour
    {
        readonly List<string> items = new List<string>();
        Button button;
        Text label;
        Font font;
        int fontSize;
        RectTransform popup;

        public int Selected { get; private set; } = -1;
        public int ItemCount => items.Count;
        public event Action<int> ItemSelected;

        internal void Init(Button btn, Font f, int size)
        {
            button = btn;
            font = f;
            fontSize = size;
            label = UIFactory.ButtonLabel(btn);
            var arrow = UIFactory.Label(btn.transform, "Arrow", "▾", null, size, label.color,
                0f, 0f, ((RectTransform)btn.transform).sizeDelta.x - 8f, ((RectTransform)btn.transform).sizeDelta.y, TextAnchor.MiddleRight);
            arrow.raycastTarget = false;
            UIFactory.OnClick(btn, TogglePopup);
        }

        public void AddItem(string text)
        {
            items.Add(text);
            // Like Godot, the first item added becomes the selection
            if (Selected < 0) Select(0);
        }

        public string GetItemText(int idx) => items[idx];

        /// <summary>Selects without emitting item_selected, as Godot's select().</summary>
        public void Select(int idx)
        {
            Selected = idx;
            label.text = idx >= 0 && idx < items.Count ? items[idx] : "";
        }

        void TogglePopup()
        {
            if (popup != null) { ClosePopup(); return; }
            var size = ((RectTransform)button.transform).sizeDelta;
            float itemH = size.y;
            // The list lives on the button's parent so it draws above the siblings
            var parent = button.transform.parent;
            var pos = ((RectTransform)button.transform).GetPos();

            // A full-stage blocker closes the list on outside clicks
            var blocker = UIFactory.Solid(parent, name + "Blocker", new Color(0f, 0f, 0f, 0f), -2000f, -2000f, 6000f, 6000f);
            var blockerBtn = blocker.gameObject.AddComponent<Button>();
            blockerBtn.transition = Selectable.Transition.None;
            UIFactory.OnClick(blockerBtn, ClosePopup);

            popup = UIFactory.Image(blocker.transform, "Popup", StyleBox.Rounded(Widgets.PanelColor, 3),
                2000f + pos.x, 2000f + pos.y + size.y, size.x, itemH * items.Count).rectTransform;
            popup.GetComponent<Image>().type = Image.Type.Sliced;
            for (int i = 0; i < items.Count; i++)
            {
                int idx = i;
                var item = UIFactory.FlatButton(popup, "Item" + i, items[i], 0f, i * itemH, size.x, itemH,
                    StyleBox.Rounded(new Color(0f, 0f, 0f, 0f), 0), StyleBox.Rounded(Widgets.HoverColor, 0),
                    StyleBox.Rounded(Widgets.HoverColor, 0), null, font, fontSize, new Color(0.875f, 0.875f, 0.875f));
                UIFactory.OnClick(item, () => Choose(idx));
            }
        }

        void Choose(int idx)
        {
            ClosePopup();
            Select(idx);
            ItemSelected?.Invoke(idx);
        }

        void ClosePopup()
        {
            if (popup == null) return;
            Destroy(popup.parent.gameObject);
            popup = null;
        }

        void OnDestroy() => ClosePopup();
    }
}
