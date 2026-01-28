using System;
using UnityEngine;
using Animations;
using Audio;
using Zenject;

namespace UI
{
    public class UIWindow : MonoBehaviour, IWindow
    {
        private SoundUI _audio;
        private IShowHideAnimation _animation;
        protected IUIHandler _handler;

        [Inject]
        public void Construct(SoundUI audio)
        {
            _audio = audio;
        }

        protected virtual void Awake()
        {
            gameObject.SetActive(false);
            _animation = GetComponent<IShowHideAnimation>();
        }

        protected virtual void Start()
        {
            _handler = GetComponentInParent<IUIHandler>();
        }

        public virtual void Show(float delay = 0, Action onShown = null)
        {
            gameObject.SetActive(true);
            _audio?.OnWindowShow();

            if (_animation != null)
                _animation.Show(delay, () => onShown?.Invoke());
            else
                onShown?.Invoke();
        }

        public virtual void Hide(Action onHidden = null)
        {
            if (_animation != null)
            {
                _audio?.OnWindowHide();
                _animation.Hide(() =>
                {
                    gameObject.SetActive(false);
                    onHidden?.Invoke();
                });
            }
            else
            {
                gameObject.SetActive(false);
                onHidden?.Invoke();
            }
        }

        public void SetActive(bool active) => gameObject.SetActive(active);
    }
}
