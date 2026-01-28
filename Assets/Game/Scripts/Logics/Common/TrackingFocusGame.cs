using UnityEngine;
using Utility;
using Zenject;

namespace GameLogics
{
    public class TrackingFocusGame : MonoBehaviour
    {
        [Inject]
        private GlobalEvents _globalEvents;

        private bool _firstInteractionCaught = false;

        private void Update()
        {
            if(_firstInteractionCaught)
                return;

            if (Input.anyKeyDown || Input.GetMouseButtonDown(0) || Input.touchCount > 0)
            {
                _firstInteractionCaught = true;
                OnFirstInteraction();
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if(_firstInteractionCaught)
                InvokeEvent(hasFocus);
        }

        private void OnApplicationPause(bool pause)
        {
            InvokeEvent(pause);
        }

        private void InvokeEvent(bool hasFocus)
        {
            if (hasFocus)
            {
                _globalEvents.GetFocus();
            }
            else
            {
                _globalEvents.LostFocus();
            }
        }

        private void OnFirstInteraction()
        {
            _firstInteractionCaught = true;
            _globalEvents.FirstInteraction();
        }
    }
}
