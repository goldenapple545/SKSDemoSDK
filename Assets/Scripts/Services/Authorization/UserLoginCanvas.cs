using System;
using System.Collections;
using System.Linq;
using Microsoft.MixedReality.Toolkit.Experimental.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Services.Authorization
{
    public class UserLoginCanvas: MonoBehaviour
    {
        public System.Action OnLogged;
        
        [SerializeField] public UserRegisterCanvas registerCanvasWindow;
        [SerializeField] Selectable[] Interactables;
        [SerializeField] TMPro.TMP_InputField CodeInput;
        [SerializeField] TMP_Text Error;
        [SerializeField] private NonNativeKeyboard keyboard;
        
        private AuthorizationService _authorization;
        private string _previousCode = String.Empty;

        public void Show(string existCode = null)
        {
            _authorization ??= DI.Single<AuthorizationService>();
            
            CodeInput.text = existCode;
            gameObject.SetActive(true);
            EnableCodeInput();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
        
        public void GoToRegister()
        {
            registerCanvasWindow.Show();
            Hide();
        }
        
        public async void TryLogin()
        {
            DisableInteractables();
            
            var result = await _authorization.ValidateEmailCode(CodeInput.text);
            if (result)
            {
                LoginSuccess();
                return;
            }
    
            ShowError(_authorization.GetError());
        }

        private void DisableInteractables()
        {
            foreach (var interactable in Interactables)
            {
                interactable.interactable = false;
            }
        }
        
        private void ShowError(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                EnableCodeInput();
                return;
            }
            
            Error.text = message;
            CodeInput.gameObject.SetActive(false);
            StartCoroutine(ShowErrorRoutine());
        }

        private IEnumerator ShowErrorRoutine()
        {
            yield return new WaitForSeconds(2f);
            
            EnableCodeInput();
        }

        private void EnableCodeInput()
        {
            EnableInteractables();
            Error.text = null;
            CodeInput.gameObject.SetActive(true);
        }

        private void EnableInteractables()
        {
            foreach (var interactable in Interactables)
            {
                interactable.interactable = true;
            }
        }

        private void LoginSuccess()
        {
            OnLogged?.Invoke();
            keyboard.Close();
            Hide();
        }
        
        void OnEnable()
        {
            foreach(var interactable in Interactables)
            {
                interactable.interactable = true;
            }
            
            CodeInput.onValueChanged.AddListener(HandleCodeChanged);
        }
        
        private void HandleCodeChanged(string text)
        {
            string digitsOnly = new string(text.Where(char.IsDigit).ToArray());

            
            if (digitsOnly.Length == 4 && digitsOnly != _previousCode)
            {
                _previousCode = digitsOnly;
                TryLogin();
            }
        }

        private void OnDisable()
        {
            CodeInput.onValueChanged.RemoveListener(HandleCodeChanged);
        }
    }
}