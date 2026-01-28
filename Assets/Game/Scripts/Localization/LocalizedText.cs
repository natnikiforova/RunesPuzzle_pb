using TMPro;
using UnityEngine;
using Zenject;

namespace LocalizationGame
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class LocalizedText : MonoBehaviour
    {
        [Inject]
        private LanguageTranslator _translator;

        [SerializeField]
        private string _key;
        private string _runtimeKey;
        private TextMeshProUGUI _textComponent;

        private void Awake()
        {
            _textComponent = GetComponent<TextMeshProUGUI>();

            if (string.IsNullOrEmpty(_runtimeKey))
                _runtimeKey = _key;
        }

        private void OnEnable()
        {
            _translator.OnLanguageChanged += UpdateText;
            UpdateText();
        }

        private void OnDisable()
        {
            _translator.OnLanguageChanged -= UpdateText;
        }

        private void UpdateText()
        {
            if (_runtimeKey != "empty_text")
            {
                var translation = _translator.Get(_runtimeKey);
                if (!string.IsNullOrEmpty(translation))
                    _textComponent.text = translation;
            }
        }

        public void SetKey(string key)
        {
            var translation = _translator.Get(key);
            if (!string.IsNullOrEmpty(translation))
            {
                _runtimeKey = key;
            }
        }
    }
}
