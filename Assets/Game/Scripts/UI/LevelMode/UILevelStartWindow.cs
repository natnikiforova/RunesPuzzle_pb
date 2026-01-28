using GameLogics;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using System.Collections.Generic;

namespace UI
{
    public class UILevelStartWindow : UIWindow
    {
        [SerializeField]
        private Button _menuButton;

        [SerializeField]
        private GameObject _levelButtonPrefab;
        private List<UILevelSelectButton> _levelButtons = new();

        private LazyInject<GameplayFlow<LevelRound>> _gameFlowLazy;
        private LevelGameFlow _gameFlow;
        private UIMainHandler _mainHandler;

        private bool _isButtonsInitialized = false;

        [Inject]
        public void Construct(LazyInject<GameplayFlow<LevelRound>> gameFlow)
        {
            _gameFlowLazy = gameFlow;
        }

        protected override void Start()
        {
            base.Start();
            _mainHandler = _handler as UIMainHandler;
            CreateLevelButtons();
        }

        private void OnEnable()
        {
            _gameFlow ??= _gameFlowLazy.Value as LevelGameFlow;
            _handler ??= GetComponentInParent<UIMainHandler>();

            _menuButton.onClick.AddListener(OnMenuClick);
            if (_isButtonsInitialized)
                RefreshLevelButtons();
        }

        private void OnDisable()
        {
            _menuButton.onClick.RemoveListener(OnMenuClick);
        }

        private void CreateLevelButtons()
        {
            var levelStates = _gameFlow.LevelStates;
            for (int i = 0; i < levelStates.Count; ++i)
            {
                var grid = GetComponentInChildren<GridLayoutGroup>().transform;
                var button = Instantiate(_levelButtonPrefab, grid).GetComponent<UILevelSelectButton>();

                button.Initialize(this, i);
                button.Refresh(levelStates[i]);

                _levelButtons.Add(button);
            }

            _isButtonsInitialized = true;
        }

        private void RefreshLevelButtons()
        {
            var levelStates = _gameFlow.LevelStates;
            var count = Mathf.Min(_levelButtons.Count, levelStates.Count);
            for (int i = 0; i < count; ++i)
            {
                _levelButtons[i].Refresh(levelStates[i]);
            }
        }

        private void OnMenuClick()
        {
            _mainHandler.OnMenuClick();
        }

        public void OnLevelClick(int levelNumber)
        {
            _mainHandler.OnStartGameClick(() => _gameFlow.SelectLevel(levelNumber));
        }
    }
}
