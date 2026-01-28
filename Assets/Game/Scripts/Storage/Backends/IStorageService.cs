using System;

namespace StorageService
{
    public interface IStorageService
    {
        void Save<T>(string key, T data, Action<bool> callback = null);
        void Load(string key, Action<string> callback);
    }
}
