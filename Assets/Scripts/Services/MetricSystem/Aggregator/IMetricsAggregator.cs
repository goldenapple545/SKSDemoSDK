using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Services.MetricSystem.Data;
using Services.MetricSystem.MetricCollectors;

namespace Services.MetricSystem.Aggregator
{
    public interface IMetricsAggregator
    {
        void StartCollection();
        void StopCollection();
        
        Task<Dictionary<string, IMetricData>> AggregateAllAsync();
        
        Task<IMetricData> AggregateByTypeAsync<TMetric>() where TMetric : IMetricCollector;
        
        Task<IMetricData> AggregateByNameAsync<TData>(string metricName);
        
        Task<Dictionary<string, IMetricData>> AggregateWhereAsync<TData>(
            Func<IMetricCollector, bool> predicate);
    }
}