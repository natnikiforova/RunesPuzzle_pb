using LocalizationGame;

namespace GameData
{
    public class PlayerGameSettingsData
    {
        public float MasterVolume { get; set; }
        public float BackgroundVolume { get; set; }
        public float SFXVolume { get; set; }
        public float UIVolume { get; set; }

        public LanguagesEnum Language { get; set; }
    }
}
