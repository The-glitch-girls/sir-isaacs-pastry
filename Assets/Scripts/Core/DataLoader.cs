using System.Collections.Generic;
using UnityEngine;

namespace SirIsaac.Core
{
    /// <summary>
    /// Equivalente a FileHelper.read_data_from_file: lee un JSON de
    /// Assets/Resources/Data y lo guarda en caché.
    /// </summary>
    public static class DataLoader
    {
        static readonly Dictionary<string, object> cache = new Dictionary<string, object>(16);
        static readonly Dictionary<string, object> emptyDict = new Dictionary<string, object>(0);

        static object LoadRaw(string name)
        {
            if (cache.TryGetValue(name, out var cached)) return cached;
            var asset = Resources.Load<TextAsset>("Data/" + name);
            if (asset == null)
            {
                Debug.LogError("No se pudo abrir el archivo JSON: Data/" + name);
                return null;
            }
            object data;
            try
            {
                data = MiniJson.Parse(asset.text);
            }
            catch (System.FormatException e)
            {
                Debug.LogError("Error al parsear el JSON: Data/" + name + " — " + e.Message);
                return null;
            }
            finally
            {
                Resources.UnloadAsset(asset);
            }
            cache[name] = data;
            return data;
        }

        /// <summary>name sin extensión, por ejemplo "days".</summary>
        public static object Read(string name)
        {
            var data = LoadRaw(name);
            return data == null ? null : JsonExt.DeepCopy(data);
        }

        /// <summary>
        /// The cached data itself, without the defensive copy of Read. Callers
        /// must not modify it; use it for texts and other read-only lookups.
        /// </summary>
        public static Dictionary<string, object> ReadShared(string name)
        {
            var data = LoadRaw(name);
            return data as Dictionary<string, object> ?? emptyDict;
        }

        /// <summary>Forgets every parsed file so the next read sees edits made in the editor.</summary>
        public static void ClearCache() => cache.Clear();

        public static Dictionary<string, object> ReadDict(string name) => Read(name).AsDict();

        public static List<object> ReadList(string name) => Read(name).AsList();
    }
}
