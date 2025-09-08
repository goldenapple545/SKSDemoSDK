using System.Collections.Generic;
using System.Linq;

namespace CodeBase.Data.Provider
{
    public class KeysProviderPrefixDecorator: IKeysProvider
    {
        private readonly string _prefix;
        private readonly IKeysProvider _baseProvider;

        public KeysProviderPrefixDecorator(string prefix, IKeysProvider baseProvider)
        {
            _prefix = prefix;
            _baseProvider = baseProvider;
        }
        
        public string Provide<TType>() => 
            _prefix + _baseProvider.Provide<TType>();

        public IEnumerable<string> ProvideAll() => 
            _baseProvider.ProvideAll().Select(key => _prefix + key);
    }
}