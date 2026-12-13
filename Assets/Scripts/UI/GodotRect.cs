using UnityEngine;

namespace SirIsaac.UI
{
    /// <summary>
    /// Coordenadas al estilo Godot sobre RectTransform: origen arriba a la
    /// izquierda del padre y el eje Y hacia abajo. Así las posiciones del
    /// proyecto original (escenas de 1152x648) se copian tal cual.
    /// Todos los RectTransform del juego se anclan arriba a la izquierda.
    /// </summary>
    public static class GodotRect
    {
        public static void AnchorTopLeft(this RectTransform rt)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
        }

        /// <summary>Esquina superior izquierda (Control.position).</summary>
        public static Vector2 GetPos(this RectTransform rt)
        {
            var size = rt.sizeDelta;
            var pv = rt.pivot;
            var tl = rt.anchoredPosition + new Vector2(-pv.x * size.x, (1f - pv.y) * size.y);
            return new Vector2(tl.x, -tl.y);
        }

        public static void SetPos(this RectTransform rt, Vector2 p)
        {
            var size = rt.sizeDelta;
            var pv = rt.pivot;
            rt.anchoredPosition = new Vector2(p.x + pv.x * size.x, -p.y - (1f - pv.y) * size.y);
        }

        public static void SetPosX(this RectTransform rt, float x) => rt.SetPos(new Vector2(x, rt.GetPos().y));
        public static void SetPosY(this RectTransform rt, float y) => rt.SetPos(new Vector2(rt.GetPos().x, y));

        /// <summary>Centro del rect (Node2D/Sprite2D.position con centered = true).</summary>
        public static Vector2 GetCenter(this RectTransform rt) => rt.GetPos() + rt.sizeDelta * 0.5f;

        public static void SetCenter(this RectTransform rt, Vector2 c) => rt.SetPos(c - rt.sizeDelta * 0.5f);

        public static Vector2 GetSize(this RectTransform rt) => rt.sizeDelta;

        /// <summary>Cambia el tamaño sin mover la esquina superior izquierda.</summary>
        public static void SetSize(this RectTransform rt, Vector2 size)
        {
            var pos = rt.GetPos();
            rt.sizeDelta = size;
            rt.SetPos(pos);
        }

        /// <summary>pivot_offset de Godot en fracciones (0.5, 0.5 = centro) sin mover el rect.</summary>
        public static void SetPivotKeepPos(this RectTransform rt, Vector2 pivotFromTopLeft)
        {
            var pos = rt.GetPos();
            rt.pivot = new Vector2(pivotFromTopLeft.x, 1f - pivotFromTopLeft.y);
            rt.SetPos(pos);
        }

        public static void SetRect(this RectTransform rt, float x, float y, float w, float h)
        {
            rt.AnchorTopLeft();
            rt.sizeDelta = new Vector2(w, h);
            rt.SetPos(new Vector2(x, y));
        }

        /// <summary>Anclas PRESET_FULL_RECT: ocupa todo el padre.</summary>
        public static void FullRect(this RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        /// <summary>Rotación en radianes con el sentido de Godot (horario, Y hacia abajo).</summary>
        public static float GetRotation(this RectTransform rt) => -rt.localEulerAngles.z * Mathf.Deg2Rad;

        public static void SetRotation(this RectTransform rt, float radians)
        {
            rt.localEulerAngles = new Vector3(0f, 0f, -radians * Mathf.Rad2Deg);
        }

        public static Vector2 GetScale(this RectTransform rt) => rt.localScale;

        public static void SetScale(this RectTransform rt, Vector2 s) => rt.localScale = new Vector3(s.x, s.y, 1f);

        /// <summary>Posición global en coordenadas del escenario (global_position).</summary>
        public static Vector2 GetGlobalCenter(this RectTransform rt)
        {
            return Stage.WorldToStage(rt.TransformPoint(rt.rect.center));
        }
    }
}
