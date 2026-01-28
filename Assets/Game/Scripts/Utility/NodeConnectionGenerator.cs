using System.Collections.Generic;
using System.Linq;
using Zenject;
using GameLogics;

namespace Utility
{
    public class NodeConnectionGenerator
    {
        private Rope.Factory _ropeFactory;

        [Inject]
        public void Construct(Rope.Factory ropeFactory)
        {
            _ropeFactory = ropeFactory;
        }

        public List<Rope> Generate(List<Node> nodes)
        {
            List<Rope> ropes = new();

            foreach (Node node in nodes)
                GenerateConnectionsForNode(node, nodes, ropes);

            return ropes;
        }

        private void GenerateConnectionsForNode(Node node, List<Node> nodes, List<Rope> ropes)
        {
            var currentCountConnection = node.Ropes.Count;
            if (node.MinCountConnection > currentCountConnection)
            {
                System.Random random = new();
                var availableNodes = FindAllAvailable(node, nodes, ropes);
                List<Node> connectNodes = availableNodes.OrderBy(x => x.Ropes.Count).Take(node.MinCountConnection - currentCountConnection).ToList();
                foreach (var connectNode in connectNodes)
                {
                    var rope = _ropeFactory.Create(new Edge(node, connectNode), ropes);
                    ropes.Add(rope);
                    node.Connect(rope);
                    connectNode.Connect(rope);
                }
            }
        }

        private List<Node> FindAllAvailable(Node node, List<Node> nodes, List<Rope> ropes)
        {
            var result = new List<Node>();

            foreach (var nodeFromList in nodes)
            {
                if (node != nodeFromList)
                {
                    var edge = new Edge(node, nodeFromList);
                    bool isAvailable = true;

                    if (nodeFromList.Ropes.FirstOrDefault(rope => rope.Edge.startPoint == node || rope.Edge.endPoint == node) != null)
                        isAvailable = false;
                    else
                    {
                        foreach (var rope in ropes)
                        {
                            if (Edge.IsCross(edge, rope.Edge))
                            {
                                isAvailable = false;
                                break;
                            }
                        }
                    }

                    if (isAvailable)
                        result.Add(nodeFromList);
                }
            }

            return result;
        }
    }
}

