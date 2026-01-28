using UnityEngine;
using DG.Tweening;
using System;

namespace Animations.Tweens
{
    [Serializable]
    public class SlideTween : IDisposable
    {
        [SerializeField]
        private Direction _slideFrom;
        [SerializeField] 
        private Direction _slideTo;

        [SerializeField]
        private float _duration = 1f;
        [SerializeField]
        private float _period = 1f;
        [SerializeField]
        private float _amplitude = 0.8f;

        [SerializeField]
        private Ease _easeSlideIn = Ease.OutElastic;
        [SerializeField]
        private Ease _easeSlideOut = Ease.InQuint;

        private Tween _tween;
        private RectTransform _rectTransform;

        public void Initialize(RectTransform rectTransform)
        {
            _rectTransform = rectTransform;
        }

        public void SlideIn(float delay, Action callback)
        {
            if (!ValidateDependencies())
            {
                callback?.Invoke();
                return;
            }

            Dispose();
            _rectTransform.anchoredPosition = DirectionToVector(_slideFrom);

            _tween = _rectTransform.DOAnchorPos(new Vector3(0f, 0f, 0f), _duration)
                                        .SetDelay(delay)
                                        .SetEase(_easeSlideIn, _period, _amplitude)
                                        .OnComplete(() => callback?.Invoke())
                                        .SetUpdate(true)
                                        .Play();
        }

        public void SlideOut(Action callback)
        {
            if (!ValidateDependencies())
            {
                callback?.Invoke();
                return;
            }

            Dispose();
            _tween = _rectTransform.DOAnchorPos(DirectionToVector(_slideTo), _duration)
                                .SetEase(_easeSlideOut)
                                .OnComplete(() => callback?.Invoke())
                                .SetUpdate(true)
                                .Play();
        }

        private bool ValidateDependencies()
        {
            if (_rectTransform == null)
            {
                Debug.LogError($"{nameof(SlideTween)} is not initialized. Maybe Initialize() was not called");
                return false;
            }
            return true;
        }

        public void Dispose()
        {
            if (_tween != null && _tween.IsActive())
                _tween.Kill();
        }

        private Vector2 DirectionToVector(Direction direction)
        {
            return direction switch
            {
                Direction.Top => new Vector2(0f, Screen.height),
                Direction.Bottom => new Vector2(0f, -Screen.height),
                Direction.Left => new Vector2(-Screen.width, 0f),
                Direction.Right => new Vector2(Screen.width, 0f),
                _ => (Vector2)Vector3.zero,
            };
        }
    }
}
