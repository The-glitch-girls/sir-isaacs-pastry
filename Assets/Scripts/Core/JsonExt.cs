using System;
using System.Collections.Generic;
using System.Globalization;

namespace SirIsaac.Core
{
    /// <summary>
    /// Acceso cómodo a los datos que devuelve MiniJson, con valores por
    /// defecto como dict.get(key, default) en GDScript.
    /// </summary>
    public static class JsonExt
    {
        /// <summary>The value as a JSON object, or an empty one.</summary>
        public static Dictionary<string, object> AsDict(this object value)
        {
            return value as Dictionary<string, object> ?? new Dictionary<string, object>();
        }

        /// <summary>The value as a JSON array, or an empty one.</summary>
        public static List<object> AsList(this object value)
        {
            return value as List<object> ?? new List<object>();
        }

        /// <summary>The value at key, or fallback when missing or null.</summary>
        public static object Get(this Dictionary<string, object> d, string key, object fallback = null)
        {
            if (d != null && d.TryGetValue(key, out var v) && v != null) return v;
            return fallback;
        }

        /// <summary>The value at key as text, or fallback.</summary>
        public static string Str(this Dictionary<string, object> d, string key, string fallback = "")
        {
            var v = d.Get(key);
            return v == null ? fallback : ToStr(v);
        }

        /// <summary>The value at key as an integer (truncated), or fallback.</summary>
        public static int Int(this Dictionary<string, object> d, string key, int fallback = 0)
        {
            var v = d.Get(key);
            return v == null ? fallback : ToInt(v);
        }

        /// <summary>The value at key as a float, or fallback.</summary>
        public static float Float(this Dictionary<string, object> d, string key, float fallback = 0f)
        {
            var v = d.Get(key);
            return v == null ? fallback : ToFloat(v);
        }

        /// <summary>The value at key as a bool (numbers are true when non-zero), or fallback.</summary>
        public static bool Bool(this Dictionary<string, object> d, string key, bool fallback = false)
        {
            var v = d.Get(key);
            if (v == null) return fallback;
            if (v is bool b) return b;
            return ToFloat(v) != 0f;
        }

        /// <summary>The object at key, or an empty one.</summary>
        public static Dictionary<string, object> Dict(this Dictionary<string, object> d, string key)
        {
            return d.Get(key).AsDict();
        }

        /// <summary>The array at key, or an empty one.</summary>
        public static List<object> List(this Dictionary<string, object> d, string key)
        {
            return d.Get(key).AsList();
        }

        /// <summary>The array at key with every item as text.</summary>
        public static List<string> StrList(this Dictionary<string, object> d, string key)
        {
            var result = new List<string>();
            foreach (var item in d.List(key)) result.Add(ToStr(item));
            return result;
        }

        /// <summary>Any JSON value as text; numbers use the invariant culture.</summary>
        public static string ToStr(object v)
        {
            if (v == null) return "";
            if (v is double dbl) return dbl.ToString(CultureInfo.InvariantCulture);
            return v.ToString();
        }

        /// <summary>Any JSON value as an integer (truncated; 0 when not a number).</summary>
        public static int ToInt(object v)
        {
            switch (v)
            {
                case double d: return (int)d;
                case float f: return (int)f;
                case int i: return i;
                case long l: return (int)l;
                case bool b: return b ? 1 : 0;
                case string s when int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var r): return r;
                default: return 0;
            }
        }

        /// <summary>Any JSON value as a float (0 when not a number).</summary>
        public static float ToFloat(object v)
        {
            switch (v)
            {
                case double d: return (float)d;
                case float f: return f;
                case int i: return i;
                case long l: return l;
                case bool b: return b ? 1f : 0f;
                case string s when float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var r): return r;
                default: return 0f;
            }
        }

        /// <summary>Copia profunda (duplicate(true) de Godot).</summary>
        public static object DeepCopy(object value)
        {
            if (value is Dictionary<string, object> d)
            {
                var copy = new Dictionary<string, object>(d.Count);
                foreach (var kv in d) copy[kv.Key] = DeepCopy(kv.Value);
                return copy;
            }
            if (value is List<object> l)
            {
                var copy = new List<object>(l.Count);
                for (int i = 0; i < l.Count; i++) copy.Add(DeepCopy(l[i]));
                return copy;
            }
            return value;
        }

        /// <summary>Deep copy of a JSON object.</summary>
        public static Dictionary<string, object> DeepCopy(this Dictionary<string, object> d)
        {
            return (Dictionary<string, object>)DeepCopy((object)d);
        }

        /// <summary>Texto traducido de un diccionario {es, en, fr} con respaldo en español.</summary>
        public static string Tr(this Dictionary<string, object> texts, string lang)
        {
            if (texts == null) return "";
            if (texts.TryGetValue(lang, out var v) && v != null) return ToStr(v);
            if (texts.TryGetValue("es", out var es) && es != null) return ToStr(es);
            return "";
        }
    }
}
