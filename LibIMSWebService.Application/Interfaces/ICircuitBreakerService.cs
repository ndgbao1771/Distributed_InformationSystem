namespace LibIMSWebService.Application.Services.Interfaces
{
    public interface ICircuitBreakerService
    {
        Task<T> ExecuteAsync<T>(Func<Task<T>> operation, string operationKey);
        Task ExecuteAsync(Func<Task> operation, string operationKey);
    }
}