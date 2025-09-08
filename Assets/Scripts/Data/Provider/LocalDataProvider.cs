using System.Threading.Tasks;
using Content.Module.DronesModule.Scripts.Services.IO;

namespace CodeBase.Data.Provider
{
    public class LocalDataProvider: IDataProvider
    {
        public async Task<T> LoadDataAsync<T>(string key)
        {
            return await IO.LoadData<T>(key);
        }

        public async Task SaveDataAsyncAsync(string key, object data)
        {
            await IO.SaveData(key, data);
        }
    }
}