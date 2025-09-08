using System.Threading.Tasks;
using Services.MetricSystem.Aggregator;
using Services.MetricSystem.MetricExporter;
using Services.MetricSystem.Serializer;

namespace Services.MetricSystem
{
    public class MetricSystem: IMetricSystem
    {
        private readonly IMetricsAggregator _aggregator;
        private readonly ISerializer _serializer;
        private readonly IMetricExporter _provider;

        public MetricSystem(ISerializer serializer, IMetricExporter MetricExporter, IMetricsAggregator aggregator)
        {
            _serializer = serializer;
            _provider = MetricExporter;
            _aggregator = aggregator;
        }
        
        public void StartCollection()
        {
            throw new System.NotImplementedException();
        }

        public void StopCollection()
        {
            throw new System.NotImplementedException();
        }

        public Task ProvideAllMetrics()
        {
            throw new System.NotImplementedException();
        }
    }
}