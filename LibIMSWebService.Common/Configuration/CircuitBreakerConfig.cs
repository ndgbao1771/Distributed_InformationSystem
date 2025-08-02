namespace LibIMSWebService.Common.Configuration
{
    public class CircuitBreakerConfig
    {
        public int FailureThreshold { get; set; } = 5;
        public TimeSpan RecoveryTimeout { get; set; } = TimeSpan.FromMinutes(1);
        public int RetryAttempts { get; set; } = 3;
        public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(1);
    }
}