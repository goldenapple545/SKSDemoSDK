using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
    [RequireComponent(typeof(TMP_InputField))]
    public class InputCaretPositionOverride : MonoBehaviour, IPointerClickHandler, ISelectHandler
    {
        private TMP_InputField _inputField;

        private void Awake()
        {
            _inputField = GetComponent<TMP_InputField>();
        }

        private void LateUpdate()
        {
            if (_inputField.isFocused)
            {
                _inputField.caretPosition = _inputField.text.Length;
                _inputField.selectionAnchorPosition = _inputField.text.Length;
                _inputField.selectionFocusPosition = _inputField.text.Length;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            ForceCaretToEnd();
        }

        public void OnSelect(BaseEventData eventData)
        {
            ForceCaretToEnd();
        }

        private void ForceCaretToEnd()
        {
            _inputField.caretPosition = _inputField.text.Length;
            _inputField.selectionAnchorPosition = _inputField.text.Length;
            _inputField.selectionFocusPosition = _inputField.text.Length;
        }
    }
}