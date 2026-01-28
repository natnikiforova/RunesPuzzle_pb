using Animations.Tweens;
using System;
using UnityEngine;

namespace Animations
{
    [RequireComponent(typeof(CanvasGroup))]
    public class SlideFadeAnimation : MonoBehaviour, IShowHideAnimation
    {
        [SerializeField]
        private FadeTween _fadeTween;

        [SerializeField]
        private SlideTween _slideTween;

        private void Awake()
        {
            var canvasGroup = GetComponent<CanvasGroup>();
            var rectTransform = GetComponent<RectTransform>();

            _fadeTween.Initialize(canvasGroup);
            _slideTween.Initialize(rectTransform);
        }

        public void Hide(Action onHidden = null)
        {
            int completedTweens = 0;

            _fadeTween.FadeOut(OnComplete);
            _slideTween.SlideOut(OnComplete);

            void OnComplete()
            {
                completedTweens++;
                if (completedTweens == 2)
                    onHidden?.Invoke();
            }
        }

        public void Show(float delay = 0, Action onShown = null)
        {
            int completedTweens = 0;

            _fadeTween.FadeIn(delay, OnComplete);
            _slideTween.SlideIn(delay, OnComplete);

            void OnComplete()
            {
                completedTweens++;
                if (completedTweens == 2)
                    onShown?.Invoke();
            }
        }
    }
}
