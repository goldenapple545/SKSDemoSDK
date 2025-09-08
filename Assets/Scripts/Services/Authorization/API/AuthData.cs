using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using UnityEngine;

namespace Services.Authorization.API
{
	/// <summary>
	/// Класс-обертка для сетевых данных и конфигурации SDK.
	/// Хранит ключи, токен и отвечает за получение CSRF от сервера.
	/// </summary>
	public class Data {
		
		/// <summary>
		/// HttpClient, используемый для всех сетевых запросов.
		/// </summary>
		public readonly HttpClient client = new HttpClient();

		/// <summary>
		/// API-ключ для доступа к серверу.
		/// </summary>
		public const string API_KEY = "";
		
		/// <summary>
		/// Базовый URL API.
		/// </summary>
        public const string URL = "https://api.statkeysim.ru";
		
        private const string SaleKeyPrefsKey = "Sale_Key";

        /// <summary>
        /// Ключ продажи (salekey), используется для авторизации клиента.
        /// Хранится в PlayerPrefs и подгружается при запуске.
        /// </summary>
        public string SaleKey
        {
	        get
	        {
		        return _saleKey;
	        }
	        set
	        {
		        _saleKey = value;
		        PlayerPrefs.SetString(SaleKeyPrefsKey, _saleKey);
	        }
        }

        /// <summary>
        /// Текущий CSRF-токен (получается при запросе к серверу).
        /// </summary>
        public string Token { get; set; }
        
        /// <summary>
        /// Последняя ошибка, если возникла.
        /// </summary>
        public string Error { get; set; }
        
        private string _saleKey;

        /// <summary>
        /// Конструктор. Загружает сохранённый salekey из PlayerPrefs.
        /// </summary>
        public Data()
        {
	        SaleKey = PlayerPrefs.GetString(SaleKeyPrefsKey, null);
        }
        
        /// <summary>
        /// Возвращает MAC-адрес текущего устройства.
        /// </summary>
        public string GetMACAddress()
        {
	        NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
	        string macAddress = string.Empty;
	        foreach (NetworkInterface adapter in nics)
	        {
		        if (macAddress == string.Empty)
		        {
			        IPInterfaceProperties properties = adapter.GetIPProperties();
			        macAddress = adapter.GetPhysicalAddress().ToString();
		        }
	        }
	        return macAddress;
        }
        
        /// <summary>
        /// Получает CSRF-токен с сервера.
        /// Используется при авторизации и регистрации.
        /// </summary>
        /// /// <param name="key">Ключ продажи (если null, берётся текущий SaleKey).</param>
        public async Task GetCSRF(string key = null)
        {
	        if (string.IsNullOrEmpty(key))
	        {
		        key = SaleKey;
	        }
	        Debug.Log("Ключ: " + key);

	        int maxRetries = 1;
	        int attempt = 0;
	        bool success = false;
	        while (attempt < maxRetries && !success)
	        {
		        attempt++;
		        Debug.Log($"Попытка {attempt}");

		        try
		        {
			        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", API_KEY);
			        client.DefaultRequestHeaders.ExpectContinue = false;
			        client.Timeout = TimeSpan.FromSeconds(2);

			        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

			        using HttpResponseMessage response = await client.GetAsync(URL + "/api/csrf").ConfigureAwait(false);
			        stopwatch.Stop();
            
			        Debug.Log($"Запрос выполнен за {stopwatch.ElapsedMilliseconds} мс");

			        if (!response.IsSuccessStatusCode)
			        {
				        Debug.LogError($"Ошибка: {response.StatusCode}");
				        continue;
			        }

			        Token = await response.Content.ReadAsStringAsync();
			        success = true;
		        }
		        catch (TaskCanceledException)
		        {
			        Debug.LogError("Таймаут запроса, повторяем...");
		        }
		        catch (HttpRequestException e)
		        {
			        Debug.LogError($"Ошибка сети: {e.Message}");
			        break;
		        }
	        }

	        if (!success)
	        {
		        Error = "Не удалось получить CSRF-токен";
	        }
        }
	}
}