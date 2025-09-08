using System.Threading.Tasks;
using Services.MetricSystem.Data;

namespace Services.MetricSystem.MetricCollectors.Barrier
{
    public class BarrierMetricCollector: BaseComponentMetricCollector
    {
        public override string MetricName => "Barrier";

        private IBarrierProvider _barrierProvider;

        private void Awake()
        {
            _barrierProvider = FindFirstProvider<IBarrierProvider>();
        }
        
        public override async Task<IMetricData> CollectAsync()
        {
            float barrierHits = _barrierProvider.GetBarrierHits();

            return new MetricData<float>(barrierHits, "");
        }
    }
}