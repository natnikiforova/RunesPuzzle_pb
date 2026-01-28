
using GameData;

namespace GameLogics
{
    public interface IGameFlow
    {
        public Graph CurrentGraph { get; }
        public void StartRound(IRoundData roundData);
        public void Restart();
        public void Leave();
    }
}
