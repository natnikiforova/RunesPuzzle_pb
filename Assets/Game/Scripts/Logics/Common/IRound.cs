using GameData;
using System;

namespace GameLogics
{
    public interface IRound
    {
        public event Action OnCreate;
        public event Action OnStart;
        public event Action OnStepMade;
        public event Action OnWin;
        public event Action OnLose;

        public Graph CurrentGraph { get; }
        public int CountCross { get; }

        public void Create(IRoundData data);
        public void Start();
        public void StepMade(int newCountCross);
        public Graph GetGraph();
        public void Dispose();
    }
}
