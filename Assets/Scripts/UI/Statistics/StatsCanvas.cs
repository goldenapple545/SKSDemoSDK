using Data.User;
using Services;
using Services.Authorization;
using UnityEngine;
using UnityEngine.Serialization;

namespace UI.Statistics
{
    public class StatsCanvas: MonoBehaviour
    {
        [SerializeField] private GameObject description;
        [FormerlySerializedAs("login")] [SerializeField] private UserLoginCanvas loginCanvas;
        [FormerlySerializedAs("register")] [SerializeField] private UserRegisterCanvas registerCanvas;

        [SerializeField] private UISwitcher.UISwitcher toggle; 
        
        public bool IsStatsActive { get; private set; }

        private bool _isShow = false;
        private UserController _user;

        private void OnEnable()
        {
            loginCanvas.OnLogged += HandleUserAuthSuccess;
        }

        private void OnDisable()
        {
            loginCanvas.OnLogged -= HandleUserAuthSuccess;
        }

        private void HandleUserAuthSuccess()
        {
            toggle.isOn = true;
            IsStatsActive = true;
            _user.Data.IsStatsActive = IsStatsActive;
            _user.SaveData();

            loginCanvas.Hide();
            registerCanvas.Hide();
            description.SetActive(false);
        }

        public void Show()
        {
            _isShow = true;
            gameObject.SetActive(true);

            _user = DI.Single<UserController>();
            IsStatsActive = _user.Data.IsStatsActive;
            if (IsStatsActive)
            {
                toggle.isOn = true;
            }
            else
            {
                toggle.isOn = false;
            }
            
            ShowDescription();
        }

        public void Hide()
        {
            _isShow = false;
            gameObject.SetActive(false);
        }
        
        public void SwitchShowState()
        {
            if (!_isShow)
                Show();
            else
                Hide();
        }

        public void ShowDescription()
        {
            description.SetActive(true);
            loginCanvas.Hide();
            registerCanvas.Hide();
        }
        
        public void ShowLogin()
        {
            toggle.isOn = false;
            IsStatsActive = false;
            ResetUser();

            loginCanvas.Show();
            description.SetActive(false);
            registerCanvas.Hide();
        }

        private void ResetUser()
        {
            _user.Data.Code = null;
            _user.Data.Email = null;
            _user.Data.Name = null;
            _user.Data.ID = "-1";
            _user.Data.IsStatsActive = false;
            _user.SaveData();
        }
    }
}