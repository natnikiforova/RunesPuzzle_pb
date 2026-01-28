
using GameData;

namespace AnalyticsService
{
    public interface IAnalyticsService
    {
        public void LogModeEnter(string modeName);
        public void LogModeExit();

        public void LogLevelStart(int levelNumber);
        public void LogLevelComplete(int levelNumber);
        public void LogLevelLeft(int levelNumber);
        public void LogLevelRestart(int levelNumber);

        void LogLevelStar(int levelNumber, LevelState levelState);

        public void LogMarathonStart();
        public void LogMarathonLeft(float score);
        public void LogMarathonEnd(float score);
        public void LogMarathonRestart(float score);
    }
}
