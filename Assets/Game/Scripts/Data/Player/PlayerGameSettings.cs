using System;
using Zenject;
using StorageService;

#if !YANDEX_BUILD
using LocalizationGame;
using UnityEngine;
#endif

#if YANDEX_BUILD
using Game.Yandex;
#endif

namespace GameData
{
    public class PlayerGameSettings
    {
        public event Action OnLoaded = delegate { };
        public event Action OnReady = delegate { };
        public bool IsReady = false;

        [Inject]
        private IGameStorage _storage;

#if YANDEX_BUILD
        [Inject]
        private YandexService _yandex;
#endif

        public PlayerGameSettingsData Data { get; private set; } = new();

        public void Load() 
        {
            _storage.LoadGameSettings((settings) =>
            {
                if (settings == null)
                {
                    SetDefault();
                    //Save();
                }
                else
                    Data = settings;

                OnLoaded?.Invoke();
                IsReady = true;
            });
        }

        public void Save() 
        {
            _storage.SaveGameSettings(Data);
        }

        public void SetDefault()
        {
            Data.MasterVolume = 1.0f;
            Data.BackgroundVolume = 1.0f;
            Data.SFXVolume = 1.0f;
            Data.UIVolume = 1.0f;

#if YANDEX_BUILD
            Data.Language = _yandex.GetLanguage();
#else
            Data.Language = LanguageCodes.SystemLanguageToEnum(Application.systemLanguage);
#endif
            OnReady?.Invoke();
            IsReady = true;
        }
    }
}
