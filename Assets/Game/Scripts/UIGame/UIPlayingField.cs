using System;
using UnityEngine;
using Animations;
using Audio;
using Zenject;
using System.Collections;

namespace UIGame
{
    [ExecuteAlways]
    public class UIPlayingField : MonoBehaviour
    {
        public event Action OnChangedResolution;

        private RectTransform _rectTransform;
        private Vector2 _lastScreenSize;
        private CanvasGroup _canvasGroup;

        private IReversibleAnimation _animation;

        public Canvas PlayingFieldCanvas { get; private set; }
        public Vector2 RectSizeAtLastGeneration { get; private set; }

        [field: SerializeField]
        public Vector2 ReferenceRectSize { get; private set; }

        [Inject]
        private SoundUI _audio;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _canvasGroup = GetComponent<CanvasGroup>();
            _animation = GetComponent<IReversibleAnimation>();
            PlayingFieldCanvas = GetComponentInParent<Canvas>();
        }

        private void Start()
        {
            _lastScreenSize = new Vector2(Screen.width, Screen.height);
        }

        private void Update()
        {
            if (Application.isPlaying)
            {
                if (Screen.width != _lastScreenSize.x || Screen.height != _lastScreenSize.y)
                {
                    _lastScreenSize = new Vector2(Screen.width, Screen.height);
                    StartCoroutine(WaitAndInvokeChangedResolution());
                }
            }
#if UNITY_EDITOR
            else
            {
                if (ReferenceRectSize.x != _rectTransform.rect.width || ReferenceRectSize.y != _rectTransform.rect.height)
                {
                    ReferenceRectSize = new Vector2(_rectTransform.rect.width, _rectTransform.rect.height);
                    UnityEditor.EditorUtility.SetDirty(this);
                }
            }
#endif
        }

        private IEnumerator WaitAndInvokeChangedResolution()
        {
            yield return null;
            OnChangedResolution?.Invoke();
        }

        public bool IsMouseInside(Vector3 position)
        {
            return RectTransformUtility.RectangleContainsScreenPoint(_rectTransform, position, Camera.main);
        }

        public Vector3 ClampToField(Vector3 point)
        {
            Vector2 size = _rectTransform.rect.size;
            Vector2 min = _rectTransform.anchoredPosition - size / 2;
            Vector2 max = _rectTransform.anchoredPosition + size / 2;

            float clampedX = Mathf.Clamp(point.x, min.x, max.x);
            float clampedY = Mathf.Clamp(point.y, min.y, max.y);

            return new Vector3(clampedX, clampedY, point.z);
        }

        private void GetPossibleMovement(Vector3 mousePosition, out bool canHorizontal, out bool canVertical)
        {
            Vector3[] worldCorners = new Vector3[4];
            _rectTransform.GetWorldCorners(worldCorners);

            Vector2 bottomLeft = RectTransformUtility.WorldToScreenPoint(Camera.main, worldCorners[0]);
            Vector2 topRight = RectTransformUtility.WorldToScreenPoint(Camera.main, worldCorners[2]);

            float minX = bottomLeft.x;
            float maxX = topRight.x;
            float minY = bottomLeft.y;
            float maxY = topRight.y;

            canHorizontal = mousePosition.x > minX && mousePosition.x < maxX;
            canVertical = mousePosition.y > minY && mousePosition.y < maxY;
        }

        public Vector3 ClampToField(Vector3 currentPoint, Vector3 mousePosition, Vector2 delta)
        {
            Vector3 result = currentPoint;
            GetPossibleMovement(mousePosition, out bool canHorizontal, out bool canVertical);

            if (canHorizontal)
                result.x += delta.x;
            if(canVertical)
                result.y += delta.y;

            return ClampToField(result);
        }

        public Vector2 GetRandomLocalPointInside()
        {
            Vector3[] worldCorners = new Vector3[4];
            _rectTransform.GetWorldCorners(worldCorners);

            float minX = (float)Math.Ceiling(worldCorners[0].x);
            float maxX = (float)Math.Floor(worldCorners[2].x);
            float minY = (float)Math.Ceiling(worldCorners[0].y);
            float maxY = (float)Math.Floor(worldCorners[2].y);

            float randomX = UnityEngine.Random.Range(minX, maxX);
            float randomY = UnityEngine.Random.Range(minY, maxY);

            var localPoint = _rectTransform.InverseTransformPoint(new Vector2(randomX, randomY));

            RectSizeAtLastGeneration = new Vector2(_rectTransform.rect.width, _rectTransform.rect.height);

            return localPoint;
        }

        public void DoWinAnimation(Action callback = null)
        {
            _audio.OnWinRound();
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
            if (_animation != null)
            {
                _animation.PlayForward(0, () =>
                {
                    _animation.PlayBackward(0, Callback);
                });
            }
            else
                Callback();

            void Callback()
            {
                _canvasGroup.interactable = true;
                _canvasGroup.blocksRaycasts = true;
                callback?.Invoke();
            }
        }
    }
}
