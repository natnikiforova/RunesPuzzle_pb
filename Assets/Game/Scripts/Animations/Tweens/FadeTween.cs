using UnityEngine;
using DG.Tweening;
using System;

namespace Animations.Tweens
{
    [Serializable]
    public class FadeTween : IDisposable
    {
        [SerializeField]
        private float _durationIn = 1f;
        [SerializeField]
        private float _durationOut = 1f;

        private CanvasGroup _canvasGroup;
        private Tween _tweenIn;
        private Tween _tweenOut;

        public Tween TweenIn => _tweenIn;
        public Tween TweenOut => _tweenOut;

        public void Initialize(CanvasGroup canvasGroup)
        {
            _canvasGroup = canvasGroup;

            _tweenIn = canvasGroup.DOFade(1, _durationIn)
                                  .SetAutoKill(false)
                                  .SetUpdate(true)
                                  .Pause();

            _tweenOut = canvasGroup.DOFade(0, _durationOut)
                                   .SetAutoKill(false)
                                   .SetUpdate(true)
                                   .Pause();
        }

        public void FadeIn(float delay, Action callback)
        {
            if (!ValidateDependencies())
            {
                callback?.Invoke();
                return;
            }

            _canvasGroup.alpha = 0;
            _tweenIn.SetDelay(delay)
                    .OnComplete(() =>
                    {
                        _canvasGroup.interactable = true;
                        _canvasGroup.blocksRaycasts = true;
                        callback?.Invoke();
                    })
                    .Restart();
        }

        public void FadeOut(Action callback)
        {
            if (!ValidateDependencies())
            {
                callback?.Invoke();
                return;
            }


            _tweenOut.OnComplete(() =>
                        {
                            _canvasGroup.interactable = false;
                            _canvasGroup.blocksRaycasts = false;
                            callback?.Invoke();
                        })
                        .Restart();
        }

        private bool ValidateDependencies()
        {
            if (_canvasGroup == null || _tweenIn == null || _tweenOut == null)
            {
                Debug.LogError($"{nameof(FadeTween)} is not initialized. Maybe Initialize() was not called");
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
