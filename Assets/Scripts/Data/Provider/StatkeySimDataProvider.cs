using System.Threading.Tasks;
using UnityEngine;

namespace CodeBase.Data.Provider
{
    public class StatkeySimDataProvider: IDataProvider
    {
        private readonly string _clientId;

        public StatkeySimDataProvider(string clientId)
        {
            _clientId = clientId;
        }


        public Task<T> LoadDataAsync<T>(string key)
        {
            //return Saves.GetSaveFromServerByCode<T>(_clientId);
            Debug.LogError("Метод загрузки данных не реализован");
            return null;
        }

        /// <summary>
        /// В данный момент сохранение происходит в скрытую строку метрик, в будущем планируется отдельный сервис
        /// для сохранений. Сохранения отправляются вместе с отправкой метрик в StatKeySimMetricExporter
        /// </summary>
        public Task SaveDataAsyncAsync(string key, object data)
        {
            Debug.LogError("Метод сохранения данных не реализован");
            return null;
        }
    }
}