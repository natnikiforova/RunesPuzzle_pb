using System.Collections.Generic;
using StorageService;
using GameData;
using Utility;
using UnityEngine;

namespace GameLogics
{
    public class LevelsData : IGameModeData
    {
        private readonly IGameStorage _storageService;
        private GlobalEvents _events;
        public readonly LevelsListSO LevelsConfig;

        private List<LevelState> _levelStates;

        public IReadOnlyList<LevelState> LevelStates => _levelStates;

        public LevelsData(IGameStorage storage, LevelsListSO levelsConfig, GlobalEvents events) 
        {
            _storageService = storage;
            _events = events;
            LevelsConfig = levelsConfig;
            _levelStates = new List<LevelState>(LevelsConfig.Levels.Count);
            Load();
        }

        public void Load()
        {
            _storageService.LoadLevelsData(data =>
            {
                if (data == null)
                {
                    data = new StoredLevelData(LevelsConfig.Levels.Count);
                    _storageService.SaveLevelsData(data);
                }

                _levelStates = data.LevelStates;
                CheckAndAddNewLevels();
                _events.GameModeDataLoaded();
            });
        }

        public void Save() 
        {
            var saveData = new StoredLevelData(_levelStates);
            _storageService.SaveLevelsData(saveData);
        }

        private void CheckAndAddNewLevels()
        {
            var currentLevelsCount = _levelStates.Count;
            var configLevelsCount = LevelsConfig.Levels.Count;
            if (currentLevelsCount < configLevelsCount)
            {
                for (int i = currentLevelsCount; i < LevelsConfig.Levels.Count; ++i)
                {
                    _levelStates.Add(new LevelState(i));
                }
                if (_levelStates[currentLevelsCount - 1].HasStarComplet)
                    _levelStates[currentLevelsCount].IsAvailable = true;

                Save();
            }
        }
    }
}
