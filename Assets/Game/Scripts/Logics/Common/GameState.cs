using System;
using UnityEngine;
using Utility;
using Zenject;

namespace GameLogics
{
    public class GameState : IInitializable, IDisposable
    {
        public bool InGameplay { get; private set; } = false;
        public bool IsPause { get; private set; } = false;
        public bool IsShowingAdvt { get; private set; } = false;

        private GlobalEvents _events;

        public GameState(GlobalEvents events)
        {
            _events = events;
        }

        public void Initialize()
        {
            _events.OnShowAdvt += OnShowAdvt;
            _events.OnGameplayStart += OnGameplayStart;
            _events.OnLostFocus += OnLostFocus;
        }

        public void Dispose()
        {
            _events.OnShowAdvt -= OnShowAdvt;
            _events.OnEndAdvt -= OnEndAdvt;

            _events.OnLostFocus -= OnLostFocus;
            _events.OnGetFocus -= OnGetFocus;

            _events.OnGameplayStart -= OnGameplayStart;
            _events.OnGameplayStop -= OnGameplayStop;
        }

        private void OnShowAdvt()
        {
            IsShowingAdvt = true;
            _events.OnEndAdvt -= OnEndAdvt;
            _events.OnEndAdvt += OnEndAdvt;
            if(InGameplay)
                SetPause(true);
        }

        private void OnEndAdvt()
        {
            IsShowingAdvt = false;
            if (InGameplay)
                SetPause(false);
        }

        private void OnLostFocus()
        {
            _events.OnLostFocus -= OnLostFocus;
            _events.OnGetFocus -= OnGetFocus;
            _events.OnGetFocus += OnGetFocus;
            if (IsShowingAdvt)
                return;

            if (InGameplay)
            {
                SetPause(true);
            }
        }

        private void OnGetFocus()
        {
            _events.OnGetFocus -= OnGetFocus;
            _events.OnLostFocus -= OnLostFocus;
            _events.OnLostFocus += OnLostFocus;
        }

        private void OnGameplayStart()
        {
            InGameplay = true;
            _events.OnGameplayStart -= OnGameplayStart;
            _events.OnGameplayStop += OnGameplayStop;
        }

        private void OnGameplayStop()
        {
            ResetPause();
            InGameplay = false;
            _events.OnGameplayStart += OnGameplayStart;
            _events.OnGameplayStop -= OnGameplayStop;
        }

        public void SetPause(bool isPaused)
        {
            if (InGameplay && isPaused != IsPause)
            {
                Time.timeScale = isPaused ? 0 : 1;

                IsPause = isPaused;
                _events.PauseChanged(isPaused);
            }
        }

        private void ResetPause()
        {
            Time.timeScale = 1;
            IsPause = false;
        }
    }
}
