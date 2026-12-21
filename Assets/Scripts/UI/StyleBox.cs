using System.Collections.Generic;
using UnityEngine;

namespace SirIsaac.UI
{
    /// <summary>
    /// StyleBoxFlat de Godot: genera en tiempo de ejecución un sprite de
    /// 9 partes con fondo, borde y esquinas redondeadas.
    /// </summary>
    public static class StyleBox
    {
        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        public static Sprite Flat(Color bg, Color border, int borderWidth, int radius)
        {
            string key = ColorUtility.ToHtmlStringRGBA(bg) + ColorUtility.ToHtmlStringRGBA(border) + borderWidth + "_" + radius;
            if (cache.TryGetValue(key, out var cached)) return cached;

            int corner = Mathf.Max(radius, borderWidth) + 2;
            int size = corner * 2 + 2;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    // Distancia al borde redondeado (positiva hacia adentro)
                    float px = x + 0.5f, py = y + 0.5f;
                    float cx = Mathf.Clamp(px, radius, size - radius);
                    float cy = Mathf.Clamp(py, radius, size - radius);
                    float inside;
                    if (radius > 0 && (px < radius || px > size - radius) && (py < radius || py > size - radius))
                        inside = radius - Vector2.Distance(new Vector2(px, py), new Vector2(cx, cy));
                    else
                        inside = Mathf.Min(Mathf.Min(px, size - px), Mathf.Min(py, size - py));
                    float alpha = Mathf.Clamp01(inside + 0.5f);
                    Color c = inside < borderWidth ? border : bg;
                    if (borderWidth > 0 && inside >= borderWidth - 0.5f && inside < borderWidth + 0.5f)
                        c = Color.Lerp(border, bg, inside - (borderWidth - 0.5f));
                    c.a *= alpha;
                    pixels[y * size + x] = (Color32)c;
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply(false, true);
            var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, new Vector4(corner, corner, corner, corner));
            cache[key] = sprite;
            return sprite;
        }

        /// <summary>Panel sin borde, como un ColorRect con esquinas.</summary>
        public static Sprite Rounded(Color bg, int radius) => Flat(bg, bg, 0, radius);
    }
}
