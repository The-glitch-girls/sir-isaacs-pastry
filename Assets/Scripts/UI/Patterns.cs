using System;
using System.Collections.Generic;
using UnityEngine;

namespace SirIsaac.UI
{
    /// <summary>Small generated tiling textures, cached by their parameters.</summary>
    public static class Patterns
    {
        readonly struct StripeKey : IEquatable<StripeKey>
        {
            readonly Color32 color;
            readonly int period;
            readonly int width;

            public StripeKey(Color32 color, int period, int width)
            {
                this.color = color;
                this.period = period;
                this.width = width;
            }

            public bool Equals(StripeKey o) =>
                color.r == o.color.r && color.g == o.color.g && color.b == o.color.b && color.a == o.color.a &&
                period == o.period && width == o.width;

            public override bool Equals(object obj) => obj is StripeKey o && Equals(o);
            public override int GetHashCode() => HashCode.Combine(color.r, color.g, color.b, color.a, period, width);
        }

        static readonly Dictionary<StripeKey, Sprite> cache = new Dictionary<StripeKey, Sprite>(8);

        /// <summary>
        /// Diagonal stripes on a transparent background, to mark state with a
        /// shape instead of a color alone.
        /// </summary>
        public static Sprite Stripes(Color color, int period = 12, int width = 4)
        {
            var key = new StripeKey((Color32)color, period, width);
            if (cache.TryGetValue(key, out var cached) && cached != null) return cached;
            var tex = new Texture2D(period, period, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                name = "stripes",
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
