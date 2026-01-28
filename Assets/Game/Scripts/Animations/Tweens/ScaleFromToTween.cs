using System;
using UnityEngine;
using DG.Tweening;

namespace Animations.Tweens
{
    [Serializable]
    public class ScaleFromToTween : IDisposable
    {
        [SerializeField]
        private Vector3 _scaleFrom;
        [SerializeField]
        private Vector3 _scaleTo;
        [SerializeField]
        private float _duration = 0.2f;
        [SerializeField]
        private Ease _easeScaleIn = Ease.OutBack;

        private Transform _transform;
        private Tween _tween;

        public void Initialize(Transform transform)
        {
            _transform = transform;

            _tween = _transform.DOScale(_scaleTo, _duration)
                                 .SetEase(_easeScaleIn)
                                 .SetAutoKill(false)
                                 .SetUpdate(true)
                                 .Pause();
        }

        public void Scale(float delay, Action callback)
        {
            if (!ValidateDependencies())
            {
                callback?.Invoke();
                return;
            }

            _transform.localScale = _scaleFrom;
            _tween.SetDelay(delay)
                    .OnComplete(() => callback?.Invoke())
                    .Restart();
        }

        private bool ValidateDependencies()
        {
            if (_transform == null || _tween == null)
            {
                Debug.LogError($"{nameof(ScaleTween)} is not initialized. Maybe Initialize() was not called");
                return false;
            }
            return true;
        }

        public void Dispose()
        {
            if (_tween != null && _tween.IsActive())
                _tween.Kill();
        }
    }
}
