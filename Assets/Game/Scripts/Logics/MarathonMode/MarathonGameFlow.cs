using UIGame;
using GameData;
using Utility;
using StorageService;

namespace GameLogics
{
    public class MarathonGameFlow : GameplayFlow<MarathonRound>
    {
        private UIPlayingField _field;
        private UIHUD _uiHUD;
        private MarathonRoundData _data;

        private IGameStorage _storage;

        public int Record { get; private set; } = new();
        public int CurrentScore { get; private set; }
        public bool HasRecord { get; private set; } = false;

        public MarathonGameFlow(IGameStorage storage, MarathonRoundDataSO data, MarathonRound round, UIRound uiRound, GlobalEvents eventSystem) : base(round, uiRound, eventSystem)
        {
            _field = uiRound.PlayingField;
            _uiHUD = uiRound.HUD;
            _data = new MarathonRoundData(data);
            _storage = storage;
            _storage.LoadMarathonScope(data =>
            {
                Record = data;
                _eventSystem.GameModeDataLoaded();
            });
        }

        protected override void OnInitialize()
        {
#if YANDEX_BUILD
            _analytics.LogModeEnter("Marathon");
#endif
        }

        public void StartMarathon()
        {
            _data.Reset();
            CurrentScore = 0;
            HasRecord = false;

            _uiHUD.SetScore(CurrentScore);
            StartRound(_data);

#if YANDEX_BUILD
            _analytics.LogMarathonStart();
#endif
        }

        public override void Restart()
        {
            StartMarathon();


#if YANDEX_BUILD
            _analytics.LogMarathonRestart(CurrentScore);
#endif
        }

        public override void Leave()
        {
            base.Leave();

#if YANDEX_BUILD
            _analytics.LogMarathonLeft(CurrentScore);
#endif
        }

        protected override void OnWin()
        {
            base.OnWin();
            CurrentScore++;

            if (_data.AmountNodes < 100)
            {
                _data.AmountNodes++;

                if (CurrentScore > 2)
                    _data.MaxTime += 5;
            }

            if (Record < CurrentScore)
                _storage.SaveMarathonScope(CurrentScore);

            _uiHUD.SetScore(CurrentScore);
            _field.DoWinAnimation(() =>
            {
                _uiRound.RoundBuilder.SetVisibleElements(false);
                StartRound(_data);
            });
        }

        protected override void OnLose()
        {
            base.OnLose();
            if (Record < CurrentScore)
            {
                Record = CurrentScore;
                HasRecord = true;
                _storage.SaveMarathonScope(Record);
            }

            _uiHUD.ShowEndWindow();

#if YANDEX_BUILD
            _analytics.LogMarathonEnd(CurrentScore);
#endif
        }
    }
}
