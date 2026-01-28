
namespace GameData
{
    public class MarathonRoundData : IGameModeData, IRoundData
    {
        private MarathonRoundDataSO _dataOriginal;

        public int AmountNodes { get; set; }
        public int MaxTime { get; set; }

        public MarathonRoundData(MarathonRoundDataSO data)
        {
            _dataOriginal = data;
            Reset();
        }

        public void Reset()
        {
            if (_dataOriginal == null) return;

            AmountNodes = _dataOriginal.AmountNodes;
            MaxTime= _dataOriginal.MaxTime;
        }
    }
}