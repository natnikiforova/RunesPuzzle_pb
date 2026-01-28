using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GameData
{
    [Serializable]
    public class StoredLevelData
    {
        [JsonInclude]
        public List<LevelState> LevelStates;

        public StoredLevelData() 
        {
            LevelStates = new List<LevelState>();
        }

        public StoredLevelData(List<LevelState> levelStates)
        {
            LevelStates = levelStates;
        }

        public StoredLevelData(int levelsCount)
        {
            LevelStates = new(levelsCount);
            for (int i = 0; i < levelsCount; i++)
            {
                LevelStates.Add(new LevelState(i));
            }
            if(LevelStates.Count > 0) 
                LevelStates[0].IsAvailable = true;
        }
    }
}
