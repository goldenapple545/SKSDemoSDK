using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Services.Authorization.API
{
    /// <summary>
    /// Класс для авторизации приложения на сервере.
    /// </summary>
    public class AuthApp
    {
        public bool IsAuthSuccess { get; private set; }

        private Data _data;
	    
        public AuthApp(Data data)
        {
            _data = data;
        }
	    
        /// <summary>
        /// Запрос авторизации (отправляется на сервер).
        /// </summary>
        private class RequestAuth
        {
            public string _token;
            public string salekey;
            public string mac;
		    
            public RequestAuth(Data data, string key)
            {
                _token = data.Token;
                salekey = key;
                mac = data.GetMACAddress();
            }
		    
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
            public string date;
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
        /// Выполняет авторизацию с использованием ключа продажи.
        /// </summary>
        /// <param name="key">Ключ продажи (salekey).</param>
        public async Task Auth(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                Debug.LogError("Not found key");
                _data.Error = "Пустой ключ";
                _data.SaleKey = null;
                IsAuthSuccess = false;
                return;
            }
            await _data.GetCSRF(key);
            try
            {
                RequestAuth requestAuth = new RequestAuth(_data, key);
                using StringContent jsonContent = new(
                    requestAuth.SaveToString(),
                    Encoding.UTF8,
                    "application/json");

                _data.client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", Data.API_KEY);
                using HttpResponseMessage response = await _data.client.PostAsync(Data.URL + "/api/app/auth", jsonContent);
                response.EnsureSuccessStatusCode();

                string responseString = await response.Content.ReadAsStringAsync();
                ResponseAuth responseAuth = ResponseAuth.CreateFromJSON(responseString);

                if (responseAuth.error == 0)
                {
                    _data.SaleKey = key;
                    _data.Error = null;
                    IsAuthSuccess = true;
                    Debug.Log("Успешно");
                }
                else
                {
                    _data.SaleKey = null;
                    IsAuthSuccess = false;
                    _data.Error = responseAuth.message;
                    Debug.LogError(_data.Error);
                }
            }
            catch (TaskCanceledException)
            {
                Debug.LogError("Таймаут запроса");
                _data.Error = "Проверьте интернет и попробуйте еще раз!";
                _data.SaleKey = null;
                IsAuthSuccess = false;
            }
            catch (HttpRequestException e)
            {
                Debug.LogError("Message : " + e.Message);
                _data.Error = "Message : " + e.Message;
                _data.SaleKey = null;
                IsAuthSuccess = false;
            }
        }

        /// <summary>
        /// Возвращает последний успешный ключ продажи.
        /// </summary>
        public string GetSaleKey() => _data.SaleKey;
        
        /// <summary>
        /// Возвращает последнюю ошибку авторизации (если была).
        /// </summary>
        public string GetError() => _data.Error;
    }
}