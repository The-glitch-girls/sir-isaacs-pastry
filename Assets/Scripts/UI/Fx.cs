using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;

namespace SirIsaac.UI
{
    /// <summary>
    /// Atajos para animar propiedades de Godot (position, scale, modulate:a,
    /// rotation...) con el motor de tweens.
    /// </summary>
    public static class Fx
    {
        /// <summary>modulate de Godot sobre un nodo y sus hijos: un CanvasGroup.</summary>
        public static CanvasGroup Group(Component c)
        {
            var g = c.GetComponent<CanvasGroup>();
            if (g == null) g = c.gameObject.AddComponent<CanvasGroup>();
            return g;
        }

        public static float GetAlpha(Component c) => Group(c).alpha;

        public static void SetAlpha(Component c, float a) => Group(c).alpha = a;

        public static Tween.PropertyTweener<Vector2> Pos(this Tween t, RectTransform rt, Vector2 to, float d)
            => t.TweenVector2(rt.GetPos, rt.SetPos, to, d);

        public static Tween.PropertyTweener<float> PosX(this Tween t, RectTransform rt, float to, float d)
            => t.TweenFloat(() => rt.GetPos().x, rt.SetPosX, to, d);

        public static Tween.PropertyTweener<float> PosY(this Tween t, RectTransform rt, float to, float d)
            => t.TweenFloat(() => rt.GetPos().y, rt.SetPosY, to, d);

        public static Tween.PropertyTweener<Vector2> Center(this Tween t, RectTransform rt, Vector2 to, float d)
            => t.TweenVector2(rt.GetCenter, rt.SetCenter, to, d);

        public static Tween.PropertyTweener<float> CenterY(this Tween t, RectTransform rt, float to, float d)
            => t.TweenFloat(() => rt.GetCenter().y, y => rt.SetCenter(new Vector2(rt.GetCenter().x, y)), to, d);

        public static Tween.PropertyTweener<float> CenterX(this Tween t, RectTransform rt, float to, float d)
            => t.TweenFloat(() => rt.GetCenter().x, x => rt.SetCenter(new Vector2(x, rt.GetCenter().y)), to, d);

        public static Tween.PropertyTweener<Vector2> Scale(this Tween t, RectTransform rt, Vector2 to, float d)
            => t.TweenVector2(rt.GetScale, rt.SetScale, to, d);

        public static Tween.PropertyTweener<Vector2> Scale(this Tween t, RectTransform rt, float to, float d)
            => t.Scale(rt, new Vector2(to, to), d);

        public static Tween.PropertyTweener<float> Rotation(this Tween t, RectTransform rt, float radians, float d)
            => t.TweenFloat(rt.GetRotation, rt.SetRotation, radians, d);

        /// <summary>modulate:a (con hijos)</summary>
        public static Tween.PropertyTweener<float> Alpha(this Tween t, Component c, float to, float d)
        {
            var g = Group(c);
            return t.TweenFloat(() => g.alpha, a => g.alpha = a, to, d);
        }

        /// <summary>color:a de un solo gráfico (ColorRect.color:a)</summary>
        public static Tween.PropertyTweener<float> GraphicAlpha(this Tween t, Graphic g, float to, float d)
            => t.TweenFloat(() => g.color.a, a => { var c = g.color; c.a = a; g.color = c; }, to, d);

        public static Tween.PropertyTweener<Color> Color(this Tween t, Graphic g, Color to, float d)
            => t.TweenColor(() => g.color, c => g.color = c, to, d);

        public static Tween.PropertyTweener<Vector2> Size(this Tween t, RectTransform rt, Vector2 to, float d)
            => t.TweenVector2(rt.GetSize, rt.SetSize, to, d);

        public static Tween.PropertyTweener<float> Pitch(this Tween t, AudioSource src, float to, float d)
            => t.TweenFloat(() => src.pitch, p => src.pitch = p, to, d);

        public static Tween.CallbackTweener Free(this Tween t, Component c)
            => t.Callback(() => { if (c != null) Object.Destroy(c.gameObject); });
    }
}
