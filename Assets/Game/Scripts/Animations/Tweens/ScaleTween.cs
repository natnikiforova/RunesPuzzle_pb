using System;
using UnityEngine;
using DG.Tweening;

namespace Animations.Tweens
{
    [Serializable]
    public class ScaleTween : IDisposable
    {
        [SerializeField]
        private float _scaleFactor = 1.2f;
        [SerializeField]
        private float _durationIn = 0.2f;
        [SerializeField]
        private float _durationOut = 0.2f;
        [SerializeField]
        private Ease _easeScaleIn = Ease.OutBack;
        [SerializeField]
        private Ease _easeScaleOut = Ease.InOutBack;

        private Transform _transform;
        private Vector3 _originalScale;
        private Tween _tweenIn;
        private Tween _tweenOut;

        public Tween TweenIn => _tweenIn;
        public Tween TweenOut => _tweenOut;
        public void Initialize(Transform transform)
        {
            _transform = transform;
            _originalScale = transform.localScale;

            _tweenIn = _transform.DOScale(_transform.localScale * _scaleFactor, _durationIn)
                                 .SetEase(_easeScaleIn)
                                 .SetAutoKill(false)
                                 .SetUpdate(true)
                                 .Pause();

            _tweenOut = _transform.DOScale(_originalScale, _durationOut)
                                  .SetEase(_easeScaleOut)
                                  .SetAutoKill(false)
                                  .SetUpdate(true)
                                  .Pause();
        }

        public void ScaleIn(float delay, Action callback)
        {
            if (!ValidateDependencies())
            {
                callback?.Invoke();
                return;
            }

            _tweenIn.SetDelay(delay)
                    .OnComplete(() => callback?.Invoke())
                    .Restart();
        }

        public void ScaleOut(float delay, Action callback, bool isSetScaleFactor = false)
        {
            if (!ValidateDependencies())
            {
                callback?.Invoke();
                return;
            }

            if (isSetScaleFactor)
                _transform.localScale *= _scaleFactor;

            _tweenOut.SetDelay(delay)
                        .OnComplete(() => callback?.Invoke())
                        .Restart();
        }

        private bool ValidateDependencies()
        {
            if (_transform == null || _tweenIn == null || _tweenOut == null)
            {
                Debug.LogError($"{nameof(ScaleTween)} is not initialized. Maybe Initialize() was not called");
                return false;
            }
            return true;
        }

        public void Dispose()
        {
            if (_tweenIn != null && _tweenIn.IsActive())
                _tweenIn.Kill();

            if (_tweenOut != null && _tweenOut.IsActive())
                _tweenOut.Kill();
        }
    }
}
