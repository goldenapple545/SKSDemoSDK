using System.Threading.Tasks;
using Services.MetricSystem.Data;

namespace Services.MetricSystem.MetricCollectors
{
    public interface IMetricCollector
    {
        string MetricName { get; }
        bool IsRunning { get; }
        Task<IMetricData> CollectAsync();
        void StartCollection();
        void StopCollection();
    }
}