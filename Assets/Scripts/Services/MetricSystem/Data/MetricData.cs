using System;

namespace Services.MetricSystem.Data
{
    public class MetricData<T> : IMetricData
    {
        public object Value { get; }
        public string ValueType => typeof(T).Name;
        public string Unit { get; }
        public DateTime Timestamp { get; }

        public MetricData(T value, string unit)
        {
            Value = value;
            Unit = unit;
            Timestamp = DateTime.Now;
        }
    }
}