using System;
using System.Threading.Tasks;
using Services.MetricSystem.Data;

namespace Services.MetricSystem.MetricCollectors.BaseStats
{
    public class BaseStatsMetricCollector : BaseComponentMetricCollector
    {
        public override string MetricName => "BaseStats";

        private IBaseStatsProvider _baseStatsProvider;

        private void Awake()
        {
            _baseStatsProvider = FindFirstProvider<IBaseStatsProvider>();
        }
        
        public override async Task<IMetricData> CollectAsync()
        {
            var playerScore = _baseStatsProvider?.GetPlayerStats();

            return new MetricData<BaseStats>(playerScore, "");
        }
    }

    [Serializable]
    public class BaseStats
    {
        public int score;
        public int combo;
        public int level;
        public float speed;
        public float distance;
        public string userStats;
        public string fighterStats;
        public string result;

        public override string ToString() =>
            $"Score: {score}, Combo: {combo}, Level: {level}, Speed: {speed}," +
            $" Distance: {distance}, UserStats: {userStats}, FighterStats: {fighterStats}," +
            $" Result: {result}";
    } 
}