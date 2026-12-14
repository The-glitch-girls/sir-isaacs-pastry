using System;
using UnityEngine;
using UnityEngine.UI;

namespace SirIsaac.UI
{
    /// <summary>
    /// Construye nodos de interfaz por código, como hacían los scripts de
    /// Godot con Label.new(), TextureRect.new(), ColorRect.new()...
    /// Todas las posiciones están en coordenadas Godot (arriba-izquierda).
    /// </summary>
    public static class UIFactory
    {
        public static RectTransform Rect(Transform parent, string name, float x = 0, float y = 0, float w = 0, float h = 0)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5; // UI
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.pivot = new Vector2(0f, 1f);
            rt.SetRect(x, y, w, h);
            return rt;
        }

        /// <summary>Nodo sin tamaño centrado en pos (Node2D).</summary>
        public static RectTransform Node(Transform parent, string name, Vector2 pos)
        {
            var rt = Rect(parent, name);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.SetCenter(pos);
            return rt;
        }

        /// <summary>Rect que ocupa todo el padre.</summary>
        public static RectTransform Full(Transform parent, string name)
        {
            var rt = Rect(parent, name);
            rt.FullRect();
            return rt;
        }

        /// <summary>ColorRect. Bloquea clics salvo que blockInput sea false (MOUSE_FILTER_IGNORE).</summary>
        public static Image Solid(Transform parent, string name, Color color, float x, float y, float w, float h, bool blockInput = true)
        {
            var rt = Rect(parent, name, x, y, w, h);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = blockInput;
            return img;
        }

        public static Image SolidFull(Transform parent, string name, Color color, bool blockInput = true)
        {
            var rt = Full(parent, name);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = blockInput;
            return img;
        }

        /// <summary>TextureRect: imagen en un rect, estirada (STRETCH_SCALE) o con aspecto.</summary>
        public static Image Image(Transform parent, string name, Sprite sprite, float x, float y, float w, float h, bool preserveAspect = false)
        {
            var rt = Rect(parent, name, x, y, w, h);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = preserveAspect;
            img.raycastTarget = false;
            return img;
        }

        /// <summary>TextureRect con el tamaño original del arte en (x, y).</summary>
        public static Image ImageNative(Transform parent, string name, Sprite sprite, float x, float y, float scale = 1f)
        {
            var size = Assets.Size(sprite) * scale;
            return Image(parent, name, sprite, x, y, size.x, size.y);
        }

        /// <summary>Sprite2D centrado en pos con escala sobre su tamaño original.</summary>
        public static Image Sprite2D(Transform parent, string name, Sprite sprite, Vector2 pos, float scale)
        {
            var size = Assets.Size(sprite) * scale;
            var img = Image(parent, name, sprite, 0, 0, size.x, size.y);
            img.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            img.rectTransform.SetCenter(pos);
            return img;
        }

        /// <summary>Cambia la textura de un Sprite2D manteniendo su centro y escala.</summary>
        public static void SetSprite2D(Image img, Sprite sprite, float scale)
        {
            var center = img.rectTransform.GetCenter();
            img.sprite = sprite;
            img.rectTransform.sizeDelta = Assets.Size(sprite) * scale;
            img.rectTransform.SetCenter(center);
        }

        public static Text Label(Transform parent, string name, string text, Font font, int size, Color color,
            float x, float y, float w, float h, TextAnchor align = TextAnchor.UpperCenter, bool wrap = true)
        {
            var rt = Rect(parent, name, x, y, w, h);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = font != null ? font : Assets.Macondo;
            t.fontSize = size;
            t.color = color;
            t.text = text;
            t.alignment = align;
            t.supportRichText = true;
            t.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            rt.gameObject.AddComponent<TextScaler>();
            return t;
        }

        /// <summary>font_outline_color + outline_size de Godot.</summary>
        public static Outline AddOutline(Graphic g, Color color, float size)
        {
            var o = g.gameObject.AddComponent<Outline>();
            o.effectColor = color;
            float d = Mathf.Max(1f, size * 0.5f);
            o.effectDistance = new Vector2(d, -d);
            return o;
        }

        /// <summary>font_shadow_color + shadow_offset.</summary>
        public static Shadow AddShadow(Graphic g, Color color, Vector2 offset)
        {
            var s = g.gameObject.AddComponent<Shadow>();
            s.effectColor = color;
            s.effectDistance = new Vector2(offset.x, -offset.y);
            return s;
        }

        /// <summary>
        /// TextureButton: imagen con textura normal y presionada. Si w/h son 0
        /// usa el tamaño del arte.
        /// </summary>
        public static Button TextureButton(Transform parent, string name, Sprite normal, Sprite pressed, float x, float y, float w = 0, float h = 0)
        {
            var size = Assets.Size(normal);
            if (w <= 0) w = size.x;
            if (h <= 0) h = size.y;
            var img = Image(parent, name, normal, x, y, w, h);
            img.raycastTarget = true;
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            if (pressed != null)
            {
                btn.transition = Selectable.Transition.SpriteSwap;
                btn.spriteState = new SpriteState { pressedSprite = pressed, highlightedSprite = normal, selectedSprite = normal };
            }
            else
            {
                btn.transition = Selectable.Transition.None;
            }
            var nav = btn.navigation;
            nav.mode = Navigation.Mode.None;
            btn.navigation = nav;
            return btn;
        }

        /// <summary>Button with the interact-btn art and a centered InteractionButtonLabels text.</summary>
        public static Button InteractButton(Transform parent, string name, string text, float x, float y, float w = 0, float h = 0)
        {
            var btn = TextureButton(parent, name, Assets.Ui("interact-btn"), Assets.Ui("interact-btn-pressed"), x, y, w, h);
            var size = ((RectTransform)btn.transform).sizeDelta;
            var label = Label(btn.transform, "Label", text, Assets.Macondo, 24, Color.white,
                0, 0, size.x, size.y, TextAnchor.MiddleCenter);
            UITheme.InteractionButton.Apply(label);
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            return btn;
        }

        /// <summary>Button de Godot con StyleBoxFlat normal/hover/pressed/disabled.</summary>
        public static Button FlatButton(Transform parent, string name, string text, float x, float y, float w, float h,
            Sprite normal, Sprite hover, Sprite pressed, Sprite disabled, Font font, int fontSize, Color fontColor)
        {
            var img = Image(parent, name, normal, x, y, w, h);
            img.type = UnityEngine.UI.Image.Type.Sliced;
            img.raycastTarget = true;
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.SpriteSwap;
            btn.spriteState = new SpriteState
            {
                highlightedSprite = hover,
                selectedSprite = normal,
                pressedSprite = pressed,
                disabledSprite = disabled ?? normal,
            };
            var nav = btn.navigation;
            nav.mode = Navigation.Mode.None;
            btn.navigation = nav;
            var label = Label(btn.transform, "Label", text, font, fontSize, fontColor, 0, 0, w, h, TextAnchor.MiddleCenter);
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            return btn;
        }

        public static Text ButtonLabel(Button btn) => btn.GetComponentInChildren<Text>(true);

        public static void OnClick(Button btn, Action action) => btn.onClick.AddListener(() => action());

        /// <summary>Borra los hijos (free_children / queue_free de cada hijo).</summary>
        public static void Clear(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                var child = parent.GetChild(i).gameObject;
                child.transform.SetParent(null, false);
                UnityEngine.Object.Destroy(child);
            }
        }

        /// <summary>Color("#rrggbb") de Godot.</summary>
        public static Color Hex(string hex)
        {
            if (!hex.StartsWith("#")) hex = "#" + hex;
            return ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.white;
        }
    }
}
