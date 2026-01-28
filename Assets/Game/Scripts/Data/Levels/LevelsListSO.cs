using System.Collections.Generic;
using UnityEngine;

namespace GameData
{
    [CreateAssetMenu(fileName = "LevelsList", menuName = "Gameplay/LevelsList")]
    public class LevelsListSO : ScriptableObject
    {
        [SerializeField]
        private List<LevelRoundDataSO> _levels = new();

        public IReadOnlyCollection<LevelRoundDataSO> Levels => _levels;
    }
}
