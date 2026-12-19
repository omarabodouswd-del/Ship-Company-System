using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using ShipCompany.Application.Abstractions;
using ShipCompany.Domain.Constants;
using ShipCompany.Domain.Entities;
using IAuthenticationService = ShipCompany.Application.Services.IAuthenticationService;

namespace ShipCompany.Infrastructure.Security;

public class AuthenticationService : IAuthenticationService
{
    private readonly IRepository<User> _users;
    private readonly IRepository<Admin> _admins;
    private readonly IRepository<Customer> _customers;
    private readonly IRepository<PortAgent> _portAgents;
    private readonly IRepository<CrewManager> _crewManagers;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthenticationService(
        IRepository<User> users,
        IRepository<Admin> admins,
        IRepository<Customer> customers,
        IRepository<PortAgent> portAgents,
        IRepository<CrewManager> crewManagers,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork,
        IHttpContextAccessor httpContextAccessor)
    {
        _users = users;
        _admins = admins;
        _customers = customers;
        _portAgents = portAgents;
        _crewManagers = crewManagers;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task SignUpAsync(string userName, string email, string password, CancellationToken cancellationToken = default)
    {
        EnsurePasswordPolicy(password);
        await CreateAccountCoreAsync(userName, email, password, Roles.Customer, cancellationToken);
    }

    public async Task SignUpAdminAsync(string userName, string email, string password, CancellationToken cancellationToken = default)
    {
        EnsurePasswordPolicy(password);
        await CreateAccountCoreAsync(userName, email, password, Roles.Admin, cancellationToken);
    }

    public async Task SignInAsync(string userName, string password, CancellationToken cancellationToken = default)
    {
        var matches = await _users.ListAsync(u => u.UserName == userName, cancellationToken);
        var user = matches.SingleOrDefault();
        if (user is null || !VerifyPassword(password, user.PasswordHash))
        {
            throw new InvalidOperationException("Invalid user name or password.");
        }

        if (!user.IsActive)
        {
            throw new InvalidOperationException("This account is inactive.");
        }

        var role = await ResolveRoleAsync(user.UserId, cancellationToken);
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, role)
        };
        if (user.MustChangePassword)
        {
            claims.Add(new Claim("mustchangepassword", "true"));
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        var httpContext = _httpContextAccessor.HttpContext ?? throw new InvalidOperationException("No active web session.");
        await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
    }

    public async Task SignOutAsync(CancellationToken cancellationToken = default)
    {
        var httpContext = _httpContextAccessor.HttpContext ?? throw new InvalidOperationException("No active web session.");
        await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }

    public async Task ChangePasswordAsync(string userName, string currentPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        EnsurePasswordPolicy(newPassword);
        var matches = await _users.ListAsync(u => u.UserName == userName, cancellationToken);
        var user = matches.SingleOrDefault() ?? throw new InvalidOperationException("Account not found.");
        if (!VerifyPassword(currentPassword, user.PasswordHash))
        {
            throw new InvalidOperationException("Current password is incorrect.");
        }

        if (VerifyPassword(newPassword, user.PasswordHash))
        {
            throw new InvalidOperationException("The new password must be different from the current one.");
        }

        user.PasswordHash = _passwordHasher.Hash(newPassword);
        user.MustChangePassword = false;
        _users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task CreateAccountCoreAsync(string userName, string email, string password, string role, CancellationToken cancellationToken)
    {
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
            MustChangePassword = false,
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
        else
        {
            await _customers.AddAsync(new Customer { UserId = user.UserId, CompanyName = userName }, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<string> ResolveRoleAsync(int userId, CancellationToken cancellationToken)
    {
        if (await _admins.AnyAsync(a => a.UserId == userId, cancellationToken))
        {
            return Roles.Admin;
        }

        if (await _customers.AnyAsync(c => c.UserId == userId, cancellationToken))
        {
            return Roles.Customer;
        }

        if (await _portAgents.AnyAsync(p => p.UserId == userId, cancellationToken))
        {
            return Roles.PortAgent;
        }

        return Roles.CrewManager;
    }

    private bool VerifyPassword(string password, string passwordHash)
    {
        try
        {
            return _passwordHasher.Verify(password, passwordHash);
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static void EnsurePasswordPolicy(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 10)
        {
            throw new InvalidOperationException("Password must be at least 10 characters.");
        }
    }
}
