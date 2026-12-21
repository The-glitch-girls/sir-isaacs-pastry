using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using SirIsaac.Core;

namespace SirIsaac.UI
{
    /// <summary>
    /// mouse_entered / mouse_exited scale tween of a card button. Disabled
    /// buttons do not react, as in Godot.
    /// </summary>
    public class HoverScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public float hoverScale = 1.06f;
        public float duration = 0.12f;
        public Selectable target;

        RectTransform cachedRt;
        Tween tween;

        void Awake() => cachedRt = (RectTransform)transform;

        public static HoverScale Add(Selectable target, float scale = 1.06f, float duration = 0.12f)
        {
            var h = target.gameObject.AddComponent<HoverScale>();
            h.target = target;
            h.hoverScale = scale;
            h.duration = duration;
            return h;
        }

        public void OnPointerEnter(PointerEventData e) => ScaleTo(hoverScale);
        public void OnPointerExit(PointerEventData e) => ScaleTo(1f);

        void ScaleTo(float scale)
        {
            if (target != null && !target.interactable) return;
            if (Game.AccessibilitySettings.ReducedMotion) return;
            tween?.Kill();
            tween = Runner.Tween(this);
            var rt = cachedRt != null ? cachedRt : (cachedRt = (RectTransform)transform);
            tween.Scale(rt, new Vector2(scale, scale), duration);
        }
    }
}
