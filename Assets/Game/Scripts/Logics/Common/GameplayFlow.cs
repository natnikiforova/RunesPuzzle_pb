using Game.Yandex;
using GameData;
using System;
using UIGame;
using Utility;
using Zenject;
using AnalyticsService;

namespace GameLogics
{
    public abstract class GameplayFlow<TRound> : IGameFlow, IInitializable, IDisposable where TRound : IRound 
    {
        protected TRound _round;
        protected UIRound _uiRound;
        protected GlobalEvents _eventSystem;

        public GameMode CurrentGameMode { get; private set; }

        public Graph CurrentGraph => _round.CurrentGraph;

#if YANDEX_BUILD
        [Inject]
        protected YandexService _yandexService;
        [Inject]
        protected IAnalyticsService _analytics;
#endif

        public GameplayFlow(TRound round, UIRound uiRound, GlobalEvents eventSystem)
        {
            _round = round;
            _uiRound = uiRound;
            _eventSystem = eventSystem;

            _round.OnWin += OnWin;
            _round.OnLose += OnLose;
            _eventSystem.OnNodeMoved += StepRound;
        }

        public void Initialize()
        {
            OnInitialize();
        }

        protected abstract void OnInitialize();

        public virtual void StartRound(IRoundData roundData)
        {
            _eventSystem.GameplayStart();
            _round.Create(roundData);
            _uiRound.RoundBuilder.Build(_round.GetGraph());
            _round.Start();
        }

        public abstract void Restart();

        public virtual void Leave()
        {
            _eventSystem.GameplayStop();
        }

        protected void StepRound(int deltaCross)
        {
            _round.StepMade(deltaCross);
        }

        protected virtual void OnWin()
        {
            _eventSystem.GameplayStop();
        }

        protected virtual void OnLose()
        {
            _eventSystem.GameplayStop();
        }

        public void Dispose()
        {
            OnDispose();
        }

        protected virtual void OnDispose()
        {
            _eventSystem.GameplayStop();
            _round.OnWin -= OnWin;
            _round.OnLose -= OnLose;
            _eventSystem.OnNodeMoved -= StepRound;
            _round.Dispose();

#if YANDEX_BUILD
            _analytics.LogModeExit();
#endif
        }
    }
}
