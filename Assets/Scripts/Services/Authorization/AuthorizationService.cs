using System;
using System.Threading.Tasks;
using Services.Authorization.API;

namespace Services.Authorization
{
    public class AuthorizationService: IService
    {
        private readonly AuthApp _authApp;
        private readonly API.Data _data;
        private readonly AuthClient _authClient;
        private readonly Metrics _metrics;

        public event Action OnAuthorizationSuccess;

        public AuthorizationService()
        {
            _data = new API.Data();
            _authApp = new AuthApp(_data);
            _authClient = new AuthClient(_data);
            _metrics = new Metrics(_data);
        }
        
        public async Task<bool> AuthAppKey(string appKey)
        {
            await _authApp.Auth(appKey);
            if (_authApp.IsAuthSuccess)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        
        public async Task<bool> ValidateEmailCode(string code)
        {
            await _authClient.Auth(code);
            
            return _authClient.IsAuthSuccess;
        }
        
        public async Task<bool> RegisterNewUser(string NickName, string Email)
        {
            await _authClient.Register(NickName, Email);

            return _authClient.IsRegisterSuccess;
        }
        
        public async Task SendMetrics(string Data)
        {
            await _metrics.SendMetrics(Data);
        }

        public string GetSaleKey() => _authApp.GetSaleKey();

        public string GetError() => _authApp.GetError();
    }
}