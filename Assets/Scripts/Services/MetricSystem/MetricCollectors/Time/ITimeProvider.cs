namespace Services.MetricSystem.MetricCollectors.Time
{
    internal interface ITimeProvider: IMetricProvider
    {
        float GetGameTime();
    }
}