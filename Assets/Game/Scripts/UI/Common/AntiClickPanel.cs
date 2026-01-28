using System;
using UnityEngine;
using Animations;

namespace UI
{
    public class AntiClickPanel : MonoBehaviour
    {
        [SerializeField]
        private IShowHideAnimation _animation;

        private void Awake()
        {
            _animation = GetComponent<IShowHideAnimation>();
        }

        public virtual void Show(float delay = 0, Action onShown = null)
        {
            if(gameObject.activeSelf)
            {
                onShown?.Invoke();
                return;
            }

            gameObject.SetActive(true);
            if (_animation != null)
                _animation.Show(delay, () => onShown?.Invoke());
            else
                onShown?.Invoke();
        }

        public virtual void Hide(Action onHidden = null)
        {
            if (_animation != null)
            {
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
    }
}
