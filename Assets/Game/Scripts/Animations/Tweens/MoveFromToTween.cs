using UnityEngine;
using DG.Tweening;
using System;

namespace Animations.Tweens
{
    [Serializable]
    public class MoveFromToTween : IDisposable
    {
        [SerializeField]
        private float _duration = 1f;
        [SerializeField]
        private Vector3 _fromPosition;
        [SerializeField]
        private Vector3 _toPosition;
        [SerializeField] 
        private bool _toOriginalPosition;
        [SerializeField]
        private Ease _ease = Ease.OutBack;

        private RectTransform _rectTransform;
        private Tween _tween;

        public void Initialize(RectTransform rectTransform)
        {
            if(rectTransform == null)
            {
                Debug.LogError($"{rectTransform} is null.");
                return;
            }

            _rectTransform = rectTransform;
            _toPosition = _toOriginalPosition ? _rectTransform.anchoredPosition : _toPosition;
            SetToStart();
        }

        public void Move(float delay, Action callback)
        {
            if (!ValidateDependencies())
            {
                callback?.Invoke();
                return;
            }

            _tween?.Kill();
            _tween = _rectTransform.DOAnchorPos(_toPosition, _duration)
                          .SetEase(_ease)
                          .SetDelay(delay)
                          .OnComplete(() => callback?.Invoke())
                          .SetUpdate(true)
                          .Play();
        }

        private bool ValidateDependencies()
        {
            if (_rectTransform == null)
            {
                Debug.LogError($"{nameof(MoveFromToTween)} is not initialized. Maybe Initialize() was not called");
                return false;
            }
            return true;
        }

        public void SetToStart()
        {
            _rectTransform.anchoredPosition = _fromPosition;
        }

        public void Dispose()
        {
            if (_tween != null && _tween.IsActive())
                _tween.Kill();
        }
    }
}
