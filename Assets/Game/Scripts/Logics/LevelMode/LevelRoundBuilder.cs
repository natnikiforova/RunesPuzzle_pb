using GameData;
using System.Collections.Generic;
using UnityEngine;
using Utility;
using Zenject;

namespace GameLogics
{
    public class LevelRoundBuilder
    {
        #region Fields
        private Node.Factory _nodeFactory;
        #endregion

        [Inject]
        public void Construct(Node.Factory nodeFactory)
        {
            _nodeFactory = nodeFactory;
        }

        public Graph Create(LevelRoundDataSO data, out int countCross)
        {
            countCross = 0;

            List<Node> nodes = new();
            List<Rope> ropes = new();
            Build(data, nodes, ropes);

            foreach (var rope in ropes)
                countCross += rope.Update();

            return new Graph(nodes, ropes, data.ReferenceCanvasSize);
        }

        private void Build(LevelRoundDataSO data, List<Node> nodes, List<Rope> ropes)
        {
            var nodeMap = new Dictionary<Vector2, Node>();

            foreach (var pair in data.RopeNodePositions)
            {
                var firstNode = GetOrCreateNode(nodeMap, nodes, pair.first);
                var secondNode = GetOrCreateNode(nodeMap, nodes, pair.second);

                var rope = new Rope(new Edge(firstNode, secondNode), ropes);
                firstNode.Connect(rope);
                secondNode.Connect(rope);
                ropes.Add(rope);
            }
        }

        private Node GetOrCreateNode(Dictionary<Vector2, Node> nodeMap, List<Node> nodes, Vector2 position)
        {
            if (!nodeMap.TryGetValue(position, out var node))
            {
                node = _nodeFactory.Create(position);
                nodes.Add(node);
                nodeMap[position] = node;
            }

            return node;
        }
    }
}
