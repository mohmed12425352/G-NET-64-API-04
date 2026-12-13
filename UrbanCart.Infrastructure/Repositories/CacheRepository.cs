using UrbanCart.Domain.Contracts;
using StackExchange.Redis;

namespace UrbanCart.Infrastructure.Repositories
{
    internal class CacheRepository : ICacheRepository
    {
        private readonly IDatabase _database;
        public CacheRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }
        public async Task<string?> GetAsync(string cacheKey, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var value = await _database.StringGetAsync(cacheKey).WaitAsync(cancellationToken);
            return value.IsNullOrEmpty ? null : value.ToString();
        }

        public Task SetAsync(string cacheKey, string cacheValue, TimeSpan timeToLive, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return _database.StringSetAsync(cacheKey, cacheValue, timeToLive).WaitAsync(cancellationToken);
        }
    }

}
