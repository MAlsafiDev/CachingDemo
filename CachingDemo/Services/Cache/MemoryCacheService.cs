namespace CachingDemo.Services.Cache
{
    using Microsoft.Extensions.Caching.Memory;


    public class MemoryCacheService: ICacheService
    {
        private readonly IMemoryCache _memoryCache;

        public MemoryCacheService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }
        private static readonly TimeSpan DefaultExpiration = TimeSpan.FromMinutes(30);
        public void Remove(string key)
        {
            _memoryCache.Remove(key);
        }

        public bool TryGetValue<T>(string key, out T? value)
        {
            return _memoryCache.TryGetValue(key, out value);
        }

        public void Set<T>(string key, T value, TimeSpan? expiration = null)
        {
            var option = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? DefaultExpiration
            };
            _memoryCache.Set(key,value, option);
        }
    }
}
