using GameLogics;
using System.Collections.Generic;
using UnityEngine;
using Utility;
using Zenject;
using UIGame;

public class GameInstaller : MonoInstaller
{
    [SerializeField]
    private GameObject _gameplayPrefab;

    [SerializeField]
    private GameObject _nodePrefab;

    [SerializeField]
    private GameObject _ropePrefab;

    public override void InstallBindings()
    {
        Container.BindFactory<Transform, UINode, UINode.Factory>().FromComponentInNewPrefab(_nodePrefab);
        Container.BindFactory<Transform, UIRope, UIRope.Factory>().FromComponentInNewPrefab(_ropePrefab);

        Container.Bind<UIRound>()
            .FromComponentInNewPrefab(_gameplayPrefab)
            .AsSingle()
            .NonLazy();

        Container.Bind<GameTimer>().FromResolveGetter<UIHUD>(uiHUD => uiHUD.GetComponentInChildren<GameTimer>()).AsSingle();

        Container.Bind<NodeConnectionGenerator>().FromNew().AsSingle();
        Container.Bind<RandomNodePosition>().AsSingle();

        Container.BindFactory<Edge, List<Rope>, Rope, Rope.Factory>();
        Container.BindFactory<Vector2, Node, Node.Factory>();

        Container.BindInterfacesAndSelfTo<GameState>().AsSingle();
    }
}
