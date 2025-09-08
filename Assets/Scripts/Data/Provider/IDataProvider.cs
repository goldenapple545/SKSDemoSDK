using System.Threading.Tasks;

namespace CodeBase.Data.Provider
{
    public interface IDataProvider
    {
        Task<T> LoadDataAsync<T>(string key);
        Task SaveDataAsyncAsync(string key, object data);
    }
}