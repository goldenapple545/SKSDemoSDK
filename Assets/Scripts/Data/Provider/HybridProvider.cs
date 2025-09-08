using System;
using System.Threading.Tasks;
using UnityEngine;

namespace CodeBase.Data.Provider
{
    public class HybridDataProvider : IDataProvider
    {
        private readonly IDataProvider _serverProvider;
        private readonly IDataProvider _localProvider;

        public HybridDataProvider(IDataProvider serverProvider, IDataProvider localProvider)
        {
            _serverProvider = serverProvider;
            _localProvider = localProvider;
        }

        public async Task<T> LoadDataAsync<T>(string key)
        {
            try
            {
                var data = await _serverProvider.LoadDataAsync<T>(key);

                if (data != null)
                {
                    Debug.Log("Loaded data from server.");
                    return data;
                }

                Debug.Log("Server returned null. Falling back to local data.");
            }
            catch (Exception ex)
            {
                Debug.Log($"Failed to load from server: {ex.Message}. Trying local...");
            }
            
            return await _localProvider.LoadDataAsync<T>(key);
        }

        public async Task SaveDataAsyncAsync(string key, object data)
        {
            // Сохраняем только локально (пока), так как сохранение отправляются сейчас вместе с метриками 
            await _localProvider.SaveDataAsyncAsync(key, data);
            Debug.Log("Saved data locally (server save not implemented).");
        }
    }
}