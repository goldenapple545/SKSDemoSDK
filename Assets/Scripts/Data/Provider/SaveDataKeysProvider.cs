using System;
using System.Collections.Generic;
using Data.User;

namespace CodeBase.Data.Provider
{
    public class SaveDataKeysProvider: IKeysProvider
    {
        private readonly IReadOnlyDictionary<Type, string> _map = new Dictionary<Type, string>
        {
            {typeof(User), "User"},
            {typeof(SystemData.SystemData), "SystemData"},
        };
        
        public string Provide<TType>() => _map[typeof(TType)];
        public IEnumerable<string> ProvideAll() => _map.Values;
    }
}