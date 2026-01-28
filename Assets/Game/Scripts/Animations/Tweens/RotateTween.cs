using System;
using UnityEngine;
using DG.Tweening;

namespace Animations.Tweens
{
    [Serializable]
    public class RotateTween : IDisposable
    {
        [SerializeField]
        private float _speed = 2f;
        [SerializeField]
        private float _speedAlignment = 2f;
        [SerializeField]
        private Ease _ease = Ease.Linear;
        [SerializeField]
        private Ease _alignmentEase = Ease.Linear;

        private Transform _transform;
        private Vector3 _originalRotation;
        private Tween _tween;
        private Tween _stopTween;

        public Tween Tween => _tween;
        public void Initialize(Transform transform)
        {
            _transform = transform;
            _originalRotation = transform.eulerAngles;

            _tween = _transform.DORotate(new Vector3(0, 0, 360), _speed, RotateMode.FastBeyond360)
                               .SetLoops(-1, LoopType.Incremental)
                               .SetEase(_ease)
                               .SetAutoKill(false)
                               .SetUpdate(true)
                               .Pause();
        }

        public void StartRotate(float delay)
        {
            if (!ValidateDependencies())
                return;

            _tween.SetDelay(delay)
                    .Restart();
        }

        public void StopRotate(float delay, Action callback)
        {
            if (!ValidateDependencies())
            {
                callback?.Invoke();
                return;
            }

            DOVirtual.DelayedCall(delay, () => 
            {
                _tween.Pause();

                _stopTween?.Kill();
                _stopTween = _transform.DORotate(_originalRotation, _speedAlignment, RotateMode.Fast)
                          .SetEase(_alignmentEase)
                          .SetUpdate(true)
                          .OnComplete(() => callback?.Invoke())
                          .Play();
            }).Play();
        }
        
        private bool ValidateDependencies()
        {
            if (_transform == null || _tween == null)
            {
                Debug.LogError($"{nameof(RotateTween)} is not initialized. Maybe Initialize() was not called");
                return false;
            }
            return true;
        }

        public void Dispose()
        {
            if (_tween != null && _tween.IsActive())
                _tween.Kill();

            if (_stopTween != null && _stopTween.IsActive())
                _stopTween.Kill();
        }
    }
}

