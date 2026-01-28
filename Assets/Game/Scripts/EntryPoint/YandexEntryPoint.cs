#if YANDEX_BUILD

using Game.Yandex;
using ModalWindow;
using SceneLoading;
using UnityEngine;
using Zenject;
using GameData;

public class YandexEntryPoint : MonoBehaviour
{
    [SerializeField]
    private UIModalWindow _offerLogInDialog;

    private YandexService _yandex;
    private PlayerGameSettings _settings;
    private SceneTransition _sceneTransition;

    [Inject]
    public void Construct(YandexService yandex, PlayerGameSettings settings, SceneTransition sceneTransition)
    {
        _yandex = yandex;
        _settings = settings;
        _sceneTransition = sceneTransition;
    }

    private void Start()
    {
        if (_yandex.IsYsdkReady == false)
            _yandex.OnYsdkReady += OnYsdkReady;
        else
            OnYsdkReady();
    }

    private void OnYsdkReady()
    {
        if (!_yandex.IsPlayerAuthorized)
        {
            _settings.OnReady += ShowAuthorizationDialog;
            _settings.SetDefault();
            //_offerLogInDialog.Show(OnConfirmAuthorization, StartGame);
        }
        else
            StartGame();
    }

    private void ShowAuthorizationDialog()
    {
        _settings.OnReady -= ShowAuthorizationDialog;
        _offerLogInDialog.Show(OnConfirmAuthorization, StartGame);
        _yandex.ReportGameReady();
    }
    private void OnConfirmAuthorization()
    {
        _yandex.OnAuthorizePlayer += OnAuthorized;
        _yandex.TryAuthorizePlayer();
    }

    private void OnAuthorized()
    {
        StartGame();
        _yandex.OnAuthorizePlayer -= OnAuthorized;
    }

    private void StartGame()
    {
        _settings.OnLoaded += OnSettingsLoaded;
        _settings.Load();
    }

    private void OnSettingsLoaded()
    {
        _settings.OnLoaded -= OnSettingsLoaded;
        _sceneTransition.SwitchToScene(SceneType.StartMenu);
    }
}
#endif