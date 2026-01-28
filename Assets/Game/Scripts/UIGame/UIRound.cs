using UnityEngine;
using Zenject;

namespace UIGame
{
    public class UIRound : MonoBehaviour
    {
        [Inject]
        public UIHUD HUD { get; private set; }

        [field: SerializeField]
        public UIPlayingField PlayingField { get; private set; }

        public UIRoundBuilder RoundBuilder { get; private set; }

        private void Start()
        {
            RoundBuilder = GetComponentInChildren<UIRoundBuilder>();
        }
    }
}
