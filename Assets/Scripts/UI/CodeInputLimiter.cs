using System.Linq;
using TMPro;
using UnityEngine;

namespace UI
{
    [RequireComponent(typeof(TMP_InputField))]
    public class CodeInputLimiter : MonoBehaviour
    {
        [SerializeField] private TMP_InputField inputField;

        private const int MaxLength = 4;
        private bool _isUpdating;

        private void Awake()
        {
            if (!inputField) inputField = GetComponent<TMP_InputField>();

            inputField.characterLimit = MaxLength;
            inputField.contentType = TMP_InputField.ContentType.Standard;

            inputField.onValueChanged.AddListener(OnInputChanged);

            UpdateDisplayedText("");
        }

        private void OnInputChanged(string userInput)
        {
            if (_isUpdating) return;

            string digitsOnly = new string(userInput.Where(char.IsDigit).ToArray());

            if (digitsOnly.Length > MaxLength)
                digitsOnly = digitsOnly.Substring(0, MaxLength);

            UpdateDisplayedText(digitsOnly);
        }

        private void UpdateDisplayedText(string digits)
        {
            _isUpdating = true;
            
            string displayText = FormatDigitsWithPlaceholders(digits);
            inputField.text = displayText;
            
            inputField.stringPosition = displayText.IndexOf('—') >= 0
                ? displayText.IndexOf('—')
                : displayText.Length;

            _isUpdating = false;
        }

        private string FormatDigitsWithPlaceholders(string digits)
        {
            string result = "";
            for (int i = 0; i < MaxLength; i++)
            {
                if (i < digits.Length)
                    result += digits[i];
                else
                    result += "—";
            }

            return result;
        }
    }
}