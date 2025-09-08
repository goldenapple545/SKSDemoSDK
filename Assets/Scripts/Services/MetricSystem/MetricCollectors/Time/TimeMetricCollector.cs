using System;
using System.Threading.Tasks;
using Services.MetricSystem.Data;

namespace Services.MetricSystem.MetricCollectors.Time
{
    public class TimeMetricCollector: BaseComponentMetricCollector
    {
        public override string MetricName => "Time";

        private ITimeProvider _baseStatsProvider;

        private void Awake()
        {
            _baseStatsProvider = FindFirstProvider<ITimeProvider>();
        }
        
        public override async Task<IMetricData> CollectAsync()
        {
            var gameTime = _baseStatsProvider.GetGameTime();
            TimeSpan timeSpan = TimeSpan.FromSeconds(gameTime);
            string formatted = FormatTime(timeSpan);

            return new MetricData<string>(formatted, "Время");
        }
        
        private static string FormatTime(TimeSpan elapsed) =>
            string.Format("{0:00}:{1:00}:{2:00},{3:0}",
                (int)elapsed.TotalHours,
                elapsed.Minutes,
                elapsed.Seconds,
                elapsed.Milliseconds / 100);
    }
}