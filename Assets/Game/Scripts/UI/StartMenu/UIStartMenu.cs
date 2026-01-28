using UnityEngine;
using UnityEngine.UI;
using Zenject;
using SceneLoading;

#if YANDEX_BUILD
using Game.Yandex;
using ModalWindow;
#endif

namespace UI
{
    public class UIStartMenu : MonoBehaviour, IUIHandler
    {
        [SerializeField]
        private AntiClickPanel _antiClickPanel;

        [SerializeField]
        private Button _levelModeButton;
        [SerializeField]
        private Button _marathonModeButton;
        [SerializeField]
        private Button _settingsButton;
        [SerializeField]
        private UISettingsMenu _settingsMenuPrefab;
        [SerializeField]
        private Button _loginButton;

        [Inject]
        DiContainer _container;

        private UISettingsMenu _settingsMenu;
        private SceneTransition _sceneTransition;

#if YANDEX_BUILD
        [Inject]
        private YandexService _yandexService;
        [SerializeField]
        private GameObject _choiceProgressDialogPrefab;
        [SerializeField]
        private GameObject _offerToLoginDialogPrefab;
#endif

        [Inject]
        public void Construct(SceneTransition sceneTransition)
        {
            _sceneTransition = sceneTransition;
        }

        private void Start()
        {
            _levelModeButton.onClick.AddListener(OnLevelModeClick);
            _marathonModeButton.onClick.AddListener(OnMarathonModeClick);
            _settingsButton.onClick.AddListener(OnSettingsClick);

#if YANDEX_BUILD

            if(!_yandexService.IsPlayerAuthorized)
            {
                _loginButton.gameObject.SetActive(true);
                _loginButton.onClick.AddListener(OnLoginClick);
            }
#endif
        }

        private void OnLevelModeClick()
        {
            _sceneTransition.SwitchToScene(SceneType.LevelMode);
        }

        private void OnMarathonModeClick()
        {
            _sceneTransition.SwitchToScene(SceneType.MarathonMode);
        }

        private void OnSettingsClick()
        {
            _antiClickPanel.gameObject.SetActive(true);

            if (_settingsMenu == null)
                _settingsMenu = _container.InstantiatePrefab(_settingsMenuPrefab, transform).GetComponent<UISettingsMenu>();
            _settingsMenu.Show();
        }

        public void OnReturnClick()
        {
            _settingsMenu.Hide(() => _antiClickPanel.gameObject.SetActive(false));
        }

        private void OnDestroy()
        {
            _levelModeButton.onClick.RemoveListener(OnLevelModeClick);
            _marathonModeButton.onClick.RemoveListener(OnMarathonModeClick);
            _settingsButton.onClick.RemoveListener(OnSettingsClick);

#if YANDEX_BUILD
            _loginButton.onClick.RemoveListener(OnLoginClick);
#endif
        }

#if YANDEX_BUILD
        private void OnLoginClick()
        {
            _antiClickPanel.gameObject.SetActive(true);
            UIModalWindow modalWindow = _container.InstantiatePrefab(_offerToLoginDialogPrefab, transform).GetComponent<UIModalWindow>();

            modalWindow.Show(
                    () =>
                    {
                        _yandexService.OnAuthorizePlayer += OnAuthorizePlayer;
                        _yandexService.TryAuthorizePlayer();
                        _antiClickPanel.gameObject.SetActive(false);
                    },
                    () => _antiClickPanel.gameObject.SetActive(false)
                );
        }

        private void OnAuthorizePlayer()
        {
            _yandexService.OnAuthorizePlayer -= OnAuthorizePlayer;
            if (_yandexService.IsPlayerAuthorized)
            {
                _loginButton.gameObject.SetActive(false);
                _loginButton.onClick.RemoveListener(OnLoginClick);

                _antiClickPanel.gameObject.SetActive(true);
                UIModalWindow modalWindow = _container.InstantiatePrefab(_choiceProgressDialogPrefab, transform).GetComponent<UIModalWindow>();
                modalWindow.Show(
                    () =>
                    { 
                        _yandexService.TransferProgress();
                        _antiClickPanel.gameObject.SetActive(false);
                    },
                    () => _antiClickPanel.gameObject.SetActive(false)
                );
            }
            else
                _antiClickPanel.gameObject.SetActive(false);
        }
#endif
    }
}