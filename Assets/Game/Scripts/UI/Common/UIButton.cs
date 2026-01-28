using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;
using Audio;
using Animations;

public class UIButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    protected SoundUI _audio;
    protected Button _button;
    private IReversibleAnimation _animation;

    [Inject]
    public void Construct(SoundUI soundUI)
    {
        _audio = soundUI;
    }

    protected virtual void OnEnable()
    {
        _button ??= GetComponent<Button>();
        _animation ??= GetComponent<IReversibleAnimation>();

        _button.onClick.AddListener(OnClick);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnClick);
    }

    private void OnClick()
    {
        _audio?.OnButtonClick();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _animation?.PlayForward();
        _audio?.OnButtonHover();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _animation?.PlayBackward();
    }
}
