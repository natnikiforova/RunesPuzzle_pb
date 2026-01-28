using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace GameLogics
{
    public class Graph
    {
        private readonly List<Node> _nodes = new();
        private readonly List<Rope> _ropes = new();

        public readonly Vector2 ReferenceCanvasSize;

        public ReadOnlyCollection<Node> Nodes => _nodes.AsReadOnly();
        public ReadOnlyCollection<Rope> Ropes => _ropes.AsReadOnly();

        public Graph(List<Node> nodes, List<Rope> ropes, Vector2 referenceCanvasSize) 
        {
            _nodes.AddRange(nodes);
            _ropes.AddRange(ropes);
            ReferenceCanvasSize = referenceCanvasSize;
        }
    }
}
