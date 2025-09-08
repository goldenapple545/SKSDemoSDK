using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Data.User;
using UnityEngine;

namespace Services.Authorization.API
{
    /// <summary>
    /// Отвечает за отправку статистики (метрик) на сервер.
    /// </summary>
    public class Metrics
    {
        private Data _networkData;

        /// <summary>
        /// Создает новый экземпляр Metrics.
        /// </summary>
        /// <param name="data">Сетевые данные и настройки (API ключ, токен, клиент).</param>
        public Metrics(Data data)
        {
            _networkData = data;
        }
        
        /// <summary>
        /// Модель запроса для отправки метрик.
        /// </summary>
        private class RequestMetrics
        {
            /// <summary>CSRF токен, полученный с сервера.</summary>
            public string _token;

            /// <summary>Уникальный идентификатор клиента.</summary>
            public string client_id;

            /// <summary>Ключ продажи (SaleKey).</summary>
            public string salekey;

            /// <summary>Статистика (метрики) в сериализованном виде.</summary>
            public string statistic;
            
            public RequestMetrics(Data data)
            {
                _token = data.Token;
            }

            public string SaveToString()
            {
                return JsonUtility.ToJson(this);
            }
        }
        
        /// <summary>
        /// Модель ответа от сервера при отправке метрик.
        /// </summary>
        private class ResponseMetrics
        {
            /// <summary>Код результата (0 = успех, иначе ошибка).</summary>
            public int code;

            /// <summary>Сообщение сервера (ошибка или успех).</summary>
            public string message;
            
            public string SaveToString()
            {
                return JsonUtility.ToJson(this);
            }

            public static ResponseMetrics CreateFromJSON(string jsonString)
            {
                return JsonUtility.FromJson<ResponseMetrics>(jsonString);
            }
        }
        
        /// <summary>
        /// Отправляет метрики на сервер.
        /// </summary>
        /// <param name="metrics">Метрики в сериализованном виде (JSON).</param>
        public async Task SendMetrics(string metrics)
        {
            string key = _networkData.SaleKey;
            if (string.IsNullOrEmpty(key)) 
                Debug.LogError("Not found key");
            
            await _networkData.GetCSRF(key);
            try
            {
                RequestMetrics requestMetrics = new RequestMetrics(_networkData);
                requestMetrics.client_id = DI.Single<UserController>().Data.ID;
                requestMetrics.salekey = key;
                requestMetrics.statistic = metrics;
                Debug.Log($"client_id = {requestMetrics.client_id}, salekey = {requestMetrics.salekey}, " +
                          $"token = {requestMetrics._token}, metrics = {requestMetrics.statistic}");
                
                using StringContent jsonContent = new(
                    requestMetrics.SaveToString(),
                    Encoding.UTF8,
                    "application/json");
                
                _networkData.client.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", Data.API_KEY);
                
                using HttpResponseMessage response = 
                    await _networkData.client.PostAsync(Data.URL + "/api/stats", jsonContent);
                response.EnsureSuccessStatusCode();
                
                string responseString = await response.Content.ReadAsStringAsync();
                ResponseMetrics responseMetrics = ResponseMetrics.CreateFromJSON(responseString);
                
                if (responseMetrics.code == 0)
                {
                    _networkData.Error = null;
                    Debug.Log("Метрики успешно отправлены");
                }
                else
                {
                    _networkData.Error = responseMetrics.message;
                    Debug.LogError(responseMetrics.message);
                }
            }
            catch (HttpRequestException e)
            {
                Debug.Log("Message : " + e.Message);
            }
        }
    }
}