using GameData;
using System;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace UIGame
{
    public class UILevelHUD : UIHUD
    {
        [SerializeField]
        private Button _advtButton;

        [SerializeField]
        private TextMeshProUGUI _levelNumText;

        [Header("StarSlots")]
        [SerializeField]
        private Image _starStep;
        [SerializeField]
        private Image _starComplete;
        [SerializeField]
        private Image _starTime;

        [Header("StarsImage")]
        [SerializeField]
        private Sprite _starAvailable;
        [SerializeField]
        private Sprite _starNotAvailable;
        [SerializeField]
        private Sprite _starReceived;

        private Action _onClickAdvtButtonAction = null;

        protected override void OnEnable()
        {
            base.OnEnable();
            _advtButton.gameObject.SetActive(false);
        }

        private void OnAdvtClick()
        {
            _onClickAdvtButtonAction?.Invoke();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            _advtButton.onClick.RemoveListener(OnAdvtClick);
        }

        public void SetActiveAdvtButton(bool active, bool withAnimation = true, Action onClick = null)
        {
            if (_advtButton.IsActive() != active)
            {
                _advtButton.onClick.RemoveListener(OnAdvtClick);
                //_advtButton.gameObject.SetActive(active);
                _onClickAdvtButtonAction = onClick;

                if (active)
                {
                    _advtButton.gameObject.SetActive(true);
                    _onClickAdvtButtonAction = onClick;
                    _advtButton.onClick.AddListener(OnAdvtClick);
                }
                else
                {
                    if (withAnimation)
                        _advtButton.GetComponent<UIAdvtButton>().DisableWithAnimation();
                    else
                        _advtButton.gameObject.SetActive(false);
                    _onClickAdvtButtonAction = null;
                }
            }
        }

        public void SetLevelInfo(LevelState state)
        {
            _levelNumText.text = (state.Index + 1).ToString();

            _starStep.sprite = state.HasStarStep ? _starReceived : _starAvailable;
            _starComplete.sprite = state.HasStarComplet ? _starReceived : _starAvailable;
            _starTime.sprite = state.HasStarTime ? _starReceived : _starAvailable;
        }

        public void SetAvailableStepStar(bool isAvailable)
        {
            _starStep.sprite = isAvailable ? _starAvailable : _starNotAvailable;
        }

        public void SetAvailableTimeStar(bool isAvailable)
        {
            _starTime.sprite = isAvailable ? _starAvailable : _starNotAvailable;
        }
    }
}
