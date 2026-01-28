using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ModalWindow
{
    public class UIModalWindow : MonoBehaviour, IModalWindow
    {
        [Header("Header")]
        [SerializeField]
        protected TextMeshProUGUI _headerText;

        [Header("Content")]
        [SerializeField]
        protected TextMeshProUGUI _contentText;

        [Header("Buttons")]
        [SerializeField]
        protected Button _confirmButton;
        [SerializeField]
        protected Button _declineButton;

        protected Action _onConfirmAction = delegate { };
        protected Action _onDeclineAction = delegate { };

        private void OnEnable()
        {
            if (_confirmButton)
                _confirmButton.onClick.AddListener(Confirm);
            if (_declineButton)
                _declineButton.onClick.AddListener(Decline);
        }

        private void OnDisable()
        {
            _confirmButton.onClick.RemoveListener(Confirm);
            _confirmButton.onClick.RemoveListener(Decline);
        }

        private void Update()
        {
            if (Input.GetKeyUp(KeyCode.Return) || Input.GetKeyUp(KeyCode.KeypadEnter))
                Confirm();
            if (Input.GetKeyUp(KeyCode.Escape))
                Decline();
        }

        public void Show(Action confirmAction, Action declineAction = null)
        {
            _onConfirmAction = confirmAction;
            _onDeclineAction = declineAction;
            gameObject.SetActive(true);
        }

        public void Show(string header, string content, Vector3 position,
                        Action confirmAction, Action declineAction = null)
        {
            _headerText.text = header;
            _contentText.text = content;
            gameObject.transform.position = position;

            _onConfirmAction = confirmAction;
            _onDeclineAction = declineAction;
            gameObject.SetActive(true);
        }

        public void Close()
        {
            if(_headerText != null)
                _headerText.text = "";
            if(_contentText != null)
                _contentText.text = "";

            gameObject.SetActive(false);
        }

        public void Confirm()
        {
            if (_onConfirmAction != null)
                _onConfirmAction.Invoke();
            Close();
        }

        public void Decline()
        {
            if(_onDeclineAction != null )
                _onDeclineAction.Invoke();
            Close();
        }
    }
}
