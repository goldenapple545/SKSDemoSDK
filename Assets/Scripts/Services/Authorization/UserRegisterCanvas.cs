using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utilities;

namespace Services.Authorization
{
    public class UserRegisterCanvas: MonoBehaviour
    {
        [SerializeField] UserLoginCanvas loginCanvasWindow;
        [SerializeField] Selectable[] Interactables;
        [SerializeField] TMP_InputField NickName;
        [SerializeField] TMP_InputField Email;
        [SerializeField] TMP_Text Error;
        [SerializeField] RegisterOverlay Overlay;
        
        private AuthorizationService _authorization;
        
        public void Show()
        {
            _authorization ??= DI.Single<AuthorizationService>();
            gameObject.SetActive(true);
        }
        
        public void Hide()
        {
            gameObject.SetActive(false);
        }
        
        public void GoToLogin()
        {
            Hide();
            loginCanvasWindow.Show();
        }
        
        public async void TryRegister()
        {
            foreach(var interactable in Interactables)
            {
                interactable.interactable = false;
            }
            var Result = await _authorization.RegisterNewUser(NickName.text.Capitalize(), Email.text);
            if (Result)
            {
                Hide();
                Overlay.Show(GoToLogin);
            }
            else
            {
                Error.text = _authorization.GetError();
            }
            foreach(var interactable in Interactables)
            {
                interactable.interactable = true;
            }
        }
    }
}