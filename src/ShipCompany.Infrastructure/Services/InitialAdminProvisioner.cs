using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShipCompany.Application.Contracts;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Data;

namespace ShipCompany.Infrastructure.Services;

public sealed class InitialAdminProvisioner(ShipCompanyDbContext db, IConfiguration configuration, bool isDevelopment) : IInitialAdminProvisioner
{
    public async Task EnsureExistsAsync(CancellationToken cancellationToken = default)
    {
        var username = configuration["INITIAL_ADMIN_USERNAME"]?.Trim();
        var password = configuration["INITIAL_ADMIN_PASSWORD"];
        var fullName = configuration["INITIAL_ADMIN_FULL_NAME"]?.Trim();
        var email = configuration["INITIAL_ADMIN_EMAIL"]?.Trim();
        var existingFirstAdmin = await db.Admins.Include(x => x.User)
            .FirstOrDefaultAsync(x => x.IsFirstAdmin, cancellationToken);
        if (existingFirstAdmin is not null)
        {
            if (isDevelopment
                && existingFirstAdmin.User is not null
                && string.Equals(existingFirstAdmin.User.Username, username, StringComparison.Ordinal)
                && !IsValidBcryptHash(existingFirstAdmin.User.Password)
                && !string.IsNullOrWhiteSpace(password)
                && password.Length >= 12)
            {
                existingFirstAdmin.User.Password = BCrypt.Net.BCrypt.HashPassword(password, 12);
                await db.SaveChangesAsync(cancellationToken);
                var repairedHash = await db.Users.AsNoTracking()
                    .Where(x => x.UserID == existingFirstAdmin.UserID)
                    .Select(x => x.Password)
                    .SingleOrDefaultAsync(cancellationToken);
                if (!IsValidBcryptHash(repairedHash) || !BCrypt.Net.BCrypt.Verify(password, repairedHash!))
                {
                    throw new InvalidOperationException("Local first Admin password recovery could not be confirmed from SQL Server.");
                }
            }
            return;
        }

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(email))
        {
            throw new InvalidOperationException("Set INITIAL_ADMIN_USERNAME, INITIAL_ADMIN_PASSWORD, and INITIAL_ADMIN_EMAIL before provisioning the first administrator.");
        }

        if (password.Length < 12)
        {
            throw new InvalidOperationException("INITIAL_ADMIN_PASSWORD must contain at least 12 characters.");
        }

        var user = new User
        {
            Username = username,
            Password = BCrypt.Net.BCrypt.HashPassword(password, 12),
            FullName = string.IsNullOrWhiteSpace(fullName) ? username : fullName,
            Email = email
        };
        db.Admins.Add(new Admin
        {
            User = user,
            IsFirstAdmin = true
        });
        await using (var transaction = await db.Database.BeginTransactionAsync(cancellationToken))
        {
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        var provisioned = await db.Admins.AsNoTracking()
            .AnyAsync(x => x.UserID == user.UserID && x.IsFirstAdmin && x.User.Username == username, cancellationToken);
        if (!provisioned) throw new InvalidOperationException("Initial administrator provisioning could not be confirmed from SQL Server.");
    }

    private static bool IsValidBcryptHash(string? hash) =>
        !string.IsNullOrWhiteSpace(hash)
        && Regex.IsMatch(hash, @"^\$2[aby]\$(?:0[4-9]|[12]\d|3[01])\$[./A-Za-z0-9]{53}$", RegexOptions.CultureInvariant);
}
