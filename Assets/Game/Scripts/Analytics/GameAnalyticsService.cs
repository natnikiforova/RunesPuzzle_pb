using Zenject;
using GameAnalyticsSDK;
using UnityEngine;
using GameData;

namespace AnalyticsService
{
    public class GameAnalyticsService : IAnalyticsService, IInitializable
    {
        private float _modeStartTime;
        private string _currentMode;

        public void Initialize()
        {
            GameAnalytics.Initialize();
            Debug.Log("[Analytics] Initialized GameAnalytics");
        }    
        
        public void LogModeEnter(string modeName)
        {
            _modeStartTime = Time.realtimeSinceStartup;
            _currentMode = modeName;
            GameAnalytics.NewDesignEvent($"Mode:{modeName}:Enter");
        }

        public void LogModeExit()
        {
            float playTimeSeconds = Time.realtimeSinceStartup - _modeStartTime;
            GameAnalytics.NewDesignEvent($"Mode:{_currentMode}:Exit", playTimeSeconds);
        }

        public void LogLevelStart(int levelNumber)
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Start, "Level " + levelNumber);
        }

        public void LogLevelComplete(int levelNumber)
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Complete, "Level " + levelNumber);
            GameAnalytics.NewDesignEvent($"Level:{levelNumber}:Complete");
        }

        public void LogLevelLeft(int levelNumber)
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Fail, "Level " + levelNumber);
            GameAnalytics.NewDesignEvent($"Level:{levelNumber}:Left");
        }

        public void LogLevelRestart(int levelNumber)
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Fail, "Level " + levelNumber);
            GameAnalytics.NewDesignEvent($"Level:{levelNumber}:Restart");
        }

        public void LogLevelStar(int levelNumber, LevelState levelState)
        {
            GameAnalytics.NewDesignEvent($"Level:{levelNumber}:Star:Time:{(levelState.HasStarTime ? "Earned" : "Missed")}");
            GameAnalytics.NewDesignEvent($"Level:{levelNumber}:Star:Step:{(levelState.HasStarStep ? "Earned" : "Missed")}");
        }

        public void LogMarathonStart()
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Start, "Marathon");
        }

        public void LogMarathonEnd(float score)
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Complete, "Marathon", score.ToString());
            GameAnalytics.NewDesignEvent("Marathon_End_Score", score);
        }

        public void LogMarathonLeft(float score)
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Fail, "Marathon", score.ToString());
            GameAnalytics.NewDesignEvent("Marathon_Left_Score", score);
        }
        public void LogMarathonRestart(float score)
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Fail, "Marathon", score.ToString());
            GameAnalytics.NewDesignEvent("Marathon_Restart_Score", score);
        }

    }
}
