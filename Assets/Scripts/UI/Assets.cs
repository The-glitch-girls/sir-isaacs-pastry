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
        static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>(128);
        static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>(32);
        static readonly Dictionary<string, Font> fonts = new Dictionary<string, Font>(8);
        static readonly Dictionary<int, Vector2> sizeByInstanceId = new Dictionary<int, Vector2>(128);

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

        /// <summary>
        /// Size of the art in pixels (texture.get_size()). On WebGL some large
        /// textures are imported smaller to save memory, which shrinks
        /// sprite.rect; layout uses the original art size so those sprites keep
        /// the size they had before the texture limit.
        /// </summary>
        public static Vector2 Size(Sprite sprite)
        {
            if (sprite == null) return Vector2.zero;
            int id = sprite.GetInstanceID();
            if (sizeByInstanceId.TryGetValue(id, out var cached)) return cached;
            var size = originalSizes.TryGetValue(sprite.name, out var original) ? original : sprite.rect.size;
            sizeByInstanceId[id] = size;
            return size;
        }

        /// <summary>Original pixel size of the textures limited on WebGL (only those larger than their WebGL max size).</summary>
        static readonly Dictionary<string, Vector2> originalSizes = new Dictionary<string, Vector2>
        {
            { "bowl_back", new Vector2(1383f, 1383f) },
            { "bowl_front", new Vector2(1383f, 1383f) },
            { "recipe_003_gravitational", new Vector2(1058f, 859f) },
            { "adalovelace_entering", new Vector2(2362f, 2362f) },
            { "adalovelace_happy", new Vector2(2362f, 2362f) },
            { "adalovelace_sleepy", new Vector2(2362f, 2362f) },
            { "adan_annoyed", new Vector2(2362f, 2362f) },
            { "adan_annoyed_fail", new Vector2(2362f, 2362f) },
            { "adan_entering", new Vector2(2362f, 2362f) },
            { "adan_happy", new Vector2(2362f, 2362f) },
            { "grimhilde_entering", new Vector2(2362f, 2362f) },
            { "grimhilde_happy", new Vector2(2362f, 2362f) },
            { "grimhilde_stressed", new Vector2(2362f, 2362f) },
            { "grimhilde_stressed_fail", new Vector2(2362f, 2362f) },
            { "renemagritte_entering", new Vector2(2362f, 2362f) },
            { "renemagritte_happy", new Vector2(2362f, 2362f) },
            { "renemagritte_sad", new Vector2(2362f, 2362f) },
            { "isaac_chapando", new Vector2(2362f, 2362f) },
            { "newton_cooking", new Vector2(2362f, 2362f) },
            { "newton_happy", new Vector2(2362f, 2362f) },
            { "newton_ready", new Vector2(2362f, 2362f) },
            { "newton_sad", new Vector2(2362f, 2362f) },
            { "banner", new Vector2(1223f, 106f) },
            { "imagenes", new Vector2(1506f, 913f) },
            { "intro_background", new Vector2(3108f, 1766f) },
            { "intro_game", new Vector2(3108f, 1766f) },
            { "text_message", new Vector2(1092f, 720f) },
            { "tutorial", new Vector2(1223f, 684f) },
        };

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
