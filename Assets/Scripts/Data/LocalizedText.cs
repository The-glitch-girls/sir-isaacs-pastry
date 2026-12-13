using System.Collections.Generic;
using UnityEngine;
using SirIsaac.Core;

namespace SirIsaac.Data
{
    /// <summary>Texto en es/en/fr como en los JSON ({"es": ..., "en": ..., "fr": ...}).</summary>
    [System.Serializable]
    public class LocalizedText
    {
        public string es = "";
        public string en = "";
        public string fr = "";

        public static LocalizedText From(object value)
        {
            var d = value.AsDict();
            return new LocalizedText { es = d.Str("es"), en = d.Str("en"), fr = d.Str("fr") };
        }

        public string Get(string lang)
        {
            string v = lang == "en" ? en : lang == "fr" ? fr : es;
            return string.IsNullOrEmpty(v) ? es : v;
        }

        public Dictionary<string, object> ToDict()
        {
            return new Dictionary<string, object> { { "es", es }, { "en", en }, { "fr", fr } };
        }
    }
}
