#if UNITY_EDITOR

using GameData;
using SceneLoading;
using UnityEngine;
using Zenject;

public class DesktopEntryPoint : MonoBehaviour
{
    private PlayerGameSettings _settings;
    private SceneTransition _sceneTransition;

    [Inject]
    public void Construct(PlayerGameSettings settings, SceneTransition sceneTransition)
    {
        _settings = settings;
        _sceneTransition = sceneTransition;
    }

    private void Start()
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