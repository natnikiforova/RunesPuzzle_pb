using GameLogics;
using SceneLoading;
using System;
using System.Collections.Generic;
using UnityEngine;
using Utility;
using Zenject;

namespace UI
{
    public class UIMainHandler : MonoBehaviour, IUIHandler
    {
        [SerializeField]
        private AntiClickPanel _antiClickPanel;

        [SerializeField]
        private UIMenuWindow _pauseWindow;

        [SerializeField]
        private UISettingsMenu _settingsWindow;

        private IWindow _startWindow;
        private IWindow _endWindow;

        private Stack<IWindow> _chainOpenedWindow = new();

        private GlobalEvents _globalEvents;
        private GameState _gameState;
        private SceneTransition _sceneTransition;

        [Inject]
        public void Construct(GlobalEvents globalEvents, GameState gameState, SceneTransition sceneTransition)
        {
            _globalEvents = globalEvents;
            _gameState = gameState;
            _sceneTransition = sceneTransition;
        }

        private void Awake()
        {
            _globalEvents.OnSceneLoaded += OnSceneLoaded;
            _antiClickPanel.gameObject.SetActive(true);
        }

        private void Start()
        {
            _globalEvents.OnPauseChanged += OnPauseChanged;

            _pauseWindow.SetActive(false);
            _settingsWindow.SetActive(false);
            _endWindow.SetActive(false);

#if UNITY_EDITOR
            if (_sceneTransition.LaunchedScene != SceneType.StartMenu)
                OnSceneLoaded();
#endif
        }

        private void OnSceneLoaded()
        {
            OpenWindow(_startWindow);
            _globalEvents.OnSceneLoaded -= OnSceneLoaded;  
        }

        private void OnDisable()
        {
            _globalEvents.OnPauseChanged -= OnPauseChanged;
        }

        public void SetStartWindow(IWindow startWindow) => _startWindow = startWindow;
        public void SetEndWindow(IWindow endWindow) => _endWindow = endWindow;

        public void OnStartGameClick(Action onAllWindowClosed)
        {
            CloseAllWindow(onAllWindowClosed);
        }

        public void OnMainMenuClick()
        {
            _sceneTransition.SwitchToScene(SceneType.StartMenu);
        }

        public void OnStartMenuClick()
        {
            //CloseAllWindow();
            OpenWindow(_startWindow);
        }

        public void OnMenuClick()
        {
            _pauseWindow.SetMode(false);
            OpenWindow(_pauseWindow);
        }

        public void OnPauseClick()
        {
            _gameState.SetPause(true);
        }

        public void OnOffPauseClick()
        {
            _gameState.SetPause(false);
        }

        public void OnSettingsClick()
        {
            OpenWindow(_settingsWindow);
        }

        public void OnReturnClick()
        {
            CloseWindow();
        }

        public void ShowEndGame()
        {
            OpenWindow(_endWindow);
        }

        private void OpenWindow(IWindow window)
        {
            if (_chainOpenedWindow.Count > 0)
                _chainOpenedWindow.Peek().Hide(ShowNewWindow);
            else
                ShowNewWindow();

            void ShowNewWindow()
            {
                float delay = _antiClickPanel.gameObject.activeSelf ? 0 : 0.2f;
                _antiClickPanel.Show();

                window.Show(delay);
                _chainOpenedWindow.Push(window);
            }
        }

        private void CloseWindow()
        {
            if (_chainOpenedWindow.Count > 0)
            {
                _chainOpenedWindow.Pop().Hide(()=>
                {
                    if (_chainOpenedWindow.Count > 0)
                        _chainOpenedWindow.Peek().Show();

                    if (_chainOpenedWindow.Count < 1)
                    {
                        _antiClickPanel.Hide();
                        //SetPause(false);
                    }
                });
            }
        }

        private void CloseAllWindow(Action callback = null)
        {
            if (_chainOpenedWindow.Count > 0)
                _chainOpenedWindow.Pop().Hide(Continue);
            else
                Continue();

            void Continue()
            {
                _chainOpenedWindow.Clear();
                _gameState.SetPause(false);
                callback?.Invoke();
                _antiClickPanel.Hide();
            }
        }

        private void OnPauseChanged(bool isPaused)
        {
            if(_gameState.InGameplay && !_gameState.IsShowingAdvt)
            {
                if (isPaused)
                {
                    _pauseWindow.SetMode(true);
                    OpenWindow(_pauseWindow);
                }
                else
                    CloseAllWindow();
            }
        }
    }
}
