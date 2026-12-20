using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShipCompany.Application.Contracts;
using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Data;

namespace ShipCompany.Infrastructure.Services;

public sealed class AccountService(ShipCompanyDbContext db, IConfiguration configuration) : IAccountService
{
    private static readonly Regex BCryptHashFormat = new(
        @"^\$2[aby]\$(?:0[4-9]|[12]\d|3[01])\$[./A-Za-z0-9]{53}$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    public async Task<AuthenticatedUser?> AuthenticateAsync(string username, string password)
    {
        var user = await db.Users
            .AsNoTracking()
            .Include(x => x.Admin)
            .Include(x => x.Customer)
            .Include(x => x.PortAgent)
            .Include(x => x.CrewManager)
            .SingleOrDefaultAsync(x => x.Username == username.Trim());

        if (user is null || !VerifyPassword(password, user.Password))
        {
            return null;
        }

        var roles = new List<string>();
        if (user.Admin is not null) roles.Add("Admin");
        if (user.Customer is not null) roles.Add("Customer");
        if (user.PortAgent is not null) roles.Add("PortAgent");
        if (user.CrewManager is not null) roles.Add("CrewManager");
        if (roles.Count != 1) return null;

        var initialPassword = configuration["INITIAL_ADMIN_PASSWORD"];
        var requiresPasswordChange = user.Admin?.IsFirstAdmin == true
            && !string.IsNullOrWhiteSpace(initialPassword)
            && VerifyPassword(initialPassword, user.Password);

        return new AuthenticatedUser
        {
            UserID = user.UserID,
            Username = user.Username,
            DisplayName = user.FullName,
            Role = roles[0],
            PortID = user.PortAgent?.PortID,
            RequiresPasswordChange = requiresPasswordChange
        };
    }

    public async Task<OperationResult> RegisterCustomerAsync(CustomerSignUpForm form)
    {
        if (!string.Equals(form.Password, form.ConfirmPassword, StringComparison.Ordinal))
        {
            return OperationResult.Failed("Validation", "Account was not created", "The password confirmation does not match.");
        }

        if (form.CustomerType is not "Individual" and not "Company")
        {
            return OperationResult.Failed("Validation", "Account was not created", "Choose an individual or company account type.");
        }

        if (form.CustomerType == "Company" && string.IsNullOrWhiteSpace(form.CompanyName))
        {
            return OperationResult.Failed("Validation", "Account was not created", "A company name is required for a company account.");
        }

        var user = new User
        {
            Username = form.Username.Trim(),
            Password = BCrypt.Net.BCrypt.HashPassword(form.Password, 12),
            FullName = form.FullName.Trim(),
            Email = form.Email.Trim(),
            Phone = NullIfEmpty(form.Phone)
        };
        var customer = new Customer
        {
            User = user,
            CustomerType = form.CustomerType,
            CompanyName = NullIfEmpty(form.CompanyName),
            TaxNumber = NullIfEmpty(form.TaxNumber),
            Street = NullIfEmpty(form.Street),
            City = NullIfEmpty(form.City),
            Country = NullIfEmpty(form.Country)
        };

        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync();
            db.Customers.Add(customer);
            var persistError = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Customer account was not created");
            if (persistError is not null) return persistError;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Customer account was not created");
            if (commitError is not null) return commitError;
            var saved = await db.Customers.AsNoTracking().Include(x => x.User).SingleAsync(x => x.UserID == customer.UserID);
            if (saved.UserID != saved.User.UserID)
            {
                return OperationResult.Failed("Failure", "Customer account was not confirmed", "SQL Server returned an unlinked Customer and User record. Reload the account list before retrying.");
            }
            return OperationResult.Succeeded("Customer account created", "The linked User and Customer records were committed and reloaded from SQL Server.", new Dictionary<string, string>
            {
                ["Account"] = saved.User.FullName,
                ["Username"] = saved.User.Username,
                ["Role"] = "Customer"
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Customer account was not created");
        }
    }

    public async Task<OperationResult> ChangePasswordAsync(int userId, PasswordChangeForm form)
    {
        try
        {
            var user = await db.Users.SingleOrDefaultAsync(x => x.UserID == userId);
            if (user is null)
            {
                return OperationResult.Failed("Failure", "Password was not changed", "The account could not be found.");
            }

            if (!VerifyPassword(form.CurrentPassword, user.Password))
            {
                return OperationResult.Failed("Validation", "Password was not changed", "The current password is incorrect.");
            }

            if (string.Equals(form.CurrentPassword, form.NewPassword, StringComparison.Ordinal))
            {
                return OperationResult.Failed("Validation", "Password was not changed", "Choose a new password that differs from the current password.");
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(form.NewPassword, 12);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Password was not changed");
            if (persistError1 is not null) return persistError1;
            var updatedName = await db.Users.AsNoTracking().Where(x => x.UserID == userId).Select(x => x.FullName).SingleAsync();
            return OperationResult.Succeeded("Password updated", "The new password hash is stored in SQL Server.", new Dictionary<string, string>
            {
                ["Account"] = updatedName,
                ["Changed"] = DateTime.UtcNow.ToString("u", System.Globalization.CultureInfo.InvariantCulture)
            });

        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Password was not changed");
        }
    }

    private static bool VerifyPassword(string password, string? storedHash)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedHash) || !BCryptHashFormat.IsMatch(storedHash)) return false;

        try
        {
            return BCrypt.Net.BCrypt.Verify(password, storedHash);
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
