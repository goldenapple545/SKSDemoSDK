using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Data.User;
using UnityEngine;

namespace Services.Authorization.API
{
    /// <summary>
    /// Клиент для авторизации и регистрации пользователей через API.
    /// Предоставляет методы для входа и регистрации с сохранением данных пользователя.
    /// </summary>
    public class AuthClient
    {
        public bool IsAuthSuccess { get; private set; } = false;
        public bool IsRegisterSuccess { get; private set; } = false;
        
        private readonly Data _networkData;
        
        public AuthClient(Data networkData)
        {
            _networkData =  networkData;
        }
        
        /// <summary>
        /// Запрос авторизации (отправляется на сервер).
        /// </summary>
        private class RequestAuth
        {
            public RequestAuth(Data networkData)
            {
                _token = networkData.Token;
            }
            
            public string _token;
            public string code;
            public string salekey;

            public string SaveToString()
            {
                return JsonUtility.ToJson(this);
            }
        }

        /// <summary>
        /// Ответ авторизации (принимается с сервера).
        /// </summary>
        private class ResponseAuth
        {
            public int error;
            public int client_id;
            public string client_name;
            public string client_email;
            public string message;
            public string SaveToString()
            {
                return JsonUtility.ToJson(this);
            }

            public static ResponseAuth CreateFromJSON(string jsonString)
            {
                return JsonUtility.FromJson<ResponseAuth>(jsonString);
            }
        }

        /// <summary>
        /// Запрос регистрации (отправляется на сервер).
        /// </summary>
        private class RequestRegister
        {
            public RequestRegister(Data networkData)
            {
                _token = networkData.Token;
            }
            
            public string _token;
            public string salekey;
            public string name;
            public string email;

            public string SaveToString()
            {
                return JsonUtility.ToJson(this);
            }
        }

        /// <summary>
        /// Ответ регистрации (принимается с сервера).
        /// </summary>
        private class ResponseRegister
        {
            public int error;
            public string message;
            public string SaveToString()
            {
                return JsonUtility.ToJson(this);
            }

            public static ResponseRegister CreateFromJSON(string jsonString)
            {
                return JsonUtility.FromJson<ResponseRegister>(jsonString);
            }
        }
        
        /// <summary>
        /// Выполняет авторизацию по коду.
        /// </summary>
        /// <param name="code">Код авторизации (идентификатор).</param>
        public async Task Auth(string code)
        {
            string key = _networkData.SaleKey;
            if (string.IsNullOrEmpty(key))
            {
                IsAuthSuccess = false;
                Debug.LogError("Not found salekey");
            }

            await _networkData.GetCSRF(key);
            try
            {
                RequestAuth requestAuth = new RequestAuth(_networkData);
                requestAuth.code = code;
                requestAuth.salekey = key;
                
                using StringContent jsonContent = new(
                    requestAuth.SaveToString(),
                    Encoding.UTF8,
                    "application/json");

                Debug.Log(requestAuth.SaveToString());
                
                _networkData.client.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", Data.API_KEY);
                
                using HttpResponseMessage response = 
                    await _networkData.client.PostAsync(Data.URL + "/api/client/auth",
                        jsonContent);
                response.EnsureSuccessStatusCode();
                
                
                string responseString = await response.Content.ReadAsStringAsync();
                ResponseAuth responseAuth = ResponseAuth.CreateFromJSON(responseString);

                if (responseAuth.error == 0)
                {
                    _networkData.Error = null;
                    IsAuthSuccess = true;

                    var user = DI.Single<UserController>();
                    user.Data.Name = responseAuth.client_name;
                    user.Data.Email = responseAuth.client_email;
                    user.Data.ID = responseAuth.client_id.ToString();
                    user.Data.Code = code;
                    await user.SaveData();
                    
                    Debug.Log("Успешно, данные сверены с сервером");
                }
                else
                {
                    IsAuthSuccess = false;
                    _networkData.Error = responseAuth.message;
                    Debug.LogError(responseAuth.message);
                }
            }
            catch (TaskCanceledException)
            {
                IsAuthSuccess = false;
                _networkData.Error = "Ошибка сети!";
                Debug.LogError("Таймаут запроса");
            }
            catch (HttpRequestException e)
            {
                Debug.Log("Message : " + e.Message);
            }
        }

        /// <summary>
        /// Выполняет регистрацию нового пользователя.
        /// </summary>
        /// <param name="nickName">Никнейм пользователя.</param>
        /// <param name="email">Email пользователя.</param>
        public async Task Register(string nickName, string email)
        {
            if (!IsValidEmail(email))
            {
                IsRegisterSuccess = false;
                _networkData.Error = "Некорректный формат email";
                Debug.LogError("Ошибка: Введен некорректный email");
                return;
            }
            
            string key = _networkData.SaleKey;
            if (string.IsNullOrEmpty(key)) 
                Debug.LogError("Not found key");
            
            await _networkData.GetCSRF(key);
            try
            {
                RequestRegister requestRegister = new RequestRegister(_networkData);
                requestRegister.salekey = key;
                requestRegister.name = nickName;
                requestRegister.email = email;

                Debug.Log($"Регаю пользователя с ключом продаж {requestRegister.salekey}; именем {requestRegister.name}; почтой {requestRegister.email}");

                using StringContent jsonContent = new(
                    requestRegister.SaveToString(),
                    Encoding.UTF8,
                    "application/json");
                
                _networkData.client.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", Data.API_KEY);
                _networkData.client.Timeout = TimeSpan.FromSeconds(5);
                
                using HttpResponseMessage response = 
                    await _networkData.client.PostAsync(Data.URL + "/api/client/register", jsonContent);
                response.EnsureSuccessStatusCode();
                string responseString = await response.Content.ReadAsStringAsync();
                
                ResponseRegister responseRegister = ResponseRegister.CreateFromJSON(responseString);
                if (responseRegister.error == 0)
                {
                    _networkData.Error = responseRegister.message;
                    IsRegisterSuccess = true;
                    
                    Debug.LogError(responseRegister.message);
                    Debug.Log("Регистрация пройдена успешно");
                }
                else
                {
                    _networkData.Error = responseRegister.message;
                    IsRegisterSuccess = false;
                    
                    Debug.LogError(responseRegister.message);
                    Debug.LogError(responseRegister.error);
                }

            }
            catch (TaskCanceledException)
            {
                IsRegisterSuccess = false;
                _networkData.Error = "Ошибка сети!";
                
                Debug.LogError("Таймаут запроса");
            }
            catch (HttpRequestException e)
            {
                Debug.Log("Message : " + e.Message);
            }
        }

        /// <summary>
        /// Проверяет корректность email.
        /// </summary>
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch (Exception e)
            {
                return false;
            }
        }
    }
}