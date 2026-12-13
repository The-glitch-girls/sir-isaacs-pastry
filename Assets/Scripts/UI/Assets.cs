using System.Collections.Generic;
using UnityEngine;

namespace SirIsaac.UI
{
    /// <summary>
    /// Carga de arte, fuentes y audio desde Resources con caché. Las rutas
    /// siguen la estructura de assets/ del proyecto de Godot, por ejemplo
    /// "Art/pastry/ingredients/ing_002" para res://assets/pastry/ingredients/ing_002.png.
    /// </summary>
    public static class Assets
    {
        static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        static readonly Dictionary<string, Font> fonts = new Dictionary<string, Font>();

        public static Sprite Sprite(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            if (sprites.TryGetValue(path, out var cached)) return cached;
            var sprite = Resources.Load<Sprite>(path);
            if (sprite == null)
            {
                // Respaldo por si la textura se importó sin tipo Sprite
                var tex = Resources.Load<Texture2D>(path);
                if (tex != null)
                    sprite = UnityEngine.Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            }
            sprites[path] = sprite;
            return sprite;
        }

        /// <summary>ResourceLoader.exists</summary>
        public static bool Exists(string path) => Sprite(path) != null;

        /// <summary>safe_load_texture: si falta, usa missing_texture.</summary>
        public static Sprite SafeSprite(string path)
        {
            var s = Sprite(path);
            if (s != null) return s;
            Debug.LogWarning("⚠️ Texture not found: " + path);
            return Sprite("Art/ui/missing_texture");
        }

        /// <summary>Tamaño del arte en píxeles (texture.get_size()).</summary>
        public static Vector2 Size(Sprite sprite) => sprite == null ? Vector2.zero : sprite.rect.size;

        public static Sprite Ingredient(string id) => Sprite("Art/pastry/ingredients/" + id);
        public static Sprite Recipe(string id) => Sprite("Art/pastry/recipes/" + id);
        public static Sprite Customer(string name) => Sprite("Art/sprites/customers/" + name);
        public static Sprite Newton(string name) => Sprite("Art/sprites/newton/" + name);
        public static Sprite Ui(string name) => Sprite("Art/ui/" + name);
        public static Sprite Background(string name) => Sprite("Art/backgrounds/" + name);

        public static AudioClip Clip(string path)
        {
            if (clips.TryGetValue(path, out var cached)) return cached;
            var clip = Resources.Load<AudioClip>(path);
            if (clip == null) Debug.LogWarning("Audio no encontrado: " + path);
            clips[path] = clip;
            return clip;
        }

        public static Font Font(string path)
        {
            if (fonts.TryGetValue(path, out var cached)) return cached;
            var font = Resources.Load<Font>(path);
            if (font == null)
            {
                Debug.LogWarning("Fuente no encontrada: " + path);
                font = UnityEngine.Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }
            fonts[path] = font;
            return font;
        }

        public static Font Macondo => Font("Fonts/Macondo/Macondo-Regular");
        public static Font Baskerville => Font("Fonts/LibreBaskerville/LibreBaskerville-Regular");
        public static Font BaskervilleBold => Font("Fonts/LibreBaskerville/LibreBaskerville-Bold");
    }
}
