using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SirIsaac.UI
{
    /// <summary>
    /// Outline like Godot's font outline_size: copies of the glyphs are drawn
    /// all around the text in many directions, so the outline grows evenly on
    /// every side. Unity's Outline only shifts four diagonal copies, which at
    /// small sizes looks like a doubled, ghosted letter.
    /// </summary>
    [AddComponentMenu("UI/Effects/Glyph Outline")]
    public class GlyphOutline : BaseMeshEffect
    {
        [SerializeField] Color m_EffectColor = Color.black;
        [SerializeField] float m_Size = 2f;
        [SerializeField] bool m_UseGraphicAlpha = true;

        public Color effectColor
        {
            get => m_EffectColor;
            set { m_EffectColor = value; graphic?.SetVerticesDirty(); }
        }

        /// <summary>Godot outline_size, in pixels.</summary>
        public float size
        {
            get => m_Size;
            set { m_Size = value; graphic?.SetVerticesDirty(); }
        }

        static readonly List<UIVertex> verts = new List<UIVertex>(256);
        static readonly Vector2[] Dirs8 = BuildUnitCircle(8);
        static readonly Vector2[] Dirs16 = BuildUnitCircle(16);

        static Vector2[] BuildUnitCircle(int count)
        {
            var arr = new Vector2[count];
            float step = Mathf.PI * 2f / count;
            for (int k = 0; k < count; k++)
            {
                float a = k * step;
                arr[k] = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            }
            return arr;
        }
        static readonly List<UIVertex> output = new List<UIVertex>(2048);

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || m_Size <= 0f) return;
            vh.GetUIVertexStream(verts);
            int count = verts.Count;
            if (count == 0) return;

            // Rings of copies: one ring per ~1.5 px of radius keeps the outline solid
            float radius = m_Size * 0.5f;
            int rings = Mathf.Max(1, Mathf.CeilToInt(radius / 1.5f));
            int copies = 0;
            for (int r = 1; r <= rings; r++) copies += Directions(r, rings);
            output.Clear();
            int needed = count * (copies + 1);
            if (output.Capacity < needed) output.Capacity = needed;
            for (int r = 1; r <= rings; r++)
            {
                float dist = radius * r / rings;
                var dirs = r == rings ? Dirs16 : Dirs8;
                for (int k = 0; k < dirs.Length; k++)
                {
                    var d = dirs[k];
                    Append(output, count, d.x * dist, d.y * dist);
                }
            }
            output.AddRange(verts);
            vh.Clear();
            vh.AddUIVertexTriangleStream(output);
            output.Clear();
            verts.Clear();
        }

        static int Directions(int ring, int rings) => ring == rings ? 16 : 8;

        void Append(List<UIVertex> output, int count, float x, float y)
        {
            Color32 baseColor = m_EffectColor;
            bool useAlpha = m_UseGraphicAlpha;
            for (int i = 0; i < count; i++)
            {
                var v = verts[i];
                var p = v.position;
                p.x += x;
                p.y += y;
                v.position = p;
                var c = baseColor;
                if (useAlpha) c.a = (byte)((c.a * v.color.a) / 255);
                v.color = c;
                output.Add(v);
            }
        }
    }
}
