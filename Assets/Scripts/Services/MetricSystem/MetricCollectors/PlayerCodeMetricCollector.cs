using System.Threading.Tasks;
using Data.User;
using Services.MetricSystem.Data;

namespace Services.MetricSystem.MetricCollectors
{
    public class PlayerCodeMetricCollector: BaseComponentMetricCollector
    {
        public override string MetricName => "PlayerCode";

        public override async Task<IMetricData> CollectAsync()
        {
            string playerCode = DI.Single<UserController>()?.Data.Code ?? "----";

            return new MetricData<string>(playerCode, "");
        }
    }
}