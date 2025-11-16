using Inventory.Core;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using Ordere = Inventory.Core.Ordere;

namespace Inventory.Infrastructure
{
    public class InventoryService
    {
        private readonly InventoryDbContext _db;
        private readonly IDatabase _redis;
        private readonly string _lockKey = "dist:lock:item:";

        public InventoryService(InventoryDbContext db, IConnectionMultiplexer redis)
        {
            _db = db;
            _redis = redis.GetDatabase();
        }

        public async Task ProcessOrderAsync(Ordere order)
        {
            string key = $"{_lockKey}{order.ItemId}";
            string val = Guid.NewGuid().ToString();
            TimeSpan expiry = TimeSpan.FromSeconds(5);

            bool acquired = await _redis.StringSetAsync(key, val, expiry, When.NotExists);

            if (!acquired)
            {
                Console.WriteLine("Another process owns the lock!");
                return;
            }

            try
            {
                var item = await _db.Itemes.FirstAsync(x => x.Id == order.ItemId);

                // Optimistic Concurrency Check
                item.Quantity -= order.Count;

                await _db.SaveChangesAsync();
                Console.WriteLine($"Order {order.Id} processed");
            }
            catch (DbUpdateConcurrencyException)
            {
                Console.WriteLine("Optimistic concurrency conflict!");
            }
            finally
            {
                // release lock correctly
                var releaseScript = @"
                if redis.call('get', KEYS[1]) == ARGV[1]
                then return redis.call('del', KEYS[1])
                else return 0 end";

                await _redis.ScriptEvaluateAsync(
                    releaseScript,
                    new RedisKey[] { key },
                    new RedisValue[] { val });
            }
        }

    }
}