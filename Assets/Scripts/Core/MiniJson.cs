using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SirIsaac.Core
{
    /// <summary>
    /// Lector y escritor de JSON sin dependencias. Devuelve los mismos tipos
    /// que usaba Godot con JSON.parse_string: Dictionary&lt;string, object&gt;,
    /// List&lt;object&gt;, double, string, bool y null. Acepta comas finales,
    /// igual que el lector de Godot, para no romper con datos editados a mano.
    /// </summary>
    public static class MiniJson
    {
        public static object Parse(string json)
        {
            if (string.IsNullOrEmpty(json)) return null;
            var parser = new Parser(json);
            var value = parser.ParseValue();
            parser.SkipWhitespace();
            return value;
        }

        public static string Serialize(object value, bool pretty = false)
        {
            var sb = new StringBuilder(256);
            Write(sb, value, pretty, 0);
            return sb.ToString();
        }

        sealed class Parser
        {
            readonly string s;
            readonly StringBuilder sb = new StringBuilder(64);
            int i;

            public Parser(string text) { s = text; i = 0; }

            public void SkipWhitespace()
            {
                while (i < s.Length)
                {
                    char c = s[i];
                    if (char.IsWhiteSpace(c) || c == '\uFEFF') { i++; continue; }
                    // Comentarios // y /* */ por si alguien los agrega a mano
                    if (c == '/' && i + 1 < s.Length && s[i + 1] == '/')
                    {
                        while (i < s.Length && s[i] != '\n') i++;
                        continue;
                    }
                    if (c == '/' && i + 1 < s.Length && s[i + 1] == '*')
                    {
                        i += 2;
                        while (i + 1 < s.Length && !(s[i] == '*' && s[i + 1] == '/')) i++;
                        i += 2;
                        continue;
                    }
                    break;
                }
            }

            public object ParseValue()
            {
                SkipWhitespace();
                if (i >= s.Length) throw new FormatException("JSON incompleto");
                char c = s[i];
                switch (c)
                {
                    case '{': return ParseObject();
                    case '[': return ParseArray();
                    case '"': return ParseString();
                    case 't': Expect("true"); return true;
                    case 'f': Expect("false"); return false;
                    case 'n': Expect("null"); return null;
                    default: return ParseNumber();
                }
            }

            void Expect(string word)
            {
                if (string.CompareOrdinal(s, i, word, 0, word.Length) != 0)
                    throw new FormatException("Se esperaba '" + word + "' en " + i);
                i += word.Length;
            }

            Dictionary<string, object> ParseObject()
            {
                var dict = new Dictionary<string, object>();
                i++; // {
                while (true)
                {
                    SkipWhitespace();
                    if (i >= s.Length) throw new FormatException("Objeto sin cerrar");
                    if (s[i] == '}') { i++; return dict; }
                    string key = ParseString();
                    SkipWhitespace();
                    if (s[i] != ':') throw new FormatException("Se esperaba ':' en " + i);
                    i++;
                    dict[key] = ParseValue();
                    SkipWhitespace();
                    if (i >= s.Length) throw new FormatException("Objeto sin cerrar");
                    if (s[i] == ',') { i++; continue; }
                    if (s[i] == '}') { i++; return dict; }
                    throw new FormatException("Se esperaba ',' o '}' en " + i);
                }
            }

            List<object> ParseArray()
            {
                var list = new List<object>();
                i++; // [
                while (true)
                {
                    SkipWhitespace();
                    if (i >= s.Length) throw new FormatException("Arreglo sin cerrar");
                    if (s[i] == ']') { i++; return list; }
                    list.Add(ParseValue());
                    SkipWhitespace();
                    if (i >= s.Length) throw new FormatException("Arreglo sin cerrar");
                    if (s[i] == ',') { i++; continue; }
                    if (s[i] == ']') { i++; return list; }
                    throw new FormatException("Se esperaba ',' o ']' en " + i);
                }
            }

            string ParseString()
            {
                if (s[i] != '"') throw new FormatException("Se esperaba una cadena en " + i);
                i++;
                int start = i;
                while (i < s.Length)
                {
                    char c = s[i];
                    if (c == '"')
                    {
                        string plain = s.Substring(start, i - start);
                        i++;
                        return plain;
                    }
                    if (c == '\\') break;
                    i++;
                }
                sb.Clear();
                if (i > start) sb.Append(s, start, i - start);
                while (i < s.Length)
                {
                    char c = s[i++];
                    if (c == '"') return sb.ToString();
                    if (c != '\\') { sb.Append(c); continue; }
                    if (i >= s.Length) throw new FormatException("Cadena sin cerrar");
                    char e = s[i++];
                    switch (e)
                    {
                        case '"': sb.Append('"'); break;
                        case '\\': sb.Append('\\'); break;
                        case '/': sb.Append('/'); break;
                        case 'b': sb.Append('\b'); break;
                        case 'f': sb.Append('\f'); break;
                        case 'n': sb.Append('\n'); break;
                        case 'r': sb.Append('\r'); break;
                        case 't': sb.Append('\t'); break;
                        case 'u':
                            sb.Append((char)Convert.ToInt32(s.Substring(i, 4), 16));
                            i += 4;
                            break;
                        default: sb.Append(e); break;
                    }
                }
                throw new FormatException("Cadena sin cerrar");
            }

            static bool IsNumberChar(char c) =>
                (c >= '0' && c <= '9') || c == '.' || c == '-' || c == '+' || c == 'e' || c == 'E';

            object ParseNumber()
            {
                int start = i;
                while (i < s.Length && IsNumberChar(s[i])) i++;
                string num = s.Substring(start, i - start);
                if (num.Length == 0) throw new FormatException("Carácter inesperado '" + s[start] + "' en " + start);
                return double.Parse(num, NumberStyles.Float, CultureInfo.InvariantCulture);
            }
        }

        static void Write(StringBuilder sb, object value, bool pretty, int indent)
        {
            switch (value)
            {
                case null: sb.Append("null"); return;
                case string str: WriteString(sb, str); return;
                case bool b: sb.Append(b ? "true" : "false"); return;
                case IDictionary dict:
                {
                    sb.Append('{');
                    bool first = true;
                    foreach (DictionaryEntry kv in dict)
                    {
                        if (!first) sb.Append(',');
                        first = false;
                        NewLine(sb, pretty, indent + 1);
                        WriteString(sb, kv.Key.ToString());
                        sb.Append(pretty ? ": " : ":");
                        Write(sb, kv.Value, pretty, indent + 1);
                    }
                    if (!first) NewLine(sb, pretty, indent);
                    sb.Append('}');
                    return;
                }
                case IEnumerable list:
                {
                    sb.Append('[');
                    bool first = true;
                    foreach (var item in list)
                    {
                        if (!first) sb.Append(',');
                        first = false;
                        NewLine(sb, pretty, indent + 1);
                        Write(sb, item, pretty, indent + 1);
                    }
                    if (!first) NewLine(sb, pretty, indent);
                    sb.Append(']');
                    return;
                }
                case float f: sb.Append(f.ToString("R", CultureInfo.InvariantCulture)); return;
                case double d: sb.Append(d.ToString("R", CultureInfo.InvariantCulture)); return;
                case IConvertible conv: sb.Append(conv.ToString(CultureInfo.InvariantCulture)); return;
                default: WriteString(sb, value.ToString()); return;
            }
        }

        static void NewLine(StringBuilder sb, bool pretty, int indent)
        {
            if (!pretty) return;
            sb.Append('\n');
            sb.Append(' ', indent * 2);
        }

        static void WriteString(StringBuilder sb, string str)
        {
            sb.Append('"');
            for (int idx = 0; idx < str.Length; idx++)
            {
                char c = str[idx];
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
        }
    }
}
