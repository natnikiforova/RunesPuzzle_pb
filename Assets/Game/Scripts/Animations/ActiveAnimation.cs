using Animations.Tweens;
using System;
using UnityEngine;

namespace Animations
{
    public class ActiveAnimation : MonoBehaviour, IReversibleAnimation
    {
        [SerializeField]
        private ScaleTween _activeTween;

        [SerializeField]
        private ScaleTween _deactivateTween;

        private void Awake()
        {
            var _transform = GetComponent<Transform>();
            _activeTween.Initialize(_transform);
            _deactivateTween.Initialize(_transform);
        }

        public void PlayForward(float delay = 0, Action callback = null)
        {
            _activeTween.ScaleIn(delay, () => _activeTween.ScaleOut(0, () => callback?.Invoke()));
        }

        public void PlayBackward(float delay = 0, Action callback = null)
        {
            _deactivateTween.ScaleIn(delay, () => callback?.Invoke());
        }
    }
}
