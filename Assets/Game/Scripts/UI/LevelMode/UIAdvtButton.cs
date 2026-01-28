using Animations;

namespace UI
{
    public class UIAdvtButton : UIButton
    {
        private ActiveAnimation _activeAnimation;

        private void Awake()
        {
            _activeAnimation = GetComponent<ActiveAnimation>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            _activeAnimation.PlayForward();
            _audio.OnButtonAdvtShow();
        }

        public void DisableWithAnimation()
        {
            _audio.OnButtonAdvtHide();
            _activeAnimation.PlayBackward(0, () => gameObject.SetActive(false));
        }
    }
}
