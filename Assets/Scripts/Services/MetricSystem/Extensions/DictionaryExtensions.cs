using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services.MetricSystem.Extensions
{
    public static class DictionaryExtensions
    {
        public static async Task<Dictionary<TKey, TValue>> ToDictionaryAsync<T, TKey, TValue>(
            this IEnumerable<T> source,
            Func<T, TKey> keySelector,
            Func<T, Task<TValue>> valueSelector) 
            where TKey : notnull
        {
            var dictionary = new Dictionary<TKey, TValue>();
    
            foreach (var item in source)
            {
                var key = keySelector(item);
                var value = await valueSelector(item);
                dictionary.Add(key, value);
            }
    
            return dictionary;
        }
    }
}