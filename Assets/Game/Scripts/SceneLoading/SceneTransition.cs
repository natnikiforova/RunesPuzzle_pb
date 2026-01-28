using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using Zenject;
using Audio;
using Utility;
using System;

namespace SceneLoading
{
    public class SceneTransition : MonoBehaviour
    {
        [SerializeField]
        private Image _transitionImage;

        [SerializeField]
        private float _transitionTime = 1f;

        [SerializeField]
        private float _minTransitionTime = 0.2f;

        private string _propertyNameMaterial = "_Progress";
        private Material _transitionMaterial;

        private AsyncOperation _loadingSceneOperation;
        private SoundUI _sound;
        private GlobalEvents _globalEvents;

#if UNITY_EDITOR
        public SceneType LaunchedScene { get; private set; } = SceneType.Bootstrap;
#endif

        [Inject]
        private void Construct(SoundUI sound, GlobalEvents globalEvents)
        {
            _sound = sound;
            _globalEvents = globalEvents;
        }

        private void Awake()
        {
            _transitionMaterial = _transitionImage.material;
            _transitionMaterial.SetFloat(_propertyNameMaterial, 1);
#if UNITY_EDITOR
            LaunchedScene = (SceneType)SceneManager.GetActiveScene().buildIndex;
#endif
        }

        public void SwitchToScene(SceneType scene)
        {
            Time.timeScale = 1;
            _globalEvents.ResetGameScene();
            StartCoroutine(LoadScene(scene));
        }

        private IEnumerator LoadScene(SceneType scene)
        {
            _transitionImage.raycastTarget = true;
            _loadingSceneOperation = SceneManager.LoadSceneAsync((int)scene);
            _loadingSceneOperation.allowSceneActivation = false;

            yield return Fade(0);
            yield return new WaitForSecondsRealtime(_minTransitionTime);

            while (_loadingSceneOperation.progress < 0.9f)
                yield return null;

            _loadingSceneOperation.allowSceneActivation = true;
            yield return null;

            if(scene != SceneType.StartMenu)
                yield return WaitForDataAndUI();

            yield return Fade(1);
            _transitionImage.raycastTarget = false;
            _globalEvents.SceneLoaded();
        }

        private IEnumerator WaitForDataAndUI()
        {
            if (_globalEvents.IsGameModeDataReady)
                yield break;

            bool ready = true;
            Action onReady = () => ready = true;
            _globalEvents.OnGameModeDataLoaded += onReady;

            yield return new WaitUntil(() => ready);

            _globalEvents.OnGameModeDataLoaded -= onReady;
        }

        private IEnumerator Fade(float targetAlpha)
        {
            float elapsedTime = 0f;
            float startAlpha = _transitionMaterial.GetFloat(_propertyNameMaterial);

            _sound.OnSceneTransition();

            while (elapsedTime <= _transitionTime)
            {
                elapsedTime += Time.unscaledDeltaTime;
                float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / _transitionTime);
                _transitionMaterial.SetFloat(_propertyNameMaterial, newAlpha);
                yield return null;
            }
            _transitionMaterial.SetFloat(_propertyNameMaterial, targetAlpha);
        }
    }
}
