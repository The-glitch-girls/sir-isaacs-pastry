using System;
using UnityEngine;

namespace SirIsaac.UI
{
    /// <summary>
    /// Área de clic poligonal (CollisionPolygon2D) en coordenadas locales de
    /// Godot: origen arriba a la izquierda del rect y Y hacia abajo.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class PolygonHitArea : MonoBehaviour, ICanvasRaycastFilter
    {
        public Vector2[] points = Array.Empty<Vector2>();
        RectTransform cachedRt;

        void Awake() => cachedRt = (RectTransform)transform;

        public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            var rt = cachedRt != null ? cachedRt : (cachedRt = (RectTransform)transform);
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, screenPoint, eventCamera, out var local))
                return false;
            var r = rt.rect;
            var p = new Vector2(local.x - r.xMin, r.yMax - local.y);
            return Contains(points, p);
        }

        /// <summary>Geometry2D.is_point_in_polygon</summary>
        public static bool Contains(Vector2[] poly, Vector2 p)
        {
            bool inside = false;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            {
                if ((poly[i].y > p.y) != (poly[j].y > p.y) &&
                    p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x)
                    inside = !inside;
            }
            return inside;
        }
    }
}
