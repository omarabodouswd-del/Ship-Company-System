using ShipCompany.Application.Abstractions;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Infrastructure.Security;

public class AccountProvisioningService : IAccountProvisioningService
{
    private readonly IRepository<User> _users;
    private readonly IRepository<Admin> _admins;
    private readonly IRepository<Customer> _customers;
    private readonly IRepository<PortAgent> _portAgents;
    private readonly IRepository<CrewManager> _crewManagers;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public AccountProvisioningService(
        IRepository<User> users,
        IRepository<Admin> admins,
        IRepository<Customer> customers,
        IRepository<PortAgent> portAgents,
        IRepository<CrewManager> crewManagers,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _admins = admins;
        _customers = customers;
        _portAgents = portAgents;
        _crewManagers = crewManagers;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task ProvisionInitialAdminAsync(CancellationToken cancellationToken = default)
    {
        var userName = Environment.GetEnvironmentVariable("INITIAL_ADMIN_USERNAME");
        var password = Environment.GetEnvironmentVariable("INITIAL_ADMIN_PASSWORD");
        var email = Environment.GetEnvironmentVariable("INITIAL_ADMIN_EMAIL");
        var anyConfigured = !string.IsNullOrWhiteSpace(userName) || !string.IsNullOrWhiteSpace(password) || !string.IsNullOrWhiteSpace(email);
        if (!anyConfigured)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(email))
        {
            throw new InvalidOperationException("INITIAL_ADMIN_USERNAME, INITIAL_ADMIN_PASSWORD, and INITIAL_ADMIN_EMAIL must all be set to provision the initial admin.");
        }

        if (await _admins.AnyAsync(_ => true, cancellationToken))
        {
            return;
        }

        var user = new User
        {
            UserName = userName,
            Email = email,
            PasswordHash = _passwordHasher.Hash(password),
            FullName = userName,
            IsActive = true,
            MustChangePassword = true,
            CreatedAt = DateTime.UtcNow
        };
        await _users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _admins.AddAsync(new Admin { UserId = user.UserId }, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task CreateAccountAsync(string userName, string email, string password, string role, int? portId = null, CancellationToken cancellationToken = default)
    {
        if (role == Roles.PortAgent && portId is null)
        {
            throw new InvalidOperationException("Creating a port agent requires a port assignment.");
        }

        if (role != Roles.Admin && role != Roles.Customer && role != Roles.CrewManager && role != Roles.PortAgent)
        {
            throw new InvalidOperationException("Unknown role.");
        }

        if (string.IsNullOrWhiteSpace(password) || password.Length < 10)
        {
            throw new InvalidOperationException("Password must be at least 10 characters.");
        }

        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(email))
        {
            throw new InvalidOperationException("User name and email are required.");
        }

        if (await _users.AnyAsync(u => u.UserName == userName || u.Email == email, cancellationToken))
        {
            throw new InvalidOperationException("That user name or email is already registered.");
        }

        var user = new User
        {
            UserName = userName,
            Email = email,
            PasswordHash = _passwordHasher.Hash(password),
            FullName = userName,
            IsActive = true,
            MustChangePassword = true,
            CreatedAt = DateTime.UtcNow
        };
        await _users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (role == Roles.Admin)
        {
            await _admins.AddAsync(new Admin { UserId = user.UserId }, cancellationToken);
        }
        else if (role == Roles.CrewManager)
        {
            await _crewManagers.AddAsync(new CrewManager { UserId = user.UserId }, cancellationToken);
        }
        else if (role == Roles.PortAgent)
        {
            await _portAgents.AddAsync(new PortAgent { UserId = user.UserId, CompanyName = userName, PortId = portId!.Value }, cancellationToken);
        }
        else
        {
            await _customers.AddAsync(new Customer { UserId = user.UserId, CompanyName = userName }, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
