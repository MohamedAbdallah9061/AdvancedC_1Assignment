using System;
using System.Collections.Generic;
namespace AdvancedC_1Assignment
{
    public class Cache<TKey, TValue> where TKey : notnull
    {
        private readonly Dictionary<TKey, (TValue Value, DateTime ExpiresAt)> Item = new();

        public void Add(TKey key, TValue value, TimeSpan duration)
        {
            Item[key] = (value, DateTime.UtcNow.Add(duration));
        }

        public TValue? Get(TKey key)
        {
            if (Contains(key))
            {
                return Item[key].Value;
            }

            return default;
        }

        public bool Contains(TKey key)
        {
            if (!Item.TryGetValue(key, out var entry))
            {
                return false;
            }

            if (DateTime.UtcNow >= entry.ExpiresAt)
            {
                Item.Remove(key);
                return false;
            }

            return true;
        }

        public bool Remove(TKey key)
        {
            return Item.Remove(key);
        }
    }
}