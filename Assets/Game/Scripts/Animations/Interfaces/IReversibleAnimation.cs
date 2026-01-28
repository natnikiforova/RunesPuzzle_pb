using System;

namespace Animations
{
    public interface IReversibleAnimation
    {
        public void PlayForward(float delay = 0f, Action callback = null);
        public void PlayBackward(float delay = 0f, Action callback = null);
    }
}
