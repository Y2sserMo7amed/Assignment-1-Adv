using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1_Adv_C_
{
    public class CacheItem<TValue>
    {
        public TValue Value;
        public DateTime Expiration;
    }

    public class Cache<TKey, TValue>
    {
        private Dictionary<TKey, CacheItem<TValue>> data =
            new Dictionary<TKey, CacheItem<TValue>>();

        public void Add(TKey key, TValue value, int seconds)
        {
            data[key] = new CacheItem<TValue>
            {
                Value = value,
                Expiration = DateTime.Now.AddSeconds(seconds)
            };
        }

        public TValue Get(TKey key)
        {
            if (data.ContainsKey(key))
            {
                var item = data[key];

                if (DateTime.Now < item.Expiration)
                    return item.Value;
            }

            return default(TValue);
        }

        public void Remove(TKey key)
        {
            data.Remove(key);
        }

        public bool Contains(TKey key)
        {
            return data.ContainsKey(key);
        }
    }
}
