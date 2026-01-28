using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utility
{
    public class ObjectsPool<T>
    {
        private readonly Func<Transform, T> _createFunc;
        private readonly Action<T> _getAction;
        private readonly Action<T> _releaseAction;
        private readonly Transform _container;

        private Queue<T> _pool = new();
        private List<T> _activeItems = new();

        public ObjectsPool(Func<Transform, T> createFunc, Action<T> getAction, Action<T> releaseAction, int startCount, Transform container)
        {
            if (createFunc == null)
            {
                Debug.LogError("Pool not created. Create function is null.");
                return;
            }

            _container = container;
            _createFunc = createFunc;
            _getAction = getAction;
            _releaseAction = releaseAction;

            for (int i = 0; i < startCount; ++i)
                Release(createFunc(_container));
        }

        public T Get()
        {
            T item = _pool.Count > 0 ? _pool.Dequeue() : _createFunc(_container);
            _getAction(item);
            _activeItems.Add(item);

            return item;
        }

        public void Release(T item)
        {
            _releaseAction(item);
            _pool.Enqueue(item);
            _activeItems.Remove(item);
        }

        public void ReleaseAll()
        {
            foreach (var item in _activeItems.ToArray())
                Release(item);
        }
    }
}
