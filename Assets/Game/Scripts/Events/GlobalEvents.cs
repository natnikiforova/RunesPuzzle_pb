using System;
using UnityEngine;

namespace Utility
{
    public class GlobalEvents
    {
        public event Action OnSceneLoaded;
        public event Action OnGameModeDataLoaded;
        public event Action OnGameSceneReady;
        public event Action OnFirstInteraction;

        public event Action<int> OnNodeMoved;

        public event Action OnLostFocus;
        public event Action OnGetFocus;

        public event Action OnShowAdvt;
        public event Action OnEndAdvt;

        public event Action OnGameplayStart;
        public event Action OnGameplayStop;
        public event Action<bool> OnPauseChanged;

        public bool IsGameModeDataReady { get; private set; } = false;
        public bool IsGameReady { get; private set; } = false;

        public bool IsAdvtShow { get; private set; } = false;

        public void SendNodeMoved(int deltaCross) => OnNodeMoved?.Invoke(deltaCross);

        public void LostFocus() => OnLostFocus?.Invoke();
        public void GetFocus() => OnGetFocus?.Invoke();
        public void FirstInteraction() => OnFirstInteraction?.Invoke();

        public void ShowAdvt()
        {
            IsAdvtShow = true;
            OnShowAdvt?.Invoke();
        }

        public void EndAdvt()
        {
            IsAdvtShow = false;
            OnEndAdvt?.Invoke();
        }

        public void PauseChanged(bool isPaused) => OnPauseChanged?.Invoke(isPaused);

        public void GameplayStart() 
        {
            OnGameplayStart?.Invoke(); 
        }
        public void GameplayStop()
        {
            OnGameplayStop?.Invoke();
        }

        public void GameModeDataLoaded()
        {
            IsGameModeDataReady = true;
            OnGameModeDataLoaded?.Invoke();
        }

        public void SceneLoaded()
        {
            IsGameReady = true;
            OnSceneLoaded?.Invoke();
        }

        public void ResetGameScene()
        {
            IsGameModeDataReady = false;
        }
    }
}
