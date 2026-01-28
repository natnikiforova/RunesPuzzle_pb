using System;
using UnityEngine;
using Animations.Tweens;
using Audio;
using Zenject;

namespace Animations
{
    public class VictoryStarAnimation : MonoBehaviour
    {
        [SerializeField]
        private RotateTween _rotateTween;

        [SerializeField]
        private ScaleFromToTween _scaleInTween;
        [SerializeField]
        private ScaleFromToTween _scaleOutTween;

        [SerializeField]
        private MoveFromToTween _moveTweenToCenter;
        [SerializeField]
        private MoveFromToTween _moveTweenToPlace;

        private SoundUI _audioSource;

        [Inject]
        public void Construct(SoundUI audioSourceUI)
        {
            _audioSource = audioSourceUI;
        }

        private void Awake()
        {
            var transform = GetComponent<Transform>();
            var rectTransform = GetComponent<RectTransform>();
            _rotateTween.Initialize(transform);
            _scaleInTween.Initialize(transform);
            _scaleOutTween.Initialize(transform);
            _moveTweenToPlace.Initialize(rectTransform);
            _moveTweenToCenter.Initialize(rectTransform);
            gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            gameObject.SetActive(false);
        }

        public void Play(float delay, Action callback = null)
        {
            transform.localEulerAngles = Vector3.zero;
            _scaleInTween.Scale(delay, null);

            gameObject.SetActive(true);
            _moveTweenToCenter.Move(delay, () =>
            {
                _audioSource.OnStarSpawn();
                _rotateTween.StartRotate(0.1f);
                _scaleOutTween.Scale(0.1f, null);
                _moveTweenToPlace.Move(0.1f, () =>
                {
                    _rotateTween.StopRotate(0, () => callback?.Invoke());
                });
            });
        }

        public void SetToStart() => _moveTweenToCenter.SetToStart();
    }
}
