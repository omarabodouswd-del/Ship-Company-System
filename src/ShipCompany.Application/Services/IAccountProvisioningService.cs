using ShipCompany.Application.Abstractions;

namespace ShipCompany.Application.Services;

public interface IAccountProvisioningService : IAppService
{
    Task ProvisionInitialAdminAsync(CancellationToken cancellationToken = default);
    Task CreateAccountAsync(string userName, string email, string password, string role, int? portId = null, CancellationToken cancellationToken = default);
}
