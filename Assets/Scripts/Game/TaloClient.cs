using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using SirIsaac.Core;

namespace SirIsaac.Game
{
    /// <summary>
    /// Minimal Talo (https://trytalo.com) REST client for the global ranking,
    /// replacing the Godot Talo addon: identify a player by username, add a
    /// leaderboard entry and read the entries.
    /// The access key lives in Resources/Config/talo_settings.json, which is
    /// gitignored (copy talo_settings.example.json and fill it in).
    /// </summary>
    public static class TaloClient
    {
        public class Entry
        {
            public int position;
            public float score;
            public string identifier;
        }

        const string DefaultApiUrl = "https://api.trytalo.com";

        static string accessKey;
        static string apiUrl = DefaultApiUrl;
        static bool loaded;
        static string aliasId;
        static string playerId;
        static readonly Dictionary<string, List<Entry>> cache = new Dictionary<string, List<Entry>>();

        public static bool Configured
        {
            get
            {
                Load();
                return !string.IsNullOrEmpty(accessKey);
            }
        }

        static void Load()
        {
            if (loaded) return;
            loaded = true;
            var asset = Resources.Load<TextAsset>("Config/talo_settings");
            if (asset == null)
            {
                Debug.LogWarning("Talo: Resources/Config/talo_settings.json not found; the ranking stays offline.");
                return;
            }
            var data = MiniJson.Parse(asset.text).AsDict();
            accessKey = data.Str("access_key");
            apiUrl = data.Str("api_url", DefaultApiUrl).TrimEnd('/');
        }

        static UnityWebRequest Request(string method, string path, string body = null)
        {
            var req = new UnityWebRequest(apiUrl + "/v1" + path, method);
            req.downloadHandler = new DownloadHandlerBuffer();
            if (body != null)
            {
                req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
                req.SetRequestHeader("Content-Type", "application/json");
            }
            req.SetRequestHeader("Accept", "application/json");
            req.SetRequestHeader("Authorization", "Bearer " + accessKey);
            if (!string.IsNullOrEmpty(aliasId)) req.SetRequestHeader("X-Talo-Alias", aliasId);
            if (!string.IsNullOrEmpty(playerId)) req.SetRequestHeader("X-Talo-Player", playerId);
            if (Debug.isDebugBuild) req.SetRequestHeader("X-Talo-Dev-Build", "1");
            return req;
        }

        static IEnumerator Send(UnityWebRequest req, Action<Dictionary<string, object>> onOk)
        {
            using (req)
            {
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogWarning("Talo " + req.method + " " + req.url + " failed: " + req.error + " " + req.downloadHandler.text);
                    yield break;
                }
                onOk(MiniJson.Parse(req.downloadHandler.text).AsDict());
            }
        }

        static string Escape(string s) => Uri.EscapeDataString(s);

        /// <summary>Talo.players.identify("username", name)</summary>
        public static IEnumerator Identify(string service, string identifier)
        {
            if (!Configured) yield break;
            aliasId = null;
            playerId = null;
            yield return Send(Request("GET", "/players/identify?service=" + Escape(service) + "&identifier=" + Escape(identifier)), res =>
            {
                var alias = res.Dict("alias");
                aliasId = JsonExt.ToStr(alias.Get("id"));
                playerId = JsonExt.ToStr(alias.Dict("player").Get("id"));
            });
        }

        /// <summary>Talo.leaderboards.add_entry, then refreshes the first page.</summary>
        public static IEnumerator AddEntry(string internalName, float score)
        {
            if (!Configured || string.IsNullOrEmpty(aliasId)) yield break;
            var body = MiniJson.Serialize(new Dictionary<string, object> { { "score", score }, { "props", new List<object>(16) } });
            yield return Send(Request("POST", "/leaderboards/" + Escape(internalName) + "/entries", body), res => { });
            yield return GetEntries(internalName, 0);
        }

        /// <summary>Talo.leaderboards.get_entries: fills the cache with one page.</summary>
        public static IEnumerator GetEntries(string internalName, int page)
        {
            if (!Configured) yield break;
            yield return Send(Request("GET", "/leaderboards/" + Escape(internalName) + "/entries?page=" + page), res =>
            {
                var list = new List<Entry>();
                foreach (var e in res.List("entries"))
                {
                    var d = e.AsDict();
                    list.Add(new Entry
                    {
                        position = d.Int("position"),
                        score = d.Float("score"),
                        identifier = d.Dict("playerAlias").Str("identifier"),
                    });
                }
                list.Sort((a, b) => a.position.CompareTo(b.position));
                cache[internalName] = list;
            });
        }

        public static List<Entry> CachedEntries(string internalName)
        {
            return cache.TryGetValue(internalName, out var list) ? list : new List<Entry>();
        }
    }
}
