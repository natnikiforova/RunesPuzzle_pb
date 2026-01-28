using GameData;
using System;

namespace StorageService
{
    public interface IGameStorage
    {
        public void SaveLevelsData(StoredLevelData data, Action<bool> callback = null);
        public void SaveMarathonScope(int scope, Action<bool> callback = null);
        public void SaveGameSettings(PlayerGameSettingsData data, Action<bool> callback = null);

        public void LoadLevelsData(Action<StoredLevelData> callback);
        public void LoadMarathonScope(Action<int> callback);
        public void LoadGameSettings(Action<PlayerGameSettingsData> callback);
    }
}
