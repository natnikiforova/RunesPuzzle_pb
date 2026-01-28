using UIGame;
using System.Linq;
using GameData;
using System.Collections.Generic;
using Utility;
using UnityEngine;

namespace GameLogics
{
    public class LevelGameFlow : GameplayFlow<LevelRound>
    {
#if YANDEX_BUILD
        private int _attemptsPlayed = 0;
        private int _attemptsBeforeAdvt = 2;
        private bool _canAdvertisingOffer = true;
#endif
        private LevelsData _data;
        private UILevelHUD _hud;

        public IReadOnlyList<LevelState> LevelStates => _data.LevelStates;
        public LevelState CurrentLevel { get; private set; }
        public bool IsAdvtNextRound { get; private set; } = false;

        public LevelGameFlow(LevelRound round, UIRound uiRound, LevelsData data, GlobalEvents eventSystem) : base(round, uiRound, eventSystem)
        {
            _data = data;
            _round.OnStepMade += OnStep;
            _round.OnTimeEnded += TimeEnded;
            _round.OnStepEnded += StepEnded;
            _hud = uiRound.HUD as UILevelHUD;
        }

        protected override void OnInitialize()
        {
#if YANDEX_BUILD
            _analytics.LogModeEnter("Levels");
#endif
        }

        private void StartLevel(int levelNumber)
        {
#if YANDEX_BUILD
            _canAdvertisingOffer = true;
            _analytics.LogLevelStart(levelNumber);
            _hud.SetActiveAdvtButton(false, false);
#endif
            CurrentLevel = LevelStates.ElementAt(levelNumber).Clone();
            StartRound(_data.LevelsConfig.Levels.ElementAt(levelNumber));
            _hud.SetScore(_round.LeftStep);
            _hud.SetLevelInfo(CurrentLevel);
        }

        public void SelectLevel(int levelNumber)
        {
#if YANDEX_BUILD
           /* _attemptsPlayed++;
            if (_attemptsPlayed > _attemptsBeforeAdvt)
            {
                _yandexService.ShowFullscreenAdvt(() => StartLevel(levelNumber));
                _attemptsPlayed = 0;
                return;
            }*/

            if(IsAdvtNextRound)
            {
                _yandexService.ShowFullscreenAdvt(() => StartLevel(levelNumber));
                _attemptsPlayed = 0;
                IsAdvtNextRound = _attemptsPlayed > _attemptsBeforeAdvt;
                return;
            }
            else
            {
                _attemptsPlayed++;
                IsAdvtNextRound = _attemptsPlayed > _attemptsBeforeAdvt;
            }
#endif
            StartLevel(levelNumber);
        }

        public override void Restart()
        {
            SelectLevel(CurrentLevel.Index);

#if YANDEX_BUILD
            _analytics.LogLevelRestart(CurrentLevel.Index);
#endif
        }

        public void OnStep()
        {
            if(_round.LeftStep >= 0)
                _hud.SetScore(_round.LeftStep);

#if YANDEX_BUILD
            TryOfferAdvt();
#endif
        }

        public void TimeEnded()
        {
            if (!CurrentLevel.HasStarTime)
            {
                _hud.SetAvailableTimeStar(false);
            }
        }

        public void StepEnded()
        {
            if (!CurrentLevel.HasStarStep)
            {
                _hud.SetAvailableStepStar(false);
            }
        }

        protected override void OnWin()
        {
            base.OnWin();

            var currentIndex = CurrentLevel.Index;
            CurrentLevel.CopyFrom(_round.State);

            if (!CurrentLevel.Equal(_data.LevelStates[currentIndex]))
            {
                _data.LevelStates[currentIndex].Merge(_round.State);

                if (currentIndex != LevelStates.Count - 1)
                    _data.LevelStates[CurrentLevel.Index + 1].IsAvailable = true;
                _data.Save();
            }
            _hud.ShowEndWindow();

#if YANDEX_BUILD
            _analytics.LogLevelComplete(currentIndex);
            _analytics.LogLevelStar(currentIndex, _data.LevelStates[currentIndex]);
#endif
        }

        public bool HasNextLevel()
        {
            return CurrentLevel.Index < LevelStates.Count - 1;
        }

        public override void Leave()
        {
            base.Leave();


#if YANDEX_BUILD
            _analytics.LogLevelLeft(CurrentLevel.Index);
#endif
        }

        protected override void OnDispose()
        {
            _round.OnStepMade -= OnStep;
            _round.OnTimeEnded -= TimeEnded;
            _round.OnStepEnded -= StepEnded;
            base.OnDispose();
        }

#if YANDEX_BUILD
        private void TryOfferAdvt()
        {
            if (_canAdvertisingOffer)
            {
                if (_round.LeftStep == 0)
                {
                    _hud.SetActiveAdvtButton(true, true, () => _yandexService.ShowRewardedVideo(OnEndRewardedAdvt));
                }
                else if (_round.LeftStep < 0)
                {
                    _hud.SetActiveAdvtButton(false);
                    _canAdvertisingOffer = false;
                }
            }

        }

        private void OnEndRewardedAdvt()
        {
            _canAdvertisingOffer = false;
            _round.AddSteps(5);
            _hud.SetScore(_round.LeftStep);
            _hud.SetAvailableStepStar(true);
            _hud.SetActiveAdvtButton(false);

        }
#endif
    }
}
