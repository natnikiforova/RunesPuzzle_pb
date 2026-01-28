using System;
using TMPro;
using UnityEngine;
using Animations;

namespace Utility
{
    public class GameTimer : MonoBehaviour
    {
        public event Action<float> OnChanged;
        public event Action OnFinished;

        [SerializeField]
        private TextMeshProUGUI _textBox;
        [SerializeField]
        private bool _isRunningOutColor = false;
        private bool _isRunning = false;

        private Color32 _idleColor = Color.white;
        private Color32 _runningOutColor = new (180, 0, 50, 255);
        private ScaleAnimation _animation;

        private float _runningOut;
        private int _lastTimeInSecond;
        private float _duration;

        public float RemainingDuration { get; private set; }
        public bool IsFinished { get; private set; } = true;

        private void Awake()
        {
            _animation = _textBox.GetComponent<ScaleAnimation>();
        }

        private void Update()
        {
            if (!_isRunning)
                return;

            RemainingDuration -= Time.deltaTime;
            if (RemainingDuration > 0)
            {
                var timeInSeconds = Mathf.FloorToInt(RemainingDuration);
                if (timeInSeconds < _lastTimeInSecond)
                {
                    _lastTimeInSecond = timeInSeconds;
                    OnChanged?.Invoke(RemainingDuration);

                    UpdateDisplay();
                }
            }
            else
                EndTimer();
        }

        public void StartTimer(int duration, int runningOut = -1)
        {
            RemainingDuration = duration;
            _duration = duration;
            _runningOut = runningOut;
            _lastTimeInSecond = duration;
            _isRunning = true;
            IsFinished = false;
            _textBox.color = _idleColor;
        }

        public string GetPassedTime()
        {
            return FormatTime(_duration - RemainingDuration);
        }

        public void Stop() => _isRunning = false;
        public void Pause() => _isRunning = false;
        public void Resume() => _isRunning = true;

        private string FormatTime(float time)
        {
            int minutes = Mathf.FloorToInt(time / 60);
            int seconds = Mathf.FloorToInt(time % 60);

            return string.Format("{0:00}:{1:00}", minutes, seconds);
        }

        private void EndTimer()
        {
            _isRunning = false;
            IsFinished = true;
            OnFinished?.Invoke();
        }

        private void UpdateDisplay()
        {
            if (_textBox != null)
                _textBox.text = FormatTime(RemainingDuration);

            if (RemainingDuration < _runningOut)
            {
                if(_isRunningOutColor)
                    _textBox.color = _runningOutColor;
                _animation?.PlayForward(0, () => _animation.PlayBackward());
            }
        }
    }
}
