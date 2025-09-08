using System;
using Microsoft.MixedReality.Toolkit.Experimental.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Services.Authorization
{
    public class AppAuthorizationCanvas: MonoBehaviour
    {
        [SerializeField] private Selectable[] buttonsAction;
        [SerializeField] private TMP_InputField InputKey;
        [SerializeField] private TMP_Text ErrorText;
        [SerializeField] private GameObject progressCircle;
        [SerializeField] private NonNativeKeyboard keyboard;
        [SerializeField] private bool alwaysShow;
        
        public event Action OnAppAuthSuccess;
        
        private AuthorizationService _authorization;
        private bool _isKeyValidate;

        public void Show()
        {
            _authorization ??= DI.Single<AuthorizationService>();
            gameObject.SetActive(true);

            _isKeyValidate = !String.IsNullOrEmpty(_authorization.GetSaleKey());
            
            if(_isKeyValidate && !alwaysShow) {

                ButtonState(true);
                OnAppAuthSuccess?.Invoke();
                gameObject.SetActive(false);
            }
        }

        public async void SendKey()
        {
            ErrorText.color = Color.cyan;
            ErrorText.text = "Идет проверка ключа, подождите";
            progressCircle.SetActive(true);
            ButtonState(false);
            
            await _authorization.AuthAppKey(InputKey.text.ToUpper());
            
            progressCircle.SetActive(false);
            ButtonState(true);
            
            if (!String.IsNullOrEmpty(_authorization.GetSaleKey()))
            {
                Debug.Log("Ключ продажи: " + _authorization.GetSaleKey());
                ButtonState(true);
                OnAppAuthSuccess?.Invoke();
                keyboard.gameObject.SetActive(false);
                gameObject.SetActive(false);
            }
            if (!String.IsNullOrEmpty(_authorization.GetError()))
            {
                ErrorText.color = Color.red;
                ErrorText.text = _authorization.GetError();
            }
        }

        private void ButtonState(bool bt_bool){
            foreach (var button in buttonsAction)
            {
                //отключаем\включаем интерактив у кнопок
                button.enabled = bt_bool;
            }
        }
    }
}