using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Services.MetricSystem.Data;
using Services.MetricSystem.MetricCollectors;
using UnityEngine;

namespace Services.MetricSystem.Aggregator
{
    public class ChildrenHierarchyAggregator: IMetricsAggregator
    {
        private readonly Transform _rootTransform;
        private readonly List<IMetricCollector> _collectors = new();

        public ChildrenHierarchyAggregator(Transform root)
        {
            _rootTransform = root;
            ScanHierarchy();
        }

        public void Refresh() => ScanHierarchy();

        public void StartCollection()
        {
            foreach (var collector in _collectors)
            {
                collector.StartCollection();
            }
        }

        public void StopCollection()
        {
            foreach (var collector in _collectors)
            {
                collector.StopCollection();
            }
        }

        public async Task<Dictionary<string, IMetricData>> AggregateAllAsync()
        {
            var result = new Dictionary<string, IMetricData>();
            foreach (var collector in _collectors)
            {
                var data = await collector.CollectAsync();
                result.Add(collector.MetricName, data);
            }

            Debug.Log($"Aggregate {result.Count} entries");
            return result;
        }
        

        public async Task<IMetricData> AggregateByTypeAsync<TMetric>() where TMetric : IMetricCollector
        {
            var collector = _collectors.OfType<TMetric>().FirstOrDefault();
            
            return await collector.CollectAsync();
        }

        public async Task<IMetricData> AggregateByNameAsync<TData>(string metricName)
        {
            var collector = _collectors.FirstOrDefault(c => 
                string.Equals(c.MetricName, metricName, StringComparison.OrdinalIgnoreCase));

            return await collector.CollectAsync();
        }

        public async Task<Dictionary<string, IMetricData>> AggregateWhereAsync<TData>(
            Func<IMetricCollector, bool> predicate)
        {
            return new Dictionary<string, IMetricData>();
        }
        
        //----------------------------------------------------------------------------------------------//

        private void ScanHierarchy()
        {
            _collectors.Clear();

            if (_rootTransform == null)
                return;

            var collectorsInHierarchy = _rootTransform
                .GetComponentsInChildren<IMetricCollector>(includeInactive: true);
            
            _collectors.AddRange(collectorsInHierarchy);
            Debug.Log("Found collectors: " + _collectors.Count);
        }
    }
}