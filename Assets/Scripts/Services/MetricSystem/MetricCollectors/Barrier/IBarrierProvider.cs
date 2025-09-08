namespace Services.MetricSystem.MetricCollectors.Barrier
{
    public interface IBarrierProvider : IMetricProvider
    {
        float GetBarrierHits();
    }
}