using System;

namespace Animations
{
    public interface IShowHideAnimation
    {
        public void Show(float delay = 0, Action onShown = null);
        public void Hide(Action onHidden = null);
    }
}
