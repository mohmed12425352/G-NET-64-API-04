using UrbanCart.Domain.Contracts;
using UrbanCart.Domain.Entities.Baskets;
using StackExchange.Redis;
using System.Text.Json;

namespace UrbanCart.Infrastructure.Repositories
{
    internal class BasketRepository : IBasketRepository
    {
        private readonly IDatabase _database;
        public BasketRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }

        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timeToLive = null, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var json = JsonSerializer.Serialize(basket);
            var success = await _database.StringSetAsync(basket.Id, json, timeToLive ?? TimeSpan.FromDays(30)).WaitAsync(ct);
            return success ? basket : null;
        }

        public async Task<bool> DeleteBasketAsync(string basketId, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            return await _database.KeyDeleteAsync(basketId).WaitAsync(ct);
        }

        public async Task<CustomerBasket?> GetBasketAsync(string basketId, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var basket = await _database.StringGetAsync(basketId).WaitAsync(ct);
            return basket.IsNullOrEmpty
                ? null
                : JsonSerializer.Deserialize<CustomerBasket>(basket!);
        }
    }
}
