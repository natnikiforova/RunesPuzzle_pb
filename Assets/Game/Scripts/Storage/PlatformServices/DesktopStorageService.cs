using GameData;
using System;
using System.Text.Json;
using UnityEngine;
using LocalizationGame;

namespace StorageService
{
    public class DesktopStorageService : GameStorageServiceBase
    {
        private JsonFileStorage _jsonFileStorage = new JsonFileStorage();

        public override void LoadLevelsData(Action<StoredLevelData> callback)
        {
            _jsonFileStorage.Load(LevelKey, json =>
            {
                var data = json != null ? JsonSerializer.Deserialize<StoredLevelData>(json, JsonSettings.Options) : null;
                callback.Invoke(data);
            });
        }

        public override void LoadMarathonScope(Action<int> callback)
        {
            _jsonFileStorage.Load(MarathonKey, json =>
            {
                var data = json != null ? JsonSerializer.Deserialize<int>(json, JsonSettings.Options) : 0;
                callback.Invoke(data);
            });
        }

        public override void LoadGameSettings(Action<PlayerGameSettingsData> callback)
        {
            PlayerGameSettingsData data = new();
            data.MasterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
            data.BackgroundVolume = PlayerPrefs.GetFloat("BackgroundVolume", 1f);
            data.SFXVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
            data.UIVolume = PlayerPrefs.GetFloat("UIVolume", 1f);
            data.Language = (LanguagesEnum)PlayerPrefs.GetFloat("Language", 0f);

            callback.Invoke(data);
        }

        public override void SaveLevelsData(StoredLevelData dataAction, Action<bool> callback = null)
        {
            _jsonFileStorage.Save(LevelKey, dataAction, callback);
        }

        public override void SaveMarathonScope(int scope, Action<bool> callback = null)
        {
            _jsonFileStorage.Save(MarathonKey, scope, callback);
        }

        public override void SaveGameSettings(PlayerGameSettingsData data, Action<bool> callback = null)
        {
            PlayerPrefs.SetFloat("MasterVolume", data.MasterVolume);
            PlayerPrefs.SetFloat("BackgroundVolume", data.BackgroundVolume);
            PlayerPrefs.SetFloat("SFXVolume", data.SFXVolume);
            PlayerPrefs.SetFloat("UIVolume", data.UIVolume);
            PlayerPrefs.SetFloat("Language", (int)data.Language);
        }
    }
}
