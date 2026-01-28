using UnityEngine;
using System.Collections.Generic;
using GameLogics;

namespace Utility
{
    public struct Edge
    {
        public Node startPoint;
        public Node endPoint;

        public Edge(Node startPoint, Node endPoint)
        {
            this.startPoint = startPoint;
            this.endPoint = endPoint;
        }

        public static bool IsCross(Edge edgeA, Edge edgeB)
        {
            float v1 = VectorMult(new Vector2(edgeB.endPoint.CurrentPosition.x - edgeB.startPoint.CurrentPosition.x, edgeB.endPoint.CurrentPosition.y - edgeB.startPoint.CurrentPosition.y),
                                  new Vector2(edgeA.startPoint.CurrentPosition.x - edgeB.startPoint.CurrentPosition.x, edgeA.startPoint.CurrentPosition.y - edgeB.startPoint.CurrentPosition.y));
            float v2 = VectorMult(new Vector2(edgeB.endPoint.CurrentPosition.x - edgeB.startPoint.CurrentPosition.x, edgeB.endPoint.CurrentPosition.y - edgeB.startPoint.CurrentPosition.y),
                                  new Vector2(edgeA.endPoint.CurrentPosition.x - edgeB.startPoint.CurrentPosition.x, edgeA.endPoint.CurrentPosition.y - edgeB.startPoint.CurrentPosition.y));
            float v3 = VectorMult(new Vector2(edgeA.endPoint.CurrentPosition.x - edgeA.startPoint.CurrentPosition.x, edgeA.endPoint.CurrentPosition.y - edgeA.startPoint.CurrentPosition.y),
                                  new Vector2(edgeB.startPoint.CurrentPosition.x - edgeA.startPoint.CurrentPosition.x, edgeB.startPoint.CurrentPosition.y - edgeA.startPoint.CurrentPosition.y));
            float v4 = VectorMult(new Vector2(edgeA.endPoint.CurrentPosition.x - edgeA.startPoint.CurrentPosition.x, edgeA.endPoint.CurrentPosition.y - edgeA.startPoint.CurrentPosition.y),
                                  new Vector2(edgeB.endPoint.CurrentPosition.x - edgeA.startPoint.CurrentPosition.x, edgeB.endPoint.CurrentPosition.y - edgeA.startPoint.CurrentPosition.y));

            return (v1 * v2) < 0 && (v3 * v4) < 0;
        }

        public static bool IsCross(Edge edge, List<Edge> edges)
        {
            foreach (var edgeFromList in edges)
            {
                if (IsCross(edge, edgeFromList))
                    return true;
            }
            return false;
        }

        public static float VectorMult(Vector2 pointA, Vector2 pointB)
        {
            return pointA.x * pointB.y - pointB.x * pointA.y;
        }
    }
}
