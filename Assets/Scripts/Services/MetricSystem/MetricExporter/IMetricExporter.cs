using System.Threading.Tasks;

namespace Services.MetricSystem.MetricExporter
{
    public interface IMetricExporter
    {
        Task<string> LoadAsync(string key);
        Task ExportAsync(string key, string data);
    }
}