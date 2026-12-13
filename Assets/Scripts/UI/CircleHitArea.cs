using UnityEngine;

namespace SirIsaac.UI
{
    /// <summary>
    /// Área de clic circular (CollisionShape2D con CircleShape2D). El rect
    /// tiene pivote al centro; sólo responde dentro del radio.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class CircleHitArea : MonoBehaviour, ICanvasRaycastFilter
    {
        public float radius = 45f;

        public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            var rt = (RectTransform)transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, screenPoint, eventCamera, out var local))
                return false;
            var center = rt.rect.center;
            return (local - center).sqrMagnitude <= radius * radius;
        }
    }
}
