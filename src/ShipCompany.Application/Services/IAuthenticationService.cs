using ShipCompany.Application.Abstractions;

namespace ShipCompany.Application.Services;

public interface IAuthenticationService : IAppService
{
    Task SignUpAsync(string userName, string email, string password, CancellationToken cancellationToken = default);

    Task SignUpAdminAsync(string userName, string email, string password, CancellationToken cancellationToken = default);
    Task SignInAsync(string userName, string password, CancellationToken cancellationToken = default);
    Task SignOutAsync(CancellationToken cancellationToken = default);
    Task ChangePasswordAsync(string userName, string currentPassword, string newPassword, CancellationToken cancellationToken = default);
}
