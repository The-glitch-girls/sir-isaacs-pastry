using System.Collections.Generic;
using UnityEngine;

namespace SirIsaac.UI
{
    /// <summary>Small generated tiling textures, cached by their parameters.</summary>
    public static class Patterns
    {
        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        /// <summary>
        /// Diagonal stripes on a transparent background, to mark state with a
        /// shape instead of a color alone.
        /// </summary>
        public static Sprite Stripes(Color color, int period = 12, int width = 4)
        {
            string key = "stripes" + ColorUtility.ToHtmlStringRGBA(color) + period + "_" + width;
            if (cache.TryGetValue(key, out var cached) && cached != null) return cached;
            var tex = new Texture2D(period, period, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                name = key,
            };
            var pixels = new Color32[period * period];
            Color32 on = color;
            Color32 off = new Color32(0, 0, 0, 0);
            for (int y = 0; y < period; y++)
                for (int x = 0; x < period; x++)
                    pixels[y * period + x] = (x + y) % period < width ? on : off;
            tex.SetPixels32(pixels);
            tex.Apply(false, true);
            var sprite = Sprite.Create(tex, new Rect(0, 0, period, period), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            cache[key] = sprite;
            return sprite;
        }
    }
}
