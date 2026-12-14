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

        Image hit;
        CircleHitArea hitArea;

        public static TableIngredient Create(Transform parent, string id, float spriteScale, float radius)
        {
            var tex = Assets.Ingredient(id);
            if (tex == null) return null;
            var ing = CreateEmpty(parent);
            ing.Setup(id, tex, spriteScale, radius);
            return ing;
        }

        /// <summary>The node, sprite and hit circle, ready for Setup (pool factory).</summary>
        public static TableIngredient CreateEmpty(Transform parent)
        {
            var rt = UIFactory.Node(parent, "Ingredient", Vector2.zero);
            var ing = rt.gameObject.AddComponent<TableIngredient>();
            ing.sprite = UIFactory.Sprite2D(rt, "Sprite2D", null, Vector2.zero, 1f);

            // Invisible circle that receives the clicks
            ing.hit = UIFactory.Image(rt, "CollisionShape2D", null, 0f, 0f, 0f, 0f);
            ing.hit.color = new Color(1f, 1f, 1f, 0f);
            ing.hit.raycastTarget = true;
            ing.hitArea = ing.hit.gameObject.AddComponent<CircleHitArea>();
            return ing;
        }

        /// <summary>
        /// Turns the node into the given ingredient. Reused nodes come back
        /// with their scale, alpha, tint and listeners reset.
        /// </summary>
        public void Setup(string ingredientId, Sprite texture, float spriteScale, float radius)
        {
            id = ingredientId;
            name = ingredientId;
            Pressed = null;
            Root.localScale = Vector3.one;
            Root.localEulerAngles = Vector3.zero;
            Fx.SetAlpha(this, 1f);
            UIFactory.SetSprite2D(sprite, texture, spriteScale);
            sprite.color = Color.white;
            hit.rectTransform.SetRect(-radius, -radius, radius * 2f, radius * 2f);
            hitArea.radius = radius;
        }

        /// <summary>The press on the hit circle bubbles up to this handler.</summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            Pressed?.Invoke(this);
        }

    }
}
