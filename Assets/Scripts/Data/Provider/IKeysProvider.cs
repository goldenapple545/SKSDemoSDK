using System.Collections.Generic;

namespace CodeBase.Data.Provider
{
    public interface IKeysProvider
    {
        string Provide<TType>();
        IEnumerable<string> ProvideAll();
    }
}