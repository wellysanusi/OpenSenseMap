using Microsoft.Extensions.Caching.Memory;
using ServiceContracts;

namespace Services
{
    public class InMemoryTokenStore : ITokenStore
    {
        private readonly IMemoryCache _cache;
        private readonly MemoryCacheEntryOptions _cacheOptions;

        public InMemoryTokenStore(IMemoryCache cache)
        {
            _cache = cache;

            // Configure default cache expiration
            _cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30), // token expires in 30 min
                SlidingExpiration = TimeSpan.FromMinutes(10) // reset expiration if accessed
            };
        }

        public Task<string?> GetToken(string email)
        {
            _cache.TryGetValue(email, out string? token);
            return Task.FromResult(token);
        }

        public Task RemoveToken(string email)
        {
            _cache.Remove(email);
            return Task.CompletedTask;
        }

        public Task StoreToken(string email, string token)
        {
            _cache.Set(email, token, _cacheOptions);
            return Task.CompletedTask;
        }
    }
}
