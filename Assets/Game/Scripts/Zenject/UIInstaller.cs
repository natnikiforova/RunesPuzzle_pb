using UnityEngine;
using Zenject;
using UI;

public class UIInstaller : MonoInstaller
{
    [SerializeField] 
    private GameObject _uiPrefab;

    [SerializeField] 
    private GameObject _startWindowPrefab;

    [SerializeField]
    private GameObject _endWindowPrefab;

    public override void InstallBindings()
    {
        Container.Bind<UIMainHandler>()
            .FromComponentInNewPrefab(_uiPrefab)
            .AsSingle()
            .OnInstantiated<UIMainHandler>((context, uiHandlerInstance) =>
            {
                var canvas = uiHandlerInstance.GetComponentInChildren<Canvas>();
                var startWindow = Container.InstantiatePrefabForComponent<IWindow>(_startWindowPrefab, canvas.transform);
                var endWindow = Container.InstantiatePrefabForComponent<IWindow>(_endWindowPrefab, canvas.transform);
                uiHandlerInstance.SetStartWindow(startWindow);
                uiHandlerInstance.SetEndWindow(endWindow);
            });
    }
}