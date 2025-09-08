using System;
using System.Collections;
using System.Threading.Tasks;
using Services.MetricSystem.Aggregator;
using Services.MetricSystem.MetricExporter;
using Services.MetricSystem.Serializer;
using UnityEngine;

namespace Services.MetricSystem
{
    [AddComponentMenu("Systems/Component Metric System")]
    public class ComponentMetricSystem : MonoBehaviour, IMetricSystem
    {
        [Header("Main settings")]
        [SerializeField] private bool autoInitialize = true;
        [SerializeField] private bool autoStartCollection = true;
        [SerializeField] private bool autoProvide = false;
        [SerializeField] private float autoProvideTime = 120;

        [Space] 
        [SerializeField] private float minSessionTime = 10;

        [Header("Serializer settings")]
        [SerializeField] private int decimalPoint = 2;
    
        private IMetricsAggregator _aggregator;
        private ISerializer _serializer;
        private IMetricExporter _provider;
    
        private bool _isCollecting;
        private float _currentSessionTime;
        private Coroutine _sessionTimerRoutine;
        private Coroutine _routine;

        private void Awake()
        {
            if (autoInitialize)
            {
                Initialize(
                    new ChildrenHierarchyAggregator(transform),
                    new SingleLevelSerializer(decimalPoint),
                    new StatKeySimMetricExporter());
            }

            if (autoStartCollection)
            {
                StartCollection();
            }
        }

        public void Initialize(IMetricsAggregator aggregator, ISerializer serializer, IMetricExporter MetricExporter)
        {
            _serializer = serializer;
            _provider = MetricExporter;
            _aggregator = aggregator;

            if (autoProvide)
            {
                _routine = StartCoroutine(ProvideAfterTime(autoProvideTime));
            }
        
            Debug.Log("Metric System initialized");
        }

        private IEnumerator ProvideAfterTime(float AutoProvideTime)
        {
            while (true)
            {
                yield return new WaitForSeconds(AutoProvideTime);

                ProvideAllMetrics();
            }
        }

        private IEnumerator RunSessionTimer()
        {
            _currentSessionTime = 0f;
        
            while (_isCollecting)
            {
                _currentSessionTime += Time.deltaTime;
                yield return null;
            }
        }

        public void StartCollection()
        {
            if (_isCollecting)
            {
                Debug.LogWarning("Collection already running");
                return;
            }
        
            _isCollecting = true;
            _sessionTimerRoutine = StartCoroutine(RunSessionTimer());
            Debug.Log("Metrics collection started");
            _aggregator.StartCollection();
        }

        public void StopCollection()
        {
            if (!_isCollecting) return;
            _isCollecting = false;
        
            if (_sessionTimerRoutine != null)
            {
                StopCoroutine(_sessionTimerRoutine);
                _sessionTimerRoutine = null;
            }
        
            Debug.Log($"Metrics collection stopped. Session time: {_currentSessionTime:F1}s");
            _aggregator.StopCollection();
        }

        [ContextMenu("Provide All")]
        public async Task ProvideAllMetrics()
        {
            if (_currentSessionTime <= minSessionTime)
            {
                Debug.Log("Session time is less than the minimum");
                return;
            }

            try
            {
                var metrics = await _aggregator.AggregateAllAsync();
                var serialized = await _serializer.SerializeAsync(metrics);
                await _provider.ExportAsync("Metrics", serialized);
                Debug.Log($"Metrics provided and saved: {metrics.Count} entries");
            }
            catch (Exception error)
            {
                Debug.LogError(error);
            }
        }

        private void OnDestroy()
        {
        
            if (_routine != null) StopCoroutine(_routine);
            if (_sessionTimerRoutine != null) StopCoroutine(_sessionTimerRoutine);
            ProviderRegistry.Clear();
        }
    }
}