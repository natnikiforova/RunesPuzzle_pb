using GameLogics;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using TMPro;

namespace UI
{
    public class UIMenuWindow : UIWindow
    {
        [SerializeField]
        private Button _settingsMenuButton;
        [SerializeField]
        private Button _mainMenuButton;
        [SerializeField]
        private Button _exitRoundButton;
        [SerializeField]
        private Button _returnToGameButton;
        [SerializeField]
        private Button _backButton;
        [SerializeField]
        private Button _restartButton;

        private TextMeshProUGUI _exitButtonName;
        private string _exitLevelName = "К списку уровней";
        private string _exitMarathonName = "Покинуть марафон";

        private bool _isPauseMode = false;
        [Inject]
        private IGameFlow _gameFlow;

        private UIMainHandler _mainHandler;

        protected override void Start()
        {
            base.Start();
            _mainHandler = _handler as UIMainHandler;
        }

        private void OnEnable()
        {
            _settingsMenuButton.onClick.AddListener(OnSettingsClick);
            _mainMenuButton.onClick.AddListener(OnMainMenuClick);
            if (_isPauseMode)
            {
                _returnToGameButton.onClick.AddListener(OnReturnToGameClick);
                _exitRoundButton.onClick.AddListener(OnExitRoundButton);
                _restartButton.onClick.AddListener(OnRestartButton);
            }
            else
                _backButton.onClick.AddListener(OnBackClick);
        }

        private void OnDisable()
        {
            _settingsMenuButton.onClick.RemoveListener(OnSettingsClick);
            _mainMenuButton.onClick.RemoveListener(OnMainMenuClick);
            if (_isPauseMode)
            {
                _returnToGameButton.onClick.RemoveListener(OnReturnToGameClick);
                _exitRoundButton.onClick.RemoveListener(OnExitRoundButton);
                _restartButton.onClick.RemoveListener(OnRestartButton);
            }
            else
                _backButton.onClick.RemoveListener(OnBackClick);
        }

        public void SetMode(bool isPause)
        {
            _isPauseMode = isPause;

            _returnToGameButton.gameObject.SetActive(isPause);
            _exitRoundButton.gameObject.SetActive(isPause);
            _restartButton.gameObject.SetActive(isPause);
            _backButton.gameObject.SetActive(!isPause);

            if (_exitButtonName == null)
                _exitButtonName = _exitRoundButton.GetComponentInChildren<TextMeshProUGUI>();

            _exitButtonName.text = _gameFlow is LevelGameFlow ? _exitLevelName : _exitMarathonName;
        }

        private void OnSettingsClick() => _mainHandler.OnSettingsClick();

        private void OnMainMenuClick() => _mainHandler.OnMainMenuClick();

        private void OnReturnToGameClick() => _mainHandler.OnOffPauseClick();

        private void OnBackClick() => _mainHandler.OnReturnClick();

        private void OnExitRoundButton()
        {
            _gameFlow.Leave();
            _mainHandler.OnStartMenuClick();
        }

        private void OnRestartButton()
        {
            _mainHandler.OnStartGameClick(() => _gameFlow.Restart());
        }
    }
}
