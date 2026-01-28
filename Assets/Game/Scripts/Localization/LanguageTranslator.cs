using GameData;
using System;
using System.Collections.Generic;
using System.Text.Json;
using UnityEngine;

namespace LocalizationGame
{
    public class LanguageTranslator
    {
        public event Action OnLanguageChanged;

        public LanguagesEnum CurrentLang { get; private set; }

        private PlayerGameSettings _gameSettings;
        private Dictionary<string, string> _localizedTexts = new();

        public LanguageTranslator(PlayerGameSettings gameSettings) 
        {
            _gameSettings = gameSettings;

            if (_gameSettings.IsReady)
                OnStartGame();
            else
            {
                _gameSettings.OnReady += OnPreStartGame;
                _gameSettings.OnLoaded += OnStartGame;
            }
        }

        private void OnPreStartGame()
        {
            _gameSettings.OnReady -= OnPreStartGame;
            LoadDictionary(_gameSettings.Data.Language);
        }

        private void OnStartGame()
        {
            _gameSettings.OnReady -= OnPreStartGame;
            _gameSettings.OnLoaded -= OnStartGame;
            LoadDictionary(_gameSettings.Data.Language);
        }

        private void LoadDictionary(LanguagesEnum lang)
        {
            if (lang != CurrentLang || _localizedTexts.Count < 1)
            {
                TextAsset jsonFile = Resources.Load<TextAsset>($"LocalizationText/{lang}");
                if (jsonFile == null)
                {
                    Debug.Log($"Language {lang} not found.");
                    jsonFile = Resources.Load<TextAsset>($"LocalizationText/en");
                    
                }

                _localizedTexts = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonFile.text);
                CurrentLang = lang;
            }
        }

        public void SetLanguage(LanguagesEnum lang)
        {
            var langBefore = CurrentLang;

            LoadDictionary(lang);

            if (CurrentLang != langBefore)
            {
                OnLanguageChanged?.Invoke();
                _gameSettings.Data.Language = CurrentLang;
            }
        }

        public string Get(string key)
        {
            if (_localizedTexts.TryGetValue(key, out var value))
                return value;

            Debug.Log($"[Translator] Key {key} not found");
            return string.Empty;
        }
    }
}
