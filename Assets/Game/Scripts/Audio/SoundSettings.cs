using System;
using UnityEngine;
using UnityEngine.Audio;
using Zenject;
using GameData;
using Utility;

namespace Audio
{
    public class SoundSettings : MonoBehaviour
    {
        [SerializeField]
        private AudioMixerGroup _mixer;

        private PlayerGameSettings _gameSettings;
        private GlobalEvents _globalEvents;

        public SoundUI SoundUI { get; private set; }
        public SoundSFX SoundSFX { get; private set; }

        [Inject]
        public void Construct(GlobalEvents globalEvents, PlayerGameSettings gameSettings)
        {
            _globalEvents = globalEvents;
            _gameSettings = gameSettings;
        }

        private void Awake()
        {
            SoundUI = GetComponentInChildren<SoundUI>();
            SoundSFX = GetComponentInChildren<SoundSFX>();
        }

        private void Start()
        {
            _globalEvents.OnFirstInteraction += OnFirstInteraction;

            if (_gameSettings.IsReady)
                ApplySoundSettings();
            else
                _gameSettings.OnLoaded += ApplySoundSettings;
        }

        private void ApplySoundSettings()
        {
            _gameSettings.OnLoaded -= ApplySoundSettings;
            //GetComponent<AudioSource>().Play();

            foreach (AudioMixerParameter param in Enum.GetValues(typeof(AudioMixerParameter)))
                SetVolume(param, GetVolume(param));
        }

        private void OnFirstInteraction()
        {
            _globalEvents.OnFirstInteraction -= OnFirstInteraction;
            GetComponent<AudioSource>().Play();
            _globalEvents.OnLostFocus += TurnOffSound;
            _globalEvents.OnGetFocus += TurnOnSound;
            _globalEvents.OnShowAdvt += TurnOffSound;
            _globalEvents.OnEndAdvt += TurnOnSound;
        }

        public void TurnOnSound()
        {
            if (!_globalEvents.IsAdvtShow)
            {
                SetVolume("MasterVolume", GetVolume(AudioMixerParameter.MasterVolume));
            }
        }

        public void TurnOffSound()
        {
            SetVolume("MasterVolume", 0);
        }

        public void SetVolume(string parameterName, float volume)
        {
            _mixer.audioMixer.SetFloat(parameterName, ConvertLinearToDB(volume));
        }

        public void SetVolume(AudioMixerParameter parameter, float volume)
        {
            _mixer.audioMixer.SetFloat(parameter.ToString(), ConvertLinearToDB(volume));
            switch(parameter)
            {
                case AudioMixerParameter.MasterVolume:
                    _gameSettings.Data.MasterVolume = volume; break;
                case AudioMixerParameter.BackgroundVolume:
                    _gameSettings.Data.BackgroundVolume = volume; break;
                case AudioMixerParameter.SFXVolume:
                    _gameSettings.Data.SFXVolume = volume; break;
                case AudioMixerParameter.UIVolume:
                    _gameSettings.Data.UIVolume = volume; break;
            }
        }

        public float GetVolume(AudioMixerParameter parameter)
        {
            return parameter switch
            {
                AudioMixerParameter.MasterVolume => _gameSettings.Data.MasterVolume,
                AudioMixerParameter.BackgroundVolume => _gameSettings.Data.BackgroundVolume,
                AudioMixerParameter.UIVolume => _gameSettings.Data.UIVolume,
                AudioMixerParameter.SFXVolume => _gameSettings.Data.SFXVolume,
                _ => 1,
            };
        }

        /*
        public void Save()
        {
            _mixer.audioMixer.GetFloat("MasterVolume", out var dB);
            _gameSettings.Data.MasterVolume = ConvertDBToLinear(dB);

            _mixer.audioMixer.GetFloat("BackgroundVolume", out dB);
            _gameSettings.Data.BackgroundVolume = ConvertDBToLinear(dB);

            _mixer.audioMixer.GetFloat("UIVolume", out dB);
            _gameSettings.Data.UIVolume = ConvertDBToLinear(dB);

            _mixer.audioMixer.GetFloat("SFXVolume", out dB);
            _gameSettings.Data.SFXVolume = ConvertDBToLinear(dB);

            _gameSettings.Save();
        }
        */
        private float ConvertLinearToDB(float linear)
        {
            return linear <= 0.0001f ? -80f : 20f * Mathf.Log10(linear);
        }

        private float ConvertDBToLinear(float dB)
        {
            return dB <= -80f ? 0f : Mathf.Pow(10, dB / 20f);
        }
    }
}
