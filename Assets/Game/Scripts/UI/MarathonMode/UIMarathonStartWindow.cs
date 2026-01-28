using GameLogics;
using Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UI
{
    public class UIMarathonStartWindow : UIWindow
    {
        [SerializeField]
        private Button _startButton;

        [SerializeField]
        private Button _menuButton;

        [SerializeField]
        private TextMeshProUGUI _recordText;

        private LazyInject<GameplayFlow<MarathonRound>> _gameFlowLazy;
        private MarathonGameFlow _gameFlow;
        private UIMainHandler _mainHandler;

        [Inject]
        public void Construct(LazyInject<GameplayFlow<MarathonRound>> gameFlow)
        {
            _gameFlowLazy = gameFlow;
        }

        protected override void Start()
        {
            base.Start();
            _mainHandler = _handler as UIMainHandler;
        }

        private void OnEnable()
        {
            _handler ??= GetComponentInParent<UIMainHandler>();
            _gameFlow ??= _gameFlowLazy.Value as MarathonGameFlow;

            _startButton.onClick.AddListener(OnStartClick);
            _menuButton.onClick.AddListener(OnMenuClick);

            _recordText.text = _gameFlow.Record.ToString();
        }

        private void OnDisable()
        {
            _startButton.onClick.RemoveListener(OnStartClick);
            _menuButton.onClick.RemoveListener(OnMenuClick);
        }

        private void OnStartClick()
        {
            _mainHandler.OnStartGameClick(() => _gameFlow.StartMarathon());
        }

        private void OnMenuClick()
        {
            _mainHandler.OnMenuClick();
        }
    }
}
