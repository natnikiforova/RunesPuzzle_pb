using System.Collections.Generic;
using Zenject;
using Utility;
using System;

namespace GameLogics
{
    public class Rope
    {
        public event Action<bool> OnStateChanged;

        #region Fields
        private List<Rope> _ropeCross = new();
        private List<Rope> _allRope = new();

        public Edge Edge { get; private set; }
        public bool HasCross { get; private set; }
        #endregion

        public Rope(Edge edge, List<Rope> ropes)
        {
            Edge = edge;
            _allRope = ropes;
        }

        public class Factory : PlaceholderFactory<Edge, List<Rope>, Rope> { }

        public int Update()
        {
            int lastCountCross = _ropeCross.Count;
            int newCountCross = _ropeCross.Count;

            newCountCross -= UpdateCurrentCross();
            newCountCross += FindNewCross();

            RefreshCrossState();
            return newCountCross - lastCountCross;
        }

        public void AddCross(Rope rope)
        {
            _ropeCross.Add(rope);
            RefreshCrossState();
        }

        public void RemoveCross(Rope rope)
        {
            _ropeCross.Remove(rope);
            RefreshCrossState();
        }

        private int UpdateCurrentCross()
        {
            int removedCross = 0;

            for (int i = _ropeCross.Count - 1; i >= 0; i--)
            {
                var rope = _ropeCross[i];
                if (!Edge.IsCross(Edge, rope.Edge))
                {
                    rope.RemoveCross(this);
                    _ropeCross.RemoveAt(i);
                    removedCross++;
                }
            }

            return removedCross;
        }

        private int FindNewCross()
        {
            int addedCross = 0;

            foreach (var rope in _allRope)
            {
                if (Edge.IsCross(Edge, rope.Edge))
                {
                    rope.AddCross(this);
                    _ropeCross.Add(rope);
                    addedCross++;
                }
            }

            return addedCross;
        }

        private void RefreshCrossState()
        {
            bool oldValue = HasCross;
            HasCross = _ropeCross.Count > 0;

            if (oldValue != HasCross)
                OnStateChanged?.Invoke(HasCross);
        }
    }
}

