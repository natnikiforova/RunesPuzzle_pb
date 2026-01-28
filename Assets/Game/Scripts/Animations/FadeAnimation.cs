using System;
using UnityEngine;
using Animations.Tweens;

namespace Animations
{
    [RequireComponent(typeof(CanvasGroup))]
    public class FadeAnimation : MonoBehaviour, IShowHideAnimation
    {
        [SerializeField]
        private FadeTween _fadeTween;

        private void Awake()
        {
            var canvasGroup = GetComponent<CanvasGroup>();
            _fadeTween.Initialize(canvasGroup);
        }

        public void Show(float delay = 0, Action onShown = null)
        {
            _fadeTween.FadeIn(delay, () => onShown?.Invoke());
        }

        public void Hide(Action onHidden = null)
        {
            _fadeTween.FadeOut(() => onHidden?.Invoke());
        }
    }
}
