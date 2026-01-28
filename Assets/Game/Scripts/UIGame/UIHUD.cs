using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Zenject;
using UI;

namespace UIGame
{
    public class UIHUD : MonoBehaviour
    {
        [SerializeField]
        private Button _pauseButton;
        [SerializeField]
        private TextMeshProUGUI _score;

        private LazyInject<UIMainHandler> _uiHandlerLazy;
        protected UIMainHandler _uiHandler;

        [Inject]
        public void OnConstruct(LazyInject<UIMainHandler> uiHandler)
        {
            _uiHandlerLazy = uiHandler;
        }

        private void Start()
        {
            _uiHandler = _uiHandlerLazy.Value;
            GetComponentInChildren<Canvas>().worldCamera = Camera.main;
        }

        protected virtual void OnEnable()
        {
            SetScore(0);
            _pauseButton.onClick.AddListener(OnPauseClick);
        }

        private void OnPauseClick()
        {
            _uiHandler.OnPauseClick();
        }


        protected virtual void OnDisable()
        {
            _pauseButton.onClick.RemoveListener(OnPauseClick);
        }

        public void SetScore(int score)
        {
            _score.text = Mathf.Max(score, 0).ToString();
        }

        public void ShowEndWindow()
        {
            _uiHandler.ShowEndGame();
        }
    }
}
