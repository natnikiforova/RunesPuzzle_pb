using GameData;
using System;
using System.Text.Json;
using UnityEngine;

namespace StorageService
{
    public class YandexStorageService : GameStorageServiceBase
    {
        private YandexBridge _yandexBridge;

        public YandexStorageService(YandexBridge yandexBridge)
        {
            _yandexBridge = yandexBridge;
        }

        public override void LoadLevelsData(Action<StoredLevelData> callback)
        {
            _yandexBridge.Load(LevelKey, json =>
            {
                var data = string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<StoredLevelData>(json, JsonSettings.Options);
                callback?.Invoke(data);
            });
        }

        public override void LoadMarathonScope(Action<int> callback)
        {
            _yandexBridge.LoadStats(MarathonKey, json =>
            {
                var data = string.IsNullOrEmpty(json) ? 0 : JsonSerializer.Deserialize<int>(json, JsonSettings.Options);
                callback?.Invoke(data);
            });
        }

        public override void LoadGameSettings(Action<PlayerGameSettingsData> callback)
        {
            _yandexBridge.Load(GameSettingsKey, json =>
            {
                var data = string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<PlayerGameSettingsData>(json, JsonSettings.Options);
                callback?.Invoke(data);
            });
        }

        public override void SaveLevelsData(StoredLevelData data, Action<bool> callback = null)
        {
            _yandexBridge.Save(LevelKey, data, callback);
        }

        public override void SaveMarathonScope(int score, Action<bool> callback = null)
        {
            _yandexBridge.SaveStats(MarathonKey, score, callback);
            _yandexBridge.SetLeaderboardScore(score);
        }

        public override void SaveGameSettings(PlayerGameSettingsData data, Action<bool> callback = null)
        {
            _yandexBridge.Save(GameSettingsKey, data, callback);
        }

        public void TransferProgressFromLocalToCloud()
        {
            _yandexBridge.TransferDataToCloud(LevelKey);
            _yandexBridge.TransferStatsDataToCloud(MarathonKey);
        }
    }
}
