using UnityEngine;
using UnityEngine.UI;

namespace SirIsaac.UI
{
    /// <summary>
    /// The shared label styles from custom_resources/*.tres (Godot LabelSettings
    /// and Theme resources), applied to legacy UI Text.
    /// </summary>
    public static class UITheme
    {
        /// <summary>Godot's default theme font, for labels without a font override.</summary>
        static Font defaultFont;
        public static Font DefaultFont => defaultFont != null ? defaultFont : (defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));

        public struct LabelStyle
        {
            public Font font;
            public int size;
            public Color color;
            public Color outlineColor;
            public float outlineSize;

            public Text Apply(Text t)
            {
                t.font = font;
                t.fontSize = size;
                TextScaler.Refresh(t);
                t.color = color;
                if (outlineSize > 0) UIFactory.AddOutline(t, outlineColor, outlineSize);
                return t;
            }
        }

        /// <summary>InteractionButtonLabels.tres</summary>
        public static LabelStyle InteractionButton => new LabelStyle
        {
            font = Assets.Macondo, size = 24, color = new Color(0.909804f, 0.87451f, 0.768627f), outlineColor = Color.black,
            // Godot draws outline_size 2 as a hairline of about 1 px; copies shifted by
            // 1 px made a 2 px black band, so the copies move a quarter as far here
            outlineSize = 0.5f,
        };

        /// <summary>MainMenuButtonLabels.tres</summary>
        public static LabelStyle MainMenuButton => new LabelStyle
        {
            font = Assets.Macondo, size = 42, color = new Color(0.34902f, 0.137255f, 0.0862745f),
        };

        /// <summary>CustomerMessage.tres (RichTextLabel normal font)</summary>
        public static LabelStyle CustomerMessage => new LabelStyle
        {
            font = Assets.Macondo, size = 42, color = new Color(0.368627f, 0.294118f, 0.298039f),
        };

        /// <summary>Credits.tres (Label)</summary>
        public static LabelStyle CreditsLabel => new LabelStyle
        {
            font = Assets.Macondo, size = 28, color = new Color(0.228241f, 0.145724f, 0.111383f),
        };

        /// <summary>Credits.tres (RichTextLabel)</summary>
        public static LabelStyle CreditsRich => new LabelStyle
        {
            font = Assets.Macondo, size = 24, color = new Color(0.227451f, 0.145098f, 0.109804f),
        };

        /// <summary>Ranking.tres</summary>
        public static LabelStyle Ranking => new LabelStyle
        {
            font = Assets.BaskervilleBold, size = 30, color = new Color(0.368627f, 0.294118f, 0.298039f),
            outlineColor = new Color(0.201547f, 0.154855f, 0.157348f), outlineSize = 4,
        };

        /// <summary>TutorialLabels.tres</summary>
        public static LabelStyle Tutorial => new LabelStyle
        {
            font = Assets.Macondo, size = 60, color = new Color(0.34902f, 0.137255f, 0.0862745f),
        };
    }
}
