using System.Threading.Tasks;

namespace Services.MetricSystem
{
    public interface IMetricSystem
    {
        void StartCollection();
        void StopCollection();
        Task ProvideAllMetrics();
    }
}