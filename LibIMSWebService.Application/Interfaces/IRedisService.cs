namespace LibIMSWebService.Application.Interfaces
{
    public interface IRedisService
    {
        Task<string?> GetAsync(string key);
        Task<T?> GetAsync<T>(string key) where T : class;
        Task<bool> SetAsync(string key, string value, TimeSpan? expiration = null);
        Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiration = null) where T : class;
        Task<bool> DeleteAsync(string key);
        Task<bool> ExistsAsync(string key);
        Task<IEnumerable<string>> GetKeysAsync(string pattern = "*");
        Task<TimeSpan?> GetExpirationAsync(string key);
        Task<bool> ExpireAsync(string key, TimeSpan expiration);
        Task<long> IncrementAsync(string key, long value = 1);
        Task<long> DecrementAsync(string key, long value = 1);
        Task<bool> HashSetAsync(string key, string field, string value);
        Task<string?> HashGetAsync(string key, string field);
        Task<bool> HashDeleteAsync(string key, string field);
        Task<Dictionary<string, string>> HashGetAllAsync(string key);
        Task<long> ListPushAsync(string key, string value);
        Task<string?> ListPopAsync(string key);
        Task<IEnumerable<string>> ListRangeAsync(string key, long start = 0, long stop = -1);
        Task<bool> SetAddAsync(string key, string value);
        Task<bool> SetRemoveAsync(string key, string value);
        Task<IEnumerable<string>> SetMembersAsync(string key);
        Task<bool> FlushDatabaseAsync();
        Task<Dictionary<string, string>> GetInfoAsync();
        Task RemoveAsync(string key);

    }
}