using System.Threading.Tasks;

namespace Services.MetricSystem.Serializer
{
    public interface ISerializer
    {
        Task<string> SerializeAsync<TData>(TData data);
        Task<TData> DeserializeAsync<TData>(string serializedData);
    }
}