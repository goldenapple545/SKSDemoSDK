namespace Services.MetricSystem.MetricCollectors.BaseStats
{
    public interface IBaseStatsProvider: IMetricProvider
    {
        BaseStats GetPlayerStats();
    }
}