using ShipCompany.Application.Abstractions;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Infrastructure.Security;

public sealed class UserAdminService : IUserAdminService
{
    private readonly IRepository<User> _users;
    private readonly IRepository<Admin> _admins;
    private readonly IRepository<Customer> _customers;
    private readonly IRepository<PortAgent> _portAgents;
    private readonly IRepository<CrewManager> _crewManagers;
    private readonly IAccountProvisioningService _provisioning;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public UserAdminService(
        IRepository<User> users,
        IRepository<Admin> admins,
        IRepository<Customer> customers,
        IRepository<PortAgent> portAgents,
        IRepository<CrewManager> crewManagers,
        IAccountProvisioningService provisioning,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _admins = admins;
        _customers = customers;
        _portAgents = portAgents;
        _crewManagers = crewManagers;
        _provisioning = provisioning;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<UserAdminRow>> ListUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await _users.ListAsync(null, cancellationToken);
        var rows = new List<UserAdminRow>();
        foreach (var user in users)
        {
            rows.Add(new UserAdminRow
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Role = await ResolveRoleAsync(user.UserId, cancellationToken),
                IsActive = user.IsActive,
                MustChangePassword = user.MustChangePassword,
                CreatedAt = user.CreatedAt,
            });
        }

        return rows.OrderBy(r => r.UserName).ToList();
    }

    public async Task<UserAdminRow?> GetUserRowAsync(int userId, CancellationToken cancellationToken = default)
    {
        return (await ListUsersAsync(cancellationToken)).FirstOrDefault(r => r.UserId == userId);
    }

    public async Task<int> CreateUserAsync(string userName, string email, string password, string fullName, string role, int? portId, CancellationToken cancellationToken = default)
    {
        await _provisioning.CreateAccountAsync(userName, email, password, role, portId, cancellationToken);
        var matches = await _users.ListAsync(u => u.UserName == userName, cancellationToken);
        var user = matches.Single();
        if (!string.IsNullOrWhiteSpace(fullName))
        {
            user.FullName = fullName;
            _users.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return user.UserId;
    }

    public async Task UpdateUserAsync(int userId, string fullName, string email, string? phoneNumber, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetAsync(userId, cancellationToken) ?? throw new InvalidOperationException("Account not found.");
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
        {
            throw new InvalidOperationException("User name and email are required.");
        }

        if (await _users.AnyAsync(u => (u.Email == email || u.UserName == user.UserName) && u.UserId != userId, cancellationToken))
        {
            throw new InvalidOperationException("That user name or email is already registered.");
        }

        user.FullName = fullName;
        user.Email = email;
        user.PhoneNumber = phoneNumber;
        _users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task SetActiveAsync(int userId, bool isActive, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetAsync(userId, cancellationToken) ?? throw new InvalidOperationException("Account not found.");
        user.IsActive = isActive;
        _users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ResetPasswordAsync(int userId, string newPassword, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 10)
        {
            throw new InvalidOperationException("Password must be at least 10 characters.");
        }

        var user = await _users.GetAsync(userId, cancellationToken) ?? throw new InvalidOperationException("Account not found.");
        if (_passwordHasher.Verify(newPassword, user.PasswordHash))
        {
            throw new InvalidOperationException("The new password must be different from the current one.");
        }

        user.PasswordHash = _passwordHasher.Hash(newPassword);
        user.MustChangePassword = true;
        _users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<string> ResolveRoleAsync(int userId, CancellationToken cancellationToken)
    {
        if (await _admins.AnyAsync(a => a.UserId == userId, cancellationToken))
        {
            return Roles.Admin;
        }

        if (await _crewManagers.AnyAsync(c => c.UserId == userId, cancellationToken))
        {
            return Roles.CrewManager;
        }

        if (await _portAgents.AnyAsync(p => p.UserId == userId, cancellationToken))
        {
            return Roles.PortAgent;
        }

        return Roles.Customer;
    }
}
