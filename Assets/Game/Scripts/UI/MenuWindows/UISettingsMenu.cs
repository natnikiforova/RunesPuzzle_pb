using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using Zenject;
using Audio;
using GameData;

namespace UI
{
    public class UISettingsMenu : UIWindow
    {
        [SerializeField]
        private AudioMixerGroup _audioMixer;

        [SerializeField]
        private Button _returnButton;

        [SerializeField]
        private Slider _masterVolumeSlider;
        [SerializeField]
        private Slider _UIVolumeSlider;
        [SerializeField]
        private Slider _SFXVolumeSlider;
        [SerializeField]
        private Slider _musicVolumeSlider;

        [Inject]
        private SoundSettings _soundSettings;
        [Inject]
        private PlayerGameSettings _gameSettings;

        private void OnEnable()
        {
            _returnButton.onClick.AddListener(OnReturnClick);
            _masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
            _musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            _UIVolumeSlider.onValueChanged.AddListener(OnUIVolumeChanged);
            _SFXVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
        }

        private void OnDisable()
        {
            _returnButton.onClick.RemoveListener(OnReturnClick);
            _masterVolumeSlider.onValueChanged.RemoveListener(OnMasterVolumeChanged);
            _musicVolumeSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);
            _UIVolumeSlider.onValueChanged.RemoveListener(OnUIVolumeChanged);
            _SFXVolumeSlider.onValueChanged.RemoveListener(OnSFXVolumeChanged);
        }

        protected override void Start()
        {
            base.Start();

            _masterVolumeSlider.value = _soundSettings.GetVolume(AudioMixerParameter.MasterVolume);
            _musicVolumeSlider.value = _soundSettings.GetVolume(AudioMixerParameter.BackgroundVolume);
            _UIVolumeSlider.value = _soundSettings.GetVolume(AudioMixerParameter.UIVolume);
            _SFXVolumeSlider.value = _soundSettings.GetVolume(AudioMixerParameter.SFXVolume);
        }

        private void OnReturnClick()
        {
            _handler.OnReturnClick();
            _gameSettings.Save();
        }

        private void OnMasterVolumeChanged(float value)
        {   
            _soundSettings.SetVolume(AudioMixerParameter.MasterVolume, value);
        }

        private void OnMusicVolumeChanged(float value)
        {
            _soundSettings.SetVolume(AudioMixerParameter.BackgroundVolume, value);
        }
        private void OnUIVolumeChanged(float value)
        {
            _soundSettings.SetVolume(AudioMixerParameter.UIVolume, value);
        }
        private void OnSFXVolumeChanged(float value)
        {
            _soundSettings.SetVolume(AudioMixerParameter.SFXVolume, value);
        }
    }
}
