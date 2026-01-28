using GameLogics;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Zenject;
using System;
using Coffee.UIExtensions;
using Audio;
using LocalizationGame;

namespace UI
{
    public class UIMararthonEndWindow : UIWindow
    {
        [SerializeField]
        private TextMeshProUGUI _recordText;
        [SerializeField]
        private TextMeshProUGUI _resultText;
        [SerializeField]
        private LocalizedText _messageText;
        [SerializeField]
        private Button _mainMenuButton;
        [SerializeField]
        private Button _replayButton;

        private UIParticle _uiParticle;
        private SoundUI _audioUI;

        private LazyInject<GameplayFlow<MarathonRound>> _gameFlowLazy;
        private MarathonGameFlow _gameFlow;
        private UIMainHandler _mainHandler;

        private string _isRecordMessageKey = "marathon_completed";
        private string _noRecordMessageKey = "marathon_lose";
        private string _emptyTextKey = "empty_text";

        [Inject]
        public void Construct(LazyInject<GameplayFlow<MarathonRound>> gameFlow, SoundUI soundUI)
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
            _mainMenuButton.onClick.AddListener(OnMainMenuClick);
            _replayButton.onClick.AddListener(OnReplayClick);
        }

        private void OnDisable()
        {
            _mainMenuButton.onClick.RemoveListener(OnMainMenuClick);
            _replayButton.onClick.RemoveListener(OnReplayClick);
        }

        private void OnMainMenuClick()
        {
            _mainHandler.OnMainMenuClick();
        }

        private void OnReplayClick()
        {
            _mainHandler.OnStartMenuClick();
        }

        private void SetUIValue()
        {
            _gameFlow ??= _gameFlowLazy.Value as MarathonGameFlow;

            _recordText.text = $"{_gameFlow.Record}";
            _resultText.text = $"{_gameFlow.CurrentScore}";
            _messageText.SetKey(_gameFlow.HasRecord ? _isRecordMessageKey : _noRecordMessageKey);
        }

        public override void Show(float delay = 0, Action onShown = null)
        {
            SetUIValue();
            base.Show(delay, onShown);
            if (_gameFlow.HasRecord)
            {
                _uiParticle.Play();
                _audioUI.OnWinRound();
            }
        }

        public override void Hide(Action onHidden = null)
        {
            base.Hide(onHidden);
            _messageText.SetKey(_emptyTextKey);
        }
    }
}
