using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;
using Utility;
using Zenject;

namespace GameLogics
{
    public class Node
    {
        public event Action<bool> OnStateChanged;

        #region Fields
        private List<Rope> _ropes = new();
        private GlobalEvents _eventSystem;

        public readonly Vector2 BasePosition;
        public Vector2 CurrentPosition;
        public readonly int MinCountConnection = 2;
        public readonly int MaxCountConnection = 4;

        public ReadOnlyCollection<Rope> Ropes => _ropes.AsReadOnly();
        public bool HasCrossedRopes { get; private set; }
        #endregion

        public Node(Vector2 position, GlobalEvents eventSystem)
        {
            BasePosition = position;
            CurrentPosition = position;
            _eventSystem = eventSystem;
        }

        public class Factory : PlaceholderFactory<Vector2, Node> { }

        public void OnChange(Vector2 newPosition)
        {
            int deltaCross = 0;

            foreach (var rope in _ropes)
            {
                CurrentPosition = newPosition;
                deltaCross += rope.Update();
            }

            //_gameFlow.StepRound(deltaCross);
            _eventSystem.SendNodeMoved(deltaCross);
        }

        public bool CanConnect() => MaxCountConnection > _ropes.Count;

        public void Connect(Rope rope)
        {
            if (CanConnect())
            {
                _ropes.Add(rope);
                rope.OnStateChanged += RefreshCross;
            }
        }

        private void RefreshCross(bool _)
        {
            bool oldValue = HasCrossedRopes;
            HasCrossedRopes = false;
            foreach (var rope in _ropes)
                if (rope.HasCross)
                {
                    HasCrossedRopes = true;
                    break;
                }

            if (oldValue != HasCrossedRopes)
                OnStateChanged?.Invoke(HasCrossedRopes);
        }
    }
}

