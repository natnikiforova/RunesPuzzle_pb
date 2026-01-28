using UnityEngine;
using UnityEngine.UI;
using TMPro;
using GameLogics;
using Zenject;
using System;
using Coffee.UIExtensions;
using Audio;
using LocalizationGame;

namespace UI
{
    public class UILevelEndWindow : UIWindow
    {
        [SerializeField]
        private Button _levelMenuButton;
        [SerializeField]
        private Button _replayButton;
        [SerializeField]
        private Button _nextLevelButton;
        [SerializeField]
        private TextMeshProUGUI _headerText;
        [SerializeField]
        private LocalizedText _messageText;
        [SerializeField]
        private UIStarsPanelEndLevel _stars;
        [SerializeField]
        private float _delaySpawnStars = 0.8f;

        private LazyInject<GameplayFlow<LevelRound>> _gameFlowLazy;
        private LevelGameFlow _gameFlow;
        private UIParticle _uiParticle;
        private SoundUI _audioUI;
        private UIMainHandler _mainHandler;

        private string _winMessageKey = "level_completed";
        private string _loseMessageKey = "level_lost";
        private string _emptyTextKey = "empty_text";

        [Inject]
        public void Construct(LazyInject<GameplayFlow<LevelRound>> gameFlow, SoundUI soundUI)
        {
            _gameFlowLazy = gameFlow;
            _uiParticle = GetComponentInChildren<UIParticle>();
            _audioUI = soundUI;
        }

        protected override void Start()
        {
            base.Start();
            _mainHandler = _handler as UIMainHandler;
        }

        private void OnEnable()
        {
            if (_gameFlow != null)
            {
                _levelMenuButton.onClick.AddListener(OnLevelMenuClick);
                _replayButton.onClick.AddListener(OnReplayClick);

                _nextLevelButton.gameObject.SetActive(_gameFlow.HasNextLevel());
                if (_nextLevelButton.gameObject.activeSelf)
                    _nextLevelButton.onClick.AddListener(OnNextLevelClick);
            }
        }

        private void OnDisable()
        {
            _levelMenuButton.onClick.RemoveListener(OnLevelMenuClick);
            _replayButton.onClick.RemoveListener(OnReplayClick);
            if (_nextLevelButton.gameObject.activeSelf)
                _nextLevelButton.onClick.RemoveListener(OnNextLevelClick);
        }

        private void OnLevelMenuClick()
        {
            _mainHandler.OnStartMenuClick();
        }

        private void OnReplayClick()
        {
            StartLevel(_gameFlow.CurrentLevel.Index);
        }

        private void OnNextLevelClick() 
        {
            StartLevel(_gameFlow.CurrentLevel.Index + 1);
        }

        private void StartLevel(int levelNumber)
        {
#if YANDEX_BUILD
            if (_gameFlow.IsAdvtNextRound)
            {
                _gameFlow.SelectLevel(levelNumber);
                _mainHandler.OnStartGameClick(null);
                return;
            }
#endif
            _mainHandler.OnStartGameClick(() => _gameFlow.SelectLevel(levelNumber));
        }

        private void SetUIValue()
        {
            _gameFlow ??= _gameFlowLazy.Value as LevelGameFlow;

            var levelState = _gameFlow.CurrentLevel;
            _headerText.text = $"{levelState.Index + 1}";
            _messageText.SetKey(levelState.IsAllCompleted() ? _winMessageKey : _loseMessageKey);
        }

        public override void Show(float delay = 0, Action onShown = null)
        {
            SetUIValue();
            //base.Show(0, () => _stars.ShowStars(_gameFlow.CurrentLevel));
            base.Show(delay, onShown);
            _stars.ShowStars(_gameFlow.CurrentLevel, delay + _delaySpawnStars);
            _uiParticle.Play();
            _audioUI.OnWinRound();
        }

        public override void Hide(Action onHidden = null)
        {
            base.Hide(onHidden);
            _stars.SetToStart();
            _messageText.SetKey(_emptyTextKey);
        }
    }
}
