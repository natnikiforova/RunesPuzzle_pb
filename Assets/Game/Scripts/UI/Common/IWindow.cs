using System;

namespace UI
{
    public interface IWindow
    {
        public void Show(float delay = 0, Action onShown = null);
        public void Hide(Action onHidden = null);
        public void SetActive(bool active);
    }
}
