using System.Threading.Tasks;
using Services.Authorization;
using UnityEngine;

namespace Services.MetricSystem.MetricExporter
{
    public class StatKeySimMetricExporter: IMetricExporter
    {
        public Task<string> LoadAsync(string key)
        {
            throw new System.NotImplementedException();
        }

        public async Task ExportAsync(string key, string data)
        {
            var service = DI.Single<AuthorizationService>();
            await service.SendMetrics(data);
            Debug.Log("Метрики отправлены на сервер");
        }
    }
}