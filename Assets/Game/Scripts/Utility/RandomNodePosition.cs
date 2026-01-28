using System.Collections.Generic;
using UnityEngine;
using UIGame;
using Zenject;

namespace Utility
{
    public class RandomNodePosition
    {
        private UIRound _uiRound;
        private UIPlayingField _field;

        public Vector2 ResolutionAtLastGeneration { get; private set; }

        [Inject]
        public RandomNodePosition(UIRound uiRound)
        {
            _uiRound = uiRound;
        }

        public List<Vector2> GeneratePositions(int count)
        {
            var positions = new List<Vector2>();

            for (int i = 0; i < count; i++)
                positions.Add(GenerateNodePosition(positions));

            ResolutionAtLastGeneration = _field.RectSizeAtLastGeneration;

            return positions;
        }

        public Vector2 GenerateNodePosition(List<Vector2> busyPosition)
        {
            if(_field == null)
                // _field = _uiRound.Value.PlayingField;
                _field = _uiRound.PlayingField;

            Vector2 result;
            int safeCount = 0;
            do
            {
                result = _field.GetRandomLocalPointInside();

                safeCount++;
                if (safeCount > 1000)
                {
                    break;
                }
            }
            while (IsSuitablePosition(result, busyPosition) == false);
            return result;
        }

        private bool IsSuitablePosition(Vector2 position, List<Vector2> busyPosition)
        {
            foreach (var busyPos in busyPosition)
            {
                if (Vector2.Distance(position, busyPos) < 1f)
                    return false;
            }
            return true;
        }
    }
}

