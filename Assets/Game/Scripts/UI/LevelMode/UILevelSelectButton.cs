using UnityEngine;
using UnityEngine.UI;
using GameData;
using TMPro;
using System.Collections.Generic;

namespace UI
{
    public class UILevelSelectButton : MonoBehaviour
    {
        [Header("Level")]
        [SerializeField]
        private TextMeshProUGUI _levelNumberText;

        [Header("Stars")]
        [SerializeField]
        private Image _starsBackground;
        [SerializeField]
        private List<Image> _stars;
        [SerializeField]
        private Sprite _hasStar;
        [SerializeField]
        private Sprite _noStar;

        private int _levelNumber;
        private Button _button;
        private UILevelStartWindow _parentWindow;
    
        private Color32 _lockColor = new(200, 200, 200, 128);
        private Color32 _unlockColor = new(255, 255, 255, 255);

        public void Initialize(UILevelStartWindow parentWindow, int levelNumber)
        {
            _levelNumberText.text = (levelNumber + 1).ToString();
            _levelNumber = levelNumber;
            _parentWindow = parentWindow;
        }

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        private void OnEnable()
        {            
            _button.onClick.AddListener(OnButtonClick);
        }

        private void OnButtonClick()
        {
            _parentWindow.OnLevelClick(_levelNumber);
        }

        public void Refresh(LevelState levelInfo)
        {
            if (levelInfo.IsAvailable)
            {
                _button.interactable = true;
                _starsBackground.color = _unlockColor;
                SetStarsState(levelInfo);
            }
            else
            {
                _button.interactable = false;
                _starsBackground.color = _lockColor;
            }
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnButtonClick);
        }

        private void SetStarsState(LevelState levelInfo)
        {
            _stars[0].sprite = levelInfo.HasStarTime ? _hasStar : _noStar;
            _stars[1].sprite = levelInfo.HasStarComplet ? _hasStar : _noStar;
            _stars[2].sprite = levelInfo.HasStarStep ? _hasStar : _noStar;
        }
    }
}