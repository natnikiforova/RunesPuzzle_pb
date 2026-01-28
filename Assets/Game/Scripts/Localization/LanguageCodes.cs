using UnityEngine;

namespace LocalizationGame
{
    public enum LanguagesEnum
    {
        en = 0,
        ru = 1,
        tr = 2
    }

    public static class LanguageCodes
    {
        public static LanguagesEnum SystemLanguageToEnum(SystemLanguage lang)
        {
            switch (lang)
            {
                case SystemLanguage.Russian: return LanguagesEnum.ru;
                case SystemLanguage.English: return LanguagesEnum.en;
                case SystemLanguage.Turkish: return LanguagesEnum.tr;
                default: return LanguagesEnum.en; 
            }
        }
    }
}
