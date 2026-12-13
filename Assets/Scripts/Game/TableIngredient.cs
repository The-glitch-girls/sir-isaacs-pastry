using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// An ingredient crossing the table (Area2D + Sprite2D + CircleShape2D):
    /// a zero-size node centered on the ingredient with a circular click area.
    /// </summary>
    public class TableIngredient : MonoBehaviour, IPointerDownHandler
    {
        public string id;
        public RectTransform Root => (RectTransform)transform;
        public Image sprite;
        public event Action<TableIngredient> Pressed;

        public static TableIngredient Create(Transform parent, string id, float spriteScale, float radius)
        {
            var tex = Assets.Ingredient(id);
            if (tex == null) return null;
            var rt = UIFactory.Node(parent, id, Vector2.zero);
            var ing = rt.gameObject.AddComponent<TableIngredient>();
            ing.id = id;
            ing.sprite = UIFactory.Sprite2D(rt, "Sprite2D", tex, Vector2.zero, spriteScale);

            // Invisible circle that receives the clicks
            var hit = UIFactory.Image(rt, "CollisionShape2D", null, -radius, -radius, radius * 2f, radius * 2f);
            hit.color = new Color(1f, 1f, 1f, 0f);
            hit.raycastTarget = true;
            hit.gameObject.AddComponent<CircleHitArea>().radius = radius;
            return ing;
        }

        /// <summary>The press on the hit circle bubbles up to this handler.</summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            Pressed?.Invoke(this);
        }

    }
}
