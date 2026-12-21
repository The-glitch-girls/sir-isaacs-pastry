using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SirIsaac.Core
{
    /// <summary>
    /// Reemplazo de ConfigFile en user://. Guarda secciones de valores en un
    /// JSON dentro de Application.persistentDataPath.
    /// </summary>
    public class SaveStore
    {
        /// <summary>
        /// Folder for save files. Null means Application.persistentDataPath;
        /// tests point it to a temporary folder so they never touch real saves.
        /// </summary>
        public static string RootOverride;

        /// <summary>Folder where save files are written.</summary>
        public static string Root => string.IsNullOrEmpty(RootOverride) ? Application.persistentDataPath : RootOverride;

        readonly string fileName;
        Dictionary<string, object> data = new Dictionary<string, object>();

        // The path is resolved on use, not here: Unity forbids reading
        // Application.persistentDataPath from a MonoBehaviour field initializer.
        public SaveStore(string fileName)
        {
            this.fileName = fileName;
        }

        public string FilePath => Path.Combine(Root, fileName);

        /// <summary>Devuelve false si el archivo no existe o no se puede leer (cfg.load != OK).</summary>
        public bool Load()
        {
            data.Clear();
            string path = FilePath;
            if (!File.Exists(path)) return false;
            try
            {
                data = MiniJson.Parse(File.ReadAllText(path)).AsDict();
                return true;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("No se pudo leer " + path + ": " + e.Message);
                return false;
            }
        }

        public void Save()
        {
            string path = FilePath;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, MiniJson.Serialize(data, true));
            }
            catch (System.Exception e)
            {
                Debug.LogError("No se pudo guardar " + path + ": " + e.Message);
            }
        }

        public void SetValue(string section, string key, object value)
        {
            if (!(data.Get(section) is Dictionary<string, object> sec))
            {
                sec = new Dictionary<string, object>();
                data[section] = sec;
            }
            sec[key] = value;
        }

        public object GetValue(string section, string key, object fallback = null)
        {
            if (data.TryGetValue(section, out var secObj) && secObj is Dictionary<string, object> sec)
                return sec.Get(key, fallback);
            return fallback;
        }
    }
}
