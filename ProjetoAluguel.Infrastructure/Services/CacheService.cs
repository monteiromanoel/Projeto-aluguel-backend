using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ProjetoAluguel.Infrastructure.Extensions;

namespace ProjetoAluguel.Infrastructure.Services
{
    public class CacheService : ICacheService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ILogger<CacheService> _logger;

        public CacheService(IMemoryCache memoryCache, ILogger<CacheService> logger)
        {
            _memoryCache = memoryCache;
            _logger = logger;
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            try
            {
                if (_memoryCache.TryGetValue(key, out var cachedValue))
                {
                    _logger.LogDebug("Cache hit para chave: {Key}", key);
                    return (T?)cachedValue;
                }

                _logger.LogDebug("Cache miss para chave: {Key}", key);
                return default(T?);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter cache para chave: {Key}", key);
                return default(T?);
            }
        }

        public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
        {
            try
            {
                var options = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(30)
                };

                _memoryCache.Set(key, value, options);
                _logger.LogDebug("Cache definido para chave: {Key}", key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao definir cache para chave: {Key}", key);
            }
            
            return Task.CompletedTask;
        }

        public Task RemoveAsync(string key)
        {
            try
            {
                _memoryCache.Remove(key);
                _logger.LogDebug("Cache removido para chave: {Key}", key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao remover cache para chave: {Key}", key);
            }
            
            return Task.CompletedTask;
        }
    }
}
