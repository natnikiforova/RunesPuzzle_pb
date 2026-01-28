using GameLogics;
using UnityEngine;
using Zenject;

namespace UIGame
{
    [RequireComponent(typeof(LineRenderer))]
    public class UIRope : MonoBehaviour
    {
        [SerializeField]
        private Material _Cross;
        [SerializeField]
        private Material _NotCross;

        private LineRenderer _lineRenderer;
        private Transform _startPoint;
        private Transform _endPoint;
        private Rope _rope;

        private UIPlayingField _uiPlayingField;
        private Vector2 _referenceResolution;
        private float _baseLineWidth;

        [Inject]
        public void Construct(Transform parent, UIRound uiRound)
        {
            _uiPlayingField = uiRound.PlayingField;
        }

        public class Factory : PlaceholderFactory<Transform, UIRope>
        {
            public override UIRope Create(Transform parent)
            {
                var uiRope = base.Create(parent);
                uiRope.transform.SetParent(parent, false);

                return uiRope;
            }
        }

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
            _baseLineWidth = _lineRenderer.widthMultiplier;
        }

        private void OnEnable()
        {
            _uiPlayingField.OnChangedResolution += AdjustToWindowSize;
            _lineRenderer.SetPosition(0, Vector3.zero);
            _lineRenderer.SetPosition(1, Vector3.zero);
        }

        private void OnDisable()
        {
            _uiPlayingField.OnChangedResolution -= AdjustToWindowSize;
        }

        public void Initialize(Transform startPoint, Transform endPoint, Rope rope)
        {
            _startPoint = startPoint;
            _endPoint = endPoint;
            _rope = rope;

            SetCrossState(_rope.HasCross);
            rope.OnStateChanged += SetCrossState;

            _referenceResolution = _uiPlayingField.ReferenceRectSize;
            AdjustToWindowSize();
        }

        public void SetCrossState(bool isCross)
        {
            _lineRenderer.material = isCross ? _Cross : _NotCross;
        }

        private void Update()
        {
            _lineRenderer.SetPosition(0, _startPoint.position);
            _lineRenderer.SetPosition(1, _endPoint.position);
        }

        private void AdjustToWindowSize()
        {
            float scale = Mathf.Min(Screen.width / _referenceResolution.x, Screen.height / _referenceResolution.y);
            _lineRenderer.widthMultiplier = scale * _baseLineWidth / _uiPlayingField.PlayingFieldCanvas.scaleFactor;
        }

        private void OnDestroy()
        {
            if(_rope != null)
                _rope.OnStateChanged -= SetCrossState;
        }
    }
}
