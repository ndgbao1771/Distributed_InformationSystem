using StackExchange.Redis;
using LibIMSWebService.Application.Interfaces;
using System.Text.Json;

namespace LibIMSWebService.Application.Services
{
    public class RedisService : IRedisService
    {
        private readonly IDatabase _database;
        private readonly IConnectionMultiplexer _redis;

        public RedisService(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase(); 
            _redis = redis;
        }

        public async Task<string?> GetAsync(string key)
        {
            return await _database.StringGetAsync(key);
        }

        public async Task<T?> GetAsync<T>(string key) where T : class
        {
            var value = await _database.StringGetAsync(key);
            if (!value.HasValue)
                return null;

            return JsonSerializer.Deserialize<T>(value!);
        }

        public async Task<bool> SetAsync(string key, string value, TimeSpan? expiration = null)
        {
            return await _database.StringSetAsync(key, value, expiration);
        }

        public async Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiration = null) where T : class
        {
            var serializedValue = JsonSerializer.Serialize(value);
            return await _database.StringSetAsync(key, serializedValue, expiration);
        }

        public async Task<bool> DeleteAsync(string key)
        {
            return await _database.KeyDeleteAsync(key);
        }

        public async Task<bool> ExistsAsync(string key)
        {
            return await _database.KeyExistsAsync(key);
        }

        public async Task<IEnumerable<string>> GetKeysAsync(string pattern = "*")
        {
            var server = _database.Multiplexer.GetServer(_database.Multiplexer.GetEndPoints().First());
            var keys = server.Keys(pattern: pattern);
            return keys.Select(k => k.ToString()).ToList();
        }

        public async Task<TimeSpan?> GetExpirationAsync(string key)
        {
            return await _database.KeyTimeToLiveAsync(key);
        }

        public async Task<bool> ExpireAsync(string key, TimeSpan expiration)
        {
            return await _database.KeyExpireAsync(key, expiration);
        }

        public async Task<long> IncrementAsync(string key, long value = 1)
        {
            return await _database.StringIncrementAsync(key, value);
        }

        public async Task<long> DecrementAsync(string key, long value = 1)
        {
            return await _database.StringDecrementAsync(key, value);
        }

        public async Task<bool> HashSetAsync(string key, string field, string value)
        {
            return await _database.HashSetAsync(key, field, value);
        }

        public async Task<string?> HashGetAsync(string key, string field)
        {
            return await _database.HashGetAsync(key, field);
        }

        public async Task<bool> HashDeleteAsync(string key, string field)
        {
            return await _database.HashDeleteAsync(key, field);
        }

        public async Task<Dictionary<string, string>> HashGetAllAsync(string key)
        {
            var hashFields = await _database.HashGetAllAsync(key);
            return hashFields.ToDictionary(
                field => field.Name.ToString(),
                field => field.Value.ToString()
            );
        }

        public async Task<long> ListPushAsync(string key, string value)
        {
            return await _database.ListLeftPushAsync(key, value);
        }

        public async Task<string?> ListPopAsync(string key)
        {
            return await _database.ListLeftPopAsync(key);
        }

        public async Task<IEnumerable<string>> ListRangeAsync(string key, long start = 0, long stop = -1)
        {
            var values = await _database.ListRangeAsync(key, start, stop);
            return values.Select(v => v.ToString());
        }

        public async Task<bool> SetAddAsync(string key, string value)
        {
            return await _database.SetAddAsync(key, value);
        }

        public async Task<bool> SetRemoveAsync(string key, string value)
        {
            return await _database.SetRemoveAsync(key, value);
        }

        public async Task<IEnumerable<string>> SetMembersAsync(string key)
        {
            var members = await _database.SetMembersAsync(key);
            return members.Select(m => m.ToString());
        }

        public async Task<bool> FlushDatabaseAsync()
        {
            var server = _database.Multiplexer.GetServer(_database.Multiplexer.GetEndPoints().First());
            await server.FlushDatabaseAsync();
            return true;
        }

        public async Task<Dictionary<string, string>> GetInfoAsync()
        {
            var server = _database.Multiplexer.GetServer(_database.Multiplexer.GetEndPoints().First());
            var info = await server.InfoAsync();

            var result = new Dictionary<string, string>();
            foreach (var group in info)
            {
                foreach (var item in group)
                {
                    result[item.Key] = item.Value;
                }
            }
            return result;
        }

        public async Task RemoveAsync(string key)
        {
            await _database.KeyDeleteAsync(key);
        }

    }
}