using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Services.MetricSystem.Data;
using UnityEngine;

namespace Services.MetricSystem.MetricCollectors
{
    public class BaseComponentMetricCollector: MonoBehaviour, IMetricCollector
    {
        public virtual string MetricName => "Base Metric";
        public bool IsRunning { get; private set; }
        

        public virtual async Task<IMetricData> CollectAsync()
        {
            if (!IsRunning)
                throw new InvalidOperationException("Collection hasn't been started");
            
            return new MetricData<string>("", "");
        }
        
        protected void FindProvidersInMonoBehaviours<T>(List<T> listToFill) where T : class
        {
            foreach (var provider in FindObjectsOfType<MonoBehaviour>())
            {
                if (provider is T typedProvider)
                {
                    listToFill.Add(typedProvider);
                    Debug.Log($"Найден провайдер {typeof(T).Name} {provider.name}");
                }
            }
        }
        
        protected void FindProviders<T>(List<T> listToFill) where T : class
        {
            foreach (var provider in ProviderRegistry.GetAllProviders())
            {
                if (provider is T typedProvider)
                {
                    listToFill.Add(typedProvider);
                    Debug.Log($"Найден провайдер {typeof(T).Name}");
                }
            }
            FindProvidersInMonoBehaviours(listToFill);
        }
        
        protected T FindFirstProvider<T>() where T : class
        {
            foreach (var provider in ProviderRegistry.GetAllProviders())
            {
                if (provider is T typedProvider)
                {
                    Debug.Log($"Найден провайдер {typeof(T).Name}");
                    return typedProvider;
                }
            }
            
            foreach (var provider in FindObjectsOfType<MonoBehaviour>())
            {
                if (provider is T typedProvider)
                {
                    Debug.Log($"Найден провайдер {typeof(T).Name} {provider.name}");
                    return typedProvider;
                }
            }

            return null;
        }

        public virtual void StartCollection()
        {
            IsRunning = true;
        }

        public virtual void StopCollection()
        {
            IsRunning = false;
        }
    }
}