using System.IO;
using UnityEngine;

namespace Settings
{
    /// <summary>
    ///     Simple JSON persistence, needs rewriting once basic concept is proven
    /// </summary>
    public class JsonPersistenceCodec : IPersistenceCodec
    {
        public SettingsState Read(string id)
        {
            string path = GetPath(id);
            if (!File.Exists(path)) return null; // TODO: null?

            string json = File.ReadAllText(path);
            // TODO: WARNING WARNING REPLACE WITH SOMETHING ELSE
            return JsonUtility.FromJson<SettingsState>(json);
        }

        public void Write(SettingsState state, string id)
        {
            // TODO: WARNING WARNING REPLACE WITH SOMETHING ELSE
            string json = JsonUtility.ToJson(state, true);
            File.WriteAllText(GetPath(id), json);
        }

        private static string GetPath(string id)
        {
            return Path.Combine(Application.persistentDataPath, $"{id}.json");
        }
    }
}
