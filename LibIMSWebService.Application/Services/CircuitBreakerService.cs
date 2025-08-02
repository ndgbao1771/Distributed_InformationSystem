using Polly;
using Polly.CircuitBreaker;
using Microsoft.Extensions.Logging;
using LibIMSWebService.Common.Configuration;
using LibIMSWebService.Application.Services.Interfaces;

namespace LibIMSWebService.Application.Services
{
    public class CircuitBreakerService : ICircuitBreakerService
    {
        private readonly ILogger<CircuitBreakerService> _logger;
        private readonly CircuitBreakerConfig _config;
        private readonly Dictionary<string, IAsyncPolicy> _policies;

        public CircuitBreakerService(
            ILogger<CircuitBreakerService> logger,
            CircuitBreakerConfig config)
        {
            _logger = logger;
            _config = config;
            _policies = new Dictionary<string, IAsyncPolicy>();
        }

        public async Task<T> ExecuteAsync<T>(Func<Task<T>> operation, string operationKey)
        {
            var policy = GetOrCreatePolicy(operationKey);

            return await policy.ExecuteAsync(async () =>
            {
                _logger.LogDebug("Executing operation: {OperationKey}", operationKey);
                return await operation();
            });
        }

        public async Task ExecuteAsync(Func<Task> operation, string operationKey)
        {
            var policy = GetOrCreatePolicy(operationKey);

            await policy.ExecuteAsync(async () =>
            {
                _logger.LogDebug("Executing operation: {OperationKey}", operationKey);
                await operation();
            });
        }

        private IAsyncPolicy GetOrCreatePolicy(string operationKey)
        {
            if (_policies.ContainsKey(operationKey))
                return _policies[operationKey];

            var policy = Policy
                .Handle<Exception>()
                .CircuitBreakerAsync(
                    _config.FailureThreshold,
                    _config.RecoveryTimeout,
                    onBreak: (exception, duration) =>
                    {
                        _logger.LogWarning("Circuit breaker opened for {OperationKey}. Duration: {Duration}ms",
                            operationKey, duration.TotalMilliseconds);
                    },
                    onReset: () =>
                    {
                        _logger.LogInformation("Circuit breaker reset for {OperationKey}", operationKey);
                    });

            _policies[operationKey] = policy;
            return policy;
        }
    }
}