using Consul;
using Microsoft.Extensions.Logging;
using LibIMSWebService.Common.Configuration;
using LibIMSWebService.Application.Services.Interfaces;

namespace LibIMSWebService.Application.Services
{
    public class ServiceDiscoveryService : IServiceDiscoveryService
    {
        private readonly IConsulClient _consulClient;
        private readonly ServiceDiscoveryConfig _config;
        private readonly ILogger<ServiceDiscoveryService> _logger;

        public ServiceDiscoveryService(
            IConsulClient consulClient,
            ServiceDiscoveryConfig config,
            ILogger<ServiceDiscoveryService> logger)
        {
            _consulClient = consulClient;
            _config = config;
            _logger = logger;
        }

        public async Task RegisterServiceAsync()
        {
            var registration = new AgentServiceRegistration()
            {
                ID = _config.ServiceId,
                Name = _config.ServiceName,
                Address = _config.ServiceAddress,
                Port = _config.ServicePort,
                Check = new AgentServiceCheck()
                {
                    HTTP = $"http://{_config.ServiceAddress}:{_config.ServicePort}/health",
                    Interval = TimeSpan.FromSeconds(_config.HealthCheckInterval),
                    Timeout = TimeSpan.FromSeconds(10)
                }
            };

            await _consulClient.Agent.ServiceRegister(registration);
            _logger.LogInformation("Service {ServiceName} registered with Consul", _config.ServiceName);
        }

        public async Task DeregisterServiceAsync()
        {
            await _consulClient.Agent.ServiceDeregister(_config.ServiceId);
            _logger.LogInformation("Service {ServiceName} deregistered from Consul", _config.ServiceName);
        }

        public async Task<List<string>> DiscoverServicesAsync(string serviceName)
        {
            var services = await _consulClient.Health.Service(serviceName, tag: "", passingOnly: true);

            return services.Response
                .Select(s => $"http://{s.Service.Address}:{s.Service.Port}")
                .ToList();
        }
    }
}