using System;
using LocalizationGame;
using StorageService;
using Utility;
using UnityEngine;

namespace Game.Yandex
{
    public class YandexService
    {
        public event Action OnYsdkReady = delegate { };
        public event Action OnAuthorizePlayer = delegate { };

        private YandexBridge _yandexBridge;
        private YandexStorageService _yandexStorage;

        public bool IsYsdkReady { get; private set; } = false;
        public bool IsPlayerAuthorized { get; private set; } = false;

        private GlobalEvents _globalEvents;
        private Action _endAdvtCallback = null;

        public YandexService(YandexBridge yandexBridge, GlobalEvents globalEvents, IGameStorage yandexStorage)
        {
            _yandexBridge = yandexBridge;
            _yandexStorage = yandexStorage as YandexStorageService;
            _globalEvents = globalEvents;
            _globalEvents.OnSceneLoaded += ReportGameReady;

            if (_yandexBridge.IsYsdkReady == false)
                _yandexBridge.OnYsdkReady += OnYsdkInit;
            else
                OnYsdkInit(_yandexBridge.IsPlayerAuthorized);
        }

        private void OnYsdkInit(bool isPlayerAuthorized)
        {
            IsYsdkReady = true;
            IsPlayerAuthorized = isPlayerAuthorized;
            if(OnYsdkReady != null)
                OnYsdkReady.Invoke();
            _yandexBridge.OnYsdkReady -= OnYsdkInit;
        }

        private void AuthorizePlayer(bool isPlayerAuthorized)
        {
            IsPlayerAuthorized = isPlayerAuthorized;
            if(OnAuthorizePlayer != null)
                OnAuthorizePlayer.Invoke();
            _yandexBridge.OnAuthorizePlayer -= AuthorizePlayer;
        }
        public void ReportGameReady()
        {
            _yandexBridge.ReportGameReady();
            _globalEvents.OnSceneLoaded -= ReportGameReady;
            _globalEvents.OnGameplayStart += ReportGameplayStart;
        }

        private void ReportGameplayStart()
        {
            _yandexBridge.ReportGameplayStart();
            _globalEvents.OnGameplayStart -= ReportGameplayStart;
            _globalEvents.OnGameplayStop += ReportGameplayStop;
            _globalEvents.OnPauseChanged += ReportGameplayPause;
        }
        private void ReportGameplayStop()
        {
            _yandexBridge.ReportGameplayStop();
            _globalEvents.OnGameplayStop -= ReportGameplayStop;
            _globalEvents.OnGameplayStart += ReportGameplayStart;
            _globalEvents.OnPauseChanged -= ReportGameplayPause;
        }

        private void ReportGameplayPause(bool isPause)
        {
            if (isPause)
                _yandexBridge.ReportGameplayStop();
            else
                _yandexBridge.ReportGameplayStart();
        }

        public void TryAuthorizePlayer()
        {
            _yandexBridge.OnAuthorizePlayer += AuthorizePlayer;
            _yandexBridge.TryAuthorizePlayer();
        }

        public LanguagesEnum GetLanguage()
        {
            string lang = _yandexBridge.GetLanguage();
            bool resultParse = Enum.TryParse(lang, out LanguagesEnum langEnum);
            return resultParse ? langEnum : LanguagesEnum.en;
        }

        public void ShowFullscreenAdvt(Action callback)
        {
            SubscribeToEndAdvt(callback);
            _globalEvents.ShowAdvt();
            _yandexBridge.ShowFullscreenAdv();
        }

        public void ShowRewardedVideo(Action callback)
        {
            SubscribeToEndAdvt(callback);
            _globalEvents.ShowAdvt();
            _yandexBridge.ShowRewardedAdv();
        }

        public void TransferProgress()
        {
            _yandexStorage.TransferProgressFromLocalToCloud();
        }

        public void ClearData()
        {
            _yandexBridge.ClearAllData();
        }

        private void HandleEndAdvt()
        {
            _yandexBridge.OnAdvtEndedEvent -= HandleEndAdvt;
            _globalEvents.EndAdvt();
            Debug.Log("EndAdvt");
            _endAdvtCallback?.Invoke();
            _endAdvtCallback = null;
        }

        private void SubscribeToEndAdvt(Action callback)
        {
            _yandexBridge.OnAdvtEndedEvent -= HandleEndAdvt;
            _yandexBridge.OnAdvtEndedEvent += HandleEndAdvt;
            _endAdvtCallback = callback;
        }
    }
}
