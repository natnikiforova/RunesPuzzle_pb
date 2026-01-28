using GameData;
using System;
using Utility;
using UnityEngine;

namespace GameLogics
{
    public class MarathonRound : IRound, IDisposable
    {
        public event Action OnCreate;
        public event Action OnStart;
        public event Action OnStepMade;
        public event Action OnWin;
        public event Action OnLose;

        private GameTimer _timer;
        private MarathonRoundBuilder _builder;
        private MarathonRoundData _data;

        public Graph CurrentGraph { get; private set; }
        public int CountCross { get; private set; }

        public MarathonRound(MarathonRoundBuilder builder, GameTimer timer)
        {
            _builder = builder;
            _timer = timer;
            _timer.OnFinished += InvokeOnLose;
        }

        public void Dispose()
        {
            _timer.OnFinished -= InvokeOnLose;
        }

        public void Create(IRoundData data)
        {
            CountCross = 0;

            if (data is not MarathonRoundData dataCast)
            {
                Debug.LogError("Invalid data type passed to round creation");
                return;
            }

            _data = dataCast;
            CurrentGraph = _builder.Create(_data, out var countCross);
            CountCross = countCross;

            OnCreate?.Invoke();
        }

        public void Start()
        {
            _timer.StartTimer(_data.MaxTime, 10);
        }

        public void StepMade(int deltaCross)
        {
            CountCross += deltaCross;
            (CountCross > 0 ? OnStepMade : OnWin)?.Invoke();

            if (CountCross < 1)
                _timer.Stop();
        }

        private void InvokeOnLose() => OnLose?.Invoke();

        public Graph GetGraph() => CurrentGraph;
    }
}
