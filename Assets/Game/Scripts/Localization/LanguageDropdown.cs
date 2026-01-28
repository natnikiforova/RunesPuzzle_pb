using TMPro;
using UnityEngine;
using Zenject;

namespace LocalizationGame
{
    public class LanguageDropdown : MonoBehaviour
    {
        private TMP_Dropdown _dropdown;

        [Inject]
        private LanguageTranslator _translator;

        private void Awake()
        {
            _dropdown = GetComponent<TMP_Dropdown>();
        }

        private void Start()
        {
            _dropdown.value = (int)_translator.CurrentLang;
        }

        private void OnEnable()
        {
            _dropdown.onValueChanged.AddListener(OnLanguageChanged);
        }

        private void OnDisable()
        {
            _dropdown.onValueChanged.RemoveListener(OnLanguageChanged);
        }

        private void OnLanguageChanged(int index)
        {
            _translator.SetLanguage((LanguagesEnum)index);
        }
    }
}
