namespace LibIMSWebService.Common.Configuration
{
    public class ServiceDiscoveryConfig
    {
        public string ConsulUrl { get; set; } = "http://localhost:8500";
        public string ServiceName { get; set; } = "LibIMSWebService";
        public string ServiceId { get; set; } = Guid.NewGuid().ToString();
        public string ServiceAddress { get; set; } = "localhost";
        public int ServicePort { get; set; } = 5000;
        public bool RegisterWithConsul { get; set; } = true;
        public int HealthCheckInterval { get; set; } = 30;
    }
}