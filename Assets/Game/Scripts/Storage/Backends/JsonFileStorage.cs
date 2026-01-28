using System;
using System.IO;
using System.Text.Json;

namespace StorageService
{
    public class JsonFileStorage : IStorageService
    {
        public void Load(string key, Action<string> callback)
        {
            string path = BuildPath(key);

            if (File.Exists(path))
            {
                using (var fileStream = new StreamReader(path))
                {
                    var json = fileStream.ReadToEnd();
                    callback.Invoke(json);
                }
            }
            else
                callback.Invoke(null);
        }

        public void Save<T>(string key, T data, Action<bool> callback = null)
        {
            var path = BuildPath(key);
            string json = JsonSerializer.Serialize(data, JsonSettings.Options);

            using (var fileStream = new StreamWriter(path))
            {
                fileStream.Write(json);
            }

            callback?.Invoke(true);
        }

        private string BuildPath(string key)
        {
            return Path.Combine(UnityEngine.Application.persistentDataPath, key);
        }
    }
}
