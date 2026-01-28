using GameLogics;
using UnityEngine;
using Zenject;
using GameData;
using UIGame;

public class MarathonInstaller : MonoInstaller
{
    [SerializeField]
    private GameObject _uihudPrefab;

    [SerializeField]
    private MarathonRoundDataSO _config;

    public override void InstallBindings()
    {
        Container.Bind<UIHUD>()
            .FromComponentInNewPrefab(_uihudPrefab)
            .AsSingle()
            .NonLazy();

        Container.Bind<MarathonRoundDataSO>().FromInstance(_config).AsSingle();
        Container.BindInterfacesAndSelfTo<GameplayFlow<MarathonRound>>().FromSubContainerResolve().ByMethod(InstallMarathonMode).AsSingle().NonLazy();
        //Container.Bind<IGameFlow>().To<GameFlow<MarathonRound>>().FromResolve();
    }

    private void InstallMarathonMode(DiContainer subContainer)
    {
        subContainer.Bind<MarathonRoundBuilder>().AsSingle();

        subContainer.Bind<MarathonRound>().FromNew().AsSingle();
        subContainer.Bind<GameplayFlow<MarathonRound>>().To<MarathonGameFlow>().FromNew().AsSingle();
    }
}
