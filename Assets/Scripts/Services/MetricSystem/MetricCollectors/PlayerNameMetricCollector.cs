using System.Threading.Tasks;
using Data.User;
using Services.MetricSystem.Data;

namespace Services.MetricSystem.MetricCollectors
{
    public class PlayerNameMetricCollector: BaseComponentMetricCollector
    {
        public override string MetricName => "PlayerName";

        public override async Task<IMetricData> CollectAsync()
        {
            string playerName = DI.Single<UserController>()?.Data.Name ?? "Anonymous";

            return new MetricData<string>(playerName, "");
        }
    }
}