using UnityEngine;
using Zenject;
using Audio;
using GameData;
using SceneLoading;
using Utility;
using StorageService;
using LocalizationGame;
using AnalyticsService;

#if YANDEX_BUILD
using Game.Yandex;
#endif

public class ProjectInstaller : MonoInstaller
{
    [SerializeField]
    private SoundSettings _soundSettingsPrefab;

    [SerializeField]
    private SceneTransition _sceneTransition;

#if YANDEX_BUILD
    [SerializeField]
    private YandexBridge _yandexBridge;
#endif

    public override void InstallBindings()
    {
        Container.Bind<GlobalEvents>().FromNew().AsSingle().NonLazy();
        Container.Bind<PlayerGameSettings>().FromNew().AsSingle().NonLazy();
        Container.Bind<SoundSettings>().FromComponentInNewPrefab(_soundSettingsPrefab).AsSingle().NonLazy();
        Container.Bind<SceneTransition>().FromInstance(_sceneTransition).NonLazy();
        Container.Bind<LanguageTranslator>().FromNew().AsSingle().NonLazy();

        Container.Bind<SoundUI>().FromResolveGetter<SoundSettings>(x => x.GetComponentInChildren<SoundUI>()).AsSingle();
        Container.Bind<SoundSFX>().FromResolveGetter<SoundSettings>(x => x.GetComponentInChildren<SoundSFX>()).AsSingle();

#if YANDEX_BUILD
        Container.Bind<YandexBridge>().FromInstance(_yandexBridge).AsSingle();
        Container.Bind<YandexService>().AsSingle().WithArguments(_yandexBridge).NonLazy();
        Container.Bind<IGameStorage>().To<YandexStorageService>().AsSingle().WithArguments(_yandexBridge);
        Container.BindInterfacesAndSelfTo<GameAnalyticsService>().AsSingle().NonLazy();
#else
        Container.Bind<IGameStorage>().To<DesktopStorageService>().AsSingle();
#endif
    }
}

