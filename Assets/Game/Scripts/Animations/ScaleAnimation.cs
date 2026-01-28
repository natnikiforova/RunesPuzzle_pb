using Animations.Tweens;
using UnityEngine;
using System;

namespace Animations
{
    public class ScaleAnimation : MonoBehaviour, IReversibleAnimation
    {
        [SerializeField]
        private ScaleTween _scaleTween;

        private void Awake()
        {
            var _transform = GetComponent<Transform>();
            _scaleTween.Initialize(_transform);
        }

        public void PlayForward(float delay = 0, Action callback = null)
        {
            _scaleTween.ScaleIn(delay, () => callback?.Invoke());
        }

        public void PlayBackward(float delay = 0, Action callback = null)
        {
            _scaleTween.ScaleOut(delay, () => callback?.Invoke());
        }

        private void OnDestroy()
        {
            _scaleTween.Dispose();
        }
    }
}
