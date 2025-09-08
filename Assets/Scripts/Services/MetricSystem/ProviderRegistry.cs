using System.Collections.Generic;
using Services.MetricSystem.MetricCollectors;

namespace Services.MetricSystem
{
    public static class ProviderRegistry
    {
        private static readonly List<IMetricProvider> _providers = new ();
        
        public static void Register(IMetricProvider provider)
        {
            if (!_providers.Contains(provider))
                _providers.Add(provider);
        }
        
        public static void Clear()
        {
            _providers.Clear();
        }
        
        public static IEnumerable<IMetricProvider> GetAllProviders() => _providers;
    }
}