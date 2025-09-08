using System.Threading.Tasks;
using Data.User;
using Services.MetricSystem.Data;

namespace Services.MetricSystem.MetricCollectors
{
    public class PlayerEmailMetricCollector: BaseComponentMetricCollector
    {
        public override string MetricName => "PlayerEmail";

        public override async Task<IMetricData> CollectAsync()
        {
            string playerEmail = DI.Single<UserController>()?.Data.Email ?? "Отсутствует";

            return new MetricData<string>(playerEmail, "");
        }
    }
}