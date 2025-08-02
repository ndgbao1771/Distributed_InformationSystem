namespace LibLMSWebService.Common.Configuration
{
    public class RedisConfiguration
    {
        public string ConnectionString { get; set; }
        public int DefaultDatabase { get; set; } = 0;
        public string KeyPrefix { get; set; } = "LibIMS:";
        public TimeSpan DefaultExpiration { get; set; } = TimeSpan.FromHours(1);
    }
}