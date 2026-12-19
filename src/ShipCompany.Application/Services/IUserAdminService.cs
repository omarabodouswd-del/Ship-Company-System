using ShipCompany.Application.Models;

namespace ShipCompany.Application.Services;

public interface IUserAdminService
{
    Task<List<UserAdminRow>> ListUsersAsync(CancellationToken cancellationToken = default);
    Task<UserAdminRow?> GetUserRowAsync(int userId, CancellationToken cancellationToken = default);
    Task<int> CreateUserAsync(string userName, string email, string password, string fullName, string role, int? portId, CancellationToken cancellationToken = default);
    Task UpdateUserAsync(int userId, string fullName, string email, string? phoneNumber, CancellationToken cancellationToken = default);
    Task SetActiveAsync(int userId, bool isActive, CancellationToken cancellationToken = default);
    Task ResetPasswordAsync(int userId, string newPassword, CancellationToken cancellationToken = default);
}
