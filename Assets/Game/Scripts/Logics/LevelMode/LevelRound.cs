using GameData;
using UnityEngine;
using System;
using Utility;

namespace GameLogics
{
    public class LevelRound : IRound
    {
        public event Action OnCreate;
        public event Action OnStart;
        public event Action OnStepMade;
        public event Action OnWin;
        public event Action OnLose;

        public event Action OnTimeEnded;
        public event Action OnStepEnded;

        private LevelRoundBuilder _builder;
        private GameTimer _timer;
        private int _maxTime;

        public int CountCross { get; private set; }
        public LevelState State { get; private set; }
        public int LeftStep { get; private set; }

        public Graph CurrentGraph { get; private set; }

        public LevelRound(LevelRoundBuilder builder, GameTimer timer)
        {
            _builder = builder;
            _timer = timer;
        }

        public void Create(IRoundData data) 
        {
            if (data is not LevelRoundDataSO leveldata)
                return;

            CountCross = 0;
            CurrentGraph = _builder.Create(leveldata, out var countCross);
            CountCross = countCross;

            OnCreate?.Invoke();

            LeftStep = leveldata.MaxSteps;
            _maxTime = leveldata.MaxTime;

            State = new LevelState();
            State.IsAvailable = true;
        }

        public void StepMade(int deltaCross)
        {
            CountCross += deltaCross;

            if (CountCross > 0)
            {
                LeftStep--;
                OnStepMade?.Invoke();

                if(LeftStep < 1)
                    OnStepEnded?.Invoke();
            }
            else
            {
                _timer.Stop();
#if UNITY_EDITOR
                Debug.Log(_timer.GetPassedTime());
                Debug.Log(LeftStep);
#endif
                State.HasStarComplet = true;
                State.HasStarStep = LeftStep > 0;
                State.HasStarTime = !_timer.IsFinished;

                OnWin?.Invoke();
            }
        }

        public void Start()
        {
            _timer.StartTimer(_maxTime, 5);
            OnStart?.Invoke();

            _timer.OnFinished += OnTimeFinished;
        }

        public void AddSteps(int count)
        {
            LeftStep += count;
        }

        public Graph GetGraph() => CurrentGraph;

        public void Dispose()
        {
            _timer.OnFinished -= OnTimeFinished;
        }

        private void OnTimeFinished()
        {
            OnTimeEnded?.Invoke();
        }
    }
}
