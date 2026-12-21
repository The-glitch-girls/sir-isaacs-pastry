using System.Text.RegularExpressions;

namespace SirIsaac.UI
{
    /// <summary>
    /// Converts the BBCode used by Godot's RichTextLabel in the JSON texts
    /// ([color], [font_size], [b], [i], [center]) to Unity rich text.
    /// </summary>
    public static class BBCode
    {
        static readonly Regex Color = new Regex(@"\[color=([^\]]+)\]", RegexOptions.Compiled | RegexOptions.CultureInvariant);
        static readonly Regex Size = new Regex(@"\[font_size=(\d+)\]", RegexOptions.Compiled | RegexOptions.CultureInvariant);
        static readonly Regex AnyTag = new Regex(@"\[[^\]]*\]", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public static string ToRichText(string bbcode)
        {
            if (string.IsNullOrEmpty(bbcode)) return "";
            if (bbcode.IndexOf('[') < 0) return bbcode;
            string s = Color.Replace(bbcode, "<color=$1>").Replace("[/color]", "</color>");
            s = Size.Replace(s, "<size=$1>").Replace("[/font_size]", "</size>");
            s = s.Replace("[b]", "<b>").Replace("[/b]", "</b>").Replace("[i]", "<i>").Replace("[/i]", "</i>");
            s = s.Replace("[center]", "").Replace("[/center]", "");
            return s;
        }

        /// <summary>Text without any tag, for typing effects and measuring.</summary>
        public static string Strip(string bbcode) => string.IsNullOrEmpty(bbcode) ? "" : (bbcode.IndexOf('[') < 0 ? bbcode : AnyTag.Replace(bbcode, ""));
    }
}
