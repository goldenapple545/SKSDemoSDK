using System;

namespace Services.MetricSystem.Data
{
    public interface IMetricData
    {
        object Value { get; }
        string ValueType { get; }
        DateTime Timestamp { get; }
    }
}