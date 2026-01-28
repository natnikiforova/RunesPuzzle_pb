using UnityEngine;

namespace GameData
{
    [CreateAssetMenu(fileName = "MarathonRoundData", menuName = "Gameplay/Rounds/Marathon")]
    public class MarathonRoundDataSO : ScriptableObject, IGameModeData, IRoundData
    {
        [field: SerializeField]
        public int AmountNodes { get; private set; }

        [field: SerializeField]
        public int MaxTime { get; private set; }
    }
}