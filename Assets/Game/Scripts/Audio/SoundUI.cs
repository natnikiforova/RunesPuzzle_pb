using UnityEngine;

namespace Audio
{
    public class SoundUI : MonoBehaviour
    {
        #region Fields
        [Header("AudioSources")]
        [SerializeField]
        private AudioSource _audioSourceButton;
        [SerializeField]
        private AudioSource _audioSourceEffect;

        #region Sounds
        [Header("Sounds")]
        [SerializeField]
        private AudioClip _sceneTransition;

        [Space(10)]
        [SerializeField]
        private AudioClip _buttonClick;
        [SerializeField]
        private AudioClip _buttonHover;
        [SerializeField]
        private AudioClip _buttonAdvtShow;
        [SerializeField]
        private AudioClip _buttonAdvtHide;

        [Space(10)]
        [SerializeField]
        private AudioClip _panelOpen;
        [SerializeField]
        private AudioClip _panelClose;

        [Space(10)]
        [SerializeField]
        private AudioClip _starSpawn;
        [SerializeField]
        private AudioClip _winRound;
        #endregion
        #endregion

        public void OnButtonClick() => _audioSourceButton.PlayOneShot(_buttonClick);
        public void OnButtonHover() => _audioSourceButton.PlayOneShot(_buttonHover);
        public void OnButtonAdvtShow() => _audioSourceButton.PlayOneShot(_buttonAdvtShow);
        public void OnButtonAdvtHide() => _audioSourceButton.PlayOneShot(_buttonAdvtHide);
        public void OnSceneTransition() => _audioSourceEffect.PlayOneShot(_sceneTransition);
        public void OnWindowShow() => _audioSourceEffect.PlayOneShot(_panelOpen);
        public void OnWindowHide() => _audioSourceEffect.PlayOneShot(_panelClose);
        public void OnStarSpawn() => _audioSourceEffect.PlayOneShot(_starSpawn);
        public void OnWinRound() => _audioSourceEffect.PlayOneShot(_winRound);
    }
}
