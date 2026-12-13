using UnityEngine;
using UnityEngine.UI;

namespace SirIsaac.UI
{
    /// <summary>VBoxContainer / HBoxContainer / PanelContainer equivalents on top of uGUI layout groups.</summary>
    public static class Layout
    {
        /// <summary>VBoxContainer filling its parent, with content margins and separation.</summary>
        public static VerticalLayoutGroup VBox(RectTransform rt, RectOffset padding, float spacing, TextAnchor align = TextAnchor.UpperCenter)
        {
            var v = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            v.padding = padding;
            v.spacing = spacing;
            v.childAlignment = align;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            return v;
        }

        public static HorizontalLayoutGroup HBox(RectTransform rt, float spacing, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var h = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = spacing;
            h.childAlignment = align;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = false;
            return h;
        }

        /// <summary>custom_minimum_size and size flags of one child.</summary>
        public static LayoutElement Element(Component c, float minWidth = -1, float minHeight = -1, float flexibleHeight = -1, float preferredWidth = -1, float preferredHeight = -1)
        {
            var e = c.GetComponent<LayoutElement>() ?? c.gameObject.AddComponent<LayoutElement>();
            e.minWidth = minWidth;
            e.minHeight = minHeight;
            e.flexibleHeight = flexibleHeight;
            e.preferredWidth = preferredWidth;
            e.preferredHeight = preferredHeight;
            return e;
        }

        /// <summary>Control spacer with a minimum height (or flexible when height &lt; 0).</summary>
        public static RectTransform Spacer(Transform parent, float height)
        {
            var rt = UIFactory.Rect(parent, "Spacer");
            if (height >= 0) Element(rt, minHeight: height);
            else Element(rt, flexibleHeight: 1);
            return rt;
        }

        /// <summary>Makes a container grow to fit its content (fit_content / shrink).</summary>
        public static ContentSizeFitter FitHeight(Component c)
        {
            var f = c.gameObject.AddComponent<ContentSizeFitter>();
            f.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return f;
        }
    }
}
