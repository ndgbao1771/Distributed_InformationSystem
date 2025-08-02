namespace LibIMSWebService.Application.Services.Interfaces
{
    public interface IServiceDiscoveryService
    {
        Task RegisterServiceAsync();
        Task DeregisterServiceAsync();
        Task<List<string>> DiscoverServicesAsync(string serviceName);
    }
}