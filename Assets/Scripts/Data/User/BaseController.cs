using System;
using System.Threading.Tasks;
using CodeBase.Data.Provider;
using Services;
using UnityEngine;

namespace Data.User
{
    public abstract class BaseController<T> : IService  where T:IAbstractData, new()
    {
        public bool isDataLoaded    {get; private set;}
        public T Data               {get; protected set;}
        bool savingInvoked, changesSubscribed, isNewData;
        
        private readonly IKeysProvider _keysProvider;
        private readonly IDataProvider _dataProvider;

        public BaseController(IKeysProvider keysProvider, IDataProvider dataProvider)
        {
            _keysProvider = keysProvider;
            _dataProvider = dataProvider;
            savingInvoked = false;
            PreloadData();
        }
        
        async void PreloadData()
        {
            await LoadData();
            TrySubscribeOnChanges();
            isDataLoaded = true;
        }
        
        protected async Task LoadData()
        {
            string dataKey = _keysProvider.Provide<T>();
            Data = await _dataProvider.LoadDataAsync<T>(dataKey);
            isNewData = Data == null || Data.Equals(default(T));
            if (isNewData)
            {
                UnityEngine.Debug.Log("Found new data. Type:" + typeof(T).ToString());
                Data = System.Activator.CreateInstance<T>();
                Data.SetValuesAsFromStart();
                await SaveData();
            }
        }
        
        public void SaveDataWrapper()
        {
            _ = SaveData(); // Игнорируем Task, так как это событие
        }
        
        public async Task SaveData()
        {
            try
            {
                string dataKey = _keysProvider.Provide<T>();
                if (savingInvoked) return;
                savingInvoked = true;
                
                await _dataProvider.SaveDataAsyncAsync(dataKey, Data);
                Debug.Log($"Save this {Data} by key {dataKey}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to save data: {ex.Message}");
            }
            finally
            {
                savingInvoked = false;
            }
        }
        
        void TrySubscribeOnChanges()
        {
            if (changesSubscribed) return;
            changesSubscribed = true;
            SubscribeOnChanges();
        }
        
        protected abstract void SubscribeOnChanges();
    }
}