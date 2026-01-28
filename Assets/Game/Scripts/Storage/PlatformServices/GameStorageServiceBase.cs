using GameData;
using System;
using Zenject;

namespace StorageService
{
    public abstract class GameStorageServiceBase : IGameStorage
    {
        public static readonly string LevelKey = "LevelData";
        public static readonly string MarathonKey = "MarathonRecord";
        public static readonly string GameSettingsKey = "GameSettingsData";

        public abstract void LoadLevelsData(Action<StoredLevelData> callback);
        public abstract void LoadMarathonScope(Action<int> callback);
        public abstract void LoadGameSettings(Action<PlayerGameSettingsData> callback);

        public abstract void SaveLevelsData(StoredLevelData data, Action<bool> callback = null);
        public abstract void SaveMarathonScope(int scope, Action<bool> callback = null);
        public abstract void SaveGameSettings(PlayerGameSettingsData data, Action<bool> callback = null);
    }
}
