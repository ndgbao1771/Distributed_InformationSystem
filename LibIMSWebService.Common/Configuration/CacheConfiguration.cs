namespace LibLMSWebService.Common.Configuration
{
    public class CacheConfiguration
    {
        public int DefaultTTL { get; set; } = 3600;
        public int MaxKeys { get; set; } = 10000;
        public bool EnableLogging { get; set; } = true;
    }
}