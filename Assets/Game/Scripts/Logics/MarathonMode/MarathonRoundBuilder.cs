using GameData;
using System.Collections.Generic;
using UnityEngine;
using Utility;
using Zenject;

namespace GameLogics
{
    public class MarathonRoundBuilder 
    {
        #region Fields
        private NodeConnectionGenerator _ropeGenerator;
        private RandomNodePosition _positionRandomizer;
        private Node.Factory _nodeFactory;
        #endregion

        [Inject]
        public void Construct(NodeConnectionGenerator ropeGenerator, RandomNodePosition positionRandomizer, Node.Factory nodeFactory)
        {
            _ropeGenerator = ropeGenerator;
            _positionRandomizer = positionRandomizer;
            _nodeFactory = nodeFactory;
        }

        public Graph Create(MarathonRoundData data, out int countCross)
        {
            List<Node> nodes = CreateNodes(data.AmountNodes);
            List<Rope> ropes = _ropeGenerator.Generate(nodes);
            List<Vector2> nodePositions = ShuffleNodes(nodes);

            countCross = CheckAndCreateCross(ropes, nodePositions);

            return new Graph(nodes, ropes, _positionRandomizer.ResolutionAtLastGeneration);
        }

        private List<Node> CreateNodes(int nodeCount)
        {
            List<Node> nodes = new();
            var positions = _positionRandomizer.GeneratePositions(nodeCount);

            for (int i = 0; i < nodeCount; i++)
            {
                nodes.Add(_nodeFactory.Create(positions[i]));
            }

            return nodes;
        }

        private List<Vector2> ShuffleNodes(IReadOnlyList<Node> nodes)
        {
            var newPositions = _positionRandomizer.GeneratePositions(nodes.Count);
            for (int i = 0; i < nodes.Count; i++)
                nodes[i].CurrentPosition = newPositions[i];

            return newPositions;
        }

        private int CheckAndCreateCross(List<Rope> ropes, List<Vector2> nodePositions)
        {
            int countCross = 0;

            foreach (var rope in ropes)
            {
                int safeCount = 0;
                Node startPoint = rope.Edge.startPoint;
                do
                {
                    safeCount++;
                    if (safeCount > 1000)
                        break;

                    if (!rope.HasCross)
                    {
                        startPoint.CurrentPosition = _positionRandomizer.GenerateNodePosition(nodePositions);
                        foreach (var nodeRope in startPoint.Ropes)
                            countCross += nodeRope.Update();
                    }
                    else
                    {
                        countCross += rope.Update();
                    }
                } while (!rope.HasCross);

                nodePositions.Add(startPoint.CurrentPosition);
            }

            return countCross;
        }
    }
}
