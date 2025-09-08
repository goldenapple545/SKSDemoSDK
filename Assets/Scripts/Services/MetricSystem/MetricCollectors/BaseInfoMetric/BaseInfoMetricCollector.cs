using System;
using System.Threading.Tasks;
using Services.MetricSystem.Data;
using Services.MetricSystem.MetricCollectors;
using UnityEngine;

namespace Modules.MetricSystem.MetricCollectors.BaseInfoMetric
{
    public class BaseInfoMetricCollector: BaseComponentMetricCollector
    {
        [Header("Какие данные собирать")]
        [SerializeField] private bool date;
        [SerializeField] private bool sendTime;

        public override string MetricName => "Базовая информация";

        public override async Task<IMetricData> CollectAsync()
        {
            var result = new BaseInfoResult()
            {
                Date = date ? GetActualDate() : null,
                SendTime = sendTime ? GetActualTime() : null,
            };
            
            return new MetricData<BaseInfoResult>(result, "");
        }

        private string GetActualDate() => DateTime.Now.ToString("dd.MM.yy");

        private string GetActualTime() => DateTime.Now.ToString("HH:mm");
    }
}