using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

namespace Services.MetricSystem.Serializer
{
    public class NewtonsoftSerializer: ISerializer
    {
        public Task<string> SerializeAsync<TData>(TData data)
        {
            string json = JsonConvert.SerializeObject(data);
            Debug.Log("Serialized data: " + json);
            return Task.FromResult(json);
        }

        public Task<TData> DeserializeAsync<TData>(string json)
        {
            TData data = JsonConvert.DeserializeObject<TData>(json);
            return Task.FromResult(data);
        }
    }
}