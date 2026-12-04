using System.IO;
using UnityEngine;

namespace LifeVerse {
    public static class SaveSystem {
        static string FilePath => Path.Combine(Application.persistentDataPath, "lifeverse_save.json");
        public static void Save(SaveEnvelope data) {
            File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
        }
        public static SaveEnvelope Load() {
            if (!File.Exists(FilePath)) return null;
            try { return JsonUtility.FromJson<SaveEnvelope>(File.ReadAllText(FilePath)); }
            catch { return null; }
        }
        public static void Delete() { if (File.Exists(FilePath)) File.Delete(FilePath); }
    }
}
