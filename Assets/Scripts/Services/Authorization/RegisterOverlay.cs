using UnityEngine;

namespace Services.Authorization
{
    public class RegisterOverlay : MonoBehaviour
    {
        System.Action OnClick;
        
        public void Show(System.Action goToLogin)
        {
            OnClick = goToLogin;
            gameObject.SetActive(true);
        }
        
        public void Close()
        {
            gameObject.SetActive(false);
            OnClick?.Invoke();
            OnClick = null;
        }
    }
}