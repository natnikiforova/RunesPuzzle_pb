using GameData;
using GameLogics;
using UIGame;
using UnityEngine;
using Zenject;

public class LevelModeInstaller : MonoInstaller
{
    [SerializeField]
    private GameObject _uihudPrefab;

    [SerializeField]
    private LevelsListSO _config;

    public override void InstallBindings()
    {
        Container.Bind<UIHUD>()
            .FromComponentInNewPrefab(_uihudPrefab)
            .AsSingle()
            .NonLazy();

        Container.Bind<LevelsListSO>().FromInstance(_config).AsSingle();
        Container.BindInterfacesAndSelfTo<GameplayFlow<LevelRound>>().FromSubContainerResolve().ByMethod(InstallLevelMode).AsSingle();
        //Container.Bind<IGameFlow>().To<GameFlow<LevelRound>>().FromResolve();
    }

    private void InstallLevelMode(DiContainer subContainer)
    {
        subContainer.Bind<LevelRoundBuilder>().AsSingle();

        subContainer.Bind<LevelRound>().FromNew().AsSingle();
        subContainer.Bind<LevelsData>().AsSingle();
        subContainer.Bind<GameplayFlow<LevelRound>>().To<LevelGameFlow>().FromNew().AsSingle();
    }
}

