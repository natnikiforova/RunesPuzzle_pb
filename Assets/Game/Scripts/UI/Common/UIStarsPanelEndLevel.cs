using GameData;
using System.Collections.Generic;
using UnityEngine;
using Animations;

namespace UI
{
    public class UIStarsPanelEndLevel : MonoBehaviour
    {
        [SerializeField]
        private List<VictoryStarAnimation> _starsAnimations;
        [SerializeField]
        private float _delayBetweenSpawn = 0.2f;

        private void Start ()
        { 
            SetToStart(); 
        }

        public void ShowStars(LevelState levelInfo, float delay = 0)
        {
            if(levelInfo.HasStarComplet) 
            {
                _starsAnimations[1].Play(0 + delay);

                if(levelInfo.HasStarStep)
                    _starsAnimations[0].Play(_delayBetweenSpawn + delay);

                if (levelInfo.HasStarTime)
                    _starsAnimations[2].Play(_delayBetweenSpawn * 2 + delay);
            }
        }

        public void SetToStart()
        {
            foreach (var star in _starsAnimations)
                star.SetToStart();
        }
    }
}
