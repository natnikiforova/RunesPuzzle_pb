using UnityEngine;
using System;
using Animations.Tweens;

namespace Animations
{
    public class SlideAnimation : MonoBehaviour, IShowHideAnimation
    {
        [SerializeField]
        private SlideTween _slideTween;

        private bool _isInitialized = false;

        public void Show(float delay = 0, Action onShown = null)
        {
            if (!_isInitialized)
                Initialize();
            _slideTween.SlideIn(delay, () => onShown?.Invoke());
        }

        public void Hide(Action onHidden = null)
        {
            _slideTween.SlideOut(() => onHidden?.Invoke());
        }

        private void Initialize()
        {
            var _rectTransform = GetComponent<RectTransform>();
            _slideTween.Initialize(_rectTransform);
        }
    }
}
