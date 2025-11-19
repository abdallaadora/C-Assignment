using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entites.BasketModule;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Repositroies
{
    public class BasketRepository : IBasketRepository
    {
        private readonly IDatabase _database;
        public BasketRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }
        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan timeToLive = default)
        {

            var BasketJson = JsonSerializer.Serialize(basket);

          var IsCreatedOrUpdated = await  _database.StringSetAsync(basket.Id, BasketJson, 
                               (timeToLive == default) ? TimeSpan.FromDays(7) : timeToLive );

            if (IsCreatedOrUpdated)
            {
               return await GetBasketAsync(basket.Id);
            }
            else
                return null;
        }

        public async Task<bool> DeleteBasketAsync(string basketId) => await _database.KeyDeleteAsync(basketId);

        public async Task<CustomerBasket?> GetBasketAsync(string basketId)
        {
            var Basket = await _database.StringGetAsync(basketId);

            if (Basket.IsNullOrEmpty)
                return null;
            else
                return JsonSerializer.Deserialize<CustomerBasket>(Basket!);
        }
    }
}
