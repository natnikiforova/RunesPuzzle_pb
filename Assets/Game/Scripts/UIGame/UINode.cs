using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;
using GameLogics;
using UnityEngine.UI;
using Animations;

namespace UIGame
{
    public class UINode : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        #region Fields
        [SerializeField]
        private Image _runeImage;
        [SerializeField]
        private Color _color;

        private RectTransform _rectTransform;
        private SoundSFX _audio;
        private IReversibleAnimation _animation;
        private Canvas _canvas;
        private RectTransform _fieldRectTransform;
        private UIPlayingField _field;

        private bool _isMoving = false;
        private float _idleDelay = 0.2f;
        private float _idleTime;

        private float _fieldWidth;
        private float _fieldHeight;

        private bool _areReferencesSet;

        public Node Node { get; private set; }
        #endregion

        [Inject]
        public void Construct(Transform parent, SoundSFX audio, UIRound uiRound)
        {
            _audio = audio;
            _field = uiRound.PlayingField;
        }

        public class Factory : PlaceholderFactory<Transform, UINode>
        {
            public override UINode Create(Transform parent)
            {
                var uiNode = base.Create(parent);
                uiNode.transform.SetParent(parent, false);

                return uiNode;
            }
        }

        public void Initialize(Node node, Vector2 referenceCanvasSize)
        {
            if (!_areReferencesSet)
                InitializeReferences();

            Node = node;
            SetPositionRelativeCanvas(node.CurrentPosition, referenceCanvasSize);

            Node.OnStateChanged += SetRuneActive;
        }

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _areReferencesSet = false;

            var position3D = _rectTransform.anchoredPosition3D;
            _rectTransform.anchoredPosition3D = new Vector3(position3D.x, position3D.y, -10);
        }

        private void InitializeReferences()
        {
            _canvas = _field.PlayingFieldCanvas;
            _fieldRectTransform = _field.GetComponent<RectTransform>();
            _animation = GetComponent<IReversibleAnimation>();

            _areReferencesSet = true;
        }

        private void OnEnable()
        {
            _field.OnChangedResolution += RefreshPosition;
            _runeImage.color = Color.grey;
        }

        private void OnDisable()
        {
            _field.OnChangedResolution -= RefreshPosition;
        }

        private void Update()
        {
            _idleTime += Time.deltaTime;
            if (_idleTime >= _idleDelay)
                _isMoving = false;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _audio?.OnNodeClick();
            _animation?.PlayForward();
        }

        public void OnDrag(PointerEventData eventData)
        {
            bool isMouseInside = _field.IsMouseInside(eventData.position);

            if (isMouseInside)
                _rectTransform.anchoredPosition += eventData.delta / _canvas.scaleFactor;
            else
                _rectTransform.anchoredPosition = _field.ClampToField(_rectTransform.anchoredPosition, eventData.position, eventData.delta / _canvas.scaleFactor);

            _idleTime = 0;
            if (!_isMoving)
            {
                _audio?.OnNodeMove();
                _isMoving = true;
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _audio?.OnNodeClick();
            _animation?.PlayBackward();
            Refresh();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _animation?.PlayForward();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _animation?.PlayBackward();
        }

        public void Refresh()
        {
            Node.OnChange(_rectTransform.anchoredPosition);
        }

        private void SetRuneActive(bool isNotActive)
        {
            _runeImage.color = isNotActive ? Color.grey : Color.white;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            _audio?.OnNodeClick();
        }

        private void RefreshPosition()
        {
            var relativeX = _rectTransform.anchoredPosition.x / _fieldWidth;
            var relativeY = _rectTransform.anchoredPosition.y / _fieldHeight;
            var fieldRect = _fieldRectTransform.rect;

            _fieldWidth = fieldRect.width;
            _fieldHeight = fieldRect.height;

            _rectTransform.anchoredPosition = new Vector2(relativeX * _fieldWidth, relativeY * _fieldHeight);
            Node.CurrentPosition = _rectTransform.anchoredPosition;
        }

        private void SetPositionRelativeCanvas(Vector2 position, Vector2 referencePlayingFieldSize)
        {
            _rectTransform.anchoredPosition = position;
            _fieldWidth = referencePlayingFieldSize.x;
            _fieldHeight = referencePlayingFieldSize.y;
            RefreshPosition();
        }    

        private void OnDestroy()
        {
            if (Node != null)
                Node.OnStateChanged -= SetRuneActive;
        }
    }
}

