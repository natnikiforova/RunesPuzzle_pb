using GameLogics; 
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Utility;
using Zenject;

namespace UIGame
{
    public class UIRoundBuilder : MonoBehaviour
    {
        [SerializeField]
        private CanvasGroup _nodesCanvasGroup;
        [SerializeField]
        private Transform _ropesContainer;

        private UINode.Factory _uiNodeFactory;
        private UIRope.Factory _uiRopeFactory;

        private ObjectsPool<UINode> _nodePool;
        private ObjectsPool<UIRope> _ropePool;

        private const int _preloadNodeCount = 10;
        private const int _preloadRopeCount = 20;

        private Vector2 _referenceResolution;

        [Inject]
        public void Construct(UINode.Factory uiNodeFactory, UIRope.Factory uiRopeFactory)
        {
            _uiNodeFactory = uiNodeFactory;
            _uiRopeFactory = uiRopeFactory;
        }

        private void Awake()
        {
            _nodePool = new ObjectsPool<UINode>(CreateUINode, GetUINode, ReleaseUINode, _preloadNodeCount, _nodesCanvasGroup.transform);
            _ropePool = new ObjectsPool<UIRope>(CreateUIRope, GetUIRope, ReleaseUIRope, _preloadRopeCount, _ropesContainer);
        }

        public void Build(Graph graph)
        {
            SetVisibleElements(false);

            _nodePool.ReleaseAll();
            _ropePool.ReleaseAll();

            _referenceResolution = graph.ReferenceCanvasSize;

            var _uiNodes = CreateNodes(graph.Nodes);
            CreateRope(_uiNodes, graph.Ropes);

            SetVisibleElements(true);
        }

        public void SetVisibleElements(bool isActive)
        {
            
           if(isActive)
                Canvas.ForceUpdateCanvases();

            _nodesCanvasGroup.alpha = isActive ? 1f : 0f;
            _nodesCanvasGroup.interactable = isActive;
            _nodesCanvasGroup.blocksRaycasts = isActive;

            _ropesContainer.gameObject.SetActive(isActive);
            
        }

        private List<UINode> CreateNodes(IReadOnlyCollection<Node> nodes)
        {
            var uiNodes = new List<UINode>();

            foreach (var node in nodes)
            {
                var uiNode = _nodePool.Get();
                uiNode.Initialize(node, _referenceResolution);
                uiNodes.Add(uiNode); 
            }
            return uiNodes;
        }

        private void CreateRope(List<UINode> uiNodes, IReadOnlyCollection<Rope> ropes)
        {
            foreach (var rope in ropes)
            {
                var uiRope = _ropePool.Get();
                var nodeStart = uiNodes.FirstOrDefault(uiNode => uiNode.Node == rope.Edge.startPoint);
                var nodeEnd = uiNodes.FirstOrDefault(uiNode => uiNode.Node == rope.Edge.endPoint);

                uiRope.Initialize(nodeStart.transform, nodeEnd.transform, rope);
            }
        }

        private UINode CreateUINode(Transform parent) => _uiNodeFactory.Create(parent);
        private void GetUINode(UINode node) => node.gameObject.SetActive(true);
        private void ReleaseUINode(UINode node) => node.gameObject.SetActive(false);

        private UIRope CreateUIRope(Transform parent) => _uiRopeFactory.Create(parent);
        private void GetUIRope(UIRope rope) => rope.gameObject.SetActive(true);
        private void ReleaseUIRope(UIRope rope) => rope.gameObject.SetActive(false);
    }
}
