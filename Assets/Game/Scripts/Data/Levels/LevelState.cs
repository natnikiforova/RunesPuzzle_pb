using System;
using System.Text.Json.Serialization;

namespace GameData
{
    [Serializable]
    public class LevelState
    {
        [JsonInclude]
        public readonly int Index;

        public bool IsAvailable { get; set; } = false;
        public bool HasStarComplet { get; set; } = false;
        public bool HasStarTime { get; set; } = false;
        public bool HasStarStep { get; set; } = false;

        public LevelState() { }

        [JsonConstructor]
        public LevelState(int index)
        {
            Index = index;
        }

        public bool Equal(LevelState state)
        {
            if(HasStarComplet != state.HasStarComplet) return false;
            if(HasStarTime!= state.HasStarTime) return false;
            if(HasStarStep!= state.HasStarStep) return false;

            return true;
        }

        public void Merge(LevelState state)
        {
            HasStarComplet = HasStarComplet || state.HasStarComplet;
            HasStarTime = HasStarTime || state.HasStarTime;
            HasStarStep = HasStarStep || state.HasStarStep;
        }

        public void CopyFrom(LevelState state)
        {
            HasStarComplet = state.HasStarComplet;
            HasStarTime = state.HasStarTime;
            HasStarStep = state.HasStarStep;
        }

        public LevelState Clone()
        {
            return new LevelState(Index)
            {
                IsAvailable = this.IsAvailable,
                HasStarComplet = this.HasStarComplet,
                HasStarTime = this.HasStarTime,
                HasStarStep = this.HasStarStep
            };
        }

        public bool IsAllCompleted()
        {
            return HasStarTime && HasStarStep;
        }
    }
}
